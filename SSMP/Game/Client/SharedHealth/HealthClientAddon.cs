using System;
using System.Collections.Generic;
using System.Linq;
using SSMP.Api.Client;
using SSMP.Game.SharedHealth;
using SSMP.Networking.Packet.Data;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace SSMP.Game.Client.SharedHealth;

internal sealed class HealthClientAddon : ClientAddon, IDisposable {
    protected override string Name=>"SharedHP"; protected override string Version=>"3.0";
    public override uint ApiVersion=>1; public override bool NeedsNetwork=>true;
    readonly EchoGuard guard=new(); readonly VisitBindings<HealthManager> bindings=new();
    readonly Dictionary<HealthManager,(string key,int gen)> local=new();
    readonly Dictionary<string,ReplicaSlot> slots=new(StringComparer.Ordinal);
    readonly Dictionary<HealthManager,ulong> applied=new();
    readonly HashSet<HealthManager> notices=new();
    HealthManager? permitted; HealthHooks? hooks; IClientApi? api;
    Action<HealthChannel,HealthWire>? send; string scene=""; bool joined,producer;
    BossSceneController[] bosses=Array.Empty<BossSceneController>();
    readonly Dictionary<string,BattleScene> arenas=new(StringComparer.Ordinal);
    readonly Dictionary<string,WaveCursor> cursors=new(StringComparer.Ordinal);
    readonly Dictionary<string,int> bossPhases=new(StringComparer.Ordinal);
    float nextRetry; ulong sequence;
    public override void Initialize(IClientApi a) {
        api=a;var tx=a.NetClient.GetNetworkSender<HealthChannel>(this);
        var rx=a.NetClient.GetNetworkReceiver<HealthChannel>(this,_=>new PacketDataCollection<HealthWire>());
        send=(c,w)=>{w.Scene=scene;w.Visit=bindings.Token;tx.SendCollectionData(c,w);};
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.Welcome,w=>{
            if(!Current(w))return; joined=true;producer=w.Producer;nextRetry=0;
        });
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.WaveState,w=>{
            if(!Current(w))return;
            if(!cursors.TryGetValue(w.Key,out var cursor))cursors.Add(w.Key,cursor=new WaveCursor());
            cursor.Receive(w);
            if(joined && !producer)ApplyWave(w.Key,cursor);
        });
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.State,w=>{
            if(!Current(w)||w.Generation<1 || w.EntityId==Guid.Empty)return;
            var slot=Slot(w.Key);
            int old=slot.Generation;
            bool bound=bindings.Objects.TryGetValue((w.Key,old),out var hm) && hm;
            if(!slot.Receive(w,bound) || !bound || hm==null)return;
            if(old!=w.Generation) {
                bindings.Objects.Remove((w.Key,old));
                bindings.Objects[(w.Key,w.Generation)]=hm;
                local[hm]=(w.Key,w.Generation);
                applied.Remove(hm);
                notices.Remove(hm);
            }
            Apply(hm,w);
        });
        hooks=new HealthHooks(this);hooks.Install();SceneManager.activeSceneChanged+=Changed;
        SceneManager.sceneUnloaded+=Unloaded;a.ClientManager.ConnectEvent+=Connected;
        a.ClientManager.DisconnectEvent+=Clear;SSMP.Util.MonoBehaviourUtil.Instance.OnUpdateEvent+=Tick;
    }
    bool Current(HealthWire w)=>api?.NetClient.IsConnected==true && bindings.Token!=Guid.Empty && w.Visit==bindings.Token;
    void Clear(){ bindings.Clear(); local.Clear();slots.Clear();applied.Clear();notices.Clear();
        bosses=Array.Empty<BossSceneController>();arenas.Clear();cursors.Clear();bossPhases.Clear();joined=producer=false;permitted=null;sequence=0;scene="";nextRetry=0; }
    void Connected()=>Changed(default,SceneManager.GetActiveScene());
    void Unloaded(Scene s){if(s.handle==bindings.Handle)Clear();}
    void Changed(Scene old,Scene s){Clear();if(api?.NetClient.IsConnected!=true || !s.IsValid())return;
        scene=HealthWire.Normalize(s.name);bindings.Begin(s.handle);
        foreach(var arena in s.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<BattleScene>(true)))
            arenas[PathKey(arena.transform)]=arena;
        bosses=s.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<BossSceneController>(true)).ToArray();
        foreach(var root in s.GetRootGameObjects())foreach(var hm in root.GetComponentsInChildren<HealthManager>(true))
            if(hm.isActiveAndEnabled)Activated(hm);
    }
    static string Key(HealthManager hm)=>PathKey(hm.transform)+":"+Array.IndexOf(hm.GetComponents<HealthManager>(),hm);
    static string PathKey(Transform leaf){
        // Ordinal among namesakes, not among unrelated siblings, whose order may differ.
        var path=new Stack<string>();
        for(var t=leaf;t!=null;t=t.parent){int ordinal=0;
            if(t.parent!=null){for(int i=0;i<t.GetSiblingIndex();i++)if(t.parent.GetChild(i).name==t.name)ordinal++;}
            else foreach(var root in leaf.gameObject.scene.GetRootGameObjects())
                if(root.name==t.name && root.transform.GetSiblingIndex()<t.GetSiblingIndex())ordinal++;
            path.Push(Uri.EscapeDataString(t.name)+"["+ordinal+"]");
        }
        return string.Join("/",path);
    }
    ReplicaSlot Slot(string key) {
        if(!slots.TryGetValue(key,out var slot))slots.Add(key,slot=new ReplicaSlot());
        return slot;
    }
    internal void Activated(HealthManager hm){
        if(!hm || bindings.Token==Guid.Empty || hm.gameObject.scene.handle!=bindings.Handle || local.ContainsKey(hm))return;
        var key=Key(hm);if(key.Length>512)return;
        var slot=Slot(key);
        slot.Activate(Time.unscaledTime);
        int gen=slot.Generation;
        local[hm]=(key,gen);
        bindings.Objects[(key,gen)]=hm;
        if(slot.Current is HealthWire w)Apply(hm,w);
        else if(producer && slot.RequestDue(Time.unscaledTime))Register(hm,key,gen);
    }
    internal void Deactivated(HealthManager hm){
        if(!local.TryGetValue(hm,out var slot))return;
        local.Remove(hm);bindings.Objects.Remove(slot);applied.Remove(hm);notices.Remove(hm);
    }
    void Register(HealthManager hm,string key,int gen){
        if(hm.hp<=0)return;
        var role=EntityRole.None;
        if(hm.GetComponentInParent<BattleWave>() || hm.GetComponent<BattleSceneEnemy>())role|=EntityRole.WaveMember;
        if(DancerProfile.Match(scene,key,out _,out _) || bosses.Any(c=>c &&
            (c.BossHealthLookup?.ContainsKey(hm)==true || c.bosses?.Contains(hm)==true)))role|=EntityRole.Boss;
        else if((hm.transform.parent && hm.transform.parent.GetComponentInParent<HealthManager>()) || hm.name.Contains("(Clone)"))role|=EntityRole.Minion;
        send?.Invoke(HealthChannel.Register,new HealthWire{Key=key,Generation=gen,Hp=hm.hp,Role=role});
    }
    void ApplyWave(string key,WaveCursor cursor) {
        if(!cursor.Pending || !arenas.TryGetValue(key,out var arena) || !arena || !arena.isActiveAndEnabled)return;
        switch(cursor.Decide(arena.currentWave,arena.waves?.Count??0,arena.completed,Time.unscaledTime)) {
            case WaveAction.End: arena.DoEndBattle(); break;
            case WaveAction.Start: arena.StartCoroutine(arena.StartWave(cursor.Received.Generation)); break;
        }
    }
    void Tick(){if(bindings.Token==Guid.Empty || api?.NetClient.IsConnected!=true || Time.unscaledTime<nextRetry)return;
        nextRetry=Time.unscaledTime+2;
        if(!joined){send?.Invoke(HealthChannel.JoinScene,new HealthWire());return;}
        if(!producer && cursors.Values.Any(cursor=>cursor.Pending)) {
            if(cursors.Any(p=>p.Value.Pending && (!arenas.TryGetValue(p.Key,out var a) || !a))) {
                var active=SceneManager.GetActiveScene();
                if(active.handle==bindings.Handle)
                    foreach(var root in active.GetRootGameObjects())
                        foreach(var a in root.GetComponentsInChildren<BattleScene>(true))arenas[PathKey(a.transform)]=a;
            }
            foreach(var pair in cursors.ToArray())ApplyWave(pair.Key,pair.Value);
        }
        if(producer)foreach(var pair in arenas){var arena=pair.Value;if(!arena || arena.currentWave<0 || pair.Key.Length>512)continue;
            var live=arena.completed?0:1;
            if(!cursors.TryGetValue(pair.Key,out var old)||old.Received.Generation!=arena.currentWave||old.Received.Hp!=live)
                send?.Invoke(HealthChannel.Wave,new HealthWire{Key=pair.Key,Generation=arena.currentWave,Hp=live});
        }
        foreach(var p in local.ToArray()) {
            if(!p.Key || !local.ContainsKey(p.Key))continue;
            if(applied.ContainsKey(p.Key)) {
                if(slots[p.Value.key].Current is HealthWire state && state.BossPhase>1 && state.Hp>0)
                    ApplyBossPhase(p.Key,state);
                continue;
            }
            var slot=slots[p.Value.key];
            if(slot.Current is HealthWire cached)Apply(p.Key,cached);
            else if(slot.RequestDue(Time.unscaledTime)) {
                if(producer)Register(p.Key,p.Value.key,p.Value.gen);
                else send?.Invoke(HealthChannel.Register,new HealthWire { Key=p.Value.key, Hp=0 });
            }
        }
    }
    void ApplyBossPhase(HealthManager hm,HealthWire w) {
        if(w.BossPhase<=1 || !DancerProfile.Match(scene,w.Key,out var root,out _) ||
            (bossPhases.TryGetValue(root,out var phase) && phase>=w.BossPhase))return;
        var control=hm.transform.root.GetComponents<PlayMakerFSM>().FirstOrDefault(f=>f.FsmName=="Control");
        if(!control || control!.Fsm==null)return; // Tick retries after FSM initialization.
        string target=w.BossPhase switch { 2=>"Set Phase 2",3=>"Set Phase 3",_=>"Set Final Phase" };
        bossPhases[root]=w.BossPhase; // SetState can synchronously reactivate a member.
        guard.Apply(()=>control.Fsm.SetState(target));
    }
    void Apply(HealthManager hm,HealthWire w){
        bool first=!applied.TryGetValue(hm,out var rev);if(!first && rev>=w.Serial)return;
        var wasAlive=hm.hp>0;applied[hm]=w.Serial;
        guard.Apply(()=>{hm.hp=w.Hp;if(w.Hp>0){hm.SetIsDead(false);ApplyBossPhase(hm,w);return;}
            if(first){hm.SetIsDead(true);hm.gameObject.SetActive(false);return;}
            if(wasAlive){notices.Add(hm);permitted=hm;try{hm.Die(null,default,false);}finally{permitted=null;}}
        });
    }
    internal int Damage(HealthManager hm,int proposed,bool isLocal,bool nonlethal){
        if(!hm||!local.TryGetValue(hm,out var s))return proposed;
        var slot=slots[s.key];
        if(!applied.ContainsKey(hm) || slot.Current is not HealthWire w)
            return slot.FallbackHp(Time.unscaledTime,hm.hp,proposed,isLocal && guard.CanPublish,nonlethal);
        int loss=guard.Loss(hm.hp,proposed,isLocal,nonlethal);
        if(loss>0)send?.Invoke(HealthChannel.Hit,new HealthWire{EntityId=w.EntityId,Generation=s.gen,Hp=loss,Serial=++sequence,HitPhase=w.BossPhase});
        return hm.hp;
    }
    internal bool Reconcile(HealthManager hm,int? proposed=null){if(!hm||!applied.ContainsKey(hm))return false;
        var slot=local[hm];var state=slots[slot.key].Current!;if(state.Generation!=slot.gen)return false;
        if(producer && guard.CanPublish && !DancerProfile.Match(scene,slot.key,out _,out _) && proposed.HasValue && proposed.Value>0 && state.Hp>0 && proposed.Value!=state.Hp)
            send?.Invoke(HealthChannel.SetPhaseHp,new HealthWire{EntityId=state.EntityId,Generation=slot.gen,Serial=state.Serial,Hp=proposed.Value});
        hm.hp=state.Hp;return true;}
    internal bool BlockDeath(HealthManager hm)=>hm && hm!=permitted && applied.ContainsKey(hm);
    internal bool BlockDeathNotice(HealthManager hm)=>hm && applied.ContainsKey(hm) && !notices.Remove(hm);
    public void Dispose(){SceneManager.activeSceneChanged-=Changed;SceneManager.sceneUnloaded-=Unloaded;
        if(api!=null){api.ClientManager.ConnectEvent-=Connected;api.ClientManager.DisconnectEvent-=Clear;
            if(SSMP.Util.MonoBehaviourUtil.Instance)SSMP.Util.MonoBehaviourUtil.Instance.OnUpdateEvent-=Tick;}
        hooks?.Dispose();Clear();api=null;
    }
}

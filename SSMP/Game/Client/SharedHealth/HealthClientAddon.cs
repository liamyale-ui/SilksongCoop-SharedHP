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
    protected override string Name=>"SharedHP"; protected override string Version=>"2.0"; public override uint ApiVersion=>1;public override bool NeedsNetwork=>true;
    readonly EchoGuard guard=new(); readonly VisitBindings<HealthManager> bindings=new();
    Dictionary<(byte,int),HealthManager> objects=>bindings.Objects;
    readonly Dictionary<HealthManager,HealthReplica> replicas=new(); readonly HashSet<byte> groups=new();
    Guid visit=>bindings.Token; int handle=>bindings.Handle; ulong seq; float nextReady; HealthManager? permittedDeath; readonly HashSet<HealthManager> deathNotices=new(); int appliedBossPhase; HealthHooks? hooks; Action<byte>? ready; IClientApi? api;
    public override void Initialize(IClientApi a){api=a;var tx=a.NetClient.GetNetworkSender<HealthChannel>(this);var rx=a.NetClient.GetNetworkReceiver<HealthChannel>(this,_=>new PacketDataCollection<HealthWire>());
        ready=g=>tx.SendCollectionData(HealthChannel.Ready,new HealthWire{Visit=visit,Group=g});
        rx.RegisterPacketHandler<HealthWire>(HealthChannel.State,w=>{
            if(!a.NetClient.IsConnected||w.Kind!=2||w.Visit!=visit)return;
            var state=SharedHealthSnapshot.Decode(w.Payload); if(!objects.TryGetValue((w.Group,state.Member),out var hm)||!hm||!bindings.Matches(w.Visit,hm.gameObject.scene.handle))return;
            bool first=!replicas.TryGetValue(hm,out var rep);
            if(first){rep=new HealthReplica(state.Encounter,state.Member,h=>tx.SendCollectionData(HealthChannel.Hit,new HealthWire{Visit=visit,Group=w.Group,Kind=1,Amount=pendingLoss,Payload=h.Encode()}),()=>checked(++seq));replicas.Add(hm,rep);}
            var before=rep!.State;
            rep.Receive(w.Payload,()=>guard.Apply(()=>{
                hm.hp=state.Hp;
                if(state.Hp>0){
                    hm.SetIsDead(false);
                    if(w.Group==3 && state.Phase>appliedBossPhase && state.Phase>1 && (state.Phase<4 || first)) {
                        appliedBossPhase=state.Phase;
                        var root=hm.transform.root;
                        var fsm=root.GetComponents<PlayMakerFSM>().FirstOrDefault(f=>f.FsmName=="Control");
                        fsm?.Fsm.SetState(state.Phase switch {2=>"Set Phase 2",3=>"Set Phase 3",_=>"Set Final Phase"});
                    }
                    return;
                }
                if(first){hm.SetIsDead(true);hm.gameObject.SetActive(false);return;} // no replay of rewards on join
                if(before.Hp>0){
                    deathNotices.Add(hm); permittedDeath=hm;
                    try {hm.Die(null,default,false);} finally {permittedDeath=null;}
                } // member only; terminal state comes exclusively from the server
            }));
        });
        hooks=new HealthHooks(this); hooks.Install();
        SceneManager.sceneLoaded+=Loaded;SceneManager.sceneUnloaded+=Unloaded;
        a.ClientManager.ConnectEvent+=Connected;a.ClientManager.DisconnectEvent+=Clear;
        SSMP.Util.MonoBehaviourUtil.Instance.OnUpdateEvent+=Tick;
    }
    int pendingLoss;
    internal int Damage(HealthManager hm,int proposed,bool local,bool nonlethal){
        if(!hm||!replicas.TryGetValue(hm,out var rep)||hm.gameObject.scene.handle!=handle)return proposed;
        int loss=guard.Loss(hm.hp,proposed,local,nonlethal);
        if(loss>0){pendingLoss=loss;try{rep.LocalHit();}finally{pendingLoss=0;}}
        return hm.hp;
    }
    internal bool Reconcile(HealthManager hm){
        if(!hm||hm.gameObject.scene.handle!=handle||!replicas.TryGetValue(hm,out var rep))return false;
        return EchoGuard.FilterSetHp(true,rep.State.Hp,v=>hm.hp=v);
    }
    internal bool BlockDeath(HealthManager hm)=>hm && hm!=permittedDeath && hm.gameObject.scene.handle==handle && replicas.ContainsKey(hm);
    // Some special deaths notify later from PlayMaker. Consume one permit only;
    // this callback never publishes a hit or declares the encounter defeated.
    internal bool BlockDeathNotice(HealthManager hm)=>hm && replicas.ContainsKey(hm) && !deathNotices.Remove(hm);
    void Clear(){deathNotices.Clear();appliedBossPhase=0;bindings.Clear();groups.Clear();replicas.Clear();permittedDeath=null;seq=0;}
    void Connected()=>Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);
    void Unloaded(Scene s){if(s.handle==handle)Clear();}
    void Loaded(Scene s,LoadSceneMode mode){if(!HealthWire.InScene(0,s.name)&&!HealthWire.InScene(3,s.name))return;Clear();if(api?.NetClient.IsConnected!=true)return;bindings.Begin(s.handle);nextReady=0;
        var duplicate=new HashSet<(byte,int)>();
        foreach(var root in s.GetRootGameObjects())foreach(var h in root.GetComponentsInChildren<HealthManager>(true)){
            var names=new Stack<string>();for(var n=h.transform;n!=null;n=n.parent)names.Push(Uri.EscapeDataString(n.name)+"["+n.GetSiblingIndex()+"]");
            var key=Resolve(s.name,"/"+string.Join("/",names),Array.IndexOf(h.GetComponents<Component>(),h));if(!key.HasValue)continue;
            if(!objects.TryAdd(key.Value,h))duplicate.Add(key.Value);
        }
        foreach(var k in duplicate)objects.Remove(k);
        if(objects.ContainsKey((3,0))!=objects.ContainsKey((3,1))){objects.Remove((3,0));objects.Remove((3,1));}
        foreach(var k in objects.Keys)groups.Add(k.Item1);
    }
    internal static (byte,int)? Resolve(string scene,string path,int slot){
        if(HealthWire.InScene(0,scene))return (path,slot) switch{
            ("/MossBone%20Fly%20%281%29[0]",13)=>(0,0),("/MossBone%20Fly%20%282%29[0]",13)=>(1,0),
            ("/Black%20Thread%20States%20Thread%20Only%20Variant[0]/Normal%20World[0]/Bone%20Thumper[1]",12)=>(2,0),_=>null};
        if(!HealthWire.InScene(3,scene)||slot!=10)return null;
        // Root ordering of this arena is not verified at runtime. Require the unique named root and exact child.
        if(System.Text.RegularExpressions.Regex.IsMatch(path,@"^/Dancer%20Control\[\d+\]/Dancer%20A\[20\]$"))return (3,0);
        if(System.Text.RegularExpressions.Regex.IsMatch(path,@"^/Dancer%20Control\[\d+\]/Dancer%20B\[21\]$"))return (3,1);
        return null;
    }
    void Tick(){if(api?.NetClient.IsConnected!=true||visit==Guid.Empty||Time.unscaledTime<nextReady)return;nextReady=Time.unscaledTime+2;foreach(var g in groups)if(objects.Any(k=>k.Key.Item1==g && k.Value && !replicas.ContainsKey(k.Value)))ready?.Invoke(g);}
    public void Dispose(){SceneManager.sceneLoaded-=Loaded;SceneManager.sceneUnloaded-=Unloaded;if(api!=null){api.ClientManager.ConnectEvent-=Connected;api.ClientManager.DisconnectEvent-=Clear;if(SSMP.Util.MonoBehaviourUtil.Instance)SSMP.Util.MonoBehaviourUtil.Instance.OnUpdateEvent-=Tick;}hooks?.Dispose();Clear();api=null;}
}

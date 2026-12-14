using System;
using System.Collections.Generic;
using System.Linq;
using SSMP.Game.SharedHealth;
using System.Numerics;
using SSMP.Game.Settings;
using SSMP.Networking.Packet.Data;

namespace SSMP.Game.Server.SharedHealth;

// One instance per room/encounter incarnation. Only server code supplies roster,
// phase table and canonical attack damage. No Unity types or network sends here.
internal sealed class EncounterAuthority {
    readonly object gate = new();
    readonly HashSet<Guid> ready = new();
    // Retain replay windows across room re-entry until the encounter expires.
    readonly Dictionary<Guid, Window> sessions = new();
    readonly int[] phaseHp;
    readonly BigInteger[] remaining;
    readonly SharedHealthOptions options;
    readonly bool boss;
    readonly int damage;
    BigInteger units;
    int max, phase = 1;
    ulong revision = 1;
    bool defeated;
    public Guid Id { get; } = Guid.NewGuid();
    public EncounterAuthority(SharedHealthOptions options,bool boss,int damage,int members,params int[] phaseHp) {
        if (!options.Enabled || !options.IsValid() || damage<1 || members<1 || members>64 || phaseHp.Length<1 || phaseHp.Length>32 || phaseHp.Any(h=>h<1)) throw new ArgumentException("Invalid encounter configuration");
        this.options = new SharedHealthOptions { Enabled=true, BossExtraPlayerPct=options.BossExtraPlayerPct, EnemyExtraPlayerPct=options.EnemyExtraPlayerPct, PlayerCountCap=options.PlayerCountCap };
        this.boss=boss; this.damage=damage; this.phaseHp=(int[])phaseHp.Clone(); remaining=new BigInteger[members];
        SetPhaseScale(); Array.Fill(remaining,units);
    }
    int Scale(int count) => boss ? HealthScaling.ScaleBossHp(phaseHp[phase-1],count,options) : HealthScaling.ScaleEnemyHp(phaseHp[phase-1],count,options);
    void SetPhaseScale() {
        // Fixed exact denominator for every allowed roster in this phase. Changing
        // the roster changes display HP only; there is no repeated rounding.
        units=1;
        for(int n=1;n<=options.PlayerCountCap;n++) { int m=Scale(n); units=units/BigInteger.GreatestCommonDivisor(units,m)*m; }
        max=Scale(ready.Count);
    }
    public void SetReady(Guid session,bool value) {
        if(session==Guid.Empty) throw new ArgumentException(nameof(session));
        lock(gate) {
            if(value && !sessions.ContainsKey(session)) {
                if(sessions.Count>=4096) throw new InvalidOperationException("Encounter session limit reached");
                sessions.Add(session,new Window());
            }
            if(value ? !ready.Add(session) : !ready.Remove(session)) return;
            max=Scale(ready.Count); revision++;
        }
    }
    public SharedHealthSnapshot Snapshot(int member) {
        lock(gate) return new SharedHealthSnapshot(Id,member,phase,(int)((remaining[member]*max+units-1)/units),max,revision,defeated);
    }
    public bool Hit(Guid sender,SharedHealthEnvelope hit) => Hit(sender,hit,damage);
    internal bool Hit(Guid sender,SharedHealthEnvelope hit,int effectiveDamage) {
        if(effectiveDamage<1 || effectiveDamage>4096) return false;
        lock(gate) {
            int i=hit.Member;
            if(defeated || hit.Encounter!=Id || hit.Phase!=phase || (uint)i>=(uint)remaining.Length || remaining[i].IsZero || !ready.Contains(sender) || !sessions[sender].Accept(hit.Sequence)) return false;
            remaining[i]=BigInteger.Max(BigInteger.Zero,remaining[i]-units/max*effectiveDamage);
            if(remaining[i].IsZero) {
                if(phase<phaseHp.Length) {
                    phase++; SetPhaseScale();
                    // Final phase of a multi-member encounter: ONE KILLED stays down.
                    for(int j=0;j<remaining.Length;j++) if(remaining.Length==1 || phase<phaseHp.Length || !remaining[j].IsZero) remaining[j]=units;
                } else if(remaining.All(h=>h.IsZero)) defeated=true;
            }
            revision++; return true;
        }
    }
    // Producer-observed positive FSM reset on a live single-entity authority.
    // Preserve readiness and sequence windows across the reset.
    internal void ResetLivePhase(int baseHp) {
        lock(gate) { phaseHp[phase-1]=baseHp;SetPhaseScale();remaining[0]=units;revision++; }
    }
    // Session-scoped sequence (one per logical impact, across all targets).
    sealed class Window {
        ulong high, mask;
        public bool Accept(ulong s) {
            if(s==0) return false;
            if(s>high) { ulong d=s-high; mask=(d>=64 ? 0 : mask<<(int)d)|1UL; high=s; return true; }
            ulong age=high-s; if(age>=64) return false;
            ulong bit=1UL<<(int)age; if((mask&bit)!=0) return false;
            mask|=bit; return true;
        }
    }
}
// An empty roster of live entities is not an arena victory: new waves may follow.
internal sealed class SceneAuthority {
    sealed class Slot {
        public readonly Guid Id=Guid.NewGuid();
        public int Generation; public EntityRole Role; public string Key="";
        public EncounterAuthority Life=null!; public ulong Revision;
        // Only damage may intervene between a producer's observation and its reset.
        public ulong PhaseFloor;
        public void Barrier()=>PhaseFloor=++Revision;
        public int Member;
        public bool Paired;
        public HealthWire State() {
            var snapshot=Life.Snapshot(Member);
            return new HealthWire { Key=Key,EntityId=Id,Generation=Generation,Role=Role,
                Hp=snapshot.Hp,Serial=Revision,BossPhase=snapshot.Phase };
        }
    }
    readonly Dictionary<string,HealthWire> waves=new(StringComparer.Ordinal);
    public HealthWire? Wave(Guid visit,string arena,int number,bool finished) {
        if(visit==Guid.Empty || visit!=Producer || arena.Length==0 || arena.Length>512 || number<0 || number>4096)return null;
        if(waves.TryGetValue(arena,out var old) && (old.Hp==0 || number<old.Generation || (number==old.Generation && !finished)))return null;
        if(old==null && waves.Count>=256)return null;
        return waves[arena]=new HealthWire{Key=arena,Generation=number,Hp=finished?0:1,Serial=(old?.Serial??0)+1};
    }
    public HealthWire[] Waves()=>waves.Values.ToArray();
    readonly Dictionary<Guid,Slot> ids=new();
    readonly Dictionary<string,Slot> keys=new(StringComparer.Ordinal);
    readonly List<Guid> visits=new();
    readonly SharedHealthOptions options;
    readonly string scene;
    readonly Dictionary<string,EncounterAuthority> dancers=new(StringComparer.Ordinal);
    public SceneAuthority(SharedHealthOptions options,string scene="") {
        this.options=options;
        this.scene=HealthWire.Normalize(scene);
    }
    public Guid Producer=>visits.Count==0?Guid.Empty:visits[0];
    public void Join(Guid v) {
        if(v==Guid.Empty || visits.Contains(v))return;
        visits.Add(v); foreach(var s in ids.Values){s.Life.SetReady(v,true);s.Barrier();}
    }
    public void Leave(Guid v) {
        if(!visits.Remove(v))return;
        foreach(var s in ids.Values){s.Life.SetReady(v,false);s.Barrier();}
    }
    public HealthWire? Register(Guid v,string key,int gen,int hp,EntityRole role) {
        if(v==Guid.Empty || v!=Producer || key.Length==0 || key.Length>512 || hp<1 || hp>1000000 || gen<1)return null;
        if(!keys.TryGetValue(key,out var s)) {
            if(gen!=1 || keys.Count>=4096)return null;
            s=new Slot{Key=key}; keys.Add(key,s); ids.Add(s.Id,s);
        } else if(gen==s.Generation)return s.State();
        else if(s.Paired || gen!=s.Generation+1 || s.Life.Snapshot(0).Hp!=0)return null;
        s.Generation=gen;s.Role=role;
        if(DancerProfile.Match(scene,key,out var root,out int member)) {
            if(!dancers.TryGetValue(root,out var encounter)) {
                encounter=new EncounterAuthority(options,true,1,2,190,220,220,180);
                dancers.Add(root,encounter);
            }
            s.Life=encounter;
            s.Role|=EntityRole.Boss;
            s.Member=member;
            s.Paired=true;
        } else s.Life=new EncounterAuthority(options,(role&EntityRole.Boss)!=0,1,1,hp);
        foreach(var visit in visits)s.Life.SetReady(visit,true);
        s.Barrier();return s.State();
    }
    public HealthWire? Hit(Guid visit,Guid id,int generation,ulong sequence,int amount,int phase=1) {
        if(!ids.TryGetValue(id,out var s) || s.Generation!=generation ||
            !s.Life.Hit(visit,new SharedHealthEnvelope(s.Life.Id,s.Member,phase,sequence),amount))return null;
        s.Revision++;
        if(s.Paired)foreach(var other in ids.Values)
            if(other!=s && other.Life==s.Life)other.Revision++;
        return s.State();
    }
    public IEnumerable<HealthWire> Affected(HealthWire result) {
        yield return result;
        if(!ids.TryGetValue(result.EntityId,out var s) || !s.Paired)yield break;
        foreach(var other in ids.Values)
            if(other!=s && other.Life==s.Life)yield return other.State();
    }
    public HealthWire? SetPhaseHp(Guid visit,Guid id,int generation,ulong basedOn,int hp) {
        if(visit==Guid.Empty || visit!=Producer || hp<1 || hp>1000000 || !ids.TryGetValue(id,out var s) ||
            s.Paired || generation!=s.Generation || s.Life.Snapshot(0).Hp==0)return null;
        // Rebase under the room lock, once, only over recent hits in the same live phase.
        if(basedOn<s.PhaseFloor || basedOn>s.Revision || s.Revision-basedOn>64)return null;
        s.Life.ResetLivePhase(hp);
        s.Barrier();
        return s.State();
    }
    public HealthWire? Lookup(string key)=>keys.TryGetValue(key,out var s)?s.State():null;
    public HealthWire[] Snapshot()=>ids.Values.Select(s=>s.State()).ToArray();
}

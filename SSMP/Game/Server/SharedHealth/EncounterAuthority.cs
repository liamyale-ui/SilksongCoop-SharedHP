using System;
using System.Collections.Generic;
using System.Linq;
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

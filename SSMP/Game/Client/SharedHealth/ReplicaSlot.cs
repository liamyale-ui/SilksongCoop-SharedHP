using SSMP.Game.SharedHealth;

namespace SSMP.Game.Client.SharedHealth;

// Survives OnDisable, but never a change of visit. No Unity object references.
internal sealed class ReplicaSlot {
    public int Generation { get; private set; }
    public HealthWire? Current { get; private set; }
    float fallbackAt, requestAt;
    ulong revision;
    bool seenLocally;

    public void Activate(float now) {
        bool reuse=seenLocally && Current?.Hp==0 && Current.BossPhase==1;
        seenLocally=true;
        if(Generation==0 || reuse) {
            Generation++;
            Current=null;
            requestAt=now;
            fallbackAt=now+8;
        }
    }

    public bool Receive(HealthWire state,bool bound=false) {
        if(state.Serial<=revision || state.Generation<Generation)return false;
        // A snapshot for a later generation can arrive while its pooled object is absent.
        if(state.Generation!=Generation)seenLocally=bound;
        revision=state.Serial;
        Generation=state.Generation;
        Current=state;
        return true;
    }

    public bool RequestDue(float now) {
        if(Current!=null || now<requestAt)return false;
        requestAt=now+2;
        return true;
    }
    public bool AllowFallback(float now,bool localHit)=>Current==null && localHit && now>=fallbackAt;
    public int FallbackHp(float now,int hp,int proposed,bool localHit,bool nonlethal) {
        if(hp<=0 || !AllowFallback(now,localHit))return hp;
        return System.Math.Min(hp,System.Math.Max(nonlethal?1:0,proposed));
    }
}

using System;
namespace SSMP.Game.Client.SharedHealth;
internal sealed class EchoGuard {
    int depth;
    internal static bool FilterSetHp(bool bound,int authoritative,Action<int> write) {
        if(!bound)return false;
        write(authoritative); return true;
    }
    public bool CanPublish=>depth==0;
    public void Apply(Action action){depth++;try{action();}finally{depth--;}}
    public int Loss(int hp,int proposed,bool local,bool nonlethal)=>!CanPublish||!local||hp<=0?0:System.Math.Max(0,hp-System.Math.Max(nonlethal?1:0,proposed));
}

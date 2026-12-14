using SSMP.Game.SharedHealth;

namespace SSMP.Game.Client.SharedHealth;

internal enum WaveAction { Wait, Start, End }

internal sealed class WaveCursor {
    public HealthWire Received { get; private set; }=new();
    ulong applied;
    float retryAt;
    public bool Pending=>Received.Serial>applied;

    public void Receive(HealthWire state) {
        if(state.Serial<=Received.Serial)return;
        Received=state;
        retryAt=0;
    }

    // Dispatch is not acknowledgement: observe the scene again after the coroutine runs.
    public WaveAction Decide(int current,int count,bool completed,float now) {
        if(!Pending)return WaveAction.Wait;
        bool finish=Received.Hp==0;
        if(completed || (!finish && count>Received.Generation && current>=Received.Generation)) {
            applied=Received.Serial;
            return WaveAction.Wait;
        }
        if(count<=0 || (!finish && Received.Generation>=count) || now<retryAt)return WaveAction.Wait;
        retryAt=now+4;
        return finish ? WaveAction.End : WaveAction.Start;
    }
}

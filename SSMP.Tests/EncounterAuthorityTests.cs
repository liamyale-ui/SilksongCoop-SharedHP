using SSMP.Game.Settings;
using SSMP.Game.Server.SharedHealth;
using SSMP.Networking.Packet.Data;
using Xunit;

namespace SSMP.Tests;

public class EncounterAuthorityTests {
    static EncounterAuthority Make(int damage,int members,params int[] phases) => new(new SharedHealthOptions { Enabled=true },true,damage,members,phases);
    [Theory][InlineData(5,300)][InlineData(8,450)]
    public void ReorderedWireFramesConvergeWithoutEcho(int n,int expected) {
        var room=Make(1,1,100); var players=Enumerable.Range(0,n).Select(_=>Guid.NewGuid()).ToArray();
        var requests=new List<byte[]>(); var replicas=players.Select(_=> { ulong seq=0; return new HealthReplica(room.Id,0,h=>requests.Add(h.Encode()),()=>++seq); }).ToArray();
        foreach(var p in players) room.SetReady(p,true);
        var first=room.Snapshot(0).Encode(); Assert.Equal(expected,room.Snapshot(0).Max);
        foreach(var rep in replicas) { Assert.True(rep.Receive(first,rep.LocalHit)); } Assert.Empty(requests);
        foreach(var rep in replicas) {rep.LocalHit(); rep.LocalHit();} Assert.Equal(2*n,requests.Count);
        for(int j=requests.Count-1;j>=0;j--) { var hit=SharedHealthEnvelope.Decode(requests[j]); Assert.True(room.Hit(players[j/2],hit)); Assert.False(room.Hit(players[j/2],hit)); }
        var last=room.Snapshot(0).Encode(); foreach(var rep in replicas) {Assert.True(rep.Receive(last,rep.LocalHit)); Assert.False(rep.Receive(first)); Assert.False(rep.Receive(last)); Assert.Equal(expected-2*n,rep.State.Hp);} Assert.Equal(2*n,requests.Count);
    }
    [Fact] public void RosterChurnNeverHealsOrRevives() {
        var a=Make(1,1,1); var ps=Enumerable.Range(0,8).Select(_=>Guid.NewGuid()).ToArray(); foreach(var p in ps.Take(5)) a.SetReady(p,true);
        bool Hit(ulong n)=>a.Hit(ps[0],new(a.Id,0,1,n)); Assert.True(Hit(1)); Assert.Equal(2,a.Snapshot(0).Hp);
        for(int i=0;i<20;i++){foreach(var p in ps.Skip(5))a.SetReady(p,true);Assert.Equal(4,a.Snapshot(0).Hp);foreach(var p in ps.Skip(5))a.SetReady(p,false); Assert.Equal(2,a.Snapshot(0).Hp);}
        Assert.True(Hit(2));Assert.True(Hit(3));a.SetReady(ps[5],true); Assert.True(a.Snapshot(0).Defeated); Assert.Equal(0,a.Snapshot(0).Hp);
    }
    [Fact] public void PhaseResetIsNotDefeatAndBothMembersMustFall() {
        var a=Make(500,2,190,220,220,180); var p=Guid.NewGuid();a.SetReady(p,true);
        bool Hit(int i,int phase,ulong seq)=>a.Hit(p,new(a.Id,i,phase,seq));
        for(int phase=1;phase<=3;phase++){ Assert.True(Hit(0,phase,(ulong)phase)); Assert.False(Hit(0,phase,(ulong)phase)); Assert.False(a.Snapshot(0).Defeated); Assert.Equal(phase+1,a.Snapshot(1).Phase); }
        Assert.Equal(0,a.Snapshot(0).Hp); Assert.Equal(180,a.Snapshot(1).Hp); Assert.False(Hit(0,4,4)); Assert.True(Hit(1,4,5)); var terminal=a.Snapshot(1); Assert.True(terminal.Defeated);Assert.True(a.Snapshot(0).Defeated); Assert.False(Hit(1,4,5)); Assert.False(Hit(1,4,6));Assert.Equal(terminal.Revision,a.Snapshot(1).Revision);
    }
    [Fact] public void RejectWrongRoomSenderAndExpiredSequence() {
        var a=Make(1,1,100);var p=Guid.NewGuid();a.SetReady(p,true); Assert.False(a.Hit(Guid.NewGuid(),new(a.Id,0,1,2))); Assert.False(a.Hit(p,new(Guid.NewGuid(),0,1,2))); Assert.True(a.Hit(p,new(a.Id,0,1,70)));Assert.False(a.Hit(p,new(a.Id,0,1,6)));Assert.True(a.Hit(p,new(a.Id,0,1,7)));
    }
    [Fact] public void SameSessionCannotReplayAfterLeavingAndReentering() {
        var room=Make(10,1,100); var p=Guid.NewGuid();room.SetReady(p,true);
        var h=new SharedHealthEnvelope(room.Id,0,1,1);Assert.True(room.Hit(p,h));room.SetReady(p,false);
        Assert.False(room.Hit(p,new(room.Id,0,1,2)));room.SetReady(p,true);Assert.False(room.Hit(p,h));Assert.Equal(90,room.Snapshot(0).Hp);
    }
    [Fact] public void FramesAreStrictlyTypedAndLengthBounded(){var a=Make(1,1,10);var s=a.Snapshot(0).Encode();Assert.Throws<InvalidDataException>(()=>SharedHealthEnvelope.Decode(s));Assert.Throws<InvalidDataException>(()=>SharedHealthSnapshot.Decode(s[..^1]));s[0]=99;Assert.Throws<InvalidDataException>(()=>SharedHealthSnapshot.Decode(s));}
}

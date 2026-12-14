using SSMP.Game.Client.SharedHealth;
using SSMP.Game.Server.SharedHealth;
using SSMP.Game.Settings;
using SSMP.Game.SharedHealth;
using Xunit;

namespace SSMP.Tests;

public class SharedHealthRecoveryTests {
    readonly Guid host = Guid.NewGuid();
    readonly SharedHealthOptions options = new() { Enabled=true, BossExtraPlayerPct=0, EnemyExtraPlayerPct=0 };

    [Fact] public void LiveGenerationCannotBeReplacedEvenByProducer() {
        var room = new SceneAuthority(options);
        room.Join(host);
        var boss = room.Register(host,"boss",1,50,EntityRole.Boss)!;
        room.Hit(host,boss.EntityId,1,1,12);
        Assert.Null(room.Register(host,"boss",2,50,EntityRole.Boss));
        Assert.Equal(38,room.Register(host,"boss",1,50,EntityRole.Boss)!.Hp);
    }

    [Fact] public void TemporaryHideKeepsGenerationUntilServerDeath() {
        var slot = new ReplicaSlot();
        slot.Activate(0);
        slot.Receive(new HealthWire { Generation=1, Serial=1, Hp=38 });
        slot.Activate(2);
        Assert.Equal(1,slot.Generation);
        Assert.Equal(38,slot.Current!.Hp);
        slot.Receive(new HealthWire { Generation=1, Serial=2, Hp=0 });
        slot.Activate(3);
        slot.Activate(4);
        Assert.Equal(2,slot.Generation);
        Assert.Null(slot.Current);
    }

    [Theory, InlineData(true), InlineData(false)]
    public void DynamicActivationUsesFirstSnapshotRegardlessOfArrivalOrder(bool before) {
        var slot = new ReplicaSlot();
        if(before) slot.Activate(0);
        slot.Receive(new HealthWire { Generation=4, Serial=8, Hp=12 });
        if(!before) slot.Activate(2);
        Assert.False(slot.Receive(new HealthWire { Generation=1, Serial=2, Hp=0 }));
        Assert.Equal(4,slot.Generation);
        Assert.Equal(12,slot.Current!.Hp);
    }

    [Fact] public void MissingInitialStateRetriesThenAllowsOnlyLocalDamageUntilBound() {
        var slot = new ReplicaSlot();
        slot.Activate(10);
        Assert.False(slot.AllowFallback(11,true));
        Assert.True(slot.RequestDue(12));
        Assert.False(slot.RequestDue(12));
        slot.Activate(13);
        Assert.True(slot.RequestDue(14));
        Assert.True(slot.AllowFallback(18,true));
        Assert.False(slot.AllowFallback(18,false));
        slot.Receive(new HealthWire { Generation=2, Serial=3, Hp=9 });
        Assert.False(slot.AllowFallback(20,true));
        Assert.False(slot.RequestDue(21));
    }

    [Fact] public void DeadRosterBeforeFirstActivationDoesNotSpawnAnotherLife() {
        var slot=new ReplicaSlot();
        slot.Receive(new HealthWire { Generation=3, Serial=7, Hp=0 });
        slot.Activate(5);
        Assert.Equal(3,slot.Generation);
        Assert.Equal(0,slot.Current!.Hp);
    }

    [Fact] public void DelayedArenaRetriesUntilObservedAndNeverRewinds() {
        var cursor=new WaveCursor();
        cursor.Receive(new HealthWire { Serial=2, Generation=3, Hp=1 });
        Assert.Equal(WaveAction.Wait,cursor.Decide(0,0,false,0));
        Assert.True(cursor.Pending);
        cursor.Receive(new HealthWire { Serial=1, Generation=1, Hp=1 });
        Assert.Equal(WaveAction.Start,cursor.Decide(0,4,false,2));
        Assert.Equal(WaveAction.Wait,cursor.Decide(0,4,false,3));
        Assert.Equal(WaveAction.Start,cursor.Decide(0,4,false,8));
        Assert.Equal(WaveAction.Wait,cursor.Decide(3,4,false,9));
        Assert.False(cursor.Pending);
        cursor.Receive(new HealthWire { Serial=3, Generation=3, Hp=0 });
        Assert.Equal(WaveAction.End,cursor.Decide(3,4,false,10));
        cursor.Decide(3,4,true,11);
        Assert.False(cursor.Pending);
    }

    [Fact] public void StalePhaseRequestRetriesOnceAcrossDamageButNotAnotherPhase() {
        var room=new SceneAuthority(options);
        room.Join(host);
        var boss=room.Register(host,"boss",1,80,EntityRole.Boss)!;
        room.Hit(host,boss.EntityId,1,1,5);
        var phase=room.SetPhaseHp(host,boss.EntityId,1,boss.Serial,50);
        Assert.NotNull(phase);
        Assert.Equal(50,phase.Hp);
        Assert.Equal(45,room.Hit(host,boss.EntityId,1,2,5)!.Hp);
        Assert.Null(room.SetPhaseHp(host,boss.EntityId,1,boss.Serial,50));
        Assert.Null(room.SetPhaseHp(host,boss.EntityId,1,ulong.MaxValue,90));
        Assert.Equal(45,room.Lookup("boss")!.Hp);
    }

    const string Left="Dancer%20Control[0]/Dancer%20A[0]:0";
    const string Right="Dancer%20Control[0]/Dancer%20B[0]:0";

    [Fact] public void DynamicDancersSharePhasesAndFinalMemberSurvives() {
        var room=new SceneAuthority(options,"Cog_Dancers_Boss");
        room.Join(host);
        var a=room.Register(host,Left,1,190,EntityRole.Boss)!;
        var b=room.Register(host,Right,1,190,EntityRole.Boss)!;
        var extra=room.Register(host,"minion",1,10,EntityRole.Minion)!;
        for(int phase=1;phase<=3;phase++) {
            var hit=room.Hit(host,a.EntityId,1,(ulong)phase,500,phase)!;
            var members=room.Affected(hit).ToArray();
            Assert.Equal(2,members.Length);
            Assert.All(members,m=>Assert.Equal(phase+1,m.BossPhase));
            Assert.Null(room.Hit(host,b.EntityId,1,20,1,phase));
            Assert.Equal(phase==3?0:220,hit.Hp);
        }
        room.Join(Guid.NewGuid());
        Assert.Equal(0,room.Lookup(Left)!.Hp);
        Assert.Equal(180,room.Lookup(Right)!.Hp);
        Assert.Null(room.Register(host,Left,2,190,EntityRole.Boss));
        Assert.Null(room.SetPhaseHp(host,b.EntityId,1,room.Lookup(Right)!.Serial,220));
        Assert.Equal(0,room.Hit(host,b.EntityId,1,4,180,4)!.Hp);
        Assert.Equal(10,room.Lookup(extra.Key)!.Hp);
    }

    [Fact] public void PhaseSurvivesWireAndUnrelatedScenesStayIndependent() {
        var room=new SceneAuthority(options,"Other");
        room.Join(host);
        var a=room.Register(host,Left,1,12,EntityRole.Boss)!;
        Assert.Equal(0,room.Hit(host,a.EntityId,1,1,12)!.Hp);
        var packet=new SSMP.Networking.Packet.Packet();
        var original=new HealthWire { Key=Right, BossPhase=3 };
        original.WriteData(packet);
        var copy=new HealthWire();
        copy.ReadData(new SSMP.Networking.Packet.Packet(packet.ToArray()));
        Assert.Equal(3,copy.BossPhase);
        Assert.Equal(Right,copy.Key);
    }

    [Fact] public void DancerDeathIsTerminalForThatMemberEvenOnReactivation() {
        var slot=new ReplicaSlot();
        slot.Activate(0);
        slot.Receive(new HealthWire { Generation=1, Serial=4, Hp=0, BossPhase=4 });
        slot.Activate(8);
        Assert.Equal(1,slot.Generation);
        Assert.Equal(0,slot.Current!.Hp);
    }

    [Fact] public void ResetCannotCrossRosterChangeDeathOrPoolReuse() {
        var room=new SceneAuthority(options);
        room.Join(host);
        var a=room.Register(host,"a",1,10,EntityRole.Boss)!;
        room.Join(Guid.NewGuid());
        Assert.Null(room.SetPhaseHp(host,a.EntityId,1,a.Serial,80));
        var dead=room.Hit(host,a.EntityId,1,1,10)!;
        Assert.Null(room.SetPhaseHp(host,a.EntityId,1,dead.Serial,80));
        var next=room.Register(host,"a",2,12,EntityRole.Boss)!;
        Assert.Null(room.SetPhaseHp(host,a.EntityId,1,next.Serial,80));
        Assert.Equal(12,room.Lookup("a")!.Hp);
    }

    [Fact] public void MissedPoolLifeIsNotSkippedWhenFirstSeenDead() {
        var slot=new ReplicaSlot();
        slot.Activate(0);
        slot.Receive(new HealthWire { Generation=1, Serial=1, Hp=0 });
        slot.Receive(new HealthWire { Generation=2, Serial=3, Hp=0 });
        slot.Activate(5);
        Assert.Equal(2,slot.Generation);
        Assert.Equal(0,slot.Current!.Hp);
    }

    [Fact] public void BoundLateLifeCanBeReusedAfterItsOwnDeath() {
        var slot=new ReplicaSlot();
        slot.Activate(0);
        slot.Receive(new HealthWire { Generation=4, Serial=7, Hp=12 },true);
        slot.Receive(new HealthWire { Generation=4, Serial=8, Hp=0 },true);
        slot.Activate(5);
        Assert.Equal(5,slot.Generation);
        Assert.Null(slot.Current);
    }

    [Fact] public void RetryCanRecoverAProducerBehindThePoolWithoutResettingHp() {
        var room=new SceneAuthority(options);
        room.Join(host);
        var first=room.Register(host,"pool",1,10,EntityRole.WaveMember)!;
        room.Hit(host,first.EntityId,1,1,10);
        var second=room.Register(host,"pool",2,20,EntityRole.WaveMember)!;
        room.Hit(host,second.EntityId,2,2,5);
        Assert.Null(room.Register(host,"pool",1,99,EntityRole.WaveMember));
        var slot=new ReplicaSlot();
        slot.Activate(0);
        Assert.True(slot.Receive(room.Lookup("pool")!,true));
        Assert.Equal(2,slot.Generation);
        Assert.Equal(15,slot.Current!.Hp);
        Assert.False(slot.AllowFallback(12,true));
    }

    [Fact] public void FallbackRespectsNonlethalAndRemoteScope() {
        var slot=new ReplicaSlot();
        slot.Activate(0);
        Assert.Equal(1,slot.FallbackHp(9,5,-10,true,true));
        Assert.Equal(5,slot.FallbackHp(9,5,-10,false,false));
        Assert.Equal(5,slot.FallbackHp(3,5,0,true,false));
        Assert.Equal(0,slot.FallbackHp(9,5,0,true,false));
    }
}

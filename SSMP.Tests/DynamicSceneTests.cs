using SSMP.Game.Server.SharedHealth;
using SSMP.Game.Settings;
using SSMP.Game.SharedHealth;
using Xunit;
namespace SSMP.Tests;

public class DynamicSceneTests {
    readonly SceneAuthority room = new(new SharedHealthOptions { Enabled=true, BossExtraPlayerPct=0, EnemyExtraPlayerPct=0 });
    readonly Guid host = Guid.NewGuid(), guest = Guid.NewGuid();
    HealthWire Spawn(string key, int gen, int hp, EntityRole role) {
        room.Join(host);
        return room.Register(host,key,gen,hp,role)!;
    }
    [Fact] public void SoloBossDeathIsCanonicalAndReplayIsIgnored() {
        var boss=Spawn("boss",1,10,EntityRole.Boss);
        room.Join(guest);
        Assert.Null(room.Register(guest,"imposter",1,99,EntityRole.Boss));
        Assert.Equal(6,room.Hit(guest,boss.EntityId,1,1,4)!.Hp);
        Assert.Null(room.Hit(guest,boss.EntityId,1,1,4));
        Assert.Equal(0,room.Hit(host,boss.EntityId,1,1,6)!.Hp);
    }
    [Fact] public void PeriodicSummonsHaveIndependentLives() {
        var boss=Spawn("mother",1,100,EntityRole.Boss);
        for(int i=0;i<3;i++) {
            var child=Spawn("add/"+i,1,5,EntityRole.Minion);
            Assert.Equal(0,room.Hit(host,child.EntityId,1,1,5)!.Hp);
        }
        Assert.Equal(100,room.Snapshot().Single(s=>s.EntityId==boss.EntityId).Hp);
    }
    [Fact] public void EmptyWaveCanSpawnAgainAndOldGenerationCannotBeHit() {
        var first=Spawn("pool/slot",1,4,EntityRole.WaveMember);
        Assert.Equal(0,room.Hit(host,first.EntityId,1,1,4)!.Hp);
        var second=Spawn("pool/slot",2,9,EntityRole.WaveMember);
        Assert.Equal(first.EntityId,second.EntityId);
        Assert.Null(room.Hit(host,first.EntityId,1,2,4));
        Assert.Equal(7,room.Hit(host,second.EntityId,2,2,2)!.Hp);
    }
    [Fact] public void WireRoundTripPreservesVisitGenerationRoleAndRevision() {
        var w=Spawn("Moss%20Mother/child[2]",1,21,EntityRole.Minion|EntityRole.WaveMember).For(host);
        w.Scene=HealthWire.Normalize(" Moss_Grotto ");var packet=new SSMP.Networking.Packet.Packet();
        w.WriteData(packet);var copy=new HealthWire();copy.ReadData(new SSMP.Networking.Packet.Packet(packet.ToArray()));
        Assert.Equal("MOSS_GROTTO",copy.Scene);Assert.Equal(w.Key,copy.Key);Assert.Equal(w.Visit,copy.Visit);
        Assert.Equal(w.EntityId,copy.EntityId);Assert.Equal(w.Generation,copy.Generation);
        Assert.Equal(w.Serial,copy.Serial);Assert.Equal(w.Role,copy.Role);Assert.Equal(w.Hp,copy.Hp);
    }
    [Fact] public void ScriptedPhaseChangeIsProducerOnlyAndCannotReviveTheDead() {
        var boss=Spawn("boss",1,50,EntityRole.Boss);room.Join(guest);
        var damaged=room.Hit(host,boss.EntityId,1,1,4)!;
        Assert.Null(room.SetPhaseHp(guest,boss.EntityId,1,damaged.Serial,40));
        var phase=room.SetPhaseHp(host,boss.EntityId,1,damaged.Serial,40)!; Assert.Equal(40,phase.Hp);
        Assert.Null(room.Hit(host,boss.EntityId,1,1,5));
        var dead=room.Hit(host,boss.EntityId,1,2,40)!;
        Assert.Null(room.SetPhaseHp(host,boss.EntityId,1,dead.Serial,40));
    }
    [Fact] public void NewProducerCannotBeImpersonatedByFormerVisit() {
        var s=Spawn("slot",1,12,EntityRole.None);room.Join(guest);room.Leave(host);
        Assert.Null(room.Register(host,"rogue",1,12,EntityRole.None));
        Assert.NotNull(room.Register(guest,"new",1,12,EntityRole.None));
        Assert.Null(room.Hit(host,s.EntityId,1,1,3));
    }
    [Fact] public void WaveCursorFollowsProducerNotTheLastEnemy() {
        var first=Spawn("slot",1,1,EntityRole.WaveMember);room.Wave(host,"arena",0,false);
        room.Hit(host,first.EntityId,1,1,1);Assert.Equal(1,room.Waves().Single().Hp);
        room.Wave(host,"arena",1,false);room.Join(guest);Assert.Equal(1,room.Waves().Single().Generation);
        Assert.Null(room.Wave(guest,"arena",1,true));Assert.Equal(0,room.Wave(host,"arena",1,true)!.Hp);
        Assert.Null(room.Wave(host,"arena",0,false));
    }
    [Fact] public void LateJoinReceivesDeadAndPartlyDamagedLiveEntities() {
        var a=Spawn("left",1,12,EntityRole.None);var b=Spawn("right",1,12,EntityRole.None);
        room.Hit(host,a.EntityId,1,1,12);room.Hit(host,b.EntityId,1,2,5);room.Join(guest);
        var states=room.Snapshot(); Assert.Equal(2,states.Length);
        Assert.Equal(0,states.Single(s=>s.EntityId==a.EntityId).Hp);
        Assert.Equal(7,states.Single(s=>s.EntityId==b.EntityId).Hp);
    }
}

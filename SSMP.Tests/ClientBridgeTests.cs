using SSMP.Game.Client.SharedHealth;
using Xunit;
namespace SSMP.Tests;
public class ClientBridgeTests {
 [Theory][InlineData(0)][InlineData(220)] public void BoundSetHpUsesOnlyAuthority(int canonical){int value=999;Assert.True(EchoGuard.FilterSetHp(true,canonical,x=>value=x));Assert.Equal(canonical,value);Assert.False(EchoGuard.FilterSetHp(false,10,x=>value=x));Assert.Equal(canonical,value);}
 [Fact] public void SceneChangeInvalidatesOldTokenAndReleasesBindings(){var b=new VisitBindings<object>();b.Begin(-84780);var v=b.Token;b.Objects.Add(("slot",1),new object());b.Begin(-212120);Assert.Empty(b.Objects);Assert.False(b.Matches(v,-84780));Assert.False(b.Matches(v,-212120));Assert.True(b.Matches(b.Token,-212120));b.Clear();Assert.False(b.Matches(Guid.Empty,0));}
 [Fact] public void ApplyingRemoteHpCannotGenerateEffectiveLoss(){var g=new EchoGuard();g.Apply(()=>Assert.Equal(0,g.Loss(12,0,true,false)));Assert.Equal(12,g.Loss(12,0,true,false));}
 [Fact] public void RemoteScopeBlocksNestedHitsAndRestoresAfterException(){var g=new EchoGuard(); Assert.Throws<FormatException>(()=>g.Apply(()=>g.Apply(()=>{Assert.False(g.CanPublish);throw new FormatException();}))); Assert.True(g.CanPublish);}
 [Theory][InlineData(12,8,true,false,4)][InlineData(12,12,true,false,0)][InlineData(12,-4,true,true,11)][InlineData(12,8,false,false,0)] public void EffectiveLoss(int hp,int next,bool local,bool nonlethal,int expected)=>Assert.Equal(expected,new EchoGuard().Loss(hp,next,local,nonlethal));
}

using SSMP.Game.Client;
using Xunit;

namespace SSMP.Tests;

public class MaskDamageTests {
    [Theory]
    [InlineData(-1, true, -1)]
    [InlineData(0, true, 0)]
    [InlineData(1, true, 1)]
    [InlineData(2, true, 1)]
    [InlineData(3, true, 1)]
    [InlineData(int.MaxValue, true, 1)]
    [InlineData(2, false, 2)]
    public void LimitsOnlyMultiMaskHits(int amount, bool enabled, int expected) =>
        Assert.Equal(expected, MaskDamage.Limit(amount, enabled));
}

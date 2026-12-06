using SSMP.Game.Settings;
using SSMP.Game.Server.SharedHealth;
using Xunit;

namespace SSMP.Tests;

public class HealthScalingTests
{
	[Fact]
	public void ScaleBossHp_WithOnePlayer_ReturnsBaseHp()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 12 };
		int result = HealthScaling.ScaleBossHp(100, 1, options);
		Assert.Equal(100, result);
	}

	[Fact]
	public void ScaleBossHp_WithFivePlayers_ApppliesScaling()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 12 };
		int result = HealthScaling.ScaleBossHp(100, 5, options);
		// 100 * (100 + 50 * 4) / 100 = 100 * 300 / 100 = 300
		Assert.Equal(300, result);
	}

	[Fact]
	public void ScaleBossHp_WithEightPlayers_ApppliesScaling()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 12 };
		int result = HealthScaling.ScaleBossHp(100, 8, options);
		// 100 * (100 + 50 * 7) / 100 = 100 * 450 / 100 = 450
		Assert.Equal(450, result);
	}

	[Fact]
	public void ScaleBossHp_CapsAtPlayerCountCap()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 5 };
		int result = HealthScaling.ScaleBossHp(100, 20, options);
		// Cap at 5: 100 * (100 + 50 * 4) / 100 = 300
		Assert.Equal(300, result);
	}

	[Fact]
	public void ScaleEnemyHp_WithOnePlayer_ReturnsBaseHp()
	{
		var options = new SharedHealthOptions { Enabled = false, EnemyExtraPlayerPct = 20, PlayerCountCap = 12 };
		int result = HealthScaling.ScaleEnemyHp(50, 1, options);
		Assert.Equal(50, result);
	}

	[Fact]
	public void ScaleEnemyHp_WithThreePlayers_ApppliesScaling()
	{
		var options = new SharedHealthOptions { Enabled = false, EnemyExtraPlayerPct = 20, PlayerCountCap = 12 };
		int result = HealthScaling.ScaleEnemyHp(50, 3, options);
		// 50 * (100 + 20 * 2) / 100 = 50 * 140 / 100 = 70
		Assert.Equal(70, result);
	}

	[Fact]
	public void GetScalingFraction_ReturnsCorrectFraction()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 12 };
		var (num, den) = HealthScaling.GetScalingFraction(3, options);
		// 100 + 50 * 2 = 200, denominator = 100
		Assert.Equal(200, num);
		Assert.Equal(100, den);
	}

	[Fact]
	public void ScaleBossHp_ThrowsOnNegativeBaseHp()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 12 };
		Assert.Throws<ArgumentOutOfRangeException>(() => HealthScaling.ScaleBossHp(-1, 1, options));
	}

	[Fact]
	public void ScaleBossHp_ThrowsOnNegativePlayerCount()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 50, PlayerCountCap = 12 };
		Assert.Throws<ArgumentOutOfRangeException>(() => HealthScaling.ScaleBossHp(100, -1, options));
	}

	[Fact]
	public void ScaleBossHp_ThrowsOnInvalidOptions()
	{
		var options = new SharedHealthOptions { Enabled = false, BossExtraPlayerPct = 2000, PlayerCountCap = 12 };
		Assert.Throws<InvalidOperationException>(() => HealthScaling.ScaleBossHp(100, 1, options));
	}
}

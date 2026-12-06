using SSMP.Game.Settings;
using Xunit;

namespace SSMP.Tests;

public class SharedHealthOptionsTests
{
	[Fact]
	public void Default_Enabled_IsFalse()
	{
		var options = new SharedHealthOptions();
		Assert.False(options.Enabled);
	}

	[Fact]
	public void Default_BossExtraPlayerPct_Is50()
	{
		var options = new SharedHealthOptions();
		Assert.Equal(50, options.BossExtraPlayerPct);
	}

	[Fact]
	public void Default_EnemyExtraPlayerPct_Is20()
	{
		var options = new SharedHealthOptions();
		Assert.Equal(20, options.EnemyExtraPlayerPct);
	}

	[Fact]
	public void Default_PlayerCountCap_Is12()
	{
		var options = new SharedHealthOptions();
		Assert.Equal(12, options.PlayerCountCap);
	}

	[Fact]
	public void Default_RosterGraceSeconds_Is5()
	{
		var options = new SharedHealthOptions();
		Assert.Equal(5, options.RosterGraceSeconds);
	}

	[Fact]
	public void IsValid_ReturnsTrue_ForDefaults()
	{
		var options = new SharedHealthOptions();
		Assert.True(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenBossExtraPlayerPctTooHigh()
	{
		var options = new SharedHealthOptions { BossExtraPlayerPct = 1001 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenBossExtraPlayerPctNegative()
	{
		var options = new SharedHealthOptions { BossExtraPlayerPct = -1 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenEnemyExtraPlayerPctTooHigh()
	{
		var options = new SharedHealthOptions { EnemyExtraPlayerPct = 1001 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenPlayerCountCapTooLow()
	{
		var options = new SharedHealthOptions { PlayerCountCap = 0 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenPlayerCountCapTooHigh()
	{
		var options = new SharedHealthOptions { PlayerCountCap = 101 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenRosterGraceSecondsNegative()
	{
		var options = new SharedHealthOptions { RosterGraceSeconds = -1 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsFalse_WhenRosterGraceSecondsTooHigh()
	{
		var options = new SharedHealthOptions { RosterGraceSeconds = 61 };
		Assert.False(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsTrue_ForBoundaryValues()
	{
		var options = new SharedHealthOptions
		{
			BossExtraPlayerPct = 0,
			EnemyExtraPlayerPct = 0,
			PlayerCountCap = 1,
			RosterGraceSeconds = 0
		};
		Assert.True(options.IsValid());
	}

	[Fact]
	public void IsValid_ReturnsTrue_ForMaxBoundaryValues()
	{
		var options = new SharedHealthOptions
		{
			BossExtraPlayerPct = 1000,
			EnemyExtraPlayerPct = 1000,
			PlayerCountCap = 100,
			RosterGraceSeconds = 60
		};
		Assert.True(options.IsValid());
	}
}

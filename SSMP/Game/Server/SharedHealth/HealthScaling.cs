using System;
using SSMP.Game.Settings;

namespace SSMP.Game.Server.SharedHealth;

/// <summary>
/// Computes scaled HP for encounters based on player count.
/// Uses the formula from the design: maxHP = ceil(baseHP × (100 + extraPct × (min(max(1,N), cap) − 1)) / 100).
/// </summary>
public static class HealthScaling
{
	/// <summary>
	/// Scales boss HP based on the number of ready players.
	/// </summary>
	/// <param name="baseHp">Base HP from the encounter catalog for the current phase.</param>
	/// <param name="playerCount">Number of unique ready players in the room.</param>
	/// <param name="options">Shared health configuration options.</param>
	/// <returns>Scaled maximum HP.</returns>
	public static int ScaleBossHp(int baseHp, int playerCount, SharedHealthOptions options)
	{
		if (baseHp < 0)
			throw new ArgumentOutOfRangeException(nameof(baseHp), "Base HP must be non-negative.");
		if (playerCount < 0)
			throw new ArgumentOutOfRangeException(nameof(playerCount), "Player count must be non-negative.");
		if (!options.IsValid())
			throw new InvalidOperationException("SharedHealthOptions are invalid.");

		int effectivePlayers = System.Math.Max(1, System.Math.Min(playerCount, options.PlayerCountCap));
		int multiplier = options.BossExtraPlayerPct * (effectivePlayers - 1);
		return (int)System.Math.Min(int.MaxValue, ((long)baseHp * (100 + multiplier) + 99) / 100);
	}

	/// <summary>
	/// Scales enemy HP based on the number of ready players.
	/// </summary>
	public static int ScaleEnemyHp(int baseHp, int playerCount, SharedHealthOptions options)
	{
		if (baseHp < 0)
			throw new ArgumentOutOfRangeException(nameof(baseHp), "Base HP must be non-negative.");
		if (playerCount < 0)
			throw new ArgumentOutOfRangeException(nameof(playerCount), "Player count must be non-negative.");
		if (!options.IsValid())
			throw new InvalidOperationException("SharedHealthOptions are invalid.");

		int effectivePlayers = System.Math.Max(1, System.Math.Min(playerCount, options.PlayerCountCap));
		int multiplier = options.EnemyExtraPlayerPct * (effectivePlayers - 1);
		return (int)System.Math.Min(int.MaxValue, ((long)baseHp * (100 + multiplier) + 99) / 100);
	}

	/// <summary>
	/// Computes the scaling factor as a fraction (numerator, denominator=100).
	/// Used to maintain high-precision damage fractions independent of rounded HP.
	/// </summary>
	public static (int numerator, int denominator) GetScalingFraction(int playerCount, SharedHealthOptions options)
	{
		int effectivePlayers = System.Math.Max(1, System.Math.Min(playerCount, options.PlayerCountCap));
		return (100 + options.BossExtraPlayerPct * (effectivePlayers - 1), 100);
	}
}

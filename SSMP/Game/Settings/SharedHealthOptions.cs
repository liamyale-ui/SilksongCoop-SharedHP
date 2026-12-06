using System;

namespace SSMP.Game.Settings;

/// <summary>
/// Configuration options for the shared health system.
/// Server-only settings, not exposed via ServerSettingsUpdate reflection.
/// </summary>
public class SharedHealthOptions
{
	/// <summary>
	/// Whether the shared health system is enabled.
	/// Default: false (opt-in disabled per authorization).
	/// </summary>
	public bool Enabled { get; set; } = false;

	/// <summary>
	/// Percentage bonus HP for bosses per additional player beyond 1.
	/// Example: 50 means +50% HP per extra player.
	/// </summary>
	public int BossExtraPlayerPct { get; set; } = 50;

	/// <summary>
	/// Percentage bonus HP for regular enemies per additional player beyond 1.
	/// </summary>
	public int EnemyExtraPlayerPct { get; set; } = 20;

	/// <summary>
	/// Maximum number of players to consider for HP scaling.
	/// Does not limit room admission; only caps the multiplier.
	/// </summary>
	public int PlayerCountCap { get; set; } = 12;

	/// <summary>
	/// Grace period in seconds to wait for players before processing encounter.
	/// Prevents premature scaling if players join slowly.
	/// </summary>
	public int RosterGraceSeconds { get; set; } = 5;

	/// <summary>
	/// Validates that all properties are within acceptable ranges.
	/// </summary>
	public bool IsValid()
	{
		if (BossExtraPlayerPct < 0 || BossExtraPlayerPct > 1000)
			return false;
		if (EnemyExtraPlayerPct < 0 || EnemyExtraPlayerPct > 1000)
			return false;
		if (PlayerCountCap < 1 || PlayerCountCap > 100)
			return false;
		if (RosterGraceSeconds < 0 || RosterGraceSeconds > 60)
			return false;
		return true;
	}
}

namespace SSMP.Game.Client;

internal static class MaskDamage {
    internal static int Limit(int amount, bool enabled) => enabled && amount > 1 ? 1 : amount;
}

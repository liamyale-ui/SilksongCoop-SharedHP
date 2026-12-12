using System;
using BepInEx.Configuration;
using GlobalEnums;
using HarmonyLib;
using SSMP.Game.Client;
using UnityEngine;

namespace SSMP.Hooks;

internal static class HornetDamageCap {
    private static readonly Harmony Patcher = new("ssmp.gameplay.one-mask");
    private static ConfigEntry<bool>? enabled;

    internal static void Install(ConfigEntry<bool> setting) {
        enabled = setting;
        var method = AccessTools.DeclaredMethod(typeof(HeroController), nameof(HeroController.TakeDamage),
            new[] { typeof(GameObject), typeof(CollisionSide), typeof(int), typeof(HazardType), typeof(DamagePropertyFlags), typeof(bool) });
        if (method == null) throw new MissingMethodException("HeroController.TakeDamage signature not found");
        Patcher.Patch(method, prefix: new HarmonyMethod(typeof(HornetDamageCap), nameof(Prefix)));
    }

    private static void Prefix(ref int damageAmount) =>
        damageAmount = MaskDamage.Limit(damageAmount, enabled?.Value == true);

    internal static void Remove() {
        Patcher.UnpatchSelf();
        enabled = null;
    }
}

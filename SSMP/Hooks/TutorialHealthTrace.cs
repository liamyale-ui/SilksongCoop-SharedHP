using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using UnityEngine;
using UnityEngine.SceneManagement;
using HutongGames.PlayMaker.Actions;

namespace SSMP.Hooks;

// Temporary, client-only observer. No polling, saved data, network calls or game-state writes.
internal sealed class TutorialHealthTrace : IDisposable {
    private const string SceneName = "Tut_01";
    private readonly ManualLogSource _log;
    private readonly List<ILHook> _hooks = new();
    private int _load;
    private bool _reportedError;
    internal TutorialHealthTrace(ManualLogSource log) => _log = log;

    internal void Install() {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        try {
            foreach (var m in typeof(HealthManager).GetMethods(flags)) {
                var n = m.Name;
                if (!(n is "TakeDamage" or "ApplyExtraDamage" or "AddHP" or "RefillHP" or "SendDeathEvent" || (n == "Die" && m.GetParameters().Length == 8))) continue;
                var tag = n == "ApplyExtraDamage" ? n + ":" + m.GetParameters()[0].ParameterType.Name : n;
                _hooks.Add(new ILHook(m, il => {
                    var c = new ILCursor(il);
                    c.Emit(OpCodes.Ldarg_0);
                    c.EmitDelegate<Action<HealthManager>>(hm => Observe(hm, tag));
                }));
            }
            // Observe the target already resolved by the original action. Leave it on the stack
            // for the original stloc; do not resolve an FSM variable twice or invoke Finish ourselves.
            _hooks.Add(new ILHook(typeof(SetHP).GetMethod(nameof(SetHP.OnEnter), flags)!, il => {
                var c = new ILCursor(il);
                if (!c.TryGotoNext(MoveType.After, i => i.OpCode == OpCodes.Callvirt &&
                    i.Operand is GenericInstanceMethod g && g.Name == "GetComponent" &&
                    g.GenericArguments.Count == 1 && g.GenericArguments[0].FullName == typeof(HealthManager).FullName))
                    throw new InvalidOperationException("SetHP target lookup differs from the inspected build");
                c.Emit(OpCodes.Dup);
                c.EmitDelegate<Action<HealthManager>>(hm => Observe(hm, "SetHP.OnEnter"));
            }));
            SceneManager.sceneLoaded += Loaded;
            _log.LogInfo("[SSMP-HPTRACE] armed: Tut_01 only; events report pre-mutation HP");
        } catch (Exception ex) {
            Dispose();
            _log.LogWarning("[SSMP-HPTRACE] disabled: " + ex.Message);
        }
    }

    private void Loaded(Scene scene, LoadSceneMode mode) {
        if (scene.name != SceneName) return;
        try {
            _load++;
            _log.LogInfo($"[SSMP-HPTRACE] LOAD visit={_load} scene={scene.name} handle={scene.handle}");
            foreach (var root in scene.GetRootGameObjects())
                foreach (var hm in root.GetComponentsInChildren<HealthManager>(true)) Observe(hm, "inventory");
        } catch (Exception ex) { ReportOnce(ex); }
    }

    private void Observe(HealthManager hm, string kind) {
        try {
            if (!hm || hm.gameObject.scene.name != SceneName) return;
            var path = new Stack<string>();
            for (var node = hm.transform; node != null; node = node.parent)
                path.Push($"{Uri.EscapeDataString(node.name)}[{node.GetSiblingIndex()}]");
            var slot = Array.IndexOf(hm.GetComponents<Component>(), hm);
            _log.LogInfo($"[SSMP-HPTRACE] {kind} scene={SceneName} handle={hm.gameObject.scene.handle} path=/{string.Join("/", path)} component=HealthManager slot={slot} hp={hm.hp}");
        } catch (Exception ex) { ReportOnce(ex); }
    }

    private void ReportOnce(Exception ex) {
        if (_reportedError) return;
        _reportedError = true;
        _log.LogWarning("[SSMP-HPTRACE] observation failed: " + ex.Message);
    }

    public void Dispose() {
        SceneManager.sceneLoaded -= Loaded;
        for (var i = _hooks.Count - 1; i >= 0; i--) _hooks[i].Dispose();
        _hooks.Clear();
    }
}

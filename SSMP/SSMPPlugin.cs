using BepInEx;
using SSMP.Hooks;
using SSMP.Logging;
using SSMP.Util;

namespace SSMP;

/// <summary>
/// BepInEx Plugin class for SSMP.
/// </summary>
[BepInAutoPlugin(id: "ssmp")]
public partial class SSMPPlugin : BaseUnityPlugin {
    /// <summary>
    /// The game manager instance for the mod.
    /// </summary>
    private Game.GameManager? _gameManager;

    /// <summary>
    /// Plugin constructor that initializes the static classes with hooks.
    /// </summary>
    public SSMPPlugin() {
        Logging.Logger.AddLogger(new BepInExLogger());

        EventHooks.Initialize();
        CustomHooks.Initialize();
    }

    private TutorialHealthTrace? _tutorialTrace;

    private Game.Client.SharedHealth.HealthClientAddon? _sharedHealth;
    private void OnDestroy() { HornetDamageCap.Remove(); _sharedHealth?.Dispose(); _tutorialTrace?.Dispose(); }

    private void Awake() {
        try {
            HornetDamageCap.Install(Config.Bind("Gameplay", "CapDamageToOneMask", true,
                "Limit incoming HeroController.TakeDamage hits to one mask."));
        } catch (System.Exception e) {
            base.Logger.LogError("Could not install Hornet damage cap: " + e);
        }
        if (Config.Bind("Diagnostics", "TraceTut01Health", false, "Temporary read-only Tut_01 health trace").Value) {
            _tutorialTrace = new TutorialHealthTrace(base.Logger);
            _tutorialTrace.Install();
        }
        Logging.Logger.Info($"Plugin {Name} ({Id}) has loaded!");

        // Register the event to initialize SSMP once we enter the main menu.
        EventHooks.UIManagerUIGoToMainMenu += Initialize;
    }

    /// <summary>
    /// Initializes the mod by initializing the <see cref="GameManager"/>.
    /// </summary>
    private void Initialize() {
        Logging.Logger.Info("Initializing SSMP");

        EventHooks.UIManagerUIGoToMainMenu -= Initialize;

        // Add the MonoBehaviourUtil to the game object associated with this plugin
        gameObject.AddComponent<MonoBehaviourUtil>();

        if (Config.Bind("Multiplayer", "SharedHealth", false, "Enable SharedHP addon for compatible dedicated servers").Value) {
            _sharedHealth = new Game.Client.SharedHealth.HealthClientAddon();
            Api.Client.ClientAddon.RegisterAddon(_sharedHealth);
        }
        _gameManager = new Game.GameManager();
        _gameManager.Initialize();
    }

    private void OnApplicationQuit() {
        _gameManager?.Shutdown();
    }
}

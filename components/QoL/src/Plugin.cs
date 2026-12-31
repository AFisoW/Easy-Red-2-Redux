using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

[BepInPlugin("er2.personalmodpack.qol", "Easy Red 2 Personal Modpack QoL", "0.2.1")]
public sealed class Plugin : BasePlugin
{
    internal static ConfigEntry<bool> InfantryEnabled = null!;
    internal static ConfigEntry<bool> AlsoSuppressWheeled = null!;
    internal static ConfigEntry<bool> TargetSelectionEnabled = null!;
    internal static ConfigEntry<bool> LegacyTriggerFallback = null!;
    internal static ConfigEntry<bool> LogSelectionRejections = null!;
    internal static ConfigEntry<bool> LogSuppressedShots = null!;
    internal static ConfigEntry<bool> CollisionEnabled = null!;
    internal static ConfigEntry<bool> VehicleColliderInventoryEnabled = null!;
    internal static ConfigEntry<bool> IndependentRockDiagnosticEnabled = null!;
    internal static ConfigEntry<bool> CollisionDiagnosticsEnabled = null!;
    internal static ConfigEntry<float> CollisionDiagnosticsInterval = null!;
    internal static ConfigEntry<float> CollisionRadius = null!;
    internal static ConfigEntry<float> MaximumObstacleHeight = null!;
    // Independent Rockfix 0.1.12 configuration. The legacy R4.2 [02] Enabled stays OFF.
    internal static ConfigEntry<bool> RockTraversalEnabled = null!;
    internal static ConfigEntry<float> RockTraversalRadius = null!;
    internal static ConfigEntry<float> RockTraversalHeight = null!;
    internal static ConfigEntry<bool> RockTraversalDiagnostics = null!;
    internal static ConfigEntry<bool> RockTraversalFastStart = null!;
    internal static ConfigEntry<bool> VehicleMGEnabled = null!;
    internal static ConfigEntry<bool> VehicleMGDebug = null!;
    internal static ManualLogSource Logger = null!;

    private Harmony? _harmony;
    private VehicleCollisionRunner? _vehicleRunner;
    private ER2RockTraversal.Runner? _rockRunner;

    public override void Load()
    {
        Logger = Log;
        VehicleMGEnabled = Config.Bind("03 - Vehicle MG", "TankTargetVetoEnabled", true,
            "AI-operated vehicle MG ignores VehicleTank targets during target selection. Live on next visibility check.");
        VehicleMGDebug = Config.Bind("03 - Vehicle MG", "DebugVehicleMGTargeting", false,
            "Optional throttled target-selection diagnostics. OFF by default; enable only for troubleshooting.");
        Log.LogInfo("[VehicleMG] filter enabled=" + VehicleMGEnabled.Value +
                    "; diagnostic=" + VehicleMGDebug.Value + "; no player or primary gun trigger changes.");
        InfantryEnabled = Config.Bind("01 - Infantry", "Enabled", true,
            "Suppress AI rifle/MG trigger against tanks, except AT units. No player trigger changes.");
        AlsoSuppressWheeled = Config.Bind("01 - Infantry", "AlsoSuppressWheeledVehicles", false,
            "EXPERIMENTAL: additionally suppress fire at other wheeled vehicles; off by default.");
        LogSuppressedShots = Config.Bind("01 - Infantry", "DebugLogSuppression", false,
            "Throttled logging for LEGACY trigger suppression (when explicitly enabled).");

        // v0.1.1 starts in no-behaviour-change mode, even if the old Enabled=true
        // is carried over from v0.1.0. The two mechanisms are opt-in separately.
        TargetSelectionEnabled = Config.Bind("01 - Infantry", "ExperimentalTargetSelectionFilter", false,
            "EXPERIMENTAL: veto ordinary-infantry tank target chosen by GetBestVisibleEnemy. Observe with RO before keeping enabled.");
        LegacyTriggerFallback = Config.Bind("01 - Infantry", "LegacyTriggerSuppression", false,
            "Old v0.1.0 behaviour (can make AI aim forever without firing). OFF by default, do not enable with target selection testing.");
        LogSelectionRejections = Config.Bind("01 - Infantry", "LogTargetSelectionRejections", true,
            "Rate-limited info messages when the new experimental target-selection filter vetoes a tank.");

        CollisionEnabled = Config.Bind("02 - Vehicle Collision", "Enabled", false,
            "R4.2: RESERVED / DISABLED. This branch NEVER alters collisions, even if true; keep false.");
        VehicleColliderInventoryEnabled = Config.Bind("02 - Vehicle Collision", "ReadOnlyVehicleColliderInventory", false,
            "READ-ONLY: optional detailed vehicle collider listing once per vehicle. R4.2 diagnostic does not require it.");
        IndependentRockDiagnosticEnabled = Config.Bind("02 - Vehicle Collision", "R42IndependentRockAudit", false,
            "R4.2 SAFE READ-ONLY audit of nearby static rock-like colliders for the exact audited local Sherman. No physics writes. Requires DiagnosticsOnly=true and Enabled=false.");
        CollisionDiagnosticsEnabled = Config.Bind("02 - Vehicle Collision", "DiagnosticsOnly", false,
            "SAFE READ-ONLY PROBE: enables the R4.2 independent rock audit heartbeat, if separately opted in. Does not change physics. Keep Enabled=false.");
        CollisionDiagnosticsInterval = Config.Bind("02 - Vehicle Collision", "DiagnosticsIntervalSeconds", 8.0f,
            "Seconds between read-only collision probe snapshots while driving.");
        CollisionRadius = Config.Bind("02 - Vehicle Collision", "SearchRadiusMeters", 7.0f,
            "Radius around the currently controlled vehicle used for detecting low obstacles.");
        MaximumObstacleHeight = Config.Bind("02 - Vehicle Collision", "MaxObstacleColliderHeightMeters", 0.85f,
            "Legacy comparison cutoff only. R4.2 audit never makes a collision-bypass decision.");

        // Preserves the original AT Rock Fix 0.1.7 defaults except Enabled=false
        // for opt-in safety during integration testing. New keys cannot activate
        // the old R4.2 collision prototype.
        RockTraversalEnabled = Config.Bind("02 - Vehicle Collision", "RockTraversalEnabled", true,
            "sfg1145 Rockfix 0.1.12 adapted for QoL package with permission. Changes vehicle/rock physics when enabled; restart after changing.");
        RockTraversalRadius = Config.Bind("02 - Vehicle Collision", "RockTraversalRadiusMeters", 45f,
            "sfg1145 Rockfix 0.1.12 active radius in metres (15-80, clamped by original code).");
        RockTraversalHeight = Config.Bind("02 - Vehicle Collision", "RockTraversalMaximumRockHeightMeters", 1.4f,
            "sfg1145 Rockfix 0.1.12 maximum obstacle height in metres (0.3-2, clamped by original code).");
        RockTraversalDiagnostics = Config.Bind("02 - Vehicle Collision", "RockTraversalDetailedSampling", false,
            "Reserved compatibility key; detailed-sampling diagnostics are not used by Rockfix 0.1.12.");
        RockTraversalFastStart = Config.Bind("02 - Vehicle Collision", "RockTraversalFastStart", true,
            "Rockfix FastStart: skip the blocking full-map mission-start preload; use incremental nearby rock detection instead. Restart required. Set false for original 0.1.12 preload behavior.");
        ER2RockTraversal.Plugin.Configure(RockTraversalEnabled, RockTraversalRadius,
            RockTraversalHeight, Log);

        PlayerNames.Configure(Config);
        Redeploy.Configure(Config);
        LiveConfig.Start(Config);
        _harmony = new Harmony("er2.personalmodpack.qol");
        _harmony.PatchAll(typeof(Plugin).Assembly);
        PlayerNames.Install(_harmony);
        Redeploy.Install(_harmony);

        // Stage06 manager-host lifecycle experiment (2026-11-06):
        // Host injected MonoBehaviours using the supported BepInEx BasePlugin.AddComponent<T>()
        // instead of a manually-created DontDestroyOnLoad GameObject.
        // The original Stage05 logs contained no Start/first Update messages even in a match.
        // Both components continue to use their existing, unchanged feature switches.
        _vehicleRunner = AddComponent<VehicleCollisionRunner>();
        Log.LogInfo("COLLISION RUNNER attached (BepInEx manager): hostActive=" +
                    (_vehicleRunner != null && _vehicleRunner.gameObject.activeInHierarchy) +
                    "; component=" + (_vehicleRunner != null ? "present" : "NULL") +
                    "; runnerEnabled=" + (_vehicleRunner != null && _vehicleRunner.enabled) +
                    "; diagnostics=" + CollisionDiagnosticsEnabled.Value +
                    "; collisionAssist=" + CollisionEnabled.Value);

        try
        {
            _rockRunner = AddComponent<ER2RockTraversal.Runner>();
            // No separate heartbeat test: enabled in the release candidate config.
            // The 0.1.12 hooks keep their own incremental fallback paths.
            // Config changes are applied on restart only.
            if (_rockRunner != null)
            {
                _rockRunner.enabled = RockTraversalEnabled.Value;
                if (RockTraversalEnabled.Value)
                {
                    if (!RockTraversalFastStart.Value)
                    {
                        // Original sfg1145 0.1.12 behavior: full-map preload gates mission startup.
                        ER2RockTraversal.CampaignPreload.Initialize(_rockRunner);
                    }
                    else
                    {
                        Log.LogInfo("[Rockfix FastStart] Blocking full-map preload OFF; incremental local discovery ON. Vehicle contacts/rock geometry unchanged.");
                    }
                    // Streaming observer + local overlap/indexing stay active in both modes.
                    ER2RockTraversal.StreamedProps.Initialize(_rockRunner);
                }
            }
            Log.LogInfo("Integrated sfg1145 Rockfix 0.1.12 runner attached (BepInEx manager): " +
                        (_rockRunner != null ? "present" : "NULL") +
                        "; configured=" + RockTraversalEnabled.Value +
                        "; componentEnabled=" + (_rockRunner != null && _rockRunner.enabled) +
                        "; original catalogue embedded; original entry point removed.");
        }
        catch (System.Exception ex)
        {
            Log.LogError("Integrated Rockfix manager-host attach failed: " + ex);
        }

        Log.LogInfo("Easy Red 2 Personal Modpack QoL v0.2.1 redeploy test 2 loaded; RockfixFastStart=" + RockTraversalFastStart.Value + "; " +
                    "legacy R4.2 physics prototype absent; Rockfix 0.1.12 enabled=" + RockTraversalEnabled.Value + "; " +
                    "collision master=" + CollisionEnabled.Value + " (must be false); " +
                    "independent audit=" + IndependentRockDiagnosticEnabled.Value +
                    "; diagnostics=" + CollisionDiagnosticsEnabled.Value +
                    "; infantry master=" + InfantryEnabled.Value +
                    "; selection filter=" + TargetSelectionEnabled.Value +
                    "; legacy trigger=" + LegacyTriggerFallback.Value);

    }

    public override bool Unload()
    {
        PlayerNames.Stop();
        Redeploy.Stop();
        _harmony?.UnpatchSelf();
        // Unpatch hooks before restoring physics contacts.
        ER2RockTraversal.CampaignPreload.Shutdown();
        ER2RockTraversal.StreamedProps.Shutdown();
        try { _rockRunner?.Clear(); }
        catch (System.Exception ex) { Log.LogWarning("Rockfix cleanup during unload: " + ex.Message); }
        // Never destroy BepInEx's shared persistent manager GameObject.
        if (_rockRunner != null)
            UnityEngine.Object.Destroy(_rockRunner);
        if (_vehicleRunner != null)
            UnityEngine.Object.Destroy(_vehicleRunner);
        return true;
    }
}

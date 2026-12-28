// QoL package integration bridge for ER2 Rock Traversal 0.1.12 by sfg1145.
// One BepInEx plugin entry point: ER2PersonalModpack.QoL.Plugin.
// Independent upstream plugin entry point is deliberately not compiled.
using BepInEx.Configuration;
using BepInEx.Logging;

namespace ER2RockTraversal;

internal static class Plugin
{
    internal static bool Enabled { get; private set; }
    internal static bool FastStart { get; private set; }
    internal static ConfigEntry<float> Radius = null!;
    internal static ConfigEntry<float> Height = null!;
    private static ManualLogSource _log = null!;

    internal static void Configure(ConfigEntry<bool> enabled,
        ConfigEntry<float> radius, ConfigEntry<float> height, ManualLogSource log)
    {
        Enabled = enabled.Value;
        FastStart = ER2PersonalModpack.QoL.Plugin.RockTraversalFastStart.Value;
        Radius = radius;
        Height = height;
        _log = log;
    }

    internal static void Info(string message) => _log.LogInfo("[sfg1145 Rockfix 0.1.12] " + message);
    internal static void Warn(string message) => _log.LogWarning("[sfg1145 Rockfix 0.1.12] " + message);
}

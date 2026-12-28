using System;
using System.IO;
using BepInEx.Configuration;

namespace ER2PersonalModpack.QoL;

// Only the existing Unity Update callback touches BepInEx. No watcher threads.
internal static class LiveConfig
{
    private static ConfigFile? file;
    private static (long stamp, long size) applied, pending;
    private static float next;
    private static int failures;

    internal static void Start(ConfigFile config)
    {
        file = config;
        applied = pending = default;
        next = failures = 0;
        try { applied = Stamp(config.ConfigFilePath); }
        catch (Exception e) { Warn(e); }
    }

    private static (long stamp, long size) Stamp(string path)
    {
        var info = new FileInfo(path);
        return info.Exists ? (info.LastWriteTimeUtc.Ticks, info.Length) : default;
    }

    private static void Warn(Exception e)
    {
        if (++failures == 1 || failures % 20 == 0)
            Plugin.Logger.LogWarning("Cannot reload QoL config, will retry: " + e.Message);
    }

    internal static void Poll(float now)
    {
        var config = file;
        if (config == null || now < next) return;
        next = now + 0.5f;
        try
        {
            var current = Stamp(config.ConfigFilePath);
            if (current == applied || current.size == 0) { pending = default; return; }
            if (pending != current) { pending = current; return; }
            bool auto = config.SaveOnConfigSet;
            try { config.SaveOnConfigSet = false; config.Reload(); }
            finally { config.SaveOnConfigSet = auto; }
            applied = current;
            failures = 0;
            Plugin.Logger.LogInfo("QoL config reloaded. Rock traversal enable and FastStart take effect at startup.");
        }
        catch (Exception e) { Warn(e); }
    }
}

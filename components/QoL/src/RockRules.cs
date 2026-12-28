using System;

namespace ER2RockTraversal;

internal static class RockRules
{
    internal static bool Standard(string id) =>
        id == "Rock 1" || (id.StartsWith("rock_", StringComparison.OrdinalIgnoreCase)
            && (id.EndsWith(" Desert", StringComparison.Ordinal) || id.EndsWith(" Moss", StringComparison.Ordinal)
                || id.EndsWith(" Mountain", StringComparison.Ordinal) || id.EndsWith(" Volcanic", StringComparison.Ordinal)));

    internal static bool Iwo(string scene, string? indexed) => scene == "IwoJima" || indexed == "IwoJima";
    internal static float Radius(float value) => float.IsFinite(value) ? Math.Clamp(value, 15f, 80f) : 45f;
    internal static float Height(float value) => float.IsFinite(value) ? Math.Clamp(value, 0.3f, 2f) : 1.4f;
}

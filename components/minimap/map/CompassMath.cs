using System;

namespace ER2.ReduxMinimap
{
    internal static class CompassMath
    {
        internal static int WholeDegrees(float heading)
        {
            if (!float.IsFinite(heading)) return -1;
            double normalized = (heading % 360d + 360d) % 360d;
            return (int)Math.Floor(normalized + 0.5d) % 360;
        }

        // World space +Z is map-up, +X is map-right. The image and markers already
        // rotate CCW by mapRotation, so compass bearings on screen are bearing minus that angle.
        internal static (float X, float Y) Direction(float bearing, float mapRotation)
        {
            double angle = (bearing - mapRotation) * Math.PI / 180d;
            return ((float)Math.Sin(angle), (float)Math.Cos(angle));
        }

        internal static float EdgeDistance(float halfSize, bool circle, float x, float y)
        {
            return circle ? halfSize : halfSize / Math.Max(Math.Abs(x), Math.Abs(y));
        }
    }
}

using System;
namespace ER2.ReduxMinimap;
internal static class MarkerSide
{
    internal static bool Same(string x,string y)=>string.Equals(x,y,StringComparison.OrdinalIgnoreCase);
    internal static bool Known(string x,string a,string d)=>!string.IsNullOrEmpty(a) && !string.IsNullOrEmpty(d) && (Same(x,a)||Same(x,d));
    // Scripted capture objectives can report the target faction before capture.
    internal static string ScriptOwner(string holder,string secured,bool done,string a,string d)
    {
        if(Known(holder,a,d))return holder;
        if(!Known(secured,a,d))return null;
        return done?secured:Same(secured,a)?d:a;
    }
    internal static string ScriptDisplay(string initial, string fillColor, float target, float progress)
    {
        if(initial=="white")return initial;
        // Khalkhin Gol reports 0.99 for held scripted points even while IsSecured is false.
        float value=float.IsFinite(target) && target>=0 && target<=1 ? target : progress;
        if(!float.IsFinite(value) || value<0 || value>1)return initial;
        if(value>=.985f)return fillColor is "red" or "blue" ? fillColor : initial;
        return initial;
    }
    internal static string Resolve(string owner,string a,string d,string player)=>
        !Known(owner,a,d)||!Known(player,a,d)?"white":Same(owner,player)?"blue":"red";
}

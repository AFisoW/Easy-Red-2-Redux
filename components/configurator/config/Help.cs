using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace Redux.Settings;
internal static class Help
{
    internal static Dictionary<string,string> Read(string path){

        return Profiles.Lines(path).Concat(Profiles.BuiltIn("ReduxHelp.txt"))
            .Where(x=>!string.IsNullOrWhiteSpace(x)&&!x.StartsWith("#"))
            .Select(x=>x.Split('|',4))
            .Where(x=>x.Length==4)
            .Where(x=>!string.IsNullOrWhiteSpace(x[3]))
            .GroupBy(x=>string.Join("|",x.Take(3)))
            .ToDictionary(g=>g.Key,g=>g.First()[3]);
    }
    internal static string Describe(Dictionary<string,string> hints,string id,Setting row){
        var key=row.Entry.Definition.Key;
        if(hints.TryGetValue(id+"|"+row.Section+"|"+key,out var help))return help;
        string original=Regex.Replace(row.Entry.Description.Description??"",@"\s+"," ").Trim();
        if(original.Length>5 && !original.Equals(key,StringComparison.OrdinalIgnoreCase))return original;
        string name=Regex.Replace(key.Replace('_',' '),@"(?<=[a-z0-9])(?=[A-Z])"," ").Trim();
        if(name.Equals("Enabled",StringComparison.OrdinalIgnoreCase))return "Turn "+row.Section+" on or off.";
        foreach(var pair in new[]{("Show ","Show or hide "),("Enable ","Turn on or off: "),("Disable ","When enabled, turn off "),("Hide ","When enabled, hide "),("Allow ","Allow or block ")}){
            if(name.StartsWith(pair.Item1,StringComparison.OrdinalIgnoreCase))return pair.Item2+name[pair.Item1.Length..]+".";
        }
        if(row.Type=="bool")return "Turn "+name+" on or off in "+row.Section+".";
        if(name.EndsWith("Opacity",StringComparison.OrdinalIgnoreCase))return "Higher values make the layer more opaque.";
        return name+" ("+row.Section+"). No further details supplied by the plugin.";
    }
}

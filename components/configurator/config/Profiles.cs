using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using BepInEx.Configuration;
namespace Redux.Settings;

internal static class Profiles
{
    // The audited defaults ship in the DLL, even for standalone installs.
    internal static IEnumerable<string> Lines(string path){
        var name=Path.GetFileName(path);
        if(File.Exists(path))return File.ReadAllLines(path);
        return BuiltIn(name);
    }
    internal static string[] BuiltIn(string name){
        using var stream=typeof(Profiles).Assembly.GetManifestResourceStream("Redux."+name);
        if(stream==null)return Array.Empty<string>();
        using var reader=new StreamReader(stream);
        return reader.ReadToEnd().Replace("\r","").Split('\n');
    }
    internal static bool IsReadOnly(ConfigEntryBase entry){
        foreach(var tag in entry.Description.Tags??Array.Empty<object>()){
            if(tag==null)continue;
            if(tag is string text && text.Trim().Equals("ReadOnly",StringComparison.OrdinalIgnoreCase))return true;
            if(tag.GetType().Name!="ConfigurationManagerAttributes")continue;
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
            try{
                var t=tag.GetType();
                if(t.GetField("ReadOnly",flags)?.GetValue(tag) is true ||
                   t.GetProperty("ReadOnly",flags)?.GetValue(tag) is true)return true;
            }catch{return true;}
        }
        return false;
    }

    // Only explicit declarations are usable. SaveOnConfigSet and a bound
    // ConfigEntry say nothing about when the consumer reads the value.
    internal static string FileTiming(ConfigFile file){
        var signals=new HashSet<string>();
        foreach(var key in file.Keys){
            foreach(var tag in (file[key].Description.Tags??Array.Empty<object>()).OfType<string>()){
                switch(tag.Trim().ToUpperInvariant()){
                    case "REDUX: ALL SETTINGS AUTO RELOAD":signals.Add("AUTO RELOAD");break;
                    case "REDUX: ALL SETTINGS LIVE":signals.Add("LIVE");break;
                }
            }
        }
        return signals.Count==1?signals.Single():null;
    }
    internal static string Declared(ConfigEntryBase entry,out bool conflict){
        var signals=new HashSet<string>();
        var tags=entry.Description.Tags??Array.Empty<object>();
        foreach(var raw in tags.OfType<string>()) {
            var text=raw.Trim().ToUpperInvariant();
            if(text.StartsWith("REDUX: "))text=text[7..].Trim();
            Add(text.Trim('[',']'));
        }
        foreach(var line in (entry.Description.Description??"").Split('\n')){
            var text=line.Trim().ToUpperInvariant();
            if(text.StartsWith("REDUX: "))Add(text[7..].Trim());
            // Recognise only unambiguous standalone sentences and explicit prefixes.
            foreach(var sentence in text.Split(". ",StringSplitOptions.RemoveEmptyEntries)){
                var phrase=sentence.Trim().TrimEnd('.');
                if(phrase.EndsWith(", APPLIES LIVE",StringComparison.Ordinal) &&
                    !phrase.Contains(" IF ") && !phrase.Contains(" WHEN ") && !phrase.Contains(" ONLY ") &&
                    !phrase.Contains(" NOT ") && !phrase.Contains(" UNLESS "))signals.Add("LIVE");
                switch(phrase){
                    case "APPLIES LIVE":case "APPLIES IMMEDIATELY":case "TAKES EFFECT IMMEDIATELY":
                    case "CHANGES APPLY IMMEDIATELY":case "WIRD SOFORT ÜBERNOMMEN":
                        signals.Add("LIVE");break;
                    case "RESTART THE GAME AFTER CHANGING IT":case "REQUIRES A GAME RESTART":case "REQUIRES GAME RESTART":
                    case "RESTART REQUIRED":case "GAME RESTART REQUIRED":case "NEUSTART ERFORDERLICH":
                        signals.Add("RESTART");break;
                    case "APPLIES NEXT MISSION":case "TAKES EFFECT NEXT MISSION":
                    case "APPLIES ON THE NEXT MISSION":case "AB DER NÄCHSTEN MISSION":
                        signals.Add("NEXT MISSION");break;
                    case "SETTINGS ARE RELOADED AUTOMATICALLY":case "CHANGES ARE RELOADED AUTOMATICALLY":
                        signals.Add("AUTO RELOAD");break;
                }
            }
            while(text.StartsWith("[")){
                int end=text.IndexOf(']');
                if(end<0)break;
                Add(text[1..end]);
                text=text[(end+1)..].TrimStart();
            }
        }
        void Add(string mode){
            if(mode is "LIVE" or "AUTO RELOAD" or "NEXT MISSION" or "RESTART REQUIRED")
                signals.Add(mode=="RESTART REQUIRED"?"RESTART":mode);
        }
        conflict=signals.Count>1;
        return signals.Count==1?signals.Single():null;
    }
}

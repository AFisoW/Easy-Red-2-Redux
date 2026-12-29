using BepInEx.Configuration;
using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

namespace ReduxCombat;
internal sealed class LiveConfig
{
    readonly ConfigFile file;
    readonly Action<string> info,warn;
    string applied,waiting,error;
    double next;
    public LiveConfig(ConfigFile file,Action<string> info,Action<string> warn)
    {
        this.file=file;this.info=info;this.warn=warn;
        try{applied=File.ReadAllText(file.ConfigFilePath);}catch(IOException){}
    }
    // Two matching reads avoid most editor truncation/rename windows, including writes
    // of identical length and timestamp. Only the small CombatFeed config is read.
    public void Poll(double now)
    {
        if(now<next)return;
        next=now+.5;
        try{
            var path=file.ConfigFilePath;
            if(!File.Exists(path)){waiting=null;return;}
            var snapshot=File.ReadAllText(path);
            if(snapshot==applied){waiting=null;error=null;return;}
            if(snapshot!=waiting){waiting=snapshot;return;}
            var values=Parse(snapshot);
            var auto=file.SaveOnConfigSet;
            try{
                file.SaveOnConfigSet=false;
                foreach(var pair in values)
                    if(!Equals(pair.Key.BoxedValue,pair.Value))pair.Key.BoxedValue=pair.Value;
            }finally{file.SaveOnConfigSet=auto;}
            applied=snapshot;waiting=null;error=null;
            info("Live config reloaded");
        }catch(Exception e){
            if(error!=e.Message){error=e.Message;warn("Reload deferred: "+error);}
        }
    }
    Dictionary<ConfigEntryBase,object> Parse(string snapshot)
    {
        var parsed=new Dictionary<ConfigEntryBase,object>();
        var section="";
        using var r=new StringReader(snapshot);
        while(r.ReadLine() is string line){
            line=line.Trim();
            if(line.Length==0 || line.StartsWith("#") || line.StartsWith(";"))continue;
            if(line.StartsWith("[") && line.EndsWith("]")){section=line[1..^1].Trim();continue;}
            int pivot=line.IndexOf('=');
            if(pivot<1 || section.Length==0)throw new FormatException("Incomplete CFG line");
            var key=new ConfigDefinition(section,line[..pivot].Trim());
            if(!file.ContainsKey(key))continue;
            var entry=file[key];
            string value=line[(pivot+1)..].Trim();
            if(entry.SettingType==typeof(bool) && bool.TryParse(value,out bool b))parsed.Add(entry,b);
            else if(entry.SettingType==typeof(int) && int.TryParse(value,NumberStyles.Integer,CultureInfo.InvariantCulture,out int i))parsed.Add(entry,i);
            else if(entry.SettingType==typeof(float) && float.TryParse(value,NumberStyles.Float,CultureInfo.InvariantCulture,out float f) && float.IsFinite(f))parsed.Add(entry,f);
            else throw new FormatException("Invalid "+section+"."+key.Key);
        }
        if(parsed.Count!=file.Count)throw new FormatException("Incomplete config");
        return parsed;
    }
}

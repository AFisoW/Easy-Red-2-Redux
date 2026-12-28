using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
namespace Redux.Settings;

// Audit index contains identifiers and types only. No plugin code is loaded from disk.
internal static class Discovery {
    static readonly HashSet<(string,string,string,string,string,string)> known=new();
    static readonly HashSet<(string,string)> owners=new();
    static Discovery(){
        foreach(var line in Profiles.BuiltIn("KnownSettings.txt")){
            var p=line.Split('|');
            if(p.Length!=6)continue;
            owners.Add((p[0],p[1]));
            known.Add((p[0],p[1],p[2],p[3],p[4],p[5]));
        }
    }
    internal static Extra Rule(IEnumerable<Extra> rules,string location,string id,string name,string version,string assembly){
        var matches=rules.Where(r=>r.Identity=="@"+id || r.Match(location,id,name,version)).ToList();
        return matches.FirstOrDefault(r=>r.Version==version && (owners.Contains((id,assembly)) || r.Match(location,id,name,version)))
            ??matches.FirstOrDefault(r=>r.Version=="*" && r.Match(location,id,name,version))
            ??matches.FirstOrDefault(r=>r.Identity=="@"+id && owners.Contains((id,assembly)));
    }
    internal static List<Setting> Bind(ConfigFile file,IEnumerable<ConfigDefinition> keys,string id,string assembly,string module,Package profile,bool watched=false,Version pluginVersion=null){
        var todo=new HashSet<ConfigDefinition>(keys);
        var rows=new List<Setting>();
        var all=Profiles.FileTiming(file);
        if(profile!=null && profile.Id==id && profile.Assembly==assembly && module==id){
            foreach(var p in profile.Rows){
                var key=new ConfigDefinition(p[0],p[1]);
                if(!todo.Contains(key))continue;
                var row=Setting.Bind(file,p);
                if(row==null)continue;
                todo.Remove(key);
                // Current constraints take precedence over old slider ranges and choices.
                if(row.Entry.Description.AcceptableValues!=null){
                    var current=Extras.Bind(file,key);
                    current.Label=row.Label;current.Restart=row.Restart;
                    if(current.Type==row.Type && current.Min==row.Min && current.Max==row.Max)current.Step=row.Step;
                    row=current;
                }
                var bound=Timing.Configure("",row,row.Restart?"RESTART":"LIVE");
                if(bound!=null)rows.Add(bound);
            }
        }
        foreach(var key in file.Keys){
            if(!todo.Contains(key))continue;
            var entry=file[key];
            bool audited=known.Contains((id,assembly,module,key.Section,key.Key,entry.SettingType.Name));
            // Only a live Vehicle Realism ConfigWatch registration proves file-wide reload.
            var fallback=watched && id=="cochonnes.er2.vehiclerealism" && assembly=="ER2VehicleRealism"
                && (module==id+".planes" || module==id+".tanks") ? "AUTO RELOAD" : null;
            var mgLive=audited && id=="er2.personalmodpack.qol" && key.Section=="03 - Vehicle MG"
                && key.Key=="TankTargetVetoEnabled" && pluginVersion!=null && pluginVersion>=new Version(0,1,21);
            var row=Timing.Configure(audited?id:"",Extras.Bind(file,key),mgLive?"LIVE":null,all??fallback);
            if(row!=null)rows.Add(row);
        }
        return rows;
    }
}

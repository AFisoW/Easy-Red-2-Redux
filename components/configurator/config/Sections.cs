using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
namespace Redux.Settings;

internal static class Sections
{
    internal static string Title(string id,string name)=>id!="er2.historicalir"?name:name switch{
        "Historical.ZG1229"=>"StG 44 Scope",
        "Historical.ZG1229.Custom"=>"StG 44 Scope Custom",
        "General"=>"Panther",
        "Custom"=>"Panther Custom",
        _=>name
    };

    // Read direct fields only. Never invoke arbitrary plugin property getters.
    internal static List<ConfigFile> Held(object plugin,string configRoot){
        var result=new List<ConfigFile>();
        const BindingFlags flags=BindingFlags.DeclaredOnly|BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        for(var type=plugin.GetType();type!=null && type!=typeof(object);type=type.BaseType){
            foreach(var field in type.GetFields(flags)){
                if(!typeof(ConfigFile).IsAssignableFrom(field.FieldType))continue;
                try{
                    if(field.GetValue(field.IsStatic?null:plugin) is not ConfigFile file)continue;
                    string path=Path.GetRelativePath(configRoot,file.ConfigFilePath);
                    if(Path.IsPathRooted(path)||path==".."||path.StartsWith(".."+Path.DirectorySeparatorChar)
                       ||!path.EndsWith(".cfg",StringComparison.OrdinalIgnoreCase))continue;
                    if(!result.Exists(v=>ReferenceEquals(v,file)))result.Add(file);
                }catch(Exception){continue;}
            }
        }
        return result;
    }

    // Vehicle Realism registers the modules in ConfigWatch.Start.
    // Reuse those live instances and never construct a second ConfigFile.
    internal static IEnumerable<(string Id,string Title,ConfigFile Config)> Vehicles(Assembly assembly,string directory){
        var watch=assembly.GetType("ER2VehicleRealism.ConfigWatch",false);
        if(watch==null)yield break;
        const BindingFlags both=BindingFlags.Public|BindingFlags.NonPublic;
        var files=watch.GetField("_files",both|BindingFlags.Static)?.GetValue(null) as IEnumerable;
        if(files==null)yield break;
        var valid=new List<ConfigFile>();
        foreach(var item in files){
            var field=item?.GetType().GetField("file",both|BindingFlags.Instance);
            if(field?.GetValue(item) is ConfigFile cfg)valid.Add(cfg);
        }
        foreach(string variant in new[]{"tanks","planes"}){
            string id="cochonnes.er2.vehiclerealism."+variant;
            var path=Path.GetFullPath(Path.Combine(directory,id+".cfg"));
            foreach(var cfg in valid)if(string.Equals(path,Path.GetFullPath(cfg.ConfigFilePath),StringComparison.OrdinalIgnoreCase)&&cfg.Count>0)
                yield return (id,variant=="tanks"?"Vehicle Realism - Tanks":"Vehicle Realism - Planes",cfg);
        }
    }
}

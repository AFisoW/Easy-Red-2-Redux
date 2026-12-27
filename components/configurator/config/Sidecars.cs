using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;
namespace Redux.Settings;

// Only consider files that identify a loaded owner. Never guess from a DLL name.
internal static class Sidecars {
    sealed class State { internal byte[] Bytes; }
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ConfigFile,State> snapshots=new();
    internal static void Verify(ConfigFile file,byte[] before){
        if(snapshots.TryGetValue(file,out var state) && !state.Bytes.SequenceEqual(before))
            throw new IOException("Supplemental config changed. Reopen F11.");
    }
    internal static void Saved(ConfigFile file,byte[] after){
        if(snapshots.TryGetValue(file,out var state))state.Bytes=after;
    }
    const string Header="## Plugin GUID:";
    internal static Dictionary<string,List<string>> Index(string root,IEnumerable<string> owners,HashSet<string> known,Action<string> warn){
        var index=new Dictionary<string,List<string>>(StringComparer.Ordinal);
        var active=new HashSet<string>(owners,StringComparer.Ordinal);
        var options=new EnumerationOptions{RecurseSubdirectories=true,IgnoreInaccessible=true,
            AttributesToSkip=FileAttributes.ReparsePoint|FileAttributes.Hidden|FileAttributes.System,MatchCasing=MatchCasing.CaseInsensitive};
        try{
            foreach(var path in Directory.EnumerateFiles(Path.GetFullPath(root),"*.cfg",options)){
                if(known.Contains(path))continue;
                string stem=Path.GetFileNameWithoutExtension(path);
                if(System.Text.RegularExpressions.Regex.IsMatch(stem,@"(\(\d+\)|[. _-](bak|backup|old|disabled|copy))$",System.Text.RegularExpressions.RegexOptions.IgnoreCase))continue;
                try{
                    using var reader=new StreamReader(path);
                    for(int i=0;i<16 && reader.ReadLine() is string line;i++){
                        line=line.Trim();
                        if(line.StartsWith("["))break;
                        if(!line.StartsWith(Header,StringComparison.OrdinalIgnoreCase))continue;
                        var guid=line[Header.Length..].Trim();
                        if(active.Contains(guid)){
                            if(!index.TryGetValue(guid,out var paths))index[guid]=paths=new();
                            paths.Add(path);
                        }
                        break;
                    }
                }catch(Exception e){warn(Path.GetFileName(path)+": "+e.Message);}
            }
        }catch(Exception e){warn(e.Message);}
        foreach(var paths in index.Values)paths.Sort(StringComparer.OrdinalIgnoreCase);
        return index;
    }

    // Only use this for files without accessible live bindings. Bind must never
    // save the parsed snapshot. Saver commits one key at a time, including undo.
    internal static ConfigFile Read(string path){
        if(!File.Exists(path))return null;
        var before=File.ReadAllBytes(path);
        var cfg=new ConfigFile(path,false){SaveOnConfigSet=false};
        string section="",type="",def=null,range=null,choices=null;
        var help=new List<string>();
        void Reset(){type="";def=range=choices=null;help.Clear();}
        foreach(var raw in File.ReadLines(path)){
            var line=raw.Trim();
            if(line.StartsWith("[") && line.EndsWith("]")){section=line[1..^1];Reset();continue;}
            if(line.StartsWith("## ")){help.Add(line[3..]);continue;}
            if(line.StartsWith("# Setting type: ")){type=line[16..].Trim();continue;}
            if(line.StartsWith("# Default value:")){def=line[16..].Trim();continue;}
            if(line.StartsWith("# Acceptable value range: ")) {range=line.Split(':',2)[1].Trim();continue;}
            if(line.StartsWith("# Acceptable values: ")) {choices=line.Split(':',2)[1].Trim();continue;}
            if(line.StartsWith("#")||line.Length==0)continue;
            int eq=line.IndexOf('=');
            if(eq>0 && section.Length>0 && def!=null && type.Length>0){
                string key=line[..eq].Trim(),value=line[(eq+1)..].Trim(),description=string.Join("\n",help);
                void Bind<T>() where T:IComparable,IEquatable<T> {
                    T Parse(string x)=>(T)TomlTypeConverter.ConvertToValue(x,typeof(T));
                    var initial=Parse(def);var current=Parse(value);
                    AcceptableValueBase limits=null;
                    if(range!=null){
                        if(!range.StartsWith("From "))return;
                        var bounds=range[5..].Replace(',', '.').Split(" to ");
                        if(bounds.Length!=2)return;
                        limits=new AcceptableValueRange<T>(Parse(bounds[0]),Parse(bounds[1]));
                    }else if(choices!=null){
                        limits=new AcceptableValueList<T>(choices.Split(", ").Select(Parse).ToArray());
                    }
                    if(limits!=null && (!limits.IsValid(current)||!limits.IsValid(initial)))return;
                    cfg.Bind(section,key,initial,new ConfigDescription(description,limits));
                }
                try{
                    switch(type){
                        case "Boolean":Bind<bool>();break;
                        case "Int32":Bind<int>();break;
                        case "Int64":Bind<long>();break;
                        case "Single":Bind<float>();break;
                        case "Double":Bind<double>();break;
                        case "KeyCode":
                            if(Enum.TryParse<KeyCode>(def,out var keyDefault) && Enum.TryParse<KeyCode>(value,out var keyValue) && Enum.IsDefined(typeof(KeyCode),keyValue) && Enum.IsDefined(typeof(KeyCode),keyDefault))
                                cfg.Bind(section,key,keyDefault,description);
                            break;
                        case "String":Bind<string>();break;
                        default:if(choices!=null)Bind<string>();break;
                    }
                }catch(ArgumentException){}catch(FormatException){}catch(OverflowException){}
            }
            Reset();
        }
        if(!before.SequenceEqual(File.ReadAllBytes(path)))throw new IOException("Config changed while reading. Reopen F11.");
        snapshots.Add(cfg,new State{Bytes=before});
        return cfg;
    }
}

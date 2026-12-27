using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
namespace Redux.Settings;

internal sealed class Confirmations
{
    internal static readonly string[] Modes={"LIVE","AUTO RELOAD","NEXT MISSION","RESTART"};
    readonly string path;
    Dictionary<string,string> data=new();
    string snapshot;
    internal Confirmations(string path){this.path=path;}
    internal void Read(){
        data.Clear();legacy.Clear();
        snapshot=null;
        if(!File.Exists(path))return;
        snapshot=File.ReadAllText(path);
        foreach(var line in snapshot.Split('\n')){
            var parts=line.TrimEnd('\r').Split('\t');
            if(parts.Length==2 && parts[0].Length>0 && Modes.Contains(parts[1]))data[parts[0]]=parts[1];
        }
        Index();
    }
    static string Key(params string[] fields)=>string.Join(".",fields.Select(s=>Convert.ToBase64String(Encoding.UTF8.GetBytes(s))));
    static string LegacyGroup(string key){
        var fields=key.Split('.');
        return fields.Length==7?string.Join(".",fields.Where((_,i)=>i!=1)):null;
    }
    readonly Dictionary<string,List<string>> legacy=new();
    static void Set(Setting row,string mode){
        row.Timing=mode??row.BaseMode;
        row.Unknown=row.Timing==null;
        row.Restart=row.Timing=="RESTART";
        row.Source=mode==null?row.BaseSource:"Personal";
    }
    internal void Attach(Setting row,string plugin,string version,string module,string assembly=""){
        if(row.Type=="readonly" || string.IsNullOrEmpty(plugin))return;
        var file=Path.GetFileName(row.File.ConfigFilePath);
        var type=row.Entry.SettingType.FullName;
        var key=row.Entry.Definition.Key;
        row.BaseMode=row.Unknown?null:row.Restart?"RESTART":row.Timing??"LIVE";
        row.BaseSource=row.Source;
        var stable="v2."+Key(plugin,assembly,module,file,row.Section,key,type);
        var old=Key(plugin,version??"",module,file,row.Section,key,type);
        var group=LegacyGroup(old);
        if(!data.TryGetValue(stable,out var mode) && !data.TryGetValue(old,out mode) && legacy.TryGetValue(group,out var matches)){
            var values=matches.Select(k=>data[k]).Distinct().ToList();
            if(values.Count==1)mode=values[0];
        }
        if(row.Unknown || mode!=null)row.LocalKey=stable;
        if(mode!=null)Set(row,mode);
    }
    void Index(){
        legacy.Clear();
        foreach(var k in data.Keys){
            var group=LegacyGroup(k);
            if(group==null)continue;
            if(!legacy.TryGetValue(group,out var list))legacy[group]=list=new();
            list.Add(k);
        }
    }
    internal void Save(Setting row,string mode){
        if(row.LocalKey==null || row.Type=="readonly" || (mode!=null && !Modes.Contains(mode)))
            throw new InvalidOperationException("Invalid timing selection");
        if((File.Exists(path)?File.ReadAllText(path):null)!=snapshot)
            throw new IOException("Timing file changed. Reopen the panel.");
        var copy=new Dictionary<string,string>(data);
        var group=LegacyGroup(row.LocalKey.Substring(3));
        if(legacy.TryGetValue(group,out var matches))foreach(var old in matches)copy.Remove(old);
        if(mode==null)copy.Remove(row.LocalKey);else copy[row.LocalKey]=mode;
        var text="# Redux personal timing v2\n"+string.Concat(copy.Select(p=>p.Key+"\t"+p.Value+"\n"));
        var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(temp,text);
            File.Move(temp,path,true);
        }finally{if(File.Exists(temp))File.Delete(temp);}
        data=copy;snapshot=text;Index();Set(row,mode);
        if(mode==null && !row.Unknown)row.LocalKey=null;
    }
}

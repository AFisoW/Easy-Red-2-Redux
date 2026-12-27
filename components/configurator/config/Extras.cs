using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using BepInEx.Configuration;
namespace Redux.Settings;
internal record Extra(string FileName,string Identity,string Version,string Title)
{
    internal static IEnumerable<Extra> Read(string path)=>Parse(Profiles.Lines(path));
    internal static IEnumerable<Extra> Parse(IEnumerable<string> lines){
        foreach(var line in lines){
            if(line.StartsWith("#")||string.IsNullOrWhiteSpace(line))continue;
            var p=line.Split('|');
            if(p.Length!=4)throw new FormatException("Invalid package row");
            yield return new(p[0],p[1],p[2],p[3]);
        }
    }
    internal bool Match(string location,string id,string name,string version)=>
        string.Equals(Path.GetFileName(location),FileName,StringComparison.OrdinalIgnoreCase)
        && (Identity.StartsWith("@")?Identity=="@"+id:Identity==name)
        && (Version=="*"||version==Version);
}
internal record Location(string Id,string Section,int Page)
{
    internal (int,int) Restore(List<(string id,string section,int count)> groups){
        int i=groups.FindIndex(g=>g.id==Id && g.section==Section);
        return i<0?(0,0):(i,Math.Clamp(Page,0,Math.Max(0,(groups[i].count-1)/7)));
    }
}
internal static class Extras
{
    internal static Setting Bind(ConfigFile file,ConfigDefinition key){
        var e=file[key];
        var r=new Setting{File=file,Entry=e,Section=key.Section,Label=key.Key,Unknown=true,Type="readonly"};
        var t=e.SettingType;
        var a=e.Description.AcceptableValues;
        if(Profiles.IsReadOnly(e))return r;
        if(t==typeof(bool))r.Type="bool";
        else if(t==typeof(string) && a is AcceptableValueList<string> list){
            r.Choices=list.AcceptableValues;r.Type="choices";
        }else if(t.FullName=="UnityEngine.KeyCode" || t.FullName=="BepInEx.Unity.IL2CPP.Configuration.KeyboardShortcut")r.Type="key";
        else if(t.IsEnum && t.IsDefined(typeof(FlagsAttribute),false)){
            r.Choices=EditLogic.Flags(t);
            if(r.Choices.Length>0)r.Type="flags";
        }else if(t.IsEnum){
            r.Choices=Enum.GetNames(t);r.Type="enum";
        }else if(t==typeof(int) && a is AcceptableValueRange<int> ir){
            r.Type="int";r.Min=ir.MinValue;r.Max=ir.MaxValue;r.Step=1;
        }else if(t==typeof(long) && a is AcceptableValueRange<long>){
            r.Type="long";
        }else if(t==typeof(float) && a is AcceptableValueRange<float> fr && float.IsFinite(fr.MinValue) && float.IsFinite(fr.MaxValue)){
            r.Type="float";r.Min=fr.MinValue;r.Max=fr.MaxValue;r.Step=(r.Max-r.Min)/100;
        }
        else if(t==typeof(string) && a==null)r.Type="text";
        else if(t==typeof(float)||t==typeof(double)||t==typeof(int)||t==typeof(long)||
                t==typeof(short)||t==typeof(ushort)||t==typeof(uint)||t==typeof(ulong)||t==typeof(byte)||t==typeof(sbyte))
            r.Type="number";
        else if(t.FullName is "UnityEngine.Color" or "UnityEngine.Vector2" or "UnityEngine.Vector3" or "UnityEngine.Vector4" or "UnityEngine.Quaternion")
            r.Type="structured";
        if(r.Choices!=null && r.Choices.Length==0)r.Type="readonly";
        return r;
    }
}

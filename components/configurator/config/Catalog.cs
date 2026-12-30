using System.Security.Cryptography;
using System.Text;
using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Redux.Settings;
internal sealed class Package
{
    internal string Id,Assembly,Version,Title;
    internal List<string[]> Rows=new();
    internal static List<Package> Read(string path)=>Parse(Profiles.Lines(path));
    internal static List<Package> Parse(IEnumerable<string> lines){
        List<Package> mods=new();
        foreach(var raw in lines){
            var line=raw.Trim();
            if(line==""||line.StartsWith("#"))continue;
            var p=line.Split('|');
            if(line.StartsWith("@") && p.Length==4){
                mods.Add(new(){Id=p[0][1..],Assembly=p[1],Version=p[2],Title=p[3]});
            }else if(mods.Count>0 && p.Length>=4)mods[^1].Rows.Add(p);
            else throw new FormatException("Invalid manifest entry");
        }
        return mods;
    }
    internal static Package SelectProfile(IEnumerable<Package> candidates,string id,string assembly,string version,ConfigFile file){
        var exact=candidates.FirstOrDefault(p=>p.Matches(id,assembly,version));
        if(exact!=null)return exact;
        // A changed version can reuse compatible rows, never the whole file blindly.
        return Parse(Profiles.BuiltIn("ReduxManifest.txt")).FirstOrDefault(p=>p.Id==id && p.Assembly==assembly)
            ??candidates.FirstOrDefault(p=>p.Id==id && p.Assembly==assembly);
    }
    internal bool Matches(string id,string assembly,string version)=>id==Id && assembly==Assembly && version==Version;
}
internal sealed class Setting
{
    internal string GameId;
    internal Func<object> GameRead;
    internal Action<object> GameWrite;
    internal bool Game=>GameRead!=null;
    internal object Current=>Game?GameRead():Entry.BoxedValue;
    internal ConfigFile File;
    internal ConfigEntryBase Entry;
    internal string Section,Label,Type,SearchText="";
    internal double Min,Max,Step;
    internal bool AutoBlend(string id)=>id=="er2.reduxminimap" && Section=="Layers"
        && Entry?.Definition.Key=="TopoOpacity" && File.TryGetEntry<bool>("Layers","AutoTerrain",out var automatic) && automatic.Value;
    internal bool Restart,Unknown;
    internal string BaseMode,BaseSource;
    internal string Timing,LocalKey,Source="";
    internal string Caption=>Badge+(Type=="readonly" || Source==""?"":"  /  "+Source);
    internal string Badge=>Type=="readonly"?"READ ONLY":Restart?"RESTART REQUIRED":Unknown?"UNVERIFIED":Timing switch{
        "NEXT ROCK SCAN"=>"LIVE",
        "RESTART TO SHRINK POOLS" or "RESTART IF OFF AT STARTUP"=>"AUTO RELOAD",
        _=>Timing??"LIVE"
    };
    internal bool Automatic=>Badge is "LIVE" or "AUTO RELOAD";
    internal string Notice=>Type=="readonly"?"":Unknown?"Update timing is unverified. Restart the game to be safe.":Restart?"Restart the game to apply this change.":Timing switch{
        "NEXT ROCK SCAN"=>"Applies on the next rock scan.",
        "RESTART TO SHRINK POOLS"=>"Restart the game to reduce existing sound pools.",
        "RESTART IF OFF AT STARTUP"=>"If this feature was off at startup, restart the game to enable it.",
        "NEXT MISSION"=>"Applies when the next mission starts.",
        "AUTO RELOAD"=>"The plugin reloads saved changes automatically when enabled. Some effects may take longer.",
        _=>""
    };
    internal string[] Choices;
    internal static Setting Bind(ConfigFile file,string[] p)
    {
        var key=new ConfigDefinition(p[0],p[1]);
        if(!file.ContainsKey(key))return null;
        var e=file[key];
        var row=new Setting{File=file,Entry=e,Section=p[0],Label=p[2],Type=p[3],Restart=p[^1]=="restart"};
        var expected=p[3] switch{"bool"=>typeof(bool),"int"=>typeof(int),"float"=>typeof(float),_=>typeof(string)};
        if(e.SettingType!=expected)return null;
        if(expected==typeof(string))row.Choices=p[3].Split(',');
        if(expected==typeof(int)||expected==typeof(float)){
            row.Min=double.Parse(p[4],CultureInfo.InvariantCulture);
            row.Max=double.Parse(p[5],CultureInfo.InvariantCulture);
            row.Step=double.Parse(p[6],CultureInfo.InvariantCulture);
        }
        if(Profiles.IsReadOnly(e))row.Type="readonly";
        return row;
    }
    internal object Next(int step)
    {
        var v=Entry.BoxedValue;
        if(Type=="bool")return !(bool)v;
        if(Choices!=null){
            int pos=Array.FindIndex(Choices,x=>string.Equals(x,v.ToString(),StringComparison.Ordinal));
            var next=Choices[(pos+step+Choices.Length)%Choices.Length];return Type=="enum"?Enum.Parse(Entry.SettingType,next):next;
        }
        if(v is long number){
            var range=(AcceptableValueRange<long>)Entry.Description.AcceptableValues;
            return step<0?(number<=range.MinValue?range.MinValue:number-1):
                (number>=range.MaxValue?range.MaxValue:number+1);
        }
        var x=Math.Clamp(Convert.ToDouble(v)+step*Step,Min,Max);
        if(Type=="int")return (int)Math.Round(x);
        var result=(float)x;
        if(result==(float)v && step!=0)
            result=Math.Clamp(step>0?MathF.BitIncrement(result):MathF.BitDecrement(result),(float)Min,(float)Max);
        return result;
    }
    internal string Value=>Display(Entry.BoxedValue);
    internal static string Display(object value)=>value switch{
        null=>"",
        bool b=>b?"ON":"OFF",float f=>f.ToString("R",CultureInfo.InvariantCulture),
        "Day"=>"Day","Night"=>"Night","Sun"=>"Sun","Clock"=>"Clock",var v=>EditLogic.Format(v)};
}

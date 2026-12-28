using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
namespace Redux.Settings;
internal static class DisplayVersion
{
    static bool Parse(string raw,out Version number,out string label){
        number=null;label="";
        if(string.IsNullOrWhiteSpace(raw))return false;
        string s=raw.Trim().TrimStart('v','V').Split('+')[0];
        int i=s.IndexOf('-');
        string core=(i<0?s:s[..i]).Trim();
        if(!Version.TryParse(core,out var v))return false;
        number=new Version(v.Major,v.Minor,Math.Max(v.Build,0),Math.Max(v.Revision,0));
        label=number.ToString(number.Revision>0?4:3)+(i<0?"":s[i..]);
        return true;
    }
    internal static string Highest(string plugin,string file,string assembly){
        bool p=Parse(plugin,out var pv,out var pl);
        bool f=Parse(file,out var fv,out var fl);
        if(!f)f=Parse(assembly,out fv,out fl);
        return f && (!p || fv>pv)?fl:p?pl:"";
    }
    internal static string Read(string plugin,string location,Assembly asm){
        string file=null,assembly=null;
        try{assembly=asm.GetName().Version?.ToString();}catch{}
        try{if(File.Exists(location))file=FileVersionInfo.GetVersionInfo(location).FileVersion;}catch{}
        if(string.IsNullOrWhiteSpace(file))try{file=asm.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;}catch{}
        if (asm.GetName().Name=="ER2_PersonalModpack_QoL" && assembly=="1.0.0.0" &&
            Version.TryParse(plugin,out var old) && old.Build==20 && old.Major==0 && old.Minor==1) return "0.1.20";
        return Highest(plugin,file,assembly);
    }
}

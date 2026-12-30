using System;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using BepInEx.Configuration;
namespace Redux.Settings;

internal static class EditLogic
{
    internal static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
    internal static bool Numeric(Setting r)=>r.Type is "float" or "int" or "long" or "number";
    internal static bool Slider(Setting r)=>r.Type is "float" or "int" && r.Max>r.Min && r.Max-r.Min<=1e9;
    internal static string Format(object value)=>value switch{
        float f=>f.ToString("R",Inv),double d=>d.ToString("R",Inv),
        _=>Convert.ToString(value,Inv)??""
    };
    internal static string Slide(Setting r,double fraction){
        if(!Slider(r))throw new InvalidOperationException();
        fraction=Math.Clamp(fraction,0,1);
        double value=r.Min+(r.Max-r.Min)*fraction;
        if(r.Type=="int")return Format((int)Math.Round(value));
        return Format((float)value);
    }
    internal static object Parse(Setting r,string raw){
        var t=r.Entry.SettingType;
        object v;
        if(r.Type=="text"){
            if(raw.Contains('\n')||raw.Contains('\r')||raw.Contains('\0'))throw new FormatException("Only single-line text is supported.");
            v=raw;
        }else if(Numeric(r)){
            string s=raw.Trim().Replace(',','.');
            if(t==typeof(float)){
                if(!float.TryParse(s,NumberStyles.Float,Inv,out var f)||!float.IsFinite(f))throw new FormatException("Enter a finite number.");
                v=f;
            }else if(t==typeof(double)){
                if(!double.TryParse(s,NumberStyles.Float,Inv,out var d)||!double.IsFinite(d))throw new FormatException("Enter a finite number.");
                v=d;
            }else{
                try{v=Convert.ChangeType(s,t,Inv);}
                catch(Exception){throw new FormatException("Enter a whole number within the supported range.");}
            }
            if(r.Type is "float" or "int"){
                var n=Convert.ToDouble(v,Inv);
                if(n<(r.Type=="float"?(double)(float)r.Min:r.Min) || n>(r.Type=="float"?(double)(float)r.Max:r.Max))throw new FormatException($"Allowed range: {Format(r.Min)} to {Format(r.Max)}");
            }
        }else if(r.Type=="structured"){
            v=TomlTypeConverter.ConvertToValue(raw,t);
            if(!string.Equals(TomlTypeConverter.ConvertToString(v,t),raw,StringComparison.Ordinal))
                throw new FormatException("Use the exact BepInEx format shown in the original value.");
        }else throw new InvalidOperationException("No text editor for this setting.");
        if(r.Entry.Description.AcceptableValues?.IsValid(v)==false)throw new FormatException("Outside this mod's allowed values.");
        return v;
    }

    static ulong Bits(object v)=>Type.GetTypeCode(Enum.GetUnderlyingType(v.GetType())) switch{
        TypeCode.SByte=>unchecked((byte)Convert.ToSByte(v)),
        TypeCode.Int16=>unchecked((ushort)Convert.ToInt16(v)),
        TypeCode.Int32=>unchecked((uint)Convert.ToInt32(v)),
        TypeCode.Int64=>unchecked((ulong)Convert.ToInt64(v)),
        _=>Convert.ToUInt64(v)
    };
    internal static string[] Flags(Type t)=>Enum.GetNames(t).Where(n=>{
        ulong bit=Bits(Enum.Parse(t,n));
        return bit!=0 && (bit&(bit-1))==0;
    }).ToArray();
    internal static bool Marked(object v,string name)=>(Bits(v)&Bits(Enum.Parse(v.GetType(),name)))!=0;
    internal static object Flip(object v,string name)=>Enum.ToObject(v.GetType(),Bits(v)^Bits(Enum.Parse(v.GetType(),name)));
}

internal sealed class History
{
    readonly List<(Setting Row,object Before,object After)> edits=new();
    internal int Count=>edits.Count;
    internal void Clear()=>edits.Clear();
    internal void Forget(string path)=>edits.RemoveAll(x=>!x.Row.Game && string.Equals(Path.GetFullPath(x.Row.File.ConfigFilePath),path,StringComparison.OrdinalIgnoreCase));
    internal string Label=>Count==0?"Undo":$"Undo ({Count})";
    static bool Same(Setting a,Setting b){
        if(ReferenceEquals(a,b))return true;
        if(a.Game||b.Game)return a.Game && b.Game && a.GameId!=null && a.GameId==b.GameId;
        return a.Entry.SettingType==b.Entry.SettingType && a.Entry.Definition.Equals(b.Entry.Definition)
            && StringComparer.OrdinalIgnoreCase.Equals(a.File.ConfigFilePath,b.File.ConfigFilePath);
    }
    int Find(Setting row){
        for(int i=Count-1;i>=0;i--)if(Same(edits[i].Row,row))return i;
        return -1;
    }
    // A mod may reload or revert a value independently of the panel.
    internal void Refresh(){
        for(int i=Count-1;i>=0;i--){
            try{if(Equals(edits[i].Row.Current,edits[i].After))continue;}
            catch(Exception){continue;}
            edits.RemoveAt(i);
        }
    }
    internal void Commit(Saver writer,Setting row,object value,bool stepped=false){
        object old=row.Current;
        int pos=Find(row);
        bool maintained=pos>=0 && Equals(edits[pos].After,old);
        if(Equals(old,value)){
            if(pos>=0 && !maintained)edits.RemoveAt(pos);
            return;
        }
        object start=maintained?edits[pos].Before:old;
        // Only snap +/- round-off, never round typed input or change a tiny step.
        if(stepped && start is float f && value is float v && float.IsFinite(f) && float.IsFinite(v)){
            double tolerance=Math.Abs((double)MathF.BitIncrement(Math.Abs(f))-Math.Abs(f))*2;
            if(row.Step>tolerance*2 && Math.Abs((double)v-f)<=tolerance)value=start;
        }
        writer.Apply(row,value);
        if(pos>=0)edits.RemoveAt(pos);
        if(!Equals(value,start))edits.Add((row,start,value));
    }
    internal Setting Undo(Saver writer){
        if(Count==0)return null;
        var last=edits[^1];
        if(!Equals(last.Row.Current,last.After)){
            edits.RemoveAt(Count-1);
            throw new InvalidOperationException("Value changed outside this panel. Undo cancelled.");
        }
        writer.Apply(last.Row,last.Before);
        edits.RemoveAt(Count-1);
        return last.Row;
    }
}

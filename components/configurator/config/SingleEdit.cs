using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;
using BepInEx.Configuration;

namespace Redux.Settings;

internal static class SingleEdit
{
    // Latin1 is a reversible byte view. Only the new token is encoded as UTF-8.
    internal static byte[] Patch(byte[] bytes,ConfigDefinition def,string serialized){
        if(serialized.Contains('\r') || serialized.Contains('\n') || serialized.Trim()!=serialized)
            throw new InvalidDataException("Value cannot be represented on one line.");
        if(bytes.Contains((byte)0))throw new InvalidDataException("Unsupported config encoding.");
        try{new UTF8Encoding(false,true).GetCharCount(bytes);}
        catch(DecoderFallbackException){
            if((def.Section+def.Key+serialized).Any(c=>c>127))
                throw new InvalidDataException("Cannot safely write non-ASCII text in a legacy config.");
        }
        string Raw(string s)=>Encoding.Latin1.GetString(Encoding.UTF8.GetBytes(s));
        var input=Encoding.Latin1.GetString(bytes);
        var section=Raw(def.Section);
        var key=Raw(def.Key);
        var value=Raw(serialized);
        string nl=input.Contains("\r\n")?"\r\n":input.Contains('\n')?"\n":input.Contains('\r')?"\r":Environment.NewLine;
        int pos=input.StartsWith(Raw("\uFEFF"),StringComparison.Ordinal)?3:0;
        bool active=section.Length==0;
        int insert=active?pos:-1,from=-1,to=-1;
        while(pos<input.Length){
            int end=pos;
            while(end<input.Length && input[end]!='\r' && input[end]!='\n')end++;
            var line=input[pos..end];
            var trimmed=line.Trim(' ','\t');
            if(trimmed.StartsWith('[') && trimmed.EndsWith(']')){
                active=trimmed[1..^1]==section;
            }else if(active && !trimmed.StartsWith('#')){
                int eq=line.IndexOf('=');
                if(eq>=0 && line[..eq].Trim(' ','\t')==key){
                    if(from>=0)throw new InvalidDataException("Duplicate key in config.");
                    from=pos+eq+1;to=end;
                    while(from<to && input[from] is ' ' or '\t')from++;
                    while(to>from && input[to-1] is ' ' or '\t')to--;
                }
            }
            pos=end;
            if(pos<input.Length && input[pos]=='\r')pos++;
            if(pos<input.Length && input[pos]=='\n')pos++;
            if(active)insert=pos;
        }
        if(from>=0)return Encoding.Latin1.GetBytes(input[..from]+value+input[to..]);
        string add=key+" = "+value+nl;
        if(insert<0){insert=input.Length;add="["+section+"]"+nl+add;}
        if(insert>0 && input[insert-1] is not ('\n' or '\r'))add=nl+add;
        return Encoding.Latin1.GetBytes(input.Insert(insert,add));
    }
}

internal sealed class Saver
{
    readonly HashSet<string> saved=new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string,List<ConfigFile>> files=new(StringComparer.OrdinalIgnoreCase);
    readonly string folder;
    internal Saver(string folder){this.folder=folder;}
    internal void ResetFiles()=>files.Clear();
    internal void Register(ConfigFile file){
        string path=Path.GetFullPath(file.ConfigFilePath);
        if(!files.TryGetValue(path,out var list))files[path]=list=new();
        if(!list.Any(f=>ReferenceEquals(f,file)))list.Add(file);
    }
    internal void Apply(Setting row,object value){
        if(row.Type=="readonly")throw new InvalidOperationException("Read-only setting.");
        if(row.Game){row.GameWrite(value);return;}
        Register(row.File);
        string path=Path.GetFullPath(row.File.ConfigFilePath);
        var key=row.Entry.Definition;
        var copies=files[path].Where(f=>f.ContainsKey(key)).Select(f=>
            (file:f,entry:f[key],auto:f.SaveOnConfigSet,previous:f[key].BoxedValue)).ToArray();
        foreach(var c in copies){
            if(Profiles.IsReadOnly(c.entry) || c.entry.SettingType!=row.Entry.SettingType ||
               c.entry.Description.AcceptableValues?.IsValid(value)==false)
                throw new InvalidOperationException("Incompatible or locked setting.");
        }
        var encoded=TomlTypeConverter.ConvertToString(value,row.Entry.SettingType);
        if(!Equals(value,TomlTypeConverter.ConvertToValue(encoded,row.Entry.SettingType)))
            throw new InvalidDataException("Value loses precision in the config format.");
        bool exists=File.Exists(path);
        byte[] before=exists?File.ReadAllBytes(path):Array.Empty<byte>();
        Sidecars.Verify(row.File,before);
        var after=SingleEdit.Patch(before,key,encoded);
        if(exists && !saved.Contains(path)){
            Directory.CreateDirectory(folder);
            var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)))[..12];
            using(var backup=new FileStream(Path.Combine(folder,Path.GetFileName(path)+"."+hash+".bak"),FileMode.CreateNew,FileAccess.Write))
                backup.Write(before);
            saved.Add(path);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllBytes(temp,after);
            foreach(var c in copies)c.file.SaveOnConfigSet=false;
            foreach(var c in copies)if(!Equals(c.entry.BoxedValue,value))c.entry.BoxedValue=value;
            if(copies.Any(c=>!Equals(c.entry.BoxedValue,value)))throw new InvalidOperationException("Plugin rejected the value.");
            if(exists!=File.Exists(path) || (exists && !File.ReadAllBytes(path).SequenceEqual(before)))
                throw new IOException("Config changed during edit. Reopen F11.");
            File.Move(temp,path,exists);
            Sidecars.Saved(row.File,after);
        }catch{
            foreach(var c in copies.Reverse())if(!Equals(c.entry.BoxedValue,c.previous))c.entry.BoxedValue=c.previous;
            throw;
        }finally{
            foreach(var c in copies)c.file.SaveOnConfigSet=c.auto;
            if(File.Exists(temp))File.Delete(temp);
        }
    }
}

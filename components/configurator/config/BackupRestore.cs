using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using BepInEx.Configuration;

namespace Redux.Settings;

internal sealed partial class Saver
{
    internal sealed record Difference(string Section,string Label,string Current,string Restored,string Note);
    internal sealed class RestorePlan
    {
        internal readonly string Target;
        internal (ConfigEntryBase entry,object old)[] Reviewed;
        internal Difference[] Differences;
        internal readonly FileInfo Source;
        internal readonly byte[] Before,After;
        internal RestorePlan(string target,FileInfo source,byte[] before,byte[] after){
            Target=target;Source=source;Before=before;After=after;
        }
    }

    // Only the files recognized by the backup scanner are selectable.
    void CheckPair(string path,FileInfo source){
        var index=new BackupCleanup(Path.GetDirectoryName(folder),BackupCleanup.DefaultKeep);
        if(!index.Versions.TryGetValue(path,out var versions) ||
           !versions.Any(f=>f.FullName==source.FullName&&f.Length==source.Length&&
                f.LastWriteTimeUtc==source.LastWriteTimeUtc&&f.CreationTimeUtc==source.CreationTimeUtc))
            throw new IOException("Backup list changed. Refresh and select again.");
    }
    static byte[] ReadPlain(string path){
        BackupCleanup.CheckParents(Path.GetDirectoryName(path));
        if(!BackupCleanup.Plain(path))throw new IOException("Linked files cannot be restored.");
        return File.ReadAllBytes(path);
    }

    static Dictionary<ConfigDefinition,string> Values(byte[] bytes){
        var values=new Dictionary<ConfigDefinition,string>();
        using var reader=new StringReader(Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF'));
        string section="";
        while(reader.ReadLine() is string line){
            if(line.Contains('\0'))throw new InvalidDataException("Invalid backup encoding.");
            line=line.Trim();
            if(line.Length==0||line.StartsWith('#'))continue;
            if(line.StartsWith('[')&&line.EndsWith(']')){section=line[1..^1].Trim();continue;}
            int eq=line.IndexOf('=');
            if(eq<1||!values.TryAdd(new ConfigDefinition(section,line[..eq].Trim()),line[(eq+1)..].Trim()))
                throw new InvalidDataException("Invalid or duplicate setting in backup.");
        }
        if(values.Count==0)throw new InvalidDataException("No settings in backup.");
        return values;
    }
    internal RestorePlan Review(string path,FileInfo source){
        CheckPair(path,source);
        var before=ReadPlain(path);
        var after=ReadPlain(source.FullName);
        if(before.Length==0)throw new IOException("Current configuration is empty. Restore cancelled.");
        if(before.SequenceEqual(after))throw new IOException("Already using this backup. No changes made.");
        Values(after);
        return new RestorePlan(path,source,before,after);
    }

    static void ReplaceChecked(string path,byte[] expected,byte[] replacement){
        var tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        bool created=false;
        try{
            using(var output=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write)){
                created=true;output.Write(replacement);output.Flush(true);
            }
            if(!ReadPlain(tmp).SequenceEqual(replacement)||!ReadPlain(path).SequenceEqual(expected))
                throw new IOException("Configuration changed. Refresh and select again.");
            File.Replace(tmp,path,null);
            created=false;
        }finally{if(created)File.Delete(tmp);}
    }

    static List<(ConfigEntryBase entry,object old,object next)> Resolve(RestorePlan plan,
        Dictionary<ConfigDefinition,string> values,ConfigFile[] copies){
        var changes=new List<(ConfigEntryBase entry,object old,object next)>();
        foreach(var file in copies){
            Sidecars.Verify(file,plan.Before);
            int matches=0;
            foreach(var key in file.Keys){
                var entry=file[key];
                object next=entry.DefaultValue;
                if(values.TryGetValue(key,out var text)){
                    matches++;
                    next=TomlTypeConverter.ConvertToValue(text,entry.SettingType);
                }
                if(entry.Description.AcceptableValues?.IsValid(next)==false)
                    throw new InvalidDataException("Unsupported value for "+key.Key+".");
                changes.Add((entry,entry.BoxedValue,next));
            }
            if(matches==0&&file.Count!=0)throw new InvalidDataException("Backup does not match the loaded settings.");
        }
        return changes;
    }

    internal RestorePlan Preview(string path,FileInfo source,IEnumerable<Setting> rows){
        var plan=Review(path,source);
        var before=Values(plan.Before);
        var after=Values(plan.After);
        var copies=files.TryGetValue(path,out var registered)?registered.ToArray():Array.Empty<ConfigFile>();
        var changes=Resolve(plan,after,copies);
        plan.Reviewed=changes.Select(c=>(c.entry,c.old)).ToArray();
        var labels=new Dictionary<ConfigDefinition,Setting>();
        foreach(var row in rows)
            if(row.File!=null&&row.Entry!=null&&string.Equals(Path.GetFullPath(row.File.ConfigFilePath),path,StringComparison.OrdinalIgnoreCase))
                labels.TryAdd(row.Entry.Definition,row);
        var result=new List<Difference>();
        var known=new HashSet<ConfigDefinition>();
        void Add(ConfigDefinition key,string old,string next,string note){
            labels.TryGetValue(key,out var row);
            var label=string.IsNullOrWhiteSpace(row?.Label)?key.Key:row.Label;
            var section=string.IsNullOrWhiteSpace(row?.Section)?key.Section:row.Section;
            if(System.Text.RegularExpressions.Regex.IsMatch(key.Key+" "+label,@"password|secret|token|api[ _-]?key|credential|private[ _-]?key",System.Text.RegularExpressions.RegexOptions.IgnoreCase)){
                old="Hidden";next="Hidden";note="Sensitive value changed";
            }
            result.Add(new Difference(section,label,old,next,note));
        }
        foreach(var change in changes){
            var key=change.entry.Definition;
            if(!known.Add(key))continue;
            bool removed=!after.ContainsKey(key);
            bool added=!before.ContainsKey(key);
            string note=removed?"Default":added?"Added":"";
            var current=change.old;
            if(Equals(current,change.next)){
                if(added&&removed)continue;
                if(added){Add(key,"Not saved",Setting.Display(change.next),note);continue;}
                if(!removed&&before[key]==after[key])continue;
                try{current=TomlTypeConverter.ConvertToValue(before[key],change.entry.SettingType);}
                catch{current=before[key];}
                if(Equals(current,change.next)&&!removed)continue;
                note=removed?"Removed · default":"Saved value";
            }
            Add(key,Setting.Display(current),Setting.Display(change.next),note);
        }
        // A plugin can leave settings unbound. Compare these by section and key.
        foreach(var key in before.Keys.Union(after.Keys)){
            if(known.Contains(key))continue;
            bool hasOld=before.TryGetValue(key,out string old),hasNew=after.TryGetValue(key,out string next);
            if(old==next)continue;
            string DisplayRaw(string text)=>bool.TryParse(text,out bool b)?Setting.Display(b):text;
            Add(key,hasOld?DisplayRaw(old):"Not saved",hasNew?DisplayRaw(next):"Removed","File only");
        }
        plan.Differences=result.ToArray();
        return plan;
    }

    internal void Restore(RestorePlan plan){
        var path=plan.Target;
        CheckPair(path,plan.Source);
        if(!ReadPlain(plan.Source.FullName).SequenceEqual(plan.After)||!ReadPlain(path).SequenceEqual(plan.Before))
            throw new IOException("Files changed. Refresh and select again.");
        var values=Values(plan.After);
        var copies=files.TryGetValue(path,out var registered)?registered.ToArray():Array.Empty<ConfigFile>();
        var automatic=copies.Select(c=>c.SaveOnConfigSet).ToArray();
        var changes=Resolve(plan,values,copies);
        if(plan.Reviewed!=null&&!changes.Select(c=>(c.entry,c.old)).SequenceEqual(plan.Reviewed))
            throw new IOException("Live settings changed. Review the backup again.");
        // Persist the recovery copy before any live setting or active file changes.
        BackupCleanup.Save(folder,path,plan.Before);
        bool replaced=false;
        try{
            foreach(var file in copies)file.SaveOnConfigSet=false;
            ReplaceChecked(path,plan.Before,plan.After);
            replaced=true;
            foreach(var file in copies)file.Reload();
            foreach(var c in changes)
                if(!values.ContainsKey(c.entry.Definition)&&!Equals(c.entry.BoxedValue,c.next))c.entry.BoxedValue=c.next;
            if(changes.Any(c=>!Equals(c.entry.BoxedValue,c.next))||!ReadPlain(path).SequenceEqual(plan.After))
                throw new IOException("The plugin did not accept the restored settings.");
            foreach(var file in copies)Sidecars.Saved(file,plan.After);
        }catch when(replaced){
            try{
                ReplaceChecked(path,plan.After,plan.Before);
                foreach(var file in copies)file.Reload();
                foreach(var c in changes)if(!Equals(c.entry.BoxedValue,c.old))c.entry.BoxedValue=c.old;
            }catch{throw new IOException("Recovery incomplete. Current state was backed up. Restart and check settings.");}
            throw new IOException("Restore failed. Previous configuration recovered.");
        }finally{
            for(int i=0;i<copies.Length;i++)copies[i].SaveOnConfigSet=automatic[i];
        }
    }
}

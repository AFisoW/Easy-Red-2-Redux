using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Globalization;

namespace Redux.Settings;
internal sealed class BackupCleanup
{
    internal const int DefaultKeep=5;
    internal static readonly int[] Retention={1,3,5,10,20};
    internal const int RowsPerPage=8;
    internal static int ScrollPage(int current,float wheel,int last)=>
        Math.Clamp(current+Math.Sign(wheel),0,last);

    const string Pattern="yyyyMMdd-HHmmss-fff";
    static string Name(string path)=>Path.GetFileName(path)+"."+
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path)))[..12]+".bak";
    internal static bool Plain(string path)=>!File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint);
    internal static void CheckParents(string path){
        for(var d=new DirectoryInfo(path);d!=null;d=d.Parent)
            if(d.Exists&&!Plain(d.FullName))throw new IOException("Linked backup path. Operation stopped.");
    }
    static DateTime last;
    internal static void Save(string folder,string path,byte[] before){
        CheckParents(folder);
        var now=DateTime.Now;
        if(now<=last)now=last.AddMilliseconds(1);
        string dir;
        while(Directory.Exists(dir=Path.Combine(folder,now.ToString(Pattern,CultureInfo.InvariantCulture))))
            now=now.AddMilliseconds(1);
        last=now;
        Directory.CreateDirectory(dir);
        CheckParents(dir);
        using var output=new FileStream(Path.Combine(dir,Name(path)),FileMode.CreateNew,FileAccess.Write);
        output.Write(before);
        output.Flush(true);
    }

    readonly string root;
    internal readonly int Keep,Total;
    internal readonly List<FileInfo> Candidates=new();
    internal readonly SortedDictionary<string,List<FileInfo>> Versions=new(StringComparer.OrdinalIgnoreCase); 
    internal BackupCleanup(string config,int keep){
        if(!Retention.Contains(keep))throw new ArgumentOutOfRangeException(nameof(keep));
        Keep=keep;
        root=Path.GetFullPath(config);
        string folder=Path.Combine(root,"ReduxBackups");
        if(!Directory.Exists(folder))return;
        CheckParents(folder);
        var names=new Dictionary<string,string>(StringComparer.Ordinal);
        void Register(string dir){
            foreach(var file in Directory.EnumerateFiles(dir))
                if(file.EndsWith(".cfg",StringComparison.OrdinalIgnoreCase)&&Plain(file))names.Add(Name(file),file);
            foreach(var child in Directory.EnumerateDirectories(dir))
                if(!child.Equals(folder,StringComparison.OrdinalIgnoreCase)&&Plain(child))Register(child);
        }
        Register(root);
        var counts=new Dictionary<string,int>();
        foreach(var dir in Directory.GetDirectories(folder).OrderByDescending(x=>x,StringComparer.Ordinal)){
            if(!DateTime.TryParseExact(Path.GetFileName(dir),Pattern,CultureInfo.InvariantCulture,DateTimeStyles.None,out _)||!Plain(dir))continue;
            foreach(var file in new DirectoryInfo(dir).GetFiles()){
                if(!names.TryGetValue(file.Name,out var target)||!Plain(file.FullName)||file.Length==0)continue;
                Total++;
                if(!Versions.TryGetValue(target,out var versions))Versions[target]=versions=new();
                versions.Add(file);
                counts.TryGetValue(file.Name,out int count);
                counts[file.Name]=count+1;
                if(count>=keep)Candidates.Add(file);
            }
        }
    }

    internal string Run(Func<string,bool> recycle){
        var eligible=new BackupCleanup(root,Keep).Candidates.ToDictionary(f=>f.FullName);
        int moved=0,failed=0,skipped=0;
        foreach(var old in Candidates){
            try{
                if(!eligible.ContainsKey(old.FullName)){skipped++;continue;}
                CheckParents(old.DirectoryName);
                var current=new FileInfo(old.FullName);
                if(!current.Exists||!Plain(old.FullName)||old.Length!=current.Length||
                   old.LastWriteTimeUtc!=current.LastWriteTimeUtc||old.CreationTimeUtc!=current.CreationTimeUtc){skipped++;continue;}
                if(recycle(old.FullName))moved++;
                else failed++;
            }catch{failed++;}
        }
        return $"Moved to Recycle Bin: {moved}     Skipped: {skipped}     Failed: {failed}";
    }
}

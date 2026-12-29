using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Redux.Settings;

internal static class RangeCache
{
    internal static bool Supported(string id)=>id is "fieldOfView" or "analogSensibilityMultiplier" or
        "analogSensibilityAimingMultiplier" or "vehCameraDistance" or "gun_pos_x" or "gun_pos_y" or
        "gun_pos_z" or "forniture_density";

    internal static Dictionary<string,GameRange> Load(string path,string build){
        if(string.IsNullOrEmpty(build) || !File.Exists(path) || new FileInfo(path).Length>8192)return new();
        var lines=File.ReadAllLines(path);
        if(lines.Length!=2 || lines[0]!=build)return new();
        try{
            var data=JsonSerializer.Deserialize<Dictionary<string,GameRange>>(lines[1]);
            if(data==null)return new();
            foreach(var pair in data)
                if(!Supported(pair.Key) || !pair.Value.Valid || (pair.Key=="fieldOfView" && !pair.Value.Whole))return new();
            return data;
        }catch(JsonException){return new();}
    }
    internal static void Save(string path,string build,Dictionary<string,GameRange> data){
        if(string.IsNullOrEmpty(build))return;
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllLines(tmp,new[]{build,JsonSerializer.Serialize(data)});
            File.Move(tmp,path,true);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
}

using System;
using System.IO;
namespace ER2.ReduxMinimap;
internal static class LayerRevision {
 internal static string Stamp(string path){
    if(string.IsNullOrEmpty(path))return "";
    var f=new FileInfo(path);
    return f.Exists&&f.Length>0?path+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks:"";
 }
}

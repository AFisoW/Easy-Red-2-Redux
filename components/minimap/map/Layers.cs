using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
namespace ER2.ReduxMinimap;
internal sealed class GradedLayer
{
    Texture2D result;
    Palette requested,applied,working;
    Task<byte[]> pending;
    float due;
    bool failed;
    internal void Clear(){
        if(result!=null)UnityEngine.Object.Destroy(result);
        result=null;pending=null;requested=applied=default;failed=false;
    }
    internal Texture2D Resolve(Texture2D source,Palette next,float now,ref bool busy){
        if(source==null)return null;
        if(requested!=next){requested=next;due=now+.16f;failed=false;}
        if(next.Neutral)return source;
        if(result!=null && applied==next)return result;
        if(failed)return source;
        try{
            if(pending!=null){
                if(!pending.IsCompleted || busy)return result!=null?result:source;
                var finished=pending;pending=null;
                if(working==next){
                    var data=finished.GetAwaiter().GetResult();
                    busy=true;
                    var tex=new Texture2D(source.width,source.height,TextureFormat.RGBA32,false);
                    try{
                        tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
                        tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
                        var handle=GCHandle.Alloc(data,GCHandleType.Pinned);
                        try{tex.LoadRawTextureData(handle.AddrOfPinnedObject(),data.Length);}
                        finally{handle.Free();}
                        tex.Apply(false,true);
                    }catch{UnityEngine.Object.Destroy(tex);throw;}
                    if(result!=null)UnityEngine.Object.Destroy(result);
                    result=tex;applied=next;
                    return result;
                }
            }
            if(!busy && now>=due){
                busy=true;
                var pixels=source.GetPixels32();
                var bytes=MemoryMarshal.AsBytes(pixels.AsSpan()).ToArray();
                GC.KeepAlive(pixels);
                if(bytes.Length!=checked(source.width*source.height*4))throw new InvalidOperationException("Unexpected pixel format");
                working=next;
                // Only managed bytes and immutable numbers are used on the worker thread.
                pending=Task.Run(()=>next.Apply(bytes));
            }
        }catch(Exception e){failed=true;Plugin.Logger.LogWarning("Minimap palette: "+e.GetBaseException().Message);return source;}
        return result!=null?result:source;
    }
}
public sealed partial class MinimapRunner
{
    readonly GradedLayer groundGrade=new(),contourGrade=new(),detailGrade=new();
    Texture2D ring;
    int ringInset;
    bool ringRound;
    // A solid black backing would darken the map instead of revealing the world.
    Texture2D Outline(bool round,float size,float border){
        const int n=512;
        int inset=Math.Max(1,(int)Math.Round(n*border/(size+border*2)));
        if(ring!=null && ringInset==inset && ringRound==round)return ring;
        var pixels=new Color32[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float dx=Math.Abs(x+.5f-n/2),dy=Math.Abs(y+.5f-n/2);
            float d=round?MathF.Sqrt(dx*dx+dy*dy):Math.Max(dx,dy);
            float radius=round?254:256;
            if(d<=radius && d>=radius-inset)pixels[y*n+x]=new Color32(255,255,255,255);
        }
        if(ring!=null)UnityEngine.Object.Destroy(ring);
        ring=new Texture2D(n,n,TextureFormat.RGBA32,false);
        ring.hideFlags=HideFlags.DontUnloadUnusedAsset;ring.wrapMode=TextureWrapMode.Clamp;
        ring.SetPixels32(new Il2CppStructArray<Color32>(pixels));ring.Apply(false,true);
        ringInset=inset;ringRound=round;return ring;
    }
}

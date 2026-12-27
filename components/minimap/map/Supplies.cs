using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using U=UnityEngine.Object;
namespace ER2.ReduxMinimap;
public sealed partial class MinimapRunner {
 // Keep managed closures, collections and supply scanning off the injected behaviour.
 private SupplyOverlay supplyOverlay;
 private bool supplyUnavailable;
 private sealed class SupplyOverlay {
 internal void Reset(){scanAt=0;supplies.Clear();}
 internal void ResetHud(){supplyPool.Clear();nativePool.Clear();}
 readonly List<UnityEngine.UI.Image> nativePool=new();
 internal void Dispose(){
    foreach(var icon in supplyIcons)if(icon!=null)U.Destroy(icon);
 }
 readonly List<(Vector3 pos,int kind,Sprite native)> supplies=new();
 readonly List<Vector2> occupied=new();
 readonly HashSet<string> crateNames=new();
 static readonly Vector2[] steps={Vector2.zero,Vector2.right,Vector2.left,Vector2.up,Vector2.down,new(1,1),new(-1,1),new(-1,-1),new(1,-1)};
 void Separate(RawImage image,float size){
    var rt=image.rectTransform;var origin=rt.anchoredPosition;
    float d=rt.sizeDelta.x;
    foreach(var step in steps){
        var v=origin+step*d;
        if(Plugin.Circle.Value?(v-new Vector2(size*.5f,size*.5f)).sqrMagnitude>Mathf.Pow(size*.5f-d*.5f,2):
            v.x<d*.5f||v.x>size-d*.5f||v.y<d*.5f||v.y>size-d*.5f)continue;
        bool free=true;
        foreach(var other in occupied)if((v-other).sqrMagnitude<d*d*.85f){free=false;break;}
        if(!free)continue;
        if(step!=Vector2.zero)rt.anchoredPosition=v;
        occupied.Add(v);return;
    }
    occupied.Add(origin);
 }
 readonly List<RawImage> supplyPool=new();
 readonly Texture2D[] supplyIcons=new Texture2D[4];
 float scanAt;
 string supplyReport="",supplyError="";
 // Original monochrome silhouettes on small, dark plates.
 static readonly string[][] shapes={
 new[]{"..#..#..#..",".##.##.##..",".##.##.##..","...........",".##.##.##..",".##.##.##..",".##.##.##..",".##.##.##..","...........",".##.##.##..","..........."},
 new[]{"...........","..#..#..#..","..#..#..#..","...#####...",".#########.","###########","##.......##","###########",".#########.","...........","..........."},
 new[]{"....#####..","....##..##.","...####..#.","..##.##..##",".###.###..#.","...........",".###.###...",".###.###...","...........","..##.##....","...###....."},
 new[]{"......##...",".....###...",".....###..#",".....######","....######.","...###.....","..###......",".###.......","####.......","#.##.......","###........"}};
 Texture2D SupplyTexture(int kind){
    if(supplyIcons[kind]!=null)return supplyIcons[kind];
    var tex=new Texture2D(32,32,TextureFormat.RGBA32,false);
    var pixels=new Color32[1024];
    for(int y=0;y<32;y++)for(int x=0;x<32;x++){
        int dx=x-16,dy=y-16;
        if(dx*dx+dy*dy>250)continue;
        bool ink=x>=5&&x<27&&y>=5&&y<27&&shapes[kind][10-(y-5)/2][(x-5)/2]=='#';
        pixels[y*32+x]=ink?new Color32(255,235,174,255):new Color32(9,17,21,202);
    }
    tex.SetPixels32(pixels);tex.Apply(false,true);
    return supplyIcons[kind]=tex;
 }
 void ScanSupplies(){
    supplies.Clear();
    var found=new int[4];int other=0,originals=0;
    void Add(Vector3 p,int kind,Sprite sprite=null){
        if(!ValidTarget(p))return;
        if(kind<0){if(sprite==null)return;other++;}else found[kind]++;
        if(sprite!=null && sprite.texture!=null)originals++;
        supplies.Add((p,kind,sprite));
    }
    foreach(var item in U.FindObjectsByType<RepairStation>(FindObjectsSortMode.None)){
        if(item==null||!item.isActiveAndEnabled)continue;
        Sprite repair=null;
        try{
            var marker=item.GetComponentInChildren<ShowMapIcon>();
            if(marker!=null)repair=marker.GetSprite();
            if(repair==null)repair=Soldier.GetRepairIconCached();
            if(repair==null)repair=Soldier.repair_icon;
        }catch(Exception e){if(supplyError!=e.Message){supplyError=e.Message;Plugin.Logger.LogWarning("Repair sprite: "+e.Message);}}
        Add(item.transform.position,SupplyKind.Repair,repair);
    }
    foreach(var item in U.FindObjectsByType<AmmoRefillCrate>(FindObjectsSortMode.None)){
        if(item==null||!item.isActiveAndEnabled)continue;
        try{
        var sprite=item.icon;
        if(item.UICanvas!=null && (sprite==null||SupplyKind.Identify(sprite.name)<0)){
            try{
                var mapSprite=item.UICanvas.GetSprite()??item.UICanvas.icon;
                if(mapSprite!=null && (sprite==null||SupplyKind.Identify(mapSprite.name)>=0))
                    sprite=mapSprite;
            }catch(Exception){ /* The crate also exposes its icon directly. */ }
        }
        if(sprite==null)sprite=item.GetIcon();
        var contents=item.overrideContent;
        string content=null;
        if(contents!=null)foreach(string value in contents){
            int k=SupplyKind.Identify(value);
            if(k==SupplyKind.Mines||k==SupplyKind.Grenades){content=value;break;}
        }
        int kind=SupplyKind.Resolve(sprite==null?null:sprite.name,item.name,content,contents==null||contents.Length==0);
        Add(item.transform.position,kind,sprite);
        if(crateNames.Count<16){
            string sample=item.name+" / "+(sprite==null?"-":sprite.name)+" / "+(contents!=null&&contents.Length>0?contents[0]:"-")+" => "+kind;
            if(crateNames.Add(sample))Plugin.Logger.LogInfo("Supply prefab: "+sample);
        }
        }catch(Exception e){if(supplyError!=e.Message){supplyError=e.Message;Plugin.Logger.LogWarning("Crate: "+e.Message);}}
    }
    // Some map props only provide a map icon, without a crate component.
    var icons=ShowMapIcon.allIcons;
    if(icons!=null)for(int i=0;i<icons.Count;i++){
        var icon=icons[i];
        if(icon==null||!icon.isActiveAndEnabled||icon.icon==null)continue;
        int kind=SupplyKind.Identify(icon.icon.name);
        if(kind<0||icon.GetComponentInParent<AmmoRefillCrate>()!=null||icon.GetComponentInParent<RepairStation>()!=null)continue;
        // Avoid drawing loose ordnance and deployed mines as supply points.
        if(kind==1||kind==2){
            string prop=(icon.name+" "+(icon.transform.parent==null?"":icon.transform.parent.name)).ToLowerInvariant();
            if(!prop.Contains("crate")&&!prop.Contains("box")&&!prop.Contains("supply")&&!prop.Contains("refill"))continue;
        }
        var p=icon.GetWorldPosition();
        bool duplicate=false;
        foreach(var s in supplies)if(kind==s.kind&&(s.pos-p).sqrMagnitude<1f){duplicate=true;break;}
        if(!duplicate)Add(p,kind,icon.icon);
    }
    string report=$"Supply markers: ammo={found[0]}, mines={found[1]}, grenades={found[2]}, repair={found[3]}, other={other}, ER2 sprites={originals}/{supplies.Count}";
    if(report!=supplyReport){supplyReport=report;Plugin.Logger.LogInfo(report);}
 }
 internal void DrawSupplies(MinimapRunner map,float l,float b,float w,float h,float size,float margin,float scale){
    int used=0;
    try{
        if(!Plugin.SupplyEnabled.Value){scanAt=0;return;}
        if(Time.unscaledTime>=scanAt){
            scanAt=Time.unscaledTime+6f;
            ScanSupplies();
        }
        occupied.Clear();
        foreach(var s in supplies){
            if(s.kind>=0&&!Plugin.SupplyTypes[s.kind].Value)continue;
            float dx=((s.pos.x-map.entry.X)/map.entry.Width-l)/w-.5f,dy=((s.pos.z-map.entry.Z)/map.entry.Height-b)/h-.5f;
            if(Plugin.Circle.Value?dx*dx+dy*dy>.25f:Mathf.Max(Mathf.Abs(dx*map.mapCos-dy*map.mapSin),Mathf.Abs(dx*map.mapSin+dy*map.mapCos))>.5f)continue;
            bool native=s.native!=null&&s.native.texture!=null;
            if(!native&&s.kind<0)continue;
            if(used==supplyPool.Count){
                var img=map.MakeImage("Supply");
                img.rectTransform.pivot=new Vector2(.5f,.5f);
                // Let Unity handle packed sprites and their aspect ratio. Reuse the child across scans.
                var types=new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<Il2CppSystem.Type>(1);
                types[0]=Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>();
                var go=new GameObject("ER2 supply icon",types);
                var glyph=go.AddComponent<UnityEngine.UI.Image>();
                glyph.rectTransform.SetParent(img.rectTransform,false);
                glyph.rectTransform.anchorMin=new Vector2(.07f,.07f);
                glyph.rectTransform.anchorMax=new Vector2(.93f,.93f);
                glyph.rectTransform.offsetMin=glyph.rectTransform.offsetMax=Vector2.zero;
                glyph.raycastTarget=false;glyph.preserveAspect=true;
                nativePool.Add(glyph);
                supplyPool.Add(img);
            }
            var image=supplyPool[used];
            var icon=nativePool[used];
            icon.enabled=native;
            if(native && icon.sprite!=s.native)icon.sprite=s.native;
            image.texture=native?map.CircleTexture():SupplyTexture(s.kind);
            map.PlaceMarker(image,s.pos,l,b,w,h,size,margin,scale,19f*Mathf.Clamp(Plugin.SupplyScale.Value,.5f,3));
            Separate(image,size);
            float opacity=Mathf.Clamp01(Plugin.SupplyOpacity.Value);
            image.color=native?new Color(.035f,.055f,.065f,.56f*opacity):new Color(1,1,1,opacity);
            if(native)icon.color=new Color(1,1,1,opacity);
            used++;
        }
    }catch(Exception e){if(supplyError!=e.Message){supplyError=e.Message;Plugin.Logger.LogWarning("Supply markers: "+e.Message);}}
    finally{for(int i=used;i<supplyPool.Count;i++){supplyPool[i].enabled=false;nativePool[i].enabled=false;}}
 }
}
}

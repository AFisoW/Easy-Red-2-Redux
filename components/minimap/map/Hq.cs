using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using UnityEngine;
using UnityEngine.UI;
namespace ER2.ReduxMinimap;
public sealed partial class MinimapRunner {
 private HqOverlay hq;
 private sealed class HqOverlay {
    const BindingFlags Any=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
    const string Id="com.antigravity.easyred2.humanai";
    readonly Dictionary<(Type,string),FieldInfo> fields=new();
    readonly Dictionary<string,MethodInfo> methods=new();
    readonly List<RawImage> pool=new();
    readonly List<(Vector2 a,Vector2 b,Vector2? bend,Color color,string label)> routes=new();
    readonly List<(Vector2 center,float radius,Color color,string label)> zones=new();
    readonly List<(Vector2 center,float x,float z,float yaw,Color color,bool box)> areas=new();
    readonly Dictionary<object,(Color,string)> roles=new();
    Type api,config;
    MethodInfo flank,clock,format,clean;
    FieldInfo highlight,hasWaypoint,waypointX,waypointZ;
    Type rowType;
    bool localOnly,optionalWarning;
    int ownIndex=-1;
    string ownLabel;
    Color Gold=>highlight?.GetValue(null) is Color c?c:new Color(1f,.84f,.24f);
    void WarnOptional(Exception ex){
        if(optionalWarning)return;
        optionalWarning=true;
        Plugin.Logger.LogWarning("Optional HQ route unavailable: "+ex.GetBaseException().Message);
    }
    void BindOptional(Assembly asm){
        var core=asm.GetType("EasyRed2HumanAI.AiCore");
        var policy=asm.GetType("EasyRed2HumanAI.Logic.CommandAndHqPolicy");
        var output=typeof(Vector3).MakeByRefType();
        flank=core?.GetMethod("TryResolveSquadActiveFlankWaypoint",Any,null,new[]{typeof(Squad),typeof(float),output,output},null);
        clock=core?.GetMethod("get_FastTime",Any,null,Type.EmptyTypes,null);
        format=core?.GetMethod("FormatSquadPhoneticCallsign",Any,null,new[]{typeof(Squad)},null);
        clean=policy?.GetMethod("CleanHqCallsign",Any,null,new[]{typeof(string)},null);
        highlight=api.GetField("HqColPlayerHighlight",Any);
    }
    string LocalName(Squad squad){
        if(!options.HighlightOwn||squad==null||format==null||clean==null)return null;
        try{
            if(format.Invoke(null,new object[]{squad}) is string name && name.Length>0)
                return (clean.Invoke(null,new object[]{name}) as string)?.Trim();
        }catch(Exception e){WarnOptional(e);}
        return null;
    }
    Vector2? Waypoint(object row,Vector2 a,Vector2 b){
        if(!options.Bends)return null;
        if(rowType!=row.GetType()){
            rowType=row.GetType();
            hasWaypoint=rowType.GetField("HasWaypoint",Any);
            waypointX=rowType.GetField("WaypointX",Any);
            waypointZ=rowType.GetField("WaypointZ",Any);
        }
        if(hasWaypoint?.GetValue(row) is true && waypointX?.GetValue(row) is float x && waypointZ?.GetValue(row) is float z){
            var w=new Vector2(x,z);
            if(TacticalMath.ValidBend((w-a).sqrMagnitude,(b-w).sqrMagnitude))return w;
        }
        return null;
    }
    // Never consult cached net data when the player loses radio contact.
    void LocalFlank(Soldier player,Squad squad){
        if(squad==null||flank==null||clock==null||player.transform==null)return;
        object[] args={squad,clock.Invoke(null,null),null,null};
        if(flank.Invoke(null,args) is not true||args[2] is not Vector3 via||args[3] is not Vector3 end||end.sqrMagnitude<=1)return;
        var pos=player.transform.position;
        var a=new Vector2(pos.x,pos.z);var w=new Vector2(via.x,via.z);var b=new Vector2(end.x,end.z);
        if(!TacticalMath.ValidBend((w-a).sqrMagnitude,(b-w).sqrMagnitude))return;
        routes.Add((a,b,w,options.HighlightOwn?Gold:new Color(.24f,.56f,1f),""));
        localOnly=true;
    }
    HqOptions options;
    bool checkedMod,linked;
    float retry;
    string state="";
    int used,stampLimit;
    float cx,cz,zoom,sin,cos,size,scale;
    MinimapRunner owner;
    void Status(string text){
        if(state==text)return;
        state=text;Plugin.Logger.LogInfo("Battle Hardened overlay: "+text);
    }
    object Get(object obj,string name){
        var t=obj as Type??obj.GetType();
        if(!fields.TryGetValue((t,name),out var f))
            fields[(t,name)]=f=t.GetField(name,Any)??throw new MissingFieldException(t.Name,name);
        return f.GetValue(f.IsStatic?null:obj);
    }
    object Call(string name,params object[] args){
        if(!methods.TryGetValue(name,out var m))
            methods[name]=m=api.GetMethod(name,Any)??throw new MissingMethodException(name);
        return m.Invoke(null,args);
    }
    bool Enabled(string name)=>Get(config,name) is ConfigEntry<bool> f && f.Value;
    Vector2 World(object e,string prefix="")=>new((float)Get(e,prefix+"X"),(float)Get(e,prefix+"Z"));
    internal void Reset(){routes.Clear();zones.Clear();areas.Clear();linked=localOnly=false;ownIndex=-1;retry=0;}
    internal void ResetHud(){pool.Clear();}
    internal void Poll(Soldier player){
        routes.Clear();zones.Clear();areas.Clear();linked=localOnly=false;ownIndex=-1;
        options=new HqOptions(
            Plugin.HqEnabled.Value,
            Plugin.HqRoutes.Value,
            Plugin.HqArrows.Value,
            Plugin.HqCallsigns.Value,
            Plugin.HqRoles.Value,
            Plugin.HqRoleColors.Value,
            Plugin.HqZones.Value,
            Plugin.HqObjectives.Value,
            Plugin.HqArtillery.Value,
            Plugin.HqDanger.Value,
            Plugin.HqSmoke.Value,
            Plugin.HqOutlines.Value,
            Plugin.HqFill.Value,
            Plugin.HqLabels.Value,
            Plugin.HqWaypointRoutes.Value, Plugin.HqWaypointPips.Value, Plugin.HqHighlightOwn.Value, Plugin.HqOwnNoSignal.Value);
        if(!options.Visible||Time.unscaledTime<retry)return;
        try{
            if(!checkedMod){
                checkedMod=true;
                if(!IL2CPPChainloader.Instance.Plugins.TryGetValue(Id,out var p)||p.Instance==null){Status("optional plugin absent");return;}
                var asm=p.Instance.GetType().Assembly;
                api=asm.GetType("EasyRed2HumanAI.VeteranAndTacticsPatches",true);
                config=asm.GetType("EasyRed2HumanAI.VisionConfig",true);
                try{BindOptional(asm);}catch(Exception e){WarnOptional(e);}
                Status("detected "+p.Instance.GetType().Assembly.GetName().Version);
            }
            if(api==null||config==null)return;
            if(!Enabled("EnableMod")||!Enabled("EnableRadioMapHqOverlay")){Status("disabled by AI settings");return;}
            if(player==null||!player.IsAlive)return;
            var squad=player.joinedSquad;
            object[] args={player,squad,true,null};
            int side=(int)Call("ResolveKnownLocalPlayerSideIndex",args);
            if(side is not (0 or 1)){Status("unknown side");return;}
            int link=Convert.ToInt32(Call("ResolveLocalPlayerHqMapLinkMode",player,squad,args[3],null));
            if(link is <1 or >3){
                if(options.Offline(link))LocalFlank(player,squad);
                Status(localOnly?"no HQ link, own flank only":"no HQ link");return;
            }
            int bends=0;
            var snap=Get(api,"_hqNetSide"+side);
            if(!TacticalMath.Allowed(side,(int)Get(snap,"SideIdx"),link,(bool)Get(snap,"HasData"))){Status("waiting for friendly snapshot");return;}
            if(options.Squads && Get(snap,"Squads") is Array squads){
                string local=LocalName(squad);
                var pos=string.IsNullOrEmpty(local)||player.transform==null?Vector3.zero:player.transform.position;
                float nearest=float.MaxValue;
                int count=Math.Min(squads.Length,Math.Min(64,(int)Get(snap,"SquadCount")));
                for(int i=0;i<count;i++){
                    var row=squads.GetValue(i);
                    var a=World(row);var b=World(row,"Target");
                    if(!float.IsFinite((b-a).sqrMagnitude)||(b-a).sqrMagnitude<1)continue;
                    var role=Get(row,"Role");
                    if(!roles.TryGetValue(role,out var style)){
                        style=((Color)Call("GetHqRoleColor",role),(string)Call("GetHqRoleBadge",role));
                        roles[role]=style;
                    }
                    string name=(Get(row,"Callsign") as string??"").Trim().ToUpperInvariant();
                    var bend=Waypoint(row,a,b);
                    if(bend.HasValue)bends++;
                    if(name.Length>0&&name.Equals(local,StringComparison.OrdinalIgnoreCase)){
                        float distance=(a-new Vector2(pos.x,pos.z)).sqrMagnitude;
                        if(distance<nearest){nearest=distance;ownIndex=routes.Count;}
                    }
                    routes.Add((a,b,bend,options.RoleColors?style.Item1:new Color(.24f,.56f,1f),options.Tag(name,style.Item2)));
                    if(ownIndex==routes.Count-1){
                        // Apply the highlight only after all duplicate callsigns have been resolved.
                        ownLabel=options.Tag(name,style.Item2,true);
                    }
                }
            }
            if(options.Markers && Get(snap,"Zones") is Array array){
                int count=Math.Min(array.Length,Math.Min(64,(int)Get(snap,"ZoneCount")));
                for(int i=0;i<count;i++){
                    var row=array.GetValue(i);
                    var center=World(row);float r=(float)Get(row,"Radius");
                    if(!float.IsFinite(center.sqrMagnitude)||!float.IsFinite(r)||r<=0)continue;
                    var style=Get(row,"Kind").ToString() switch{
                        "ArtilleryBarrage"=>("Arty","ARTY"),"SmokeScreen"=>("Smoke","SMK"),"DangerHotspot"=>("Danger","HOT"),_=>("","")};
                    if(options.Show(style.Item2))zones.Add((center,r,(Color)Get(api,"HqCol"+style.Item1+"Zone"),style.Item2));
                }
            }
            linked=true;
            Status($"friendly side={side}, link={link}, routes={routes.Count}, bends={bends}, own={ownIndex>=0}, zones={zones.Count}");
        }catch(Exception e){retry=Time.unscaledTime+8;Status("unavailable: "+e.GetBaseException().Message);}
    }
    internal bool Areas=>linked&&options.Boundaries;
    internal void Objective(MissionObjective o,Vector3 p,Color color){
        if(!Areas)return;
        try{
            bool box=o.objectiveShape==ObjectiveShape.Box;
            Vector3 dims=box?o.objectiveBoxSize:Vector3.one*(2*o.objectiveRadius);
            float yaw=box?o.objectiveYaw:0;
            if(dims.x>0&&dims.z>0&&float.IsFinite(dims.x+dims.z+yaw))
                areas.Add((new Vector2(p.x,p.z),dims.x,dims.z,yaw,color,box));
        }catch(Exception){ /* Optional objective geometry. */ }
    }
    Vector2 Project(Vector2 p){
        var r=TacticalMath.Project(p.x,p.y,cx,cz,zoom,sin,cos,size);
        return new Vector2(r.x,r.y);
    }
    bool Inside(Vector2 p,float pad=0)=>p.x>=-pad&&p.y>=-pad&&p.x<size+pad&&p.y<size+pad;
    void Stamp(Vector2 p,float w,float h,float angle,Color color,Texture2D tex=null){
        if(used>=stampLimit||!Inside(p,(w+h)*.5f))return;
        if(used==pool.Count){
            var obj=owner.MakeImage("HQ");
            obj.rectTransform.pivot=new Vector2(.5f,.5f);
            obj.rectTransform.SetSiblingIndex(3+used);
            pool.Add(obj);
        }
        var image=pool[used++];image.enabled=true;
        image.texture=tex??Texture2D.whiteTexture;image.color=color;
        var rt=image.rectTransform;rt.sizeDelta=new Vector2(w,h);rt.anchoredPosition=p;rt.localRotation=Quaternion.Euler(0,0,angle);
    }
    void Line(Vector2 a,Vector2 b,float width,Color color){
        var d=b-a;
        Stamp((a+b)*.5f,d.magnitude,width,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,color);
    }
    void Label(Vector2 p,string text,Color color){
        if(!Inside(p)||string.IsNullOrEmpty(text))return;
        int n=Math.Min(12,text.Length);float step=5.8f*scale;
        Stamp(p,step*(n+1),11*scale,0,new Color(.02f,.03f,.05f,.79f));
        color=Color.Lerp(color,Color.white,.6f);color.a=1;
        for(int i=0;i<n;i++){
            char c=char.ToUpperInvariant(text[i]);if(c<'A'||c>'Z')continue;
            Stamp(p+Vector2.right*((i-(n-1)*.5f)*step),step*1.52f,step*1.52f,0,color,owner.LetterTexture(c));
        }
    }
    void Area(Vector2 p,float w,float h,float angle,Color color,bool box){
        if(!Inside(p,(w+h)*.5f))return;
        if(options.Fill){color.a=.18f;Stamp(p,w,h,angle,color,box?null:owner.CircleTexture());}
        if(!options.Outlines)return;
        color.a=.9f;
        if(!box){
            var prev=p+Vector2.right*w*.5f;
            for(int i=1;i<=16;i++){
                float a=i*Mathf.PI/8;
                var point=p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*w*.5f;
                Line(prev,point,1.3f*scale,color);prev=point;
            }
        }else{
            float a=angle*Mathf.Deg2Rad;
            var x=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*w*.5f;
            var y=new Vector2(-Mathf.Sin(a),Mathf.Cos(a))*h*.5f;
            Line(p-x-y,p+x-y,1.6f*scale,color);Line(p-x+y,p+x+y,1.6f*scale,color);
            Line(p-x-y,p-x+y,1.6f*scale,color);Line(p+x-y,p+x+y,1.6f*scale,color);
        }
    }
    bool InFrame(Vector2 point)=>TacticalMath.InFrame(point.x,point.y,size,Plugin.Circle.Value);
    // Each segment is independently clipped by the existing circular / square HUD mask.
    void Leg(Vector2 start,Vector2 end,Color c,float width){
        Line(start,end,width+1.5f*scale,new Color(1,1,1,.69f));
        Line(start,end,width,c);
    }
    void DrawRoute(int index){
        var r=routes[index];
        bool own=index==ownIndex;
        var a=Project(r.a);var b=Project(r.b);
        var col=own?Gold:r.color;col.a=.97f;
        if(options.Arrows){
            float width=(own||localOnly?2.45f:1.75f)*scale;
            var last=a;
            if(r.bend.HasValue){
                last=Project(r.bend.Value);
                Leg(a,last,col,width);
            }
            Leg(last,b,col,width);
            if(r.bend.HasValue&&options.Pips&&InFrame(last)){
                Stamp(last,7*scale,7*scale,0,Color.white);
                Stamp(last,4*scale,4*scale,0,col);
            }
            var d=b-last;
            if(InFrame(b)&&d.magnitude>=8*scale){
                var dir=d.normalized;
                var tip=b-dir*Math.Min(8*scale,d.magnitude*.4f);
                var v=new Vector2(-dir.y,dir.x)*3.1f*scale;
                Line(b,tip+v,2*scale,col);Line(b,tip-v,2*scale,col);
            }
        }
        Label(options.Arrows?a+Vector2.down*(8*scale):a,own?ownLabel:r.label,col);
    }
    internal void Draw(MinimapRunner map,float left,float bottom,float uw,float vh,float pixels,float factor){
        used=0;
        try{
            if(!linked&&!localOnly)return;
            owner=map;size=pixels;scale=factor;sin=map.mapSin;cos=map.mapCos;
            zoom=size/(uw*map.entry.Width);
            cx=map.entry.X+(left+uw*.5f)*map.entry.Width;
            cz=map.entry.Z+(bottom+vh*.5f)*map.entry.Height;
            stampLimit=ownIndex>=0?496:520; // Reserve space for the highlighted player route.
            if(linked&&options.Zones){
                foreach(var a in areas)Area(Project(a.center),a.x*zoom,a.z*zoom,map.mapRotation-a.yaw,a.color,a.box);
                foreach(var z in zones){
                    var p=Project(z.center);float d=Math.Max(10*scale,z.radius*zoom*2);
                    Area(p,d,d,0,z.color,false);
                    if(options.Labels)Label(p,z.label,z.color);
                }
            }
            for(int i=0;i<routes.Count;i++)if(i!=ownIndex)DrawRoute(i);
            stampLimit=520;
            if(ownIndex>=0)DrawRoute(ownIndex);
        }catch(Exception e){linked=localOnly=false;retry=Time.unscaledTime+8;Status("drawing paused: "+e.Message);}
        finally{for(int i=used;i<pool.Count;i++)pool[i].enabled=false;}
    }
 }
}

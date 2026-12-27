using UnityEngine;
using UnityEngine.UI;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using EasyRed2HumanAI;
namespace UnityEngine {
 public record struct Vector2(float x,float y){
    public float sqrMagnitude=>x*x+y*y;
    public float magnitude=>MathF.Sqrt(sqrMagnitude);
    public Vector2 normalized=>this*(1/magnitude);
    public static Vector2 right=>new(1,0);
    public static Vector2 down=>new(0,-1);
    public static Vector2 operator +(Vector2 a,Vector2 b)=>new(a.x+b.x,a.y+b.y);
    public static Vector2 operator -(Vector2 a,Vector2 b)=>new(a.x-b.x,a.y-b.y);
    public static Vector2 operator *(Vector2 a,float b)=>new(a.x*b,a.y*b);
 }
 public record struct Vector3(float x,float y,float z){
    public float sqrMagnitude=>x*x+y*y+z*z;
    public static Vector3 zero=>default;
    public static Vector3 one=>new(1,1,1);
    public static Vector3 operator *(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);
 }
 public record struct Color(float r,float g,float b,float a=1){
    public static Color white=>new(1,1,1);
    public static Color Lerp(Color a,Color b,float t)=>a;
 }
 public class Texture2D{public static Texture2D whiteTexture=new();}
 public class Time{public static float unscaledTime=1;}
 public class Mathf{public static float PI=MathF.PI,Rad2Deg=180/PI,Deg2Rad=PI/180;public static float Atan2(float y,float x)=>MathF.Atan2(y,x);public static float Cos(float a)=>MathF.Cos(a);public static float Sin(float a)=>MathF.Sin(a);}
 public class Quaternion{public static float Euler(float a,float b,float c)=>c;}
}
namespace UnityEngine.UI {
 public class RawImage{
    public bool enabled;public Texture2D texture;public Color color;
    public RawImage rectTransform=>this;public float localRotation;public Vector2 pivot,sizeDelta,anchoredPosition;
    public void SetSiblingIndex(int i){}
 }
}
class Squad{}
class Soldier{public bool IsAlive=true;public Squad joinedSquad=new();public Soldier transform=>this;public Vector3 position=new(30,0,50);}
enum ObjectiveShape{Box}
class MissionObjective{public ObjectiveShape objectiveShape=>ObjectiveShape.Box;public Vector3 objectiveBoxSize=>Vector3.one;public float objectiveRadius=>1;public float objectiveYaw=>0;}
namespace BepInEx.Configuration {class ConfigEntry<T>{ public T Value;public ConfigEntry(T value){Value=value;} }}
namespace BepInEx.Unity.IL2CPP {class IL2CPPChainloader{public static IL2CPPChainloader Instance=new();public Dictionary<string,objectWrapper> Plugins=new();}class objectWrapper{public object Instance=new EasyRed2HumanAI.VisionConfig();}}
namespace EasyRed2HumanAI {
 class VisionConfig{public static ConfigEntry<bool> EnableMod=new(true),EnableRadioMapHqOverlay=new(true);}
 class AiCore{
    public static float FastTime=>5;
    public static string FormatSquadPhoneticCallsign(Squad s)=>"Foxtrot";
    public static bool active=true;
    public static bool TryResolveSquadActiveFlankWaypoint(Squad s,float time,out Vector3 via,out Vector3 end){
        via=new(30,0,75);end=new(70,0,75);return active&&time==5;
    }
 }
 namespace Logic{class CommandAndHqPolicy{public static string CleanHqCallsign(string s)=>s.ToUpperInvariant();}}
 class OldRow{public string Callsign="FOXTROT",Role="FLANK";public float X=30,Z=50,TargetX=70,TargetZ=75;}
 class Row:OldRow{public bool HasWaypoint=true;public float WaypointX=30,WaypointZ=75;}
 class Snapshot{public bool HasData=true;public int SideIdx=0,SquadCount=1,ZoneCount=0;public object[] Squads={new Row()};public object[] Zones={};}
 class VeteranAndTacticsPatches{
    public static int link=1;
    public static Snapshot _hqNetSide0=new();
    public static Color HqColPlayerHighlight=new(1,.8f,0);
    public static Color GetHqRoleColor(string role)=>new(.5f,0,.5f);
    public static string GetHqRoleBadge(string role)=>role;
    public static int ResolveKnownLocalPlayerSideIndex(Soldier s,Squad q,bool b,out int f){f=0;return 0;}
    public static int ResolveLocalPlayerHqMapLinkMode(Soldier s,Squad q,int f,out string msg){msg="";return link;}
 }
}
namespace ER2.ReduxMinimap {
 class TestLog{public void LogInfo(string s)=>Console.WriteLine(s);public void LogWarning(string s)=>throw new Exception(s);}
 class Plugin{public static TestLog Logger=new();
public static ConfigEntry<bool> HqArrows=new(true);
public static ConfigEntry<bool> HqLabels=new(true);
public static ConfigEntry<bool> HqRoutes=new(true);
public static ConfigEntry<bool> HqEnabled=new(true);
public static ConfigEntry<bool> HqZones=new(true);
public static ConfigEntry<bool> HqWaypointPips=new(true);
public static ConfigEntry<bool> HqHighlightOwn=new(true);
public static ConfigEntry<bool> HqOwnNoSignal=new(true);
public static ConfigEntry<bool> Circle=new(true);
public static ConfigEntry<bool> HqWaypointRoutes=new(true);
public static ConfigEntry<bool> HqObjectives=new(true);
public static ConfigEntry<bool> HqArtillery=new(true);
public static ConfigEntry<bool> HqOutlines=new(true);
public static ConfigEntry<bool> HqCallsigns=new(true);
public static ConfigEntry<bool> HqDanger=new(true);
public static ConfigEntry<bool> HqSmoke=new(true);
public static ConfigEntry<bool> HqFill=new(true);
public static ConfigEntry<bool> HqRoleColors=new(true);
public static ConfigEntry<bool> HqRoles=new(true);
 }
 public sealed partial class MinimapRunner {
    float mapRotation=0,mapCos=1,mapSin=0;
    (float X,float Z,float Width,float Height) entry=(0,0,100,100);
    List<RawImage> images=new();
    RawImage MakeImage(string s){var i=new RawImage();images.Add(i);return i;}
    Texture2D LetterTexture(char c)=>new();
    Texture2D CircleTexture()=>new();
    public static void Main(){
        var m=new MinimapRunner();var player=new Soldier();
        m.hq=new HqOverlay();
        RawImage[] Frame(){
            m.hq.Poll(player);m.hq.Draw(m,0,0,1,1,100,1);
            return m.images.Where(i=>i.enabled).ToArray();
        }
        void Test(bool ok,string s){if(!ok)throw new Exception(s);Console.WriteLine("PASS "+s);}
        Test(Frame().Length==0,"absent");
        IL2CPPChainloader.Instance.Plugins.Add("com.antigravity.easyred2.humanai",new());
        m.hq=new HqOverlay();
        var f=Frame();
        Test(f[0].anchoredPosition==new Vector2(30,62.5f)&&f[2].anchoredPosition==new Vector2(50,75)&&f[4].anchoredPosition==new Vector2(30,75)&&f[5].color.r==1&&f.Length==17,"both legs, gold pip, head and full YOU FLANK");
        m.mapCos=0;m.mapSin=1;
        Test(Frame()[4].anchoredPosition==new Vector2(25,30),"rotated waypoint");
        m.mapCos=1;m.mapSin=0;
        Plugin.HqWaypointPips.Value=false;Test(Frame().Length==15,"pip off");
        Plugin.HqWaypointRoutes.Value=false;Test(Frame().Length==13,"direct");
        Plugin.HqWaypointPips.Value=Plugin.HqWaypointRoutes.Value=true;
        Plugin.HqHighlightOwn.Value=false;Test(Frame()[5].color.r==.5f,"role color");
        var snap=VeteranAndTacticsPatches._hqNetSide0;
        snap.Squads[0]=new OldRow();Test(Frame().Length==11,"legacy");
        snap.Squads[0]=new Row{WaypointX=float.NaN};Test(Frame().Length==11,"invalid waypoint");
        snap.Squads[0]=new Row{WaypointZ=120};Test(Frame().Length==13,"offscreen turn");
        snap.Squads[0]=new Row{TargetZ=120};Test(Frame().Length==13,"offscreen target");
        snap.SideIdx=1;Test(Frame().Length==0,"wrong side");
        snap.SideIdx=0;VeteranAndTacticsPatches.link=0;
        VeteranAndTacticsPatches._hqNetSide0=null;
        Test(Frame().Length==8&&!m.hq.Areas,"no signal without snapshot");
        Plugin.HqOwnNoSignal.Value=false;Test(Frame().Length==0,"offline disabled");
        Plugin.HqOwnNoSignal.Value=true;AiCore.active=false;Test(Frame().Length==0,"expired flank");
        AiCore.active=true;VeteranAndTacticsPatches.link=4;Test(Frame().Length==0,"spectator");
        VeteranAndTacticsPatches._hqNetSide0=new();VeteranAndTacticsPatches.link=2;
        Test(Frame().Length==15,"reconnected");
        VisionConfig.EnableRadioMapHqOverlay.Value=false;Test(Frame().Length==0,"AI master switch");
    }
 }
}

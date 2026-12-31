// Test doubles only. No Unity runtime or native detours.
namespace BepInEx.Configuration {
 public class ConfigEntry<T>{ public T Value=default!; }
 public class ConfigDescription{public ConfigDescription(string a,object? b,string c){}}
 public class ConfigFile{public Dictionary<string,ConfigEntry<bool>> settings=new();
 public ConfigEntry<bool> Bind(string s,string k,bool v,ConfigDescription d)=>settings[k]=new(){Value=v};}
}
namespace HarmonyLib {
 public static class Priority{public const int Normal=4,First=8,Last=0;}
 public class HarmonyMethod{public HarmonyMethod(Type t,string m){}public int priority;}
 public class Harmony{ public void Patch(object m,params HarmonyMethod[] a){} }
 public static class AccessTools{public static string Method(Type t,string n)=>n;public static System.Reflection.MethodInfo[] GetDeclaredMethods(Type t)=>t.GetMethods();}
}
namespace UnityEngine{
 public partial class GUI{}
 public class GUIContent{public string text;public GUIContent(string s)=>text=s;}
 public partial struct Rect{public float x,y,width,height;}
 public static class Screen{public static int width=300;public static int height=>100;}
}
public class GuiExtension{}
public class Plugin{public static Plugin Logger=new();public void LogInfo(string t){} public void LogWarning(string t)=>throw new Exception(t);}
public class Player{public int ActorNumber=1;public string NickName="";public bool IsInactive,IsLocal;}
public class SyncSoldier{public bool controlled_by_player;public Soldier soldier=null!;public Player Controller=new();public Player? Owner;}
public class Soldier{public bool IsAlive;public string name_surname="Bot";public SyncSoldier? soldierSyncher;public int UINamePos()=>0;}
public class CursorSoldierData{public Soldier soldier=null!;}
public class PlayerController{public static bool transition;public static bool InRespawnCameraTransition()=>transition;public static PlayerController currentController=new();public Soldier ControlledCharacter=new();public List<CursorSoldierData> cursorSoldiers=new();}
public class ResourcesManager{public static string GetNickname()=>"Local";public static ResourcesManager mainCamera=new();public (float x,float y,float z) WorldToScreenPoint(int i)=>(0,100,1);}

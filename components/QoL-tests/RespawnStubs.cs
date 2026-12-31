public static class RespawnPanel{public static bool InRespawningView,GUIenabled,IsFactionSelectionOpen;}
public static class Pause{public static bool paused;public static bool IsPaused()=>paused;}
public class PlayerGUI{
 public static PlayerGUI instance=new();public static bool selection;
 public static bool IsSelectingSquad()=>selection;
 public int calls;
 public void RespawnNewSquad()=>calls++;
}
namespace UnityEngine{
 public class Time{public static float unscaledTime;}
 public enum FontStyle{Bold}
 public enum TextAnchor{MiddleCenter}
 public class Color {public Color(float r,float g,float b,float a){} public static Color white=new(1,1,1,1);}
 public class Texture2D{public static Texture2D whiteTexture=new();}
 public class Event{public static Event current=new();public int mousePosition;}
 public partial struct Rect{
 public Rect(float x,float y,float width,float height){this.x=x;this.y=y;this.width=width;this.height=height;}
 public bool Contains(int p)=>false;
 }
 public class GUIStyle{public GUIStyle(GUIStyle? other){} public TextAnchor alignment;public FontStyle fontStyle;public int fontSize;public bool wordWrap;
 public GUIStyle normal=>this;public GUIStyle active=>this;public GUIStyle hover=>this;public Color textColor=Color.white;}
 public partial class GUI{
 public static GUI skin=new();public GUIStyle label=new(null); public static int depth;
 public static Color color=Color.white,contentColor=Color.white;
 public static void DrawTexture(Rect area,Texture2D texture){}
 public static bool click;public static int count;public static Rect last;
 public static bool Button(Rect area,string caption,GUIStyle style){last=area;count++;return click;}
 }
}
public class SquadSoldierLabel{public static Soldier? pendingSpawnSoldier;public static void BeginSpawnOnUnit(){}}

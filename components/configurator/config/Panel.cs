using System;
using System.Linq;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;
namespace Redux.Settings;
public sealed partial class Window
{
    static readonly Color Ink=new(.06f,.078f,.09f,.985f), Rail=new(.082f,.108f,.123f,1),
        Muted=new(.67f,.73f,.76f),Gold=new(1f,.8f,.39f),White=new(.94f,.96f,.96f),
        Tile=new(.125f,.155f,.17f),Hover=new(.22f,.26f,.27f),Green=new(.51f,.86f,.69f);
    const float PanelHeight=858;
    static readonly string[] explanations={
        "Applies immediately or on\nthe next relevant action.",
        "The mod reloads changes\nif auto reload is enabled.",
        "Applies when the next\nmission starts.",
        "Restart Easy Red 2 to\napply the change."
    };
    [HideFromIl2Cpp] void DrawLegend(){
        float width=(912+extra)/4f;
        Box(R(10,772,912+extra,76),Rail);
        for(int i=0;i<captions.Length;i++){
            float x=10+i*width;
            var accent=i<2?Green:Gold;
            if(i>0)Box(R(x,783,1,54),Hover);
            Text(R(x+15,778,width-28,21),captions[i],13,accent,true);
            Text(R(x+15,799,width-28,43),explanations[i],14,White);
        }
    }
    GUIStyle style;
    float scale,x0,y0,extra,naturalExtra;
    bool measureRail=true;
    [HideFromIl2Cpp] void MeasureRail(){
        style.fontStyle=FontStyle.Bold;
        style.wordWrap=false;
        float width=260;
        foreach(var group in filter.All.Take(150)){
            style.fontSize=17;
            width=Math.Max(width,style.CalcSize(new GUIContent(group.Title)).x);
            style.fontSize=11;
            width=Math.Max(width,style.CalcSize(new GUIContent(group.Mod.ToUpperInvariant())).x);
        }
        naturalExtra=Math.Clamp(Mathf.Ceil(width)+18-178,100,270);
        measureRail=false;
    }
    bool paint,click;
    Vector2 mouse;
    Setting hovered,failed;
    string helpText;
    float helpOffset,helpHeight,helpScale,wheel;
    [HideFromIl2Cpp] void ShowHelp(Setting row,string id){
        if(!paint && wheel==0)return;
        style.wordWrap=true;
        try{
            style.fontSize=Math.Max(10,Mathf.RoundToInt(14*scale));
            style.fontStyle=FontStyle.Normal;
            style.alignment=TextAnchor.UpperLeft;
            if(hovered!=row || helpScale!=scale){
                hovered=row;helpScale=scale;helpOffset=0;
                string instruction=row.AutoBlend(id)?"Automatic selection is on. The manual value is saved for later.":row.Type switch{
                    "key"=>"Left-click to capture a key. Right-click for the full list, including mouse buttons.",
                    "flags"=>"Click the value to toggle individual flags.",
                    "bool" or "readonly"=>"",
                    _ when row.Choices!=null=>"Click the value to search choices, or use - and +.",
                    _ when EditLogic.Slider(row)=>"Click the value to type or drag a slider. You can also use - and +.",
                    _=>"Click the value to edit it."
                };
                helpText=(instruction.Length>0?instruction+"\n":"")+(failed==row?status+"\n":"")+(row.Type=="readonly"?"":(row.AutoBlend(id)?"Manual value: ":"Current value: ")+row.Value+"\n")+(row.Notice.Length==0?"":row.Notice+"\n")+Help.Describe(hints,id,row);
                helpHeight=style.CalcHeight(new GUIContent(helpText),(878+extra)*scale)+4;
            }
            var view=R(26,628,880+extra,94);
            float max=Math.Max(0,helpHeight-view.height);
            helpOffset=Math.Clamp(helpOffset+wheel*36*scale,0,max);
            if(!paint)return;
            Box(R(10,589,912+extra,177),Rail);
            Text(R(26,594,631+extra,29),row.Label+"   /   "+row.Caption,13,Gold,true);
            if(max>0)Text(R(665+extra,594,239,29),"Shift + wheel   "+Math.Round(100*helpOffset/max)+"%",13,Muted,false,true);
            style.fontSize=Math.Max(10,Mathf.RoundToInt(14*scale));
            style.fontStyle=FontStyle.Normal;style.alignment=TextAnchor.UpperLeft;
            GUI.BeginGroup(view);
            try{
                GUI.color=White;
                GUI.Label(new Rect(0,-helpOffset,view.width,Math.Max(view.height,helpHeight)),helpText,style);
            }finally{GUI.EndGroup();}
        }finally{style.wordWrap=false;}
    }
    [HideFromIl2Cpp] Rect R(float x,float y,float w,float h)=>new Rect(x0+x*scale,y0+y*scale,w*scale,h*scale);
    [HideFromIl2Cpp] void Box(Rect r,Color color){
        if(!paint)return;
        GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);
    }
    [HideFromIl2Cpp] void Text(Rect r,string value,int size,Color color,bool bold=false,bool center=false){
        if(value==null)return;
        if(!paint)return;
        style.fontSize=Math.Max(10,Mathf.RoundToInt(size*scale));
        style.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        style.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.color=color;GUI.Label(r,value,style);
    }
    [HideFromIl2Cpp] bool Button(float x,float y,float w,float h,string label,bool hot=false){
        var r=R(x,y,w,h);bool over=r.Contains(mouse);
        Box(r,over?Hover:hot?new Color(.23f,.2f,.135f):Tile);
        Text(r,label,15,hot?Gold:White,true,true);
        if(!click||!over)return false;
        click=false;return true;
    }
    [HideFromIl2Cpp] void Brand(float x,float y){
        Text(R(x,y,250,42),"Redux Control Center",21,White,true);
        Text(R(x+252,y,83,42),Plugin.Badge,16,Gold,true);
    }
    [HideFromIl2Cpp] void DrawPanel(){
        Box(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.018f,.024f,.56f));
        Box(R(0,0,932+extra,PanelHeight),Ink);Box(R(0,0,932+extra,3),Gold);
        Text(R(24,7,320,26),"GobbyLab",18,Gold,true);
        Brand(24,33);
        if(Button(790+extra,8,116,32,Plugin.Key.Value+"   Close")){Close();return;}
        if(filter.Choices.Count>0){
            if(Button(365,8,410+extra,32,"",picking || filter.Selected>=0)){
                picking=!picking;filter.Center();hovered=null;return;
            }
            Text(R(377,8,352+extra,32),filter.Label,filter.Label.Length>48?12:15,White,true);
            Text(R(734+extra,8,40,32),picking?"^":"v",15,Gold,true,true);
            if(picking && !paint){DrawPicker();return;}
        }
        if(!picking)Toolbar();
        if(!paint && !picking && pending==null && editing==null && Button(451+extra,729,107,32,"Backups",true)){backups=true;RefreshBackups();return;}
        if(!paint && !picking && pending==null && editing==null && Button(570+extra,729,162,32,"Game Settings",true)){OpenOptions(0);return;}
        if(!paint && !picking && Button(747+extra,729,159,32,"Hotkeys",true)){
            ReadKeys();board=true;searchFocus=false;hovered=null;status="Click a layout to save it. Mod timing still applies.";
            Plugin.Logger.LogInfo($"Hotkeys: {bindings.Count(b=>b.Main!=KeyCode.None)} assigned, {byCode.Count} distinct main keys");
            return;
        }
        if(wheel!=0 && groups.Count>0 && editing==null && pending==null && !picking){
            int dir=Math.Sign(wheel);
            if(R(0,82,217+extra,506).Contains(mouse)){
                index=Math.Clamp(index+dir,0,groups.Count-1);page=0;hovered=null;return;
            }
            if(R(220+extra,82,712,506).Contains(mouse) && groups[index].Rows.Count>7 && !Event.current.shift){
                page=Math.Clamp(page+dir,0,(groups[index].Rows.Count-1)/7);hovered=null;return;
            }
        }
        Box(R(0,82,217+extra,506),Rail);
        int start=index/8*8;
        if(groups.Count>8){
            if(Button(14,90,88+extra/2,31,"Previous")){index=Math.Max(0,start-8);page=0;return;}
            if(Button(110+extra/2,90,92+extra/2,31,"Next")){if(start+8<groups.Count){index=start+8;page=0;}return;}
        }
        for(int i=start;i<Math.Min(start+8,groups.Count);i++){
            int y=(groups.Count>8?126:91)+(i-start)*56;
            var tab=R(10,y,197+extra,54);
            bool active=i==index;
            if(active||tab.Contains(mouse))Box(tab,active?Tile:Hover);
            if(active)Box(R(10,y+6,3,42),Gold);
            Text(R(23,y+4,178+extra,19),groups[i].Mod.ToUpperInvariant(),11,Muted,true);
            style.wordWrap=true;
            Text(R(23,y+19,178+extra,34),groups[i].Title,groups[i].Title.Length>36?15:17,active?Gold:White,true);
            style.wordWrap=false;
            if(click && tab.Contains(mouse)){click=false;index=i;page=0;return;}
        }
        string hint=groups.Count==0 && filter.Query.Length>0?"No results. Clear the search with X or choose another mod.":status;
        if(mouse.x<x0+(217+extra)*scale){
            for(int j=start;j<Math.Min(start+8,groups.Count);j++)
                if(R(10,(groups.Count>8?126:91)+(j-start)*56,197+extra,54).Contains(mouse))
                    hint=groups[j].Mod+"  /  "+groups[j].Title;
        }
        Text(R(26,598,880,36),R(451+extra,729,107,32).Contains(mouse)?"Review configuration backups and choose how many to keep per file.":hint,15,Muted);
        Text(R(26,632,880+extra,26),"Click a value to edit it. Ctrl+F searches settings. Ctrl+Z restores the last changed setting to its original value.",14,Muted);
        Text(R(26,662,880+extra,26),"Timing tells you when a saved change takes effect in the game. UNVERIFIED means the timing is unknown.",14,White);
        Text(R(26,688,880+extra,26),"Click Timing... to record what you observed. This only changes your personal label.",14,White);
        if(groups.Count>0){
            if(Button(26,729,132,31,"<  Previous mod")){MoveMod(-1);return;}
            if(Button(170,729,132,31,"Next mod  >")){MoveMod(1);return;}
            Text(R(311,728,138+extra,31),$"Section {index+1} of {groups.Count}",14,Muted);
        }
        if(groups.Count==0)return;
        var g=groups[index];
        style.wordWrap=true;
        var heading=g.Mod+"   /   "+g.Title;
        Text(R(245+extra,86,510,56),heading,heading.Length>44?17:21,White,true);
        style.wordWrap=false;
        int pages=(g.Rows.Count+6)/7;
        if(pages>1){
            if(Button(770+extra,98,36,32,"<")){page=(page+pages-1)%pages;return;}
            Text(R(807+extra,98,62,32),$"{page+1} / {pages}",14,Muted,true,true);
            if(Button(870+extra,98,36,32,">")){page=(page+1)%pages;return;}
        }
        for(int i=page*7;i<Math.Min(g.Rows.Count,page*7+7);i++){
            var row=g.Rows[i];int y=146+60*(i%7);
            Box(R(241+extra,y,665,57),Rail);
            bool lockedBlend=row.AutoBlend(g.Id);
            Text(R(257+extra,y+4,312,29),row.Label,16,lockedBlend?Muted:White,true);
            Text(R(257+extra,y+29,row.LocalKey==null?312:217,24),row.Caption,11,row.Automatic?Green:Gold,true);
            if(pending==null && editing==null && !picking && R(241+extra,y,665,57).Contains(mouse)){
                if(row.LocalKey!=null && R(478+extra,y+30,96,24).Contains(mouse)){
                    Box(R(10,589,912+extra,177),Rail);
                    Text(R(26,601,880+extra,28),"Timing  /  When does this change take effect?",16,Gold,true);
                    Text(R(26,636,880+extra,26),"After testing the setting, click Timing... and select the label that matches what you observed.",14,White);
                    Text(R(26,665,880+extra,26),"Confirm saves a personal label across compatible updates. It cannot change how the mod works.",14,White);
                    Text(R(26,694,880+extra,26),row.Unknown?"Unsure? Leave it UNVERIFIED.":"To remove your label, click Timing... again and choose Clear confirmation.",14,Muted);
                }else ShowHelp(row,g.Id);
            }
            if(row.LocalKey!=null && Button(478+extra,y+30,96,24,"Timing...")){
                pending=row;chosen=row.Timing;problem="";return;
            }
            if(lockedBlend){
                Text(R(591+extra,y+10,288,36),"Auto   /   Manual: "+row.Value,14,Muted,false,true);
                continue;
            }
            if(row.Type=="readonly"){
                Text(R(591+extra,y+10,288,36),"Read only",15,Muted,true,true);
                continue;
            }
            bool key=row.Type=="key";
            if(key && right && R(591+extra,y+10,187,36).Contains(mouse)){BeginEdit(row,true);return;}
            if(row.Type=="bool"){
                if(Button(591+extra,y+10,187,36,row.Value,(bool)row.Entry.BoxedValue))Apply(row,1);
            }else if(key || row.Type is "flags" or "text" or "structured" or "number"){
                if(Button(591+extra,y+10,187,36,string.IsNullOrEmpty(row.Value)?"Edit...":row.Value)){BeginEdit(row,false);return;}
            }else{
                if(Button(591+extra,y+10,36,36,"-"))Apply(row,-1);
                if(Button(630+extra,y+10,109,36,row.Value,true)){BeginEdit(row,false);return;}
                if(Button(742+extra,y+10,36,36,"+"))Apply(row,1);
            }
            if(Button(791+extra,y+10,101,36,"Default"))Apply(row,0);
        }
    }
    GUI.WindowFunction modal;
    bool useFallback;
    const int WindowId=716223;
    public void OnGUI(){
        if(!opened)return;
        if(!useFallback){
            int prior=GUI.depth;
            try{
                GUI.depth=-32000;
                modal??=(GUI.WindowFunction)(Action<int>)DrawModal;
                GUI.ModalWindow(WindowId,new Rect(0,0,Screen.width,Screen.height),modal,"",GUIStyle.none);
                return;
            }catch(Exception ex){
                useFallback=true;Plugin.Logger.LogWarning("Modal input fallback: "+ex.Message);
            }finally{GUI.depth=prior;}
        }
        DrawModal(WindowId);
    }
    [HideFromIl2Cpp] void DrawModal(int id){
        if(!opened)return;
        var e=Event.current;
        if(e.type==EventType.KeyDown || e.type==EventType.KeyUp){
            try{if(e.type==EventType.KeyDown)KeyInput(e);}
            catch(Exception err){failure=err.Message;Plugin.Logger.LogWarning(err.Message);}
            e.Use();return;
        }
        right=e.type==EventType.MouseDown && e.button==1;
        if(e.type==EventType.MouseDown && !picking && e.button==0)searchFocus=false;
        if(right && capturing){capturing=false;right=false;e.Use();return;}
        paint=e.type==EventType.Repaint;
        click=e.type==EventType.MouseDown && e.button==0;
        wheel=e.type==EventType.ScrollWheel?e.delta.y:0;
        if(!paint&&!click&&!right && wheel==0 && !(dragging && (e.type==EventType.MouseDrag || e.type==EventType.MouseUp))){
            if(e.type==EventType.MouseDown || e.type==EventType.MouseUp || e.type==EventType.MouseDrag)e.Use();
            return;
        }
        int depth=GUI.depth;
        var old=GUI.color;var content=GUI.contentColor;
        try{
            if(style==null){
                style=new GUIStyle(GUI.skin.label);
                style.normal.textColor=Color.white;style.wordWrap=false;style.clipping=TextClipping.Clip;style.richText=false;
                style.padding.left=style.padding.right=style.padding.top=style.padding.bottom=0;
            }
            GUI.depth=-30000;GUI.contentColor=Color.white;
            if(measureRail)MeasureRail();
            extra=board?468:Screen.width<1280?Math.Min(naturalExtra,135):naturalExtra;
            scale=Math.Min(Screen.width/(980f+extra),Screen.height/(PanelHeight+40f));
            scale=Math.Min(scale,Math.Max(1f,Screen.height/940f));
            x0=Mathf.Round((Screen.width-(932+extra)*scale)*.5f);y0=Mathf.Round((Screen.height-PanelHeight*scale)*.5f);
            mouse=e.mousePosition;
            if(backups){DrawBackups();if(!paint)e.Use();return;}
            if((pending==null && editing==null) || paint){
                if(gamePage)DrawGameOptions();else if(board)Keyboard();else DrawPanel();
            }
            if(editing!=null)DrawEditor(e);
            if(pending!=null)TimingDialog();
            if(paint && picking)DrawPicker();
            if(paint && !board && !gamePage){
                DrawLegend();
                // Hover help paints over the footer. Draw both actions above it.
                if(!picking && pending==null && editing==null){
                    Button(451+extra,729,107,32,"Backups",true);
                    Button(570+extra,729,162,32,"Game Settings",true);
                    Button(747+extra,729,159,32,"Hotkeys",true);
                }
            }
            if(!paint)e.Use();
        }catch(Exception ex){Close();Plugin.Logger.LogWarning(ex.ToString());}
        finally{GUI.color=old;GUI.contentColor=content;GUI.depth=depth;}
    }
}

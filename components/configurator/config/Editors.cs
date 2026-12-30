using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;
using BepInEx.Configuration;
using Shortcut=BepInEx.Unity.IL2CPP.Configuration.KeyboardShortcut;

namespace Redux.Settings;
public sealed partial class Window
{
    readonly History history=new();
    readonly string[] keys=Enum.GetNames(typeof(KeyCode));
    Setting editing;
    object original,draft;
    string buffer="",query="",failure="";
    int caret,offset,blockedFrame=-1;
    bool selectAll,searchFocus,dragging,capturing,right;
    string[] options;
    [HideFromIl2Cpp] void ResetEditors(){
        EndOptions();
        editing=null;draft=original=null;options=null;
        searchFocus=dragging=capturing=selectAll=false;
        query=buffer=failure="";caret=offset=0;
    }
    [HideFromIl2Cpp] void Dismiss(){
        editing=null;draft=original=null;options=null;
        dragging=capturing=selectAll=false;buffer=failure="";offset=caret=0;
    }
    [HideFromIl2Cpp] void Find(string value){
        if(query.Length==0 && value.Length!=0)Remember();
        query=value;filter.Search(query);
        index=page=0;hovered=null;
        if(filter.Query.Length==0)RestorePage(filter.Selected<0?"":filter.Choices[filter.Selected].Id);
    }
    [HideFromIl2Cpp] void Undo(){
        Dismiss();hovered=null;
        try{
            var row=history.Undo(writer);if(board)RefreshKeys();
            if(row!=null)status="Undone: "+row.Section+" / "+row.Label;
        }catch(Exception ex){status="Undo failed: "+ex.Message;}
    }
    [HideFromIl2Cpp] void BeginEdit(Setting row,bool listOnly){
        Dismiss();searchFocus=false;hovered=null;
        original=draft=row.Current;editing=row;
        capturing=row.Type=="key" && !listOnly;
        if(row.Type=="key")options=keys;
        else if(row.Choices!=null){
            options=row.Choices;
            if(gamePage && row.Label=="Color correction")
                offset=Math.Max(0,Array.IndexOf(options,original as string))/8*8;
        }
        else{
            buffer=row.Type=="structured"?row.Entry.GetSerializedValue():EditLogic.Format(original);
            selectAll=true;caret=buffer.Length;
        }
    }
    [HideFromIl2Cpp] void SaveDraft(){
        try{
            if(capturing){failure="Press a key or choose one from the list.";return;}
            if(gamePage){
                if(editing.Choices!=null)editing.GameWrite(draft);
                else if(editing.GameId=="percent")GameOption.SavePercentage(editing,buffer);
                else{
                    if(!float.TryParse(buffer.Trim().Replace(',','.'),System.Globalization.NumberStyles.Float,EditLogic.Inv,out var amount)
                       || !float.IsFinite(amount))throw new FormatException("Enter a finite number.");
                    editing.GameWrite(amount);
                }
                notice="Confirmed  /  "+editing.Label;
                Dismiss();return;
            }
            if(!Equals(original,editing.Current))throw new InvalidOperationException("The mod changed this value. Cancel and reopen the editor.");
            var value=options==null?EditLogic.Parse(editing,buffer):draft;
            if(editing==Plugin.ToggleRow && value is KeyCode key && (key==KeyCode.None||key==KeyCode.Escape||key>=KeyCode.Mouse0))
                throw new InvalidOperationException("Choose a keyboard key other than Escape for Redux Control Center.");
            history.Commit(writer,editing,value);
            if(board)RefreshKeys();
            status=Equals(original,value)?"Value unchanged.":"Saved  /  "+editing.Label+"  /  "+editing.Badge;
            Dismiss();hovered=null;
        }catch(Exception ex){failure=ex.Message;}
    }
    [HideFromIl2Cpp] void PickKey(KeyCode code,Event e){
        capturing=false;
        if(editing==Plugin.ToggleRow && board && bindings.Any(b=>b.Row.Game && b.Main==code)){failure="Reserved by a game action. Choose a different panel key.";return;}
        if(editing.Game&&code==KeyCode.None){failure="Choose a keyboard key or mouse button.";return;}
        if(code==Plugin.Key.Value && editing!=Plugin.ToggleRow){failure="This key opens Redux Control Center. Choose another key.";return;}
        if(editing.Entry?.SettingType==typeof(string))draft=code.ToString();
        else if(editing.Game || editing.Entry?.SettingType==typeof(KeyCode))draft=code;
        else{
            var mods=new List<KeyCode>();
            if(code!=KeyCode.None){
                if(e.control)mods.Add(KeyboardGuard.Read(KeyCode.RightControl)?KeyCode.RightControl:KeyCode.LeftControl);
                if(e.shift)mods.Add(KeyboardGuard.Read(KeyCode.RightShift)?KeyCode.RightShift:KeyCode.LeftShift);
                if(e.alt)mods.Add(KeyboardGuard.Read(KeyCode.RightAlt)?KeyCode.RightAlt:KeyCode.LeftAlt);
            }
            draft=new Shortcut(code,mods.Where(k=>k!=code).ToArray());
        }
        failure="";
    }
    [HideFromIl2Cpp] void KeyInput(Event e){
        var k=e.keyCode;
        if(backups){if(k==KeyCode.Escape){BackupBack();}return;}
        if(capturing){
            blockedFrame=Time.frameCount;
            if(k==KeyCode.Escape){if(board)Dismiss();else capturing=false;return;}
            if(k==KeyCode.None)return;
            if(editing.Entry?.SettingType==typeof(Shortcut) &&
                k is KeyCode.LeftControl or KeyCode.RightControl or KeyCode.LeftAlt or KeyCode.RightAlt or KeyCode.LeftShift or KeyCode.RightShift)return;
            PickKey(k,e);if(board&&failure.Length==0)SaveDraft();return;
        }
        if(blockedFrame==Time.frameCount && editing?.Type=="key")return;
        if(gamePage){
            if(k==KeyCode.Escape){if(editing!=null)Dismiss();else EndOptions();return;}
            if(editing==null || (e.control && k==KeyCode.Z))return;
        }
        if(k==KeyCode.Escape){
            if(editing!=null)Dismiss();
            else if(pending!=null)pending=null;
            else if(board)board=false;
            else if(picking)picking=false;
            else if(searchFocus || query.Length!=0){Find("");searchFocus=false;}
            else Close();
            return;
        }
        if(pending!=null || picking)return;
        if(e.control && k==KeyCode.Z){if(history.Count>0)Undo();return;}
        if(board && editing==null)return;
        if(e.control && k==KeyCode.F && editing==null){searchFocus=true;caret=query.Length;selectAll=true;return;}
        if(k is KeyCode.Return or KeyCode.KeypadEnter){
            if(editing!=null)SaveDraft();else searchFocus=false;
            return;
        }
        if(editing==null && !searchFocus)return;
        var s=searchFocus?query:buffer;
        caret=Math.Clamp(caret,0,s.Length);
        if(e.control && k==KeyCode.A){selectAll=true;return;}
        if(e.control && k==KeyCode.C){if(selectAll)GUIUtility.systemCopyBuffer=s;return;}
        if(k is KeyCode.Home or KeyCode.End or KeyCode.LeftArrow or KeyCode.RightArrow){
            caret=k==KeyCode.Home?0:k==KeyCode.End?s.Length:Math.Clamp(caret+(k==KeyCode.LeftArrow?-1:1),0,s.Length);
            selectAll=false;return;
        }
        string add="";
        if(e.control && k==KeyCode.V)add=GUIUtility.systemCopyBuffer??"";
        else if(k!=KeyCode.Backspace && k!=KeyCode.Delete){
            if(char.IsControl(e.character)||e.control)return;
            add=e.character.ToString();
        }
        if(add.Contains('\r')||add.Contains('\n')||add.Contains('\0')){failure="Paste one line only.";return;}
        if(selectAll){s="";caret=0;selectAll=false;}
        else if(k==KeyCode.Backspace && caret>0)s=s.Remove(--caret,1);
        else if(k==KeyCode.Delete && caret<s.Length)s=s.Remove(caret,1);
        if(s.Length+add.Length>(searchFocus||options!=null?128:4096)){failure="Text too long.";return;}
        s=s.Insert(caret,add);caret+=add.Length;
        if(searchFocus)Find(s);
        else{buffer=s;offset=0;failure="";}
    }
    [HideFromIl2Cpp] void InputBox(float x,float y,float width,string s,string placeholder,bool focus){
        var r=R(x,y,width,32);
        Box(r,focus && selectAll?Hover:Tile);
        if(focus)Box(R(x,y+30,width,2),Gold);
        if(!paint)return;
        bool blank=s.Length==0;
        if(focus && !selectAll){
            int pos=Math.Clamp(caret,0,s.Length);
            s=s.Insert(pos,"|");
            if(blank)s+=" "+placeholder;
            int start=Math.Max(0,pos-(int)(width/10));
            if(start>0)s="..."+s[start..];
        }else if(blank)s=placeholder;
        Text(R(x+9,y,width-18,32),s,14,blank?Muted:White);
    }
    [HideFromIl2Cpp] void Toolbar(){
        float width=367+extra;
        if(click){
            searchFocus=R(365,44,width,32).Contains(mouse);
            if(searchFocus){caret=query.Length;selectAll=true;click=false;}
        }
        InputBox(365,44,width,query,"Search settings   (Ctrl+F)",searchFocus);
        if(Button(738+extra,44,37,32,"X")){Find("");searchFocus=false;}
        if(history.Count>0 && Button(790+extra,44,116,32,history.Label))Undo();
        else if(history.Count==0)Text(R(790+extra,44,116,32),"Undo",14,Muted,false,true);
    }
    [HideFromIl2Cpp] void SlideAt(float x){
        var fraction=(mouse.x-x0-(x+36)*scale)/(588*scale);
        if(gamePage){
            var v=editing.Min+Math.Clamp(fraction,0,1)*(editing.Max-editing.Min);
            if(editing.Step>0)v=editing.Min+Math.Round((v-editing.Min)/editing.Step)*editing.Step;
            buffer=Math.Clamp(v,editing.Min,editing.Max).ToString("0.####",EditLogic.Inv);
        }else buffer=EditLogic.Slide(editing,fraction);
        caret=buffer.Length;selectAll=false;failure="";
    }
    [HideFromIl2Cpp] void DrawEditor(Event e){
        float x=136+extra/2;
        if(board && capturing){
            Box(R(0,0,1400,858),new Color(0,0,0,.7f));
            Box(R(x,302,660,254),Rail);Box(R(x,302,660,3),Gold);
            Text(R(x+22,316,616,30),editorMod+"   /   "+editing.Section,15,Muted);
            Text(R(x+22,350,616,35),editing.Label,21,White,true);
            Text(R(x+22,392,616,30),"Current   "+EditLogic.Format(original)+"     /     "+editing.Badge,15,Gold,true);
            Text(R(x+22,432,616,30),editing.Entry?.SettingType==typeof(Shortcut)?
                "Press a shortcut to save now. Hold Ctrl, Alt or Shift for a combination.":
                "Press one key to save now. This setting accepts a single key.",16,White);
            if(Button(x+22,492,128,40,"Cancel")){Dismiss();return;}
            if(Button(x+394,492,242,40,"Key list and mouse",true))capturing=false;
            return;
        }
        Box(R(0,0,932+extra,772),new Color(0,0,0,.78f));
        Box(R(x,86,660,600),Rail);Box(R(x,86,660,3),Gold);
        Text(R(x+24,100,612,27),(gamePage?"Game Settings":board?editorMod:groups[index].Mod)+"  /  "+editing.Section,14,Muted);
        Text(R(x+24,132,612,34),editing.Label,20,White,true);
        if(click && capturing)capturing=false;
        if(!gamePage && history.Count>0 && Button(x+170,625,138,39,"Undo last")){Undo();return;}
        if(Button(x+24,625,132,39,"Cancel")){Dismiss();return;}
        if(Button(x+460,625,176,39,"Apply",true)){SaveDraft();return;}
        if(options==null){
            Text(R(x+24,179,612,30),"Current: "+EditLogic.Format(original),15,Muted);
            InputBox(x+24,224,612,buffer,"Enter a value",true);
            if(click && R(x+24,224,612,32).Contains(mouse)){selectAll=true;caret=buffer.Length;click=false;}
            if(EditLogic.Slider(editing)){
                var track=R(x+24,293,612,45);
                if(click && track.Contains(mouse)){click=false;dragging=true;SlideAt(x);}
                if(dragging && (e.type==EventType.MouseDrag || e.type==EventType.MouseUp)){
                    SlideAt(x);if(e.type==EventType.MouseUp)dragging=false;
                }
                double.TryParse((gamePage?buffer.Trim().TrimEnd('%'):buffer).Replace(',','.'),System.Globalization.NumberStyles.Float,EditLogic.Inv,out var num);
                float t=double.IsFinite(num)?(float)Math.Clamp((num-editing.Min)/(editing.Max-editing.Min),0,1):0;
                Box(R(x+36,312,588,6),Tile);Box(R(x+36,312,588*t,6),Green);
                Box(R(x+29+588*t,302,14,26),Gold);
                Text(R(x+24,342,612,30),EditLogic.Format(editing.Min)+"   to   "+EditLogic.Format(editing.Max),14,Muted,false,true);
            }
            Text(R(x+24,402,612,30),"Type a value. Ctrl+A selects all. Ctrl+V pastes a single line.",15,White);
            Text(R(x+24,439,612,30),"Enter applies the edit. Esc discards it.",15,White);
            if(editing.Type=="structured")Text(R(x+24,474,612,30),"Keep the exact BepInEx format.",14,Gold);
        }else{
            bool key=editing.Type=="key",flags=editing.Type=="flags";
            if(key && Button(x+482,169,154,32,capturing?"Listening...":"Capture"))capturing=true;
            Text(R(x+24,169,key?450:612,32),capturing?(board?"Press a key to save now. Esc stops capture.":"Press a key. Esc stops capture."):"Selected: "+EditLogic.Format(draft),15,Gold,true);
            InputBox(x+24,210,612,buffer,"Filter choices",!capturing);
            if(click && R(x+24,210,612,32).Contains(mouse)){selectAll=true;caret=buffer.Length;click=false;}
            var list=buffer.Length==0?options:options.Where(s=>s.Contains(buffer,StringComparison.OrdinalIgnoreCase)).ToArray();
            const int limit=8;
            int end=Math.Max(0,(list.Length-1)/limit*limit);
            if(wheel!=0)offset+=Math.Sign(wheel)*limit;
            offset=Math.Clamp(offset,0,end);
            if(list.Length==0)Text(R(x+24,252,612,32),"No matches",14,Muted);
            for(int i=offset;i<Math.Min(list.Length,offset+limit);i++){
                string name=list[i];
                bool marked=flags?EditLogic.Marked(draft,name):EditLogic.Format(draft)==name;
                if(Button(x+24,251+(i-offset)*34,612,31,(flags?(marked?"[x]  ":"[ ]  "):"")+name,marked)){
                    if(flags)draft=EditLogic.Flip(draft,name);
                    else if(key){
                        try{PickKey((KeyCode)Enum.Parse(typeof(KeyCode),name),e);if(board&&failure.Length==0){SaveDraft();return;}}
                        catch(Exception ex){failure=ex.Message;}
                    }
                    else draft=editing.Type=="enum"?Enum.Parse(editing.Entry?.SettingType,name):name;
                }
            }
            if(end>0){
                if(Button(x+24,529,108,32,"< Prev"))offset=Math.Max(offset-limit,0);
                if(Button(x+528,529,108,32,"Next >"))offset=Math.Min(offset+limit,end);
                Text(R(x+140,529,380,32),$"{offset/limit+1} / {end/limit+1}",14,Muted,false,true);
            }
        }
        style.wordWrap=true;
        Text(R(x+24,565,612,55),failure,14,Gold);
        style.wordWrap=false;
    }
}

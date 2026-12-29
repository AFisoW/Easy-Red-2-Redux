using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;
using Shortcut=BepInEx.Unity.IL2CPP.Configuration.KeyboardShortcut;
namespace Redux.Settings;
public sealed partial class Window {
 sealed record Binding(string Mod,Setting Row,KeyCode Main,string Chord,string Signature,bool Combo){
    internal bool Conflict;
 }
 readonly List<(string title,Setting row)> candidates=new();
 readonly List<Binding> bindings=new(),shownKeys=new();
 readonly Dictionary<KeyCode,List<Binding>> byCode=new(),visibleByCode=new();
 bool board,onlyClashes;
 static readonly Color Blue=new(.49f,.78f,1f);
 int sourceFilter;
 string nativeProblem="";
 [HideFromIl2Cpp] void ReadKeys(){
    candidates.RemoveAll(x=>x.row.Game);nativeProblem="";
    try{
        foreach(var native in GameKeys.Read())candidates.Add(("Easy Red 2",native));
        Plugin.Logger.LogInfo("Native keyboard actions: "+candidates.Count(x=>x.row.Game));
        if(!candidates.Any(x=>x.row.Game))nativeProblem="Game controls unavailable. Reopen after loading.";
    }catch(Exception e){nativeProblem="Game controls unavailable.";Plugin.Logger.LogWarning(e.Message);}
    RefreshKeys();
 }
 int keyPage;
 KeyCode selected;
 string editorMod="";
 static readonly Color Red=new(1,.48f,.44f);
 [HideFromIl2Cpp] void RefreshKeys(){
    bindings.Clear();byCode.Clear();
    foreach(var (title,row) in candidates){
        KeyCode code;KeyCode[] mods=Array.Empty<KeyCode>();
        switch(row.Current){
            case KeyCode k:code=k;break;
            case Shortcut shortcut:code=shortcut.MainKey;mods=shortcut.Modifiers?.ToArray()??Array.Empty<KeyCode>();break;
            case string v when KeyboardMap.StringKey(row.Section,row.Entry.Definition.Key,v,out var parsed):code=parsed;break;
            default:continue;
        }
        if(code==KeyCode.None){if(row.Game)bindings.Add(new Binding(title,row,code,"Unbound","",false));continue;}
        var item=new Binding(title,row,code,string.Join(" + ",mods.Append(code)),KeyboardMap.Signature(code,mods),mods.Length>0);
        bindings.Add(item);
        if(!byCode.TryGetValue(code,out var list))byCode[code]=list=new();
        list.Add(item);
    }
    foreach(var set in bindings.Where(b=>b.Main!=KeyCode.None).GroupBy(b=>b.Signature))if(set.Count()>1 && set.Any(b=>!b.Row.Game))foreach(var b in set)b.Conflict=true;
    if(!byCode.ContainsKey(selected))selected=KeyCode.None;
    SelectKeys();
 }
 [HideFromIl2Cpp] void SelectKeys(){
    // Keep managed predicates off the IL2CPP-injected Window type.
    shownKeys.Clear();
    visibleByCode.Clear();
    foreach(var b in bindings){
        if(!KeyboardMap.MatchesFilter(sourceFilter,b.Row.Game,onlyClashes,b.Conflict))continue;
        shownKeys.Add(b);
        if(b.Main==KeyCode.None)continue;
        if(!visibleByCode.TryGetValue(b.Main,out var group))visibleByCode[b.Main]=group=new();
        group.Add(b);
    }
    if(selected!=KeyCode.None){
        if(visibleByCode.TryGetValue(selected,out var matches)){
            shownKeys.Clear();
            shownKeys.AddRange(matches);
        }else selected=KeyCode.None;
    }
    keyPage=Math.Clamp(keyPage,0,Math.Max(0,(shownKeys.Count-1)/5));
 }
 [HideFromIl2Cpp] void EditBinding(Binding b){
    editorMod=b.Mod;
    if(b.Row.Type=="readonly"){status="This binding is read only.";return;}
    BeginEdit(b.Row,false);
 }
 [HideFromIl2Cpp] void Keyboard(){
    bool de=Plugin.Layout.Value!="QWERTY";
    Box(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.018f,.024f,.65f));
    Box(R(0,0,1400,858),Ink);Box(R(0,0,1400,3),Gold);
    Text(R(22,12,295,35),"GobbyLab   /   Hotkeys",24,White,true);
    Text(R(318,12,105,35),Plugin.Badge,18,Gold,true);
    Text(R(22,51,275,26),bindings.Count+" BINDINGS     /     "+byCode.Count+" KEYS",13,Muted,true);
    if(Button(502,19,152,36,"Mod settings")){board=false;return;}
    if(Button(682,19,102,36,"QWERTZ",de)||Button(788,19,102,36,"QWERTY",!de)){
        var r=Plugin.LayoutRow;
        string choice=mouse.x<R(788,19,1,1).x?"QWERTZ":"QWERTY";
        try{if(choice!=Plugin.Layout.Value)history.Commit(writer,r,choice);status="Saved keyboard layout: "+choice;}
        catch(Exception ex){status="Save failed. "+ex.Message;}
        return;
    }
    Text(R(682,55,208,23),"Saved as default",13,Muted,false,true);
    if(Button(925,19,141,36,"All keys",sourceFilter==0&&!onlyClashes&&selected==KeyCode.None)){selected=KeyCode.None;onlyClashes=false;sourceFilter=0;keyPage=0;SelectKeys();}
    if(history.Count==0)Text(R(1074,19,155,36),"Undo",14,Muted,false,true);
    else if(Button(1074,19,155,36,history.Label)){Undo();return;}
    if(Button(1238,19,140,36,Plugin.Key.Value+"   Close")){Close();return;}
    Text(R(22,77,106,23),"Mod",14,Green,true);
    Text(R(77,77,56,23),"Game",14,Blue,true);
    if(Button(925,62,141,31,"Game",sourceFilter==1)||Button(1074,62,155,31,"Mods",sourceFilter==2)){
        int choice=mouse.x<R(1074,62,1,1).x?1:2;
        sourceFilter=sourceFilter==choice?0:choice;selected=KeyCode.None;keyPage=0;SelectKeys();
    }
    Text(R(135,77,124,23),"Combination",14,Gold,true);
    Text(R(270,77,330,23),"Mod conflict   /   shared with game",14,Red,true);
    string tip="Click a bound key to edit. Select a row below for shared keys. Ctrl+Z undoes changes.";
    foreach(var cap in de?KeyboardMap.German:KeyboardMap.English){
        var rect=R(cap.X,cap.Y,cap.Width,cap.Height);
        bool over=rect.Contains(mouse);
        var list=visibleByCode.GetValueOrDefault(cap.Code);
        bool active=list!=null;
        Color color=active?list.Any(b=>b.Conflict)?Red:list.Any(b=>b.Combo)?Gold:list[0].Row.Game?Blue:Green:Muted;
        Box(rect,over&&active?Hover:active?Tile:Rail);
        Text(R(cap.X+5,cap.Y+3,cap.Width-8,23),cap.Label,15,active?White:Muted,true);
        if(!active)continue;
        Box(R(cap.X,cap.Y+cap.Height-3,cap.Width,3),color);
        if(cap.Code==selected)Box(R(cap.X,cap.Y,cap.Width,2),White);
        var first=list[0];
        string label=list.Count>1?list.Count+" binds":first.Row.Label;
        if(label.Length>8&&cap.Width<82)label=label[..6]+"..";
        Text(R(cap.X+4,cap.Y+27,cap.Width-6,29),label,12,color,true);
        if(over){
            tip=first.Chord+"    /    "+first.Mod+"    /    "+first.Row.Section+"    /    "+first.Row.Label+(list.Count>1?"    + "+(list.Count-1)+" more":"");
            if(click){
                click=false;selected=cap.Code;keyPage=0;SelectKeys();
                if(list.Count==1)EditBinding(first);
                return;
            }
        }
    }
    if(Button(677,540,236,36,"Conflicts ("+bindings.Where(b=>b.Conflict).Select(b=>b.Signature).Distinct().Count()+")",onlyClashes)){
        onlyClashes=!onlyClashes;selected=KeyCode.None;keyPage=0;SelectKeys();
    }
    int last=Math.Max(0,(shownKeys.Count-1)/5);
    Text(R(930,540,200,36),selected==KeyCode.None?shownKeys.Count+" assignments":selected.ToString(),16,White,true);
    if(wheel!=0)keyPage=Math.Clamp(keyPage+Math.Sign(wheel),0,last);
    if(last>0){
        if(Button(1145,540,58,36,"<"))keyPage=Math.Max(0,keyPage-1);
        Text(R(1206,540,108,36),$"{keyPage+1} / {last+1}",15,White,true,true);
        if(Button(1318,540,60,36,">"))keyPage=Math.Min(last,keyPage+1);
    }
    Text(R(22,590,1356,31),tip,15,Gold);
    for(int i=keyPage*5;i<Math.Min(shownKeys.Count,keyPage*5+5);i++){
        var b=shownKeys[i];int y=624+(i%5)*38;
        var line=R(20,y,1360,35);
        bool over=line.Contains(mouse);
        Box(line,over?Hover:Rail);
        Text(R(33,y,269,35),b.Chord,15,b.Conflict?Red:b.Combo?Gold:b.Row.Game?Blue:Green,true);
        Text(R(310,y,320,35),b.Mod,15,b.Row.Game?Blue:White,true);
        Text(R(640,y,461,35),b.Row.Section+"   /   "+b.Row.Label,14,White);
        Text(R(1105,y,180,35),b.Row.Badge,12,Muted,true);
        if(b.Row.Type!="readonly")Text(R(1286,y,90,35),"Edit",15,Gold,true,true);
        if(over&&click){click=false;EditBinding(b);return;}
    }
    Text(R(22,818,1356,30),nativeProblem+" "+status,14,Muted);
 }
}

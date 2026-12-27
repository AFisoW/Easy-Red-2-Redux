using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Redux.Settings;
internal static class KeyboardMap {
 internal static bool MatchesFilter(int source,bool game,bool onlyClashes,bool conflict) =>
    (source==0 || game==(source==1)) && (!onlyClashes || conflict);
 internal record Cap(KeyCode Code,string Label,float X,float Y,float Width,float Height);
 internal static readonly List<Cap> German=Make(true),English=Make(false);
 internal static string Signature(KeyCode main,IEnumerable<KeyCode> mods)=>((int)main)+"|"+string.Join(",",mods.Select(k=>(int)k).Distinct().OrderBy(k=>k));
 internal static bool StringKey(string section,string label,string value,out KeyCode code){
    code=KeyCode.None;
    string name=label.ToLowerInvariant().Replace(" ","").Replace("_","");
    bool hint=name.EndsWith("key")||name.Contains("hotkey")||name.Contains("keybind")||name.EndsWith("shortcut")||section.Contains("hotkey",StringComparison.OrdinalIgnoreCase)||section.Contains("keybind",StringComparison.OrdinalIgnoreCase);
    return hint && !string.IsNullOrWhiteSpace(value)&&char.IsLetter(value[0])&& !value.Contains(',')&&Enum.TryParse(value,true,out code)&&Enum.IsDefined(typeof(KeyCode),code);
 }
 static List<Cap> Make(bool de){
    var caps=new List<Cap>();
    void Row(float x,int row,string spec){
        foreach(var cell in spec.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            var p=cell.Split(':');float w=p.Length>2?float.Parse(p[2],System.Globalization.CultureInfo.InvariantCulture):1;
            float h=p.Length>3?int.Parse(p[3]):1;
            if(p[0]!="_" && Enum.TryParse<KeyCode>(p[0],out var key))
                caps.Add(new Cap(key,p.Length>1?p[1]:p[0],20+x*60,106+row*68+(row>0?12:0),w*60-4,h*68-4));
            x+=w;
        }
    }
    Row(0,0,"Escape:Esc _::1 F1 F2 F3 F4 _::0.5 F5 F6 F7 F8 _::0.5 F9 F10 F11 F12");
    Row(0,1,(de?"BackQuote:^":"BackQuote:`")+" Alpha1:1 Alpha2:2 Alpha3:3 Alpha4:4 Alpha5:5 Alpha6:6 Alpha7:7 Alpha8:8 Alpha9:9 Alpha0:0 "+(de?"Minus:ß Equals:´":"Minus:- Equals:=")+" Backspace:Back:2");
    Row(0,2,"Tab:Tab:1.5 Q W E R T "+(de?"Z":"Y")+" U I O P "+(de?"LeftBracket:Ü RightBracket:+ Return:Enter:1.5:2":"LeftBracket:[ RightBracket:] Backslash:\\:1.5"));
    Row(0,3,"CapsLock:Caps:1.75 A S D F G H J K L "+(de?"Semicolon:Ö Quote:Ä Backslash:#:0.75":"Semicolon:; Quote:' Return:Enter:2.25"));
    Row(0,4,(de?"LeftShift:Shift:1.25 Less:< Y":"LeftShift:Shift:2.25 Z")+" X C V B N M Comma:, Period:. Slash:"+(de?"-":"/")+" RightShift:Shift:2.75");
    Row(0,5,"LeftControl:Ctrl:1.5 LeftWindows:Win:1.25 LeftAlt:Alt:1.25 Space:Space:6 RightAlt:AltGr:1.25 RightWindows:Win:1.25 Menu:Menu:1.25 RightControl:Ctrl:1.25");
    Row(15.35f,0,"Print:Print ScrollLock:Scroll Pause");
    Row(15.35f,1,"Insert:Ins Home PageUp:PgUp");
    Row(15.35f,2,"Delete:Del End PageDown:PgDn");
    Row(16.35f,4,"UpArrow:Up");
    Row(15.35f,5,"LeftArrow:Left DownArrow:Down RightArrow:Right");
    Row(18.7f,1,"Numlock:Num KeypadDivide:/ KeypadMultiply:* KeypadMinus:-");
    Row(18.7f,2,"Keypad7:7 Keypad8:8 Keypad9:9 KeypadPlus:+:1:2");
    Row(18.7f,3,"Keypad4:4 Keypad5:5 Keypad6:6");
    Row(18.7f,4,"Keypad1:1 Keypad2:2 Keypad3:3 KeypadEnter:Enter:1:2");
    Row(18.7f,5,"Keypad0:0:2 KeypadPeriod:.");
    Row(0,6,"Mouse0:Left:1.6 Mouse1:Right:1.6 Mouse2:Middle:1.6 Mouse3:M3:1.4 Mouse4:M4:1.4 Mouse5:M5:1.4 Mouse6:M6:1.4");
    return caps;
 }
}

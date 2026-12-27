using System;
using System.Reflection;
using UnityEngine;
using Redux.Settings;
using HarmonyLib;

// Exercise the real prefix logic without loading the game.
class Program{
 static void Check(bool success,string label){
    if(!success)throw new Exception(label);
    Console.WriteLine("PASS "+label);
 }
 static void Main(){
    KeyboardGuard.Install();
    Check(Harmony.count==10,"registration against mock API");
    Check(Input.GetKey(KeyCode.M)&&Harmony.Game(true),"startup");
    KeyboardGuard.Open();
    for(int i=0;i<100;i++){
        Time.frameCount++;
        if(Input.GetKey(KeyCode.M)||Input.GetKeyDown(KeyCode.F11)||Harmony.Game(true))throw new Exception("leak");
    }
    Check(KeyboardGuard.Read(KeyCode.F11,true)&&KeyboardGuard.Read(KeyCode.RightShift),"private reads");
    Check(Input.GetKey(KeyCode.Mouse0)&&Input.GetKey(KeyCode.JoystickButton0)&&Harmony.Game(false),"mouse codes and controller");
    Input.fail=true;
    try{KeyboardGuard.Read(KeyCode.RightShift);}catch(InvalidOperationException){}
    Input.fail=false;
    Check(!Input.GetKey(KeyCode.M),"read exception clears bypass");
    KeyboardGuard.Close();
    Check(!Input.GetKey(KeyCode.Escape)&&!Harmony.Game(true),"closing frame");
    Time.frameCount++;
    Check(Input.GetKey(KeyCode.M)&&Harmony.Game(true),"next frame restored");
    KeyboardGuard.Open();KeyboardGuard.Close();KeyboardGuard.Open();Time.frameCount++;
    Check(!Input.GetKey(KeyCode.M),"reopen");
    KeyboardGuard.Close();Time.frameCount++;
    Check(Input.GetKey(KeyCode.M),"release");
 }
}
namespace Redux.Settings{
 static class Plugin{public static Log Logger=new();}
 class Log{public void LogInfo(string s)=>Console.WriteLine(s);public void LogWarning(string s)=>throw new Exception(s);}
}
namespace UnityEngine{
 enum KeyCode{None,M,Escape,F11,RightShift,Mouse0,JoystickButton0}
 static class Time{public static int frameCount=10;}
 static class Input{
    public static bool fail;
    public static bool GetKey(KeyCode key)=>fail?throw new InvalidOperationException():Harmony.Key(key);
    public static bool GetKeyDown(KeyCode key)=>GetKey(key);
    public static bool GetKeyUp(KeyCode key)=>GetKey(key);
 }
}
enum GameInput{OpenMap}
enum StickPressCondition{None}
class VirtualGamepad{
 public bool IsKeyboard;
 public bool GetButton(GameInput i,StickPressCondition c)=>true;
 public bool GetButtonUp(GameInput i,StickPressCondition c)=>true;
 public bool GetButtonDown(GameInput i,StickPressCondition c)=>true;
 public bool GetButtonUpNotHeld(GameInput i,StickPressCondition c)=>true;
 public bool GetButtonHeld(GameInput i,float f)=>true;
 public bool GetButtonHeldDown(GameInput i,float f)=>true;
 public bool GetButtonUp(GameInput i,ref float f,StickPressCondition c)=>true;
}
namespace HarmonyLib{
 class HarmonyMethod{
    public MethodInfo method;
    public HarmonyMethod(Type t,string name){method=t.GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic);}
 }
 class Harmony{
    public static int count;
    static MethodInfo key,game;
    public Harmony(string id){}
    public void Patch(MethodInfo m,HarmonyMethod prefix){
        if(m.DeclaringType==typeof(Input))key=prefix.method;
        else game=prefix.method;
        count++;
    }
    static bool Read(MethodInfo m,object input){
        object[] args={input,true};
        return (bool)m.Invoke(null,args)||(bool)args[1];
    }
    public static bool Key(KeyCode k)=>Read(key,k);
    public static bool Game(bool keyboard)=>Read(game,new VirtualGamepad{IsKeyboard=keyboard});
 }
}

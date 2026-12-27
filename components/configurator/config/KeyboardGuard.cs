using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Redux.Settings;

// IMGUI consumes its events separately from Unity and ER2 polled buttons.
internal static class KeyboardGuard
{
    static bool active;
    static int closingFrame = -1;
    [ThreadStatic] static bool readingPanel;
    static bool sawKey, sawAction;

    internal static void Open(){
        sawKey = sawAction = false;
        closingFrame = -1;
        active = true;
    }

    internal static void Close(){
        active = false;
        // Don't let the same Escape press also dismiss the underlying pause menu.
        closingFrame = Time.frameCount;
        Plugin.Logger.LogInfo($"Keyboard guard released. Filtered keyboard={sawKey}, game actions={sawAction}");
    }

    static bool Blocking(){
        if(active)return true;
        if(closingFrame < 0)return false;
        if(Time.frameCount == closingFrame)return true;
        closingFrame = -1;
        return false;
    }

    // Only the toggle and right/left modifier checks need direct keyboard reads.
    internal static bool Read(KeyCode key, bool down=false){
        bool prior = readingPanel;
        readingPanel = true;
        try{return down ? Input.GetKeyDown(key) : Input.GetKey(key);}
        finally{readingPanel = prior;}
    }

    static bool KeyPrefix(KeyCode __0, ref bool __result){
        if(readingPanel || __0 >= KeyCode.Mouse0 || !Blocking())return true;
        sawKey = true;
        __result = false;
        return false;
    }

    static bool ActionPrefix(VirtualGamepad __instance, ref bool __result){
        if(!Blocking() || !__instance.IsKeyboard)return true;
        sawAction = true;
        __result = false;
        return false;
    }

    internal static void Install(){
        var harmony = new Harmony("er2.reduxconfigurator.keyboard");
        int count = 0;
        void Add(Type type, string name, string prefix, params Type[] args){
            try{
                var method = type.GetMethod(name,BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static,null,args,null);
                if(method?.ReturnType != typeof(bool))throw new MissingMethodException(type.Name,name);
                harmony.Patch(method,prefix:new HarmonyMethod(typeof(KeyboardGuard),prefix));
                count++;
            }catch(Exception e){
                Plugin.Logger.LogWarning($"Keyboard guard skipped {type.Name}.{name}: {e.GetBaseException().Message}");
            }
        }
        foreach(var name in new[]{"GetKey","GetKeyDown","GetKeyUp"})
            Add(typeof(Input),name,nameof(KeyPrefix),typeof(KeyCode));
        foreach(var name in new[]{"GetButton","GetButtonDown","GetButtonUp","GetButtonUpNotHeld"})
            Add(typeof(VirtualGamepad),name,nameof(ActionPrefix),typeof(GameInput),typeof(StickPressCondition));
        foreach(var name in new[]{"GetButtonHeld","GetButtonHeldDown"})
            Add(typeof(VirtualGamepad),name,nameof(ActionPrefix),typeof(GameInput),typeof(float));
        Add(typeof(VirtualGamepad),"GetButtonUp",nameof(ActionPrefix),typeof(GameInput),typeof(float).MakeByRefType(),typeof(StickPressCondition));
        Plugin.Logger.LogInfo($"Keyboard guard installed {count}/10 filters.");
    }
}

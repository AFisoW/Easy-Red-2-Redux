using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using Corvostudio.SettingsData;
namespace Redux.Settings;

// Keep numeric metadata only, never a reference to the original screen or a player's values.
internal static class SliderLimits
{
    internal static readonly Dictionary<string,GameRange> Known=new();
    static bool warned;
    internal static void Install(){
        try{
            var method=typeof(SettingSlider).GetMethod(nameof(SettingSlider.Create));
            new Harmony("er2.reduxconfigurator.sliders").Patch(method,postfix:new HarmonyMethod(typeof(SliderLimits),nameof(Observe)));
        }catch(Exception e){Plugin.Logger.LogWarning("Game slider bounds unavailable: "+e.Message);}
    }
    static void Observe(SettingSlider __instance){
        try{
            var key=__instance.property?.Name;
            if(key is not ("fieldOfView" or "analogSensibilityMultiplier" or "analogSensibilityAimingMultiplier"))return;
            Known.Remove(key);
            var owner=__instance.property_class;
            if(owner==null || !SavableData.IsDataLoaded())return;
            var expected=key=="fieldOfView"?SavableData.Settings.system.Pointer:SavableData.Settings.controls.Pointer;
            if(owner.Pointer!=expected)return;
            var range=new GameRange(__instance.minValue,__instance.maxValue,__instance.visualizeMultiplier,
                __instance.wholeNumbers || key=="fieldOfView");
            if(!range.Valid)return;
            Known[key]=range;
            Plugin.Logger.LogInfo($"Game slider {key} bounds {range.Low}..{range.High}, scale {range.Scale}");
        }catch(Exception e){
            if(!warned){warned=true;Plugin.Logger.LogWarning("Could not read slider bounds: "+e.Message);}
        }
    }
}

public sealed partial class Window
{
    [HideFromIl2Cpp] void GeneralRows(GameSettingsSystem s,GameSettingsGraphic g,GameSettingsControls c,Func<bool> current,Action save){
        void Require(){if(!current())throw new InvalidOperationException("Reopen Game menu. The profile changed.");}
        void Choice(string label,Func<string> read,Func<string[]> list,Action<string> apply){
            string Read(){Require();return read();}
            gameRows.Add(GameOption.Picker(label,Read,list,apply));
        }
        Choice("Language",()=>s.gameLang.ToString(),()=>Enum.GetNames<Languages>(),name=>{
            Require();var before=s.gameLang;var value=Enum.Parse<Languages>(name);
            try{
                s.SetLanguage(value);
                Require();
                if(s.gameLang!=value)throw new InvalidOperationException("Language change unavailable.");
                save();
            }catch{if(current())s.SetLanguage(before);throw;}
        });
        void Number(string label,string id,Func<float> read,Action<float> set){
            float Get(){Require();return read();}
            if(!SliderLimits.Known.TryGetValue(id,out var range) || !range.Contains(Get())){
                gameRows.Add(new GameOption(label,false,()=>Get().ToString("0.####",EditLogic.Inv)+"  (raw)",null));
                return;
            }
            gameRows.Add(range.Row(label,Get,v=>{
                Require();
                if(!SliderLimits.Known.TryGetValue(id,out var now) || now!=range)throw new InvalidOperationException("Reopen the tab.");
                var old=Get();
                try{
                    set(v);Require();
                    if(Get()!=v)throw new InvalidOperationException("Game rejected this value.");
                    save();
                }catch{if(current())set(old);throw;}
            }));
        }
        Number("Look sensitivity","analogSensibilityMultiplier",()=>c.analogSensibilityMultiplier,v=>c.analogSensibilityMultiplier=v);
        Number("Look sensitivity (aiming)","analogSensibilityAimingMultiplier",()=>c.analogSensibilityAimingMultiplier,v=>c.analogSensibilityAimingMultiplier=v);
        // Device IDs can change when a headset is unplugged. Resolve the name again at Apply.
        string[] Devices(out int selected){
            var devices=NetworkVoiceManager.GetAvailableMicrophones(out selected);
            if(devices==null)return Array.Empty<string>();
            var result=new string[devices.Count];
            for(int i=0;i<result.Length;i++)result[i]=devices[i]?.text;
            return result;
        }
        string Mic(){
            var devices=Devices(out var i);
            return i>=0 && i<devices.Length?devices[i]:null;
        }
        string cached=null;
        try{cached=Mic();}catch(Exception){ }
        var mic=GameOption.Picker("Microphone",()=>{Require();return Mic();},()=>Devices(out _),name=>{
            Require();var devices=Devices(out _);
            int i=Array.IndexOf(devices,name);
            if(i<0 || Array.LastIndexOf(devices,name)!=i)throw new InvalidOperationException("Reopen the device list.");
            NetworkVoiceManager.SelectMicrophone(i);
            cached=Mic();
        });
        gameRows.Add(mic with {Read=()=>cached??"Unavailable"});
        gameRows.Add(new GameOption("Fullscreen",true,()=>Screen.fullScreen?"ON":"OFF",
            _=>{Require();SettingsGUI_V2.ChangeEnabledFullscreen(!Screen.fullScreen);}));
        Number("Field of view (vertical)","fieldOfView",()=>s.fieldOfView,v=>s.fieldOfView=(int)v);
        string[] Filters(){
            Require();
            var entries=ResourcesManager.instance?.LUTs;
            if(entries==null)return Array.Empty<string>();
            var names=new string[entries.Length];
            for(int i=0;i<names.Length;i++)names[i]=entries[i]?.filterName;
            return names;
        }
        string SelectedLut(){Require();return g.LUT_name;}
        gameRows.Add(GameOption.LutPicker(SelectedLut,Filters,name=>{
            var before=SelectedLut();
            try{
                g.ApplyLUT(name,true);
                if(SelectedLut()!=name)throw new InvalidOperationException("Game did not confirm the LUT. Check the original menu.");
                save();
                Plugin.Logger.LogInfo("LUT applied and saved.");
            }catch(Exception e){
                Plugin.Logger.LogWarning("LUT apply failed: "+e.Message);
                if(current()){
                    g.ApplyLUT(before,true);
                    if(SelectedLut()!=before)throw new InvalidOperationException("Check color correction in the original menu. Restore unconfirmed.");
                }
                throw;
            }
        },message=>Plugin.Logger.LogInfo(message)));
        gameRows.Add(GameOption.Switch("Enable sensitive content",()=>s.disable_censorship,v=>s.disable_censorship=v,current,save));
        notice=gameRows.Any(row=>row.Change==null && row.Editor==null)
            ?"Raw values are read-only. Open the original Settings once, then return here to load available slider ranges."
            :"Click a value to edit it. Sound levels are in Sound. Keyboard bindings are in Hotkeys.";
    }
}

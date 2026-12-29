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
    static string path,build;
    static void Persist(){
        try{RangeCache.Save(path,build,Known);}
        catch(Exception e){Plugin.Logger.LogWarning("Slider range cache unavailable: "+e.Message);}
    }
    internal static void Install(){
        try{
            var guid=Application.buildGUID;
            if(Guid.TryParse(guid,out var id) && id!=Guid.Empty){
                path=System.IO.Path.Combine(BepInEx.Paths.ConfigPath,"ReduxSliderRanges.txt");
                build="1/"+id.ToString("N")+"/"+Application.version+"/"+typeof(SettingSlider).Module.ModuleVersionId;
                foreach(var pair in RangeCache.Load(path,build))Known[pair.Key]=pair.Value;
            }
            Plugin.Logger.LogInfo($"Slider cache restored={Known.Count} persistent={build!=null}");
        }catch(Exception e){Plugin.Logger.LogWarning("Slider cache skipped: "+e.Message);}
        try{
            var method=typeof(SettingSlider).GetMethod(nameof(SettingSlider.Create));
            new Harmony("er2.reduxconfigurator.sliders").Patch(method,postfix:new HarmonyMethod(typeof(SliderLimits),nameof(Observe)));
        }catch(Exception e){Plugin.Logger.LogWarning("Game slider bounds unavailable: "+e.Message);}
    }
    internal static void Observe(SettingSlider __instance){
        try{
            var key=__instance.property?.Name;
            if(!RangeCache.Supported(key))return;
            var owner=__instance.property_class;
            if(owner==null || !SavableData.IsDataLoaded())return;
            var expected=key switch{
                "fieldOfView"=>SavableData.Settings.system.Pointer,
                "gun_pos_x" or "gun_pos_y" or "gun_pos_z" or "forniture_density"=>SavableData.Settings.graphic.Pointer,
                _=>SavableData.Settings.controls.Pointer
            };
            if(owner.Pointer!=expected)return;
            var range=new GameRange(__instance.minValue,__instance.maxValue,__instance.visualizeMultiplier,
                __instance.wholeNumbers || key=="fieldOfView");
            if(!range.Valid){if(Known.Remove(key))Persist();return;}
            if(!Known.TryGetValue(key,out var previous) || previous!=range){
                Known[key]=range;
                Persist();
            }
            Plugin.Logger.LogInfo($"Game slider {key} bounds {range.Low}..{range.High}, scale {range.Scale}");
        }catch(Exception e){
            if(!warned){warned=true;Plugin.Logger.LogWarning("Could not read slider bounds: "+e.Message);}
        }
    }
}

public sealed partial class Window
{
    [HideFromIl2Cpp] void GeneralRows(GameSettingsSystem s,GameSettingsGraphic g,GameSettingsControls c,Func<bool> current,Action save){
        void Require(){if(!current())throw new InvalidOperationException("Reopen General. The profile changed.");}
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
                missingRanges=true;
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
        var fallback=GameOption.LutPicker(SelectedLut,Filters,name=>{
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
        },message=>Plugin.Logger.LogInfo(message));
        Setting LutEditor(string section){
            var original=SelectedLut();
            var keys=Filters().Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
            try{
                var ui=SettingsGUI_V2.instance;
                if(ui==null)throw new InvalidOperationException("No settings instance.");
                string[] labels=null;
                string[] List(){
                    Require();
                    if(ui==null || SettingsGUI_V2.instance?.Pointer!=ui.Pointer)
                        throw new InvalidOperationException("Reopen General.");
                    var native=ui.GetAvailableLUTs();
                    var items=new string[native?.Count??0];
                    for(int i=0;i<items.Length;i++)items[i]=native[i]?.text;
                    labels=items;
                    return items;
                }
                int Index()=>ui.GetAvailableLUTId();
                void Apply(int target){
                    var caption=labels[target];
                    try{
                        SettingsGUI_V2.UpdateLUT(target);
                        var after=SelectedLut();
                        if(Index()!=target || after==original || (!string.IsNullOrEmpty(original) && string.IsNullOrEmpty(after) && target!=0)
                            || !GameOption.MatchesLut(after,caption))
                            throw new InvalidOperationException("Game did not confirm the requested LUT.");
                        save();
                        Plugin.Logger.LogInfo($"LUT applied index={target} key={after}");
                    }catch(Exception e){
                        Plugin.Logger.LogWarning("LUT apply failed: "+e.Message);
                        if(current()){
                            g.ApplyLUT(original,true);
                            if(SelectedLut()!=original)throw new InvalidOperationException("Check color correction in the original menu.");
                            save();
                        }
                        throw;
                    }
                }
                var field=GameOption.NativeLuts(section,SelectedLut,List,Index,Apply);
                Plugin.Logger.LogInfo($"LUT catalog native={labels.Length} keys={keys.Length} current={original} index={Index()}");
                if(keys.Length>labels.Length && keys.Contains(original) && labels.All(x=>keys.Any(k=>GameOption.MatchesLut(k,x))))
                    throw new InvalidOperationException("Resource catalog includes additional names.");
                return field;
            }catch(Exception e){
                Plugin.Logger.LogInfo($"LUT catalog fallback keys={keys.Length} current={original} reason={e.Message}");
                if(!string.IsNullOrEmpty(original) && keys.Count(k=>string.Equals(k,original,StringComparison.OrdinalIgnoreCase))!=1)
                    throw new InvalidOperationException("Current LUT missing or ambiguous. Try again after Workshop content loads.");
                var editor=fallback.Editor(section);
                var write=editor.GameWrite;
                editor.GameWrite=value=>{
                    if(!keys.SequenceEqual(Filters().Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct()))
                        throw new InvalidOperationException("LUT catalog changed. Reopen Color correction.");
                    write(value);
                };
                return editor;
            }
        }
        gameRows.Add(fallback with {Editor=LutEditor});
        gameRows.Add(GameOption.Switch("Enable sensitive content",()=>s.disable_censorship,v=>s.disable_censorship=v,current,save));
        notice="Click a value to edit it. Sound levels are in Sound. Keyboard bindings are in Hotkeys.";
    }
}

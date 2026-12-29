using System;
using UnityEngine;
using UnityEngine.UI;
using Il2CppInterop.Runtime.Attributes;
namespace Redux.Settings;

public sealed partial class Window
{
    readonly System.Collections.Generic.List<GameOption> combinedRows=new();
    float nextScan;
    IntPtr nativeRoot;
    int nativeTab,nativeCount;
    [HideFromIl2Cpp] void ClearNative(){
        combinedRows.Clear();nativeRoot=IntPtr.Zero;nextScan=0;
    }
    [HideFromIl2Cpp] void UseOriginalMenu(bool active){
        if(!active){
            var menu=MainMenu.instance;
            if(!fromMenu || menu==null || menu.settings_tab==null || menu.currentTab!=menu.mainMenu_tab){
                notice="Open Settings from the main menu to access additional controls.";
                return;
            }
            menu.OpenTab(menu.settings_tab);
        }
        // Keep the game paused when handing input back to an existing settings screen.
        requestedPause=false;
        Close();
    }
    [HideFromIl2Cpp] void NativeHeader(){
        try{
            var ui=SettingsGUI_V2.instance;
            bool active=ui!=null && ui.isActiveAndEnabled && ui.contentPage!=null &&
                ui.contentPage.gameObject.activeInHierarchy && ui.contentPage.childCount>0;
            if(Button(680+extra,144,225,34,fromMenu?"Use original menu":"Return to pause")){
                if(fromMenu)UseOriginalMenu(active);
                else {requestedPause=false;Close();}
                return;
            }
            Text(R(245+extra,144,430,34),"Current player settings. Changes save immediately.",15,Muted);
            int tab=SettingsGUI_V2.currentOpenedMenu;
            if(!active || category>=2 || tab==(int)Corvostudio.SettingsData.SettingsPage.controls){
                if(nativeRoot!=IntPtr.Zero || combinedRows.Count!=gameRows.Count){ClearNative();combinedRows.AddRange(gameRows);}
                return;
            }
            var root=ui.contentPage;
            if(tab==nativeTab && nativeRoot==root.Pointer && nativeCount==root.childCount && Time.unscaledTime<nextScan)return;
            nativeTab=tab;nativeRoot=root.Pointer;nativeCount=root.childCount;
            nextScan=Time.unscaledTime+1;
            combinedRows.Clear();combinedRows.AddRange(gameRows);
            for(int i=0;i<root.childCount;i++){
                var child=root.GetChild(i);
                if(!child.gameObject.activeInHierarchy)continue;
                var texts=child.GetComponentsInChildren<Text>(false);
                string title=null;
                foreach(var t in texts)if(!string.IsNullOrWhiteSpace(t.text)){title=t.text.Trim();break;}
                if(string.IsNullOrEmpty(title))continue;
                var rawTitle=title;
                var labelParts=GameOption.NativeTitle(rawTitle);
                title=labelParts.Title;
                if(GameOption.ExtraTab(title)!=category || combinedRows.Exists(r=>string.Equals(r.Title,title,StringComparison.OrdinalIgnoreCase)))continue;
                var sliders=child.GetComponentsInChildren<Slider>(false);
                var drops=child.GetComponentsInChildren<Dropdown>(false);
                var toggles=child.GetComponentsInChildren<Toggle>(false);
                if(sliders.Length+drops.Length+toggles.Length!=1)continue;
                bool Ready(Selectable control)=>control!=null && control.isActiveAndEnabled && control.IsInteractable()
                    && ui!=null && ui.isActiveAndEnabled && ui.contentPage==root && child!=null && child.parent==root
                    && SettingsGUI_V2.currentOpenedMenu==tab;
                void Check(Selectable control){if(!Ready(control))throw new InvalidOperationException("Menu refreshed. Select the option again.");}
                if(sliders.Length==1){
                    var slider=sliders[0];if(!Ready(slider))continue;
                    string Read(){
                        Check(slider);
                        for(int k=texts.Length-1;k>=0;k--)
                            if(texts[k]!=null && !string.IsNullOrWhiteSpace(texts[k].text) && texts[k].text.Trim()!=rawTitle)
                                return texts[k].text.Trim();
                        return slider.value.ToString("0.####");
                    }
                    void Change(int dir){
                        Check(slider);
                        float step=slider.wholeNumbers?1f:(slider.maxValue-slider.minValue)/100;
                        if(!float.IsFinite(step)||step<=0)return;
                        slider.value=Mathf.Clamp(slider.value+dir*step,slider.minValue,slider.maxValue);
                    }
                    var row=new GameOption(title,false,Read,Change);
                    var range=GameRange.Native(slider.minValue,slider.maxValue,slider.wholeNumbers,Read());
                    if(range.Contains(slider.value)){
                        float Get(){
                            Check(slider);
                            if(slider.minValue!=range.Low || slider.maxValue!=range.High || slider.wholeNumbers!=range.Whole)
                                throw new InvalidOperationException("Slider range changed. Reopen this setting.");
                            return slider.value;
                        }
                        void Set(float value){Get();slider.value=value;}
                        var label=range.Scale==100?title+" (%)":title;
                        row=row with {Editor=range.Row(label,Get,Set).Editor};
                    }
                    combinedRows.Add(row with {Warning=labelParts.Warning});
                }else if(drops.Length==1){
                    var list=drops[0];if(!Ready(list) || list.options.Count<1)continue;
                    string[] Names(){
                        Check(list);
                        var entries=list.options;
                        var names=new string[entries.Count];
                        for(int k=0;k<names.Length;k++)names[k]=entries[k]?.text;
                        return names;
                    }
                    string Caption(){Check(list);return list.options[list.value]?.text??"Unnamed";}
                    var dropdown=GameOption.NativeList(title,Names,
                        ()=>{Check(list);return list.value;},index=>{Check(list);list.value=index;});
                    combinedRows.Add(dropdown with {Read=Caption,Warning=labelParts.Warning});
                }else{
                    var toggle=toggles[0];if(!Ready(toggle))continue;
                    string Read(){Check(toggle);return toggle.isOn?"ON":"OFF";}
                    void Change(int dir){Check(toggle);toggle.isOn=!toggle.isOn;}
                    combinedRows.Add(new GameOption(title,true,Read,Change){Warning=labelParts.Warning});
                }
            }
        }catch(Exception e){ClearNative();combinedRows.AddRange(gameRows);notice=e.Message;}
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;
using Il2CppInterop.Runtime.Attributes;
namespace Redux.Settings;

public sealed partial class Window
{
    int nativeTab=-1,nativeCount=-1;
    IntPtr nativeRoot;
    float nextScan;
    [HideFromIl2Cpp] void ClearNative(){nativeTab=nativeCount=-1;nativeRoot=IntPtr.Zero;nextScan=0;}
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
    // Read only active controls. No synthetic click on reset, preset, input or device buttons.
    [HideFromIl2Cpp] void NativeHeader(){
        try{
            var ui=SettingsGUI_V2.instance;
            bool active=ui!=null && ui.isActiveAndEnabled && ui.contentPage!=null;
            if(Button(680+extra,144,225,34,"Use original menu")){UseOriginalMenu(active);return;}
            if(!active){
                gameRows.Clear();ClearNative();
                Text(R(245+extra,144,425,34),"Easy Red 2 settings",16,Gold,true);
                Text(R(245+extra,213,650,38),"Gameplay, Graphics and Sound are available on the left.",16,White,true);
                Text(R(245+extra,260,650,32),"For more options, choose Use original menu from the main menu.",15,Muted);
                Text(R(245+extra,294,650,32),"To mirror its controls here, press "+Plugin.Key.Value+" while the original settings are open.",15,Muted);
                return;
            }
            if(Button(245+extra,144,78,34,"< Tab")){ui.SettingsTabLeft();ClearNative();gameRows.Clear();return;}
            if(Button(328+extra,144,78,34,"Tab >")){ui.SettingsTabRight();ClearNative();gameRows.Clear();return;}
            Text(R(418+extra,144,253,34),ui.title?.text??"Settings",16,Gold,true);

            int tab=SettingsGUI_V2.currentOpenedMenu;
            var root=ui.contentPage;
            if(tab!=nativeTab || root.Pointer!=nativeRoot || root.childCount!=nativeCount){
                if(tab!=nativeTab)optionPage=0;
                nativeRoot=root.Pointer;nativeTab=tab;nativeCount=root.childCount;
                nextScan=0;gameRows.Clear();
                notice="Reading active controls...";
            }
            if(Time.unscaledTime<nextScan)return;
            nextScan=Time.unscaledTime+1;
            gameRows.Clear();
            if(tab==(int)Corvostudio.SettingsData.SettingsPage.controls){
                notice="Use Hotkeys for keyboard controls or use the original menu.";return;
            }
            for(int i=0;i<root.childCount;i++){
                var child=root.GetChild(i);
                if(!child.gameObject.activeInHierarchy)continue;
                var texts=child.GetComponentsInChildren<Text>(false);
                string title=null;
                foreach(var t in texts)if(!string.IsNullOrWhiteSpace(t.text)){title=t.text.Trim();break;}
                if(string.IsNullOrEmpty(title))continue;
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
                            if(texts[k]!=null && !string.IsNullOrWhiteSpace(texts[k].text) && texts[k].text.Trim()!=title)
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
                    // Only convert a native percent when its live bounds and label agree.
                    if(slider.minValue==0 && slider.maxValue==1 && !slider.wholeNumbers && Read().TrimEnd().EndsWith("%")){
                        float Get(){Check(slider);return slider.value;}
                        void Set(float value){Check(slider);slider.value=value;}
                        row=row with {Editor=section=>GameOption.PercentageField(title,section,Get,Set)};
                    }
                    gameRows.Add(row);
                }else if(drops.Length==1){
                    var list=drops[0];if(!Ready(list) || list.options.Count<1)continue;
                    string Read(){Check(list);return list.options[list.value].text;}
                    void Change(int dir){Check(list);list.value=Math.Clamp(list.value+dir,0,list.options.Count-1);}
                    gameRows.Add(new GameOption(title,false,Read,Change));
                }else{
                    var toggle=toggles[0];if(!Ready(toggle))continue;
                    string Read(){Check(toggle);return toggle.isOn?"ON":"OFF";}
                    void Change(int dir){Check(toggle);toggle.isOn=!toggle.isOn;}
                    gameRows.Add(new GameOption(title,true,Read,Change));
                }
            }
            notice=gameRows.Count+" controls. Use the original menu for presets, devices and other special actions.";
        }catch(Exception e){gameRows.Clear();notice=e.Message;}
    }
}

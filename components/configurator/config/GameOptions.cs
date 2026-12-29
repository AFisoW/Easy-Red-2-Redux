using System;
using System.Collections.Generic;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;
using Menu=SettingsGUI_V2;

namespace Redux.Settings;

public sealed partial class Window
{
    bool gamePage;
    int category, optionPage;
    string notice="";
    static readonly string[] categories={"Gameplay","Graphics","Sound","Game menu"};
    const int PerPage=10;
    readonly List<GameOption> gameRows=new();

    [HideFromIl2Cpp] void OpenOptions(int tab)
    {
        gamePage=true;searchFocus=false;hovered=null;category=tab;optionPage=0;
        gameRows.Clear();notice="";
        ClearNative();
        try{
            if(!SavableData.IsDataLoaded())throw new InvalidOperationException("Waiting for game settings.");
            var settings=SavableData.Settings;
            var data=SavableData.Data;
            var s=settings.system;var g=settings.graphic;var c=settings.controls;
            if(data==null || s==null || g==null || c==null)throw new InvalidOperationException("Game settings unavailable.");
            bool Current()=>SavableData.IsDataLoaded() && SavableData.Data?.Pointer==data.Pointer &&
                SavableData.Settings?.system?.Pointer==s.Pointer && SavableData.Settings?.graphic?.Pointer==g.Pointer &&
                SavableData.Settings?.controls?.Pointer==c.Pointer;
            void ToggleRow(string title,Func<bool> get,Action<bool> set)
                => gameRows.Add(GameOption.Switch(title,get,set,Current,()=>data.SaveData(false)));
            void Percent(string title,Func<float> get,Action<float> set)
                => gameRows.Add(GameOption.Percent(title,get,set,Current,()=>data.SaveData(false)));
            if(tab==3){
                GeneralRows(s,g,c,Current,()=>data.SaveData(false));
                return;
            }
            if(tab==0){
                ToggleRow("HUD enabled",()=>s.enableGUI,s.SetGUIEnabled);
                ToggleRow("Show on-screen controls",()=>!s.disableOnScreenControls,s.SetOnScreenControlsEnabled);
                ToggleRow("UI player status",()=>s.playerUiStatsEnabled,s.SetPlayerStatsUiEnabled);
                ToggleRow("UI squad units",()=>!s.disableSquadUi,v=>s.disableSquadUi=!v);
                ToggleRow("UI squad order",()=>!s.disableOrderUi,v=>s.disableOrderUi=!v);
                ToggleRow("UI vehicle status",()=>!s.disableVehicleState,v=>s.disableVehicleState=!v);
                ToggleRow("UI vehicle ammunition",()=>!s.disableVehicleAmmos,v=>s.disableVehicleAmmos=!v);
                ToggleRow("UI 3D markers",()=>!s.disable3DMarkers,v=>s.disable3DMarkers=!v);
                ToggleRow("Show hitmarker",()=>s.enableHitMarker,Menu.ChangeEnabledHitmarker);
                ToggleRow("Damage inflicted feedback",()=>s.enableVehicleFeedback,Menu.ChangeEnabledVehFeedback);
                ToggleRow("Manual vehicle scope zeroing",()=>!s.disableVehicleManualZeroing,v=>s.disableVehicleManualZeroing=!v);
                ToggleRow("Show crosshair",()=>s.enableCrossHair,Menu.ChangeEnabledCrosshair);
                ToggleRow("Invert backward steering (tracks)",()=>c.backTrackSteeringInverted,v=>c.backTrackSteeringInverted=v);
                ToggleRow("Hold to aim",()=>c.holdToAim,v=>c.holdToAim=v);
                ToggleRow("Hold to sprint",()=>c.holdToRun,v=>c.holdToRun=v);
                ToggleRow("Auto-reload after last shot",()=>s.autoReloadAfterLastShoot,v=>s.autoReloadAfterLastShoot=v);
                Percent("Explosion shake intensity",()=>s.cameraShakeIntensity,v=>s.cameraShakeIntensity=v);
                ToggleRow("Camera animations (reloads)",()=>!s.disableCameraAnimation,v=>s.disableCameraAnimation=!v);
            }else if(tab==1){
                ToggleRow("HD grass",()=>g.hdGrass,Menu.EnableDisableHDGrass);
                ToggleRow("Realtime reflections",()=>g.SSRenabled,Menu.EnableDisableSSR);
                ToggleRow("Post-processing",()=>g.postProcessing_enabled,Menu.EnablePostProcessingGUI);
                ToggleRow("Lens flare",()=>!g.disableLensFlare,v=>{g.disableLensFlare=!v;g.ApplyPostProcessing();});
                ToggleRow("Depth of field",()=>g.DOFenabled,Menu.EnableDisableDOF);
                ToggleRow("High blur quality",()=>g.DOFquality_high,Menu.EnableDisableDOFHighQuality);
                ToggleRow("Shadows",()=>g.shadowsEnabled,Menu.EnableShadows);
                ToggleRow("Bullet holes",()=>g.bulletHoles,v=>g.bulletHoles=v);
                ToggleRow("Anisotropic textures",()=>g.anisotropic,Menu.ChangeAnisotropic);
                ToggleRow("MSAA",()=>g.MSAA,Menu.ChangeMSAA);
                ToggleRow("Parallax",()=>g.parallax_on,Menu.EnableTerrainParallax);
                ToggleRow("Better terrain blending",()=>g.better_terrain_blending,Menu.EnableTerrainBlending);
                ToggleRow("Stochastic texturing (terrain)",()=>g.stochastic_tiling_terrain,Menu.ChangeStochasticTilingTerrain);
                ToggleRow("V-Sync",()=>g.vSyncOn,Menu.SetVsync);
                ToggleRow("AI produces bullet casings",()=>g.ai_extract_casings,v=>g.ai_extract_casings=v);
                ToggleRow("Dynamic resolution",()=>g.automaticRenderScale,Menu.SetAutomaticRenderScaleEnabled);
                ToggleRow("Map prop caching",()=>!s.disable_map_pooling,v=>s.disable_map_pooling=!v);
                ToggleRow("FidelityFX Super Resolution",()=>g.fsr,Menu.ChangeFsr);
            }else{
                Percent("Master volume",()=>s.masterVolume,s.SetMasterVolume);
                Percent("Music volume",()=>s.musicVolume,s.SetMusicVolume);
                Percent("Voice volume",()=>s.voiceVolume,s.SetVoiceVolume);
                Percent("FX volume",()=>s.fxsVolume,s.SetFXsVolume);
                ToggleRow("Victory / defeat anthems",()=>!s.disable_winlost_anthems,v=>s.disable_winlost_anthems=!v);
            }
        }catch(Exception e){gameRows.Clear();notice=e.Message;}
    }

    [HideFromIl2Cpp] void DrawGameOptions(){
        Box(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.018f,.024f,.65f));
        Box(R(0,0,932+extra,PanelHeight),Ink);Box(R(0,0,932+extra,3),Gold);
        Text(R(25,11,330,25),"GobbyLab",17,Gold,true);
        Text(R(25,39,560,39),"Redux Control Center   /   Game Settings",21,White,true);
        if(Button(610+extra,25,156,36,"<  Back")){EndOptions();return;}
        if(Button(780+extra,25,126,36,Plugin.Key.Value+"   Close")){Close();return;}
        Box(R(0,82,217+extra,621),Rail);
        for(int i=0;i<categories.Length;i++){
            int top=92+i*60;
            var tab=R(10,top,197+extra,55);
            if(i==category || tab.Contains(mouse))Box(tab,i==category?Tile:Hover);
            if(i==category)Box(R(10,top,3,55),Gold);
            Text(R(23,top+3,177+extra,20),"EASY RED 2",11,Muted,true);
            Text(R(23,top+21,177+extra,30),categories[i],18,i==category?Gold:White,true);
            if(click && tab.Contains(mouse)){click=false;OpenOptions(i);return;}
        }
        Text(R(245+extra,88,646,46),"Game Settings   /   "+categories[category],22,White,true);
        if(category==3)NativeHeader();
        else Text(R(245+extra,144,661,34),"Current player settings. Changes save immediately.",15,Muted);
        var rows=showMirror ? mirroredRows : gameRows;
        int pages=Math.Max(1,(rows.Count+PerPage-1)/PerPage);
        optionPage=Math.Clamp(optionPage+Math.Sign(wheel),0,pages-1);
        for(int j=0;j<PerPage && optionPage*PerPage+j<rows.Count;j++){
            var row=rows[optionPage*PerPage+j];int y=195+j*51;
            Box(R(240+extra,y,667,46),Rail);
            Text(R(253+extra,y,318,46),row.Title,16,White,true);
            try{
                var value=row.Read();
                int direction=0;
                if(row.Change==null){
                    if(row.Editor==null)Text(R(585+extra,y,307,46),value,15,Muted,true,true);
                    else if(Button(585+extra,y+5,307,36,value,true)){
                        BeginEdit(row.Editor(categories[category]),false);
                        return;
                    }
                }else if(row.Binary){
                    if(Button(585+extra,y+5,307,36,value,value=="ON"))direction=1;
                }else{
                    if(row.Editor!=null){
                        if(Button(631+extra,y+5,213,36,value,true)){
                            var field=row.Editor(categories[category]);
                            BeginEdit(field,false);
                            return;
                        }
                    }else Text(R(631+extra,y,210,46),value,15,Gold,true,true);
                    if(Button(584+extra,y+5,44,36,"-"))direction=-1;
                    if(Button(848+extra,y+5,44,36,"+"))direction=1;
                }
                if(direction!=0){
                    row.Change(direction);
                    notice=row.Title+"  /  "+row.Read();
                    Plugin.Logger.LogInfo("Game Settings changed: "+row.Title);
                    return;
                }
            }catch(Exception e){
                Text(R(584+extra,y,308,46),"Unavailable",14,Muted,true,true);
                notice=e.Message;
            }
        }
        if(pages>1){
            if(Button(240+extra,714,110,35,"< Previous"))optionPage=Math.Max(0,optionPage-1);
            Text(R(357+extra,714,100,35),$"{optionPage+1} / {pages}",15,White,false,true);
            if(Button(465+extra,714,110,35,"Next >"))optionPage=Math.Min(pages-1,optionPage+1);
        }
        Text(R(25,767,880+extra,30),notice,15,Gold);
        Text(R(25,804,875+extra,30),"Esc returns to mods. Some changes take effect next mission. Use Game menu for more options.",14,Muted);
    }
    [HideFromIl2Cpp] void EndOptions(){gamePage=false;gameRows.Clear();notice="";ClearNative();}
}

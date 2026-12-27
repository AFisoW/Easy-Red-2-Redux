using System;
namespace Redux.Settings;
internal static class Timing
{
    internal static string Classify(string id,string section,string key){
        if(key is "AppliedQualityPreset" or "ConfigVersion" or "ConfigRevision" or "LevelsVersion" or "DisabledSwitchSnapshot")return "INTERNAL";
        return id switch{
            "com.er2.modernuioverhaul" or "ER2_Gore" or "ER2_FleshWounds" or "ER2_DeathAnimations"=>"RESTART",
            "ER2_RemoveStains" or "ER2_ReactiveRagdoll" or "ER2_ImpactFX" or "er2.historicalir"=>"LIVE",
            "er2.rangefinder"=>key=="RangeKey"?"RESTART":"LIVE",
            "er2.personalmodpack.qol"=>key switch{
                "TankTargetVetoEnabled" or "RockTraversalEnabled" or "RockTraversalFastStart"=>"RESTART",
                "RockTraversalDetailedSampling" or "MaxObstacleColliderHeightMeters"=>"INTERNAL",
                "Enabled" when section=="02 - Vehicle Collision"=>"INTERNAL",
                "RockTraversalMaximumRockHeightMeters"=>"NEXT ROCK SCAN",
                _=>"LIVE"
            },
            "ca.antoi.er2.tacticalai"=>section=="Compatibility - startup" || key is "RaiseAudioVoiceCapacity" or "DeferredInteropHandleCleanup" or "InstallGameplayPatches"?"RESTART":
                key is "VehicleEngineSound" or "TracerBrightness" or "TracerSizeMultiplier" or "TracerLengthMultiplier" || RuntimeKeys.ReadsValue(section,key)?"LIVE":null,
            "cochonnes.er2.vehiclerealism" when key is "TankRealism" or "PlaneRealism"=>"RESTART",
            "cochonnes.er2.immersivehud" when key is "SpectateCamEnabled" or "CountAiKills" or "InvGrenadesUnderAmmo"=>"RESTART",
            "cochonnes.er2.immersiveeffects" when (section=="Terrain Deformation" && key=="Enabled") || key=="RaiseVoiceLimit"=>"RESTART",
            "cochonnes.er2.immersiveeffects" when section=="Sound Pools"=>"RESTART TO SHRINK POOLS",
            "cochonnes.er2.immersiveeffects" when section=="Animations" && key=="Enabled"=>"RESTART IF OFF AT STARTUP",
            "cochonnes.er2.dynamicweather" when section=="General" && key=="Enabled"=>"RESTART IF OFF AT STARTUP",
            "cochonnes.er2.dynamicweather" when key is "Storms" or "MapFogHoldSeconds" or "AnchorToGround" or "MatchMapFogAtStart" or "UseMapFogAtStart" or "RespectMissionSeason"=>"NEXT MISSION",
            "cochonnes.er2.immersiveeffects" or "cochonnes.er2.immersivehud" or "cochonnes.er2.dynamicweather" or "cochonnes.er2.scoretracker" or "cochonnes.er2.vehiclerealism"=>"AUTO RELOAD",
            _=>null
        };
    }
    internal static Setting Configure(string id, Setting row,string profile=null,string fallback=null){
        var k=row.Entry.Definition.Key;
        var reviewed=profile??Classify(id,row.Section,k);
        if(reviewed=="INTERNAL")return null;
        var declared=Profiles.Declared(row.Entry,out var conflict);
        var mode=conflict?null:declared??reviewed??fallback;
        if(declared!=null)row.Source="Mod";
        row.Restart=mode=="RESTART";row.Unknown=mode==null;row.Timing=mode;
        if(id=="er2.historicalir" && k=="Preset" && row.Entry.Description.AcceptableValues==null && row.Entry.SettingType==typeof(string)){
            row.Type="choices";row.Choices=new[]{"Historical","Vanilla","Gini","Custom"};
        }
        if((row.Type=="readonly" || row.Type=="number") && row.Entry.SettingType==typeof(float)){
            if(id=="er2.historicalir" && row.Section=="Historical.ZG1229.Custom"){
                row.Type="float";row.Min=0;row.Max=float.MaxValue;row.Step=k=="FlashlightStrength"?1f:.01f;
            }
            if(id=="er2.personalmodpack.qol" && k=="RockTraversalRadiusMeters"){
                row.Type="float";row.Min=15;row.Max=80;row.Step=1;
            }
            if(id=="er2.personalmodpack.qol" && k=="RockTraversalMaximumRockHeightMeters"){
                row.Type="float";row.Min=.3f;row.Max=2;row.Step=.05f;
            }
        }
        if(Profiles.IsReadOnly(row.Entry))row.Type="readonly";
        return row;
    }
}

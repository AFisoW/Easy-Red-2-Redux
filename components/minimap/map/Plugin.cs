using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;
using UnityEngine.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace ER2.ReduxMinimap
{
    [BepInPlugin("er2.reduxminimap", "ER2 Redux Minimap", "0.6.10")]
    public sealed class Plugin : BasePlugin
    {
        internal static ManualLogSource Logger;
        internal static ConfigEntry<bool> AutoTerrain, Enabled, ShowObjectives, ShowOrder, LiveConfigReload, Circle, ResolutionScaling, RotateWithPlayer, ShowCompass, ShowHeadingDegrees, NightModeEnabled;
        internal static ConfigEntry<float> DayOpacity, DayContrast, DaySaturation, DayMapBrightness, DayFeatureBrightness, NightOpacity, NightContrast, NightSaturation;
        internal static ConfigEntry<bool> HqEnabled,HqRoutes,HqArrows,HqWaypointRoutes,HqWaypointPips,HqHighlightOwn,HqOwnNoSignal,HqCallsigns,HqRoles,HqRoleColors,HqZones,HqObjectives,HqArtillery,HqDanger,HqSmoke,HqOutlines,HqFill,HqLabels;
        internal static ConfigEntry<bool> ShowOrderText,SupplyEnabled;
        internal static ConfigEntry<float> OrderTextScale,SupplyScale,SupplyOpacity;
        internal static ConfigEntry<bool>[] SupplyTypes;
        internal static ConfigFile Settings;
        internal static ConfigEntry<float> Size, Margin, Range, FeatureOpacity, TopoOpacity, OffsetX, OffsetY, ObjectiveMarkerScale, OrderMarkerScale, ObjectiveFontSize, BorderWidth, NightStartsHour, DayStartsHour, NightMapBrightness, NightFeatureBrightness;
        internal static ConfigEntry<string> NightModeTest, NightAutoSource;
        public override void Load()
        {
            Logger = Log; Settings=Config;
            Enabled = Config.Bind("General", "Enabled", true, "Show the independent minimap.");
            Size = Config.Bind("Display", "SizeAt1080p", 220f, "Square size scaled with screen height.");
            Margin = Config.Bind("Display", "MarginAt1080p", 24f, "Left and bottom margin.");
            Range = Config.Bind("Display", "RangeMeters", 400f, "Visible map width in metres.");
            HqEnabled=Config.Bind("Battle Hardened","Enabled",true,"Toggle all Battle Hardened minimap elements without changing individual settings. Without radio only your own active flank route can be shown.");
            HqRoutes=Config.Bind("Battle Hardened","Routes",true,"Toggle all squad arrows and tags. Zone settings are independent.");
            HqArrows=Config.Bind("Battle Hardened","Arrows",true,"Draw squad routes and arrowheads. Callsigns and roles may remain visible without arrows.");
            HqWaypointRoutes=Config.Bind("Battle Hardened","WaypointRoutes",true,"Follow active Battle Hardened staging waypoints. Turn off to draw direct routes instead. Requires squad arrows.");
            HqWaypointPips=Config.Bind("Battle Hardened","WaypointPips",true,"Mark the turn with a small outlined square when flank routes are enabled.");
            HqHighlightOwn=Config.Bind("Battle Hardened","HighlightOwn",true,"Highlight your squad route in gold and replace its callsign initial with YOU when available.");
            HqOwnNoSignal=Config.Bind("Battle Hardened","OwnNoSignal",true,"Show only your active flank route during NO SIGNAL, using local squad data. Requires squad arrows and flank routes.");
            HqCallsigns=Config.Bind("Battle Hardened","Callsigns",true,"Show the first letter of each squad callsign at its position.");
            HqRoles=Config.Bind("Battle Hardened","Roles",true,"Show the squad role such as PUSH or FLANK. Turn off both text options for arrows only.");
            HqRoleColors=Config.Bind("Battle Hardened","RoleColors",true,"Use Battle Hardened role colors for arrows and tags. Disable for uniform blue.");
            HqZones=Config.Bind("Battle Hardened","Zones",true,"Toggle all HQ zones, labels and objective areas on page 2. Standard objective letters keep their own setting.");
            HqObjectives=Config.Bind("Battle Hardened","Objectives",true,"Show the shape of active mission objectives. The objective letters are controlled separately under Markers.");
            HqArtillery=Config.Bind("Battle Hardened","Artillery",true,"Show friendly HQ artillery warnings including their optional ARTY label.");
            HqDanger=Config.Bind("Battle Hardened","Danger",true,"Show danger hotspots including their optional HOT label.");
            HqSmoke=Config.Bind("Battle Hardened","Smoke",true,"Show smoke screens including their optional SMK label.");
            HqOutlines=Config.Bind("Battle Hardened","Outlines",true,"Draw borders around enabled HQ zones and objective areas.");
            HqFill=Config.Bind("Battle Hardened","Fill",true,"Tint the inside of enabled HQ zones and objective areas. Turn off for a clearer terrain view.");
            HqLabels=Config.Bind("Battle Hardened","Labels",true,"Show ARTY, HOT and SMK for enabled HQ zone types. Labels can remain visible with both outlines and fill off.");
            FeatureOpacity = Config.Bind("Layers", "FeatureOpacity", 1f, "Buildings and roads overlay opacity.");
            AutoTerrain = Config.Bind("Layers","AutoTerrain",true,"Select a terrain blend by map. Turn off to use your saved manual blend.");
            TopoOpacity = Config.Bind("Layers", "TopoOpacity", 0f, "Manual blend when automatic selection is off. 0 = original terrain, 1 = topographic paper map.");
            ShowObjectives = Config.Bind("Markers", "ShowObjectives", true, "Show active mission objectives from BattleManager.");
            DayOpacity=Config.Bind("Day Map","Opacity",1f,"Map opacity. Zero hides the map layers and keeps the HUD markers.");
            DayContrast=Config.Bind("Day Map","Contrast",1f,"Contrast of map layers. 1 = unchanged.");
            DaySaturation=Config.Bind("Day Map","Saturation",1f,"Colour intensity. 0 = grayscale, 1 = unchanged.");
            DayMapBrightness=Config.Bind("Day Map","MapBrightness",1f,"Base map brightness. 1 = unchanged.");
            DayFeatureBrightness=Config.Bind("Day Map","FeatureBrightness",1f,"Building and road brightness. 1 = unchanged.");
            NightOpacity=Config.Bind("Night Map","Opacity",1f,"Map opacity. Zero hides the map layers and keeps the HUD markers.");
            NightContrast=Config.Bind("Night Map","Contrast",1f,"Contrast of map layers. 1 = unchanged.");
            NightSaturation=Config.Bind("Night Map","Saturation",1f,"Colour intensity. 0 = grayscale, 1 = unchanged.");
            OrderTextScale=Config.Bind("Markers","OrderTextScale",1f,"Scale the order text. Long orders shrink to fit the map.");
            SupplyEnabled=Config.Bind("Supplies","Enabled",true,"Show repair and resupply icons inside the minimap.");
            SupplyScale=Config.Bind("Supplies","Scale",1f,"Scale supply icons relative to 19 pixels at 1080p.");
            SupplyOpacity=Config.Bind("Supplies","Opacity",1f,"Set supply icon opacity independently of the map.");
            SupplyTypes=new[]{
                Config.Bind("Supplies","Ammo",true,"Show ammunition on the map."),
                Config.Bind("Supplies","Mines",true,"Show mine supplies on the map."),
                Config.Bind("Supplies","Grenades",true,"Show grenade supplies on the map."),
                Config.Bind("Supplies","Repair",true,"Show repair stations on the map."),};
            ShowOrderText=Config.Bind("Markers","ShowOrderText",true,"Show the current order as a short label. Requires Show squad orders.");
            ShowOrder = Config.Bind("Markers", "ShowOrder", true, "Show current local squad order.");
            ObjectiveMarkerScale=Config.Bind("Markers", "ObjectiveMarkerScale", 1.25f, "Scale of objective marker relative to ObjectiveFontSize.");
            OrderMarkerScale=Config.Bind("Markers", "OrderMarkerScale", 1.20f, "Scale of squad order icon relative to 22 reference pixels.");
            ObjectiveFontSize=Config.Bind("Markers", "ObjectiveFontSize", 18f, "Approximate objective glyph height in reference pixels, before marker scaling.");
            RotateWithPlayer=Config.Bind("Display", "RotateWithPlayer", false, "Rotate map with camera heading; false keeps north up. Live reload supported.");
            ShowCompass=Config.Bind("Display", "ShowCompass", true, "Show a compass around the minimap; it follows the map rotation.");
            ShowHeadingDegrees=Config.Bind("Display", "ShowHeadingDegrees", true, "Show the current camera bearing in degrees above the minimap.");
            BorderWidth=Config.Bind("Display", "BorderWidthAt1080p", 4f, "Black map outline width in reference pixels; 0 hides it.");
            Circle=Config.Bind("Display", "Circle", true, "Circular minimap; false restores square.");
            OffsetX=Config.Bind("Display", "OffsetX", 0f, "Extra horizontal offset from left margin, in reference pixels.");
            OffsetY=Config.Bind("Display", "OffsetY", 0f, "Extra vertical offset from bottom margin, in reference pixels.");
            ResolutionScaling=Config.Bind("Display", "ResolutionScaling", true, "Scale size and offsets by screen height / 1080.");
            LiveConfigReload=Config.Bind("General", "LiveConfigReload", true, "Reload this config when the file is saved.");
            NightModeEnabled=Config.Bind("Night Map", "Enabled", true, "Tint the displayed map darker at night; cached PNGs are not changed.");
            NightStartsHour=Config.Bind("Night Map", "NightStartsHour", 20f, "Night mode starts at this in-game hour (0..24).");
            DayStartsHour=Config.Bind("Night Map", "DayStartsHour", 6f, "Day mode returns at this in-game hour (0..24).");
            NightMapBrightness=Config.Bind("Night Map", "MapBrightness", 0.55f, "Night-time brightness of the base map (0.25..2). Markers/compass are unaffected.");
            NightFeatureBrightness=Config.Bind("Night Map", "FeatureBrightness", 0.70f, "Night-time brightness of roads and buildings overlay (0.25..2).");
            NightModeTest=Config.Bind("Night Map", "Mode", "Auto", "Auto = automatic day/night; Day/Night = manual preview, live reload supported.");
            NightAutoSource=Config.Bind("Night Map", "AutoSource", "Sun", "Sun = match in-game scene sunlight (photo-mode changes supported); Clock = original time thresholds. Sun falls back to Clock if no directional light is available.");
            Log.LogInfo("Minimap config ready. Registering MinimapRunner.");
            try { AddComponent<MinimapRunner>(); }
            catch(Exception e){
                Log.LogError("Minimap registration failed: "+e.ToString().Replace("\r","").Replace("\n"," | "));
                throw;
            }
            Log.LogInfo("Redux Minimap 0.6.10: standalone renderer with sun-based automatic night palette and clock fallback");
        }
    }

    public sealed partial class MinimapRunner : MonoBehaviour
    {
        public MinimapRunner(IntPtr ptr) : base(ptr) {}
        private string root, currentKey = "", status = "";
        private MethodInfo mapName, playerPos;
        private PlayerController controller;
        private Texture2D picture, arrow, features, topo;
        private CacheEntry entry;
        private float nextLayerCheck,nextPoll, nextController, heading;
        private float mapRotation, mapSin, mapCos=1f;
        private Vector3 position;
        private bool visible;
        private GameObject hud;
        private RawImage mapImage, arrowImage, borderImage, featureImage, topoImage;
        private bool drawLogged;
        private bool menuHidden;
        private Func<bool> gameMenuOpen;
        private float nextMenuResolve;
        private string menuError="";
        private bool IsMenuOpen()
        {
            try
            {
                // Native pause state, not a toggle based on the Escape key.
                if (global::Pause.IsPaused()) return true;
                if (gameMenuOpen == null && Time.unscaledTime >= nextMenuResolve)
                {
                    nextMenuResolve = Time.unscaledTime + 2f;
                    foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        if (a.GetName().Name != "ER2ImmersiveHUD") continue;
                        var t = a.GetType("ImmersiveHUD.HudController");
                        var m = t?.GetMethod("GameMenuOpen", StaticFlags, null, Type.EmptyTypes, null);
                        if (m != null && m.ReturnType == typeof(bool))
                            gameMenuOpen = (Func<bool>)m.CreateDelegate(typeof(Func<bool>));
                        break;
                    }
                }
                return gameMenuOpen != null && gameMenuOpen();
            }
            catch (Exception e)
            {
                string message=e.GetBaseException().Message;
                if(menuError!=message) { menuError=message; Plugin.Logger.LogWarning("Menu state: "+message); }
                return Time.timeScale <= 0f;
            }
        }
        private bool HideForMenu()
        {
            bool open=IsMenuOpen();
            if(open != menuHidden)
            {
                menuHidden=open;
                Plugin.Logger.LogInfo(open ? "Menu open: minimap hidden" : "Menu closed: minimap resumed");
            }
            if(open && hud!=null && hud.activeSelf) hud.SetActive(false);
            return open;
        }
        private void LateUpdate()
        {
            // Catch menu transitions occurring after our Update in the same frame.
            if(hud!=null && hud.activeSelf) HideForMenu();
        }
        private RawImage clipImage;
        private Mask clipMask;
        private Texture2D circleTexture;
        private readonly Dictionary<char,Texture2D> letters=new Dictionary<char,Texture2D>();
        private readonly List<char> objectiveLetters=new List<char>();
        private readonly List<Color> objectiveColors=new List<Color>();
        private float nextConfigCheck, configDue;
        private long configStamp, configLength;
        private bool configPending;
        private string configError="";
        private void CheckConfig()
        {
            if(!Plugin.LiveConfigReload.Value || Time.unscaledTime<nextConfigCheck) return;
            nextConfigCheck=Time.unscaledTime+0.5f;
            try
            {
                var f=new FileInfo(Plugin.Settings.ConfigFilePath);
                if(!f.Exists) return;
                long stamp=f.LastWriteTimeUtc.Ticks, len=f.Length;
                if(stamp!=configStamp || len!=configLength)
                { configStamp=stamp; configLength=len; configPending=true; configDue=Time.unscaledTime+0.5f; return; }
                if(configPending && Time.unscaledTime>=configDue)
                { Plugin.Settings.Reload(); configPending=false; configError=""; Plugin.Logger.LogInfo("Live config reloaded"); }
            }
            catch(Exception e) { configPending=false; if(configError!=e.Message) { configError=e.Message; Plugin.Logger.LogWarning("Config reload: "+configError); } }
        }
        private static char LetterFrom(string value)
        {
            if(string.IsNullOrWhiteSpace(value)) return '?';
            value=value.Trim();
            if(value.Length==1 && char.ToUpperInvariant(value[0])>='A' && char.ToUpperInvariant(value[0])<='Z') return char.ToUpperInvariant(value[0]);
            return '?';
        }
        private char ObjectiveLetter(MissionObjective obj)
        {
            // Prefer the game's objective identifier, not enumeration order.
            char c=LetterFrom(obj.objectiveName);
            if(c!='?') return c;
            c=LetterFrom(obj.GetDisplayName());
            if(c!='?') return c;
            // Optional read-only fallback for a native GUI letter, never require visibility.
            try
            {
                var gui=obj.gui;
                if(gui!=null)
                {
                    var prop=gui.GetType().GetProperty("objective_letter");
                    var label=prop?.GetValue(gui);
                    c=LetterFrom(label?.GetType().GetProperty("text")?.GetValue(label) as string);
                }
            } catch(Exception) { }
            return c;
        }
        private static string Tint(Color c)
        {
            return c.r>c.b+.08f?"red":c.b>c.r+.08f?"blue":"neutral";
        }
        private Color ObjectiveColor(MissionObjective obj, char letter, out string info)
        {
            info="no battle";
            var b=BattleManager.GetCurrentBattleData();
            if(b==null)return Color.white;
            string a=b.GetInvadersFaction(), d=b.GetDefendersFaction(), player=BattleManager.PlayerFaction;
            string owner=null,source="legacy",holder=null,taskColor="?",axis="?";
            var task=obj.missionTask;
            if(task!=null){
                var area=task.TryCast<MissionTaskConquerArea>();
                var front=task.TryCast<MissionTaskPushFrontline>();
                if(front!=null){owner=front.FactionCurrentlyOwning();source="front";}
                else if(area!=null){owner=area.ownerFaction;source="area";}
                try{
                    var c=task.GetTaskCompletationColor();
                    taskColor=c.r>c.b+.1f?"red":c.b>c.r+.1f?"blue":"neutral";
                }catch{}
            }
            try{holder=obj.holderFaction;}catch{}
            string secured=obj.GetSecuredFaction();
            bool done=obj.IsSecured();
            if(source=="legacy"){
                if(obj.TryCast<MissionObjectiveScripted>()!=null){owner=MarkerSide.ScriptOwner(holder,secured,done,a,d);
                    source=MarkerSide.Known(holder,a,d)?"script-holder":"script-inferred";}
                else if(MarkerSide.Known(holder,a,d)){owner=holder;source="holder";}
                else if(MarkerSide.Known(secured,a,d))owner=done?secured:MarkerSide.Same(secured,a)?d:a;
            }
            var side=MarkerSide.Resolve(owner,a,d,player);
            string extra="";
            if(source=="script-inferred" && task!=null && !done){
                float target=float.NaN, progress=float.NaN, visible=float.NaN;
                string tint=taskColor, read="task", slotColor="-", hudColor="-";
                try{progress=task.GetTaskCompletationPercentage();}catch{}
                try{
                    var hud=MissionStatusGUI.instance;
                    if(hud!=null){
                        try{hudColor=Tint(hud.GetObjectiveFillColor(task));}catch{}
                        var slots=hud.objSlots;
                        if(slots!=null && letter!='?'){
                            for(int z=0;z<Math.Min(slots.Count,64);z++){
                                var slot=slots[z];
                                if(slot==null || slot.go==null || !slot.go.activeSelf || slot.letter==null ||
                                   LetterFrom(slot.letter.text)!=letter) continue;
                                target=slot.targetFill;
                                read="slot";
                                if(slot.fill!=null){
                                    visible=slot.fill.fillAmount;
                                    slotColor=Tint(slot.fill.color);
                                    if(slotColor=="blue" || slotColor=="red")tint=slotColor;
                                }
                                break;
                            }
                        }
                    }
                }catch(Exception e){read="task-"+e.GetType().Name;}
                side=MarkerSide.ScriptDisplay(side,tint,target,progress);
                extra=$" read={read} target={target:F2} visible={visible:F2} progress={progress:F2} slotTint={slotColor} hudTint={hudColor}";
            }
            try{if(MarkerSide.Known(owner,a,d))axis=ResourcesManager.IsAxis(owner).ToString();}catch{}
            info=$"source={source} baseOwner={owner} holder={holder} securedFaction={secured} secured={done} attack={a} defense={d} player={player} axisOwner={axis} taskTint={taskColor} map={side}{extra}";
            return side=="blue"?new Color(.20f,.55f,1f,1f):side=="red"?new Color(1f,.22f,.22f,1f):Color.white;
        }
        private readonly List<Vector3> objectivePositions = new List<Vector3>();
        private readonly List<RawImage> objectiveImages = new List<RawImage>();
        private RawImage orderImage;
        private Texture2D orderFallback;
        private Sprite orderSprite;
        private Vector3 orderPosition;
        private bool hasOrder;
        private float nextMarkerPoll;
        private string markerStatus = "", markerError = "", objectiveDetail = "";
        private void ResetMarkers()
        {
            objectivePositions.Clear(); objectiveLetters.Clear(); objectiveColors.Clear(); hasOrder=false; orderSprite=null; command=sourceKind=""; hq?.Reset(); supplyOverlay?.Reset(); nextMarkerPoll=0; markerStatus=""; objectiveDetail="";
        }
        private void PollMarkers()
        {
            if(Time.unscaledTime < nextMarkerPoll) return;
            nextMarkerPoll=Time.unscaledTime+0.35f;
            objectivePositions.Clear(); objectiveLetters.Clear(); objectiveColors.Clear(); hasOrder=false; orderSprite=null; command=sourceKind="";
            hq??=new HqOverlay();
            try{hq.Poll(controller!=null?controller.GetControlledCharacter():null);}catch(Exception){hq.Reset();}
            string errors=""; var details=new List<string>();
            try
            {
                var battle=BattleManager.instance;
                if((Plugin.ShowObjectives.Value || hq.Areas) && battle!=null)
                {
                    var active=battle.ActiveObjectives(true);
                    if(active!=null)
                    {
                        var it=active.GetEnumerator();
                        var cursor=it.Cast<Il2CppSystem.Collections.IEnumerator>();
                        try
                        {
                            for(int scanned=0; scanned<256 && objectivePositions.Count<64 && cursor.MoveNext(); scanned++)
                            {
                                var obj=it.Current;
                                if(obj==null) continue;
                                var pos=obj.transform.position;
                                if(float.IsFinite(pos.x) && float.IsFinite(pos.z))
                                {
                                    char letter='?'; Color color=Color.white;
                                    string info="unknown";
                                    try { letter=ObjectiveLetter(obj); color=ObjectiveColor(obj,letter,out info); } catch(Exception ex) {info=ex.Message;}
                                    hq.Objective(obj,pos,color);
                                    objectivePositions.Add(pos); objectiveLetters.Add(letter); objectiveColors.Add(color);
                                    details.Add($"{letter}: {info}");
                                }
                            }
                        }
                        finally { if(it!=null) it.TryCast<Il2CppSystem.IDisposable>()?.Dispose(); }
                    }
                }
            }
            catch(Exception e) { objectivePositions.Clear(); objectiveLetters.Clear(); objectiveColors.Clear(); errors="Objectives: "+e.GetBaseException().Message; }
            try
            {
                var soldier=controller.GetControlledCharacter();
                var squad=soldier!=null ? soldier.joinedSquad : null;
                if(Plugin.ShowOrder.Value && squad!=null)
                {
                    ReadCommand(squad,soldier);
                }
            }
            catch(Exception e) { hasOrder=false; errors+=" Order: "+e.GetBaseException().Message; }
            if(errors!=markerError) { markerError=errors; if(errors.Length>0) Plugin.Logger.LogWarning("Marker read: "+errors); }
            string detail=string.Join(" | ",details);
            if(detail!=objectiveDetail) { objectiveDetail=detail; Plugin.Logger.LogInfo("Objective details: "+detail); }
            string state=$"Objectives={objectivePositions.Count}; order={hasOrder}; nativeIcon={orderSprite!=null}; command={command}; source={sourceKind}";
            if(state!=markerStatus) { markerStatus=state; Plugin.Logger.LogInfo("Markers: "+state); }
        }
        private static readonly string[] Glyphs = {"AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAIAP4AEAD/ABAB/wAQD//wAA/v8AAP7/AAA+fAAAPHwAAHw8AAB8PAAAeD4AAPgeAADwHgAA8B8AAPAPAADgDwAA4A8AAOAHAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD+DwAA/j8AAP5/AAA+fAAAPvgAAD74AAA++AAAPnwAAP4/AAD+HwAA/j8AAD58AAA+fAAAPnwAAD58AAD+PwAA/j8AAP4PAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADAHwAA8H8AAPh/AAD8cAAAPkAAAD4AAAAfAAAAHwAAAB8AAAAfAAAAHwAAAB8AAAA+AAAAPkAAAPxwAAD4fwAA8H8AAMAfAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD/BwAA/x8AAP8/AAAffgAAH/wAAB/4AAAf8AAAH/ABAB/wAQAf8AEAH/ABAB/wAAAf+AAAH/wAAB9+AAD/PwAA/x8AAP8HAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD8fwAA/H8AAPx/AAB8AAAAfAAAAHwAAAB8AAAAfAAAAPw/AAD8PwAA/D8AAHwAAAB8AAAAfAAAAHwAAAD8PwAA/D8AAPw/AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAB8AAAAfAAAAHwAAAB8AAAAfAAAAHwAAAB8AAAAfAAAAPw/AAD8PwAA/D8AAHwAAAB8AAAAfAAAAHwAAAD8PwAA/D8AAPw/AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADgHwAA+P8AAPz/AAB++AAAH/AAAB/wAIAP8ACAD/4AgA/+AIAP/gCADwAAgA8AAAAfAAAAH0AAAH5wAAD8fwAA+H8AAOAfAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAf+AAAH/gAAB/4AAAf+AAAH/gAAB/4AAAf+AAAH/gAAP//AAD//wAA//8AAB/4AAAf+AAAH/gAAB/4AAAf+AAAH/gAAB/4AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAA8AAAAPADAADwBwAAwAcAAIAPAACADwAAgA8AAIAPAACADwAAgA8AAIAPAACADwAAgA8AAIAPAACADwAAgA8AAIAPAACADwAAgA8AAIAPAACADwAAgA8AAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAf+AEAH/wAAB9+AAAfPwAAnx8AAN8PAAD/BwAA/wMAAP8BAAD/AAAA/wEAAP8DAADfBwAAnw8AAB8fAAAfPgAAH3wAAB/4AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD4/wAA+P8AAPj/AAD4AAAA+AAAAPgAAAD4AAAA+AAAAPgAAAD4AAAA+AAAAPgAAAD4AAAA+AAAAPgAAAD4AAAA+AAAAPgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAMAH4APAB+ADwAfgA8DH4wPAx+MDwOfjA8Dn5wPA5+cDwPfvA8B37wPAf+4DwH/+A8A//APAP/wDwB/8A8Af+APAH/gDwA/wAwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAf+AAAH/wAAB/+AAAf/gAAH/8AAB//AACf/wAAn/cAAN/zAADf8wAA//EAAP/xAAD/8AAA//AAAH/wAAB/8AAAP/AAAD/wAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADgDwAA+D8AAP5/AAA+/AAAH/gAAB/wAYAP8AGAD/ABgA/wAYAP8AGAD/ABgA/wAQAf8AEAH/gAAD78AAD+fwAA+D8AAOAPAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA+AAAAPgAAAD4AAAA+AAAAPgAAAD4AAAA+AAAA/g8AAP4/AAD+fwAAPnwAAD74AAA++AAAPvgAAD58AAD+fwAA/j8AAP4PAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAPgAAAB8AAAAPAAAAB4AAOAfAAD4PwAA/n8AAD78AAAf+AAAH/ABgA/wAYAP8AGAD/ABgA/wAYAP8AGAD/ABAB/wAQAf+AAAPvwAAP5/AAD4PwAA4A8AAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA+8AEAPvgAAD74AAA+fAAAPnwAAD4+AAA+PgAA/h8AAP4PAAD+HwAAPj4AAD58AAA+fAAAPnwAAD5+AAD+PwAA/j8AAP4PAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADwDwAA/D8AAPx/AAAcfAAABPgAAAD4AAAAfAAAwH8AAPB/AAD4HwAA/AMAAHwAAAA8AAAAPCAAAHw4AAD8PwAA+D8AAOAfAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAHAAD//wAA//8AAP//AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADgDwAA+D8AAPx/AAB8/AAAPvgAAD7wAAA+8AAAPvAAAD7wAAA+8AAAPvAAAD7wAAA+8AAAPvAAAD7wAAA+8AAAPvAAAD7wAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADgBwAA4A8AAOAPAADwDwAA8B8AAPAfAAD4HgAAeD4AAHw8AAB8PAAAPHwAAD54AAA++AAAHvgAAB/wAAAf8AEAD/ABgA/gAQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAf+AGAH/gBgD/4AYA/+AGAP/wDgD/8A8B/3APAd9wDwHPeB8Bzzgfg844H4POOB+Dhjw/g4Y8P8OEHD/DhBw/wwAcP8MAHHwAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAf8AEAH/gAAD54AAB8fAAAfD4AAPgeAADwHwAA8A8AAOAHAADgBwAA4A8AAPAfAAD4HwAAeD4AAHx8AAA+fAAAHvgAAB/wAQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADABwAAwAcAAMAHAADABwAAwAcAAMAHAADABwAAwAcAAMAPAADgDwAA8B8AAPA/AAD4PgAA+HwAAHx8AAA++AAAPvABAB/wAQAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD+/wAA/v8AAP7/AAB+AAAA/AAAAPgBAADwAQAA4AMAAOAHAADADwAAgB8AAAAfAAAAPwAAAH4AAAD8AAD+/wAA/v8AAP7/AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=","AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADgAQAA4AEAAOABAADgAQAAAAAAAAAAAADgAQAA4AMAAOADAADABwAAgA8AAAAfAAAAHgAAAB4AAAgfAAD4HwAA+A8AAPgHAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA="};
        private Texture2D LetterTexture(char c)
        {
            if(letters.TryGetValue(c,out var existing) && existing!=null) return existing;
            var bytes=Convert.FromBase64String(Glyphs[c>='A' && c<='Z'?c-'A':26]);
            bool Ink(int x,int y) { if(x<0 || y<0 || x>=32 || y>=32) return false; int n=y*32+x; return (bytes[n/8]&(1<<(n%8)))!=0; }
            var tex=new Texture2D(32,32,TextureFormat.RGBA32,false);
            tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
            for(int y=0;y<32;y++) for(int x=0;x<32;x++)
            {
                bool outline=false;
                for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++) if(Ink(x+dx,y+dy)) outline=true;
                tex.SetPixel(x,y,Ink(x,y)?Color.white:(outline?Color.black:Color.clear));
            }
            tex.Apply(false,true); letters[c]=tex; return tex;
        }
        private Texture2D CircleTexture()
        {
            if(circleTexture!=null) return circleTexture;
            var tex=new Texture2D(256,256,TextureFormat.RGBA32,false);
            tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
            for(int y=0;y<256;y++) for(int x=0;x<256;x++)
            {
                float dx=x-127.5f,dy=y-127.5f;
                tex.SetPixel(x,y,dx*dx+dy*dy<=127f*127f?Color.white:Color.clear);
            }
            tex.Apply(false,true); circleTexture=tex; return tex;
        }
        private Texture2D MakeMarkerTexture(bool flag)
        {
            var tex=new Texture2D(32,32,TextureFormat.RGBA32,false);
            tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
            for(int y=0;y<32;y++) for(int x=0;x<32;x++)
            {
                bool ink, edge;
                if(flag)
                {
                    ink=(x>=5 && x<=9 && y>=3 && y<=28) || (x>=9 && x<=26 && y>=16 && y<=28);
                    edge=ink && (x==5 || x==26 || y==3 || y==28 || (x>=10 && y==16));
                }
                else
                {
                    ink=(x>=12 && x<=19 && y>=13 && y<=28) || (y>=4 && y<=16 && Mathf.Abs(x-15.5f)<=y-3);
                    edge=ink && (y==28 || (y>=17 && (x==12 || x==19)) || (y<=16 && Mathf.Abs(x-15.5f)>y-5));
                }
                tex.SetPixel(x,y,ink?(edge?Color.black:Color.white):Color.clear);
            }
            tex.Apply(false,true); return tex;
        }
        private void PlaceMarker(RawImage image, Vector3 world, float left, float bottom, float uw, float vh, float size, float margin, float scale, float markerPixels)
        {
            float x=((world.x-entry.X)/entry.Width-left)/uw;
            float y=((world.z-entry.Z)/entry.Height-bottom)/vh;
            if(mapRotation!=0f)
            {
                float dx=x-0.5f, dy=y-0.5f;
                x=0.5f+dx*mapCos-dy*mapSin;
                y=0.5f+dx*mapSin+dy*mapCos;
            }
            float pixels=Mathf.Clamp(markerPixels*scale,4f,size*0.65f);
            float half=Mathf.Min(0.49f,pixels*0.71f/size);
            bool outside=x<0 || x>1 || y<0 || y>1;
            if(Plugin.Circle.Value)
            {
                var delta=new Vector2(x-0.5f,y-0.5f);
                float radius=Mathf.Max(0,0.5f-half);
                outside=delta.magnitude>radius;
                if(outside && delta.magnitude>0) delta=delta.normalized*radius;
                x=delta.x+0.5f; y=delta.y+0.5f;
            }
            image.rectTransform.anchoredPosition=new Vector2(Mathf.Clamp(x,half,1-half)*size,Mathf.Clamp(y,half,1-half)*size);
            image.rectTransform.sizeDelta=new Vector2(pixels,pixels);
            image.color=new Color(1,1,1,outside?0.65f:1f);
            image.enabled=true;
        }
        private void DrawMarkers(float left,float bottom,float uw,float vh,float size,float margin,float scale)
        {
            PollMarkers();
            hq?.Draw(this,left,bottom,uw,vh,size,scale);
            if(!supplyUnavailable && (Plugin.SupplyEnabled.Value || supplyOverlay!=null)){
                try{
                    supplyOverlay??=new SupplyOverlay();
                    supplyOverlay.DrawSupplies(this,left,bottom,uw,vh,size,margin,scale);
                }catch(Exception e){
                    supplyUnavailable=true;
                    Plugin.Logger.LogWarning("Supply overlay disabled for this session: "+e);
                }
            }

            if(orderFallback==null) orderFallback=MakeMarkerTexture(false);
            int count=Plugin.ShowObjectives.Value?objectivePositions.Count:0;
            while(objectiveImages.Count<count)
            {
                var img=MakeImage("ObjectiveMarker");
                img.rectTransform.pivot=new Vector2(0.5f,0.5f);
                objectiveImages.Add(img);
            }
            for(int i=0;i<objectiveImages.Count;i++)
            {
                var img=objectiveImages[i];
                if(i>=count) { img.enabled=false; continue; }
                img.texture=LetterTexture(objectiveLetters[i]);
                PlaceMarker(img,objectivePositions[i],left,bottom,uw,vh,size,margin,scale,Mathf.Clamp(Plugin.ObjectiveFontSize.Value,8f,64f)*1.6f*Mathf.Clamp(Plugin.ObjectiveMarkerScale.Value,0.5f,3f));
                var tint=objectiveColors[i]; tint.a=img.color.a; img.color=tint;
            }
            if(orderImage==null) { orderImage=MakeImage("SquadOrderMarker"); orderImage.rectTransform.pivot=new Vector2(0.5f,0.5f); }
            orderImage.enabled=Plugin.ShowOrder.Value && hasOrder;
            if(orderImage.enabled)
            {
                orderImage.rectTransform.SetAsLastSibling();
                orderImage.texture=orderFallback; orderImage.uvRect=new Rect(0,0,1,1);
                try
                {
                    if(orderSprite!=null && orderSprite.texture!=null)
                    {
                        var t=orderSprite.texture; var r=orderSprite.textureRect;
                        if(r.width<=0 || r.height<=0)throw new InvalidDataException("Empty order icon");
                        orderImage.texture=t;
                        orderImage.uvRect=new Rect(r.x/t.width,r.y/t.height,r.width/t.width,r.height/t.height);
                    }
                }
                catch(Exception) { orderImage.texture=orderFallback; orderImage.uvRect=new Rect(0,0,1,1); }
                PlaceMarker(orderImage,orderPosition,left,bottom,uw,vh,size,margin,scale,22f*Mathf.Clamp(Plugin.OrderMarkerScale.Value,0.5f,3f));
            }
            DrawCommand(size,scale);
            arrowImage.rectTransform.SetAsLastSibling();
        }

        private string gateStatus="";
        private void Gate(string value)
        {
            if(gateStatus==value) return;
            gateStatus=value;
            Plugin.Logger.LogInfo("Render gate: "+value);
        }
        private float nextHudRetry;
        private UnityEngine.MonoBehaviour dayCycle;
        private float nextClockPoll, currentClockHour = -1f;
        private string clockStatus = "";
        private UnityEngine.Light sunLight;
        private float nextSunPoll, sunHeight = float.NaN, lastReportedSunHeight = float.NaN;
        private string sunStatus = "";
        private float lastReportedClockHour = -1f;
        private void PollSceneSun()
        {
            if(Time.unscaledTime<nextSunPoll) return;
            nextSunPoll=Time.unscaledTime+1f;
            sunHeight=float.NaN;
            try
            {
                // Prefer Unity's explicit sun reference. The photo-mode time slider generally
                // updates the scene lighting even if a separate clock field stays unchanged.
                var configuredSun=RenderSettings.sun;
                if(configuredSun!=null && configuredSun.type==LightType.Directional)
                    sunLight=configuredSun;
                else if(sunLight==null || sunLight.type!=LightType.Directional)
                {
                    sunLight=null;
                    // Only a fallback for maps without RenderSettings.sun.
                    foreach(var candidate in UnityEngine.Object.FindObjectsOfType<UnityEngine.Light>())
                    {
                        if(candidate==null || candidate.type!=LightType.Directional || !candidate.enabled) continue;
                        if(sunLight==null) sunLight=candidate;
                        string candidateName=candidate.gameObject.name??"";
                        if(candidateName.IndexOf("sun",StringComparison.OrdinalIgnoreCase)>=0)
                        { sunLight=candidate; break; }
                    }
                }
                if(sunLight!=null && sunLight.enabled && sunLight.gameObject.activeInHierarchy)
                {
                    // Directional-light forward points along incoming light rays.
                    // Negative forward.y means the sun is above the horizon.
                    sunHeight=-sunLight.transform.forward.y;
                    if(!float.IsFinite(sunHeight)) sunHeight=float.NaN;
                }
                string source=(sunLight!=null ? sunLight.gameObject.name : "none");
                if(float.IsNaN(sunHeight))
                {
                    if(sunStatus!="no-sun")
                    {
                        sunStatus="no-sun";
                        Plugin.Logger.LogWarning("Night map Auto: no active directional sun light; falling back to game clock.");
                    }
                }
                else if(sunStatus!="sun:"+source || float.IsNaN(lastReportedSunHeight) ||
                        Math.Abs(sunHeight-lastReportedSunHeight)>0.08f ||
                        (sunHeight>=0f)!=(lastReportedSunHeight>=0f))
                {
                    sunStatus="sun:"+source;
                    lastReportedSunHeight=sunHeight;
                    Plugin.Logger.LogInfo("Night map Auto: light="+source+
                        "; sunHeight="+sunHeight.ToString("F3",CultureInfo.InvariantCulture)+
                        "; palette="+(sunHeight<=0f?"Night":"Day"));
                }
            }
            catch(Exception e)
            {
                if(sunStatus!="sun-error:"+e.GetBaseException().Message)
                {
                    sunStatus="sun-error:"+e.GetBaseException().Message;
                    Plugin.Logger.LogWarning("Night map Auto sun probe: "+e.GetBaseException().Message);
                }
            }
        }
        private static readonly string[] MinuteNames={"currentDayMinute", "CurrentDayMinute", "clockMinutes", "ClockMinutes", "dayMinute", "DayMinute", "minutesOfDay", "MinutesOfDay"};
        private static readonly string[] HourNames={"hourOfDay", "HourOfDay", "_hourOfDay", "currentHour", "CurrentHour", "timeOfDay", "TimeOfDay", "hour", "Hour"};
        private static bool TryClockMember(object source, string name, out float value)
        {
            value=-1f;
            if(source==null) return false;
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
            try
            {
                var t=source.GetType();
                object obj=null;
                var prop=t.GetProperty(name,flags);
                if(prop!=null && prop.GetIndexParameters().Length==0) obj=prop.GetValue(source);
                else
                {
                    var field=t.GetField(name,flags);
                    if(field!=null) obj=field.GetValue(source);
                }
                if(obj==null || obj is bool) return false;
                value=Convert.ToSingle(obj,CultureInfo.InvariantCulture);
                return float.IsFinite(value);
            }
            catch(Exception) { return false; }
        }
        private void PollGameClock()
        {
            if(Time.unscaledTime<nextClockPoll) return;
            nextClockPoll=Time.unscaledTime+1f;
            currentClockHour=-1f;
            try
            {
                if(dayCycle==null)
                {
                    // The game's Corvostudio.SuperDayNightCycle is a namespace, not a component type.
                    // Resolve its actual MonoBehaviour at runtime to avoid a hard-coded class name.
                    foreach(var component in UnityEngine.Object.FindObjectsOfType<UnityEngine.MonoBehaviour>())
                    {
                        if(component==null) continue;
                        var componentType=component.GetType();
                        string fullName=componentType.FullName??"";
                        if(fullName.StartsWith("Corvostudio.SuperDayNightCycle.",StringComparison.Ordinal) ||
                           fullName.Equals("Corvostudio.SuperDayNightCycle",StringComparison.Ordinal))
                        {
                            dayCycle=component;
                            Plugin.Logger.LogInfo("Night map: cycle component resolved: "+fullName);
                            break;
                        }
                    }
                }
                if(dayCycle==null) return;
                float n;
                foreach(var name in MinuteNames)
                    if(TryClockMember(dayCycle,name,out n) && n>=0f && n<=1440f)
                    { currentClockHour=(n/60f)%24f; break; }
                if(currentClockHour<0f)
                    foreach(var name in HourNames)
                        if(TryClockMember(dayCycle,name,out n) && n>=0f && n<=24f)
                        { currentClockHour=n%24f; break; }
                if(currentClockHour<0f)
                {
                    if(clockStatus!="no-clock")
                    {
                        clockStatus="no-clock";
                        Plugin.Logger.LogWarning("Night map: game cycle found, but its clock field is not exposed. Mode=Night allows preview; Auto stays Day.");
                    }
                }
                else if(clockStatus!="clock-found" || lastReportedClockHour<0f || Math.Abs(lastReportedClockHour-currentClockHour)>0.2f)
                {
                    clockStatus="clock-found";
                    lastReportedClockHour=currentClockHour;
                    Plugin.Logger.LogInfo("Night map: game clock hour="+currentClockHour.ToString("F2",CultureInfo.InvariantCulture));
                }
            }
            catch(Exception e)
            {
                if(clockStatus!="error:"+e.GetBaseException().Message)
                {
                    clockStatus="error:"+e.GetBaseException().Message;
                    Plugin.Logger.LogWarning("Night map clock: "+e.GetBaseException().Message);
                }
            }
        }
        private bool UseNightPalette()
        {
            if(!Plugin.NightModeEnabled.Value) return false;
            string mode=(Plugin.NightModeTest.Value??"Auto").Trim();
            if(mode.Equals("Night",StringComparison.OrdinalIgnoreCase)) return true;
            if(mode.Equals("Day",StringComparison.OrdinalIgnoreCase)) return false;
            // Sun mode follows the actual scene lighting, including photo-mode time changes.
            // Clock mode retains exact user-defined 20:00 / 06:00 boundaries.
            string source=(Plugin.NightAutoSource.Value??"Sun").Trim();
            if(!source.Equals("Clock",StringComparison.OrdinalIgnoreCase))
            {
                PollSceneSun();
                if(float.IsFinite(sunHeight)) return sunHeight<=0f;
            }
            PollGameClock();
            if(currentClockHour<0f) return false; // Fail safely if neither source is available.
            float night=Mathf.Repeat(Plugin.NightStartsHour.Value,24f);
            float day=Mathf.Repeat(Plugin.DayStartsHour.Value,24f);
            if(Mathf.Approximately(night,day)) return false;
            return night>day ? currentClockHour>=night || currentClockHour<day : currentClockHour>=night && currentClockHour<day;
        }
        private bool loggedPosition;
        private static readonly BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private void Awake()
        {
            try { var f=new FileInfo(Plugin.Settings.ConfigFilePath); if(f.Exists) { configStamp=f.LastWriteTimeUtc.Ticks; configLength=f.Length; } } catch(Exception) { }
            root = Path.Combine(Paths.BepInExRootPath, "cache", "ER2ImmersiveHUD", "maps");
            Plugin.Logger.LogInfo("Runner Awake; cache="+root);
        }
        private void EnsureArrow()
        {
            if (arrow != null) return;
            var tex = new Texture2D(32,32,TextureFormat.RGBA32,false);
            try
            {
                tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
                for (int y=0;y<32;y++)
                    for(int x=0;x<32;x++)
                    {
                        float half = (31-y)*0.43f;
                        bool inside = y>=3 && Mathf.Abs(x-15.5f)<=half && (y>=10 || Mathf.Abs(x-15.5f)> (10-y)*0.65f);
                        bool edge = inside && (Mathf.Abs(x-15.5f)>half-1.6f || y<5);
                        tex.SetPixel(x,y,inside ? (edge ? Color.black : Color.white) : Color.clear);
                    }
                tex.Apply(false,true);
                arrow=tex;
                Plugin.Logger.LogInfo("Arrow texture created");
            }
            catch
            {
                UnityEngine.Object.Destroy(tex);
                throw;
            }
        }
        private void Report(string value)
        {
            if (status == value) return;
            status = value;
            Plugin.Logger.LogInfo(value);
        }
        private void ResolveApi()
        {
            if (mapName != null) return;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (a.GetName().Name != "ER2ImmersiveHUD") continue;
                var t = a.GetType("ImmersiveHUD.TacticalMap.Game");
                if(t == null) continue;
                mapName = t.GetMethod("MapName", StaticFlags, null, Type.EmptyTypes, null);
                playerPos = t.GetMethod("PlayerPos", StaticFlags, null, Type.EmptyTypes, null);
                if (mapName != null) Plugin.Logger.LogInfo("Resolved ImmersiveHUD Game.MapName; PlayerPos=" + (playerPos != null));
                break;
            }
        }
        // Resolve names from Easy Red 2 itself. ImmersiveHUD is optional, never required.
        // Match candidates against the existing cache metadata rather than guessing filenames.
        private static void AddName(List<string> names, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            if (Clean(value).Length == 0) return;
            foreach (var existing in names)
                if (Clean(existing) == Clean(value)) return;
            names.Add(value);
        }
        private static void AddNamedStringMembers(List<string> names, object obj, bool includeName = false)
        {
            if (obj == null) return;
            try
            {
                var t = obj.GetType();
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                foreach (var prop in t.GetProperties(flags))
                {
                    if (prop.PropertyType != typeof(string) || prop.GetIndexParameters().Length != 0) continue;
                    string n = prop.Name.ToLowerInvariant();
                    if (!(n.Contains("map") || n.Contains("scene") || n.Contains("level") || (includeName && n == "name"))) continue;
                    try { AddName(names, prop.GetValue(obj) as string); } catch (Exception) { }
                }
                foreach (var method in t.GetMethods(flags))
                {
                    if (method.ReturnType != typeof(string) || method.GetParameters().Length != 0) continue;
                    string n = method.Name.ToLowerInvariant();
                    if (!(n.Contains("map") || n.Contains("scene") || n.Contains("level"))) continue;
                    try { AddName(names, method.Invoke(obj, null) as string); } catch (Exception) { }
                }
                foreach (var field in t.GetFields(flags))
                {
                    if (field.FieldType != typeof(string)) continue;
                    string n = field.Name.ToLowerInvariant();
                    if (!(n.Contains("map") || n.Contains("scene") || n.Contains("level") || (includeName && n == "name"))) continue;
                    try { AddName(names, field.GetValue(obj) as string); } catch (Exception) { }
                }
            }
            catch (Exception) { }
        }
        [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
        private List<string> NativeMapNames()
        {
            var names = new List<string>();
            try { AddNamedStringMembers(names, BattleManager.GetCurrentBattleData(), true); }
            catch (Exception) { }
            try { AddNamedStringMembers(names, BattleManager.instance); }
            catch (Exception) { }
            try { AddName(names, UnityEngine.SceneManagement.SceneManager.GetActiveScene().name); }
            catch (Exception) { }
            return names;
        }
        private static bool CacheMatches(CacheEntry m, string name)
        {
            string key = Clean(name);
            return key.Length > 0 && (Clean(m.Map) == key || Clean(m.Key) == key);
        }
        [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
        private string ResolveMapNameFromCache(List<CacheEntry> caches, out CacheEntry selected)
        {
            selected = null;
            var names = NativeMapNames();
            // The HUD name only serves as a compatibility fallback when it is present.
            // No reference or dependency on ImmersiveHUD is needed for normal use.
            try
            {
                ResolveApi();
                AddName(names, mapName?.Invoke(null, null) as string);
            }
            catch (Exception e) { Report("Optional HUD map lookup: " + e.GetBaseException().Message); }
            foreach (string name in names)
            {
                CacheEntry match = null;
                int count = 0;
                foreach (var candidate in caches)
                {
                    if (!CacheMatches(candidate, name)) continue;
                    match = candidate;
                    count++;
                }
                if (count != 1) continue;
                selected = match;
                return name;
            }
            Report("No matching cache; map candidates: " + string.Join(", ", names));
            return null;
        }
        private static string Clean(string name)
        {
            if(string.IsNullOrWhiteSpace(name)) return "";
            name = System.Text.RegularExpressions.Regex.Replace(name, "<[^>]*>", "");
            var result = new System.Text.StringBuilder();
            foreach(char c in name) if(char.IsLetterOrDigit(c)) result.Append(char.ToLowerInvariant(c));
            return result.ToString();
        }
        private void ClearMap()
        {
            ResetMarkers();
            groundGrade.Clear();contourGrade.Clear();detailGrade.Clear();
            if(picture != null) UnityEngine.Object.Destroy(picture);
            if(features != null) UnityEngine.Object.Destroy(features);
            if(topo != null) UnityEngine.Object.Destroy(topo);
            features = null; topo = null;
            picture = null; entry = null; currentKey = ""; loggedPosition = false; drawLogged = false;
        }
        private string mapRevision="",featureRevision="",topoRevision="",layerReport="";
        [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
        private void RefreshLayer(string path,string label,ref string revision,ref Texture2D texture,GradedLayer grade)
        {
            string stamp=LayerRevision.Stamp(path);
            if(stamp=="" || (texture!=null && revision==stamp))return;
            var fresh=LoadLayer(path,label);
            if(fresh==null)return;
            if(stamp!=LayerRevision.Stamp(path)){UnityEngine.Object.Destroy(fresh);return;}
            grade.Clear();
            if(texture!=null)UnityEngine.Object.Destroy(texture);
            texture=fresh;revision=stamp;
        }
        private void PollMap()
        {
            if(!Directory.Exists(root)) { ClearMap(); Report("Cache directory missing: "+root); return; }
            var caches = new List<CacheEntry>();
            foreach(var file in Directory.EnumerateFiles(root,"*.txt"))
            {
                try { caches.Add(CacheEntry.Read(file)); }
                catch(Exception) { /* incomplete cache may be retried on next poll */ }
            }
            CacheEntry match;
            string name = ResolveMapNameFromCache(caches, out match);
            if(match == null)
            {
                ClearMap();
                return;
            }
            match.TopoBase=TerrainProfiles.TopoOnly(match.Picture,match.Topo);
            if(match.TopoBase){match.Picture=match.Topo;match.Topo=null;}
            string key = Clean(match.Key);
            string revision=LayerRevision.Stamp(match.Picture);
            if(picture!=null && currentKey==key && revision=="")return;
            string featuresStamp=LayerRevision.Stamp(match.Features),topoStamp=LayerRevision.Stamp(match.Topo);
            bool same=picture!=null && currentKey==key;
            if(same && mapRevision==revision && entry.X==match.X && entry.Z==match.Z && entry.Width==match.Width && entry.Height==match.Height){
                RefreshLayer(match.Features,"Features",ref featureRevision,ref features,detailGrade);
                RefreshLayer(match.Topo,"Topo",ref topoRevision,ref topo,contourGrade);
                return;
            }
            if(!same)ClearMap();
            if(match.Picture==null || !File.Exists(match.Picture)) { Report("Waiting for map cache: "+name); return; }
            Texture2D tex=null;
            try
            {
                tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
                var bytes=File.ReadAllBytes(match.Picture);
                if(!ImageConversion.LoadImage(tex, new Il2CppStructArray<byte>(bytes), false))
                    throw new InvalidDataException("PNG decode failed");
                tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
                tex.wrapMode=TextureWrapMode.Clamp;
                tex.filterMode=FilterMode.Bilinear;
                if(revision!=LayerRevision.Stamp(match.Picture)){UnityEngine.Object.Destroy(tex);return;}
                if(same)ClearMap();
                picture=tex; entry=match; currentKey=key; mapRevision=revision;
                featureRevision=featuresStamp;topoRevision=topoStamp;
                layerReport="";
                features=LoadLayer(match.Features, "Features");
                topo=LoadLayer(match.Topo, "Topo");
                Plugin.Logger.LogInfo($"Map sources: {match.Key} base={mapRevision} topo={topoRevision} features={featureRevision}");
                Report($"Map loaded: {name} -> {match.Key}; {tex.width}x{tex.height}; bounds={match.X},{match.Z}/{match.Width},{match.Height}");
            }
            catch(Exception e)
            {
                if(tex!=null) UnityEngine.Object.Destroy(tex);
                Report("Cache load failed: "+e.Message);
            }
        }
        private Texture2D LoadLayer(string path, string label)
        {
            if(string.IsNullOrEmpty(path) || !File.Exists(path)) { Plugin.Logger.LogInfo(label+" layer unavailable"); return null; }
            Texture2D tex=null;
            try
            {
                tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
                if(!ImageConversion.LoadImage(tex,new Il2CppStructArray<byte>(File.ReadAllBytes(path)),false))
                    throw new InvalidDataException("PNG decode failed");
                tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
                tex.wrapMode=TextureWrapMode.Clamp;
                tex.filterMode=FilterMode.Bilinear;
                Plugin.Logger.LogInfo($"{label} layer loaded: {tex.width}x{tex.height}");
                return tex;
            }
            catch(Exception e)
            {
                if(tex!=null) UnityEngine.Object.Destroy(tex);
                Plugin.Logger.LogWarning(label+" layer: "+e.Message);
                return null;
            }
        }
        private void DrawLayer(RawImage image, Texture2D texture, Rect uv, float size, float margin, float opacity)
        {
            image.enabled=texture!=null && opacity>0f;
            if(!image.enabled) { image.texture=null; return; }
            if(image.texture!=texture) image.texture=texture;
            image.color=new Color(1,1,1,Mathf.Clamp01(opacity));
            image.rectTransform.anchoredPosition=new Vector2(margin,margin);
            image.rectTransform.sizeDelta=new Vector2(size,size);
            image.uvRect=uv;
        }
        private void LayoutMapLayer(RawImage image,float viewportSize,float layerSize)
        {
            var rt=image.rectTransform;
            rt.pivot=new Vector2(0.5f,0.5f);
            rt.anchoredPosition=new Vector2(viewportSize/2f,viewportSize/2f);
            rt.sizeDelta=new Vector2(layerSize,layerSize);
            rt.localRotation=Quaternion.Euler(0,0,mapRotation);
        }
        private void UpdateData()
        {
            visible=false;
            if(!Plugin.Enabled.Value) return;
            try
            {
                float now=Time.unscaledTime;
                if(controller==null && now>=nextController)
                {
                    nextController=now+1f;
                    controller=UnityEngine.Object.FindObjectOfType<PlayerController>();
                }
                if(controller==null || !controller.IsControllingPlayer())
                {
                    if(picture!=null) ClearMap();
                    Report("Waiting for controlled player");
                    return;
                }
                if(now>=nextPoll)
                {
                    nextPoll=now+1f;
                    PollMap();
                }
                if(picture==null || entry==null) return;
                var soldier=controller.GetControlledCharacter();
                if(soldier==null) return;
                var vehicle=controller.ControlledVehicle;
                position=vehicle!=null ? vehicle.transform.position : soldier.transform.position;
                var camera=Camera.main;
                heading=camera!=null ? camera.transform.eulerAngles.y : soldier.transform.eulerAngles.y;
                visible=float.IsFinite(position.x) && float.IsFinite(position.z);
                if(visible && !loggedPosition)
                {
                    loggedPosition=true;
                    Plugin.Logger.LogInfo($"Live player: map={entry.Map}; x={position.x:F1}; z={position.z:F1}; heading={heading:F1}");
                }
            }
            catch(Exception e) { Report("Runtime unavailable: "+e.GetBaseException().Message); }
        }
        private RawImage MakeImage(string name, Transform parent=null)
        {
            var types = new Il2CppReferenceArray<Il2CppSystem.Type>(1);
            types[0] = Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>();
            var go = new GameObject(name, types);
            var image = go.AddComponent<RawImage>();
            image.rectTransform.SetParent(parent!=null ? parent : (clipImage!=null ? clipImage.transform : hud.transform), false);
            image.rectTransform.anchorMin = Vector2.zero;
            image.rectTransform.anchorMax = Vector2.zero;
            image.rectTransform.pivot = Vector2.zero;
            image.raycastTarget = false;
            image.color = Color.white;
            image.enabled = true;
            return image;
        }
        // This is a sibling of the clipped map, so outside ticks cannot be cut off by its mask.
        private RawImage compassRoot, headingBadge;
        private readonly RawImage[] compassTicks=new RawImage[24], compassCardinals=new RawImage[4], headingChars=new RawImage[4];
        private readonly Texture2D[] compassDigits=new Texture2D[11];
        private Texture2D compassTickTexture;
        private const string CompassLetters="NESW";
        private static readonly Color NorthColor=new Color(1f,0.82f,0.38f,1f);
        private static readonly string[] DigitPixels={
            "01110/11011/11011/11011/11011/11011/01110",
            "01100/11100/01100/01100/01100/01100/11110",
            "01110/11011/00011/00110/01100/11000/11111",
            "11110/00011/00011/01110/00011/00011/11110",
            "00110/01110/11010/11010/11111/00010/00010",
            "11111/11000/11000/11110/00011/11011/01110",
            "00110/01100/11000/11110/11011/11011/01110",
            "11111/00011/00110/00110/01100/01100/01100",
            "01110/11011/11011/01110/11011/11011/01110",
            "01110/11011/11011/01111/00011/00110/01100",
            "01100/10010/10010/01100/00000/00000/00000"
        };
        private int lastCompassDegrees=-1;
        private float lastCompassSize=-1f, lastCompassScale=-1f, lastCompassRotation;
        private bool lastCompassCircle;
        private string compassError="";
        private void ResetCompassUi()
        {
            compassRoot=null; headingBadge=null;
            Array.Clear(compassTicks,0,compassTicks.Length);
            Array.Clear(compassCardinals,0,compassCardinals.Length);
            Array.Clear(headingChars,0,headingChars.Length);
            lastCompassDegrees=-1; lastCompassSize=-1f;
        }
        private Texture2D CompassDigit(int index)
        {
            if(compassDigits[index]!=null) return compassDigits[index];
            var tex=new Texture2D(7,9,TextureFormat.RGBA32,false);
            tex.hideFlags=HideFlags.DontUnloadUnusedAsset;
            tex.filterMode=FilterMode.Point;
            tex.wrapMode=TextureWrapMode.Clamp;
            string[] rows=DigitPixels[index].Split('/');
            for(int y=0;y<9;y++) for(int x=0;x<7;x++)
            {
                bool ink=x>=1 && x<=5 && y>=1 && y<=7 && rows[7-y][x-1]=='1';
                tex.SetPixel(x,y,ink?Color.white:Color.clear);
            }
            tex.Apply(false,true);
            return compassDigits[index]=tex;
        }
        private RawImage CompassImage(string name)
        {
            var image=MakeImage(name,compassRoot.transform);
            image.rectTransform.pivot=new Vector2(0.5f,0.5f);
            return image;
        }
        private void EnsureCompassUi()
        {
            if(compassRoot==null)
            {
                compassRoot=MakeImage("CompassRoot",hud.transform);
                // Only its children draw. This root supplies a shared coordinate origin.
                compassRoot.enabled=false;
                compassRoot.rectTransform.sizeDelta=Vector2.zero;
            }
            if(compassTickTexture==null)
            {
                compassTickTexture=new Texture2D(4,8,TextureFormat.RGBA32,false);
                compassTickTexture.hideFlags=HideFlags.DontUnloadUnusedAsset;
                compassTickTexture.filterMode=FilterMode.Point;
                compassTickTexture.wrapMode=TextureWrapMode.Clamp;
                for(int y=0;y<8;y++) for(int x=0;x<4;x++)
                    compassTickTexture.SetPixel(x,y,(x==1 || x==2) && y>0 && y<7 ? Color.white : Color.black);
                compassTickTexture.Apply(false,true);
            }
            for(int i=0;i<compassTicks.Length;i++) if(compassTicks[i]==null)
            {
                var img=CompassImage("BearingTick"+i);
                img.texture=compassTickTexture;
                img.color=i==0?NorthColor:new Color(1f,1f,1f,i%2==0?0.93f:0.68f);
                compassTicks[i]=img;
            }
            for(int i=0;i<compassCardinals.Length;i++) if(compassCardinals[i]==null)
            {
                var img=CompassImage("Cardinal"+CompassLetters[i]);
                img.texture=LetterTexture(CompassLetters[i]);
                img.color=i==0?NorthColor:Color.white;
                compassCardinals[i]=img;
            }
            if(headingBadge==null)
            {
                headingBadge=CompassImage("HeadingBackdrop");
                headingBadge.texture=Texture2D.whiteTexture;
                headingBadge.color=new Color(0.04f,0.04f,0.04f,0.88f);
            }
            for(int i=0;i<headingChars.Length;i++) if(headingChars[i]==null)
                headingChars[i]=CompassImage("HeadingCharacter"+i);
        }
        private void DrawCompass(float mx,float my,float size,float scale,bool circle,bool ring,bool degrees)
        {
            if(!ring && !degrees)
            {
                if(compassRoot!=null && compassRoot.gameObject.activeSelf) compassRoot.gameObject.SetActive(false);
                return;
            }
            EnsureCompassUi();
            if(!compassRoot.gameObject.activeSelf) compassRoot.gameObject.SetActive(true);
            float half=size*0.5f;
            compassRoot.rectTransform.anchoredPosition=new Vector2(mx+half,my+half);
            bool recalc=size!=lastCompassSize || scale!=lastCompassScale || circle!=lastCompassCircle || mapRotation!=lastCompassRotation;
            if(recalc)
            {
                for(int i=0;i<compassTicks.Length;i++)
                {
                    float bearing=i*15f;
                    var (x,y)=CompassMath.Direction(bearing,mapRotation);
                    float radius=CompassMath.EdgeDistance(half,circle,x,y)+(i%2==0?5.5f:4.5f)*scale;
                    var rt=compassTicks[i].rectTransform;
                    rt.anchoredPosition=new Vector2(x*radius,y*radius);
                    rt.sizeDelta=new Vector2((i==0?4f:3f)*scale,(i%2==0?9f:6f)*scale);
                    rt.localRotation=Quaternion.Euler(0,0,mapRotation-bearing);
                }
                for(int i=0;i<compassCardinals.Length;i++)
                {
                    var (x,y)=CompassMath.Direction(i*90f,mapRotation);
                    float radius=CompassMath.EdgeDistance(half,circle,x,y)+15f*scale;
                    var rt=compassCardinals[i].rectTransform;
                    rt.anchoredPosition=new Vector2(x*radius,y*radius);
                    rt.sizeDelta=new Vector2(25f*scale,25f*scale);
                }
                lastCompassSize=size; lastCompassScale=scale; lastCompassCircle=circle; lastCompassRotation=mapRotation;
            }
            foreach(var img in compassTicks) if(img.enabled!=ring) img.enabled=ring;
            foreach(var img in compassCardinals) if(img.enabled!=ring) img.enabled=ring;
            if(headingBadge.enabled!=degrees) headingBadge.enabled=degrees;
            int value=CompassMath.WholeDegrees(heading);
            float yBadge=half+(ring?34.5f:11.5f)*scale;
            if(degrees)
            {
                headingBadge.rectTransform.anchoredPosition=new Vector2(0f,yBadge);
                headingBadge.rectTransform.sizeDelta=new Vector2(49f*scale,20f*scale);
            }
            for(int i=0;i<headingChars.Length;i++)
            {
                var img=headingChars[i];
                if(img.enabled!=degrees) img.enabled=degrees;
                if(!degrees) continue;
                img.rectTransform.anchoredPosition=new Vector2((i-1.5f)*10.5f*scale,yBadge);
                img.rectTransform.sizeDelta=new Vector2(13f*scale,17f*scale);
                if(lastCompassDegrees!=value || img.texture==null)
                {
                    int digit=i==3?10:i==0?value/100:i==1?(value/10)%10:value%10;
                    img.texture=CompassDigit(digit);
                }
            }
            if(degrees) lastCompassDegrees=value;
            compassError="";
        }
        private void EnsureHud()
        {
            if (hud != null && mapImage != null && arrowImage != null && borderImage != null && featureImage != null && topoImage != null && clipImage!=null && clipMask!=null) return;
            Plugin.Logger.LogInfo("Creating independent overlay Canvas");
            if (hud != null) { hud.SetActive(false); UnityEngine.Object.Destroy(hud); }
            hq?.ResetHud(); supplyOverlay?.ResetHud(); objectiveImages.Clear(); orderImage=null; orderBar=null; orderLetters.Clear(); clipImage=null; clipMask=null;
            ResetCompassUi();
            var types = new Il2CppReferenceArray<Il2CppSystem.Type>(1);
            types[0] = Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>();
            hud = new GameObject("ER2_ReduxMinimap_Canvas", types);
            UnityEngine.Object.DontDestroyOnLoad(hud);
            var canvas = hud.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            canvas.targetDisplay = 0;
            canvas.enabled = true;
            borderImage = MakeImage("Border",hud.transform);
            borderImage.texture = Texture2D.whiteTexture;
            borderImage.color = Color.black;
            clipImage=MakeImage("MapClip");
            clipImage.texture=CircleTexture();
            clipMask=clipImage.gameObject.AddComponent<Mask>();
            clipMask.showMaskGraphic=false;
            mapImage = MakeImage("VanillaMap");
            topoImage = MakeImage("TopoLayer");
            featureImage = MakeImage("FeaturesLayer");
            arrowImage = MakeImage("PlayerArrow");
            arrowImage.texture = null;
            arrowImage.rectTransform.pivot = new Vector2(0.5f,0.5f);
            Plugin.Logger.LogInfo("Overlay Canvas created; sortingOrder=30000");
        }
        private void Update()
        {
            CheckConfig();
            if (HideForMenu()) return;
            UpdateData();
            try
            {
                if (!visible || picture == null || entry == null)
                {
                    Gate($"blocked; visible={visible}; picture={picture!=null}; entry={entry!=null}; arrow={arrow!=null}");
                    if (hud != null && hud.activeSelf) hud.SetActive(false);
                    return;
                }
                if (Time.unscaledTime < nextHudRetry) return;
                Gate("ready");
                EnsureHud();
                if (!hud.activeSelf) hud.SetActive(true);
                float scale = Plugin.ResolutionScaling.Value ? Screen.height / 1080f : 1f;
                float size = Mathf.Clamp(Plugin.Size.Value,80,600)*scale;
                float margin = Mathf.Clamp(Plugin.Margin.Value,0,200)*scale;
                float range = Mathf.Clamp(Plugin.Range.Value,20f,Mathf.Min(entry.Width,entry.Height));
                float uw=range/entry.Width, vh=range/entry.Height;
                float u=(position.x-entry.X)/entry.Width;
                float v=(position.z-entry.Z)/entry.Height;
                float left=Mathf.Clamp(u-uw/2,0,1-uw);
                float bottom=Mathf.Clamp(v-vh/2,0,1-vh);
                bool rotating=Plugin.RotateWithPlayer.Value;
                bool circle=Plugin.Circle.Value;
                bool showCompass=Plugin.ShowCompass.Value;
                bool showDegrees=Plugin.ShowHeadingDegrees.Value && float.IsFinite(heading);
                mapRotation=rotating && float.IsFinite(heading)?heading:0f;
                float radians=mapRotation*Mathf.Deg2Rad;
                mapSin=Mathf.Sin(radians); mapCos=Mathf.Cos(radians);
                if(rotating) { left=u-uw/2; bottom=v-vh/2; }
                float mx=Mathf.Clamp(margin+Plugin.OffsetX.Value*scale,0,Mathf.Max(0,Screen.width-size));
                float my=Mathf.Clamp(margin+Plugin.OffsetY.Value*scale,0,Mathf.Max(0,Screen.height-size));
                // Keep the outside labels on screen if the user moved the map to an edge.
                if(showCompass || showDegrees)
                {
                    float sidePad=(showCompass?24f:0f)*scale;
                    float topPad=(showDegrees?(showCompass?46f:22f):24f)*scale;
                    float xMax=Screen.width-size-sidePad;
                    float yMax=Screen.height-size-topPad;
                    if(xMax>=sidePad) mx=Mathf.Clamp(mx,sidePad,xMax);
                    if(yMax>=sidePad) my=Mathf.Clamp(my,sidePad,yMax);
                }
                var shape=circle?CircleTexture():Texture2D.whiteTexture;
                clipImage.texture=shape;
                clipImage.rectTransform.anchoredPosition=new Vector2(mx,my);
                clipImage.rectTransform.sizeDelta=new Vector2(size,size);
                float configuredBorder=Plugin.BorderWidth.Value;
                float border=(float.IsFinite(configuredBorder)?Mathf.Clamp(configuredBorder,0f,8f):4f)*scale;
                borderImage.enabled=border>0f;
                borderImage.rectTransform.anchoredPosition = new Vector2(mx-border,my-border);
                borderImage.rectTransform.sizeDelta = new Vector2(size+2f*border,size+2f*border);
                // Keep the mask and markers stationary; rotate only the sampled map layers.
                // A square viewport needs diagonal coverage when its contents rotate.
                float overscan=rotating && !Plugin.Circle.Value?1.414214f:1f;
                float layerSize=size*overscan;
                var uv=new Rect(left-uw*(overscan-1f)/2f,bottom-vh*(overscan-1f)/2f,uw*overscan,vh*overscan);
                bool nightMap=UseNightPalette();
                float opacity=Palette.Bound(nightMap?Plugin.NightOpacity.Value:Plugin.DayOpacity.Value,0,1);
                float contrast=Palette.Bound(nightMap?Plugin.NightContrast.Value:Plugin.DayContrast.Value,0,2);
                float saturation=Palette.Bound(nightMap?Plugin.NightSaturation.Value:Plugin.DaySaturation.Value,0,2);
                float mb=Palette.Bound(nightMap?Plugin.NightMapBrightness.Value:Plugin.DayMapBrightness.Value,.25f,2,nightMap?.55f:1f);
                float fb=Palette.Bound(nightMap?Plugin.NightFeatureBrightness.Value:Plugin.DayFeatureBrightness.Value,.25f,2,nightMap?.70f:1f);
                borderImage.texture=opacity<1 && border>0?Outline(circle,size,border):shape;
                var baseGrade=new Palette(contrast,saturation,Math.Max(1,mb));
                var layerGrade=new Palette(contrast,saturation,Math.Max(1,fb));
                bool busy=false;
                float now=Time.unscaledTime;
                float mapBrightness=Math.Min(1,mb),featureBrightness=Math.Min(1,fb);
                mapImage.texture=groundGrade.Resolve(picture,baseGrade,now,ref busy);
                mapImage.uvRect=uv;
                bool automaticTerrain=Plugin.AutoTerrain.Value;
                var tint=TerrainProfiles.Tint(currentKey,automaticTerrain);
                var terrainColor=new Color(mapBrightness*tint.R,mapBrightness*tint.G,mapBrightness*tint.B,opacity);
                mapImage.color=terrainColor;
                float mix=TerrainProfiles.Blend(currentKey,automaticTerrain,Plugin.TopoOpacity.Value,topo!=null);
                float ta=mix*opacity,fa=Palette.Bound(Plugin.FeatureOpacity.Value,0,1,1f)*opacity;
                DrawLayer(topoImage,ta>0?contourGrade.Resolve(topo,baseGrade,now,ref busy):null,uv,layerSize,0,ta);
                if(topoImage.enabled){terrainColor.a=ta;topoImage.color=terrainColor;}
                DrawLayer(featureImage,fa>0?detailGrade.Resolve(features,layerGrade,now,ref busy):null,uv,layerSize,0,fa);
                if(featureImage.enabled)featureImage.color=new Color(featureBrightness,featureBrightness,featureBrightness,fa);
                if(now>=nextLayerCheck){
                    nextLayerCheck=now+1;
                    string msg=$"Night={nightMap} map={opacity:F2} brightness={mb:F2} terrain={ta:F2}/{topoImage.enabled} features={fa:F2}/{featureImage.enabled} key={currentKey} topoBase={entry.TopoBase} autoTerrain={automaticTerrain} blend={mix:F2} topoLoaded={topo!=null} objectsLoaded={features!=null} manual={Plugin.TopoOpacity.Value:F2} tint={tint.R:F2}/{tint.G:F2}/{tint.B:F2}";
                    if(layerReport!=msg){layerReport=msg;Plugin.Logger.LogInfo("Layer state: "+msg);}
                }
                LayoutMapLayer(mapImage,size,layerSize);
                LayoutMapLayer(topoImage,size,layerSize);
                LayoutMapLayer(featureImage,size,layerSize);
                float px=Mathf.Clamp01((u-left)/uw)*size;
                float py=Mathf.Clamp01((v-bottom)/vh)*size;
                // The map is independent of arrow generation.
                try
                {
                    EnsureArrow();
                    if(arrowImage.texture != arrow) arrowImage.texture=arrow;
                    arrowImage.enabled=true;
                }
                catch(Exception e)
                {
                    arrowImage.enabled=false;
                    Gate("arrow failed: "+e.GetBaseException().Message);
                    nextHudRetry=Time.unscaledTime+2f;
                }
                if(Plugin.Circle.Value)
                {
                    var delta=new Vector2(px-size/2,py-size/2);
                    float radius=Mathf.Max(0,size/2-16*scale);
                    if(delta.magnitude>radius) { delta=delta.normalized*radius; px=size/2+delta.x; py=size/2+delta.y; }
                }
                arrowImage.rectTransform.anchoredPosition = new Vector2(px,py);
                arrowImage.rectTransform.sizeDelta = new Vector2(22*scale,22*scale);
                arrowImage.rectTransform.localRotation = Quaternion.Euler(0,0,rotating?0f:-heading);
                try { DrawMarkers(left,bottom,uw,vh,size,margin,scale); }
                catch(Exception e) { if(markerError!=e.GetBaseException().Message) { markerError=e.GetBaseException().Message; Plugin.Logger.LogWarning("Marker draw: "+markerError); } }
                try { DrawCompass(mx,my,size,scale,circle,showCompass,showDegrees); }
                catch(Exception e)
                {
                    if(compassRoot!=null) compassRoot.gameObject.SetActive(false);
                    string message=e.GetBaseException().Message;
                    if(compassError!=message) { compassError=message; Plugin.Logger.LogWarning("Compass draw: "+message); }
                }
                if (!drawLogged)
                {
                    drawLogged=true;
                    Plugin.Logger.LogInfo($"Canvas draw: screen={Screen.width}x{Screen.height}; size={size}; margin={margin}; active={hud.activeInHierarchy}; texture={picture.width}x{picture.height}");
                }
            }
            catch(Exception e) { nextHudRetry=Time.unscaledTime+2f; Report("Canvas draw failed: "+e.GetBaseException()); }
        }
        private void OnDestroy()
        {
            if(hud!=null) UnityEngine.Object.Destroy(hud);
            ClearMap();
            if(arrow!=null) UnityEngine.Object.Destroy(arrow);
            if(ring!=null) UnityEngine.Object.Destroy(ring);
            if(circleTexture!=null) UnityEngine.Object.Destroy(circleTexture);
            if(compassTickTexture!=null) UnityEngine.Object.Destroy(compassTickTexture);
            foreach(var tex in compassDigits) if(tex!=null) UnityEngine.Object.Destroy(tex);
            foreach(var tex in letters.Values) if(tex!=null) UnityEngine.Object.Destroy(tex);
            supplyOverlay?.Dispose();
            if(orderFallback!=null) UnityEngine.Object.Destroy(orderFallback);
        }
    }
    internal sealed class CacheEntry
    {
        public string Key, Map, Picture, Features, Topo;
        public bool TopoBase;
        public float X, Z, Width, Height;
        public static CacheEntry Read(string file)
        {
            var d = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in File.ReadLines(file))
            {
                int i = line.IndexOf('=');
                if (i > 0 && !line.TrimStart().StartsWith("#"))
                    d[line.Substring(0,i).Trim()] = line.Substring(i+1).Trim();
            }
            float Num(string key) => float.Parse(d[key], CultureInfo.InvariantCulture);
            if (d["format"] != "1") throw new InvalidDataException("Unsupported format");
            var m = new CacheEntry { Key=d["key"], Map=d["map"], X=Num("originX"), Z=Num("originZ"), Width=Num("sizeX"), Height=Num("sizeZ") };
            if (!float.IsFinite(m.X) || !float.IsFinite(m.Z) || !float.IsFinite(m.Width) || !float.IsFinite(m.Height) || m.Width <= 0 || m.Height <= 0)
                throw new InvalidDataException("Invalid map bounds");
            if (d.TryGetValue("vanilla", out var p) && !string.IsNullOrWhiteSpace(p) && Path.GetFileName(p)==p && p.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                m.Picture=Path.Combine(Path.GetDirectoryName(file),p);
            string LayerPath(string key)
            {
                if(d.TryGetValue(key,out var value) && !string.IsNullOrWhiteSpace(value) && Path.GetFileName(value)==value && value.EndsWith(".png",StringComparison.OrdinalIgnoreCase))
                    return Path.Combine(Path.GetDirectoryName(file),value);
                return null;
            }
            m.Features=LayerPath("features");
            m.Topo=LayerPath("topo");
            return m;
        }
    }
}

using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Attributes;
using U=UnityEngine.Object;

namespace Redux.Settings;
[BepInPlugin("er2.reduxconfigurator","Redux Control Center",Plugin.Release)]
public sealed class Plugin:BasePlugin
{
    internal const string Release="0.8.0";
    internal const string Badge="v"+Release;
    internal static ConfigEntry<KeyCode> Key;
    internal static ConfigEntry<string> Layout;
    internal static Setting LayoutRow,ToggleRow;
    internal static ConfigEntry<int> Keep;
    internal static Setting KeepRow;
    internal static ManualLogSource Logger;
    internal static string Manifest;
    public override void Load(){
        Key=Config.Bind("Window","Hotkey",KeyCode.F11,"Toggle the in-game settings panel.");
        if(Key.Value==KeyCode.None)Key.Value=KeyCode.F11;
        Layout=Config.Bind("Window","KeyboardLayout","QWERTZ",new ConfigDescription("Physical keyboard display used on opening Hotkeys.",new AcceptableValueList<string>("QWERTZ","QWERTY")));
        Keep=Config.Bind("Backups","KeepLatest",BackupCleanup.DefaultKeep,new ConfigDescription("Backups retained per configuration during manual cleanup. No automatic cleanup.",new AcceptableValueList<int>(BackupCleanup.Retention)));
        KeepRow=Extras.Bind(Config,Keep.Definition);KeepRow.Unknown=false;
        LayoutRow=Extras.Bind(Config,Layout.Definition);LayoutRow.Unknown=false;
        ToggleRow=Extras.Bind(Config,Key.Definition);ToggleRow.Unknown=false;
        Logger=Log;
        var location=Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
        Manifest=Path.Combine(string.IsNullOrEmpty(location)?Path.Combine(Paths.PluginPath,"ER2_ReduxModConfigurator"):location,"ReduxManifest.txt");
        KeyboardGuard.Install();
        SliderLimits.Install();
        AddComponent<Window>();
        Logger.LogInfo("Redux Control Center ready. Hotkey "+Key.Value);
    }
}
public sealed partial class Window:MonoBehaviour
{
    public Window(IntPtr ptr):base(ptr){}
    readonly ModFilter filter=new();
    List<Group> groups { [HideFromIl2Cpp] get=>filter.Visible; }
    bool picking;
    readonly Saver writer=new(Path.Combine(Paths.ConfigPath,"ReduxBackups"));
    GameObject blocker;
    int index,page;
    bool opened,wasVisible,requestedPause,fromMenu;
    CursorLockMode oldLock;
    string status="";
    Dictionary<string,string> hints;
    [HideFromIl2Cpp]
    void ReadMods(){
        var owner=filter.Selected<0?"":filter.Choices[filter.Selected].Id;
        var search=filter.Query;
        var last=groups.Count>index?new Location(groups[index].Id,groups[index].Rows[0].Section,page):new Location("","",0);
        ResetEditors();history.Clear();writer.ResetFiles();
        board=false;
        candidates.Clear();candidates.Add(("Redux Control Center",Plugin.ToggleRow));
        var hotSeen=new HashSet<(string,ConfigDefinition)>();
        pending=null;
        try{personal.Read();available=true;}catch(Exception e){available=false;Plugin.Logger.LogWarning(e.Message);}
        filter.All.Clear();picking=false;measureRail=true;hovered=null;
        hints=Help.Read(Path.Combine(Path.GetDirectoryName(Plugin.Manifest),"ReduxHelp.txt"));
        var plugins=IL2CPPChainloader.Instance.Plugins;
        var versions=new Dictionary<string,string>();
        var packages=Package.Read(Plugin.Manifest);
        foreach(var entry in Package.Parse(Profiles.BuiltIn("ReduxManifest.txt"))){
            if(!packages.Any(p=>p.Id==entry.Id && p.Version==entry.Version && p.Assembly==entry.Assembly))packages.Add(entry);
        }
        var inventory=new List<string>{"DLL | GUID | Version | Config | Section | Key | Type | Editor | Timing | Description"};
        var profiles=Path.Combine(Path.GetDirectoryName(Plugin.Manifest),"ReduxPlugins.txt");
        var extras=Extra.Read(profiles).Concat(Extra.Parse(Profiles.BuiltIn("ReduxPlugins.txt"))).Distinct().ToList();
        Plugin.Logger.LogInfo($"Redux profiles: {packages.Count} core, {extras.Count} additional (embedded fallback enabled)");
        var known=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var owners=new List<string>();
        foreach(var info in plugins.Values){
            if(info.Instance is not BasePlugin instance)continue;
            if(instance.Config!=null)known.Add(Path.GetFullPath(instance.Config.ConfigFilePath));
            if(info.Metadata.GUID!="er2.reduxconfigurator")owners.Add(info.Metadata.GUID);
        }
        var sidecars=Sidecars.Index(Paths.ConfigPath,owners,known,msg=>Plugin.Logger.LogWarning("Config discovery: "+msg));
        // Profiles only refine names, controls and timing. They never gate discovery.
        foreach(var pi in plugins.Values.OrderBy(p=>p.Metadata.Name,StringComparer.OrdinalIgnoreCase)
                    .ThenBy(p=>p.Metadata.GUID,StringComparer.Ordinal)){
            if(pi.Instance is not BasePlugin loaded)continue;
            var meta=pi.Metadata;
            if(meta.GUID=="er2.reduxconfigurator")continue;
            try{
                var location=string.IsNullOrEmpty(pi.Location)?loaded.GetType().Assembly.Location:pi.Location;
                versions[meta.GUID]=DisplayVersion.Read(meta.Version.ToString(),location,loaded.GetType().Assembly);
                var an=loaded.GetType().Assembly.GetName();
                var core=Package.SelectProfile(packages,meta.GUID,an.Name,an.Version.ToString(3),loaded.Config);
                var rule=Discovery.Rule(extras,location,meta.GUID,meta.Name,meta.Version.ToString(),an.Name);
                bool vehicle=meta.GUID=="cochonnes.er2.vehiclerealism";
                var name=core?.Title??rule?.Title??(string.IsNullOrWhiteSpace(meta.Name)?meta.GUID:meta.Name);
                var shown=new Dictionary<string,HashSet<ConfigDefinition>>(StringComparer.OrdinalIgnoreCase);
                void AddSections(string id,string title,ConfigFile cfg,bool watched=false){
                    if(cfg==null || cfg.Count==0)return;
                    writer.Register(cfg);
                    var path=Path.GetFullPath(cfg.ConfigFilePath);
                    if(!shown.TryGetValue(path,out var seen))shown[path]=seen=new();
                    var primary=ReferenceEquals(cfg,loaded.Config)?core:null;
                    var entries=Discovery.Bind(cfg,cfg.Keys.Where(k=>seen.Add(k)),meta.GUID,an.Name,id,primary,watched,System.Version.TryParse(meta.Version.ToString(),out var parsedVersion)?parsedVersion:null);
                    if(entries.Count==0)return;
                    if(primary!=null)Plugin.Logger.LogInfo($"Loaded {meta.GUID} {entries.Count}/{cfg.Count} settings");
                    foreach(var row in entries){
                        if(available)personal.Attach(row,meta.GUID,meta.Version.ToString(),id,an.Name);
                        var e=row.Entry;
                        var k=e.Definition;
                        if(e.SettingType!=typeof(KeyCode)&&e.SettingType!=typeof(BepInEx.Unity.IL2CPP.Configuration.KeyboardShortcut)
                          && !(e.BoxedValue is string str && KeyboardMap.StringKey(k.Section,k.Key,str,out _)))continue;
                        if(!hotSeen.Add((path,k)))continue;
                        if(row.Type!="readonly")row.Type="key";
                        candidates.Add((title,row));
                    }
                    string prefix=$"{Path.GetFileName(location)} | {meta.GUID} | {meta.Version} | {Path.GetFileName(cfg.ConfigFilePath)}";
                    inventory.Add(prefix);
                    Plugin.Logger.LogInfo($"Redux Control Center: {title} {entries.Count} bound settings");
                    foreach(var g in entries.GroupBy(x=>x.Section)){
                        var label=primary==null?Sections.Title(id,g.Key):g.Key switch{"Night Map"=>"Night mode","Day Map"=>"Day mode",_=>g.Key};
                        filter.All.Add(new Group(id,title,label,g.ToList(),meta.GUID,name));
                        foreach(var row in g)inventory.Add($"{prefix} | {g.Key} | {row.Label} | {row.Entry.SettingType.Name} | {row.Type} | {row.Caption} | {Help.Describe(hints,id,row)}");
                    }
                }
                AddSections(meta.GUID,name,loaded.Config);
                if(vehicle){
                    try{
                        foreach(var side in Sections.Vehicles(loaded.GetType().Assembly,Paths.ConfigPath))
                            AddSections(side.Id,side.Title,side.Config,true);
                    }catch(Exception e){Plugin.Logger.LogWarning("Vehicle Realism watcher: "+e.Message);}
                }
                void Side(ConfigFile file){
                    if(file==null || file.Count==0 || ReferenceEquals(file,loaded.Config))return;
                    string rel=Path.GetRelativePath(Paths.ConfigPath,file.ConfigFilePath);
                    string stem=Path.GetFileNameWithoutExtension(rel);
                    if(stem.StartsWith(meta.GUID+".",StringComparison.OrdinalIgnoreCase))stem=stem[(meta.GUID.Length+1)..];
                    if(vehicle && (stem=="planes" || stem=="tanks")){
                        AddSections(meta.GUID+"."+stem,"Vehicle Realism - "+(stem=="planes"?"Planes":"Tanks"),file);
                    }else AddSections(meta.GUID+"#"+rel,name+" / "+stem,file);
                }
                foreach(var file in Sections.Held(loaded,Paths.ConfigPath))Side(file);
                if(sidecars.TryGetValue(meta.GUID,out var files))foreach(var path in files){
                    if(shown.ContainsKey(path))continue;
                    try{
                        var snapshot=Sidecars.Read(path);
                        if(snapshot==null || snapshot.Count==0)continue;
                        Plugin.Logger.LogInfo($"Config discovery: {Path.GetFileName(path)} (file only, {snapshot.Count} entries)");
                        Side(snapshot);
                    }catch(Exception e){Plugin.Logger.LogWarning("Config discovery: "+path+" "+e.Message);}
                }
            }catch(Exception e){Plugin.Logger.LogWarning("Redux Control Center: "+meta.GUID+" "+e.Message);}
        }
        // Preserve Redux's section order, append newly discovered mods alphabetically.
        var order=packages.Select(m=>m.Id).Concat(extras.Select(r=>r.Identity.TrimStart('@'))).ToList();
        var ordered=filter.All.OrderBy(g=>order.Contains(g.Owner)?order.IndexOf(g.Owner):int.MaxValue).ToArray();
        filter.All.Clear();
        filter.All.AddRange(ordered);
        foreach(var group in filter.All)
            foreach(var r in group.Rows)
                r.SearchText=string.Join(" ",group.Mod,group.Owner,group.Title,r.Section,r.Label,r.Entry.Definition.Key,r.Entry.Description.Description,hints.GetValueOrDefault(group.Id+"|"+r.Section+"|"+r.Entry.Definition.Key,""));
        filter.Refresh(versions);
        filter.Restore(owner,search);
        query=filter.Query;
        try{File.WriteAllLines(Path.Combine(Paths.ConfigPath,"ReduxInventory.txt"),inventory);}
        catch(Exception e){Plugin.Logger.LogWarning(e.Message);}
        (index,page)=last.Restore(groups.Select(g=>(g.Id,g.Rows[0].Section,g.Rows.Count)).ToList());
        status=groups.Count==0?"No registered mod settings found.":"Click a value to edit. Quick controls save immediately.";
    }
    [HideFromIl2Cpp]
    void Shield(){
        if(blocker==null){
            var types=new Il2CppReferenceArray<Il2CppSystem.Type>(1);
            types[0]=Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>();
            blocker=new GameObject("Redux Control Center Input",types);
            U.DontDestroyOnLoad(blocker);
            var canvas=blocker.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32000;
            blocker.AddComponent<GraphicRaycaster>();
            var panel=new GameObject("Input shield",types);
            var image=panel.AddComponent<RawImage>();
            var r=image.rectTransform;r.SetParent(blocker.transform,false);
            r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
            image.texture=Texture2D.whiteTexture;image.color=new Color(0,0,0,.001f);image.raycastTarget=true;
        }
        blocker.SetActive(true);
    }
    [HideFromIl2Cpp]
    void Toggle(){
        if(opened){Close();return;}
        fromMenu=MainMenu.instance!=null;
        if(!fromMenu && BattleManager.instance==null)return;
        ReadMods();
        wasVisible=Cursor.visible;oldLock=Cursor.lockState;opened=true;
        if(!fromMenu && !Pause.IsPaused()){
            if(Pause.instance==null){opened=false;return;}
            Pause.SetPause(true);requestedPause=Pause.IsPaused();
            if(!requestedPause){opened=false;Plugin.Logger.LogWarning("Please open from pause menu");return;}
        }
        Shield();
        KeyboardGuard.Open();
        if(resumeKeys){
            ReadKeys();board=true;
        }else if(resumeOptions){
            OpenOptions(category);
            optionPage=resumePage;
            if(reopenLut && category==3){
                try{
                    var lut=gameRows.Find(r=>r.Title=="Color correction");
                    if(lut!=null)BeginEdit(lut.Editor(categories[3]),false);
                }catch(Exception e){notice=e.Message;}
            }
        }
    }
    // Keep only navigation state. Recreate bindings and re-read live values on every open.
    bool resumeOptions,resumeKeys,reopenLut;
    int resumePage;
    [HideFromIl2Cpp]
    void Close(){
        backups=confirmCleanup=false;
        ResetRestore();
        if(!opened)return;
        resumeOptions=gamePage;resumeKeys=board;
        resumePage=optionPage;
        reopenLut=gamePage && category==3 && editing?.Label=="Color correction";
        opened=false;
        KeyboardGuard.Close();
        try{Remember();}catch(Exception e){Plugin.Logger.LogWarning(e.Message);}
        ResetEditors();history.Clear();pending=null;
        if(blocker!=null)blocker.SetActive(false);
        Cursor.lockState=oldLock;Cursor.visible=wasVisible;
        bool resume=requestedPause;requestedPause=false;
        if(resume && Pause.instance!=null && Pause.IsPaused())Pause.SetPause(false);
    }
    public void OnDisable(){Close();}
    public void OnDestroy(){Close();if(blocker!=null)U.Destroy(blocker);}
    float nextHistoryCheck;
    public void Update(){
        try{
            if(KeyboardGuard.Read(Plugin.Key.Value,true) && !capturing && blockedFrame!=Time.frameCount)Toggle();
            if(opened && ((fromMenu && MainMenu.instance==null)||(!fromMenu && (BattleManager.instance==null || !Pause.IsPaused())))){
                requestedPause=false;Close();
            }
            if(opened && history.Count>0 && Time.unscaledTime>=nextHistoryCheck){
                nextHistoryCheck=Time.unscaledTime+.25f;
                history.Refresh();
            }
            if(dragging && !Input.GetMouseButton(0))dragging=false;
            if(opened){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        }catch(Exception e){Close();Plugin.Logger.LogWarning(e.Message);}
    }
    [HideFromIl2Cpp]
    void Apply(Setting row,int delta){
        try{
            failed=null;hovered=null;
            var v=delta==0?row.Entry.DefaultValue:row.Next(delta);
            if(Equals(row.Entry.BoxedValue,v))return;
            history.Commit(writer,row,v,delta!=0);
            status=row.Notice.Length>0?"Saved  ·  "+row.Notice:"Saved  ·  "+row.Label+"  /  "+row.Value+"  ·  "+row.Badge;
        }catch(Exception e){hovered=null;failed=row;status="Save failed. "+e.Message;Plugin.Logger.LogWarning(e.Message);}
    }
}

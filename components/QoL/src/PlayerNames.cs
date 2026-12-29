using BepInEx.Configuration;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace ER2PersonalModpack.QoL;

public static class PlayerNames
{
    static ConfigEntry<bool> enabled=null!, replace=null!, soldier=null!, steam=null!;
    static bool running,hud;
    static int humanPasses, projected, near, errors, labels, contexts, hits, extras, events, probes;
    static float next;
    static NamePolicy Policy => new(running && enabled.Value,replace.Value,soldier.Value,steam.Value);

    internal static void Configure(ConfigFile file)
    {
        ConfigEntry<bool> Bind(string key,bool value,string help) =>
            file.Bind("04 - Player Names",key,value,new ConfigDescription(help,null,"REDUX: LIVE"));
        enabled=Bind("EnablePlayerNames",true,"Customize human names on this computer. Turn off to restore game labels and names for new combat events.");
        replace=Bind("ReplaceSoldierNamesWithSteamNames",true,"Use the player's game nickname in the soldier line and new Redux Combat Feed events. Keep rank tags and fall back to the soldier name.");
        soldier=Bind("ShowSoldierNameLabels",true,"Show the main name above human players. Rank tags remain visible. Does not hide combat event names.");
        steam=Bind("ShowSteamNameLabels",false,"Show the additional co-op nickname where the game draws it. Enable both lines to allow duplicates.");
    }
    static void Warn(Exception e)
    {
        if(++errors<=4)Plugin.Logger.LogWarning("[PlayerNames] Original display retained. "+e.GetType().Name+" "+e.Message);
    }

    // No persistent actor/name table. In particular, Photon ownership alone is NOT
    // sufficient: the master client can also control network objects for bots.
    static string? Nickname(Soldier s)
    {
        var pc=PlayerController.currentController;
        if(pc!=null && pc.ControlledCharacter==s)return ResourcesManager.GetNickname();
        var sync=s.soldierSyncher;
        if(sync==null || !sync.controlled_by_player || sync.soldier!=s)return null;
        var controller=sync.Controller;
        if(controller==null || controller.IsInactive || controller.IsLocal || controller.ActorNumber<=0)return null;
        var owner=sync.Owner;
        if(owner!=null && owner.ActorNumber!=controller.ActorNumber)return null;
        return controller.NickName;
    }

    // Optional API for Redux Combat Feed, invoked on the Unity thread at snapshot time.
    public static string EventName(Soldier s,string original)
    {
        try{
            if(!running || !enabled.Value || !replace.Value || s==null)return original;
            var nick=NamePolicy.Clean(Nickname(s));
            if(nick.Length==0)return original;
            events++;
            return string.IsNullOrWhiteSpace(original)?nick:Policy.Primary(original,nick,false);
        }catch(Exception e){Warn(e);return original;}
    }

    // Candidate lifetime ends at the next Unity Update. Only ER2's existing cursor shortlist is read.
    readonly record struct Candidate(float X,float Y,string Name,string Raw,string Safe);
    static readonly List<Candidate> candidates=new();
    static readonly HashSet<string> ambiguous=new(), seen=new();
    static bool inside,ready;
    static int outlined;
    static void Begin()
    {
        End();
        inside=hud && enabled.Value;
        if(inside)contexts++;
    }
    static void End(){inside=false;outlined=0;}
    internal static void Stop(){hud=running=false;End();candidates.Clear();ready=false;}
    internal static void Tick(float now)
    {
        End();
        ready=false;candidates.Clear();
        if(!running || !enabled.Value || now<next || probes>=24)return;
        next=now+15;
        if(humanPasses==0 && events==0 && probes>=2)return;
        probes++;
        Plugin.Logger.LogInfo($"[PlayerNames] passes={contexts} labels={labels} human={humanPasses} projected={projected} near={near} main={hits} extra={extras} combat={events} errors={errors}");
        humanPasses=projected=near=labels=contexts=hits=extras=events=0;
    }
    static void Prepare()
    {
        ready=true;
        ambiguous.Clear();seen.Clear();
        var pc=PlayerController.currentController;
        if(pc==null)return;
        var list=pc.cursorSoldiers;
        var cam=ResourcesManager.mainCamera;
        if(list==null || cam==null)return;
        int n=list.Count;
        if(n>256)return;
        int height=Screen.height;
        for(int i=0;i<n;i++){
            var s=list[i]?.soldier;
            if(s==null)continue;
            var name=s.name_surname;
            if(!string.IsNullOrEmpty(name) && !seen.Add(name))ambiguous.Add(name);
            var sync=s.soldierSyncher;
            if(sync==null || !sync.controlled_by_player)continue;
            humanPasses++;
            string? raw=Nickname(s);
            var safe=NamePolicy.Clean(raw);
            if(safe.Length==0)continue;
            projected++;
            var pos=cam.WorldToScreenPoint(s.UINamePos());
            if(pos.z>0 && float.IsFinite(pos.x) && float.IsFinite(pos.y))candidates.Add(new(pos.x,height-pos.y,name,raw!,safe));
        }
    }
    static string Resolve(Rect rect,string text)
    {
        if(!hud || !enabled.Value || string.IsNullOrWhiteSpace(text))return text;
        // BH 1.3.19 draws a centered 300 x 50 outlined label, sometimes after ER2 OnGUI.
        bool bh=rect.width==300f && rect.height==50f;
        if(!inside && (!bh || outlined==0))return text;
        if(!float.IsFinite(rect.x+rect.width) || !float.IsFinite(rect.y+rect.height))return text;
        labels++;
        if(!ready){
            try{Prepare();}catch{candidates.Clear();throw;}
        }
        Candidate? found=null;
        bool primary=false;
        foreach(var c in candidates){
            if(Math.Abs(rect.x+rect.width*.5f-c.X)>(inside?10:1) ||
               Math.Abs(rect.y+rect.height*.5f-c.Y)>(inside?85:1))continue;
            near++;
            bool main=text==c.Name, extra=text==c.Raw || text==c.Safe;
            if(!main && !extra)continue;
            if(extra && seen.Contains(text))return text;
            if(found.HasValue || (main && extra))return text;
            found=c;primary=main;
        }
        if(found is not Candidate match)return text;
        if(primary){
            // If another unit under the same crosshair has exactly the same
            // soldier name, leave that label untouched instead of guessing.
            if(ambiguous.Contains(text))return text;
            hits++;return Policy.Primary(text,match.Safe,true);
        }
        extras++;return Policy.Secondary(text,match.Safe);
    }
    static void Outline(Rect __0,ref string __1)
    {
        if(++outlined!=1)return;
        try{__1=Resolve(__0,__1);}catch(Exception e){Warn(e);}
    }
    static void AfterOutline(){if(outlined>0)outlined--;}
    static void Plain(Rect __0,ref GUIContent __1)
    {
        if(!inside || outlined!=0 || __1==null || (ready && candidates.Count==0))return;
        try{
            string original=__1.text;
            var result=Resolve(__0,original);
            if(result!=original)__1=new GUIContent(result);
        }catch(Exception e){Warn(e);}
    }
    internal static void Install(Harmony h)
    {
        HarmonyMethod Patch(string method,int order=Priority.Normal) =>
            new HarmonyMethod(typeof(PlayerNames),method){priority=order};
        running=true;
        try{
            h.Patch(AccessTools.Method(typeof(PlayerController),"OnGUI"),Patch(nameof(Begin),Priority.First),Patch(nameof(End),Priority.Last));
            foreach(var method in AccessTools.GetDeclaredMethods(typeof(GuiExtension)).Where(m=>m.Name=="OutlinedLabel"))
                h.Patch(method,Patch(nameof(Outline)),Patch(nameof(AfterOutline)));
            hud=true;
            Plugin.Logger.LogInfo("[PlayerNames] HUD hooks installed. Rank suffixes retained.");
        }catch(Exception e){Warn(e);return;}
        try{h.Patch(AccessTools.Method(typeof(GUI),"DoLabel"),Patch(nameof(Plain)));}
        catch(Exception e){Warn(e);}
    }
}

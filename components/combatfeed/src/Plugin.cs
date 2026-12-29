using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using UnityEngine;

namespace ReduxCombat;
[BepInDependency("er2.personalmodpack.qol", BepInDependency.DependencyFlags.SoftDependency)]
[BepInPlugin("er2.reduxcombatfeed","Redux Combat Feed","0.2.4")]
public sealed class Plugin : BasePlugin
{
    internal static ConfigEntry<bool> Feed, DebugLog, Cards, Distance, Weapon, Headshots;
    internal static ConfigEntry<int> MaxCards;
    internal static ConfigEntry<float> Duration, FadeIn, FadeOut, CardAlpha, Bottom;
    internal static Channels Mode=>new(Feed.Value,Cards.Value);
    internal static ConfigEntry<int> Limit, Font;
    internal static ConfigEntry<float> Lifetime, Fade, Alpha, Top, Left;
    internal static LiveConfig Live;
    internal static ManualLogSource Logger;
    internal static readonly Timeline Events=new();
    static int main,errors;
    internal static double Now => (double)Stopwatch.GetTimestamp()/Stopwatch.Frequency;
    internal static bool Active => Environment.CurrentManagedThreadId==main && Mode.Active;
    internal static void Error(Exception e)
    {
        if(Interlocked.Increment(ref errors)<=6) Logger.LogWarning(e.ToString());
    }
    internal static Func<Soldier,string,string> DisplayName;
    public override void Load()
    {
        Logger=Log; main=Environment.CurrentManagedThreadId;
        DisplayName=null;
        try{
            foreach(var a in AppDomain.CurrentDomain.GetAssemblies()){
                if(a.GetName().Name!="ER2_PersonalModpack_QoL")continue;
                var m=a.GetType("ER2PersonalModpack.QoL.PlayerNames")?.GetMethod("EventName",
                    BindingFlags.Static|BindingFlags.Public,null,new[]{typeof(Soldier),typeof(string)},null);
                if(m!=null){
                    DisplayName=m.CreateDelegate<Func<Soldier,string,string>>();
                    Log.LogInfo("Player Names linked for combat events.");
                }
                break;
            }
        }catch(Exception e){Error(e);}
        Feed=Config.Bind("KillFeed","Enabled",true,"Show the battlefield feed.");
        DebugLog=Config.Bind("Diagnostics","Enabled",true,"Summary every 15 active seconds and first 30 events. No soldier names.");
        Limit=Config.Bind("KillFeed","Rows",6,"1 to 12");
        Font=Config.Bind("KillFeed","FontSize",17,"Pixels at 1080p");
        Lifetime=Config.Bind("KillFeed","Seconds",6f,"Lifetime including fade");
        Fade=Config.Bind("KillFeed","FadeSeconds",.5f,"Fade at end of lifetime");
        Alpha=Config.Bind("KillFeed","BackgroundOpacity",.34f,"Black background per line, 0 to 1");
        Top=Config.Bind("KillFeed","MarginTop",32f,"Top inset at 1080p");
        Left=Config.Bind("KillFeed","MarginLeft",22f,"Left inset at 1080p");
        Cards=Config.Bind("KillCards","Enabled",true,"Personal enemy eliminations only.");
        MaxCards=Config.Bind("KillCards","MaxCards",3,"Visible entries, 1 to 3.");
        Duration=Config.Bind("KillCards","Duration",4f,"Total lifetime in seconds.");
        FadeIn=Config.Bind("KillCards","FadeIn",.15f,"Fade-in in seconds.");
        FadeOut=Config.Bind("KillCards","FadeOut",.5f,"Fade-out in seconds.");
        CardAlpha=Config.Bind("KillCards","BackgroundOpacity",.34f,"Black background, 0 to 1.");
        Bottom=Config.Bind("KillCards","BottomY",.81f,"Bottom of newest card as fraction from screen top, 0.72 to 0.95.");
        Distance=Config.Bind("KillCards","ShowDistance",true,"Estimated straight-line range at impact.");
        Weapon=Config.Bind("KillCards","ShowWeapon",true,"Show weapon, vehicle or cause if known.");
        Headshots=Config.Bind("KillCards","ShowHeadshots",true,"Show crosshair for detected headshots.");
        Log.LogInfo($"CombatFeed 0.2.4 feed={Mode.Feed} cards={Mode.Cards}");
        Live=new LiveConfig(Config,m=>Log.LogInfo(m),m=>Log.LogWarning(m));
        AddComponent<Overlay>();
        Hooks.Install(new Harmony("er2.reduxcombatfeed"));
    }
}
internal static class Hooks
{
    internal static int bullets,signals,parts,blasts,kills,duplicates,sent,unknown;
    [ThreadStatic] static Cause scope;
    [ThreadStatic] static Soldier actor;
    internal static void Install(Harmony h)
    {
        const BindingFlags all=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly;
        void Observe(Type type,string method,string post=null,string pre=null)
        {
            try
            {
                if(type==null) throw new TypeLoadException(method);
                var m=type.GetMethod(method,all) ?? throw new MissingMethodException(type.Name,method);
                HarmonyMethod Wrap(string n)=>n==null?null:new HarmonyMethod(typeof(Hooks).GetMethod(n,all));
                h.Patch(m,prefix:Wrap(pre),postfix:Wrap(post));
                Plugin.Logger.LogInfo("Observer "+type.Name+"."+method);
            }
            catch(Exception e){Plugin.Logger.LogWarning($"Observer failed {type?.Name}.{method}: {e.Message}");}
        }
        Observe(typeof(GameStatistics),"OnPlayerGetKill",nameof(CountGameKill));
        Observe(typeof(Soldier),"Kill",nameof(Dead),nameof(BeforeDeath));
        Observe(typeof(Soldier),"KillSynched",nameof(Dead),nameof(BeforeDeath));
        Observe(typeof(Bullet),"BulletDamage",nameof(Impact));
        Observe(typeof(DamageFeedback),"OnSoldierHit",null,nameof(Signal));
        Observe(typeof(Soldier),"DamageWithAnimation",null,nameof(Wound));
        Observe(typeof(BodyPart),"TryDamageWithExplosion",null,nameof(Blast));
        Observe(typeof(BodyPart),"HitPart",null,nameof(Part));
        Observe(typeof(PlaneBomb),"Explode",nameof(Leave),nameof(Bomb));
        Observe(typeof(VehicleWithWheels),"OnCollisionEnter",nameof(Leave),nameof(Collision));
        Observe(typeof(ArtilleryStrike),"ShootProjectile",nameof(Leave),nameof(Shell));
        foreach(var t in typeof(ItemGrenade).GetNestedTypes(BindingFlags.Public|BindingFlags.NonPublic))
            if(t.Name.StartsWith("_ExplodeAfter_d__")) Observe(t,"MoveNext",nameof(Leave),nameof(Grenade));
        foreach(var t in typeof(Soldier).GetNestedTypes(BindingFlags.Public|BindingFlags.NonPublic))
            if(t.Name.StartsWith("_MeleeDamageCR_d__")) Observe(t,"MoveNext",nameof(Leave),nameof(Melee));
    }
    [ThreadStatic] static string plane;
    internal struct Context { public Cause Kind; public Soldier Unit; public string Plane; }
    static void Enter(Cause kind,Soldier s,out Context state)
    { state=new(){Kind=scope,Unit=actor,Plane=plane}; plane=null; scope=kind; actor=s; }
    static void Leave(Context __state){scope=__state.Kind; actor=__state.Unit;plane=__state.Plane;}
    static void Bomb(PlaneBomb __instance,out Context __state)
    {
        Enter(Cause.Aircraft,null,out __state);
        try{
            if(Plugin.Active && __instance.dropper!=null)
                plane=Names.Display(__instance.dropper.name,null);
        }catch(Exception e){Plugin.Error(e);}
    }
    static void Shell(out Context __state)=>Enter(Cause.Blast,null,out __state);
    static void Grenade(out Context __state)=>Enter(Cause.Grenade,null,out __state);
    static void Collision(VehicleWithWheels __instance,out Context __state)
    {
        Enter(Cause.Road,null,out __state);
        try {if(Plugin.Active) actor=__instance.GetDriver();} catch(Exception e){Plugin.Error(e);}
    }
    static void Melee(object __instance,out Context __state)
    {
        Enter(Cause.Blade,null,out __state);
        try {if(Plugin.Active) actor=__instance.GetType().GetProperty("__4__this")?.GetValue(__instance) as Soldier;}
        catch(Exception e){Plugin.Error(e);}
    }
    internal static int gameKillCalls;
    static void CountGameKill(){if(Plugin.Active && Plugin.DebugLog.Value)gameKillCalls++;}
    internal static Relation Compare(string x,string y)
    {
        if(!FactionRules.Known(x) || !FactionRules.Known(y))return Relation.Unknown;
        if(FactionRules.Eq(x,y))return Relation.Ally;
        try{
            if(ResourcesManager.IsUnknown(x) || ResourcesManager.IsUnknown(y) ||
               ResourcesManager.IsCivilian(x) || ResourcesManager.IsCivilian(y))return Relation.Unknown;
            if(ResourcesManager.IsSameFaction(x,y))return Relation.Ally;
            if(ResourcesManager.IsEnemyFaction(x,y))return Relation.Enemy;
        }catch(Exception e){Plugin.Error(e);}
        return Relation.Unknown;
    }
    static Person Snapshot(Soldier s)
    {
        if(s==null)return default;
        var p=new Person(s.Pointer.ToInt64(),null,null,false);
        try{p.Local=PlayerController.CharacterIsPlayer(s);}catch(Exception e){Plugin.Error(e);}
        try{p.Faction=s.faction;}catch(Exception e){Plugin.Error(e);}
        try{
            p.Name=s.name_surname;
            if(Plugin.DisplayName!=null){
                var original=p.Name;
                p.Name=Plugin.DisplayName(s,original);
                p.RankTag=RankFit.Tag(original,p.Name);
            }
        }
        catch(Exception e){Plugin.Error(e);}
        return p;
    }
    static void BeforeDeath(Soldier __instance,out Person __state)
    {
        __state=default;
        try{if(Plugin.Active && __instance!=null) __state=Snapshot(__instance);}
        catch(Exception e){Plugin.Error(e);}
    }
    static void Dead(Soldier __instance,Person __state)
    {
        if(!Plugin.Active)return;
        try{
            kills++;
            if(__instance==null || !__instance.IsDead)return;
            var v=__state.Id!=0?__state:Snapshot(__instance);
            if(!Plugin.Events.Death(v,Plugin.Now))duplicates++;
        }catch(Exception e){Plugin.Error(e);}
    }
    static void Impact(Soldier __4,Creature __result)
    {
        if(!Plugin.Active)return;
        try{
            if(__result==null)return;
            var s=__result.TryCast<Soldier>();
            if(s==null)return;
            bullets++; Note(s,__4,Cause.Rifle,false,"bullet");
        }catch(Exception e){Plugin.Error(e);}
    }
    static void Signal(Soldier __0,Soldier __1)
    {
        if(!Plugin.Active)return;
        try{signals++;Note(__1,__0,Cause.Unknown,false,"signal");}catch(Exception e){Plugin.Error(e);}
    }
    static Cause Classify(HitType t)=>t switch{
        HitType.Projectile=>Cause.Rifle, HitType.Explosion=>scope is Cause.Grenade or Cause.Aircraft?scope:Cause.Blast,
        HitType.Melee=>Cause.Blade,HitType.VehicleCollision=>Cause.Road,HitType.Fire=>Cause.Fire,_=>Cause.Unknown};
    static void Wound(Soldier __instance,BodyPartType __1,HitType __2)
    {
        if(!Plugin.Active)return;
        try{Note(__instance,null,Classify(__2),__1==BodyPartType.head,"damage");}catch(Exception e){Plugin.Error(e);}
    }
    static void Part(BodyPart __instance,HitType __4)
    {
        if(!Plugin.Active)return;
        try{
            var unit=__instance.GetUnit()?.TryCast<Soldier>();
            parts++;Note(unit,null,Classify(__4),__instance.bodyPart==BodyPartType.head,"part");
        }catch(Exception e){Plugin.Error(e);}
    }
    static void Blast(BodyPart __instance,Soldier __3,HitType __4)
    {
        if(!Plugin.Active)return;
        try{
            var unit=__instance.GetUnit()?.TryCast<Soldier>();
            blasts++; Note(unit,__3,Classify(__4),false,"blast");
        }catch(Exception e){Plugin.Error(e);}
    }
    static int vehicleNotes;
    static void Note(Soldier v,Soldier s,Cause kind,bool head,string via)
    {
        if(v==null)return;
        if(s==null && kind==scope && kind is Cause.Road or Cause.Blade)s=actor;
        var p=Snapshot(s);
        string label=null, vehicleName=null, heldGun=null, targetFaction=null;
        if(p.Local && Plugin.Cards.Value){
            try{targetFaction=v.faction;}catch(Exception e){Plugin.Error(e);}
        }
        int? range=null;
        if(p.Local && Plugin.Cards.Value && Plugin.Distance.Value){
            try{
                var ride=PlayerController.currentController?.ControlledVehicle;
                if(ride==null && s.IsOnVehicle())ride=s.GetCurrentVehicle();
                var origin=ride!=null?ride.transform.position:s.transform.position;
                var targetRide=v.IsOnVehicle()?v.GetCurrentVehicle():null;
                var point=targetRide!=null?targetRide.transform.position:v.transform.position;
                var delta=point-origin;
                range=CardStack.Metres(delta.x,delta.y,delta.z);
            }catch(Exception e){Plugin.Error(e);}
        }
        if(kind==Cause.Aircraft && scope==Cause.Aircraft)vehicleName=plane;
        if(s!=null && vehicleName==null && kind is Cause.Rifle or Cause.Blast or Cause.Unknown or Cause.Aircraft)
        {
            try{
                bool mounted=s.IsOnVehicle() || s.IsUsingSeatTurret;
                var vehicle=mounted?s.GetCurrentVehicle():null;
                if(vehicle==null && p.Local) vehicle=PlayerController.currentController?.ControlledVehicle;
                if(vehicle==null && mounted) vehicle=s.GetCurrentVehicleSeat()?.GetSeatVehicle();
                if(vehicle!=null){
                    if(kind!=Cause.Aircraft && vehicle.TryCast<VehicleTank>()!=null)kind=Cause.Tank;
                    else if(vehicle.TryCast<VehiclePlane>()!=null)kind=Cause.Aircraft;
                    else vehicle=null;
                    if(vehicle!=null)vehicleName=Names.Display(vehicle.name,null);
                    if(vehicle!=null && p.Local && Plugin.DebugLog.Value && vehicleNotes++<12)
                        Plugin.Logger.LogInfo($"Mounted via={via} type={vehicle.GetIl2CppType().Name} cause={kind} gunner={s.IsGunner()}");
                }else if(!mounted && (kind==Cause.Rifle || kind==Cause.Unknown)){
                    var gun=s.GetHeldGun(0);
                    if(gun!=null){
                        string display=null;
                        try{display=gun.ToVirtualItem()?.GetName();}catch(Exception e){Plugin.Error(e);}
                        heldGun=Names.Display(display,Names.Specific(display)?null:gun.name);
                        if(kind==Cause.Rifle)label=heldGun;
                    }
                }
            }catch(Exception e){Plugin.Error(e);}
        }
        Plugin.Events.Hit(v.Pointer.ToInt64(),new(p,kind,label,head && kind is Cause.Rifle or Cause.Tank or Cause.Aircraft,via,range,vehicleName,targetFaction,heldGun),Plugin.Now);
    }
}

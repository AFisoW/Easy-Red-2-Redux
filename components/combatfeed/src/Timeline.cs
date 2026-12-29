using System;
using System.Collections.Generic;

namespace ReduxCombat;

internal enum Cause { Unknown, Rifle, Tank, Aircraft, Blast, Grenade, Blade, Road, Fire, Head }
internal record struct Person(long Id, string Name, string Faction, bool Local, string RankTag=null);
internal record struct Shot(Person From, Cause Kind, string Label, bool Head, string Via, int? Range=null, string VehicleName=null, string TargetFaction=null, string HeldGun=null);
internal static class Names
{
    internal static bool Specific(string name) => !string.IsNullOrWhiteSpace(name)
        && !name.Contains('_') && !name.Contains("(Clone)")
        && !string.Equals(name,"Gun",StringComparison.OrdinalIgnoreCase)
        && !string.Equals(name,"Tank",StringComparison.OrdinalIgnoreCase)
        && !string.Equals(name,"Aircraft",StringComparison.OrdinalIgnoreCase);
    internal static string Display(string display,string raw)
    {
        if(Specific(display))return display.Trim();
        if(Specific(raw))return raw.Trim();
        var value=string.IsNullOrWhiteSpace(raw)?display:raw;
        if(string.IsNullOrWhiteSpace(value))return null;
        value=value.Replace("(Clone)","").Replace('_',' ').Trim();
        return Specific(value)?value:null;
    }
    internal static string Detail(Shot h) => h.Kind is Cause.Tank or Cause.Aircraft ? h.VehicleName : h.Label;
}
internal record struct Report(Person Victim, Shot Hit, double When);
internal static class Side
{
    internal static string Color(Person p,string attack,string defense,string player)
    {
        if(p.Local) return "#FFD261";
        if(string.IsNullOrEmpty(attack) || string.IsNullOrEmpty(defense)) return "#FFFFFF";
        bool Known(string f) => string.Equals(f,attack,StringComparison.OrdinalIgnoreCase)
            || string.Equals(f,defense,StringComparison.OrdinalIgnoreCase);
        if(!Known(player) || !Known(p.Faction)) return "#FFFFFF";
        return string.Equals(p.Faction,player,StringComparison.OrdinalIgnoreCase) ? "#338CFF" : "#FF3838";
    }
}

// All inputs are snapshots. Never retain Unity wrappers after the callback.
internal sealed class Timeline
{
    private sealed class Slot
    {
        public Shot Last;
        public double At = -100, Died = -100;
        public bool Waiting;
        public Person Victim;
    }
    readonly Dictionary<long,Slot> slots = new();
    readonly List<long> expired = new();
    double sweep;
    Slot For(long id)
    {
        if(!slots.TryGetValue(id,out var s)) slots[id]=s=new Slot();
        return s;
    }
    internal void Hit(long id, Shot hit, double now)
    {
        if(id==0) return;
        var s=For(id);
        if(now-s.Died<5 && (!s.Waiting || now-s.Died>.12)) return;
        var last=s.Last;
        // A delayed anonymous body-part callback is weaker evidence than the
        // identified shooter of the same fatal hit.
        if(s.Waiting && hit.From.Id==0 && last.From.Id!=0 && Math.Abs(s.At-s.Died)<=.12 &&
            (now-s.At>.045 || (last.Kind is Cause.Aircraft or Cause.Tank && hit.Kind==Cause.Blast)))return;
        // Splash and vehicle callbacks may describe the same explosion in either order.
        if(now-s.At<=.045 && (hit.From.Id==0 || last.From.Id==0 || hit.From.Id==last.From.Id)){
            if(hit.Kind==Cause.Blast && last.Kind is Cause.Aircraft or Cause.Tank)hit.Kind=last.Kind;
            else if(last.Kind==Cause.Blast && hit.Kind is Cause.Aircraft or Cause.Tank)last.Kind=hit.Kind;
        }
        // A later impact must not steal an already attributed death.
        if(s.Waiting && s.Died-s.At<=.65 && last.From.Id!=0 && hit.From.Id!=0
            && last.From.Id!=hit.From.Id) return;
        // Multiple observations of a single impact may arrive in either order.
        if(now-s.At<=.045 && (last.From.Id==hit.From.Id || last.From.Id==0 || hit.From.Id==0)
            && (hit.Kind==last.Kind || hit.Kind==Cause.Unknown || last.Kind==Cause.Unknown ||
              (hit.Kind==Cause.Rifle && last.Kind is Cause.Tank or Cause.Aircraft) ||
              (last.Kind==Cause.Rifle && hit.Kind is Cause.Tank or Cause.Aircraft)))
        {
            if(hit.From.Id==0) hit.From=last.From;
            // Keep the dropper snapshot even when only the other callback knows the shooter.
            if(last.Kind==Cause.Aircraft && last.VehicleName!=null &&
               (hit.VehicleName==null || last.From.Id==0)) hit.VehicleName=last.VehicleName;
            if(hit.Kind==Cause.Unknown || (hit.Kind==Cause.Rifle && last.Kind is Cause.Tank or Cause.Aircraft))
                hit.Kind=last.Kind;
            if(string.IsNullOrWhiteSpace(hit.Label)) hit.Label=last.Label;
            if(hit.From.Id==last.From.Id){
                if(last.From.Id!=0){
                    if(string.IsNullOrWhiteSpace(hit.From.Name))hit.From=hit.From with {Name=last.From.Name,RankTag=last.From.RankTag};
                    if(last.From.Local)hit.From=hit.From with {Local=true};
                }
                hit.Range ??= last.Range;
                hit.VehicleName ??= last.VehicleName;
                hit.HeldGun ??= last.HeldGun;
                if(!FactionRules.Known(hit.TargetFaction))hit.TargetFaction=last.TargetFaction;
                if(!FactionRules.Known(hit.From.Faction) && FactionRules.Known(last.From.Faction))
                    hit.From=hit.From with {Faction=last.From.Faction};
            }
            hit.Head |= last.Head;
        }
        if(hit.Kind is Cause.Tank or Cause.Aircraft) hit.Label=null;
        if(hit.Kind==Cause.Rifle && string.IsNullOrWhiteSpace(hit.Label))hit.Label=hit.HeldGun;
        s.At=now; s.Last=hit;
    }
    internal bool Death(Person v,double now)
    {
        if(v.Id==0) return false;
        var s=For(v.Id);
        if(now-s.Died<5) return false;
        s.Victim=v; s.Died=now; s.Waiting=true;
        return true;
    }
    internal void Flush(double now,List<Report> output)
    {
        output.Clear();
        bool clean=now>=sweep;
        foreach(var pair in slots)
        {
            var s=pair.Value;
            if(s.Waiting && now-s.Died>=.15)
            {
                s.Waiting=false;
                var hit=s.Died-s.At<=.65 && s.At-s.Died<=.12 ? s.Last : default;
                var victim=s.Victim;
                if(!FactionRules.Known(victim.Faction) && FactionRules.Known(hit.TargetFaction))
                    victim.Faction=hit.TargetFaction;
                output.Add(new(victim,hit,s.Died));
            }
            if(clean && now-Math.Max(s.At,s.Died)>6) expired.Add(pair.Key);
        }
        if(clean)
        {
            foreach(long id in expired) slots.Remove(id);
            expired.Clear(); sweep=now+1;
        }
        if(output.Count>1) output.Sort((a,b)=>a.When.CompareTo(b.When));
    }
    internal void Clear(){ slots.Clear(); expired.Clear(); sweep=0; }
}

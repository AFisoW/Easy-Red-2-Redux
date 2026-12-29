using System;
using System.Collections.Generic;

namespace ReduxCombat;
internal readonly record struct Channels(bool Feed, bool Cards)
{
    internal bool Active => Feed || Cards;
    internal bool Accept(Report report,string attack,string defense,string player)
        => Decide(report,attack,defense,player,null)==Decision.Enemy;
    internal Decision Decide(Report r,string a,string d,string player,Func<string,string,Relation> compare)
    {
        var from=r.Hit.From;
        var to=r.Victim;
        if(!Cards || !from.Local || from.Id==0)return Decision.NoLocal;
        if(to.Local || to.Id==0 || from.Id==to.Id)return Decision.Self;
        if(!FactionRules.Known(a) || !FactionRules.Known(d) || FactionRules.Eq(a,d) ||
           !FactionRules.Known(player) || !FactionRules.Known(from.Faction) ||
           !FactionRules.Known(to.Faction))return Decision.Unknown;
        Relation Compare(string x,string y) {
            if(FactionRules.Eq(x,y))return Relation.Ally;
            if((FactionRules.Eq(x,a) && FactionRules.Eq(y,d)) ||
               (FactionRules.Eq(x,d) && FactionRules.Eq(y,a)))return Relation.Enemy;
            return compare?.Invoke(x,y)??Relation.Unknown;
        }
        if(Compare(player,from.Faction)!=Relation.Ally)return Decision.PlayerMismatch;
        var side=Compare(player,to.Faction);
        if(side==Relation.Ally || FactionRules.Eq(from.Faction,to.Faction))return Decision.Team;
        if(side!=Relation.Enemy || Compare(from.Faction,to.Faction)!=Relation.Enemy)return Decision.Unknown;
        if(FactionRules.Known(r.Hit.TargetFaction) && !FactionRules.Eq(r.Hit.TargetFaction,to.Faction) &&
           Compare(player,r.Hit.TargetFaction)!=Relation.Enemy)return Decision.Conflict;
        return Decision.Enemy;
    }
}
internal enum Relation { Unknown, Ally, Enemy }
internal enum Decision { NoLocal, Self, Unknown, PlayerMismatch, Team, Conflict, Enemy }
internal static class FactionRules
{
    internal static bool Eq(string x,string y)=>string.Equals(x,y,StringComparison.OrdinalIgnoreCase);
    internal static bool Known(string x)=>!string.IsNullOrWhiteSpace(x) && !Eq(x,"Unknown") && !Eq(x,"Civilian");
}

internal readonly record struct Card(Report Event,double Start);
internal sealed class CardStack
{
    private readonly List<Card> items=new(3);
    internal int Count => items.Count;
    internal Card this[int i] => items[i];
    internal void Clear()=>items.Clear();
    internal void Push(Report report,double now,int capacity)
    {
        while(Count>=Math.Clamp(capacity,1,3)) items.RemoveAt(0);
        items.Add(new(report,now));
    }
    internal void Tick(double now,float duration,int limit=3)
    {
        while(Count>Math.Clamp(limit,1,3) || Count>0 && now-items[0].Start>=duration)items.RemoveAt(0);
    }
    internal static float Alpha(double age,float duration,float fadeIn,float fadeOut)
    {
        if(age<0 || age>=duration)return 0;
        var a=fadeIn>0?(float)age/fadeIn:1;
        var b=fadeOut>0?(duration-(float)age)/fadeOut:1;
        return Math.Clamp(Math.Min(a,b),0,1);
    }
    internal static int? Metres(float x,float y,float z)
    {
        var d=Math.Sqrt((double)x*x+(double)y*y+(double)z*z);
        return double.IsFinite(d) && d>0 && d<int.MaxValue ? (int)Math.Round(d,MidpointRounding.AwayFromZero) : null;
    }
}

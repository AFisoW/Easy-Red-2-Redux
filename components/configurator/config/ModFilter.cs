using System;
using System.Collections.Generic;
using System.Linq;
namespace Redux.Settings;

internal sealed record Group(string Id,string Mod,string Title,List<Setting> Rows,string Owner,string Name);
internal sealed record ModChoice(string Id,string Label);

internal sealed class ModFilter
{
    internal const int Limit=10;
    internal readonly List<Group> All=new();
    internal List<Group> Visible {get; private set;}=new();
    internal List<ModChoice> Choices {get; private set;}=new();
    internal int Selected {get; private set;}=-1;
    internal int Offset {get; private set;}
    internal int End=>Math.Min(Offset+Limit,Choices.Count);
    internal string Label=>Selected<0?"All mods":Choices[Selected].Label;

    internal string Query {get; private set;}="";
    internal void Search(string text){
        Query=text.Trim();
        var rows=Selected<0?All:All.Where(g=>g.Owner==Choices[Selected].Id).ToList();
        if(Query.Length==0){Visible=rows;return;}
        var words=Query.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        Visible=new();
        foreach(var g in rows){
            var hits=g.Rows.Where(r=>words.All(w=>r.SearchText.Contains(w,StringComparison.OrdinalIgnoreCase))).ToList();
            if(hits.Count>0)Visible.Add(g with {Rows=hits});
        }
    }
    internal void Refresh(Dictionary<string,string> versions=null){
        Query="";

        var mods=All.GroupBy(g=>g.Owner).Select(g=>g.First())
            .OrderBy(g=>g.Name,StringComparer.OrdinalIgnoreCase).ThenBy(g=>g.Owner,StringComparer.Ordinal).ToList();
        var counts=mods.GroupBy(g=>g.Name,StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g=>g.Key,g=>g.Count(),StringComparer.OrdinalIgnoreCase);
        Choices=mods.Select(g=>new ModChoice(g.Owner,counts[g.Name]>1 || g.Name.Equals("All mods",StringComparison.OrdinalIgnoreCase)
            ?g.Name+"  /  "+g.Owner:g.Name)).ToList();
        if(versions!=null)Choices=Choices.Select(c=>versions.TryGetValue(c.Id,out var v) && v.Length>0?new ModChoice(c.Id,c.Label+" (v"+v+")"):c).ToList();
        Select(-1);
    }
    internal void Select(int choice){
        Selected=choice>=0 && choice<Choices.Count?choice:-1;
        Search(Query);
        Center();
    }
    internal void Restore(string owner,string search){
        int next=Choices.FindIndex(m=>m.Id==owner);
        Select(next);
        Search(next>=0 || owner=="" ? search : "");
    }
    internal void Center()=>Offset=Math.Max(0,Selected)/Limit*Limit;
    internal void Scroll(int delta)=>Offset=Math.Clamp(Offset+delta*Limit,0,Math.Max(0,(Choices.Count-1)/Limit*Limit));
}

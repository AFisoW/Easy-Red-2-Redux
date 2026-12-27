using System;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;
namespace Redux.Settings;

public sealed partial class Window
{
    readonly System.Collections.Generic.Dictionary<string,Location> bookmarks=new();
    [HideFromIl2Cpp] void Remember(){
        if(filter.Query.Length!=0 || index<0||index>=groups.Count)return;
        var current=groups[index];
        var location=new Location(current.Id,current.Rows[0].Section,page);
        bookmarks[current.Owner]=location;
        if(filter.Selected<0)bookmarks[""]=location;
    }
    [HideFromIl2Cpp] void RestorePage(string owner){
        if(filter.Query.Length!=0 || !bookmarks.TryGetValue(owner,out var loc))return;
        int target=groups.FindIndex(g=>g.Id==loc.Id && g.Rows[0].Section==loc.Section);
        if(target<0)return;
        index=target;page=Math.Clamp(loc.Page,0,(groups[index].Rows.Count-1)/7);
    }
    [HideFromIl2Cpp] void Choose(int choice){
        Remember();
        filter.Select(choice);
        index=page=0;
        RestorePage(filter.Selected<0?"":filter.Choices[filter.Selected].Id);
        hovered=null;
        picking=false;
        status=filter.Label+"   /   "+groups.Count+" sections. Quick controls save immediately.";
    }
    [HideFromIl2Cpp] void DrawPicker(){
        float x=365,w=410+extra;
        int n=filter.Choices.Count;
        bool more=n>ModFilter.Limit;
        int rows=filter.End-filter.Offset;
        float bottom=110+rows*38;
        var area=R(x-4,62,w+8,bottom-62+(more?46:4));
        if(wheel!=0 && area.Contains(mouse)){
            if(more)filter.Scroll(Math.Sign(wheel));
            return;
        }
        Box(area,Gold);
        Box(R(x-3,63,w+6,bottom-64+(more?46:4)),Ink);
        if(Button(x,68,w,37,"All mods  ("+n+")",filter.Selected<0)){Choose(-1);return;}
        for(int i=filter.Offset;i<filter.End;i++){
            int y=110+(i-filter.Offset)*38;
            var option=filter.Choices[i];
            var r=R(x,y,w,35);
            bool over=r.Contains(mouse),active=i==filter.Selected;
            Box(r,over?Hover:Tile);
            Text(R(x+12,y,w-24,35),option.Label,option.Label.Length>53?12:15,active?Gold:White,true);
            if(over){
                Box(R(10,590,912+extra,175),Rail);
                style.wordWrap=true;
                Text(R(26,599,877+extra,77),option.Label,15,White,true);
                Text(R(26,676,877+extra,77),option.Id,14,Muted);
                style.wordWrap=false;
                if(click){click=false;Choose(i);return;}
            }
        }
        if(more){
            if(Button(x,bottom+3,105,36,"<  Prev")){filter.Scroll(-1);return;}
            if(Button(x+w-105,bottom+3,105,36,"Next  >")){filter.Scroll(1);return;}
            Text(R(x+110,bottom+3,w-220,36),$"{filter.Offset+1} - {filter.End}  /  {n}",14,Muted,true,true);
        }
        if(click){click=false;picking=false;}
    }
    [HideFromIl2Cpp] void MoveMod(int step){
        if(filter.Selected>=0){
            int next=filter.Selected+step;
            if(next>=0 && next<filter.Choices.Count)Choose(next);
            return;
        }
        int i=index;
        while(i>=0 && i<groups.Count && groups[i].Owner==groups[index].Owner)i+=step;
        if(i<0 || i>=groups.Count)return;
        while(i>0 && groups[i-1].Owner==groups[i].Owner)i--;
        Remember();index=i;page=0;RestorePage(groups[i].Owner);
    }
}

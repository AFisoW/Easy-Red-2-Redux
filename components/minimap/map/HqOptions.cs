namespace ER2.ReduxMinimap;
internal readonly record struct HqOptions(bool Enabled,bool Routes,bool Arrows,bool Callsigns,bool Roles,
    bool RoleColors,bool Zones,bool Objectives,bool Artillery,bool Danger,bool Smoke,bool Outlines,bool Fill,bool Labels,
    bool WaypointRoutes,bool WaypointPips,bool HighlightOwn,bool OwnNoSignal){
    internal bool Bends=>Enabled&&Routes&&Arrows&&WaypointRoutes;
    internal bool Pips=>Bends&&WaypointPips;
    internal bool Offline(int link)=>link==0&&Bends&&OwnNoSignal;
    internal bool Squads=>Enabled&&Routes&&(Arrows||Callsigns||Roles);
    internal bool Boundaries=>Enabled&&Zones&&Objectives&&(Outlines||Fill);
    internal bool Markers=>Enabled&&Zones&&(Artillery||Danger||Smoke)&&(Outlines||Fill||Labels);
    internal bool Visible=>Squads||Boundaries||Markers;
    internal bool Show(string kind)=>Markers&&(kind switch{"ARTY"=>Artillery,"HOT"=>Danger,"SMK"=>Smoke,_=>false});
    internal string Tag(string name,string role,bool own=false){
        if(!Squads)return "";
        string initial=Callsigns&&!string.IsNullOrEmpty(name)?(own&&HighlightOwn?"YOU":name[..1]):"";
        if(!Roles||string.IsNullOrEmpty(role))return initial;
        return initial.Length==0?role:initial+" "+role;
    }
}

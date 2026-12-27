namespace ER2.ReduxMinimap;
internal static class TerrainProfiles
{
    // Match the existing normalized cache key. No pixel readback or config writes.
    internal static float Blend(string key,bool automatic,float manual,bool hasOverlay)
    {
        if(!hasOverlay)return 0;
        if(!automatic)return Palette.Bound(manual,0,1,0);
        return key switch {
            "cassino" => 1f,
            "iwojima" => 1f,
            _ => 0f
        };
    }
    // A warm multiplier on the two pale Cassino backgrounds only.
    internal static (float R,float G,float B) Tint(string key,bool automatic)=>
        automatic && key=="cassino" ? (.87f,.83f,.72f) : (1f,1f,1f);
    internal static bool TopoOnly(string vanilla,string topo)=>
        string.IsNullOrEmpty(vanilla) && !string.IsNullOrEmpty(topo);
}

using System;
namespace ER2.ReduxMinimap;
internal static class SupplyKind {
 internal const int Ammo=0,Mines=1,Grenades=2,Repair=3;
 // Match the tactical map even when the prefab and its contents disagree.
 internal static int Resolve(string icon,string prefab,string content,bool empty){
    int visual=Identify(icon);
    if(visual>=0)return visual;
    int item=Identify(content);
    if(item==Mines||item==Grenades)return item;
    int kind=Identify(prefab);
    return kind<0 && empty && string.IsNullOrEmpty(icon)?Ammo:kind;
 }
 internal static int Identify(string name){
    var s=(name??"").ToLowerInvariant().Replace("_","").Replace(" ","").Replace("-","");
    if(s.Contains("repair")||s.Contains("wrench"))return Repair;
    if(s.Contains("mine")&&!s.Contains("mineral"))return Mines;
    if(s.Contains("grenad")||s.Contains("granat")||s.Contains("bombhand"))return Grenades;
    if(s.Contains("ammo")||s.Contains("munition")||s.Contains("bullet")||s.StartsWith("iconmag"))return Ammo;
    return -1;
 }
}

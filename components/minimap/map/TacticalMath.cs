using System;
namespace ER2.ReduxMinimap;
internal static class TacticalMath {
 internal static (float x,float y) Project(float x,float z,float cx,float cz,float zoom,float sin,float cos,float size){
    float a=(x-cx)*zoom,b=(z-cz)*zoom;
    return (size*.5f+a*cos-b*sin,size*.5f+a*sin+b*cos);
 }
 internal static bool InFrame(float x,float y,float size,bool circle){
    if(!(x>=0&&y>=0&&x<size&&y<size))return false;
    float r=size*.5f;
    return !circle||(x-r)*(x-r)+(y-r)*(y-r)<=r*r;
 }
 internal static bool ValidBend(float firstSquared,float lastSquared)=>
    float.IsFinite(firstSquared)&&float.IsFinite(lastSquared)&&firstSquared>.01f&&lastSquared>.01f;
 internal static bool Allowed(int local,int side,int link,bool data)=>local is 0 or 1 && side==local && link is 1 or 2 or 3 && data;
}

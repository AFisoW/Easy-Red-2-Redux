using System;
namespace ER2.ReduxMinimap;
internal readonly record struct Palette(float Contrast,float Saturation,float Gain)
{
    internal bool Neutral=>Contrast==1 && Saturation==1 && Gain==1;
    internal static float Bound(float value,float min,float max,float fallback=1)=>float.IsFinite(value)?Math.Clamp(value,min,max):fallback;
    static byte Byte(float value)=>(byte)Math.Clamp((int)(value+.5f),0,255);
    internal byte[] Apply(byte[] rgba){
        if(Neutral)return rgba;
        float offset=127.5f*(1-Contrast)*Gain;
        float color=Saturation*Contrast*Gain,gray=(1-Saturation)*Contrast*Gain;
        for(int i=0;i<rgba.Length;i+=4){
            float r=rgba[i],g=rgba[i+1],b=rgba[i+2];
            float bias=offset+gray*(.2126f*r+.7152f*g+.0722f*b);
            rgba[i]=Byte(bias+color*r);rgba[i+1]=Byte(bias+color*g);rgba[i+2]=Byte(bias+color*b);
        }
        return rgba;
    }
}

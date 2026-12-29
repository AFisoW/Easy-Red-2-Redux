using System;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;

namespace ReduxCombat;
public sealed partial class Overlay
{
    readonly CardStack cards=new();
    int cardTotal;
    static float CardDuration=>Math.Clamp(Plugin.Duration.Value,.5f,30f);
    GUIStyle title,detail,metres;
    sealed class Layout
    {
        public Report Key;
        public int Width,Font;
        public string Name,Weapon,Distance;
        public bool Cross,Range,ShowWeapon;
    }
    readonly Layout[] cache={new(),new(),new()};
    [HideFromIl2Cpp]
    static string Detail(Shot h)
    {
        var label=Clean(Names.Detail(h),60);
        if(label.Length>0)return label;
        return h.Kind switch {
            Cause.Rifle=>"Gunshot", Cause.Tank=>"Tank", Cause.Aircraft=>"Aircraft",
            Cause.Blast=>"Explosion", Cause.Grenade=>"Grenade", Cause.Blade=>"Melee",
            Cause.Road=>"Roadkill", Cause.Fire=>"Fire", _=>"Kill confirmed"
        };
    }
    [HideFromIl2Cpp]
    static string Fit(GUIStyle style,string value,float pixels)
    {
        if(value.Length==0 || style.CalcSize(new GUIContent(value)).x<=pixels)return value;
        int n=value.Length;
        while(n>0){
            n--;
            if(n>0 && char.IsHighSurrogate(value[n-1]))n--;
            string clipped=value.Substring(0,n)+"…";
            if(style.CalcSize(new GUIContent(clipped)).x<=pixels)return clipped;
        }
        return "";
    }
    [HideFromIl2Cpp]
    static void WriteCard(Rect box,string value,GUIStyle style,Color color,float alpha)
    {
        if(value.Length==0)return;
        GUI.color=new Color(0,0,0,.92f*alpha);
        GUI.Label(new Rect(box.x+1,box.y+1,box.width,box.height),value,style);
        GUI.color=new Color(color.r,color.g,color.b,alpha);
        GUI.Label(box,value,style);
    }
    [HideFromIl2Cpp]
    void DrawCards(double now,float scale)
    {
        if(title==null){
            title=new GUIStyle(shadow); title.fontStyle=FontStyle.Bold;
            detail=new GUIStyle(shadow);
            metres=new GUIStyle(shadow); metres.alignment=TextAnchor.MiddleRight;
        }
        int font=Math.Max(11,Mathf.RoundToInt(19*scale));
        if(title.fontSize!=font){
            title.fontSize=font;
            detail.fontSize=Math.Max(10,Mathf.RoundToInt(15*scale));
            metres.fontSize=Math.Max(10,Mathf.RoundToInt(16*scale));
        }
        int width=Math.Min(Mathf.RoundToInt(372*scale),Mathf.RoundToInt(Screen.width*.92f));
        float height=Mathf.Round(54*scale),step=height+Mathf.Round(4*scale);
        float left=Mathf.Round((Screen.width-width)*.5f);
        float bottom=Mathf.Round(Screen.height*Math.Clamp(Plugin.Bottom.Value,.72f,.95f));
        float life=CardDuration;
        float fadeIn=Math.Clamp(Plugin.FadeIn.Value,0,life*.5f),fadeOut=Math.Clamp(Plugin.FadeOut.Value,0,life*.5f);
        for(int i=0;i<cards.Count;i++){
            var c=cards[i];var r=c.Event;var h=r.Hit;
            float alpha=CardStack.Alpha(now-c.Start,life,fadeIn,fadeOut);
            if(alpha<=0)continue;
            float y=bottom-height-(cards.Count-1-i)*step;
            var l=cache[i];
            bool cross=Plugin.Headshots.Value && h.Head;
            bool range=Plugin.Distance.Value && h.Range.HasValue;
            float indent=(cross?68:44)*scale;
            float room=width-indent-(range?86:12)*scale;
            if(l.Key!=r || l.Width!=width || l.Font!=font || l.Range!=range || l.Cross!=cross || l.ShowWeapon!=Plugin.Weapon.Value){
                var display=Display(r.Victim);
                string tag=r.Victim.RankTag==null?null:" "+Clean(r.Victim.RankTag,int.MaxValue);
                l.Name=tag!=null && display.EndsWith(tag,StringComparison.Ordinal)
                    ? RankFit.Fit(display,tag,s=>title.CalcSize(new GUIContent(s)).x<=room)
                    : Fit(title,display,room);
                l.Weapon=Plugin.Weapon.Value?Fit(detail,Detail(h),room):"";
                l.Distance=range?h.Range.Value.ToString()+" m":"";
                l.Width=width;l.Font=font;l.Key=r;l.Cross=cross;l.Range=range;l.ShowWeapon=Plugin.Weapon.Value;
            }
            GUI.color=new Color(0,0,0,Mathf.Clamp01(Plugin.CardAlpha.Value)*alpha);
            GUI.DrawTexture(new Rect(left,y,width,height),Texture2D.whiteTexture);
            GUI.color=new Color(1f,.82f,.38f,alpha*.85f);
            GUI.DrawTexture(new Rect(left,y+5*scale,Mathf.Max(1,Mathf.Round(2*scale)),height-10*scale),Texture2D.whiteTexture);
            GUI.color=new Color(1,1,1,alpha);
            if(icons!=null){
                GUI.DrawTexture(new Rect(left+10*scale,y+15*scale,24*scale,24*scale),icons[(int)h.Kind]);
                if(l.Cross)GUI.DrawTexture(new Rect(left+38*scale,y+16*scale,22*scale,22*scale),icons[(int)Cause.Head]);
            }
            bool two=l.Weapon.Length>0;
            WriteCard(new Rect(left+indent,y+(two?3*scale:0),room,two?26*scale:height),l.Name,title,new Color(1,.34f,.31f),alpha);
            if(two)WriteCard(new Rect(left+indent,y+27*scale,room,22*scale),l.Weapon,detail,Color.white,alpha);
            if(range)WriteCard(new Rect(left+width-84*scale,y,72*scale,height),l.Distance,metres,new Color(.87f,.9f,.93f),alpha);
        }
    }
}

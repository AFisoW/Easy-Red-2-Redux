using System;
using System.Collections.Generic;
using UnityEngine;
using Il2CppInterop.Runtime.Attributes;
namespace ReduxCombat;
public sealed partial class Overlay : MonoBehaviour
{
    public Overlay(IntPtr p):base(p){}
    sealed class Line
    {
        public double At;
        public string A,B,Weapon,PlainA,PlainB;
        public Cause Kind;
        public bool Head;
        public float Wa,Wb,Wc;
        public int Font;
    }
    readonly List<Report> results=new();
    readonly List<Line> lines=new();
    Texture2D[] icons;
    GUIStyle text,shadow;
    double nextStats, nextTick;
    long battle;
    bool hidden;
    int previous=-1,localCount,rejected;
    public void Awake(){try{icons=Icons.Create();}catch(Exception e){Plugin.Error(e);}}
    public void OnDestroy(){
        if(icons!=null)foreach(var t in icons)if(t!=null)UnityEngine.Object.Destroy(t);
        Plugin.Events.Clear();
    }
    [HideFromIl2Cpp]
    static string Clean(string input,int max)
    {
        if(string.IsNullOrWhiteSpace(input))return "";
        var s=input.Replace('<','‹').Replace('>','›').Replace('\n',' ').Replace('\r',' ').Replace('\t',' ').Replace("(Clone)","").Trim();
        if(s.Length<=max)return s;
        return s.Substring(0,char.IsHighSurrogate(s[max-1])?max-1:max)+"…";
    }
    [HideFromIl2Cpp]
    static string Display(Person p)
    {
        if(p.Id==0)return "";
        string name=Clean(p.Name,p.RankTag==null?24:int.MaxValue);
        if(p.RankTag!=null){
            string tag=" "+Clean(p.RankTag,int.MaxValue);
            if(name.EndsWith(tag,StringComparison.Ordinal))
                name=RankFit.Fit(name,tag,s=>s.Length<=24);
        }
        return name.Length>0?name:p.Local?"Du":"Soldat";
    }
    [HideFromIl2Cpp]
    void Add(Report r,string a,string d,string player)
    {
        var h=r.Hit;
        var left=Display(h.From); var right=Display(r.Victim);
        var label=Clean(Names.Detail(h),21);
        var victimColor=Side.Color(r.Victim,a,d,player);
        if(h.From.Local && victimColor=="#FFFFFF"){
            var rel=Hooks.Compare(player,r.Victim.Faction);
            if(rel==Relation.Enemy)victimColor="#FF3838";
            if(rel==Relation.Ally)victimColor="#338CFF";
        }
        var line=new Line{At=r.When,Kind=h.Kind,Head=h.Head,PlainA=left,PlainB=right,
            Weapon=label.Length==0?"":"["+label+"]",
            A=$"<color={Side.Color(h.From,a,d,player)}>{left}</color>",
            B=$"<color={victimColor}>{right}</color>"};
        lines.Add(line);
        Hooks.sent++;
        if(h.From.Id==0)Hooks.unknown++;
        if(Plugin.DebugLog.Value && Hooks.sent<=30)
            Plugin.Logger.LogInfo($"#{Hooks.sent} via={h.Via??"none"} cause={h.Kind} source={h.From.Id!=0} local={h.From.Local} head={h.Head} weapon={line.Weapon} teamColors={Side.Color(h.From,a,d,player)}/{victimColor}");
    }
    Channels? lastMode;
    public void Update()
    {
        var now=Plugin.Now;
        Plugin.Live.Poll(now);
        var selected=Plugin.Mode;
        if(lastMode!=selected){
            lastMode=selected;
            if(!selected.Feed)lines.Clear();
            if(!selected.Cards)cards.Clear();
            if(!selected.Active){Plugin.Events.Clear();results.Clear();}
            Plugin.Logger.LogInfo($"Live channels feed={selected.Feed} cards={selected.Cards}");
        }
        if(!selected.Active){hidden=true;return;}
        if(now<nextTick)return;
        nextTick=now+.04;
        try{
            var b=BattleManager.GetCurrentBattleData();
            long id=b?.Pointer.ToInt64()??0;
            if(id!=battle){
                if(battle!=0){Plugin.Events.Clear();lines.Clear();cards.Clear();}
                battle=id;
            }
            hidden=id==0 || Pause.IsPaused();
            Plugin.Events.Flush(now,results);
            if(results.Count>0 && id!=0){
                string a=b.GetInvadersFaction(),d=b.GetDefendersFaction(),player=BattleManager.PlayerFaction;
                var mode=Plugin.Mode;
                foreach(var r in results){
                    if(mode.Feed)Add(r,a,d,player);
                    if(!mode.Cards || !r.Hit.From.Local)continue;
                    var decision=mode.Decide(r,a,d,player,Hooks.Compare);
                    localCount++;
                    if(Plugin.DebugLog.Value && localCount<=150)
                        Plugin.Logger.LogInfo($"Local #{localCount} result={decision} source={r.Hit.From.Faction} target={r.Victim.Faction} atHit={r.Hit.TargetFaction} player={player} teams={a}/{d} cause={r.Hit.Kind} via={r.Hit.Via} weapon={!string.IsNullOrWhiteSpace(Names.Detail(r.Hit))}");
                    if(decision!=Decision.Enemy){rejected++;continue;}
                    {
                        cards.Push(r,now,Plugin.MaxCards.Value);
                        cardTotal++;
                        if(Plugin.DebugLog.Value && cardTotal<=40)
                            Plugin.Logger.LogInfo($"Card #{cardTotal} cause={r.Hit.Kind} head={r.Hit.Head} range={r.Hit.Range?.ToString()??"-"} via={r.Hit.Via}");
                    }
                }
            }
            if(!Plugin.Cards.Value)cards.Clear();
            if(!Plugin.Feed.Value)lines.Clear();
            cards.Tick(now,CardDuration,Plugin.MaxCards.Value);
            int cap=Math.Clamp(Plugin.Limit.Value,1,12);
            float life=Math.Clamp(Plugin.Lifetime.Value,.5f,30f);
            while(lines.Count>cap || lines.Count>0 && now-lines[0].At>=life)lines.RemoveAt(0);
            if(Plugin.DebugLog.Value && id!=0 && now>=nextStats && previous!=Hooks.gameKillCalls+Hooks.kills+Hooks.parts+Hooks.bullets+Hooks.signals+Hooks.blasts){
                previous=Hooks.gameKillCalls+Hooks.kills+Hooks.parts+Hooks.bullets+Hooks.signals+Hooks.blasts;
                nextStats=now+15;
                Plugin.Logger.LogInfo($"Totals bullet={Hooks.bullets} feedback={Hooks.signals} part={Hooks.parts} blast={Hooks.blasts} killCalls={Hooks.kills} duplicate={Hooks.duplicates} feedRows={Hooks.sent} cards={cardTotal} noSource={Hooks.unknown} local={localCount} rejected={rejected} gameKillCalls={Hooks.gameKillCalls} battle={id!=0}");
            }
        }catch(Exception e){Plugin.Error(e);}
    }
    [HideFromIl2Cpp]
    float Width(string s)=>s.Length==0?0:Mathf.Ceil(text.CalcSize(new GUIContent(s)).x)+2;
    [HideFromIl2Cpp]
    void Label(float x,float y,float width,float height,string plain,string colored,float alpha)
    {
        if(width==0)return;
        GUI.color=new Color(0,0,0,alpha*.95f);
        GUI.Label(new Rect(x+1,y+1,width,height),plain,shadow);
        GUI.color=new Color(1,1,1,alpha);
        GUI.Label(new Rect(x,y,width,height),colored,text);
    }
    public void OnGUI()
    {
        if(hidden || (lines.Count==0 && cards.Count==0) || Event.current.type!=EventType.Repaint)return;
        var prior=GUI.color; var content=GUI.contentColor;
        try{
            GUI.contentColor=Color.white;
            if(text==null){
                text=new GUIStyle(GUI.skin.label);
                text.alignment=TextAnchor.MiddleLeft;
                text.richText=true; text.wordWrap=false;
                text.normal.textColor=Color.white;
                text.padding.left=text.padding.right=text.padding.top=text.padding.bottom=0;
                shadow=new GUIStyle(text);shadow.richText=false;
            }
            var now=Plugin.Now;
            float scale=Math.Clamp(Screen.height/1080f,.65f,3.8f);
            int font=Math.Max(10,Mathf.RoundToInt(Math.Clamp(Plugin.Font.Value,12,30)*scale));
            if(text.fontSize!=font){text.fontSize=font;shadow.fontSize=font;}
            float leftInset=Math.Clamp(Plugin.Left.Value*scale,0,Screen.width*.25f);
            float top=Math.Clamp(Plugin.Top.Value*scale,0,Screen.height*.5f);
            float gap=Mathf.Round(font*.4f),size=Mathf.Round(font*1.04f),height=Mathf.Round(font*1.6f);
            float life=Math.Clamp(Plugin.Lifetime.Value,.5f,30f),fade=Math.Clamp(Plugin.Fade.Value,0,life);
            foreach(var l in lines){
                float alpha=fade==0?1:Mathf.Clamp01((float)(life-(now-l.At))/fade);
                if(l.Font!=font){
                    l.Wa=Width(l.PlainA);l.Wb=Width(l.PlainB);l.Wc=Width(l.Weapon);l.Font=font;
                }
                float total=gap*3+l.Wb+size+(l.Wa>0?l.Wa+gap:0)+(l.Wc>0?l.Wc+gap:0)+(l.Head?size+gap:0);
                float x=Mathf.Round(leftInset);
                GUI.color=new Color(0,0,0,Mathf.Clamp01(Plugin.Alpha.Value)*alpha);
                GUI.DrawTexture(new Rect(x,top,total,height),Texture2D.whiteTexture);
                x+=gap;
                if(l.Wa>0){Label(x,top,l.Wa,height,l.PlainA,l.A,alpha);x+=l.Wa+gap;}
                GUI.color=new Color(1,1,1,alpha);
                float y=Mathf.Round(top+(height-size)*.5f);
                if(icons!=null)GUI.DrawTexture(new Rect(x,y,size,size),icons[(int)l.Kind]);
                x+=size+gap;
                if(l.Head){
                    if(icons!=null)GUI.DrawTexture(new Rect(x,y,size,size),icons[(int)Cause.Head]);
                    x+=size+gap;
                }
                if(l.Wc>0){Label(x,top,l.Wc,height,l.Weapon,l.Weapon,alpha);x+=l.Wc+gap;}
                Label(x,top,l.Wb,height,l.PlainB,l.B,alpha);
                top+=height+Mathf.Max(1,Mathf.Round(2*scale));
            }
            if(cards.Count>0)DrawCards(now,scale);
        }catch(Exception e){Plugin.Error(e);}
        finally{GUI.color=prior;GUI.contentColor=content;}
    }
}

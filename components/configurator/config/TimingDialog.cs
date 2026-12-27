using System;
using System.IO;
using BepInEx;
using Il2CppInterop.Runtime.Attributes;
namespace Redux.Settings;
public sealed partial class Window
{
    readonly Confirmations personal=new(Path.Combine(Paths.ConfigPath,"ReduxPersonalTiming.tsv"));
    Setting pending;
    string chosen,problem;
    bool available;
    static readonly string[] captions={"LIVE","AUTO RELOAD","NEXT MISSION","RESTART REQUIRED"};
    [HideFromIl2Cpp] void TimingDialog(){
        float x=136+extra/2;
        Box(R(0,0,932+extra,772),new UnityEngine.Color(0,0,0,.72f));
        Box(R(x,141,660,484),Rail);
        Box(R(x,141,660,3),Gold);
        Text(R(x+22,159,616,32),"Confirm when this setting takes effect",20,White,true);
        Text(R(x+22,197,616,26),groups[index].Mod+"  /  "+pending.Section,14,Muted);
        Text(R(x+22,224,616,26),pending.Label,16,Gold,true);
        Text(R(x+22,265,616,26),"Choose what you observed after changing this setting. See the legend below.",14,White);
        Text(R(x+22,291,616,26),"For example, if the change worked immediately, choose LIVE.",14,Muted);
        for(int i=0;i<4;i++){
            string mode=Confirmations.Modes[i];
            if(Button(x+22+i%2*313,333+i/2*47,302,40,captions[i],chosen==mode))chosen=mode;
        }
        Text(R(x+22,433,616,25),"Confirm saves your label across compatible updates.",14,White);
        Text(R(x+22,458,616,25),"It does not change the setting or when the mod applies it.",14,White);
        Text(R(x+22,486,616,25),pending.Unknown?"Unsure? Cancel to keep UNVERIFIED.":"Clear confirmation removes your label and restores automatic detection.",14,Muted);
        Text(R(x+22,518,616,29),problem,14,Gold);
        if(Button(x+22,565,152,38,"Cancel")){pending=null;return;}
        if(!pending.Unknown && Button(x+188,565,210,38,"Clear confirmation")){CommitTiming(null);return;}
        if(chosen!=null && Button(x+460,565,176,38,"Confirm",true))CommitTiming(chosen);
    }
    [HideFromIl2Cpp] void CommitTiming(string mode){
        try{
            personal.Save(pending,mode);
            status=mode==null?"Confirmation cleared.":"Personal timing saved: "+pending.Badge;
            pending=null;hovered=null;
        }catch(Exception e){
            problem="Could not save. Reopen F11 and check the log.";
            Plugin.Logger.LogWarning(e.Message);
        }
    }
}

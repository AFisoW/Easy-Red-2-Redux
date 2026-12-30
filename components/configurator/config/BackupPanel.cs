using System;
using System.Threading.Tasks;
using BepInEx;
using Il2CppInterop.Runtime.Attributes;
namespace Redux.Settings;
public sealed partial class Window
{
    bool backups,confirmCleanup;
    string backupMessage="";
    BackupCleanup preview;
    Task<string> recycling;
    [HideFromIl2Cpp] void RefreshBackups(){
        preview=null;
        confirmCleanup=false;
        try{preview=new BackupCleanup(Paths.ConfigPath,Plugin.Keep.Value);}
        catch(Exception e){backupMessage="Cannot scan backups. "+e.Message;}
    }
    [HideFromIl2Cpp] void DrawBackups(){
        if(recycling?.IsCompleted==true){
            backupMessage=recycling.Result;
            recycling=null;
            RefreshBackups();
        }
        Box(R(0,0,932+extra,PanelHeight),Ink);
        Box(R(0,0,932+extra,3),Gold);
        Text(R(24,7,320,26),"GobbyLab",18,Gold,true);
        Brand(24,33);
        if(Button(650+extra,8,128,32,"<  Back")){BackupBack();return;}
        if(Button(790+extra,8,116,32,Plugin.Key.Value+"   Close")){Close();return;}
        float x=48+extra/2;
        if(restoreView){DrawRestore(x);return;}
        Text(R(x,115,830,42),"Backup Management",24,White,true);
        Text(R(x,165,830,34),"Each saved change to an existing mod configuration creates a backup.",16,Muted);
        Box(R(x,224,836,74),Rail);
        Text(R(x+18,238,400,44),"Keep latest backups per configuration",17,White,true);
        var help="Cleanup only runs when you confirm. Active configurations are never moved.";
        int keep=Plugin.Keep.Value,i=0;
        foreach(int n in BackupCleanup.Retention){
            float left=x+448+i++*75;
            if(R(left,241,66,40).Contains(mouse))help=n==1?"Keep only the newest backup per file when you confirm cleanup.":"Save the retention setting now. This does not start cleanup.";
            if(Button(left,241,66,40,n.ToString(),keep==n)&&!confirmCleanup&&recycling==null&&n!=keep){
                try{writer.Apply(Plugin.KeepRow,n);backupMessage="Retention saved.";RefreshBackups();}
                catch(Exception e){backupMessage="Could not save retention. "+e.Message;}
                return;
            }
        }
        int count=preview?.Candidates.Count??0;
        Text(R(x,325,830,38),preview==null?"Preview unavailable":$"Recognized: {preview.Total}      Keep: {preview.Total-count}      Older backups: {count}",18,Gold,true);
        Text(R(x,366,830,35),"Only recognized Redux backups of existing configuration files are included.",16,Muted);
        if(recycling!=null)Text(R(x,450,830,42),"Moving backups to the Windows Recycle Bin…",18,Gold,true);
        else if(confirmCleanup){
            Text(R(x,435,830,40),$"Move {count} older backups to the Windows Recycle Bin?",19,White,true);
            if(Button(x,492,180,44,"Cancel")){confirmCleanup=false;return;}
            if(Button(x+198,492,286,44,"Move to Recycle Bin",true)){
                confirmCleanup=false;
                try{
                    if(Plugin.Keep.Value!=preview.Keep){RefreshBackups();backupMessage="Retention changed. Review the new preview.";return;}
                    recycling=Recycle.Start(preview);backupMessage="";
                }catch(Exception e){backupMessage="Cannot start cleanup. "+e.Message;}
                return;
            }
        }else{
            if(R(x,450,245,44).Contains(mouse))help="Review the count before confirming. Files that cannot be recycled stay in place.";
            if(count>0){
                if(Button(x,450,245,44,"Clean Up Backups",true)){confirmCleanup=true;return;}
            }else Text(R(x,450,245,44),"No backups to move",16,Muted);
            if(Button(x+266,450,150,44,"Refresh")){RefreshBackups();return;}
            if(R(x+438,450,398,44).Contains(mouse))help="Choose a configuration and a saved time. Review before replacing the entire file.";
            if(preview?.Versions.Count>0){
                if(Button(x+438,450,398,44,"Restore Configuration",true)){OpenRestore();return;}
            }else Text(R(x+438,450,398,44),"No configurations to restore",16,Muted,false,true);
        }
        Text(R(x,595,830,44),backupMessage,16,Gold,true);
        Text(R(x,725,830,40),help,16,Muted);
        Text(R(x,767,830,40),"There is no permanent delete fallback. Restore recycled files from Windows.",15,Muted);
    }
}

using System;
using System.IO;
using System.Linq;
using System.Globalization;
using Il2CppInterop.Runtime.Attributes;
using BepInEx;
namespace Redux.Settings;

public sealed partial class Window
{
    const int RestoreRows=BackupCleanup.RowsPerPage;
    bool restoreView;
    string[] restoreFiles,restoreNames;
    int diffPage,configPage,timePage,chosenFile=-1;
    Saver.RestorePlan restorePlan;

    [HideFromIl2Cpp] void ResetRestore(){
        restoreView=false;restorePlan=null;chosenFile=-1;configPage=timePage=0;
        restoreFiles=restoreNames=null;
    }
    [HideFromIl2Cpp] void BackupBack(){
        if(restorePlan!=null){restorePlan=null;return;}
        if(chosenFile>=0){chosenFile=-1;backupMessage="";return;}
        if(restoreView){ResetRestore();return;}
        if(confirmCleanup){confirmCleanup=false;return;}
        backups=false;
    }
    [HideFromIl2Cpp] string BackupTitle(string path){
        if(string.Equals(path,Plugin.KeepRow.File.ConfigFilePath,StringComparison.OrdinalIgnoreCase))return "Redux Control Center";
        foreach(var group in filter.All)
            if(group.Rows.Any(r=>r.File!=null&&string.Equals(r.File.ConfigFilePath,path,StringComparison.OrdinalIgnoreCase)))return group.Mod;
        return Path.GetFileNameWithoutExtension(path);
    }
    [HideFromIl2Cpp] void OpenRestore(){
        ResetRestore();
        backupMessage="";
        RefreshBackups();
        if(preview==null||preview.Versions.Count==0)return;
        writer.Register(Plugin.KeepRow.File);
        restoreFiles=preview.Versions.Keys.OrderBy(BackupTitle,StringComparer.OrdinalIgnoreCase).ToArray();
        restoreNames=restoreFiles.Select(BackupTitle).ToArray();
        restoreView=true;
    }
    [HideFromIl2Cpp] string BackupTime(FileInfo item)=>
        DateTime.ParseExact(item.Directory.Name,"yyyyMMdd-HHmmss-fff",CultureInfo.InvariantCulture).ToString("yyyy-MM-dd   HH:mm:ss.fff",CultureInfo.InvariantCulture);
    [HideFromIl2Cpp] void DrawRestore(float x){
        bool times=chosenFile>=0;
        string target=times?restoreFiles[chosenFile]:null;
        Text(R(x,92,830,42),"Restore Configuration",24,White,true);
        if(restorePlan!=null){
            var differences=restorePlan.Differences;
            const int perPage=6;
            int lastDiff=Math.Max(0,(differences.Length-1)/perPage);
            diffPage=BackupCleanup.ScrollPage(diffPage,wheel,lastDiff);
            Text(R(x,143,476,34),restoreNames[chosenFile],19,Gold,true);
            Text(R(x+480,143,356,34),"Backup   "+BackupTime(restorePlan.Source),16,White,true);
            Text(R(x,177,836,28),Path.GetRelativePath(Paths.ConfigPath,target),15,Muted);
            Text(R(x+12,214,380,30),"Setting changes ("+differences.Length+")",15,Muted,true);
            Text(R(x+402,214,188,30),"Current",15,Muted,true,true);
            Text(R(x+638,214,188,30),"After restore",15,Gold,true,true);
            string detail="Use the mouse wheel to change pages. Hover over a row to see its values.";
            if(differences.Length==0)
                Text(R(x,278,836,40),"No setting values differ. Restoring still replaces the entire file.",16,Muted);
            for(int j=0;j<perPage;j++){
                int i=diffPage*perPage+j;
                if(i>=differences.Length)break;
                var diff=differences[i];
                float y=250+j*54;
                var bounds=R(x,y,836,50);
                bool over=bounds.Contains(mouse);
                Box(bounds,over?Hover:Rail);
                Text(R(x+12,y+1,378,26),diff.Label,16,White,true);
                Text(R(x+12,y+25,378,22),diff.Section+(diff.Note==""?"":"   /   "+diff.Note),13,Muted);
                Text(R(x+402,y,188,50),diff.Current,15,White,true,true);
                Text(R(x+596,y,36,50),"→",18,Muted,true,true);
                Text(R(x+638,y,188,50),diff.Restored,15,Gold,true,true);
                if(over)detail=diff.Label+"    "+diff.Current+"  →  "+diff.Restored;
            }
            if(lastDiff>0){
                if(diffPage>0&&Button(x,581,140,34,"<  Previous"))diffPage--;
                Text(R(x+145,581,100,34),$"{diffPage+1} / {lastDiff+1}",16,Muted,false,true);
                if(diffPage<lastDiff&&Button(x+250,581,140,34,"Next  >"))diffPage++;
            }
            Text(R(x,623,836,30),detail,14,Muted);
            Text(R(x,662,836,34),"Replace the entire configuration? Your current file will be backed up first.",17,White,true);
            Text(R(x,700,835,32),"Restart Easy Red 2 after restoring to apply all settings.",15,Muted);
            if(Button(x,757,186,46,"Cancel")){BackupBack();return;}
            if(Button(x+490,757,346,46,"Back Up and Restore",true)){
                try{
                    writer.Restore(restorePlan);
                    history.Forget(target);
                    backupMessage="Restored. Previous file backed up. Restart Easy Red 2 to apply all settings.";
                }catch(Exception e){
                    Plugin.Logger.LogWarning(e.ToString());
                    backupMessage="Restore stopped. "+e.Message;
                }
                ResetRestore();RefreshBackups();
            }
            return;
        }
        var versions=times?preview.Versions[target]:null;
        int n=times?versions.Count:restoreFiles.Length;
        int last=(n-1)/RestoreRows;
        int current=BackupCleanup.ScrollPage(times?timePage:configPage,wheel,last);
        Text(R(x,137,835,32),times?"Choose a backup for "+restoreNames[chosenFile]:"Choose a configuration",17,Gold,true);
        Text(R(x,170,835,32),times?Path.GetRelativePath(Paths.ConfigPath,target):"Only configurations with recognized backups are shown.",15,Muted);
        for(int j=0;j<RestoreRows;j++){
            int i=current*RestoreRows+j;
            if(i>=n)break;
            float y=218+j*56;
            var bounds=R(x,y,836,51);
            bool over=bounds.Contains(mouse);
            Box(bounds,over?Hover:Rail);
            if(times){
                var item=versions[i];
                Text(R(x+14,y,370,51),BackupTime(item),17,White,true);
                Text(R(x+398,y,258,51),(i==0?"Latest     ":"")+item.Length.ToString("N0")+" bytes",15,Muted);
            }else{
                var file=restoreFiles[i];
                Text(R(x+14,y+1,614,25),restoreNames[i],16,White,true);
                Text(R(x+14,y+24,652,24),Path.GetRelativePath(Paths.ConfigPath,file),14,Muted);
            }
            int amount=times?0:preview.Versions[restoreFiles[i]].Count;
            Text(R(x+674,y,152,51),times?"Review  >":amount+(amount==1?" backup  >":" backups  >"),15,Gold,true,true);
            if(click&&over){
                click=false;backupMessage="";
                if(!times){chosenFile=i;timePage=0;}
                else try{
                    diffPage=0;
                    restorePlan=writer.Preview(target,versions[i],filter.All.SelectMany(g=>g.Rows)
                        .Concat(new[]{Plugin.ToggleRow,Plugin.LayoutRow,Plugin.KeepRow}));
                }
                catch(Exception e){backupMessage=e.Message;Plugin.Logger.LogWarning(e.Message);}
                return;
            }
        }
        if(last>0){
            if(current>0&&Button(x,681,144,36,"<  Previous"))current--;
            Text(R(x+151,681,100,36),$"{current+1} / {last+1}",16,Muted,false,true);
            if(current<last&&Button(x+259,681,144,36,"Next  >"))current++;
            if(times)timePage=current;else configPage=current;
        }
        Text(R(x,732,836,35),backupMessage,15,Gold,true);
        Text(R(x,781,836,36),(times?"Newest first. Select a time to review.":"Select a row to see its backups.")+(last>0?" Mouse wheel changes pages.":"")+" Esc goes back.",15,Muted);
    }
}

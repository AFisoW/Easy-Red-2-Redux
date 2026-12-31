using ER2PersonalModpack.QoL;
using UnityEngine;
using BepInEx.Configuration;
using System.Reflection;
int checks=0;
void Check(bool v){if(!v)throw new Exception("Test failed "+(checks+1));checks++;}
string name="Hans Günther Seidel", nick="AF is short on Water";
foreach(var suffix in new[]{""," [Vet II • Scout]"," (Veteran II)"}){
    foreach(bool r in new[]{true,false})
    foreach(bool s in new[]{true,false})
    foreach(bool n in new[]{true,false}){
        var p=new NamePolicy(true,r,s,n);
        Check(p.Primary(name+suffix,nick,true)==(s?(r?nick:name)+suffix:suffix.TrimStart()));
        Check(p.Secondary(nick,nick)==(n?nick:""));
        Check(p.Primary(name+suffix,nick,false)==(r?nick:name)+suffix);
        Check(p.Primary(name+suffix,"",true)==name+suffix);
        Check((p with {Enabled=false}).Primary(name+suffix,nick,true)==name+suffix);
    }
}
Check(NamePolicy.Clean(" <b>Ü🐦\n")=="‹b›Ü🐦");
Check(NamePolicy.Clean(new string('a',39)+"🐦abc").EndsWith("🐦…"));
var cfg=new ConfigFile();
PlayerNames.Configure(cfg);PlayerNames.Install(new HarmonyLib.Harmony());
var pc=PlayerController.currentController;
var local=pc.ControlledCharacter;
var other=new Soldier{name_surname=name+" [Vet II]"};
var sync=other.soldierSyncher=new SyncSoldier{soldier=other,controlled_by_player=true};
sync.Controller.NickName=nick;
pc.cursorSoldiers.Add(new CursorSoldierData{soldier=other});
string CombatEvent(Soldier s)=>PlayerNames.EventName(s,s.name_surname);
Check(CombatEvent(local)=="Local");
Check(CombatEvent(other)==nick+" [Vet II]");
string Draw(string t){
    PlayerNames.Tick(0);
    void Call(string method,params object[] args)=>typeof(PlayerNames).GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,args);
    Call("Begin");
    var a=new object[]{new Rect(),t};Call("Outline",a);Call("AfterOutline");Call("End");return (string)a[1];
}
Check(Draw(other.name_surname)==nick+" [Vet II]");
Check(Draw(nick)=="");
Check(Draw("Unrelated")=="Unrelated");
cfg.settings["ShowSoldierNameLabels"].Value=false;
Check(Draw(other.name_surname)=="[Vet II]");
Check(CombatEvent(other)==nick+" [Vet II]");
cfg.settings["ShowSteamNameLabels"].Value=true;
Check(Draw(nick)==nick);
cfg.settings["ShowSoldierNameLabels"].Value=true;
var second=new Soldier{name_surname="Second"};
second.soldierSyncher=new SyncSoldier{soldier=second,controlled_by_player=true};
second.soldierSyncher.Controller.NickName=nick;
second.soldierSyncher.Controller.ActorNumber=2;
pc.cursorSoldiers.Add(new CursorSoldierData{soldier=second});
Check(Draw(nick)==nick);
Check(CombatEvent(second)==nick);
second.soldierSyncher.Controller.NickName="New";
Check(CombatEvent(second)=="New");
sync.Controller.IsInactive=true;
Check(CombatEvent(other)==other.name_surname);
sync.Controller.IsInactive=false;sync.controlled_by_player=false;
Check(CombatEvent(other)==other.name_surname);
Check(Draw(other.name_surname)==other.name_surname);
sync.controlled_by_player=true;sync.soldier=second;
Check(CombatEvent(other)==other.name_surname);
sync.soldier=other;
pc.cursorSoldiers.Clear();
Check(Draw(other.name_surname)==other.name_surname);
cfg.settings["EnablePlayerNames"].Value=false;
Check(CombatEvent(other)==other.name_surname);
PlayerNames.Stop();
Redeploy.Configure(cfg);
var option=cfg.settings["ShowRedeployButton"];
Check(option.Value);
void Frame(float t,int expected,bool click=false){
 Time.unscaledTime=t;GUI.count=0;GUI.click=click;GUI.depth=123;
 Redeploy.Tick(t);Redeploy.Draw();
 Check(GUI.count==expected && GUI.depth==123);
}
var gui=PlayerGUI.instance;
pc.ControlledCharacter=new Soldier();
Frame(1,0,true);
RespawnPanel.GUIenabled=true;Frame(2,0,true);
RespawnPanel.GUIenabled=false;RespawnPanel.InRespawningView=true;
Frame(2.5f,0,true);Frame(2.9f,0,true);
RespawnPanel.GUIenabled=true;
pc.ControlledCharacter.IsAlive=true;Frame(3,0,true);
pc.ControlledCharacter.IsAlive=false;Frame(3.2f,0,true);
RespawnPanel.GUIenabled=false;Frame(4,1);
Check(GUI.last.x+GUI.last.width/2==Screen.width/2 && GUI.last.y>0 && GUI.last.y+GUI.last.height<Screen.height);
option.Value=false;Frame(5,0,true);
option.Value=true;Frame(6,1);
Pause.paused=true;Frame(7,0,true);Pause.paused=false;
RespawnPanel.IsFactionSelectionOpen=true;Frame(8,0,true);RespawnPanel.IsFactionSelectionOpen=false;
Frame(9,1);
pc.ControlledCharacter.IsAlive=true;Redeploy.Press();
Check(gui.calls==0);
pc.ControlledCharacter=null!;
Frame(10,1,true);Frame(10.1f,0,true);Check(gui.calls==1);
// A stale members flag can outlast the old 1.5 second cooldown.
Frame(12,0,true);Frame(30,0,true);Check(gui.calls==1);
option.Value=false;Frame(31,0);option.Value=true;Frame(32,0,true);
RespawnPanel.InRespawningView=false;Frame(33,0);
pc.ControlledCharacter=new Soldier{IsAlive=true};Frame(34,0);
PlayerGUI.selection=true;Frame(35,0,true);
pc.ControlledCharacter.IsAlive=false;
RespawnPanel.GUIenabled=true;Frame(36,0,true);
RespawnPanel.GUIenabled=false;Frame(37,1);
Redeploy.BeginMemberSpawn();
GUI.count=0;GUI.click=true;Redeploy.Draw();Check(GUI.count==0);
Frame(38,0,true);PlayerGUI.selection=false;
RespawnPanel.InRespawningView=true;Frame(50,0,true);Check(gui.calls==1);
pc.ControlledCharacter.IsAlive=true;Frame(51,0);
pc.ControlledCharacter.IsAlive=false;Frame(52,1);
PlayerController.transition=true;Frame(53,0,true);
PlayerController.transition=false;
SquadSoldierLabel.pendingSpawnSoldier=new Soldier();Frame(54,0,true);
SquadSoldierLabel.pendingSpawnSoldier=null;Frame(60,0,true);
PlayerGUI.instance=new PlayerGUI();Frame(61,1);
option.Value=false;Frame(62,0,true);option.Value=true;Frame(63,1,true);
Check(PlayerGUI.instance.calls==1);
Redeploy.Stop();Frame(64,0,true);Check(gui.calls==1);
Console.WriteLine($"PASS {checks} checks (managed simulated game objects)");

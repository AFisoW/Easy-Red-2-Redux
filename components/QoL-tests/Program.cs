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
string Event(Soldier s)=>PlayerNames.EventName(s,s.name_surname);
Check(Event(local)=="Local");
Check(Event(other)==nick+" [Vet II]");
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
Check(Event(other)==nick+" [Vet II]");
cfg.settings["ShowSteamNameLabels"].Value=true;
Check(Draw(nick)==nick);
cfg.settings["ShowSoldierNameLabels"].Value=true;
var second=new Soldier{name_surname="Second"};
second.soldierSyncher=new SyncSoldier{soldier=second,controlled_by_player=true};
second.soldierSyncher.Controller.NickName=nick;
second.soldierSyncher.Controller.ActorNumber=2;
pc.cursorSoldiers.Add(new CursorSoldierData{soldier=second});
Check(Draw(nick)==nick);
Check(Event(second)==nick);
second.soldierSyncher.Controller.NickName="New";
Check(Event(second)=="New");
sync.Controller.IsInactive=true;
Check(Event(other)==other.name_surname);
sync.Controller.IsInactive=false;sync.controlled_by_player=false;
Check(Event(other)==other.name_surname);
Check(Draw(other.name_surname)==other.name_surname);
sync.controlled_by_player=true;sync.soldier=second;
Check(Event(other)==other.name_surname);
sync.soldier=other;
pc.cursorSoldiers.Clear();
Check(Draw(other.name_surname)==other.name_surname);
cfg.settings["EnablePlayerNames"].Value=false;
Check(Event(other)==other.name_surname);
PlayerNames.Stop();
Console.WriteLine($"PASS {checks} checks (managed simulated game objects)");

using ReduxCombat;
using System;
using System.Collections.Generic;
int n=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name); Console.WriteLine($"PASS {++n} {name}");}
var tag=RankFit.Tag("Hans [Vet II]", "AF is short on Water [Vet II]");
Check(tag==" [Vet II]","preserve BH tag");
Check(RankFit.Fit("AF is short on Water"+tag,tag,x=>x.Length<=24)=="AF is short on… [Vet II]","shorten name before tag");
Check(RankFit.Tag("Hans","Kev [Vet II]")==null,"nickname is not a rank");
Check(RankFit.Tag("Hans (Veteran II)","Kev (Veteran II)")==" (Veteran II)","parentheses");
Check(RankFit.Fit("a🐦bc"+tag,tag,x=>x.Length<=12)=="a… [Vet II]","Unicode");
Check(RankFit.Fit("Long [Vet II • Scout]"," [Vet II • Scout]",x=>x.Length<=10)=="[Vet II]","priority on small cards");
var t=new Timeline();
var output=new List<Report>();
var a=new Person(1,"A","ATK",false); var v=new Person(2,"B","DEF",false);
var shot=new Shot(a,Cause.Rifle,"M1",false,"bullet");
t.Hit(2,shot,0); t.Flush(.3,output); Check(output.Count==0,"wound only");
t.Death(v,1); t.Flush(1.2,output);Check(output.Count==1 && output[0].Hit.From.Id==0,"stale damage");
t.Clear(); t.Death(v,2); t.Hit(2,shot,2.01); t.Flush(2.07,output); Check(output.Count==0,"defer");
Check(!t.Death(v,2.13),"sync dedup");t.Flush(2.2,output);Check(output.Count==1 && output[0].Hit==shot,"postfix after death");
t.Flush(3,output);Check(output.Count==0,"emit once");
t.Clear();t.Hit(2,new(default,Cause.Rifle,null,true,"part"),4); t.Hit(2,shot,4.01);t.Death(v,4.02);t.Flush(4.3,output);
Check(output[0].Hit.Head && output[0].Hit.From.Id==1 && output[0].Hit.Label=="M1","merge head");
t.Clear();t.Hit(2,shot,1);t.Hit(2,new(new(3,"C","ATK",false),Cause.Grenade,null,false,"blast"),1.01); t.Death(v,1.02);t.Flush(1.3,output);
Check(output[0].Hit.From.Id==3 && output[0].Hit.Label==null,"new attacker");
t.Clear();t.Death(v,1);t.Clear();t.Flush(2,output);Check(output.Count==0,"map change");
Check(Side.Color(a,"atk","def","ATK")=="#338CFF","attacker");
Check(Side.Color(v,"atk","def","ATK")=="#FF3838","defender");
Check(Side.Color(v with {Local=true},"atk","def","ATK")=="#FFD261","gold");
Check(Side.Color(v,"x","y","x")=="#FFFFFF","unresolved");
t.Clear();for(int i=1;i<=2000;i++){t.Hit(i,shot,2); t.Death(v with {Id=i},2);}
t.Flush(2.3,output); Check(output.Count==2000,"2000 simultaneous events");
t.Flush(10,output);Check(t.Death(v,11),"reused identity");
t.Clear(); t.Hit(2,shot,4);t.Death(v,4.01);t.Hit(2,shot with {From=a with {Id=5}},4.03);t.Flush(4.3,output);
Check(output[0].Hit.From.Id==1,"late different shooter ignored");

Check(Side.Color(v,"atk","def","DEF")=="#338CFF","defending ally blue");
Check(Side.Color(a,"atk","def","def")=="#FF3838","attacking enemy red");
Check(Side.Color(a,"atk","def",null)=="#FFFFFF","no local faction");
Check(Side.Color(v,"atk","def","spectator")=="#FFFFFF","spectator");
Check(Side.Color(a,"atk",null,"atk")=="#FFFFFF","missing defense");
Check(Side.Color(v with {Local=true},"atk","def","def")=="#FFD261","gold on defense");
foreach(bool reverse in new[]{true,false}){
 t.Clear();
 var tank=new Shot(a,Cause.Tank,null,false,"signal");
 var rifle=shot with {Head=true,Label="Mosin Nagant M38"};
 t.Hit(2,reverse?tank:rifle,5);t.Hit(2,reverse?rifle:tank,5.01);t.Death(v,5.02);t.Flush(5.3,output);
 var h=output[0].Hit;
 Check(h.Kind==Cause.Tank && h.Head && h.Label==null,"tank headshot without weapon, reverse="+reverse);
}
t.Clear(); t.Hit(2,shot,5);t.Death(v,5.02);t.Flush(5.3,output);
Check(output[0].Hit.Label=="M1","foot weapon preserved");
var local=a with {Local=true};
var mine=new Report(v,shot with {From=local,Range=278},10);
var deck=new CardStack();
foreach(bool feed in new[]{true,false})foreach(bool cards in new[]{true,false}){
    var channels=new Channels(feed,cards);
    Check(channels.Active==(feed||cards) && channels.Feed==feed &&
        channels.Accept(mine,"ATK","DEF","atk")==cards,$"feed={feed},cards={cards}");
}
var both=new Channels(true,true);
bool Eligible(Report r)=>both.Accept(r,"ATK","DEF","ATK");
Check(!Eligible(new(v,shot,10)),"AI");
Check(!Eligible(mine with {Victim=v with {Faction="ATK"}}),"team");
Check(!Eligible(mine with {Victim=v with {Faction="atk"}}),"team lower case");
Check(!Eligible(mine with {Victim=v with {Local=true}}),"own victim");
Check(!Eligible(mine with {Victim=v with {Id=local.Id}}),"same pointer");
Check(!Eligible(mine with {Victim=v with {Faction="Civilian"}}),"civilian");
Check(!Eligible(mine with {Victim=v with {Faction=null}}),"no faction");
Check(!Eligible(mine with {Hit=default}),"missing source");
Check(!both.Accept(mine,"ATK","DEF","DEF"),"player side changed");
Check(both.Accept(mine,"DEF","ATK","ATK"),"defense");
Check(!both.Accept(mine,"ATK","ATK","ATK"),"ambiguous mission");
for(int i=1;i<=12;i++)deck.Push(mine with {Victim=v with {Id=100+i}},10,3);
Check(deck.Count==3 && deck[0].Event.Victim.Id==110 && deck[2].Event.Victim.Id==112,"last three in order");
deck.Tick(14,4);Check(deck.Count==0,"no backlog");
deck.Push(mine,14,1);deck.Push(mine,15,1);Check(deck.Count==1 && deck[0].Start==15,"custom max");
deck.Clear();Check(deck.Count==0,"map change clears cards");
Check(CardStack.Metres(3,4,12)==13,"3D");
Check(CardStack.Metres(0,0,0)==null && CardStack.Metres(float.NaN,3,2)==null,"no bogus range");
Check(CardStack.Metres(12.5f,0,0)==13,"whole metres");
Check(Math.Abs(CardStack.Alpha(.075,4,.15f,.5f)-.5)<.001,"fade in");
Check(CardStack.Alpha(3.75,4,.15f,.5f)==.5f,"fade out");
Check(CardStack.Alpha(1,4,0,0)==1,"no fades");
t.Clear(); t.Hit(v.Id,mine.Hit with {Kind=Cause.Tank,VehicleName="T-34"},1);
t.Hit(v.Id,new(default,Cause.Rifle,null,true,"part"),1.01);t.Death(v,1.02); t.Death(v,1.03);t.Flush(1.3,output);
Check(output.Count==1 && Eligible(output[0]) && output[0].Hit.Range==278 && output[0].Hit.Head && output[0].Hit.VehicleName=="T-34" && output[0].Hit.Label==null,"tank, range, head, feed weapon suppressed, no duplicate");
t.Clear();t.Hit(v.Id,mine.Hit,1);t.Hit(v.Id,shot with {From=new(5,"AI","ATK",false)},1.12);t.Death(v,1.13);t.Flush(1.4,output);
Check(!Eligible(output[0]) && output[0].Hit.Range==null,"different shooter finishes");
t.Clear();t.Hit(v.Id,mine.Hit,1);t.Death(v,2);t.Flush(2.4,output);Check(!Eligible(output[0]),"stale hit no card");
Relation Native(string x,string y)=>y switch{"DEF2"=>Relation.Enemy,"ATK2"=>Relation.Ally,_=>Relation.Unknown};
var variant=mine with {Victim=v with {Faction="DEF2"}};
Check(both.Decide(variant,"ATK","DEF","ATK",Native)==Decision.Enemy,"native enemy outside two exact strings");
Check(both.Decide(variant,"ATK","DEF","ATK",null)==Decision.Unknown,"fail closed without game result");
Check(both.Decide(mine with {Victim=v with {Faction="ATK2"}},"ATK","DEF","ATK",Native)==Decision.Team,"native ally outside two exact strings");
Check(both.Decide(mine with {Hit=mine.Hit with {TargetFaction="ATK2"}},"ATK","DEF","ATK",Native)==Decision.Conflict,"conflicting target rejected");
Check(both.Decide(mine with {Victim=v with {Faction="Unknown"}},"ATK","DEF","ATK",Native)==Decision.Unknown,"unknown not guessed");
foreach(var first in new[]{true,false}){
    var plane=mine.Hit with {Kind=Cause.Aircraft,VehicleName="Plane",TargetFaction="DEF"};
    var splash=new Shot(default,Cause.Blast,null,false,"damage");
    t.Clear();t.Hit(2,first?plane:splash,1);t.Hit(2,first?splash:plane,1.01);t.Death(v with {Faction=null},1.02);t.Flush(1.3,output);
    Check(Eligible(output[0]) && output[0].Hit.Kind==Cause.Aircraft && output[0].Hit.Range==278,"aircraft blast plus early target, reverse="+first);
}
var signal=mine.Hit with {Kind=Cause.Unknown,Label=null,HeldGun="Mosin",Via="signal"};
var part=new Shot(default,Cause.Rifle,null,false,"part");
foreach(var first in new[]{true,false}){
    t.Clear();t.Hit(2,first?signal:part,1);t.Hit(2,first?part:signal,1.01);t.Death(v,1.02);t.Flush(1.3,output);
    Check(output[0].Hit.Label=="Mosin" && Eligible(output[0]),"gun restored with confirmed projectile, reverse="+first);
}
t.Clear();t.Hit(2,signal,1);t.Hit(2,new(default,Cause.Grenade,null,false,"blast"),1.01);t.Death(v,1.02);t.Flush(1.3,output);
Check(output[0].Hit.Label==null,"no inventory weapon for grenade");
t.Clear();t.Hit(2,mine.Hit,1);t.Death(v,1.01);t.Hit(2,part,1.09);t.Flush(1.3,output);
Check(Eligible(output[0]),"late anonymous damage after death");
t.Clear();t.Hit(2,mine.Hit with {TargetFaction="ATK"},1);t.Death(v with {Faction=""},1.01);t.Flush(1.3,output);
Check(!Eligible(output[0]),"friendly hit fallback still rejected");

Check(Names.Display("M1918A2 BAR","bar_123")=="M1918A2 BAR","in-game name preferred");
Check(Names.Display("Gun","BAR (Clone)")=="BAR","generic display replaced");
Check(Names.Display(null,"bar_variant(Clone)")=="bar variant","readable identifier fallback");
Check(Names.Display("Gun",null)==null,"no invented gun");
foreach(var reverse in new[]{true,false}){
    var bomb=new Shot(default,Cause.Aircraft,null,false,"part",VehicleName:"Ju 87");
    var responsible=mine.Hit with {Kind=Cause.Blast,Label=null,VehicleName=null};
    t.Clear();t.Hit(2,reverse?bomb:responsible,1);t.Hit(2,reverse?responsible:bomb,1.01);
    t.Death(v,1.02);t.Flush(1.3,output);
    Check(Names.Detail(output[0].Hit)=="Ju 87" && Eligible(output[0]),"dropper plus shooter, reverse="+reverse);
    t.Clear();t.Hit(2,bomb,1);t.Death(v,1.01);t.Flush(1.3,output);
    Check(!Eligible(output[0]) && Names.Detail(output[0].Hit)=="Ju 87","plane alone cannot prove player");
}
t.Clear();t.Hit(2,mine.Hit,1);
t.Hit(2,mine.Hit with {From=mine.Hit.From with {Name=null,Local=false}},1.01);
t.Death(v,1.02);t.Flush(1.3,output);
Check(Eligible(output[0]) && output[0].Hit.From.Name==mine.Hit.From.Name,"same shooter partial snapshot");
Check(Names.Detail(shot with {Kind=Cause.Tank,VehicleName="Panther"})=="Panther","tank, no infantry weapon");
Check(Names.Detail(shot with {Kind=Cause.Aircraft})==null,"no aircraft inferred from gun");

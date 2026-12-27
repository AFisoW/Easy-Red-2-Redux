using ER2.ReduxMinimap;
using System;
const string u="Ussr_allies", j="Japan_axis",g="Germany_axis";
int n=0;
void Check(string actual,string expected){
 if(actual!=expected)throw new Exception($"{actual} instead of {expected}");
 n++;
}
foreach(char point in "ABCD"){
 foreach(bool captured in new[]{false,true}){
  string owner=MarkerSide.ScriptOwner("",u,captured,u,j);
  Check(MarkerSide.Resolve(owner,u,j,u),captured?"blue":"red");
  Check(MarkerSide.Resolve(owner,u,j,j),captured?"red":"blue");
 }
}
Check(MarkerSide.Resolve(u,g,u,g),"red");
Check(MarkerSide.Resolve(u,g,u,u),"blue");
Check(MarkerSide.Resolve(u,g,u,"Unknown"),"white");
Check(MarkerSide.ScriptOwner(null,j,false,u,j),u);
Check(MarkerSide.ScriptOwner(j,u,true,u,j),j);
Check(MarkerSide.ScriptOwner(null,"Unknown",false,u,j),null);
Check(MarkerSide.ScriptOwner(null,"ussr_ALLIES",false,u,j),j);
foreach(char point in "ABCD"){
    float filled=point=='A'||point=='B'?1f:0f;
    Check(MarkerSide.ScriptDisplay("red","blue",filled,0f),filled==1?"blue":"red");
    Check(MarkerSide.ScriptDisplay("blue","red",filled,0f),filled==1?"red":"blue");
}
Check(MarkerSide.ScriptDisplay("red","blue",.5f,.5f),"red");
Check(MarkerSide.ScriptDisplay("red","blue",float.NaN,1f),"blue");
Check(MarkerSide.ScriptDisplay("red","blue",0f,1f),"red");
Check(MarkerSide.ScriptDisplay("red","blue",float.NaN,float.NaN),"red");
Check(MarkerSide.ScriptDisplay("white","red",1,1),"white");
Check(MarkerSide.ScriptDisplay("red","neutral",1,1),"red");
foreach(var (start,held) in new[]{("red","blue"),("blue","red")}){
    Check(MarkerSide.ScriptDisplay(start,held,.9849f,.99f),start);
    Check(MarkerSide.ScriptDisplay(start,held,.985f,.99f),held);
    Check(MarkerSide.ScriptDisplay(start,held,.99f,.99f),held);
    Check(MarkerSide.ScriptDisplay(start,held,0f,.99f),start);
    Check(MarkerSide.ScriptDisplay(start,held,float.NaN,.99f),held);
}
Console.WriteLine($"{n} checks passed");
if(args.Length>0){
    int total=0,changed=0;
    foreach(var line in System.IO.File.ReadLines(args[0])){
        if(!line.Contains("Objective details:"))continue;
        foreach(var entry in line.Split('|')){
            string Field(string key)=>entry.Split(key+"=")[1].Split(' ')[0];
            float Value(string key)=>float.Parse(Field(key).Replace(',','.'),System.Globalization.CultureInfo.InvariantCulture);
            var tint=Field("slotTint");
            if(tint=="-")tint=Field("taskTint");
            var result=MarkerSide.ScriptDisplay(Field("map"),tint,Value("target"),Value("progress"));
            if(result!=Field("map"))changed++;
            total++;
        }
    }
    Console.WriteLine($"Log replay: {changed}/{total} changed");
}
void Verify(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
byte[] pixel={255,30,10,57};
Verify(new Palette(1,1,1).Apply((byte[])pixel.Clone()).AsSpan().SequenceEqual(pixel),"neutral");
var mono=new Palette(1,0,1).Apply((byte[])pixel.Clone());
Verify(mono[0]==mono[1] && mono[1]==mono[2] && mono[3]==57,"desaturate, preserve alpha");
Verify(new Palette(0,1,1).Apply((byte[])pixel.Clone())[1]==128,"zero contrast");
Verify(new Palette(1,1,2).Apply((byte[])pixel.Clone()).AsSpan().SequenceEqual(new byte[]{255,60,20,57}),"gain and clipping");
Verify(Palette.Bound(float.NaN,0,2,.55f)==.55f && Palette.Bound(3,0,2)==2,"bad values");
Verify(SupplyKind.Identify("Items/Anti_Tank_Mine")==1,"mine");
Verify(SupplyKind.Identify("handGrenade")==2,"grenade");
Verify(SupplyKind.Identify("RepairStation")==3,"repair");
Verify(SupplyKind.Identify("Refill_Ammo")==0,"ammo");
Verify(SupplyKind.Identify("unrecognized")==-1,"unknown");
Verify(SupplyKind.Resolve("icon_at_mine_white","GrenadeBoxJAP_Refill","grenade_jap",false)==1,"Iwo Jima map icon overrides contents");
Verify(SupplyKind.Resolve("icon_grenade_ger_white","GrenadeBoxGER_LW_Refill","grenade_ger_m43",false)==2,"Budapest grenade");
Verify(SupplyKind.Resolve("icon_mag_mg42_white","AmmoBox_Refill",null,true)==0,"MG magazine");
Verify(SupplyKind.Resolve("icon_panzerfaust_white","PanzerfaustCrate_G_LOD","panzerfaust60_g",false)==-1,"unclassified native icon");
Verify(SupplyKind.Resolve(null,"AmmoBox","AT_mine",false)==1,"contents fallback");
Verify(TacticalMath.Project(15,20,10,20,2,0,1,100)==(60,50),"east");
Verify(TacticalMath.Project(15,20,10,20,2,1,0,100)==(50,60),"east rotating 90");
Verify(TacticalMath.Project(10,25,10,20,2,1,0,100)==(40,50),"north rotating 90");
Verify(TacticalMath.Project(10,20,10,20,10,0,-1,300)==(150,150),"center zoom");
Verify(TacticalMath.Allowed(0,0,1,true)&&TacticalMath.Allowed(1,1,3,true),"friendly HQ");
Verify(!TacticalMath.Allowed(1,0,1,true)&&!TacticalMath.Allowed(-1,-1,2,true),"no other side");
Verify(!TacticalMath.Allowed(1,1,0,true)&&!TacticalMath.Allowed(1,1,1,false)&&!TacticalMath.Allowed(1,1,4,true),"missing signal/data and spectator");
var tmp=System.IO.Path.GetTempFileName();
try{
 Verify(LayerRevision.Stamp(tmp)=="","empty startup layer");
 System.IO.File.WriteAllText(tmp,"a");string stamp=LayerRevision.Stamp(tmp);
 Verify(stamp!=""&&stamp==LayerRevision.Stamp(tmp),"delayed startup layer");
 System.IO.File.AppendAllText(tmp,"b");Verify(stamp!=LayerRevision.Stamp(tmp),"updated layer");
}finally{System.IO.File.Delete(tmp);}
for(int bits=0;bits<262144;bits++){
    bool B(int bit)=>(bits&(1<<bit))!=0;
    var o=new HqOptions(B(0),B(1),B(2),B(3),B(4),B(5),B(6),B(7),B(8),B(9),B(10),B(11),B(12),B(13),B(14),B(15),B(16),B(17));
    bool units=B(0)&&B(1),zones=B(0)&&B(6),paint=B(11)||B(12);
    bool dogleg=units&&B(2)&&B(14);
    if(o.Bends!=dogleg||o.Pips!=(dogleg&&B(15))||o.Offline(0)!=(dogleg&&B(17))||o.Offline(1)||o.Offline(4)||o.Tag("Alpha","",true)!=(units&&B(3)?B(16)?"YOU":"A":""))throw new Exception("Waypoint policy "+bits);
    string text=units?((B(3)?"A ":"")+(B(4)?"PUSH":"")).Trim():"";
    bool anyZone=false;
    int kindBit=8;
    foreach(var key in new[]{"ARTY","HOT","SMK"}){
        bool expected=zones&&B(kindBit++)&&(paint||B(13));
        if(o.Show(key)!=expected)throw new Exception(key+" "+bits);
        anyZone|=expected;
    }
    bool target=zones&&B(7)&&paint;
    bool route=units&&(B(2)||text.Length>0);
    if(o.Tag("Alpha","PUSH")!=text||o.Boundaries!=target||o.Markers!=anyZone||o.Squads!=route||o.Visible!=(target||route||anyZone))
        throw new Exception("Invalid HQ visibility "+bits);
}
Verify(true,"all 262144 HQ switch combinations");
foreach(string key in new[]{"iwojima","cassino","budapest","unknown",""}){
    foreach(float setting in new[]{0f,.3f,1f}){
        Verify(TerrainProfiles.Blend(key,true,setting,true)==((key=="iwojima"||key=="cassino")?1f:0f),"map profile "+key);
        Verify(TerrainProfiles.Blend(key,false,setting,true)==setting,"manual "+key);
        Verify(TerrainProfiles.Blend(key,true,setting,false)==0 && TerrainProfiles.Blend(key,false,setting,false)==0,"missing topo "+key);
    }
}
Verify(TerrainProfiles.TopoOnly(null,"topo.png") && TerrainProfiles.TopoOnly("","topo.png") && !TerrainProfiles.TopoOnly(null,null) && !TerrainProfiles.TopoOnly("base.png","topo.png"),"topo as sole base");
Verify(TerrainProfiles.Blend("iwojima",false,float.NaN,true)==0,"invalid manual blend");

Verify(TerrainProfiles.Tint("cassino",true)==(.87f,.83f,.72f),"only warm Cassino");
foreach(var mapKey in new[]{"iwojima","budapest","hoth","cassino","other"}){
    Verify(TerrainProfiles.Tint(mapKey,false)==(1f,1f,1f),"neutral manual "+mapKey);
    if(mapKey!="cassino")Verify(TerrainProfiles.Tint(mapKey,true)==(1f,1f,1f),"neutral automatic "+mapKey);
}
Verify(TacticalMath.InFrame(0,0,100,false)&&!TacticalMath.InFrame(0,0,100,true)&&TacticalMath.InFrame(50,50,100,true),"mask bounds");
Verify(!TacticalMath.ValidBend(float.NaN,90)&&!TacticalMath.ValidBend(100,0)&&TacticalMath.ValidBend(20,40),"waypoint validity");

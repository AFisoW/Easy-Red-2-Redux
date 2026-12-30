using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Redux.Settings;
using BepInEx.Configuration;
void Check(bool test,string name){if(!test)throw new Exception(name);Console.WriteLine("PASS "+name);}
{
    string dirRestore=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
    var backupsDir=Path.Combine(dirRestore,"ReduxBackups");
    Directory.CreateDirectory(dirRestore);
    try{
        string main=Path.Combine(dirRestore,"Alpha.cfg"),pair=Path.Combine(dirRestore,"Other.cfg");
        var primaryCfg=new ConfigFile(main,true);
        var keyA=primaryCfg.Bind("Options","Count",3,new ConfigDescription("",new AcceptableValueRange<int>(1,20)));
        var keyB=primaryCfg.Bind("Options","Enabled",true);
        var secondCfg=new ConfigFile(main,false){SaveOnConfigSet=false};
        var keyC=secondCfg.Bind("Options","Count",3);
        var otherCfg=new ConfigFile(pair,true);
        var keyD=otherCfg.Bind("Options","Amount",1);
        var store=new Saver(backupsDir);
        store.Register(secondCfg);
        var undo=new History();
        byte[] earliest=File.ReadAllBytes(main);
        undo.Commit(store,Extras.Bind(primaryCfg,keyA.Definition),8);
        undo.Commit(store,Extras.Bind(primaryCfg,keyB.Definition),false);
        undo.Commit(store,Extras.Bind(otherCfg,keyD.Definition),5);
        var before=File.ReadAllBytes(main);
        var otherBefore=File.ReadAllBytes(pair);
        List<FileInfo> ListBackups()=>new BackupCleanup(dirRestore,5).Versions[main];
        var versions=ListBackups();
        Check(versions.Count==2&&File.ReadAllBytes(versions.Last().FullName).SequenceEqual(earliest),"all versions newest first");
        void Refuse(Action run,string label){
            try{run();throw new Exception("accepted "+label);}
            catch(IOException){}catch(InvalidDataException){}
            Check(before.SequenceEqual(File.ReadAllBytes(main)),label);
        }
        Refuse(()=>store.Review(main,new BackupCleanup(dirRestore,5).Versions[pair][0]),"foreign backup rejected");
        var old=store.Review(main,versions.Last());
        var fog=Extras.Bind(primaryCfg,keyB.Definition);
        fog.Label="Fog";
        Saver.RestorePlan PreviewFile(FileInfo f)=>store.Preview(main,f,new[]{fog});
        var proposed=PreviewFile(versions.Last());
        Check(proposed.Differences.Length==2&&proposed.Differences.Any(d=>d.Label=="Fog"&&d.Current=="OFF"&&d.Restored=="ON"),"preview shows friendly label and OFF to ON");
        Check(proposed.Differences.Single(d=>d.Label=="Count").Current=="8"&&proposed.Differences.Single(d=>d.Label=="Count").Restored=="3","typed numerical comparison and duplicate suppression");
        Check(PreviewFile(versions.First()).Differences.Single().Label=="Fog","unchanged settings omitted");
        Check(keyA.Value==8&&!keyB.Value&&before.SequenceEqual(File.ReadAllBytes(main))&&ListBackups().Count==2,"preview does not mutate live or saved settings");
        primaryCfg.SaveOnConfigSet=false;
        keyA.Value=12;
        Refuse(()=>store.Restore(proposed),"concurrent live edit detected before restore");
        keyA.Value=8;
        primaryCfg.SaveOnConfigSet=true;
        Check(before.SequenceEqual(File.ReadAllBytes(main))&&ListBackups().Count==2,"review and cancel are read only");
        File.AppendAllText(main,"# concurrent change");
        try{store.Restore(old);throw new Exception("missed concurrent change");}catch(IOException){}
        Check(File.ReadAllText(main).EndsWith("# concurrent change")&&ListBackups().Count==2,"external edit protected");
        File.WriteAllBytes(main,before);
        var stale=store.Review(main,versions.First());
        File.AppendAllText(versions.First().FullName,"# modified");
        Refuse(()=>store.Restore(stale),"backup changed after preview");
        store.Restore(old);
        undo.Forget(main);
        Check(undo.Count==1&&otherBefore.SequenceEqual(File.ReadAllBytes(pair)),"only restored configuration leaves undo history");
        Check(earliest.SequenceEqual(File.ReadAllBytes(main))&&keyA.Value==3&&keyB.Value&&keyC.Value==3,"byte-exact full restore with live copies");
        Check(primaryCfg.SaveOnConfigSet&&!secondCfg.SaveOnConfigSet,"autosave restored after reload");
        Check(ListBackups().Count==3&&File.ReadAllBytes(ListBackups()[0].FullName).SequenceEqual(before),"previous state backed up first");
        var next=new Saver(backupsDir);
        next.Register(primaryCfg);
        next.Restore(next.Review(main,ListBackups()[0]));
        Check(before.SequenceEqual(File.ReadAllBytes(main))&&keyA.Value==8&&!keyB.Value,"previous state restorable across sessions");
        Refuse(()=>next.Review(main,ListBackups().Last(x=>File.ReadAllBytes(x.FullName).SequenceEqual(before))),"already active skipped");
        void FakeBackup(string content)=>BackupCleanup.Save(backupsDir,main,System.Text.Encoding.UTF8.GetBytes(content));
        FakeBackup("[Options]\nCount = 8\nEnabled = false\n[Legacy]\nFog = true\nToken = keepPrivate");
        var unknownPreview=next.Preview(main,ListBackups()[0],new[]{fog});
        Check(unknownPreview.Differences.Length==2&&unknownPreview.Differences.Any(d=>d.Section=="Legacy"&&d.Label=="Fog"&&d.Note=="File only"&&d.Restored=="ON"),"unregistered keys have file labels");
        Check(unknownPreview.Differences.Single(d=>d.Label=="Token").Restored=="Hidden","secret values are masked");
        FakeBackup("# updated comments\n[Options]\nCount = 8\nEnabled = false");
        Check(next.Preview(main,ListBackups()[0],new[]{fog}).Differences.Length==0,"comments do not count as settings");
        FakeBackup("[Options]\nCount = 99");
        Refuse(()=>next.Restore(next.Review(main,ListBackups()[0])),"invalid range rejected");
        FakeBackup("[Options]\nCount = 5\nCount = 4");
        Refuse(()=>next.Review(main,ListBackups()[0]),"duplicate values rejected");
        FakeBackup("[Other]\nKey = 8");
        Refuse(()=>next.Restore(next.Review(main,ListBackups()[0])),"wrong schema rejected");
        FakeBackup("[Options]\nCount = 9");
        Check(next.Preview(main,ListBackups()[0],new[]{fog}).Differences.Any(d=>d.Label=="Fog"&&d.Note=="Default"&&d.Restored=="ON"),"missing setting explicitly reports default");
        next.Restore(next.Review(main,ListBackups()[0]));
        Check(keyA.Value==9&&keyB.Value,"settings introduced since backup reset to defaults");
        var active=File.ReadAllBytes(main);
        var review=next.Review(main,ListBackups()[0]);
        EventHandler veto=(_,_)=>{if(keyA.Value==8)keyA.Value=6;};
        keyA.SettingChanged+=veto;
        try{next.Restore(review);throw new Exception("rejected value accepted");}
        catch(IOException e){Check(e.Message.Contains("recovered"),"rejected reload reported");}
        finally{keyA.SettingChanged-=veto;}
        Check(active.SequenceEqual(File.ReadAllBytes(main))&&keyA.Value==9&&keyB.Value&&primaryCfg.SaveOnConfigSet,"rollback after plugin rejects restored value");
        Directory.Move(backupsDir,backupsDir+".moved");
        try{next.Restore(review);throw new Exception("missing backup accepted");}catch(IOException){}
        Check(active.SequenceEqual(File.ReadAllBytes(main)),"missing backup leaves active file intact");
    }finally{Directory.Delete(dirRestore,true);}
}
{
    string configRoot=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
    var historyDir=Path.Combine(configRoot,"ReduxBackups");
    Directory.CreateDirectory(configRoot);
    try{
        string main=Path.Combine(configRoot,"same.cfg"),other=Path.Combine(configRoot,"sub","same.cfg");
        Directory.CreateDirectory(Path.GetDirectoryName(other));
        var cfgFile=new ConfigFile(main,true);
        var amount=cfgFile.Bind("Backups","KeepLatest",BackupCleanup.DefaultKeep,new ConfigDescription("manual",new AcceptableValueList<int>(BackupCleanup.Retention)));
        Check(amount.Value==5&&BackupCleanup.Retention.SequenceEqual(new[]{1,3,5,10,20}),"retention choices with default five");
        Check(BackupCleanup.ScrollPage(0,3f,3)==1&&BackupCleanup.ScrollPage(2,-0.1f,3)==1,"one page per wheel event in either direction");
        Check(BackupCleanup.ScrollPage(0,-1,2)==0&&BackupCleanup.ScrollPage(2,1,2)==2&&BackupCleanup.ScrollPage(0,1,0)==0,"wheel stops at both ends and on single page");
        Check(BackupCleanup.ScrollPage(2,0,3)==2,"redrawing keeps current page");
        var pref=Extras.Bind(cfgFile,amount.Definition);
        var writerTest=new Saver(historyDir);
        foreach(int n in new[]{3,10,20,5,10,1,20,5})writerTest.Apply(pref,n);
        var active=File.ReadAllBytes(main);
        Check(amount.Value==5&&new BackupCleanup(configRoot,5).Total==8,"every config change backed up, retention saved");
        writerTest.Apply(pref,5);
        Check(new BackupCleanup(configRoot,5).Total==8,"no redundant backup for same value");
        File.WriteAllBytes(other,active);
        for(int i=0;i<6;i++)BackupCleanup.Save(historyDir,other,new[]{(byte)i});
        var single=new BackupCleanup(configRoot,1);
        Check(single.Candidates.Count==12&&single.Versions.Values.All(v=>v.Skip(1).All(single.Candidates.Contains)&&!single.Candidates.Contains(v[0])),"only newest per path survives keep one");
        Check(single.Versions.Values.SelectMany(v=>v).All(f=>File.Exists(f.FullName)),"choosing one does not remove any files");
        var initial=new BackupCleanup(configRoot,5);
        Check(initial.Total==14&&initial.Candidates.Count==4,"separate history for duplicate filenames");
        Check(new BackupCleanup(configRoot,3).Candidates.Count==8&&new BackupCleanup(configRoot,10).Candidates.Count==0&&new BackupCleanup(configRoot,20).Candidates.Count==0,"retention options");
        try{new BackupCleanup(configRoot,0);throw new Exception("accepted zero");}catch(ArgumentOutOfRangeException){}
        var first=initial.Candidates.First();
        var unknown=Path.Combine(first.DirectoryName,"same.cfg.000000000000.bak");
        File.WriteAllText(unknown,"unrelated");
        Directory.CreateDirectory(Path.Combine(historyDir,"other"));
        File.Copy(first.FullName,Path.Combine(historyDir,"other",first.Name));
        if(!OperatingSystem.IsWindows()){
            var fake=Path.Combine(historyDir,"20000101-123456-000");
            Directory.CreateDirectory(fake);
            File.CreateSymbolicLink(Path.Combine(fake,first.Name),main);
            Directory.CreateSymbolicLink(Path.Combine(historyDir,"20000101-123457-000"),first.DirectoryName);
            Check(Recycle.Start(initial).Result.Contains("unavailable"),"no fallback outside Windows");
        }
        Check(new BackupCleanup(configRoot,5).Total==14,"unrecognized backups and links ignored");
        Check(initial.Run(_=>false).Contains("Failed: 4")&&initial.Candidates.All(f=>File.Exists(f.FullName)),"recycle rejection preserves files");
        File.AppendAllText(first.FullName,"x");
        int attempts=0;
        var outcome=initial.Run(p=>{attempts++;if(attempts==1)throw new IOException();File.Move(p,Path.Combine(configRoot,Guid.NewGuid().ToString()));return true;});
        Check(attempts==3&&outcome.Contains("Skipped: 1")&&outcome.Contains("Failed: 1")&&outcome.Contains("Bin: 2"),"preview revalidated, thrown error isolated");
        Check(active.SequenceEqual(File.ReadAllBytes(main))&&active.SequenceEqual(File.ReadAllBytes(other))&&File.ReadAllText(unknown)=="unrelated","active files and unrelated backups intact");
        File.Move(other,other+".disabled");
        Check(new BackupCleanup(configRoot,5).Total<=8,"orphaned backups excluded");
    }finally{Directory.Delete(configRoot,true);}
}
{
    string[] labels={"Pacific 2","Pacific 2","Neutral"};
    int index=0,changes=0;
    var row=GameOption.NativeList("Color correction",()=>labels,()=>index,v=>{changes++;index=v;});
    Check(row.Editor!=null && row.Change==null,"native dropdown uses full editor without increment buttons");
    var field=row.Editor("Game menu");
    Check(field.Choices.Distinct().Count()==3 && changes==0,"duplicate native labels distinguishable on open");
    field.GameWrite(field.Current);
    Check(changes==0,"unchanged native selection does not write");
    field.GameWrite(field.Choices[1]);
    Check(index==1 && changes==1,"native selection targets exact index");
    try{field.GameWrite(field.Choices[2]);throw new Exception("stale index");}catch(InvalidOperationException){}
    Check(changes==1,"native selection changed during edit");
    field=row.Editor("Game menu");
    labels=new[]{"Neutral","Pacific 2","Pacific 2"};
    try{field.GameWrite(field.Choices[2]);throw new Exception("stale list");}catch(InvalidOperationException){}
    Check(changes==1,"reordered native options refused");
}
{
    string[] labels={"Default","B&W","➤Pacific 2","WaW","WaW"};
    int index=2,writes=0;
    string[] ids={"Default","B&W","cinematic luts_➤Pacific 2","pack_WaW","other_WaW"};
    Setting Open()=>GameOption.NativeLuts("Game menu",()=>ids[index],()=>labels,()=>index,i=>{index=i;writes++;});
    var field=Open();
    field.GameWrite(field.Current);
    Check(writes==0,"LUT open does not write");
    field.GameWrite(field.Choices[1]);
    Check(index==1,"native monochrome");
    field=Open();field.GameWrite(field.Choices[2]);
    Check(index==2,"native return to Pacific");
    field=Open();field.GameWrite(field.Choices[4]);
    Check(index==4,"native duplicate WaW label");
    field=Open();labels=labels.Reverse().ToArray();
    try{field.GameWrite(field.Choices[2]);throw new Exception("reordered LUTs");}catch(InvalidOperationException){}
    Check(writes==3,"native stale index blocked");
    try{Open();throw new Exception("missing LUT");}catch(InvalidOperationException){}
    Check(writes==3,"native wrong current blocked");
}
{
    const string pacific="cinematic luts_➤Pacific 2";
    string current=pacific;
    string[] entries={null,"",pacific,pacific,"Common","Common","B_➤Pacific 2","Normal","  "};
    int writes=0;
    var row=GameOption.LutPicker(()=>current,()=>entries,x=>{current=x;writes++;},_=>{});
    var field=row.Editor("Game menu");
    Check(field.Choices.SequenceEqual(new[]{pacific,"Common","B_➤Pacific 2","Normal"}),"LUT filters isolated invalid entries");
    Check((string)field.Current==pacific && writes==0,"LUT full external key retained");
    field.GameWrite(field.Current);
    Check(writes==0,"LUT confirm untouched");
    field.GameWrite("B_➤Pacific 2");
    Check(current=="B_➤Pacific 2" && writes==1,"LUT matching suffix keeps package identity");
    try{field.GameWrite("Normal");throw new Exception("stale LUT accepted");}catch(InvalidOperationException){}
    Check(writes==1,"LUT concurrent change refused");
    current="unknown";
    field=row.Editor("Game menu");
    field.GameWrite(field.Current);
    Check(writes==1 && current=="unknown","LUT unlisted current retained until deliberate choice");
    entries=new[]{"Normal","normal"};
    try{field.GameWrite("Normal");throw new Exception("ambiguous LUT accepted");}catch(InvalidOperationException){}
    Check(writes==1,"LUT ambiguous after open blocked");
    entries=new[]{pacific,pacific};
    try{field.GameWrite("Normal");throw new Exception("missing LUT accepted");}catch(InvalidOperationException){}
    Check(writes==1,"removed LUT blocked");
    field.GameWrite(pacific);
    Check(current==pacific && writes==2,"return to unique installed LUT");
    current=null;
    field=row.Editor("Game menu");field.GameWrite(field.Current);
    Check(writes==2 && current==null,"empty default never written");
    entries=Array.Empty<string>();
    try{row.Editor("Game menu");throw new Exception("empty list accepted");}catch(InvalidOperationException){}
    Check(writes==2,"empty LUT list safe");
}
{
    string item="Mic A";
    string[] list={"Mic A","Mic B"};
    int writes=0;
    var row=GameOption.Picker("Test",()=>item,()=>list,x=>{item=x;writes++;});
    var field=row.Editor("General");
    Check(writes==0 && (string)field.Current=="Mic A","open with selected device");
    field.GameWrite("Mic A");
    Check(writes==0,"unchanged choice no write");
    list=new[]{"Mic A","Mic C"};
    try{field.GameWrite("Mic B");throw new Exception("accepted missing device");}catch(InvalidOperationException){}
    Check(writes==0,"removed device blocked");
    list=new[]{"Mic B","Mic A"};
    field.GameWrite("Mic B");
    Check(writes==1 && item=="Mic B","device by name after reorder");
    try{field.GameWrite("Mic A");throw new Exception("accepted stale editor");}catch(InvalidOperationException){}
    Check(writes==1,"concurrent change blocked");
    list=new[]{"Mic B","Mic B"};
    try{row.Editor("General");throw new Exception("duplicate");}catch(InvalidOperationException){}
    Check(writes==1,"ambiguous names blocked");
    var range=new GameRange(.01f,.3f,100,false);
    float live=.05f;
    var numeric=range.Row("Test",()=>live,x=>live=x).Editor("General");
    Check(EditLogic.Slider(numeric) && (float)numeric.Current==5,"observed scale used");
    numeric.GameWrite(7.5f);
    Check(live==.075f,"scale conversion on apply");
    try{numeric.GameWrite(10f);throw new Exception("stale edit");}catch(InvalidOperationException){}
    Check(live==.075f,"stale range change refused");
    Check(!new GameRange(10,0,1,true).Valid && !new GameRange(0,10,0,false).Valid,"invalid metadata refused");
    Check(!new GameRange(1,10,1,true).Contains(4.5f) && !range.Contains(1),"invalid steps and range refused");
}
{
    int saves=0;
    float live=.142036f;
    var row=GameOption.Percent("Shake",()=>live,v=>live=v,()=>true,()=>saves++);
    var field=row.Editor("Gameplay");
    Check(EditLogic.Slider(field) && field.Min==0 && field.Max==100,"game percent uses full editor slider");
    GameOption.SavePercentage(field,EditLogic.Format(field.Current));
    Check(saves==0 && live==.142036f,"apply unchanged rounded value keeps full precision");
    foreach(var raw in new[]{"-1","100.5","NaN","Infinity","", "1.2.3","%%"}){
        try{GameOption.SavePercentage(field,raw);throw new Exception("accepted "+raw);}catch(FormatException){}
        Check(saves==0 && live==.142036f,"invalid input rejected "+raw);
    }
    GameOption.SavePercentage(field,"15,2 %");
    Check(saves==1 && Math.Abs(live-.152f)<.00001f,"decimal comma with percent suffix");
    try{GameOption.SavePercentage(field,"55");throw new Exception("stale edit accepted");}catch(InvalidOperationException){}
    Check(saves==1,"concurrent changes preserved");
    foreach(var raw in new[]{"0","100","17.25"}){
        GameOption.SavePercentage(row.Editor("Sound"),raw);
        Check(live==float.Parse(raw,EditLogic.Inv)/100,"typed "+raw);
    }
    var failing=GameOption.Percent("Fail",()=>live,v=>live=v,()=>true,()=>throw new IOException());
    try{GameOption.SavePercentage(failing.Editor("Sound"),"50");}catch(IOException){}
    Check(live==.1725f,"restored after percent save failure");
}
{
    int writes=0,saves=0;
    float value=.152f;
    bool valid=true;
    var row=GameOption.Percent("test",()=>value,x=>{value=x;writes++;},()=>valid,()=>saves++);
    for(int i=0;i<100;i++)row.Read();
    Check(writes==0 && saves==0 && value==.152f,"opening and drawing game values does not save or round");
    value=.28f;
    row.Change(1);
    Check(Math.Abs(value-.29f)<.00001f && writes==1 && saves==1,"latest game state used for edit");
    value=1;row.Change(1);
    Check(writes==1 && saves==1,"no change at boundary");
    value=85;
    try{row.Change(-1);}catch(InvalidOperationException){}
    Check(value==85 && writes==1,"unknown slider range refused");
    valid=false;value=.9f;
    try{row.Change(-1);}catch(InvalidOperationException){}
    Check(value==.9f && writes==1,"stale game data refused");
    bool enabled=false;
    var sw=GameOption.Switch("flag",()=>enabled,x=>enabled=x,()=>true,()=>throw new IOException());
    try{sw.Change(1);}catch(IOException){}
    Check(!enabled,"rollback on save failure");
}
{
    var testFile=new ConfigFile(Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".cfg"),false){SaveOnConfigSet=false};
    testFile.Bind("03 - Vehicle MG","TankTargetVetoEnabled",true,"AI MG");
    testFile.Bind("02 - Vehicle Collision","RockTraversalFastStart",true,"startup");
    foreach(var v in new[]{new Version(0,1,20),new Version(0,1,21),new Version(0,1,22)}){
        var items=Discovery.Bind(testFile,testFile.Keys,"er2.personalmodpack.qol","ER2_PersonalModpack_QoL","er2.personalmodpack.qol",null,false,v);
        Check(items.Single(x=>x.Section=="03 - Vehicle MG").Timing==(v.Build==20?"RESTART":"LIVE"),"MG "+v);
        Check(items.Single(x=>x.Section=="02 - Vehicle Collision").Restart,"FastStart "+v);
    }
    string lab63=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
    try{
        const string owner="cochonnes.er2.vehiclerealism";
        var known=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var errors=new List<string>();
        var mainPath=Path.Combine(lab63,owner+".cfg");
        known.Add(mainPath);
        var sample=Path.Combine(lab63,"separate.cfg");
        string contents="## Plugin GUID: "+owner+"\n[Group]\n## Mode toggle\n# Setting type: Boolean\n# Default value: true\nEnabled = false\n";
        File.WriteAllText(sample,contents);
        File.WriteAllText(mainPath,contents);
        File.WriteAllText(Path.Combine(lab63,"separate(1).cfg"),contents);
        File.WriteAllText(Path.Combine(lab63,"separate.bak.cfg"),contents);
        File.WriteAllText(Path.Combine(lab63,owner+".foreign.cfg"),contents.Replace(owner,"missing"));
        Check(!Sidecars.Index(lab63,Array.Empty<string>(),known,errors.Add).Any(),"orphan configs ignored");
        Check(Sidecars.Index(lab63,new[]{owner},known,errors.Add)[owner].Single()==sample && errors.Count==0,"GUID match without name, exclude primary and copies");
        var snap=Sidecars.Read(sample);
        Check(snap.Count==1 && !(bool)snap[snap.Keys.Single()].BoxedValue && (bool)snap[snap.Keys.Single()].DefaultValue && File.ReadAllText(sample)==contents,"non-writing discovery and real defaults");
        File.AppendAllText(sample,"# External edit");
        try{new Saver(lab63).Apply(Extras.Bind(snap,snap.Keys.Single()),true);throw new Exception("Stale write");}
        catch(IOException){Check(File.ReadAllText(sample)==contents+"# External edit","external edit protected");}
        Check(!Sections.Vehicles(typeof(string).Assembly,lab63).Any(),"missing watcher handled");
        if(args.Length>1 && Directory.Exists(args[1])){
            var original=new Dictionary<string,byte[]>();
            foreach(string suffix in new[]{"",".tanks",".planes"}){
                string file=owner+suffix+".cfg",dest=Path.Combine(lab63,file);
                original[dest]=File.ReadAllBytes(Path.Combine(args[1],file));
                File.WriteAllBytes(dest,original[dest]);
            }
            File.Delete(sample);
            var results=Sidecars.Index(lab63,new[]{owner},known,errors.Add)[owner];
            Check(results.Count==2,"two supplemental files");
            var save63=new Saver(Path.Combine(lab63,"backup"));
            foreach(var pair in original){
                var cfg63=Sidecars.Read(pair.Key);
                var count63=File.ReadLines(pair.Key).Count(l=>l.StartsWith("# Setting type:"));
                Console.WriteLine(Path.GetFileName(pair.Key)+" "+cfg63.Count+"/"+count63);
                Check(cfg63.Count==count63 && File.ReadAllBytes(pair.Key).SequenceEqual(pair.Value),"read actual file");
                var module68=Path.GetFileNameWithoutExtension(pair.Key);
                var actual68=Discovery.Bind(cfg63,cfg63.Keys,owner,"ER2VehicleRealism",module68,null);
                Check(actual68.Count==cfg63.Keys.Count(k=>k.Key!="ConfigVersion"),"all Vehicle Realism controls discovered");
                if(module68==owner)Check(actual68.Single(x=>x.Label=="PlaneRealism").Restart && actual68.Single(x=>x.Label=="TankRealism").Restart,"actual restart flags");
                else Check(actual68.Any(x=>x.Badge=="AUTO RELOAD"),"known module keys preserved");
                if(module68==owner)Check(actual68.Single(x=>x.Label=="CustomSounds").Badge=="LIVE" && actual68.Single(x=>x.Label=="WorkshopVehicleSounds").Badge=="LIVE","actual sound flags override auto reload");
                var toggle63=cfg63.Keys.Select(k=>Extras.Bind(cfg63,k)).First(r=>r.Type=="bool");
                var hist63=new History();
                hist63.Commit(save63,toggle63,!(bool)toggle63.Current);
                Check(original.All(x=>File.ReadAllBytes(x.Key).SequenceEqual(x.Value)==(pair.Key!=x.Key)),"isolated actual file");
                hist63.Undo(save63);
                Check(original.All(x=>File.ReadAllBytes(x.Key).SequenceEqual(x.Value)),"exact undo");
            }
        }
    }finally{Directory.Delete(lab63,true);}
}
for(int filterIndex=0;filterIndex<3;filterIndex++)
for(int filterBits=0;filterBits<8;filterBits++){
    bool game=(filterBits&1)!=0, clashes=(filterBits&2)!=0, conflict=(filterBits&4)!=0;
    bool expected=!(game && filterIndex==2 || !game && filterIndex==1 || clashes && !conflict);
    Check(KeyboardMap.MatchesFilter(filterIndex,game,clashes,conflict)==expected,$"hotkey filter {filterIndex}/{filterBits}");
}
foreach(var caps in new[]{KeyboardMap.German,KeyboardMap.English}){
    Check(caps.Count==(caps==KeyboardMap.German?112:111),"full keyboard + mouse "+caps.Count);
    Check(caps.Select(c=>c.Code).Distinct().Count()==caps.Count,"unique caps");
    Check(caps.All(a=>a.X>=0&&a.X+a.Width<=1400&&a.Y+a.Height<=590&&!caps.Any(b=>a!=b&&a.X<b.X+b.Width&&b.X<a.X+a.Width&&a.Y<b.Y+b.Height&&b.Y<a.Y+a.Height)),"layout bounds and separation");
    Check((caps.First(k=>k.Code==KeyCode.Z).Y<caps.First(k=>k.Code==KeyCode.Y).Y)==(caps==KeyboardMap.German),"Y/Z");
}
Check(KeyboardMap.Signature(KeyCode.F,new[]{KeyCode.LeftShift,KeyCode.LeftControl})==KeyboardMap.Signature(KeyCode.F,new[]{KeyCode.LeftControl,KeyCode.LeftShift}),"modifier order");
Check(KeyboardMap.Signature(KeyCode.F,Array.Empty<KeyCode>())!=KeyboardMap.Signature(KeyCode.F,new[]{KeyCode.LeftControl}),"distinct chords");
Check(KeyboardMap.StringKey("Input","ToggleKey","F8",out var kc)&&kc==KeyCode.F8&&!KeyboardMap.StringKey("Preset","Mode","F",out _)&&!KeyboardMap.StringKey("Hotkeys","Key","34",out _),"named string keys only");
Check(Help.Read(Path.Combine(Path.GetDirectoryName(args[0]),"ReduxHelp.txt")).Count==57,"English descriptions");
var rules=Extra.Read(args[0]).ToList();
Check(rules.Count==16 && rules.Select(x=>x.FileName).Distinct().Count()==16,"package");
var rule=rules.First();
Check(rule.Match(rule.FileName,rule.Identity.TrimStart('@'),rule.Identity,rule.Version)&& !rule.Match("unrelated.dll","id",rule.Identity,rule.Version)&& !rule.Match(rule.FileName,rule.Identity.TrimStart('@'),rule.Identity,"0.0.0"),"filter");
var last=new Location("A","Display",1);
var g=new List<(string,string,int)>{("B","Display",3),("A","Display",9)};
Check(last.Restore(g)==(1,1),"restore");
g.RemoveAt(0);Check(last.Restore(g)==(0,1),"reorder");
g[0]=("A","Display",7);Check(last.Restore(g)==(0,0),"clamp");
g.Clear();Check(last.Restore(g)==(0,0),"missing");
var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
try{
var f=new ConfigFile(Path.Combine(dir,"test.cfg"),true);
var a=f.Bind("A","One",true,"toggle");
var b=f.Bind("A","Two",3,new ConfigDescription("number",new AcceptableValueRange<int>(1,3)));
var c=f.Bind("A","Three","free","text");
var d=f.Bind("A","Four",DayOfWeek.Friday,"choice");
var saver=new Saver(Path.Combine(dir,"backup"));
var row=Extras.Bind(f,a.Definition);
saver.Apply(row,row.Next(1));Check(!a.Value&&row.Unknown&&f.SaveOnConfigSet,"toggle");
row=Extras.Bind(f,b.Definition);Check((int)row.Next(1)==3&&(int)row.Next(-1)==2,"range");
Check(Extras.Bind(f,c.Definition).Type=="text","free text editor");
row=Extras.Bind(f,d.Definition);Check((DayOfWeek)row.Next(1)==DayOfWeek.Saturday,"enum");
}finally{Directory.Delete(dir,true);}
Check(Timing.Classify("er2.personalmodpack.qol","01 - Infantry","Enabled")=="LIVE","infantry");
Check(Timing.Classify("er2.personalmodpack.qol","02 - Vehicle Collision","RockTraversalFastStart")=="RESTART","rock startup");
Check(Timing.Classify("cochonnes.er2.immersiveeffects","Performance","AppliedQualityPreset")=="INTERNAL","hide internal");
Check(Timing.Classify("cochonnes.er2.dynamicweather","Weather Systems","Storms")=="NEXT MISSION","mission");
Check(Timing.Classify("com.er2.modernuioverhaul","General","HudOverhaul")=="RESTART","modern UI");
Check(Timing.Classify("ER2_Gore","General","Enabled")=="RESTART","load-only");
Check(Timing.Classify("er2.historicalir","Custom","Blue")=="LIVE","IR");
if(args.Length>1 && File.Exists(args[1])){
var rows=File.ReadLines(args[1]).Skip(1).Select(x=>x.Split(" | ",9)).ToList();
var headers=rows.Where(x=>x.Length==4).ToList();
Check(headers.Count==16 && headers.All(x=>rules.Count(y=>y.Match(x[0],x[1],"",x[2]))==1),"all audited identities match exactly once");
var keys=rows.Where(x=>x.Length==9).ToList();
Check(keys.Count==2140,"all audit entries");
var audited68=Profiles.BuiltIn("KnownSettings.txt").Select(l=>l.Split('|')).Where(x=>x.Length==6).Select(x=>(x[0],x[2],x[3],x[4],x[5])).ToHashSet();
Check(keys.All(k=>audited68.Contains((k[1],k[1],k[4],k[5],k[6]))),"all historical settings indexed");
var stats=keys.GroupBy(x=>Timing.Classify(x[1],x[4],x[5])??"UNVERIFIED");
foreach(var st in stats)Console.WriteLine(st.Key+" "+st.Count());
}
foreach(var (name,expected) in new[]{("Historical.ZG1229","StG 44 Scope"),("Historical.ZG1229.Custom","StG 44 Scope Custom"),("General","Panther"),("Custom","Panther Custom")}){
 Check(Sections.Title("er2.historicalir",name)==expected && Sections.Title("other",name)==name,"alias "+name);
}
var root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
try{
var asm=typeof(ER2VehicleRealism.ConfigWatch).Assembly;
var tank=ER2VehicleRealism.ConfigWatch.Add(root,"tanks");
ER2VehicleRealism.ConfigWatch.Add(root,"other");
Check(Sections.Vehicles(asm,root).Single().Config==tank,"only loaded tanks");
var plane=ER2VehicleRealism.ConfigWatch.Add(root,"planes");
var list=Sections.Vehicles(asm,root).ToList();
Check(list.Count==2 && list[1].Config==plane && list[0].Id!=list[1].Id,"separate vehicle pages");
var tankRow=Extras.Bind(tank,tank.Keys.First());
new Saver(Path.Combine(root,"backup")).Apply(tankRow,false);
Check((bool)plane[plane.Keys.First()].BoxedValue && !(bool)tankRow.Entry.BoxedValue,"isolated edit");
}finally{Directory.Delete(root,true);}
Check(new Setting().Badge=="LIVE" && new Setting().Automatic,"live green");
Check(new Setting{Timing="AUTO RELOAD"}.Automatic,"auto green");
Check(new Setting{Timing="NEXT MISSION"}.Badge=="NEXT MISSION" && !new Setting{Timing="NEXT MISSION"}.Automatic,"mission amber");
Check(new Setting{Restart=true}.Badge=="RESTART REQUIRED" && !new Setting{Restart=true}.Automatic,"restart amber");
Check(new Setting{Timing="RESTART IF OFF AT STARTUP"}.Notice.Contains("off at startup"),"startup exception");
Check(new Setting{Timing="RESTART TO SHRINK POOLS"}.Notice.Contains("reduce"),"pool exception");
Check(new Setting{Timing="NEXT ROCK SCAN"}.Badge=="LIVE" && new Setting{Timing="NEXT ROCK SCAN"}.Notice.Contains("scan"),"scan note");
Check(new Setting{Unknown=true}.Badge=="UNVERIFIED" && new Setting{Type="readonly"}.Badge=="READ ONLY","status exceptions");
var profile=Package.Read(Path.Combine(Path.GetDirectoryName(args[0]),"ReduxManifest.txt")).Single(m=>m.Id=="er2.reduxcombatfeed");
var temp=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
try{
    var cfg=new ConfigFile(Path.Combine(temp,"combat.cfg"),true);
    cfg.Bind("KillFeed","Rows",4,"Rows");
    cfg.Bind("KillCards","MaxCards",2,"Cards");
    var settings=profile.Rows.Select(p=>Setting.Bind(cfg,p)).Where(r=>r!=null).ToList();
    Check(settings.Count==2 && settings[0].Max==12 && settings[1].Max==3,"CombatFeed profile retains original bounds");
    var active=new ModFilter();
    foreach(var row in settings)
        active.All.Add(new Group(profile.Id,profile.Title,row.Section,new(){row},profile.Id,profile.Title));
    var other=new ConfigFile(Path.Combine(temp,"unknown.cfg"),true);
    var flag=other.Bind("General","NewOption",true,"Future mod");
    var live=Timing.Configure("",Extras.Bind(other,flag.Definition));
    active.All.Add(new Group("other","New","General",new(){live},"other","New"));
    active.Refresh();
    active.Select(0);
    Check(active.Visible.Count==2 && active.Visible.All(g=>g.Owner==profile.Id),"real profile and unknown config isolated");
    active.Select(1);
    Check(active.Visible.Single().Rows.Single().Badge=="UNVERIFIED","generic timing");
    var writer=new Saver(Path.Combine(temp,"backup"));
    writer.Apply(active.Visible.Single().Rows.Single(),false);
    active.Select(-1);
    Check(!flag.Value && (int)active.Visible[0].Rows[0].Entry.BoxedValue==4,"filtered write affects only chosen plugin");
}finally{Directory.Delete(temp,true);}
var missing=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
try{
    var packs=Package.Read(Path.Combine(missing,"ReduxManifest.txt"));
    Check(packs.Count==2 && packs[0].Rows.Count==19 && packs[1].Rows.Count==63,"standalone: 19 CombatFeed and 63 Minimap defaults");
    Check(Extra.Read(Path.Combine(missing,"ReduxPlugins.txt")).Count()==16,"standalone profiles");
    Check(Help.Read(Path.Combine(missing,"ReduxHelp.txt")).Count==57,"standalone help");
    var helpPath=Path.Combine(missing,"ReduxHelp.txt");
    Directory.CreateDirectory(missing);
    File.WriteAllLines(helpPath,new[]{"A|B|C|custom","A|B|C|duplicate"});
    var mergedHelp=Help.Read(helpPath);
    Check(mergedHelp["A|B|C"]=="custom"&&mergedHelp.Keys.Count(k=>k.StartsWith("er2.reduxminimap|Battle Hardened|"))==4,"legacy help keeps embedded waypoint hints");
    File.Delete(helpPath);
    foreach(var pack in packs){
        var file=new ConfigFile(Path.Combine(missing,pack.Id+".cfg"),false);
        foreach(var p in pack.Rows){
            switch(p[3]){
                case "bool":file.Bind(p[0],p[1],true,"toggle");break;
                case "float":file.Bind(p[0],p[1],1f,"value");break;
                case "int":file.Bind(p[0],p[1],1,"value");break;
                default:file.Bind(p[0],p[1],p[3].Split(',')[0],"choice");break;
            }
        }
        var rows=pack.Rows.Select(p=>Setting.Bind(file,p)).ToList();
        Check(rows.All(r=>r.Badge=="LIVE" && r.Type!="readonly"),pack.Title+" standalone controls and timing");
        if(pack.Id=="er2.reduxminimap"){
            Package Pick(string v,string asm="ER2.ReduxMinimap")=>Package.SelectProfile(packs,pack.Id,asm,v,file);
            Check(Pick("0.6.9")==pack && pack.Version=="0.6.9","direct Minimap 0.6.9 profile");
            foreach(var version in new[]{"0.6.6","0.6.8","0.6.10"}){
                var chosen=Pick(version);
                Check(chosen.Rows.Count==63 && chosen.Rows.All(r=>Setting.Bind(file,r).Badge=="LIVE"),"Minimap compatible "+version);
            }
            Check(Pick("0.7.0")!=null && Pick("0.6.8","Other")==null,"reject unrelated profiles");
            var old=new Package{Id=pack.Id,Assembly=pack.Assembly,Version="0.6.6"};
            Check(Package.SelectProfile(new[]{old,pack},pack.Id,pack.Assembly,"0.6.9",file)==pack,"old external manifest cannot mask 0.6.9");
            file.Bind("Extra","NewKey",true,"Unknown");
            var merged=Discovery.Bind(file,file.Keys,pack.Id,pack.Assembly,pack.Id,Pick("0.7.0"));
            Check(merged.Count==64 && merged.Count(x=>x.Badge=="LIVE")==63 && merged.Single(x=>x.Label=="NewKey").Unknown,"added setting does not invalidate 63 known controls");
            var newer=new ConfigFile(Path.Combine(missing,"future.cfg"),false);
            newer.Bind("Layers","AutoTerrain",1,"Changed type");
            newer.Bind("Layers","TopoOpacity",.3f,"Slider");
            newer.Bind("General","Enabled",true,"[NEXT MISSION] Override");
            newer.Bind("Extra","NewKey",true,"[LIVE] New toggle");
            var future=Discovery.Bind(newer,newer.Keys,pack.Id,pack.Assembly,pack.Id,Pick("1.0.0"));
            Check(future.Count==4 && future.Single(r=>r.Label=="AutoTerrain").Unknown,"removed entries absent and changed type unverified");
            Check(future.Single(r=>r.Label=="Topographic map blend").Step==.05,"keep existing slider");
            Check(future.Single(r=>r.Label=="Show minimap").Badge=="NEXT MISSION" && future.Single(r=>r.Label=="NewKey").Badge=="LIVE","declared timing before profile and unknown");
        }
        if(pack.Title=="CombatFeed"){
            var cards=rows.Single(r=>r.Entry.Definition.Key=="MaxCards");
            Check((int)cards.Next(1)==2 && cards.Max==3 && cards.Min==1,"MaxCards editable 1..3");
        }
    }
    var fresh=new ConfigFile(Path.Combine(missing,"new.cfg"),true);
    foreach(var mode in new[]{"LIVE","AUTO RELOAD","NEXT MISSION","RESTART REQUIRED"}){
        var option=fresh.Bind("Test",mode,true,"["+mode+"] Boolean");
        Check(Timing.Configure("",Extras.Bind(fresh,option.Definition)).Badge==mode,"declared "+mode);
    }
    var locked=fresh.Bind("Test","Lock",true,new ConfigDescription("Locked",null,new ConfigurationManagerAttributes{ReadOnly=true}));
    var rowLocked=Timing.Configure("",Extras.Bind(fresh,locked.Definition));
    Check(rowLocked.Badge=="READ ONLY","explicit read-only metadata");
    try{new Saver(missing).Apply(rowLocked,false);throw new Exception("write accepted");}catch(InvalidOperationException){}
    Check(locked.Value,"locked setting unchanged");
    const string vehicle="cochonnes.er2.vehiclerealism",engine="ER2VehicleRealism";
    var updated=Extra.Read(args[0]);
    Check(Discovery.Rule(updated,"renamed.dll",vehicle,"renamed","2.0.1",engine)?.Title=="Vehicle Realism","updated DLL still recognized");
    Check(Discovery.Rule(updated,"renamed.dll",vehicle,"renamed","2.0.1","Other")==null,"unrelated assembly ignored");
    var test68=new ConfigFile(Path.Combine(missing,"test68.cfg"),false);
    test68.Bind("General","TankRealism",true,"Tanks");
    test68.Bind("General","PlaneRealism",true,"[LIVE] Planes");
    test68.Bind("General","NewOption",true,"New");
    test68.Bind("General","Other",true,"[LIVE] [RESTART REQUIRED] conflicting");
    test68.Bind("General","Verbose",1,"Changed type");
    var updatedRows=Discovery.Bind(test68,test68.Keys,vehicle,engine,vehicle,null).ToDictionary(x=>x.Label);
    Check(updatedRows["TankRealism"].Restart && updatedRows["PlaneRealism"].Badge=="LIVE","known restart and mod override");
    Check(updatedRows["NewOption"].Unknown && updatedRows["Verbose"].Unknown,"no generic owner-wide guess");
    Check(Discovery.Bind(test68,test68.Keys,vehicle,engine,vehicle+".planes",null,true).Single(r=>r.Label=="NewOption").Badge=="AUTO RELOAD","watcher evidence");
    test68.Bind("Meta","FileTag",true,new ConfigDescription("",null,"REDUX: ALL SETTINGS AUTO RELOAD"));
    var tagged=Discovery.Bind(test68,test68.Keys,vehicle,engine,vehicle,null).ToDictionary(x=>x.Label);
    Check(tagged["NewOption"].Badge=="AUTO RELOAD" && tagged["TankRealism"].Restart && tagged["Other"].Unknown,"explicit whole file fallback and conflicts");
    var limits=new ConfigFile(Path.Combine(missing,"changed.cfg"),false);
    limits.Bind("Layers","TopoOpacity",.25f,new ConfigDescription("New bounds",new AcceptableValueRange<float>(0,.5f)));
    var core68=packs.Single(x=>x.Id=="er2.reduxminimap");
    var limited=Discovery.Bind(limits,limits.Keys,core68.Id,core68.Assembly,core68.Id,core68).Single();
    Check(limited.Max==.5 && limited.Badge=="LIVE","current range wins over historical slider");
    var generic=fresh.Bind("Test","Unknown",true,"Does not apply live.");
    Check(Timing.Configure("",Extras.Bind(fresh,generic.Definition)).Badge=="UNVERIFIED","no guessing from prose");
    var fileName=Path.Combine(missing,"ReduxPersonalTiming.tsv");
    var notes=new Confirmations(fileName);
    notes.Read();
    var before=File.ReadAllBytes(fresh.ConfigFilePath);
    Setting Lookup(string version="1",string id="example",string module="main"){
        var r=Timing.Configure("",Extras.Bind(fresh,generic.Definition));
        notes.Attach(r,id,version,module);return r;
    }
    foreach(string mode in Confirmations.Modes){
        notes.Save(Lookup(),mode);
        notes=new Confirmations(fileName);notes.Read();
        var restored=Lookup();
        Check(restored.Timing==mode && restored.Caption.EndsWith("Personal") && !restored.Unknown,"personal round trip "+mode);
    }
    Check(Lookup("2").Restart && Lookup(id:"different").Unknown && Lookup(module:"other").Unknown,"cross-version settings isolated by owner and module");
    Check(File.ReadAllBytes(fresh.ConfigFilePath).SequenceEqual(before),"no plugin writes");
    var reviewed=Timing.Configure("er2.historicalir",Extras.Bind(fresh,generic.Definition));
    notes.Attach(reviewed,"example","1","main");
    Check(reviewed.Restart && reviewed.Source=="Personal","personal overrides profile");
    notes.Save(reviewed,null);
    Check(reviewed.Badge=="LIVE" && reviewed.LocalKey==null,"clear restores reviewed timing");
    var oldKey=string.Join(".",new[]{"example","0.1","main","new.cfg","Test","Unknown","System.Boolean"}.Select(v=>Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(v))));
    File.WriteAllText(fileName,oldKey+"\tNEXT MISSION\n");
    notes.Read();
    Check(Lookup("3").Badge=="NEXT MISSION","read legacy note on newer version");
    notes.Attach(rowLocked,"example","1","main");
    Check(rowLocked.LocalKey==null,"read-only cannot be confirmed");
    notes.Save(Lookup(),null);notes.Read();
    Check(Lookup().Unknown && Lookup().Badge=="UNVERIFIED","clear persisted note");
    var counter=0;
    Setting Detect(string desc,params object[] tags){
        var e=fresh.Bind("Detect","Test"+(++counter),true,new ConfigDescription(desc,null,tags));
        return Timing.Configure("",Extras.Bind(fresh,e.Definition));
    }
    Check(Detect("Changes apply immediately.").Caption=="LIVE  /  Mod","immediate phrase");
    Check(Detect("Requires a game restart.").Restart,"restart phrase");
    Check(Detect("Applies next mission.").Badge=="NEXT MISSION","mission phrase");
    Check(Detect("Settings are reloaded automatically.").Badge=="AUTO RELOAD","auto reload phrase");
    Check(Detect("Changes apply immediately if the game is paused.").Unknown,"conditional stays unknown");
    Check(Detect("[LIVE] [RESTART REQUIRED] foo").Unknown && Detect("Requires game restart.","LIVE").Unknown,"conflicts stay unknown");
    Check(Detect("Reload speed","[AUTO RELOAD]").Source=="Mod" && Detect("Reload speed").Unknown,"reload mechanism vs gameplay label");
    var unchanged=Lookup();
    File.AppendAllText(fileName,"# another process edited this file");
    try{notes.Save(unchanged,"LIVE");throw new Exception("stale edit accepted");}catch(IOException){}
    Check(unchanged.Unknown,"stale write blocked");
}finally{Directory.Delete(missing,true);}
var lab=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
try{
    var file=Path.Combine(lab,"edge.cfg");
    var primary=new ConfigFile(file,true);
    var one=primary.Bind("A","Enabled",true,"toggle");
    var two=primary.Bind("A","Other",1,"volatile");
    var copy=new ConfigFile(file,false){SaveOnConfigSet=false};
    var oneB=copy.Bind("A","Enabled",true,"toggle");
    var twoB=copy.Bind("A","Other",1,"volatile");
    primary.SaveOnConfigSet=false;
    two.Value=5;twoB.Value=6;
    primary.SaveOnConfigSet=true;
    var origin=System.Text.Encoding.Latin1.GetBytes("# Café\r\n[A]\r\n Enabled  = true  \r\nOther = 1\r\n[B]\nEnabled = true");
    File.WriteAllBytes(file,origin);
    var w=new Saver(Path.Combine(lab,"backups"));
    w.Register(copy);w.Register(primary);
    w.Apply(Extras.Bind(primary,one.Definition),false);
    Check(!one.Value && !oneB.Value && two.Value==5 && twoB.Value==6,"only matching live keys synchronized");
    Check(primary.SaveOnConfigSet && !copy.SaveOnConfigSet,"per-copy autosave restored");
    Check(File.ReadAllBytes(file).SequenceEqual(System.Text.Encoding.Latin1.GetBytes("# Café\r\n[A]\r\n Enabled  = false  \r\nOther = 1\r\n[B]\nEnabled = true")),"byte-exact legacy, CRLF and volatile value preservation");
    Check(File.ReadAllBytes(Directory.GetFiles(Path.Combine(lab,"backups"),"*.bak",SearchOption.AllDirectories).Single()).SequenceEqual(origin),"exact backup");
    var utf=System.Text.Encoding.UTF8;
    var bytes=utf.GetBytes("\uFEFF[Ä]\nÖ = 1\n");
    Check(utf.GetString(SingleEdit.Patch(bytes,new ConfigDefinition("Ä","Ö"),"2"))=="\uFEFF[Ä]\nÖ = 2\n","UTF-8 BOM and Unicode key");
    Check(utf.GetString(SingleEdit.Patch(bytes,new ConfigDefinition("Ä","Neu"),"ok")).EndsWith("Ö = 1\nNeu = ok\n"),"new key inserted");
    File.WriteAllText(file,"[A]\nEnabled=true\nEnabled=false");
    try{w.Apply(Extras.Bind(primary,one.Definition),true);throw new Exception("duplicate accepted");}catch(InvalidDataException){}
    Check(!one.Value && !oneB.Value,"duplicate key blocked before mutation");
    File.WriteAllBytes(file,origin);
    one.SettingChanged+=(o,e)=>File.WriteAllText(file,"external");
    try{w.Apply(Extras.Bind(primary,one.Definition),true);throw new Exception("race accepted");}catch(IOException){}
    Check(File.ReadAllText(file)=="external" && !one.Value && !oneB.Value && primary.SaveOnConfigSet,"external rewrite preserved and memory rolled back");
    var numeric=new ConfigFile(Path.Combine(lab,"numbers.cfg"),true);
    var tiny=numeric.Bind("Numbers","Small",0f,new ConfigDescription("tiny",new AcceptableValueRange<float>(0,1e-8f)));
    var huge=numeric.Bind("Numbers","Large",long.MaxValue-1,new ConfigDescription("large",new AcceptableValueRange<long>(0,long.MaxValue)));
    var big=numeric.Bind("Numbers","Int",int.MaxValue-1,new ConfigDescription("big",new AcceptableValueRange<int>(0,int.MaxValue)));
    var choice=numeric.Bind("Options","List","zero",new ConfigDescription("choice",new AcceptableValueList<string>("zero","red, green","Red, green")));
    var small=Extras.Bind(numeric,tiny.Definition);
    w.Apply(small,small.Next(1));
    Check(tiny.Value>0 && tiny.Value<1e-8f && small.Value!="0","tiny step visible");
    var large=Extras.Bind(numeric,huge.Definition);
    w.Apply(large,large.Next(1));
    Check(huge.Value==long.MaxValue && (long)large.Next(1)==long.MaxValue,"Int64 exact and clamped");
    var integer=Extras.Bind(numeric,big.Definition);
    w.Apply(integer,integer.Next(1));
    Check(big.Value==int.MaxValue && (int)integer.Next(-1)==int.MaxValue-1,"Int32 exact");
    var select=Extras.Bind(numeric,choice.Definition);
    w.Apply(select,select.Next(1));
    Check(choice.Value=="red, green" && (string)select.Next(1)=="Red, green","comma and case preserved");
    numeric.Reload();
    Check(huge.Value==long.MaxValue && big.Value==int.MaxValue && tiny.Value>0 && choice.Value=="red, green","reload after isolated edits");
    var holder=new Holder(primary,numeric);
    Check(Sections.Held(holder,lab).Count==2 && !holder.GetterRan,"secondary fields found without calling properties");
    Check(Sections.Held(holder,Path.Combine(lab,"other")).Count==0,"outside config root ignored");
}finally{Directory.Delete(lab,true);}
var editRoot=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString())).FullName;
try{
    var file=new ConfigFile(Path.Combine(editRoot,"panel.cfg"),true);
    var amount=file.Bind("Display","Size",1f,new ConfigDescription("size",new AcceptableValueRange<float>(0,2)));
    var title=file.Bind("Display","Title","hello","label");
    var flags=file.Bind("Map","Icons",TestMask.All,"icons");
    var n=file.Bind("Display","Count",4,new ConfigDescription("count",new AcceptableValueRange<int>(1,12)));
    var rawNumber=file.Bind("Map","Unbounded",long.MaxValue,"free");
    var manual=file.Bind("Layers","TopoOpacity",.27f,"manual");
    var blendRow=Extras.Bind(file,manual.Definition);
    Check(!blendRow.AutoBlend("er2.reduxminimap"),"legacy manual control available");
    var automatic=file.Bind("Layers","AutoTerrain",true,"selection");
    Check(blendRow.AutoBlend("er2.reduxminimap") && !blendRow.AutoBlend("other"),"only automatic minimap blend disabled");
    var ah=new History();
    var aw=new Saver(Path.Combine(editRoot,"autoBackup"));
    ah.Commit(aw,Extras.Bind(file,automatic.Definition),false);
    Check(!blendRow.AutoBlend("er2.reduxminimap") && manual.Value==.27f,"manual restored on toggle");
    ah.Undo(aw);
    Check(blendRow.AutoBlend("er2.reduxminimap") && manual.Value==.27f,"undo preserves manual");
    var tinyValue=file.Bind("Map","Fine",0f,new ConfigDescription("fine",new AcceptableValueRange<float>(0,1e-8f)));
    var fRow=Extras.Bind(file,amount.Definition);
    var sRow=Extras.Bind(file,title.Definition);
    var mRow=Extras.Bind(file,flags.Definition);
    var iRow=Extras.Bind(file,n.Definition);
    var lRow=Extras.Bind(file,rawNumber.Definition);
    var tRow=Extras.Bind(file,tinyValue.Definition);
    Check(EditLogic.Numeric(lRow) && !EditLogic.Slider(lRow) && (long)EditLogic.Parse(lRow,"9223372036854775806")==long.MaxValue-1,"unbounded int64 typed exactly");
    Check((float)EditLogic.Parse(fRow,"1,25")==1.25f && (float)EditLogic.Parse(fRow,"1.25")==1.25f,"decimal comma and point");
    var initial=File.ReadAllBytes(file.ConfigFilePath);
    foreach(var bad in new[]{"-1","2.01","NaN","Infinity","1,2.3","x",""}){
        try{EditLogic.Parse(fRow,bad);throw new Exception("accepted invalid float");}catch(FormatException){}
    }
    Check(initial.SequenceEqual(File.ReadAllBytes(file.ConfigFilePath)) && amount.Value==1,"invalid floats and drafts leave file untouched");
    try{EditLogic.Parse(iRow,"2.4");throw new Exception("integer rounded");}catch(FormatException){}
    Check(EditLogic.Slide(iRow,-.5)=="1" && EditLogic.Slide(iRow,2)=="12","slider clamps at both ends");
    Check(EditLogic.Slider(tRow) && (float)EditLogic.Parse(tRow,EditLogic.Slide(tRow,.5))==5e-9f,"tiny slider edit");
    Check(!EditLogic.Slider(sRow) && EditLogic.Slider(iRow),"slider eligibility");
    Check(mRow.Type=="flags" && mRow.Choices.Length==3,"flag checklist skips zero and composite aliases");
    var off=EditLogic.Flip(TestMask.All,"B");
    Check(!EditLogic.Marked(off,"B") && EditLogic.Marked(off,"A") && EditLogic.Marked(off,"C"),"untick B from All");
    Check((long)(SignedMask)EditLogic.Flip(SignedMask.All,"High")==long.MaxValue,"signed All and high bit");
    Check((ulong)(UnsignedMask)EditLogic.Flip(UnsignedMask.High,"Low")==0x8000000000000001UL,"unsigned flag bit preservation");
    var store=new Saver(Path.Combine(editRoot,"backup"));
    var edits=new History();
    object gameKey=KeyCode.Y;
    var nativeSetting=new Setting{Type="key",GameRead=()=>gameKey,GameWrite=x=>gameKey=x};
    edits.Commit(store,nativeSetting,KeyCode.J);
    Check((KeyCode)gameKey==KeyCode.J,"game binding through common history");
    edits.Undo(store);Check((KeyCode)gameKey==KeyCode.Y,"game undo");
    Check(edits.Label=="Undo","empty button");
    edits.Commit(store,iRow,5);
    edits.Commit(store,iRow,6);
    edits.Commit(store,iRow,5);
    Check(edits.Label=="Undo (1)","same setting counts once");
    edits.Commit(store,Extras.Bind(file,n.Definition),4);
    Check(edits.Label=="Undo" && edits.Undo(store)==null,"four clicks back at baseline");
    edits.Commit(store,iRow,5);edits.Commit(store,sRow,"second");edits.Commit(store,iRow,8);
    Check(edits.Label=="Undo (2)","two settings three edits");
    edits.Undo(store);
    Check(n.Value==4 && title.Value=="second" && edits.Count==1,"latest setting restores original directly");
    edits.Commit(store,iRow,6);edits.Commit(store,sRow,"hello");
    Check(edits.Count==1 && edits.Undo(store)==iRow && n.Value==4,"manual return out of order");
    edits.Commit(store,iRow,5);n.Value=4;edits.Refresh();
    Check(edits.Label=="Undo","external reset");
    edits.Commit(store,iRow,5);
    try{edits.Commit(store,iRow,99);}catch(InvalidOperationException){}
    Check(edits.Count==1 && n.Value==5,"failed edit preserves history");
    edits.Undo(store);
    nativeSetting.GameId="reload";
    edits.Commit(store,nativeSetting,KeyCode.R);
    var rebound=new Setting{Type="key",GameId="reload",GameRead=()=>gameKey,GameWrite=x=>gameKey=x};
    edits.Commit(store,rebound,KeyCode.Y);
    Check(edits.Label=="Undo","native binding after reopening keyboard");
    var oldStep=fRow.Step;fRow.Step=.1;
    edits.Commit(store,fRow,1.1f,true);
    edits.Commit(store,fRow,MathF.BitIncrement(1f),true);
    Check(edits.Count==0 && amount.Value==1f,"step roundoff returns exactly");
    edits.Commit(store,fRow,MathF.BitIncrement(1f));
    Check(edits.Count==1,"typed precision retained");
    edits.Undo(store);fRow.Step=oldStep;
    nativeSetting.GameWrite=x=>throw new InvalidOperationException();
    try{edits.Commit(store,nativeSetting,KeyCode.F6);}catch(InvalidOperationException){}
    Check(edits.Count==0,"game rejection leaves no history");
    edits.Commit(store,mRow,off);
    edits.Commit(store,fRow,EditLogic.Parse(fRow,"1,5"));
    edits.Commit(store,sRow,EditLogic.Parse(sRow,"Grüße, A = B"));
    file.Reload();
    Check(title.Value=="Grüße, A = B" && amount.Value==1.5f && flags.Value==(TestMask)off,"typed values and flags survive reload");
    edits.Undo(store);edits.Undo(store);edits.Undo(store);
    Check(edits.Count==0 && title.Value=="hello" && amount.Value==1 && flags.Value==TestMask.All,"undo across three types");
    Check(initial.SequenceEqual(File.ReadAllBytes(file.ConfigFilePath)),"undo restores original test file");
    edits.Commit(store,iRow,4);Check(edits.Count==0,"no undo entry for no-op");
    edits.Commit(store,iRow,10);n.Value=9;
    try{edits.Undo(store);throw new Exception("overwrote live change");}catch(InvalidOperationException){}
    Check(n.Value==9,"undo respects another live change");
    edits.Clear();
    try{edits.Commit(store,iRow,99);throw new Exception("accepted invalid integer");}catch(InvalidOperationException){}
    Check(edits.Count==0 && n.Value==9,"failed edit not recorded");
    try{EditLogic.Parse(sRow,"a\nb");throw new Exception("multiline accepted");}catch(FormatException){}
    var search=new ModFilter();
    fRow.SearchText="Weather display scale";sRow.SearchText="Weather main label";
    iRow.SearchText="CombatFeed KillCards count";
    search.All.Add(new Group("A","Weather","Display",new(){fRow,sRow},"A","Weather"));
    search.All.Add(new Group("B","CombatFeed","HUD",new(){iRow},"B","CombatFeed"));
    search.Refresh();search.Search("  DISPLAY   wea ");
    Check(search.Visible.Single().Rows.Single()==fRow,"search ignores case and matches across fields");
    search.Select(0);Check(search.Visible.Count==0,"search restricted to selected plugin");
    search.Search("count");Check(search.Visible.Single().Rows.Single()==iRow,"search finds live row");
    search.Search("");search.Select(-1);Check(search.Visible.Sum(g=>g.Rows.Count)==3,"clear query and filter");
}finally{Directory.Delete(editRoot,true);}
var menu=new ModFilter();
menu.Refresh();
Check(menu.Visible.Count==0 && menu.Selected==-1,"empty menu");
void Add(string owner,string label,string section,string id=null)=>
    menu.All.Add(new Group(id??owner,label,section,new(),owner,label));
Add("combat","CombatFeed","KillFeed");
Add("combat","CombatFeed","KillCards");
Add("v","Vehicles","Tank","v.tanks");
Add("v","Vehicles","Plane","v.planes");
for(int i=0;i<23;i++)Add("future."+i,"Future","General");
menu.Refresh();
Check(menu.Choices.Count==25 && menu.Visible.Count==27,"all mods, one choice per plugin");
menu.Select(menu.Choices.FindIndex(m=>m.Id=="combat"));
Check(menu.Visible.Select(m=>m.Title).SequenceEqual(new[]{"KillFeed","KillCards"}),"only CombatFeed sections");
menu.Select(menu.Choices.FindIndex(m=>m.Id=="v"));
Check(menu.Visible.Count==2 && menu.Visible.All(g=>g.Owner=="v"),"one vehicle plugin, both side files");
Check(menu.Offset==20 && menu.End==25,"jump to selected on last page");
menu.Scroll(1);Check(menu.Offset==20,"last menu page clamped");
menu.Scroll(-1);Check(menu.Offset==10 && menu.End==20,"previous menu page");
menu.Select(menu.Choices.FindIndex(m=>m.Id=="future.7"));
Check(menu.Visible.Single().Owner=="future.7" && menu.Label.Contains("future.7"),"same-name mods stay separate");
menu.Select(-1);Check(menu.Visible.Count==27 && menu.Offset==0,"All mods reset");
menu.Select(0);menu.All.Clear();Add("brand.new","Next Mod","General");menu.Refresh();
Check(menu.Selected==-1 && menu.Visible.Single().Owner=="brand.new","reopen detects new plugins and clears filter");
Check(DisplayVersion.Highest("1.2.4","1.0.0.0","1.0.0.0")=="1.2.4","plugin wins");
Check(DisplayVersion.Highest("1.9.9","1.10.0.0",null)=="1.10.0","numeric file wins");
Check(DisplayVersion.Highest("1.2.4","1.2.4.3",null)=="1.2.4.3","revision");
Check(DisplayVersion.Highest("1.2.4","n/a","1.3.0.0")=="1.3.0","assembly fallback");
Check(DisplayVersion.Highest("1.0.0-beta.2","1.0.0.0",null)=="1.0.0-beta.2","preserve prerelease");
Check(DisplayVersion.Highest(null,null,null)=="","unknown");
var pick=new ModFilter();
pick.All.Add(new Group("planes","Planes","Flight",new(),"vr","Vehicle Realism"));
pick.All.Add(new Group("tanks","Tanks","Engine",new(),"vr","Vehicle Realism"));
pick.Refresh(new Dictionary<string,string>{{"vr","1.9.26"}});
pick.Select(0);Check(pick.Label=="Vehicle Realism (v1.9.26)" && pick.Visible.Count==2,"versioned owner");
pick.All.Insert(0,new Group("aaa","AAA","Other",new(),"aa","AAA"));
pick.Refresh();pick.Restore("vr","");
Check(pick.Selected==1 && pick.Visible.Count==2,"restore owner after reorder");
pick.Restore("vr","engine");Check(pick.Query=="engine" && pick.Selected==1,"restore query");
pick.Restore("gone","engine");Check(pick.Selected==-1 && pick.Query=="" && pick.Visible.Count==3,"fallback after mod removal");
{
    float x=5.00791f;
    var native=GameRange.Native(.1f,20,false,"5");
    var editor=native.Row("Aim",()=>x,v=>x=v).Editor("Game menu");
    Check(EditLogic.Slider(editor),"sensitivity slider available");
    editor.GameWrite(editor.Current);Check(x==5.00791f,"sensitivity retains precision");
    editor.GameWrite(6.5f);Check(x==6.5f,"sensitivity accepts input");
    var fov=GameRange.Native(30,65,true,"65");
    Check(fov.Contains(65) && !fov.Contains(64.5f) && !fov.Contains(66),"FOV uses actual steps");
    Check(GameRange.Native(0,100,true,"100%").Scale==1,"native percent not rescaled twice");
    Check(GameRange.Native(0,1,false,"100%").Scale==100,"normalized native percentage");
}
Check(GameOption.NativeTitle("Render Distance\n<color=#ff9b30>High Render Distance!</color>")==("Render Distance","High Render Distance!"),"split render warning");
Check(GameOption.NativeTitle("LOD Distance\r\n<color=#FF9B30>Performance warning!</color>")==("LOD Distance","Performance warning!"),"split LOD warning");
Check(GameOption.NativeTitle("LOD Distance")==("LOD Distance",null),"inactive warning removed");
Check(GameOption.NativeTitle("<color=#ffffff>Normal</color>")==("Normal",null),"uncolored title");
{
    string path=Path.GetTempFileName();
    try{
        var known=new Dictionary<string,GameRange>{{"fieldOfView",new(38,65,1,true)},{"analogSensibilityMultiplier",new(1,20,1,false)}};
        RangeCache.Save(path,"build-a",known);
        var loaded=RangeCache.Load(path,"build-a");
        Check(loaded.Count==2 && loaded["fieldOfView"]==known["fieldOfView"] && loaded["analogSensibilityMultiplier"]==known["analogSensibilityMultiplier"],"restart with same build");
        Check(RangeCache.Load(path,"build-b").Count==0,"build change invalidates cache");
        Check(RangeCache.Load(path,"").Count==0,"no build identity");
        known["fieldOfView"]=new GameRange(65,38,1,true);
        RangeCache.Save(path,"build-a",known);
        Check(RangeCache.Load(path,"build-a").Count==0,"bad range discarded");
        File.WriteAllText(path,"build-a\n{");
        Check(RangeCache.Load(path,"build-a").Count==0,"broken cache ignored");
        Check(GameOption.ExtraTab("Render Distance")==1 && GameOption.ExtraTab("AUTO LEAN")==0,"native controls routed");
        Check(GameOption.ExtraTab("Microphone")==-1 && GameOption.ExtraTab("Color Correction")==-1,"no duplicate general controls");
    }finally{File.Delete(path);}
}
namespace ER2VehicleRealism{
 internal static class ConfigWatch{
  class Watched{internal ConfigFile file;}
  static readonly List<Watched> _files=new();
  public static ConfigFile Add(string root,string name){
   var cfg=new ConfigFile(Path.Combine(root,"cochonnes.er2.vehiclerealism."+name+".cfg"),true);
   cfg.Bind("Engine","Enabled",true,"Test");
   _files.Add(new Watched{file=cfg});return cfg;
  }
 }
}

internal class ConfigurationManagerAttributes{public bool? ReadOnly;}

internal class Holder{
 readonly ConfigFile main;
 static ConfigFile secondary;
 public bool GetterRan;
 public ConfigFile Unexpected {get{GetterRan=true;return main;}}
 public Holder(ConfigFile a, ConfigFile b){main=a;secondary=b;}
}

[Flags] internal enum TestMask{None=0,A=1,B=2,C=4,All=7}
[Flags] internal enum SignedMask:long{High=long.MinValue,All=-1}
[Flags] internal enum UnsignedMask:ulong{High=1UL<<63,Low=1}


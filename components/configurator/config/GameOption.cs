using System;
namespace Redux.Settings;
internal sealed record GameOption(string Title,bool Binary,Func<string> Read,Action<int> Change)
{
    internal Func<string,Setting> Editor {get;init;}
    // Only supplement the direct rows with controls whose category is known.
    internal static int ExtraTab(string name)=>name.Trim().ToLowerInvariant() switch{
        "violence settings" or "invert y-axis" or "invert y-axis (tanks)" or "invert y-axis (planes)"
        or "third-person movement style" or "iron sight size" or "mini map style" or "lean controls"
        or "auto lean" or "objective ui" or "plane controls type"=>0,
        "render distance" or "lod distance" or "grass density" or "shadow distance" or "ambient occlusion"
        or "animation quality" or "environments, textures and shadows" or "brightness" or "render scale"
        or "increase max render scale (impacts performance)" or "object despawn time" or "corpse number limit"
        or "blur gun sights" or "cap framerate"=>1,
        _=>-1
    };
    internal string Warning {get;init;}
    // Keep rich text disabled for the rest of the window, including user content.
    internal static (string Title,string Warning) NativeTitle(string raw){
        const string tag="<color=#ff9b30>";
        int i=raw.IndexOf(tag,StringComparison.OrdinalIgnoreCase);
        if(i<=0)return (Plain(raw),null);
        var title=Plain(raw[..i]);
        var warning=Plain(raw[i..]);
        return title.Length==0?(warning,null):(title,warning);
        static string Plain(string text)=>System.Text.RegularExpressions.Regex.Replace(
            text,@"</?color(?:=[^<>]*)?>","",System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
    }
    // Keep indexes local to the exact list that the player opened. Some LUT packs
    // have identical visible captions but different underlying game entries.
    internal static GameOption NativeList(string title,Func<string[]> names,Func<int> selected,Action<int> set){
        string Read(){
            var index=selected();var values=names();
            return (uint)index<(uint)values.Length?values[index]??"Unnamed":"Unavailable";
        }
        Setting Edit(string section){
            var values=names();int before=selected();
            if((uint)before>=(uint)values.Length)throw new InvalidOperationException("Reopen the list.");
            var captions=new string[values.Length];
            for(int i=0;i<values.Length;i++)captions[i]=$"{i+1}   {values[i]}";
            return new Setting{Type="choice",Label=title,Section=section,Choices=captions,
                GameRead=()=>captions[before],GameWrite=choice=>{
                    int index=Array.IndexOf(captions,(string)choice);
                    if(index<0 || before!=selected() || !System.Linq.Enumerable.SequenceEqual(values,names()))
                        throw new InvalidOperationException("Game options changed. Reopen this list.");
                    if(index!=before)set(index);
                }};
        }
        return new GameOption(title,false,Read,null){Editor=Edit};
    }

    // Capture full precision for conflict detection. Showing a rounded number must
    // never turn opening and confirming the field into a settings change.
    internal static Setting PercentageField(string title,string section,Func<float> read,Action<float> apply){
        float initial=read();
        if(!float.IsFinite(initial) || initial<0 || initial>1)throw new InvalidOperationException("Unsupported range.");
        float shown=MathF.Round(initial*100,2);
        object Current(){
            if(!initial.Equals(read()))throw new InvalidOperationException("Game value changed. Cancel and reopen.");
            return shown;
        }
        return new Setting{GameId="percent",Type="float",Section=section,Label=title+" (%)",Min=0,Max=100,Step=.01,
            GameRead=Current,GameWrite=value=>{
                Current();
                float percent=(float)value;
                if(!float.IsFinite(percent) || percent<0 || percent>100)throw new FormatException("Enter 0 to 100.");
                if(percent!=shown)apply(percent/100f);
            }};
    }
    internal static void SavePercentage(Setting field,string text){
        string numeric=text.Trim();
        if(numeric.EndsWith("%"))numeric=numeric[..^1].TrimEnd();
        if(!float.TryParse(numeric.Replace(',','.'),System.Globalization.NumberStyles.Float,EditLogic.Inv,out var percent))
            throw new FormatException("Enter a percentage from 0 to 100.");
        field.GameWrite(percent);
    }
    internal static bool MatchesLut(string key,string label){
        if(string.IsNullOrWhiteSpace(label))return false;
        if(string.IsNullOrEmpty(key))return true; // implicit game default
        return key==label || key.EndsWith("_"+label,StringComparison.Ordinal);
    }
    internal static Setting NativeLuts(string section,Func<string> read,Func<string[]> list,Func<int> selected,Action<int> apply){
        var initial=read();
        var labels=list();
        var index=selected();
        if(labels.Length<2 || (uint)index>=(uint)labels.Length || !MatchesLut(initial,labels[index]))
            throw new InvalidOperationException("Native LUT list does not match the current filter.");
        var choices=new string[labels.Length];
        for(int i=0;i<labels.Length;i++)choices[i]=$"{i+1}   {labels[i]}";
        return new Setting{Type="choice",Label="Color correction",Section=section,Choices=choices,
            GameRead=()=>choices[index],GameWrite=value=>{
                int target=Array.IndexOf(choices,value as string);
                if(target<0 || string.IsNullOrWhiteSpace(labels[target]) ||
                    !System.Linq.Enumerable.SequenceEqual(labels,list()) || index!=selected() || read()!=initial)
                    throw new InvalidOperationException("LUT list changed or unavailable. Reopen Color correction.");
                if(target!=index)apply(target);
            }};
    }
    // Unlike a device index, a LUT is addressed by its complete stored key.
    // A bad entry should never prevent another unique key from being used.
    internal static GameOption LutPicker(Func<string> read,Func<string[]> list,Action<string> apply,Action<string> log){
        const string title="Color correction";
        string[] Available(string initial){
            var all=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Distinct(list()??Array.Empty<string>(),StringComparer.Ordinal));
            var counts=new System.Collections.Generic.Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
            int empty=0;
            foreach(var item in all){
                if(string.IsNullOrWhiteSpace(item)){empty++;continue;}
                counts.TryGetValue(item,out int count);
                counts[item]=count+1;
            }
            var valid=Array.FindAll(all,x=>!string.IsNullOrWhiteSpace(x) && counts[x]==1);
            log($"LUT catalog total={all.Length} blank={empty} ambiguous={all.Length-empty-valid.Length} usable={valid.Length} currentExact={Array.IndexOf(valid,initial)>=0}");
            return valid;
        }
        Setting Edit(string section){
            string initial=read();
            var keys=Available(initial);
            if(keys.Length==0)throw new InvalidOperationException("No uniquely named LUTs loaded. Check the original menu and log.");
            if(keys.Length==1 && keys[0]==initial)throw new InvalidOperationException("Only the current LUT is available. Check the original menu.");
            bool listed=Array.IndexOf(keys,initial)>=0;
            string current=listed?initial:"[Current] "+(string.IsNullOrWhiteSpace(initial)?"Game default":initial);
            while(!listed && Array.IndexOf(keys,current)>=0)current="[Current] "+current;
            return new Setting{Type="choice",Label=title,Section=section,Choices=keys,GameRead=()=>current,
                GameWrite=value=>{
                    if(read()!=initial)throw new InvalidOperationException("Current LUT changed. Reopen the list.");
                    if(value is not string key)throw new FormatException("Select a filter.");
                    if(key==current)return;
                    if(Array.IndexOf(keys,key)<0 || Array.IndexOf(Available(initial),key)<0)
                        throw new InvalidOperationException("LUT unavailable or ambiguous. Reopen the list.");
                    apply(key);
                }};
        }
        return new GameOption(title,false,()=>{var name=read();return string.IsNullOrWhiteSpace(name)?"Game default":name;},null){Editor=Edit};
    }
    internal static GameOption Picker(string title,Func<string> read,Func<string[]> options,Action<string> set){
        Setting Edit(string section){
            string initial=read();
            string[] choices=options();
            if(string.IsNullOrWhiteSpace(initial) || Array.IndexOf(choices,initial)<0 || choices.Length<2 ||
               Array.Exists(choices,string.IsNullOrWhiteSpace) || new System.Collections.Generic.HashSet<string>(choices).Count!=choices.Length)
                throw new InvalidOperationException("No unique choices available. Use the original menu.");
            return new Setting{Type="choice",Label=title,Section=section,Choices=choices,GameRead=()=>initial,
                GameWrite=value=>{
                    var name=(string)value;
                    if(read()!=initial)throw new InvalidOperationException("Current selection changed. Reopen this editor.");
                    if(name==initial)return;
                    var fresh=options();
                    if(Array.IndexOf(choices,name)<0 || Array.IndexOf(fresh,name)<0 || Array.IndexOf(fresh,name)!=Array.LastIndexOf(fresh,name))
                        throw new InvalidOperationException("Selection no longer available.");
                    set(name);
                }};
        }
        return new GameOption(title,false,()=>read()??"Unavailable",null){Editor=Edit};
    }
    internal static GameOption Switch(string title,Func<bool> get,Action<bool> set,Func<bool> current,Action save)
        => Create(title,true,get,set,current,save,b=>b?"ON":"OFF",(old,_)=>!old);

    internal static GameOption Percent(string title,Func<float> get,Action<float> set,Func<bool> current,Action save)
    {
        float Get(){
            if(!current())throw new InvalidOperationException("Settings changed. Reopen this tab.");
            var x=get();
            return x>=0 && x<=1 ? x : throw new InvalidOperationException("Use the original menu for this range.");
        }
        void Apply(float value){
            float old=Get();
            if(old==value)return;
            try{
                set(value);
                if(Get()!=value)throw new InvalidOperationException("The game did not accept this value.");
                save();
            }catch{
                if(current())set(old);
                throw;
            }
        }
        return new GameOption(title,false,()=>$"{Get()*100:0.##}%",dir=>Apply(Math.Clamp(Get()+.01f*dir,0,1)))
            {Editor=section=>PercentageField(title,section,Get,Apply)};
    }

    static GameOption Create<T>(string title,bool binary,Func<T> get,Action<T> set,Func<bool> current,Action save,
        Func<T,string> format,Func<T,int,T> next) where T:IEquatable<T>
    {
        void RequireCurrent(){if(!current())throw new InvalidOperationException("Settings changed. Reopen this tab.");}
        string Read(){RequireCurrent();return format(get());}
        void Change(int dir){
            RequireCurrent();var old=get();var value=next(old,dir);
            if(value.Equals(old))return;
            try{
                set(value);RequireCurrent();
                if(!get().Equals(value))throw new InvalidOperationException("The game did not accept this value.");
                save();
            }catch{
                if(current())set(old);
                throw;
            }
        }
        return new GameOption(title,binary,Read,Change);
    }
}

internal readonly record struct GameRange(float Low,float High,float Scale,bool Whole){
    internal static GameRange Native(float min,float max,bool whole,string caption){
        bool percent=caption?.TrimEnd().EndsWith("%")==true && min==0 && max==1 && !whole;
        return new GameRange(min,max,percent?100:1,whole);
    }
    internal bool Valid=>float.IsFinite(Low) && float.IsFinite(High) && float.IsFinite(Scale) &&
        High>Low && Scale>0 && float.IsFinite(High*Scale) && float.IsFinite(Low*Scale) &&
        (!Whole || (Low==MathF.Round(Low) && High==MathF.Round(High)));
    internal bool Contains(float x)=>Valid && x>=Low && x<=High && (!Whole || x==MathF.Round(x));
    internal GameOption Row(string label,Func<float> read,Action<float> set){
        var r=this;
        Setting Edit(string section){
            var old=read();
            if(!r.Contains(old))throw new InvalidOperationException("Reopen General.");
            var shown=MathF.Round(old*r.Scale,4);
            object Get(){
                if(read()!=old)throw new InvalidOperationException("Value changed. Reopen this editor.");
                return shown;
            }
            return new Setting{Type="float",Section=section,Label=label,Min=r.Low*r.Scale,Max=r.High*r.Scale,
                Step=r.Whole?r.Scale:0,GameRead=Get,GameWrite=input=>{
                    Get();float x=(float)input;
                    if(x==shown)return;
                    float raw=x/r.Scale;
                    if(!r.Contains(raw))throw new FormatException("Check the range and step.");
                    set(raw);
                }};
        }
        return new GameOption(label,false,()=>(read()*r.Scale).ToString("0.####",EditLogic.Inv),null){Editor=Edit};
    }
}

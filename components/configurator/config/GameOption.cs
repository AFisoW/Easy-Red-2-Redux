using System;
namespace Redux.Settings;
internal sealed record GameOption(string Title,bool Binary,Func<string> Read,Action<int> Change)
{
    internal Func<string,Setting> Editor {get;init;}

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
    internal bool Valid=>float.IsFinite(Low) && float.IsFinite(High) && float.IsFinite(Scale) &&
        High>Low && Scale>0 && float.IsFinite(High*Scale) && float.IsFinite(Low*Scale) &&
        (!Whole || (Low==MathF.Round(Low) && High==MathF.Round(High)));
    internal bool Contains(float x)=>Valid && x>=Low && x<=High && (!Whole || x==MathF.Round(x));
    internal GameOption Row(string label,Func<float> read,Action<float> set){
        var r=this;
        Setting Edit(string section){
            var old=read();
            if(!r.Contains(old))throw new InvalidOperationException("Reopen Game menu.");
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

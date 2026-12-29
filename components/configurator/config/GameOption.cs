using System;
namespace Redux.Settings;
internal sealed record GameOption(string Title,bool Binary,Func<string> Read,Action<int> Change)
{
    internal static GameOption Switch(string title,Func<bool> get,Action<bool> set,Func<bool> current,Action save)
        => Create(title,true,get,set,current,save,b=>b?"ON":"OFF",(old,_)=>!old);

    internal static GameOption Percent(string title,Func<float> get,Action<float> set,Func<bool> current,Action save)
        => Create(title,false,()=>{var x=get();return x>=0 && x<=1 ? x : throw new InvalidOperationException("Use the original menu for this range.");},
            set,current,save,v=>$"{v*100:0.##}%",(old,dir)=>Math.Clamp(old+.01f*dir,0,1));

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

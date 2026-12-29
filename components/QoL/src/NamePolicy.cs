using System.Globalization;
namespace ER2PersonalModpack.QoL;

// Pure display policy. Never identify an actor from this text.
internal readonly record struct NamePolicy(bool Enabled,bool Replace,bool SoldierLine,bool SteamLine)
{
    internal static string Clean(string? raw)
    {
        if(string.IsNullOrWhiteSpace(raw)) return "";
        var text=new string(raw.Select(c => char.IsControl(c) || c is '\u2028' or '\u2029' ? ' ' :
            c=='<'?'‹':c=='>'?'›':c).ToArray()).Trim();
        if(text.Length<=40)return text;
        var starts=StringInfo.ParseCombiningCharacters(text);
        return starts.Length<=40?text:text[..starts[40]]+"…";
    }
    internal static int Suffix(string value)
    {
        int a=value.IndexOf(" [",StringComparison.Ordinal);
        int b=value.IndexOf(" (",StringComparison.Ordinal);
        if(b>0 && value.IndexOf(')',b)>b && (a<0||b<a))return b;
        return a>0 && value.IndexOf(']',a)>a?a:value.Length;
    }
    internal string Primary(string original,string nick,bool hud)
    {
        if(!Enabled || nick.Length==0 || string.IsNullOrWhiteSpace(original))return original;
        if(hud && !SoldierLine)return original[Suffix(original)..].TrimStart();
        return Replace?nick+original[Suffix(original)..]:original;
    }
    internal string Secondary(string original,string nick)
        => !Enabled || nick.Length==0?original:SteamLine?nick:"";
}

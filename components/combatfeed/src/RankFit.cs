using System;
using System.Globalization;
namespace ReduxCombat;
internal static class RankFit
{
    // Accept only a suffix copied unchanged from the soldier, never one inferred from the nickname.
    internal static string Tag(string original,string resolved)
    {
        if(string.IsNullOrEmpty(original)||string.IsNullOrEmpty(resolved)||original==resolved)return null;
        for(int i=1;i+2<original.Length;i++){
            if(original[i]!=' ' || original[i+1] is not ('[' or '('))continue;
            if(original.IndexOf(original[i+1]=='['?']':')',i+2)<0)continue;
            string suffix=original[i..];
            if(resolved.EndsWith(suffix,StringComparison.Ordinal))return suffix;
        }
        return null;
    }
    internal static string Fit(string name,string tag,Func<string,bool> fits)
    {
        if(fits(name))return name;
        string stem=name[..^tag.Length];
        var boundaries=StringInfo.ParseCombiningCharacters(stem);
        for(int i=boundaries.Length-1;i>0;i--){
            string candidate=stem[..boundaries[i]]+"…"+tag;
            if(fits(candidate))return candidate;
        }
        var rank=tag.Trim();
        if(fits(rank))return rank;
        // A long BH personality can exceed the available width on its own.
        int separator=rank.IndexOf('•');
        if(separator>0){
            string shortRank=rank[..separator].TrimEnd()+(rank.StartsWith("[")?"]":")");
            if(fits(shortRank))return shortRank;
        }
        return rank;
    }
}

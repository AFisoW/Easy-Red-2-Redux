using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace ER2RockTraversal;

// Accept only the known named method, or the exact interop shape observed in December.
// Resolve the pointer field without reading its value or calling the game method.
internal static class PropHook
{
    internal static MethodInfo? Resolve(Type prop, Type manager, Action<string>? report = null)
    {
        const BindingFlags local = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        var candidates = prop.GetMethods(local | BindingFlags.Instance)
            .Where(m => !m.IsSpecialName && !m.IsAbstract && !m.IsGenericMethod &&
                        m.ReturnType == typeof(void) && m.GetParameters() is [{ ParameterType: var t }] && t == manager)
            .ToArray();
        var named = candidates.Where(m => m.Name=="FinalizeInstantiation").ToArray();
        if (named.Length==1) return named[0];
        if (candidates.Length==1 && candidates[0].Name=="A")
        {
            var method=candidates[0];
            var field=prop.GetField("NativeMethodInfoPtr_A_Private_Void_DestructibleManager_0",local|BindingFlags.Static);
            var code=method.GetMethodBody()?.GetILAsByteArray();
            // The inspected Il2CppInterop wrapper loads its own method pointer at IL_001B.
            const int pos=0x1b;
            if (field is {IsPrivate:true, IsInitOnly:true} && field.FieldType==typeof(IntPtr) &&
                code!=null && code.Length>=pos+5 && code[pos]==OpCodes.Ldsfld.Value &&
                method.Module.ResolveField(BitConverter.ToInt32(code,pos+1))==field)
                return method;
        }
        report?.Invoke("Map-prop signature candidates: "+candidates.Length+" ["+string.Join(", ",candidates.Select(m=>m.Name).Take(8))+"]");
        return null;
    }
}

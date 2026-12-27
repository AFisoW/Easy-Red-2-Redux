using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
namespace Redux.Settings;
internal static class GameKeys {
 internal static IEnumerable<Setting> Read(){
    if(!SavableData.IsDataLoaded())yield break;
    var keys=SavableData.Settings?.controls?.keyboardBinding;
    if(keys==null)yield break;
    foreach(var field in typeof(KeyboardBinding).GetProperties(BindingFlags.Instance|BindingFlags.Public)){
        if(field.PropertyType!=typeof(KeyCode)||!field.CanRead||!field.CanWrite||field.Name=="noValue")continue;
        string label=Regex.Replace(field.Name.Replace('_',' ').Replace("granade","grenade").Replace("Granade","Grenade"),"([a-z])([A-Z])","$1 $2");
        yield return new Setting{
            GameId=field.Name,Section="Controls",Label=char.ToUpperInvariant(label[0])+label[1..],Type="key",
            GameRead=()=>field.GetValue(keys),GameWrite=value=>Write(keys,field,(KeyCode)value)};
    }
 }
 static void Write(KeyboardBinding keys,PropertyInfo field,KeyCode value){
    if(value>=KeyCode.JoystickButton0||!Enum.IsDefined(typeof(KeyCode),value))
        throw new InvalidOperationException("Choose a keyboard key or mouse button.");
    if(!SavableData.IsDataLoaded())throw new InvalidOperationException("Game settings are not loaded.");
    var controls=SavableData.Settings.controls;
    var data=SavableData.Data;
    if(data==null||controls?.keyboardBinding?.Pointer!=keys.Pointer)throw new InvalidOperationException("Controls changed. Reopen the panel.");
    var old=field.GetValue(keys);
    try{
        field.SetValue(keys,value);
        controls.Apply();
        if(!Equals(field.GetValue(controls.keyboardBinding),value)||!Equals(field.GetValue(GamepadsAPI.keyboardBinding),value))
            throw new InvalidOperationException("The game did not accept the binding.");
        data.SaveData(false);
        Plugin.Logger.LogInfo("Native controls saved: "+field.Name+" = "+value);
    }catch{
        field.SetValue(keys,old);controls.Apply();throw;
    }
 }
}

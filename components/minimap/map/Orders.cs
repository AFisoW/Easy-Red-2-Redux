using System;
using UnityEngine;
using UnityEngine.UI;
namespace ER2.ReduxMinimap;
public sealed partial class MinimapRunner
{
    string command="",sourceKind="";
    RawImage orderBar;
    readonly System.Collections.Generic.List<RawImage> orderLetters=new();
    static bool ValidTarget(Vector3 p)=>float.IsFinite(p.x)&&float.IsFinite(p.z);
    void ReadCommand(Squad squad,Soldier soldier){
        Vector3 point=default;Sprite icon=null;
        try{
            if(squad.GetSquadOrderDataForMiniMap(out point,out icon) && ValidTarget(point)){
                hasOrder=true;orderPosition=point;orderSprite=icon;sourceKind="native";
            }
        }catch(Exception e){if(markerError=="")Plugin.Logger.LogWarning("Native squad marker: "+e.Message);}
        var mode=squad.order;
        var leader=squad.Leader;
        bool following=mode==Order.follow && leader!=null && leader!=soldier;
        command=mode switch{
            Order.defend=>"HOLD",Order.attackFromSide=>"FLANK",Order.charge=>"CHARGE",
            Order.follow when following=>"FOLLOW",_=>""
        };
        if(!hasOrder && (following || mode is Order.defend or Order.attackFromSide or Order.charge)){
            point=following?leader.transform.position:squad.moveOrderPosition;
            if(ValidTarget(point) && (following || point.x!=0 || point.z!=0)){
                hasOrder=true;orderPosition=point;sourceKind=following?"leader":"order";
            }
        }
        if(squad.HoldFire)command=command.Length==0?"HOLD FIRE":command+"  HOLD FIRE";
    }
    void DrawCommand(float size,float scale){
        var text=Plugin.ShowOrder.Value && Plugin.ShowOrderText.Value?command:"";
        if(orderBar==null && text.Length==0)return;
        if(orderBar==null){
            orderBar=MakeImage("OrderText");
            orderBar.texture=Texture2D.whiteTexture;
            orderBar.color=new Color(0,0,0,.62f);
            orderBar.rectTransform.pivot=new Vector2(.5f,.5f);
        }
        orderBar.gameObject.SetActive(text.Length!=0);
        if(text.Length==0)return;
        float step=Math.Min(10*scale*Mathf.Clamp(Plugin.OrderTextScale.Value,.5f,2f),size*.68f/(text.Length+1));
        orderBar.rectTransform.anchoredPosition=new Vector2(size*.5f,size*.78f);
        orderBar.rectTransform.sizeDelta=new Vector2((text.Length+1)*step,step*1.65f);
        orderBar.rectTransform.SetAsLastSibling();
        while(orderLetters.Count<text.Length){
            var img=MakeImage("OrderGlyph",orderBar.transform);
            img.rectTransform.anchorMin=img.rectTransform.anchorMax=img.rectTransform.pivot=new Vector2(.5f,.5f);
            img.color=new Color(1f,.85f,.43f,1);
            orderLetters.Add(img);
        }
        for(int i=0;i<orderLetters.Count;i++){
            var img=orderLetters[i];
            img.enabled=i<text.Length && text[i]!=' ';
            if(!img.enabled)continue;
            img.texture=LetterTexture(text[i]);
            img.rectTransform.sizeDelta=new Vector2(1.42f*step,1.42f*step);
            img.rectTransform.anchoredPosition=new Vector2((i-(text.Length-1)*.5f)*step,0);
        }
    }
}

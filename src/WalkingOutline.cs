using UnityEngine;
using System;
using System.Collections.Generic;

namespace PierBuilder
{
    internal static class WalkingOutline
    {
        internal static List<Vector2> Inside(List<Vector2> points,Style style){
            var deck=style.Border(points);
            float clearance=style.seating==0?.42f:1.38f;
            var inset=new Style{rim=-clearance};
            if(inset.Error(deck)!=null)return null;
            var inner=inset.Border(deck);
            for(int i=0;i<inner.Count;i++){
                var a=inner[i];var b=inner[(i+1)%inner.Count];
                if(!Picking.Contains(deck,a)||(a-b).sqrMagnitude<.25f)return null;
                for(int j=0;j<deck.Count;j++){
                    var c=deck[j];var d=deck[(j+1)%deck.Count];
                    if(Deck.Touch(a,b,c,d))return null;
                    var ab=b-a;
                    float t=Math.Max(0,Math.Min(1,Vector2.Dot(c-a,ab)/ab.sqrMagnitude));
                    if((c-(a+t*ab)).sqrMagnitude<.04f)return null;
                }
            }
            return inner;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class DoorSlide
    {
        // The middle of the entrance as near to the wanted place as the ends of the edge and the other entrances let it.
        // It stops beside another one and jumps over it once there is room behind.
        internal static float At(Style style,int index,float length,float wanted){
            var own=style.entries[index];
            float half=Math.Min(length,style.DoorWidth(own))*.5f;
            float Fit(float x)=>Math.Max(half,Math.Min(length-half,x));
            wanted=Fit(wanted);
            var taken=new List<Vector2>();
            for(int i=0;i<style.entries.Count;i++){
                var other=style.entries[i];
                if(i==index||other.edge!=own.edge)continue;
                // A hair apart, or the rounding would count them as crossing.
                float reach=half+Math.Min(length,style.DoorWidth(other))*.5f+.002f,at=style.Center(length,other);
                taken.Add(new Vector2(at-reach,at+reach));
            }
            bool Free(float x){foreach(var gap in taken)if(x>gap.x+.0005f&&x<gap.y-.0005f)return false;return true;}
            if(Free(wanted))return wanted;
            float best=wanted,near=float.MaxValue;
            void Try(float x){
                if(Math.Abs(Fit(x)-x)>.0001f||!Free(x)||Math.Abs(x-wanted)>=near)return;
                near=Math.Abs(x-wanted);best=x;
            }
            foreach(var gap in taken){Try(gap.x);Try(gap.y);}
            return best;
        }
    }
}

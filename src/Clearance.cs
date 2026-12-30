using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // How high the decks stand over the land or the water, whichever is higher. The height on the map tells a player nothing.
    internal static class Clearance
    {
        const float Step=4;
        // Looks along the edges of every closed contour. False when there is none yet.
        internal static bool Of(Plan plan,Func<Vector2,float> top,out float low,out float high){
            low=float.MaxValue;high=float.MinValue;
            foreach(var part in plan.parts){
                if(part.points==null||part.points.Count<3)continue;
                float level=plan.Level(part);
                for(int i=0;i<part.points.Count;i++){
                    Vector2 a=part.points[i],b=part.points[(i+1)%part.points.Count];
                    int count=Math.Max(1,(int)Math.Ceiling((b-a).magnitude/Step));
                    for(int k=0;k<count;k++){
                        // A deck that goes into a slope stands on it.
                        float over=Math.Max(0,level-top(a+(b-a)*((float)k/count)));
                        low=Math.Min(low,over);high=Math.Max(high,over);
                    }
                }
            }
            return low<=high;
        }
    }
}

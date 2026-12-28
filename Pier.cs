using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal sealed class Plan
    {
        internal List<Vector2> points=new List<Vector2>();
        internal float height;
        internal Plan Copy()=>new Plan{points=new List<Vector2>(points),height=height};
    }

    internal sealed class Pier
    {
        internal readonly int Id;
        internal readonly Plan Plan;
        internal readonly Style Style;
        internal readonly List<Vector2> Border;
        internal readonly float Area;
        internal Pier(int id,Plan plan,Style style){
            Id=id;Plan=plan.Copy();Style=style.Copy();
            Border=Style.Border(Plan.points);
            float twice=0;
            for(int i=1;i<Border.Count-1;i++){
                var a=Border[i]-Border[0];var b=Border[i+1]-Border[0];
                twice+=a.x*b.y-a.y*b.x;
            }
            Area=System.Math.Abs(twice)*.5f;
        }
    }
}

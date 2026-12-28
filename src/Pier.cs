using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal sealed class Part
    {
        internal List<Vector2> points=new List<Vector2>();
        internal Style style=new Style();
        internal List<Vector2> axis=new List<Vector2>();
        internal float pathWidth;
        internal Part Copy()=>new Part{
            points=new List<Vector2>(points),
            style=style==null?new Style():style.Copy(),
            axis=axis==null?new List<Vector2>():new List<Vector2>(axis),
            pathWidth=pathWidth
        };
    }

    internal sealed class Plan
    {
        internal float height;
        internal List<Part> parts=new List<Part>{new Part()};
        internal List<Vector2> points{
            get{Ensure();return parts[0].points;}
            set{Ensure();parts[0].points=value??new List<Vector2>();}
        }
        internal void Ensure(){
            if(parts==null)parts=new List<Part>();
            if(parts.Count==0)parts.Add(new Part());
            foreach(var part in parts){
                if(part.points==null)part.points=new List<Vector2>();
                if(part.style==null)part.style=new Style();
                if(part.axis==null)part.axis=new List<Vector2>();
            }
        }
        internal Plan Copy(){
            Ensure();
            var copy=new Plan{height=height,parts=new List<Part>()};
            foreach(var part in parts)copy.parts.Add(part.Copy());
            return copy;
        }
        internal int Nodes(){
            Ensure();
            int n=0;
            foreach(var part in parts)n+=part.points.Count;
            return n;
        }
    }

    internal sealed class Pier
    {
        internal readonly int Id;
        internal readonly Plan Plan;
        internal readonly Style Style;
        internal readonly List<Vector2> Border;
        internal readonly List<List<Vector2>> Borders;
        internal readonly float Area;
        internal Pier(int id,Plan plan,Style style){
            Id=id;Plan=plan.Copy();Plan.Ensure();
            Style=(style??Plan.parts[0].style).Copy();
            Borders=new List<List<Vector2>>();
            float area=0;
            foreach(var part in Plan.parts){
                var border=part.style.Border(part.points);
                Borders.Add(border);
                float twice=0;
                for(int i=1;i<border.Count-1;i++){
                    var a=border[i]-border[0];var b=border[i+1]-border[0];
                    twice+=a.x*b.y-a.y*b.x;
                }
                area+=System.Math.Abs(twice)*.5f;
            }
            Border=Borders.Count==0?new List<Vector2>():Borders[0];
            Area=area;
        }
        internal bool Contains(Vector2 point){
            foreach(var border in Borders)if(Picking.Contains(border,point))return true;
            return false;
        }
    }
}

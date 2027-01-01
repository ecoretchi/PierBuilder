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
        // The line of a walkway that was made a contour. It can be taken back until the outline is changed. Never saved.
        internal FormerLine former;
        // Stays with the contour through editing and saving: its boats are known by it.
        internal string id=Fresh();
        internal MarinaSettings boats=new MarinaSettings();
        // A pontoon: its deck stands over the water it was last seen on, by style.overWater, and not over the pier.
        internal bool floats;
        // A pontoon has no rails along its edge, whatever its template says.
        internal bool Railed=>style.rail&&!floats;
        internal float water;
        // Why it cannot lie where it is, for the panel. Found again on every drawing.
        internal string note;
        internal static string Fresh()=>System.Guid.NewGuid().ToString("N").Substring(0,8);
        internal Part Copy()=>new Part{
            id=id,boats=boats.Copy(),floats=floats,water=water,note=note,
            points=new List<Vector2>(points),
            style=style==null?new Style():style.Copy(),
            axis=axis==null?new List<Vector2>():new List<Vector2>(axis),
            pathWidth=pathWidth,former=former
        };
    }

    internal sealed class FormerLine
    {
        internal List<Vector2> axis,points;
    }
    internal sealed class Plan
    {
        internal float height;
        internal List<Part> parts=new List<Part>{new Part()};
        internal List<Vector2> points{
            get{Ensure();return parts[0].points;}
            set{Ensure();parts[0].points=value??new List<Vector2>();}
        }
        internal float Level(Part part)=>part.floats?part.water+(part.style==null?Afloat.Over:part.style.overWater):height+(part.style==null?0:part.style.level);
        internal float Level(int part)=>Level(parts[part]);
        // Decks closer than this are one surface.
        internal const float Even=.05f;
        internal bool Flush(int a,int b)=>System.Math.Abs(Level(a)-Level(b))<Even;
        // The outlines a part can share an open side with. The others are left empty to keep the order.
        internal List<List<Vector2>> Rings(int part){
            var rings=new List<List<Vector2>>();
            for(int i=0;i<parts.Count;i++)rings.Add(Flush(i,part)?parts[i].points:new List<Vector2>());
            return rings;
        }
        internal void Ensure(){
            if(parts==null)parts=new List<Part>();
            if(parts.Count==0)parts.Add(new Part());
            foreach(var part in parts){
                if(part.points==null)part.points=new List<Vector2>();
                if(part.style==null)part.style=new Style();
                part.style.afloat=part.floats;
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
        // The highest of the decks over a point.
        internal bool Over(Vector2 point,out float level){
            level=float.MinValue;
            for(int i=0;i<Borders.Count;i++)if(Plan.Level(i)>level&&Picking.Contains(Borders[i],point))level=Plan.Level(i);
            return level>float.MinValue;
        }
        internal bool Contains(Vector2 point){
            foreach(var border in Borders)if(Picking.Contains(border,point))return true;
            return false;
        }
    }
}

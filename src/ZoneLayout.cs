using System;
using System.Collections.Generic;
using Clipper2Lib;
using UnityEngine;

namespace PierBuilder
{
    // Local millimetres keep clipping independent of map coordinates.
    internal sealed class ZoneLayout
    {
        const long Scale=1000;
        internal readonly List<List<Vector2>> boundaries=new List<List<Vector2>>();
        readonly Vector2 origin,u,v;
        internal readonly List<List<Vector2>> walks=new List<List<Vector2>>();
        internal readonly List<List<Vector2>> parks=new List<List<Vector2>>();

        ZoneLayout(List<Vector2> p){
            origin=p[0];u=(p[1]-origin).normalized;v=new Vector2(-u.y,u.x);
        }
        Path64 Local(List<Vector2> points){
            var loop=new Path64();
            foreach(var p in points)loop.Add(new Point64((long)Math.Round(Vector2.Dot(p-origin,u)*Scale),
                (long)Math.Round(Vector2.Dot(p-origin,v)*Scale)));
            if(!Clipper.IsPositive(loop))loop.Reverse();
            return loop;
        }
        static Path64 Box(long x,long y,long right,long top)=>new Path64{
            new Point64(x,y),new Point64(right,y),new Point64(right,top),new Point64(x,top)};

        // Game Areas have one boundary per entity. Cut rings through the middle
        // of a hole so the empty centre never becomes a walkable polygon.
        void Emit(Paths64 paths,List<List<Vector2>> result,int depth=0){
            if(paths.Count==0)return;
            if(depth>48)throw new InvalidOperationException("Invalid area subdivision");
            var holes=paths.FindAll(p=>!Clipper.IsPositive(p));
            if(holes.Count>0){
                holes.Sort((a,b)=>Clipper.GetBounds(a).left.CompareTo(Clipper.GetBounds(b).left));
                var h=Clipper.GetBounds(holes[holes.Count/2]);
                var b=Clipper.GetBounds(paths);
                long x=(h.left+h.right)/2;
                if(x<=b.left||x>=b.right)throw new InvalidOperationException("Degenerate area");
                foreach(var rect in new[]{Box(b.left,b.top,x,b.bottom),Box(x,b.top,b.right,b.bottom)})
                    Emit(Clipper.Intersect(paths,new Paths64{rect},FillRule.NonZero),result,depth+1);
                return;
            }
            foreach(var path in paths){
                if(Clipper.Area(path)<.05*Scale*Scale)continue;
                var loop=new List<Vector2>();
                foreach(var p in Clipper.TrimCollinear(path))
                    loop.Add(origin+u*((float)p.X/Scale)+v*((float)p.Y/Scale));
                if(loop.Count>=3)result.Add(loop);
            }
        }
        // Cut a regular lattice out of the usable interior. Only the tiles at
        // the outside are clipped; a full tile never includes the gap.
        static void Bands(Paths64 cuts,Rect64 bounds,bool horizontal,long tile,long gap){
            long lo=horizontal?bounds.top:bounds.left, hi=horizontal?bounds.bottom:bounds.right;
            long pitch=tile+gap;
            long count=(hi-lo+gap+pitch-1)/pitch;
            long first=(lo+hi-(count-2)*pitch-gap)/2;
            for(long i=0;i<count-1;i++){
                long start=first+i*pitch;
                cuts.Add(horizontal?Box(bounds.left,start,bounds.right,start+gap):
                                    Box(start,bounds.top,start+gap,bounds.bottom));
            }
        }
        internal static ZoneLayout Create(Plan plan,bool park){
            plan.Ensure();
            if(plan.parts[0].points.Count<3)return null;
            var layout=new ZoneLayout(plan.parts[0].points);
            var deck=new Paths64();
            var furniture=new Paths64();
            foreach(var part in plan.parts){
                if(part.points.Count<3)return null;
                var path=layout.Local(part.style.Border(part.points));
                deck.Add(path);
                if(part.style.seating!=0)furniture.Add(path);
            }
            deck=Clipper.Union(deck,FillRule.NonZero);
            var safe=Clipper.InflatePaths(deck,-420,JoinType.Miter,EndType.Polygon);
            if(furniture.Count>0){
                var deeper=Clipper.InflatePaths(deck,-1380,JoinType.Miter,EndType.Polygon);
                safe=Clipper.Union(Clipper.Difference(safe,furniture,FillRule.NonZero),deeper,FillRule.NonZero);
            }
            foreach(var part in plan.parts)
                if(Clipper.Intersect(safe,new Paths64{layout.Local(part.points)},FillRule.NonZero).Count==0)return null;
            var settings=plan.parts[0].style;
            long gap=(long)Math.Round(Math.Max(1,Math.Min(10,settings.walkWidth))*Scale);
            long tile=(long)Math.Round(Math.Max(0,Math.Min(300,settings.tileSize))*Scale);
            var core=Clipper.InflatePaths(safe,-gap,JoinType.Miter,EndType.Polygon);
            if(park&&core.Count!=0&&tile>0){
                var cuts=new Paths64();
                var bounds=Clipper.GetBounds(core);
                Bands(cuts,bounds,true,tile,gap);
                Bands(cuts,bounds,false,tile,gap);
                if(cuts.Count>0)core=Clipper.Difference(core,cuts,FillRule.NonZero);
                layout.Emit(core,layout.parks);
            }
            foreach(var path in core){
                var ring=new List<Vector2>();
                foreach(var p in path)ring.Add(layout.origin+layout.u*((float)p.X/Scale)+layout.v*((float)p.Y/Scale));
                layout.boundaries.Add(ring);
            }
            layout.Emit(Clipper.Difference(safe,core,FillRule.NonZero),layout.walks);
            return layout.walks.Count==0?null:layout;
        }
    }
}

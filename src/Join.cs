using System;
using System.Collections.Generic;
using Clipper2Lib;
using UnityEngine;

namespace PierBuilder
{
    internal static class Join
    {
        internal const float Touch=.08f;
        internal static List<Vector2> Shared(List<Vector2> ring,int edge,List<List<Vector2>> others){
            var spans=new List<Vector2>();
            if(ring==null||edge<0||edge>=ring.Count||others==null)return spans;
            var a=ring[edge];var b=ring[(edge+1)%ring.Count];
            float length=(b-a).magnitude;
            if(length<.05f)return spans;
            foreach(var other in others){
                if(other==null||other.Count<2)continue;
                for(int i=0;i<other.Count;i++){
                    if(!Overlap(a,b,other[i],other[(i+1)%other.Count],out float t0,out float t1))continue;
                    spans.Add(new Vector2(t0*length,t1*length));
                }
            }
            return Merge(spans);
        }
        internal static List<Vector2> Merge(List<Vector2> spans){
            spans.Sort((x,y)=>x.x.CompareTo(y.x));
            var merged=new List<Vector2>();
            foreach(var span in spans){
                if(span.y-span.x<.05f)continue;
                if(merged.Count==0||span.x>merged[merged.Count-1].y+.02f)merged.Add(span);
                else merged[merged.Count-1]=new Vector2(merged[merged.Count-1].x,Mathf.Max(merged[merged.Count-1].y,span.y));
            }
            return merged;
        }
        internal static bool Overlap(Vector2 a,Vector2 b,Vector2 c,Vector2 d,out float t0,out float t1){
            t0=t1=0;
            var span=b-a;float length=span.magnitude;
            if(length<.05f||(d-c).sqrMagnitude<.0025f)return false;
            var u=span/length;
            if(Mathf.Abs(Cross(u,(d-c).normalized))>.02f)return false;
            if(Mathf.Abs(Cross(u,c-a))>Touch||Mathf.Abs(Cross(u,d-a))>Touch)return false;
            float c0=Vector2.Dot(c-a,u),c1=Vector2.Dot(d-a,u);
            float lo=Mathf.Max(0,Mathf.Min(c0,c1)),hi=Mathf.Min(length,Mathf.Max(c0,c1));
            if(hi-lo<.05f)return false;
            t0=lo/length;t1=hi/length;return true;
        }
        // Two contours overlap when one goes deeper than this into the other. Less is float noise on turned edges.
        internal const float Depth=.005f;
        const double Scale=10000;
        internal static bool InteriorsOverlap(List<Vector2> a,List<Vector2> b){
            if(a==null||b==null||a.Count<3||b.Count<3)return false;
            Bounds(a,out var lowA,out var highA);Bounds(b,out var lowB,out var highB);
            if(lowA.x>=highB.x||lowB.x>=highA.x||lowA.y>=highB.y||lowB.y>=highA.y)return false;
            // Both contours shrink by half and share an origin, so the order of the arguments does not matter.
            var origin=Vector2.Min(lowA,lowB);
            return Clipper.Intersect(Core(a,origin),Core(b,origin),FillRule.NonZero).Count>0;
        }
        // The whole area lies inside the contour, bays and notches included.
        internal static bool Covers(List<Vector2> ring,List<Vector2> area){
            if(ring==null||area==null||ring.Count<3||area.Count<3)return false;
            var core=Core(area,ring[0]);
            return core.Count>0&&Clipper.Difference(core,new Paths64{Local(ring,ring[0])},FillRule.NonZero).Count==0;
        }
        static Paths64 Core(List<Vector2> ring,Vector2 origin)=>
            Clipper.InflatePaths(new Paths64{Local(ring,origin)},-Depth*.5*Scale,JoinType.Miter,EndType.Polygon);
        static Path64 Local(List<Vector2> ring,Vector2 origin){
            var loop=new Path64();
            foreach(var point in ring){
                var d=point-origin;
                loop.Add(new Point64((long)Math.Round(d.x*Scale),(long)Math.Round(d.y*Scale)));
            }
            if(!Clipper.IsPositive(loop))loop.Reverse();
            return loop;
        }
        static void Bounds(List<Vector2> ring,out Vector2 low,out Vector2 high){
            low=high=ring[0];
            foreach(var point in ring){low=Vector2.Min(low,point);high=Vector2.Max(high,point);}
        }
        static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
        // Points may stand in the middle of a straight side, left by a deck that once met it there. They do not divide it:
        // first and last are the edges at the two ends of the whole side.
        internal const float Bend=.01f;
        static void Side(List<Vector2> ring,int edge,out int first,out int last){
            int n=ring.Count;first=last=edge;int from=edge,to=edge+1;
            bool Flat(int a,int b){
                var p=ring[(a%n+n)%n];var span=ring[(b%n+n)%n]-p;float length=span.magnitude,far=0;
                if(length<.05f)return false;
                for(int i=a+1;i<=b;i++){
                    var d=ring[(i%n+n)%n]-p;float along=Vector2.Dot(d,span)/length;
                    if(along<=far||Mathf.Abs(Cross(span,d))/length>Bend)return false;
                    far=along;
                }
                return true;
            }
            while(to-from<n-2&&Flat(from,to+1))to++;
            while(to-from<n-2&&Flat(from-1,to))from--;
            first=(from%n+n)%n;last=((to-1)%n+n)%n;
        }
        // Whether both edges belong to one straight side.
        internal static bool SameSide(List<Vector2> ring,int a,int b){
            if(ring==null||a<0||b<0||a>=ring.Count||b>=ring.Count)return false;
            if(a==b)return true;
            int n=ring.Count;Side(ring,a,out int first,out int last);
            return (b-first+n)%n<=(last-first+n)%n;
        }
        // The contour without the points in the middle of this side, which comes as its first edge. Unchanged when there are none.
        internal static List<Vector2> Whole(List<Vector2> ring,int edge,out int side){
            side=edge;
            if(ring==null||edge<0||edge>=ring.Count)return ring;
            Side(ring,edge,out int first,out int last);
            if(first==last)return ring;
            int n=ring.Count;var whole=new List<Vector2>{ring[first]};side=0;
            for(int i=(last+1)%n;i!=first;i=(i+1)%n)whole.Add(ring[i]);
            return whole;
        }
        internal static List<Vector2>[] Cuts(List<Vector2> points,List<Vector2> border,List<List<Vector2>> others){
            int n=border==null?0:border.Count;
            var cuts=new List<Vector2>[n];
            if(points==null||points.Count!=n)return cuts;
            for(int i=0;i<n;i++){
                var spans=Shared(points,i,others);
                float from=(points[(i+1)%n]-points[i]).magnitude;
                float to=(border[(i+1)%n]-border[i]).magnitude;
                float scale=from<.001f?1:to/from;
                var mapped=new List<Vector2>();
                foreach(var span in spans)mapped.Add(new Vector2(span.x*scale,span.y*scale));
                cuts[i]=mapped;
            }
            return cuts;
        }
        internal static bool NearEdge(List<Vector2> ring,Vector2 cursor,out Vector2 point,float reach=Touch){
            point=cursor;float best=reach*reach;bool hit=false;
            if(ring==null)return false;
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var span=ring[(i+1)%ring.Count]-a;
                float length=span.sqrMagnitude;
                if(length<.0001f)continue;
                float t=Mathf.Clamp01(Vector2.Dot(cursor-a,span)/length);
                var q=a+span*t;float d=(q-cursor).sqrMagnitude;
                if(d>best)continue;
                best=d;point=q;hit=true;
            }
            return hit;
        }
    }
}

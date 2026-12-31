using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class Snap
    {
        internal static Vector2 Align(List<Vector2> p,Vector2 q,out int along,out int across,int ignore=-1){
            along=across=-1;
            if(p.Count<2)return q;
            var u=(ignore==0||ignore==1?(p[(ignore+2)%p.Count]-p[(ignore+1)%p.Count]):p[1]-p[0]).normalized;var v=new Vector2(-u.y,u.x);
            float x=.55f,y=.55f;
            for(int i=0;i<p.Count;i++){
                if(i==ignore)continue;
                var delta=p[i]-q;
                float dx=Vector2.Dot(delta,u),dy=Vector2.Dot(delta,v);
                if(Math.Abs(dx)<Math.Abs(x)){x=dx;across=i;}
                if(Math.Abs(dy)<Math.Abs(y)){y=dy;along=i;}
            }
            return q+(across<0?Vector2.zero:u*x)+(along<0?Vector2.zero:v*y);
        }
        const float DiagReach=.985f;
        static Vector2 Turn45(Vector2 axis,bool left){
            const float s=.70710678f;
            return left?new Vector2(axis.x-axis.y,axis.x+axis.y)*s:new Vector2(axis.x+axis.y,axis.y-axis.x)*s;
        }
        internal static bool Diagonal(Vector2 axis,Vector2 delta,out Vector2 dir){
            dir=default;
            float length=delta.magnitude;
            if(length<.001f||axis.sqrMagnitude<.0001f)return false;
            axis=axis.normalized;
            var toward=delta/length;
            float best=-2f;
            foreach(var turn in new[]{Turn45(axis,true),Turn45(axis,false),-Turn45(axis,true),-Turn45(axis,false)}){
                float dot=Vector2.Dot(turn,toward);
                if(dot>best){best=dot;dir=turn;}
            }
            return best>=DiagReach;
        }
        static bool Cross(Vector2 a,Vector2 da,Vector2 b,Vector2 db,out Vector2 hit){
            hit=default;
            float det=da.x*db.y-da.y*db.x;
            if(Math.Abs(det)<1e-5f)return false;
            var d=b-a;
            hit=a+da*((d.x*db.y-d.y*db.x)/det);
            return true;
        }
        static Vector2 Along(Vector2 corner,Vector2 dir,Vector2 cursor){
            float t=Math.Max(0,Vector2.Dot(cursor-corner,dir));
            return corner+dir*t;
        }
        internal static Vector2 Follow(List<Vector2> p,int index,Vector2 cursor,out int fromA,out int fromB,out bool caught){
            fromA=fromB=-1;caught=false;
            int n=p.Count;
            if(n<3||index<0||index>=n)return cursor;
            int prev=(index+n-1)%n,next=(index+1)%n;
            bool Line(int corner,int far,out Vector2 at,out float dist,out float along){
                at=default;dist=float.MaxValue;along=0;
                var span=p[corner]-p[far];
                if(span.sqrMagnitude<.0001f)return false;
                var dir=span.normalized;
                along=Vector2.Dot(cursor-p[corner],dir);
                at=p[corner]+dir*along;
                dist=(cursor-at).magnitude;
                return along>=.3f&&dist<1.6f;
            }
            bool hitA=Line(prev,(prev+n-1)%n,out var atA,out var distA,out _);
            bool hitB=Line(next,(next+1)%n,out var atB,out var distB,out _);
            const float reach=.55f;
            if(hitA&&hitB&&Cross(p[prev],(p[prev]-p[(prev+n-1)%n]).normalized,p[next],(p[next]-p[(next+1)%n]).normalized,out var meet)
             &&Vector2.Dot(meet-p[prev],(p[prev]-p[(prev+n-1)%n]).normalized)>0
             &&Vector2.Dot(meet-p[next],(p[next]-p[(next+1)%n]).normalized)>0
             &&(meet-cursor).sqrMagnitude<2.56f){
                fromA=prev;fromB=next;
                if((meet-cursor).magnitude<=reach){caught=true;return meet;}
                return cursor;
            }
            if(hitA&&(!hitB||distA<=distB)){
                fromA=prev;
                if(distA<=reach){caught=true;return atA;}
                return cursor;
            }
            if(hitB){
                fromB=next;
                if(distB<=reach){caught=true;return atB;}
            }
            return cursor;
        }
        internal static Vector2 Pull(List<Vector2> p,int index,Vector2 cursor,out int fromA,out int fromB){
            fromA=fromB=-1;
            int n=p.Count;
            if(n<3||index<0||index>=n)return cursor;
            int prev=(index+n-1)%n,next=(index+1)%n;
            var chord=p[next]-p[prev];
            bool Guide(int corner,int far,out Vector2 dir){
                var delta=cursor-p[corner];
                if(Diagonal(p[corner]-p[far],delta,out dir))return true;
                return chord.sqrMagnitude>.001f&&Diagonal(chord,delta,out dir);
            }
            bool hitA=Guide(prev,(prev+n-1)%n,out var dirA);
            bool hitB=Guide(next,(next+1)%n,out var dirB);
            if(hitA&&hitB&&Cross(p[prev],dirA,p[next],dirB,out var meet)
             &&Vector2.Dot(meet-p[prev],dirA)>0&&Vector2.Dot(meet-p[next],dirB)>0
             &&(meet-cursor).sqrMagnitude<2.25f){
                fromA=prev;fromB=next;return meet;
            }
            if(hitA&&hitB){
                var a=Along(p[prev],dirA,cursor);var b=Along(p[next],dirB,cursor);
                if((a-cursor).sqrMagnitude<=(b-cursor).sqrMagnitude){fromA=prev;return a;}
                fromB=next;return b;
            }
            if(hitA){fromA=prev;return Along(p[prev],dirA,cursor);}
            if(hitB){fromB=next;return Along(p[next],dirB,cursor);}
            return cursor;
        }
        static bool Square(Vector2 previous,Vector2 delta,ref Vector2 dir,ref float length){
            if(previous.sqrMagnitude<.0001f)return false;
            previous=previous.normalized;
            if(Math.Abs(Vector2.Dot(previous,dir))>.985f){dir=previous*(Vector2.Dot(previous,dir)<0?-1:1);return true;}
            if(Math.Abs(Vector2.Dot(previous,dir))<.174f){
                var normal=new Vector2(-previous.y,previous.x);
                dir=Vector2.Dot(normal,dir)<0?-normal:normal;
                length=Vector2.Dot(delta,dir);
                return true;
            }
            return false;
        }
        // The set angles the cursor is at, seen from the two neighbours of a point. index==p.Count is a point not placed yet.
        internal static List<(int corner,Vector2 dir)> Angles(List<Vector2> p,int index,Vector2 cursor,bool right,bool diagonal,Vector2 basis=default,Vector2 basis2=default){
            var found=new List<(int,Vector2)>();int n=p.Count;bool fresh=index>=n;
            void Add(int corner,Vector2 way,float reach,bool both){
                var delta=cursor-p[corner];float length=delta.magnitude;
                if(length<.3f||way.sqrMagnitude<.0001f)return;
                var dir=delta/length;
                if(!(right&&Square(way,delta,ref dir,ref length))&&!(diagonal&&Diagonal(way,delta,out dir)))return;
                // Straight back over the edge before is no place for a point.
                if(!both&&Vector2.Dot(dir,way.normalized)<-.999f)return;
                if(Aside(p[corner],dir,cursor)<=reach)found.Add((corner,dir));
            }
            if(n==0)return found;
            if(n==1){if(fresh){Add(0,basis,float.MaxValue,true);Add(0,basis2,float.MaxValue,true);}return found;}
            int prev=(index+n-1)%n;Add(prev,p[prev]-p[(prev+n-1)%n],float.MaxValue,false);
            // The other neighbour holds only close to its line, or no place would be left between the two.
            if(n>=3){int next=fresh?0:(index+1)%n;Add(next,p[next]-p[(next+1)%n],1.6f,false);}
            return found;
        }
        static float Aside(Vector2 from,Vector2 dir,Vector2 q)=>Math.Abs(dir.x*(q.y-from.y)-dir.y*(q.x-from.x));
        // How far from the cursor the line of an angle may meet an edge.
        internal static float Reach(Vector2 from,Vector2 dir,Vector2 cursor)=>PathAim.Reach+2*Aside(from,dir,cursor);
        // Where the line of an angle meets an edge that may be curved: edge gives the nearest place on it and its direction there.
        internal delegate bool Nearest(Vector2 q,out Vector2 at,out Vector2 axis);
        internal static bool Meet(Vector2 from,Vector2 dir,Vector2 cursor,Vector2 at,Vector2 axis,Nearest edge,out Vector2 hit){
            hit=cursor;float reach=Reach(from,dir,cursor);
            for(int i=0;i<4;i++){
                if(axis.sqrMagnitude<.0001f||!Cross(from,dir,at,axis.normalized,out hit))return false;
                if(Vector2.Dot(hit-from,dir)<.3f||(hit-cursor).magnitude>reach)return false;
                if(!edge(hit,out at,out axis))return false;
                if((at-hit).sqrMagnitude<.0001f)return true;
            }
            return (at-hit).sqrMagnitude<.0025f;
        }
        internal static Vector2 Resolve(List<Vector2> p,Vector2 cursor,bool right,bool grid,bool magnet,out bool close,int step=8,bool diagonal=false,Vector2 basis=default,Vector2 basis2=default)
        {
            int n=p.Count;
            close=false;
            if(n==0)return cursor;
            var start=p[n-1];
            bool Near(Vector2 q)=>n>=3 && (q-p[0]).sqrMagnitude<=(magnet?1.44f:.09f);
            if(Near(cursor)){close=true;return p[0];}
            var delta=cursor-start;
            float length=delta.magnitude;
            if(length<.001f)return start;
            var dir=delta/length;
            if(right && n>=2)Square(start-p[n-2],delta,ref dir,ref length);
            else if(right && n==1){
                var straight=dir;var span=length;bool hit=Square(basis,delta,ref dir,ref length);
                if(basis2.sqrMagnitude>.0001f){
                    var other=straight;var otherLength=span;
                    if(Square(basis2,delta,ref other,ref otherLength)&&(!hit||(start+other*otherLength-cursor).sqrMagnitude<(start+dir*length-cursor).sqrMagnitude)){
                        dir=other;length=otherLength;
                    }
                }
            }
            if(diagonal && n>=2 && Diagonal(start-p[n-2],delta,out var slant)){
                dir=slant;
                length=Math.Max(0,Vector2.Dot(delta,dir));
            }
            if(grid)length=step*(float)Math.Round(length/step,MidpointRounding.AwayFromZero);
            var result=start+dir*length;
            if(Near(result)){close=true;return p[0];}
            return result;
        }
    }
}


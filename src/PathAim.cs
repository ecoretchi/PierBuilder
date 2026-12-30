using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Where the next point of a walkway goes. Geometry only, contours come as rings.
    internal static class PathAim
    {
        internal const float Reach=1.2f;
        static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;

        // The nearest edge. A corner wins only when it is close, so a walkway does not hang over it by accident.
        internal static bool Edge(List<List<Vector2>> rings,Vector2 raw,float reach,out Vector2 point,out Vector2 axis){
            point=raw;axis=default;float best=reach*reach;bool hit=false;
            foreach(var ring in rings)for(int i=0;i<ring.Count;i++){
                var a=ring[i];var span=ring[(i+1)%ring.Count]-a;float length=span.sqrMagnitude;
                if(length<.0001f)continue;
                var q=a+span*Mathf.Clamp01(Vector2.Dot(raw-a,span)/length);float d=(q-raw).sqrMagnitude;
                if(d>=best)continue;
                best=d;point=q;axis=span;hit=true;
            }
            if(!hit)return false;
            best=Mathf.Min(reach,.45f);best*=best;
            foreach(var ring in rings)foreach(var q in ring){float d=(q-raw).sqrMagnitude;if(d<best){best=d;point=q;}}
            return true;
        }
        // Turns from the segment before, or from the edge the walkway starts at. caught: the direction is one of the set angles.
        internal static Vector2 Turn(Vector2 from,Vector2 basis,Vector2 basis2,Vector2 raw,bool right,bool grid,bool angle45,int step,out bool caught){
            var found=One(from,basis,raw,right,grid,angle45,step,out caught);
            if(basis2.sqrMagnitude<.0001f)return found;
            var other=One(from,basis2,raw,right,grid,angle45,step,out bool second);
            if(!second||(caught&&(found-raw).sqrMagnitude<=(other-raw).sqrMagnitude))return found;
            caught=true;return other;
        }
        static Vector2 One(Vector2 from,Vector2 basis,Vector2 raw,bool right,bool grid,bool angle45,int step,out bool caught){
            caught=false;
            var nodes=basis.sqrMagnitude<.0001f?new List<Vector2>{from}:new List<Vector2>{from-basis,from};
            var q=Snap.Resolve(nodes,raw,right,grid,false,out _,step,angle45);
            var way=q-from;
            if(nodes.Count<2||way.sqrMagnitude<.0001f)return q;
            float dot=Mathf.Abs(Vector2.Dot(basis.normalized,way.normalized)),cross=Mathf.Abs(Cross(basis.normalized,way.normalized));
            caught=(right&&Mathf.Min(dot,cross)<.001f)||(angle45&&Mathf.Abs(dot-cross)<.001f);
            return q;
        }
        // Where the line meets an edge near the cursor, so the angle and the contact both hold.
        internal static bool Meet(List<List<Vector2>> rings,Vector2 from,Vector2 dir,Vector2 raw,float reach,out Vector2 point){
            point=raw;float best=reach*reach;bool hit=false;
            foreach(var ring in rings)for(int i=0;i<ring.Count;i++){
                var a=ring[i];var span=ring[(i+1)%ring.Count]-a;float det=Cross(dir,span);
                if(Mathf.Abs(det)<.0001f)continue;
                float t=Cross(a-from,span)/det,s=Cross(a-from,dir)/det;
                if(t<.3f||s<-.0001f||s>1.0001f)continue;
                var q=from+dir*t;float d=(q-raw).sqrMagnitude;
                if(d>=best)continue;
                best=d;point=q;hit=true;
            }
            return hit;
        }
        // In line with nodes already standing. A set direction (dir) is kept.
        internal static Vector2 Guide(List<List<Vector2>> lists,Vector2 q,Vector2 from,Vector2 dir,List<Vector2> marks){
            marks.Clear();
            float best=float.MaxValue;var found=q;List<Vector2> chosen=null;int one=-1,two=-1;
            foreach(var nodes in lists){
                if(nodes.Count<2)continue;
                var next=Snap.Align(nodes,q,out int along,out int across);
                if(along<0&&across<0)continue;
                if(dir.sqrMagnitude>.0001f){
                    float turn=Mathf.Abs(Vector2.Dot((nodes[1]-nodes[0]).normalized,dir));
                    if(turn>.001f&&turn<.999f)continue;
                    next=from+dir*Vector2.Dot(next-from,dir);
                }
                float d=(next-q).sqrMagnitude;
                if(d>=best)continue;
                best=d;found=next;chosen=nodes;one=along;two=across;
            }
            if(chosen==null)return q;
            var u=(chosen[1]-chosen[0]).normalized;
            foreach(int i in new[]{one,two}){
                if(i<0||(chosen[i]-from).sqrMagnitude<.0001f)continue;
                var line=found-chosen[i];
                if(Mathf.Min(Mathf.Abs(Vector2.Dot(line,u)),Mathf.Abs(Cross(line,u)))<.01f)marks.Add(chosen[i]);
            }
            return found;
        }
    }
}

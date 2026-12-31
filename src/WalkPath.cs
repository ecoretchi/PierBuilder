using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class WalkPath
    {
        // The widest walkway that can be drawn, in metres.
        internal const float Widest=14;
        internal static bool Sides(List<Vector2> axis,float width,out List<Vector2> left,out List<Vector2> right,List<List<Vector2>> rings=null){
            left=null;right=null;
            if(axis==null||axis.Count<2||width<.5f)return false;
            var clean=new List<Vector2>();
            foreach(var q in axis)if(clean.Count==0||(q-clean[clean.Count-1]).sqrMagnitude>.01f)clean.Add(q);
            if(clean.Count<2)return false;
            float half=width*.5f;
            left=new List<Vector2>();
            right=new List<Vector2>();
            for(int i=0;i<clean.Count;i++){
                Vector2 dir;
                if(i==0)dir=(clean[1]-clean[0]).normalized;
                else if(i==clean.Count-1)dir=(clean[i]-clean[i-1]).normalized;
                else{
                    var a=(clean[i]-clean[i-1]).normalized;
                    var b=(clean[i+1]-clean[i]).normalized;
                    dir=(a+b).sqrMagnitude<.0001f?b:(a+b).normalized;
                }
                var n=new Vector2(-dir.y,dir.x);
                float scale=half;
                if(i>0&&i<clean.Count-1){
                    var prev=(clean[i]-clean[i-1]).normalized;
                    float turn=Mathf.Abs(Vector2.Dot(n,new Vector2(-prev.y,prev.x)));
                    scale=half/Mathf.Max(.35f,turn);
                }
                left.Add(clean[i]+n*scale);
                right.Add(clean[i]-n*scale);
            }
            if(rings!=null){
                int last=clean.Count-1;
                Seat(clean[0],clean[1]-clean[0],rings,left,right,0);
                Seat(clean[last],clean[last-1]-clean[last],rings,left,right,last);
            }
            return true;
        }
        // An end that stands on a contour is cut along its edge, so the whole end touches and not just one corner.
        static void Seat(Vector2 end,Vector2 into,List<List<Vector2>> rings,List<Vector2> left,List<Vector2> right,int i){
            float room=into.magnitude,best=.34f;var dir=into/room;Vector2 edge=default;
            foreach(var ring in rings)for(int k=0;k<ring.Count;k++){
                var a=ring[k];var span=ring[(k+1)%ring.Count]-a;float length=span.magnitude;
                if(length<.05f)continue;
                if((a+span*Mathf.Clamp01(Vector2.Dot(end-a,span)/(length*length))-end).magnitude>Join.Touch)continue;
                var u=span/length;float turn=Mathf.Abs(dir.x*u.y-dir.y*u.x);
                if(turn>best){best=turn;edge=u;}
            }
            if(edge==default)return;
            float Slide(Vector2 p)=>((end.x-p.x)*edge.y-(end.y-p.y)*edge.x)/(dir.x*edge.y-dir.y*edge.x);
            float l=Slide(left[i]),r=Slide(right[i]);
            if(Mathf.Max(l,r)>room-.3f)return;
            left[i]+=dir*l;right[i]+=dir*r;
        }
        internal static List<Vector2> Outline(List<Vector2> axis,float width,List<List<Vector2>> rings=null){
            if(!Sides(axis,width,out var left,out var right,rings))return null;
            var ring=new List<Vector2>(left);
            for(int i=right.Count-1;i>=0;i--)ring.Add(right[i]);
            return ring;
        }
    }
}

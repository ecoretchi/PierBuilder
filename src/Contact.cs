using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal enum Upper { Level, A, B }

    // Where one edge of contour A meets one edge of contour B, and how far apart the two decks are in height.
    internal struct Contact
    {
        internal const float Even=.001f;

        internal int edgeA,edgeB;
        // The segment lies on edge A and runs in the direction of edge A.
        internal Vector2 from,to;
        // Shares of edge A and of edge B, each rising along its own edge.
        internal float a0,a1,b0,b1;
        // Height of B minus height of A, metres.
        internal float delta;
        internal Upper upper;
        internal float Length=>(to-from).magnitude;

        internal static bool Find(List<Vector2> a,int edgeA,float heightA,List<Vector2> b,int edgeB,float heightB,out Contact contact){
            contact=default;
            if(a==null||b==null||a.Count<3||b.Count<3)return false;
            if(edgeA<0||edgeA>=a.Count||edgeB<0||edgeB>=b.Count)return false;
            float delta=heightB-heightA;
            if(float.IsNaN(delta)||float.IsInfinity(delta))return false;
            var p=a[edgeA];var q=a[(edgeA+1)%a.Count];
            var r=b[edgeB];var s=b[(edgeB+1)%b.Count];
            // Overlap measures the second edge against the line of the first, so a long edge can fail against a short one.
            if(!Join.Overlap(p,q,r,s,out float a0,out float a1)){
                if(!Join.Overlap(r,s,p,q,out float t0,out float t1))return false;
                Order(Share(p,q,Vector2.Lerp(r,s,t0)),Share(p,q,Vector2.Lerp(r,s,t1)),out a0,out a1);
            }
            var from=p+(q-p)*a0;var to=p+(q-p)*a1;
            if((to-from).magnitude<.05f-1e-3f||Join.InteriorsOverlap(a,b))return false;
            Order(Share(r,s,from),Share(r,s,to),out float b0,out float b1);
            contact=new Contact{
                edgeA=edgeA,edgeB=edgeB,from=from,to=to,a0=a0,a1=a1,b0=b0,b1=b1,delta=delta,
                upper=Math.Abs(delta)<=Even?Upper.Level:delta>0?Upper.B:Upper.A
            };
            return true;
        }
        static float Share(Vector2 a,Vector2 b,Vector2 point)=>Mathf.Clamp01(Vector2.Dot(point-a,b-a)/(b-a).sqrMagnitude);
        static void Order(float x,float y,out float low,out float high){low=Math.Min(x,y);high=Math.Max(x,y);}
    }
}

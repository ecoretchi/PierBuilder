using System.Collections.Generic;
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
        internal static bool InteriorsOverlap(List<Vector2> a,List<Vector2> b){
            if(a==null||b==null||a.Count<3||b.Count<3)return false;
            for(int i=0;i<a.Count;i++){
                var a0=a[i];var a1=a[(i+1)%a.Count];
                for(int j=0;j<b.Count;j++){
                    var b0=b[j];var b1=b[(j+1)%b.Count];
                    if(Overlap(a0,a1,b0,b1,out _,out _))continue;
                    if(Deck.Touch(a0,a1,b0,b1)&&Crosses(a0,a1,b0,b1))return true;
                }
            }
            return Inside(a,b)||Inside(b,a);
        }
        static bool Inside(List<Vector2> ring,List<Vector2> other){
            for(int i=0;i<ring.Count;i++){
                var mid=(ring[i]+ring[(i+1)%ring.Count])*.5f;
                if(OnEdge(other,mid))continue;
                if(Picking.Contains(other,mid))return true;
            }
            var center=Vector2.zero;
            foreach(var q in ring)center+=q;
            center/=ring.Count;
            return !OnEdge(other,center)&&Picking.Contains(other,center);
        }
        internal static bool OnEdge(List<Vector2> ring,Vector2 point){
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var span=ring[(i+1)%ring.Count]-a;
                float length=span.sqrMagnitude;
                if(length<.0001f)continue;
                float t=Mathf.Clamp01(Vector2.Dot(point-a,span)/length);
                if((point-(a+span*t)).sqrMagnitude<=Touch*Touch)return true;
            }
            return false;
        }
        static bool Crosses(Vector2 a,Vector2 b,Vector2 c,Vector2 d){
            float ab1=Cross(b-a,c-a),ab2=Cross(b-a,d-a),cd1=Cross(d-c,a-c),cd2=Cross(d-c,b-c);
            return ab1*ab2<0&&cd1*cd2<0;
        }
        static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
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

using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Where along the sides of a contour furniture may stand, so that people still get past it. The furniture and the
    // walking area both ask here, that is why they always agree.
    internal static class Seating
    {
        // The walk keeps this far off a side with furniture.
        internal const float Taken=1.38f;
        // The walk between furniture on both sides is measured once: narrower than One there is no furniture,
        // narrower than Both it stands on one side only.
        internal const float Both=1.84f,One=1.42f;
        // The same as widths of the deck.
        internal const float Pair=Both+Taken*2,Single=One+Taken*2;
        const float Step=.25f,Tiny=.001f;

        // Metres along every side, or null when furniture may stand anywhere. shared: the openings to the neighbours.
        internal static List<Vector2>[] Stretches(List<Vector2> border,Style style,List<Vector2>[] shared=null){
            int n=border.Count;if(n<3)return null;
            float turn=Flight.Turn(border)>0?1:-1;
            var u=new Vector2[n];var length=new float[n];var closed=new bool[n];var inner=new bool[n];
            for(int i=0;i<n;i++){
                var span=border[(i+1)%n]-border[i];length[i]=span.magnitude;u[i]=length[i]<Tiny?Vector2.zero:span/length[i];
                // A side with an exit or an opening has no furniture at all.
                closed[i]=style.OnEdge(i).Count>0||shared!=null&&i<shared.Length&&shared[i]!=null&&shared[i].Count>0;
            }
            // Corners that point into the deck narrow it as well as sides do.
            for(int i=0;i<n;i++){var before=u[(i+n-1)%n];inner[i]=(before.x*u[i].y-before.y*u[i].x)*turn<-.05f;}
            var result=new List<Vector2>[n];bool tight=false;
            for(int i=0;i<n;i++){
                result[i]=new List<Vector2>();
                if(length[i]<Tiny)continue;
                var v=new Vector2(-u[i].y,u[i].x)*turn;
                // The end of a narrow walkway is as long as the walkway is wide. It is not the one side that keeps furniture.
                int last=(i+n-1)%n,next=(i+1)%n;
                if(length[i]<Pair-Tiny&&Vector2.Dot(u[last],v)<-.7f&&Vector2.Dot(u[next],v)>.7f){tight=true;continue;}
                var sides=new List<int>();var corners=new List<int>();
                for(int j=0;j<n;j++){
                    if(j!=i&&length[j]>=Tiny&&Reach(border[j],border[(j+1)%n],border[i],u[i],v,length[i]))sides.Add(j);
                    if(inner[j]&&j!=i&&j!=next&&Reach(border[j],border[j],border[i],u[i],v,length[i]))corners.Add(j);
                }
                int count=Math.Max(1,(int)Math.Ceiling(length[i]/Step));
                float start=-1;
                for(int k=0;k<=count;k++){
                    bool free=k<count&&Free((k+.5f)*length[i]/count);
                    if(free&&start<0)start=k*length[i]/count;
                    if(!free&&start>=0){result[i].Add(new Vector2(start,k*length[i]/count));start=-1;}
                    tight|=k<count&&!free;
                }
                bool Free(float at){
                    var q=border[i]+u[i]*at;float width=float.MaxValue;int facing=-1;
                    foreach(int j in sides){
                        var a=border[j]-q;
                        float slope=Vector2.Dot(u[j],u[i]);if(Math.Abs(slope)<1e-4f)continue;
                        float t=-Vector2.Dot(a,u[i])/slope;if(t<0||t>length[j])continue;
                        float deep=Vector2.Dot(a+u[j]*t,v);
                        if(deep>Tiny&&deep<width){width=deep;facing=j;}
                    }
                    // A side that runs away at an angle is the next side of a corner, not the other side of a walkway.
                    if(facing>=0&&Vector2.Dot(u[facing],u[i])>-.8f){width=float.MaxValue;facing=-1;}
                    foreach(int j in corners){
                        // At a turn the walkway goes on as wide as it is at the inner corner.
                        var a=border[j]-q;float deep=Vector2.Dot(a,v);
                        if(deep>Tiny&&deep<width&&Math.Abs(Vector2.Dot(a,u[i]))<=deep+Step){width=deep;facing=j;}
                    }
                    if(width>=Pair-Tiny)return true;
                    if(width<Single-Tiny)return false;
                    // One of the two sides keeps its furniture: the one without an exit, else the first or, swapped, the second.
                    return closed[facing]!=closed[i]?closed[facing]:i<facing!=style.seatSwap;
                }
            }
            return tight?result:null;
        }
        // Whether a piece a-b comes near enough in front of a side to matter.
        static bool Reach(Vector2 a,Vector2 b,Vector2 from,Vector2 u,Vector2 v,float length){
            a-=from;b-=from;
            float s0=Vector2.Dot(a,u),s1=Vector2.Dot(b,u),d0=Vector2.Dot(a,v),d1=Vector2.Dot(b,v);
            return Math.Max(s0,s1)>-Pair&&Math.Min(s0,s1)<length+Pair&&Math.Max(d0,d1)>Tiny&&Math.Min(d0,d1)<Pair;
        }
        internal static bool Fits(List<Vector2>[] stretches,int edge,float from,float to)=>
            stretches==null||stretches[edge].Exists(s=>s.x<=from+Tiny&&s.y>=to-Tiny);
        // The sides furniture stands along, as lines. Neighbouring stretches make one line.
        internal static List<List<Vector2>> Lines(List<Vector2> border,Style style,List<Vector2>[] stretches,List<Vector2>[] shared){
            var lines=new List<List<Vector2>>();int n=border.Count;
            for(int i=0;i<n;i++){
                if(style.OnEdge(i).Count>0||shared!=null&&i<shared.Length&&shared[i]!=null&&shared[i].Count>0)continue;
                var a=border[i];var span=border[(i+1)%n]-a;float length=span.magnitude;
                foreach(var s in stretches[i]){
                    var from=a+span*(s.x/length);var to=a+span*(s.y/length);
                    var line=lines.Count>0?lines[lines.Count-1]:null;
                    if(line!=null&&(line[line.Count-1]-from).magnitude<Tiny)line.Add(to);
                    else lines.Add(new List<Vector2>{from,to});
                }
            }
            // The first corner may lie in the middle of a line.
            if(lines.Count>1){
                var first=lines[0];var end=lines[lines.Count-1];
                if((end[end.Count-1]-first[0]).magnitude<Tiny){end.AddRange(first.GetRange(1,first.Count-1));lines.RemoveAt(0);}
            }
            return lines;
        }
    }
}

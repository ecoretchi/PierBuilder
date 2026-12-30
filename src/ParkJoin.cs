using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // People walk within one area, a park beside a walk is an island to the game even edge to edge.
    // This finds the shortest straight way from a lane of the walk to a lane of the park that stays on the two.
    internal struct ParkJoin
    {
        internal int walk,park;
        // Places on the two lanes.
        internal float from,to;
        internal Vector3 a,d;
        const int Marks=8;
        // Farther lanes are not beside the park, and floors at another height are reached by stairs.
        const float Far=20,Step=.3f,Least=.05f;
        // Two outlines cut from one floor may part by a rounding error.
        const float Seam=.03f;

        internal static bool Find(List<Vector2> walk,List<Vector2> park,List<Func<float,Vector3>> walkLanes,List<Func<float,Vector3>> parkLanes,out ParkJoin join){
            join=default;
            if(walk.Count<3||park.Count<3)return false;
            Vector2 low=park[0],high=park[0];
            foreach(var p in park){low=Vector2.Min(low,p);high=Vector2.Max(high,p);}
            var starts=new List<(int lane,float at,Vector3 spot)>();
            for(int i=0;i<walkLanes.Count;i++)for(int k=0;k<=Marks;k++){
                float t=k/(float)Marks;var p=walkLanes[i](t);
                if(p.x>low.x-Far&&p.x<high.x+Far&&p.z>low.y-Far&&p.z<high.y+Far)starts.Add((i,t,p));
            }
            var ways=new List<(float far,ParkJoin way)>();
            for(int i=0;i<parkLanes.Count;i++)for(int k=0;k<=Marks;k++){
                float t=k/(float)Marks;var end=parkLanes[i](t);
                // The nearest few of every place in the park are enough, the rest only leads around.
                var near=new List<(float far,ParkJoin way)>();
                foreach(var s in starts){
                    float far=(end-s.spot).magnitude;
                    if(far>Far||far<Least||Math.Abs(end.y-s.spot.y)>Step)continue;
                    int at=near.Count;while(at>0&&near[at-1].far>far)at--;
                    if(at>=8)continue;
                    near.Insert(at,(far,new ParkJoin{walk=s.lane,from=s.at,park=i,to=t,a=s.spot,d=end}));
                    if(near.Count>8)near.RemoveAt(8);
                }
                ways.AddRange(near);
            }
            ways.Sort((x,y)=>x.far!=y.far?x.far.CompareTo(y.far):x.way.walk!=y.way.walk?x.way.walk.CompareTo(y.way.walk):
                x.way.from!=y.way.from?x.way.from.CompareTo(y.way.from):x.way.park!=y.way.park?x.way.park.CompareTo(y.way.park):x.way.to.CompareTo(y.way.to));
            foreach(var (_,way) in ways)if(way.Free(walk,park)){join=way;return true;}
            return false;
        }
        bool Free(List<Vector2> walk,List<Vector2> park){
            int steps=Math.Max(4,(int)Math.Ceiling((d-a).magnitude/.1f));
            for(int i=0;i<=steps;i++){
                var p=Vector3.Lerp(a,d,i/(float)steps);var q=new Vector2(p.x,p.z);
                if(!On(walk,q)&&!On(park,q))return false;
            }
            return true;
        }
        static bool On(List<Vector2> ring,Vector2 p)=>Picking.Contains(ring,p)||Picking.Contains(ring,p+new Vector2(Seam,0))||Picking.Contains(ring,p-new Vector2(Seam,0))
            ||Picking.Contains(ring,p+new Vector2(0,Seam))||Picking.Contains(ring,p-new Vector2(0,Seam));
    }
}

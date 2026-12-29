using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The nodes and edges a pier should have along the axes of its walkways. The ways through the exits are not among them:
    // people get there over the walking area, and a second way would only double it.
    internal sealed class AxisPlan
    {
        internal struct Edge
        {
            internal int from,to;
            // Height over the land in the middle.
            internal float over;
        }
        // Other paths can be joined to the nodes only, so there is one at least every so many metres.
        internal const float Step=8;
        internal readonly List<Vector3> nodes=new List<Vector3>();
        internal readonly List<Edge> edges=new List<Edge>();

        internal static AxisPlan Of(Plan plan,List<Link> links,List<Aim> aims,Func<Vector2,float> ground){
            var made=new AxisPlan();
            if(!plan.parts.Exists(part=>part.axis!=null&&part.axis.Count>1))return made;
            var net=WalkNet.Create(plan,links,aims,ground,Step);
            var index=new Dictionary<int,int>();
            int Node(int spot){
                if(index.TryGetValue(spot,out int found))return found;
                made.nodes.Add(net.spots[spot].at);
                return index[spot]=made.nodes.Count-1;
            }
            foreach(var span in net.spans){
                if(!span.Axis)continue;
                var a=net.spots[span.from].at;var b=net.spots[span.to].at;var middle=(a+b)*.5f;
                float land=ground==null?middle.y:ground(new Vector2(middle.x,middle.z));
                made.edges.Add(new Edge{from=Node(span.from),to=Node(span.to),over=float.IsNaN(land)?0:middle.y-land});
            }
            return made;
        }
    }

    // What has to be done to the nodes and edges there are, so that they become the wanted ones. Whatever fits is left alone,
    // because the player may have joined paths to it.
    internal sealed class AxisMatch
    {
        internal struct Node
        {
            internal Vector3 at;
            // Somebody else's edge ends here.
            internal bool shared;
            // It belongs to no pier: it may be taken when it is in the right place, and is never touched otherwise.
            internal bool loose;
            // The game has put one of the player's nodes in the place of ours. Our edges end at it, but it is not ours.
            internal bool foreign;
        }
        const float Close=.05f,Shift=.5f;
        // For every wanted node the one that becomes it, -1 for a new one.
        internal readonly List<int> nodes=new List<int>();
        // For every wanted edge the one that is it already, -1 for a new one.
        internal readonly List<int> edges=new List<int>();
        internal readonly List<int> dropEdges=new List<int>(),dropNodes=new List<int>(),freeNodes=new List<int>();
        // Wanted edges that are there but at another height over the land.
        internal readonly List<int> raise=new List<int>();
        internal bool Same;

        internal static AxisMatch Of(AxisPlan plan,List<Node> have,List<AxisPlan.Edge> laid){
            var match=new AxisMatch();
            var taken=new bool[have.Count];
            foreach(var want in plan.nodes){
                int best=-1;
                for(int i=0;i<have.Count;i++){
                    if(taken[i]||(have[i].at-want).magnitude>Close)continue;
                    // Of two in one place the one with somebody else's path stays.
                    if(best<0||have[i].shared&&!have[best].shared||have[i].shared==have[best].shared&&!have[i].loose&&have[best].loose)best=i;
                }
                if(best>=0)taken[best]=true;
                match.nodes.Add(best);
            }
            var kept=new bool[laid.Count];
            for(int e=0;e<plan.edges.Count;e++){
                var want=plan.edges[e];int from=match.nodes[want.from],to=match.nodes[want.to],found=-1;
                if(from>=0&&to>=0)found=laid.FindIndex(l=>l.from==from&&l.to==to||l.from==to&&l.to==from);
                if(found>=0&&kept[found])found=-1;
                if(found>=0){
                    kept[found]=true;
                    if(Math.Abs(laid[found].over-want.over)>Shift)match.raise.Add(e);
                }
                match.edges.Add(found);
            }
            for(int i=0;i<laid.Count;i++)if(!kept[i])match.dropEdges.Add(i);
            for(int i=0;i<have.Count;i++){
                if(taken[i]||have[i].loose||have[i].foreign)continue;
                if(have[i].shared)match.freeNodes.Add(i);else match.dropNodes.Add(i);
            }
            bool adopts=false;foreach(int i in match.nodes)adopts|=i<0||have[i].loose;
            match.Same=!adopts&&!match.edges.Contains(-1)&&match.dropEdges.Count+match.dropNodes.Count+match.freeNodes.Count+match.raise.Count==0;
            return match;
        }
    }
}

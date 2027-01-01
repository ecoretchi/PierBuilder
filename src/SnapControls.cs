using Mask=Game.Tools.Snap;
using System.Collections.Generic;
using UnityEngine;
namespace PierBuilder
{
    public partial class PierTool
    {
        SiteSnap site;
        int lengthStep=1;
        const Mask Supported=Mask.StraightDirection|Mask.GuideLines|Mask.ZoneGrid|
            Mask.ExistingGeometry|Mask.NetSide|Mask.ObjectSide;
        public override void GetAvailableSnapMask(out Mask on,out Mask off){
            on=off=Supported;
        }
        bool EnabledSnap(Mask flag)=>(selectedSnap&flag)!=0;
        void ChangeSnap(Mask flag){selectedSnap^=flag;dirty=true;}
        internal bool right=>EnabledSnap(Mask.StraightDirection);
        internal bool guides=>EnabledSnap(Mask.GuideLines);
        internal bool angle45=true;
        internal int diagA=-1,diagB=-1;
        internal string SnapLabel=>grid&&(pathMode?pathAxis.Count:Count)>0?"Шаг "+lengthStep+" м":site?.Label;
        Vector2 startAxis,startAxis2;
        Vector2 Match(Vector2 q)=>site.Find(q,selectedSnap&Supported,store.Items,editing);
        void ClearStartAxis(){startAxis=startAxis2=default;}
        void RememberStart(Vector2 point){
            ClearStartAxis();
            if(TakeContourAxis(point,out startAxis,out startAxis2))return;
            if(site!=null&&site.Label!=null&&site.Axis.sqrMagnitude>.0001f)startAxis=site.Axis;
        }
        bool TakeContourAxis(Vector2 point,out Vector2 axis,out Vector2 axis2){
            axis=axis2=default;
            float corner=Join.Touch*Join.Touch;
            foreach(var part in shapes){
                var nodes=part.points;
                for(int i=0;i<nodes.Count;i++){
                    if((nodes[i]-point).sqrMagnitude>corner)continue;
                    int n=nodes.Count;
                    axis=nodes[i]-nodes[(i+n-1)%n];
                    axis2=nodes[(i+1)%n]-nodes[i];
                    return axis.sqrMagnitude>.0001f||axis2.sqrMagnitude>.0001f;
                }
            }
            float best=Join.Touch*Join.Touch;
            foreach(var part in shapes){
                var nodes=part.points;
                for(int i=0;i<nodes.Count;i++){
                    var a=nodes[i];var span=nodes[(i+1)%nodes.Count]-a;
                    float length=span.sqrMagnitude;
                    if(length<.0001f)continue;
                    float t=Mathf.Clamp01(Vector2.Dot(point-a,span)/length);
                    float d=(point-(a+span*t)).sqrMagnitude;
                    if(d>best)continue;
                    best=d;axis=span;axis2=default;
                }
            }
            return axis.sqrMagnitude>.0001f;
        }
        Vector2 AimFrom(Vector2 from,Vector2 raw,Vector2 axis,Vector2 axis2=default){
            var q=Snap.Resolve(new List<Vector2>{from},raw,right,grid,false,out _,lengthStep,false,axis,axis2);
            if(!grid){
                var candidate=Match(raw);
                if(site.Label!=null)q=candidate;
            }
            return SnapContour(q);
        }
        // A point held by an edge keeps its angle too: it stands where the two meet and does not slide along the edge.
        // Match(raw) has been asked before, and its answer is still there when nothing is found.
        bool HoldAngle(List<Vector2> nodes,int index,Vector2 raw,Vector2 site0,bool onContour,out Vector2 q,List<Vector2> own){
            q=raw;
            bool onSite=site.Label!=null&&site.Axis.sqrMagnitude>.0001f;
            if(!onSite&&(site.Label!=null||!onContour))return false;
            bool fresh=index>=nodes.Count;
            var angles=Snap.Angles(nodes,index,raw,right,angle45,fresh?startAxis:default,fresh?startAxis2:default);
            if(angles.Count==0)return false;
            var axis=site.Axis;float best=float.MaxValue;int corner=-1;
            List<List<Vector2>> rings=null;
            if(!onSite){rings=new List<List<Vector2>>();foreach(var part in shapes)if(part.points!=own)rings.Add(part.points);}
            bool Edge(Vector2 near,out Vector2 at,out Vector2 way){at=Match(near);way=site.Axis;return site.Label!=null;}
            foreach(var (from,dir) in angles){
                Vector2 hit;
                if(onSite?!Snap.Meet(nodes[from],dir,raw,site0,axis,Edge,out hit):!PathAim.Meet(rings,nodes[from],dir,raw,Snap.Reach(nodes[from],dir,raw),out hit))continue;
                float d=(hit-raw).sqrMagnitude;
                if(d<best){best=d;q=hit;corner=from;}
            }
            if(onSite)Match(corner<0?raw:q);
            if(corner<0)return false;
            along=across=diagB=-1;diagA=corner;
            return true;
        }
        // Another contour is close enough to hold the point by its edge. Its corners hold by themselves.
        bool OnContourEdge(List<Vector2> own,Vector2 raw){
            var rings=new List<List<Vector2>>();
            foreach(var part in shapes)if(part.points!=own)rings.Add(part.points);
            return PathAim.Edge(rings,raw,ContourSnap,out var at,out _)&&!rings.Exists(ring=>ring.Contains(at));
        }
        // own: the outline the point belongs to when nodes are not it. A point does not hold on to its own contour.
        Vector2 MoveNode(int index,Vector2 raw,List<Vector2> ring=null,List<Vector2> own=null){
            var nodes=ring??draft.points;
            diagA=diagB=-1;
            Vector2 found=Match(raw);
            if(!grid&&HoldAngle(nodes,index,raw,found,OnContourEdge(own??nodes,raw),out var held,own??nodes))return held;
            if(!grid&&site.Label!=null)return found;
            var followed=Snap.Follow(nodes,index,raw,out int edgeA,out int edgeB,out bool caught);
            if(edgeA>=0||edgeB>=0){diagA=edgeA;diagB=edgeB;}
            if(caught)return followed;
            int n=nodes.Count;
            var anchor=nodes[(index+n-1)%n];
            var prev=nodes[(index+n-2)%n];
            var delta=raw-anchor;
            if(right){
                var axis=(anchor-prev).normalized;
                float proj=Vector2.Dot(axis,delta);
                if(System.Math.Abs(proj)<.174f*delta.magnitude)delta-=axis*proj;
                else if(System.Math.Abs(proj)>.985f*delta.magnitude)delta=axis*proj;
            }
            if(angle45){
                var pulled=Snap.Pull(nodes,index,anchor+delta,out int pullA,out int pullB);
                if(pullA>=0||pullB>=0){diagA=pullA;diagB=pullB;delta=pulled-anchor;}
            }
            if(grid)delta=delta.normalized*(lengthStep*System.Math.Max(1,(int)System.Math.Round(delta.magnitude/lengthStep,System.MidpointRounding.AwayFromZero)));
            if(guides&&!grid&&diagA<0&&diagB<0)return Snap.Align(nodes,anchor+delta,out along,out across,index);
            return SnapContour(anchor+delta,own);
        }
    }
}

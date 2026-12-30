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
        Vector2 MoveNode(int index,Vector2 raw,List<Vector2> ring=null){
            var nodes=ring??draft.points;
            diagA=diagB=-1;
            Vector2 found=Match(raw);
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
            return SnapContour(anchor+delta);
        }
    }
}

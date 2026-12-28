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
        internal string SnapLabel=>grid&&Count>0?"Шаг "+lengthStep+" м":site?.Label;
        Vector2 Match(Vector2 q)=>site.Find(q,selectedSnap&Supported,store.Items,editing);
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

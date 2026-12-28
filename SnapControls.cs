using Mask=Game.Tools.Snap;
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
        internal string SnapLabel=>grid&&Count>0?"Шаг "+lengthStep+" м":site?.Label;
        Vector2 Match(Vector2 q)=>site.Find(q,selectedSnap&Supported,store.Items,editing);
        Vector2 MoveNode(int index,Vector2 raw){
            Vector2 found=Match(raw);
            if(!grid&&site.Label!=null)return found;
            int n=Count;
            var anchor=draft.points[(index+n-1)%n];
            var prev=draft.points[(index+n-2)%n];
            var delta=raw-anchor;
            if(right){
                var axis=(anchor-prev).normalized;
                float proj=Vector2.Dot(axis,delta);
                if(System.Math.Abs(proj)<.174f*delta.magnitude)delta-=axis*proj;
                else if(System.Math.Abs(proj)>.985f*delta.magnitude)delta=axis*proj;
            }
            if(grid)delta=delta.normalized*(lengthStep*System.Math.Max(1,(int)System.Math.Round(delta.magnitude/lengthStep,System.MidpointRounding.AwayFromZero)));
            if(guides&&!grid)return Snap.Align(draft.points,anchor+delta,out along,out across,index);
            return anchor+delta;
        }
    }
}

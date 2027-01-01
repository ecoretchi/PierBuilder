using Game;
using Game.Rendering;
using UnityEngine;
using Unity.Mathematics;
using Colossal.Mathematics;
using System.Collections.Generic;

namespace PierBuilder
{
    public sealed partial class Controller
    {
        internal static bool hover;
        // hover knows only the panel of the mod. The game itself says when the mouse is on any other button or window.
        internal static bool OverUI(Vector2 pos)=>OverUI();
        internal static bool OverUI()=>hover||Game.Input.InputManager.instance is Game.Input.InputManager input&&!input.controlOverWorld;
    }

    // The game composites this buffer with the world before drawing Cohtml.
    public sealed partial class PierOverlay : GameSystemBase
    {
        OverlayRenderSystem rendererSystem;
        protected override void OnCreate(){
            base.OnCreate();
            rendererSystem=World.GetOrCreateSystemManaged<OverlayRenderSystem>();
        }
        protected override void OnUpdate(){
            var t=PierTool.Instance;
            if(t==null||!t.Ready||(!t.Active&&t.Hovered==null))return;
            var buffer=rendererSystem.GetBuffer(out var pending);
            pending.Complete();
            new PierLines(buffer,t.Cam).Draw(t);
        }
    }

    internal struct PierLines
    {
        OverlayRenderSystem.Buffer buffer;
        readonly Vector3 camera;
        static readonly Color White=new Color(1,1,1,.83f);
        // Around a built pier, so the deck under it stays visible.
        static readonly Color Outline=new Color(1,1,1,.4f);
        // Under the cursor only a hint of a line, around the choice a clearer one. Nothing else has an outline.
        static readonly Color Faint=new Color(1,1,1,.2f);
        static readonly Color Chosen=new Color(.12f,.92f,1,.5f);
        static readonly Color Blue=new Color(.69f,.86f,1,.95f);
        static readonly Color Green=new Color(.28f,.92f,.38f,.95f);
        static readonly Color Red=new Color(1,.28f,.19f,.95f);
        internal PierLines(OverlayRenderSystem.Buffer buffer,Camera cam){
            this.buffer=buffer;camera=cam.transform.position;
        }
        float Width(Vector3 p)=>Mathf.Clamp((p-camera).magnitude*.0022f,.10f,6f);
        static Vector3 At(Vector2 p,float h)=>new Vector3(p.x,h+.055f,p.y);
        void Line(Vector3 a,Vector3 b,Color color,float width){
            if((a-b).sqrMagnitude<.00001f)return;
            buffer.DrawLine(color,new Line3.Segment(a,b),width,false);
        }
        void Point(Vector3 p,Color color,float size){
            buffer.DrawCircle(White,color,size*.14f,0,new float2(0,1),p,size);
        }
        internal void Border(List<Vector2> ring,float h,Color color,float weight=1){
            if(ring.Count<2)return;
            float width=Width(At(ring[0],h))*weight;
            var a=At(ring[ring.Count-1],h);
            foreach(var q in ring){
                var b=At(q,h);
                Line(a,b,color,width);a=b;
            }
        }
        // The corners have heights of their own.
        internal void Ring(List<Vector3> ring,Color color,float weight){
            float width=Width(ring[0])*weight;
            for(int i=0;i<ring.Count;i++)Line(ring[i],ring[(i+1)%ring.Count],color,width);
        }
        internal void Gate(Vector2 a,Vector2 b,float h,Color color){
            var p=At(a,h+.04f);var q=At(b,h+.04f);
            var center=(p+q)*.5f;float w=Width(center);
            Line(p,q,color,w*3);Point(center,color,w*10);
        }
        void Axis(PierTool t,int i,float w){
            if(i<0||i>=t.Count)return;
            var p=t.Node(i);
            var delta=t.top-p;
            if(delta.sqrMagnitude<.001f)return;
            var ext=delta.normalized*w*25;
            buffer.DrawDashedLine(White,new Line3.Segment(p-ext,t.top+ext),w*.55f,3*w,3*w);
        }
        void GuideRing(PierTool t,int ring,int i,Vector3 tip,float w){
            var nodes=t.Ring(ring);
            if(i<0||i>=nodes.Count)return;
            var p=new Vector3(nodes[i].x,t.RingHeight(ring),nodes[i].y);
            var delta=tip-p;
            if(delta.sqrMagnitude<.001f)return;
            var ext=delta.normalized*w*25;
            buffer.DrawDashedLine(White,new Line3.Segment(p-ext,tip+ext),w*.55f,3*w,3*w);
        }
        void Guide(PierTool t,int i,Vector3 tip,float w){
            if(i<0||i>=t.Count)return;
            var p=t.Node(i);
            var delta=tip-p;
            if(delta.sqrMagnitude<.001f)return;
            var ext=delta.normalized*w*25;
            buffer.DrawDashedLine(White,new Line3.Segment(p-ext,tip+ext),w*.55f,3*w,3*w);
        }
        static readonly Color Amber=new Color(1,.74f,.25f,.95f);
        // The pontoon being set is bright, the others are dimmed. Boats lie on the water, the direction on the deck.
        // Places are faint until the cursor is on them: a click closes a place or opens it again.
        void Marina(MarinaPanel panel,string over){
            foreach(var mark in panel.Shown){
                bool axis=mark.kind==MarkKind.Axis||mark.kind==MarkKind.Arrow;
                // Left and right matter only where there are boats.
                if(axis&&!mark.section.boats.on)continue;
                float h=axis?mark.section.level:mark.section.water??mark.section.level;
                var color=axis?Blue:mark.kind==MarkKind.Boat?White:mark.kind==MarkKind.Missing?Amber:Green;
                bool barred=mark.kind==MarkKind.Barred,hover=!axis&&mark.berth.key==over;
                if(barred)color=Red;
                if(!axis)color.a=hover?1:.5f;
                float width=Width(At(mark.points[0],h))*(mark.kind==MarkKind.Boat||mark.kind==MarkKind.Arrow?1.8f:1.2f);
                if(hover)width*=1.7f;
                int n=mark.points.Count;
                if(!axis){
                    var p=mark.points;float across=(p[1]-p[0]).magnitude;
                    var tint=color;tint.a=.16f;
                    if(hover)Line(At((p[0]+p[1])*.5f,h),At((p[2]+p[3])*.5f,h),tint,across);
                    if(barred){
                        tint.a=hover?.7f:.4f;
                        float bar=Mathf.Clamp(Mathf.Min(across,(p[2]-p[1]).magnitude)*.12f,.25f,1);
                        Line(At(p[0],h),At(p[2],h),tint,bar);Line(At(p[1],h),At(p[3],h),tint,bar);
                    }
                }
                for(int i=mark.closed?0:1;i<n;i++){
                    var a=At(mark.points[(i+n-1)%n],h);var b=At(mark.points[i],h);
                    if(!axis)buffer.DrawDashedLine(color,new Line3.Segment(a,b),width,4*width,3*width);
                    else Line(a,b,color,width);
                }
            }
        }
        internal void Draw(PierTool t){
            var selected=t.Selected;var hovered=t.Hovered;
            if(selected!=null)for(int i=0;i<selected.Borders.Count;i++)Border(selected.Borders[i],selected.Plan.Level(i),t.Removing?Red:Outline,3);
            if(hovered!=null&&hovered!=selected)
                for(int i=0;i<hovered.Borders.Count;i++)Border(hovered.Borders[i],hovered.Plan.Level(i),t.Removing?Red:Faint,3);
            if(!t.Active||selected!=null)return;
            if(t.zonePreview!=null)
                for(int i=0;i<t.zonePreview.boundaries.Count;i++)
                    Border(t.zonePreview.boundaries[i],t.zonePreview.boundaryLevels[i]+.05f,Green,1.4f);
            if(t.marina!=null&&!t.Dragging)Marina(t.marina,t.overBerth);
            if(t.Placing)t.DrawEntrance(this);
            t.DrawOpenDoors(this,Chosen);
            if(t.hoverDoor>=0&&!t.DoorChosen(t.hoverRing,t.hoverDoor))t.DrawDoor(this,t.hoverRing,t.hoverDoor,Faint,2.4f);
            if(t.Placing)return;
            int rings=t.ShapeCount+(t.Count>0?1:0);
            for(int ring=0;ring<rings;ring++){
                var nodes=t.Ring(ring);
                if(nodes.Count==0)continue;
                float level=t.RingHeight(ring);
                float width=Width(new Vector3(nodes[0].x,level,nodes[0].y));
                bool open=ring==t.ShapeCount;
                bool focus=!open&&ring==(t.removingContour>=0?t.removingContour:t.activeContour);
                bool over=!open&&!focus&&t.hoverDoor<0&&ring==t.hoverRing;
                var stroke=focus?(t.removingContour>=0?Red:Chosen):over?Faint:Blue;
                bool lined=open||focus||over;
                float strokeWidth=focus||over?width*2.4f:width;
                bool cursor=open&&t.PointsOn&&t.shown&&!t.closing&&nodes.Count<EdgePick.Limit&&t.segment>=.3f;
                var first=new Vector3(nodes[0].x,level,nodes[0].y)+Vector3.up*.055f;
                var prev=first;
                for(int i=0;i<nodes.Count;i++){
                    var p=new Vector3(nodes[i].x,level,nodes[i].y)+Vector3.up*.055f;
                    if(i>0&&lined)Line(prev,p,stroke,strokeWidth);
                    if(open||t.PointsOn&&!t.Adding){
                        bool ready=t.branchHover&&ring==t.branchRing&&i==t.branchIndex;
                        Point(p,ready?Color.green:Blue,width*(ready||i==0?6:5));
                    }
                    prev=p;
                }
                if(cursor){
                    var p=t.top+Vector3.up*.055f;
                    Line(prev,p,Blue,width);prev=p;
                }
                if(lined&&(!open||nodes.Count+(cursor?1:0)>=3))Line(prev,first,stroke,strokeWidth);
            }
            if(t.pathMode){
                var axis=t.PathPoints;
                if(axis.Count>0){
                    float width=Width(new Vector3(axis[0].x,t.draftHeight,axis[0].y));
                    var prev=new Vector3(axis[0].x,t.draftHeight,axis[0].y)+Vector3.up*.055f;
                    Point(prev,Blue,width*6);
                    for(int i=1;i<axis.Count;i++){
                        var p=new Vector3(axis[i].x,t.draftHeight,axis[i].y)+Vector3.up*.055f;
                        Line(prev,p,Blue,width);
                        bool finish=t.closing&&i==axis.Count-1;
                        Point(p,finish?Color.green:Blue,width*(finish?6:5));prev=p;
                    }
                    if(t.shown&&t.segment>=.3f)Line(prev,t.top+Vector3.up*.055f,Blue,width);
                }
                var strip=t.PathOutline();
                if(strip!=null)Border(strip,t.draftHeight,Blue,2);
            }
            if(t.PointsOn&&t.InsertionMark.HasValue)
                Point(t.InsertionMark.Value+Vector3.up*.06f,Color.cyan,Width(t.InsertionMark.Value)*7);
            if(t.PointsOn&&t.drag>=0&&t.dragRing>=0&&(t.diagA>=0||t.diagB>=0)){
                var nodes=t.Ring(t.dragRing);
                if(t.drag<nodes.Count){
                    var tip=new Vector3(nodes[t.drag].x,t.RingHeight(t.dragRing),nodes[t.drag].y);
                    float guide=Width(tip);
                    GuideRing(t,t.dragRing,t.diagA,tip,guide);GuideRing(t,t.dragRing,t.diagB,tip,guide);
                }
            }
            if((!t.PointsOn&&t.Editing&&!t.pathMode)||!t.shown||(hovered!=null&&!t.pathMode))return;
            float w=Width(t.top);
            Axis(t,t.along,w);Axis(t,t.across,w);
            if(t.diagA>=0)Axis(t,t.diagA,w);
            if(t.pathMode)foreach(var node in t.pathGuides){
                var p=At(node,t.draftHeight);
                if((t.top-p).sqrMagnitude>.01f)buffer.DrawDashedLine(White,new Line3.Segment(p,t.top),w*.55f,3*w,3*w);
            }
            if((t.top-t.foot).sqrMagnitude>.00001f)
                buffer.DrawLine(Blue,new Line3.Segment(t.top,t.foot),w,true);
            Point(t.foot,White,3*w);Point(t.top,t.closing?Color.green:Color.cyan,5*w);
        }
    }
}

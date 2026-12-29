using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    public partial class PierTool
    {
        internal const int PointLimit=EdgePick.Limit;
        readonly List<Part> shapes=new List<Part>();
        internal int activeContour;
        internal int dragRing=-1;
        internal bool pathMode;
        internal float pathWidth=2.4f;
        internal List<Vector2> PathPoints=>pathAxis;
        internal List<Vector2> PathAxisNow(){
            var axis=new List<Vector2>(pathAxis);
            if(shown&&axis.Count>0&&segment>=.3f){
                var q=new Vector2(top.x,top.z);
                if((q-axis[axis.Count-1]).sqrMagnitude>.01f)axis.Add(q);
            }
            return axis;
        }
        internal List<Vector2> PathOutline(){
            var axis=PathAxisNow();
            return axis.Count>=2?WalkPath.Outline(axis,pathWidth):null;
        }
        readonly List<Vector2> pathAxis=new List<Vector2>();
        internal int ShapeCount=>shapes.Count;
        // Where the next point goes: the level of the contour being drawn, or of the chosen one.
        internal float draftHeight=>draft.height+style.level;
        internal float RingHeight(int ring)=>ring>=0&&ring<shapes.Count&&ring!=activeContour?draft.Level(shapes[ring]):draftHeight;
        internal int NodeTotal{
            get{
                int n=draft.points.Count+pathAxis.Count;
                foreach(var part in shapes)n+=part.points.Count;
                return n;
            }
        }
        internal bool HasDraft=>shapes.Count>0||draft.points.Count>0||pathAxis.Count>0;
        internal List<Vector2> Ring(int ring){
            if(ring>=0&&ring<shapes.Count)return shapes[ring].points;
            return draft.points;
        }
        internal Style RingStyle(int ring){
            if(ring>=0&&ring<shapes.Count)return shapes[ring].style;
            return style;
        }
        internal int DrawRings=>shapes.Count+(draft.points.Count>0||(!Editing&&!pathMode)?(draft.points.Count>0?1:0):0);
        // The contour that was active before the next one was started.
        int startedFrom=-1;
        void RememberActive(){
            if(activeContour<0||shapes.Count==0)return;
            if(activeContour<shapes.Count){shapes[activeContour].style=style.Copy();return;}
            if(draft.points.Count>0||pathAxis.Count>0)return;
            // The started contour is gone, so the style belongs to a finished one again.
            activeContour=startedFrom>=0&&startedFrom<shapes.Count?startedFrom:shapes.Count-1;
            startedFrom=-1;
            style=shapes[activeContour].style.Copy();MatchCard();
        }
        internal void SelectContour(int index){
            RememberActive();
            if(index<0||index>=shapes.Count)return;
            activeContour=index;
            style=shapes[index].style.Copy();
            MatchCard();
            dirty=true;
        }
        internal bool PickContour(Vector2 mouse){
            if(!Cam||shapes.Count==0||Count!=0||pathAxis.Count!=0)return false;
            var ray=Cam.ScreenPointToRay(mouse);
            int found=-1;float near=float.MaxValue;
            for(int i=0;i<shapes.Count;i++){
                if(!new Plane(Vector3.up,-RingHeight(i)).Raycast(ray,out float d)||d>=near)continue;
                var p=ray.GetPoint(d);
                if(Picking.Contains(shapes[i].points,new Vector2(p.x,p.z))){found=i;near=d;}
            }
            if(found<0)return false;
            ChooseContour(found);
            return true;
        }
        void ChooseContour(int index){
            if(index<0||index>=shapes.Count)return;
            ClearHold();ClearBranch();drag=dragRing=-1;InsertionMark=null;candidate=hoverEntry=-1;
            if(Count==0&&pathAxis.Count==0){DrawingEnabled=false;shown=false;pathMode=false;if(pathTrail!=null)pathTrail.Hide();}
            SelectContour(index);
        }
        void DropContour(int index){
            if(index<0||index>=shapes.Count)return;
            RememberActive();
            bool drawing=Count>0||pathAxis.Count>0;
            shapes.RemoveAt(index);
            if(startedFrom==index)startedFrom=-1;else if(startedFrom>index)startedFrom--;
            ClearHold();ClearBranch();drag=dragRing=-1;InsertionMark=null;
            candidate=hoverEntry=-1;placing=false;dirty=true;last=null;shown=false;
            nextGateCheck=0;zonePreview=null;
            ClearPreviewRails();
            if(drawing){activeContour=shapes.Count;ClearStartAxis();return;}
            if(shapes.Count==0){
                if(!Editing){ResetDraft();StartNew();return;}
                // Keep the original pier intact until Apply, or restore it on Cancel.
                if(preview!=null){preview.Dispose();preview=null;}
                if(pathTrail!=null)pathTrail.Hide();
                activeContour=0;pathMode=false;EditNodes=true;DrawingEnabled=true;
                ResetEntrance();ClearStartAxis();Status="Нарисуйте новый контур или нажмите Отмена";
                return;
            }
            int next=activeContour>index?activeContour-1:activeContour;
            activeContour=-1;
            ChooseContour(Mathf.Clamp(next,0,shapes.Count-1));
        }
        void SyncPark(Style source){
            foreach(var part in shapes){
                part.style.park=source.park;
                part.style.walkWidth=source.walkWidth;part.style.tileSize=source.tileSize;
                part.style.walking=source.walking;
                part.style.attraction=source.attraction;
                part.style.leisure=source.leisure;
                part.style.wellbeing=source.wellbeing;
                part.style.coverage=source.coverage;
                part.style.capacity=source.capacity;
            }
        }
        Plan LivePlan(bool includeOpen){
            RememberActive();
            var plan=new Plan{height=draft.height,parts=new List<Part>()};
            foreach(var part in shapes)plan.parts.Add(part.Copy());
            if(includeOpen){
                if(pathMode&&pathAxis.Count>=2){
                    var outline=WalkPath.Outline(pathAxis,pathWidth);
                    if(outline!=null)plan.parts.Add(new Part{points=outline,style=style.Copy(),axis=new List<Vector2>(pathAxis),pathWidth=pathWidth});
                }else if(draft.points.Count>=3)plan.parts.Add(new Part{points=new List<Vector2>(draft.points),style=style.Copy()});
            }
            if(plan.parts.Count==0)plan.parts.Add(new Part{style=style.Copy()});
            SyncPark(style);
            foreach(var part in plan.parts){
                part.style.walkWidth=style.walkWidth;part.style.tileSize=style.tileSize;
                part.style.park=style.park;part.style.walking=style.walking;
                part.style.attraction=style.attraction;part.style.leisure=style.leisure;
                part.style.wellbeing=style.wellbeing;part.style.coverage=style.coverage;part.style.capacity=style.capacity;
            }
            return plan;
        }
        string ContourError(List<Vector2> points,Style look){
            var error=look.Error(points);
            if(error!=null)return error;
            foreach(var part in shapes)if(Join.InteriorsOverlap(points,part.points))return "Контуры пересекаются";
            return null;
        }
        void SeatOnContours(List<Vector2> points){
            if(points==null||shapes.Count==0)return;
            for(int i=0;i<points.Count;i++)points[i]=SnapContour(points[i]);
        }
        void BeginNextContour(){
            if(draft.points.Count>0||pathAxis.Count>0||shapes.Count==0)return;
            RememberActive();
            style=style.Copy();
            style.entries=new List<Opening>();
            style.openEntry=false;
            style.through=false;
            startedFrom=activeContour<shapes.Count?activeContour:-1;
            activeContour=shapes.Count;
        }
        bool CommitOpen(){
            style.card=CardNow();
            RememberActive();
            if(pathAxis.Count>=2&&draft.points.Count<3){
                var outline=WalkPath.Outline(pathAxis,pathWidth);
                if(outline==null){Status="Для дорожки нужны две точки";return false;}
                SeatOnContours(outline);
                style.FitRim(outline);
                var error=ContourError(outline,style);
                if(error!=null){Status=error;return false;}
                shapes.Add(new Part{points=outline,style=style.Copy(),axis=new List<Vector2>(pathAxis),pathWidth=pathWidth});
                pathAxis.Clear();
                pathMode=false;
                if(pathTrail!=null)pathTrail.Hide();
            }else{
                var outline=new List<Vector2>(draft.points);
                SeatOnContours(outline);
                var error=ContourError(outline,style);
                if(error!=null){Status=error;return false;}
                shapes.Add(new Part{points=outline,style=style.Copy()});
                draft.points.Clear();
            }
            ClearStartAxis();
            DrawingEnabled=true;
            if(Editing)EditNodes=true;
            ClearHold();
            last=null;dirty=true;closing=false;shown=false;
            SelectContour(shapes.Count-1);
            Status="Контур выбран. Клик по точке начинает следующий контур";
            return true;
        }
        void ClearShapes(){
            shapes.Clear();activeContour=0;startedFrom=-1;dragRing=-1;pathAxis.Clear();ClearHold();ClearBranch();
        }
        internal const float ContourSnap=.45f;
        Vector2 SnapContour(Vector2 raw){
            float best=ContourSnap*ContourSnap;var found=raw;bool hit=false;
            foreach(var part in shapes){
                foreach(var q in part.points){
                    float d=(q-raw).sqrMagnitude;
                    if(d<best){best=d;found=q;hit=true;}
                }
                if(Join.NearEdge(part.points,raw,out var edge,ContourSnap)){
                    float d=(edge-raw).sqrMagnitude;
                    if(d<best){best=d;found=edge;hit=true;}
                }
            }
            return hit?found:raw;
        }
    }
}

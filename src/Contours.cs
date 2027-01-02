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
        internal int ShapeCount=>shapes.Count;
        // Where the next point goes: the level of the contour being drawn, or of the chosen one.
        internal float draftHeight=>!Starting?RingHeight(Mathf.Clamp(activeContour,0,shapes.Count-1)):drawFloat?openWater+style.overWater:draft.height+style.level;
        internal float RingHeight(int ring){
            if(ring<0||ring>=shapes.Count)return draftHeight;
            var part=shapes[ring];var look=ring==activeContour?style:part.style;
            return part.floats?part.water+look.overWater:draft.height+look.level;
        }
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
            if(index!=activeContour)doorPick.Clear();
            activeContour=index;
            style=shapes[index].style.Copy();
            MatchCard();
            dirty=true;
        }
        // How many times a contour was chosen on the pier itself. The panel opens the tab of the contours when this grows,
        // also for the one that is chosen already.
        int contourPick;
        internal bool PickContour(Vector2 mouse){
            if(!Cam||shapes.Count==0||Count!=0||pathAxis.Count!=0)return false;
            int found=ContourUnder(mouse);
            if(found<0)return false;
            ChooseContour(found);contourPick++;
            return true;
        }
        // The contour whose deck is under the cursor, the nearest one to the camera.
        int ContourUnder(Vector2 mouse){
            var ray=Cam.ScreenPointToRay(mouse);
            int found=-1;float near=float.MaxValue;
            for(int i=0;i<shapes.Count;i++){
                if(!new Plane(Vector3.up,-RingHeight(i)).Raycast(ray,out float d)||d>=near)continue;
                var p=ray.GetPoint(d);
                if(Picking.Contains(shapes[i].points,new Vector2(p.x,p.z))){found=i;near=d;}
            }
            return found;
        }
        void ChooseContour(int index){
            if(index<0||index>=shapes.Count)return;
            ClearHold();ClearBranch();drag=dragRing=-1;InsertionMark=null;candidate=hoverEntry=-1;
            if(Count==0&&pathAxis.Count==0){adding=false;shown=false;pathMode=false;DropKind();if(pathTrail!=null)pathTrail.Hide();}
            SelectContour(index);
        }
        void DropContour(int index){
            if(index<0||index>=shapes.Count)return;
            RememberActive();
            bool drawing=Count>0||pathAxis.Count>0;
            shapes.RemoveAt(index);
            if(startedFrom==index)startedFrom=-1;else if(startedFrom>index)startedFrom--;
            if(shapes.Count==0)DropMarina();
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
                ResetEntrance();ClearStartAxis();Status=Hints.Again;
                return;
            }
            // Nothing was chosen, so nothing is now.
            if(activeContour<0)return;
            int next=activeContour>index?activeContour-1:activeContour;
            activeContour=-1;
            ChooseContour(Mathf.Clamp(next,0,shapes.Count-1));
        }
        void SyncPark(Style source){
            foreach(var part in shapes){
                part.style.park=source.park;
                part.style.tileSize=source.tileSize;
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
                    var outline=PathBand();
                    if(outline!=null)plan.parts.Add(new Part{points=outline,style=TurnBoards.Plain(style.Copy()),axis=new List<Vector2>(pathAxis),pathWidth=pathWidth,floats=drawFloat,water=openWater});
                }else if(draft.points.Count>=3)plan.parts.Add(new Part{points=new List<Vector2>(draft.points),style=style.Copy(),floats=drawFloat,water=openWater});
            }
            if(plan.parts.Count==0)plan.parts.Add(new Part{style=style.Copy()});
            SyncPark(style);
            foreach(var part in plan.parts){
                part.style.tileSize=style.tileSize;
                part.style.park=style.park;part.style.walking=style.walking;
                part.style.attraction=style.attraction;part.style.leisure=style.leisure;
                part.style.wellbeing=style.wellbeing;part.style.coverage=style.coverage;part.style.capacity=style.capacity;
            }
            plan.Ensure();
            return plan;
        }
        string ContourError(List<Vector2> points,Style look){
            look.afloat=drawFloat;
            var error=look.Error(points);
            if(error!=null)return error;
            foreach(var part in shapes)if(Join.InteriorsOverlap(points,part.points))return "Контуры пересекаются";
            return drawFloat?Afloat.Refuse(points,Depth):null;
        }
        void SeatOnContours(List<Vector2> points){
            if(points==null||shapes.Count==0)return;
            for(int i=0;i<points.Count;i++)points[i]=SnapContour(points[i]);
        }
        // Width of the walk at the contours and walkways to come. A ready one keeps its own in its style.
        internal float walkWidth=5f;
        static float FitWalk(float v)=>Mathf.Clamp(Mathf.Round(v*2f)/2f,1,10);
        void BeginNextContour(){
            if(draft.points.Count>0||pathAxis.Count>0)return;
            if(shapes.Count==0){style.walkWidth=walkWidth;return;}
            RememberActive();
            style=style.Copy();style.walkWidth=walkWidth;
            style.entries=new List<Opening>();doorPick.Clear();
            style.openEntry=false;
            style.through=false;
            if(drawFloat)style.level=0;
            startedFrom=activeContour<shapes.Count?activeContour:-1;
            activeContour=shapes.Count;
        }
        bool CommitOpen(){
            style.card=CardNow();
            RememberActive();
            var outline=new List<Vector2>(draft.points);
            SeatOnContours(outline);
            var error=ContourError(outline,style);
            if(error!=null){Status=error;return false;}
            shapes.Add(Launch(new Part{points=outline,style=style.Copy()}));
            draft.points.Clear();
            Committed();
            return true;
        }
        // A finished contour that Undo has opened again. Closed once more it is the same one, with its boats.
        Part reopened;
        Part Again(Part part){
            if(reopened!=null){part.id=reopened.id;part.boats=reopened.boats;reopened=null;}
            return part;
        }
        // Common to both modes: the new contour is chosen and the next one can be started.
        void Committed(){
            adding=drawFloat=false;
            ClearStartAxis();
            DrawingEnabled=true;
            if(Editing)EditNodes=true;
            ClearHold();
            last=null;dirty=true;closing=false;shown=false;
            SelectContour(shapes.Count-1);
            Status=EditHint;
        }
        void ClearShapes(){
            shapes.Clear();adding=drawFloat=false;doorPick.Clear();activeContour=0;startedFrom=-1;dragRing=-1;pathAxis.Clear();ClearHold();ClearBranch();
        }
        internal const float ContourSnap=.45f;
        Vector2 SnapContour(Vector2 raw,List<Vector2> own=null){
            float best=ContourSnap*ContourSnap;var found=raw;bool hit=false;
            foreach(var part in shapes){
                if(own!=null&&part.points==own)continue;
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

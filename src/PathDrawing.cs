using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using Game.Simulation;
using Game.Tools;
using Mask=Game.Tools.Snap;

namespace PierBuilder
{
    // The walkway mode. It shares with the contour mode only the finished contours, the cursor point and the preview:
    // clicks, snaps, undo and finishing are its own. Rules: docs/prd/walkways.md.
    public partial class PierTool
    {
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
            return axis.Count>=2?WalkPath.Outline(axis,pathWidth,PathRings()):null;
        }
        readonly List<Vector2> pathAxis=new List<Vector2>();
        // Directions of the contour edges at the first point, for the angles of the first segment.
        Vector2 pathStart,pathStart2;
        void RememberPathStart(Vector2 point){
            pathStart=pathStart2=default;
            if(!TakeContourAxis(point,out pathStart,out pathStart2)&&site.Label!=null)pathStart=site.Axis;
        }
        void TogglePath(){
            if(pathMode){LeavePath();return;}
            adding=false;pathMode=DrawingEnabled=true;draft.points.Clear();ClearHold();InsertionMark=null;drag=dragRing=-1;
            dirty=true;
        }
        // Nothing of the walkway stays behind in another mode: it is finished, or a single point is dropped.
        // False when it cannot be finished, then the mode stays and the panel says why.
        bool LeavePath(){
            if(!pathMode)return true;
            if(pathAxis.Count>=2&&!CommitPath())return false;
            pathAxis.Clear();pathGuides.Clear();pathMode=false;shown=false;DropKind();
            if(pathTrail!=null)pathTrail.Hide();
            last=null;dirty=true;
            return true;
        }
        void UndoPath(){
            // The path never reopens a finished contour: with no points left it only gives the drawing back.
            if(pathAxis.Count>0)pathAxis.RemoveAt(pathAxis.Count-1);else{pathMode=false;DropKind();}
            if(pathAxis.Count==0)reopened=null;
            last=null;dirty=true;Status="";
        }
        void ReopenPath(Part part){
            pathMode=true;pathAxis.Clear();pathAxis.AddRange(part.axis);
            if(part.pathWidth>0){pathWidth=part.pathWidth;style.turnWide=TurnBoards.On(part.style,pathWidth)?TurnBoards.Widest:0;}
            site.Label=null;RememberPathStart(pathAxis[0]);
        }
        bool CommitPath(){
            style.card=CardNow();
            RememberActive();
            var outline=PathBand();
            if(outline==null){Status="Для дорожки нужны две точки";return false;}
            SeatOnContours(outline);
            style.afloat=drawFloat;style.FitRim(outline);
            var error=ContourError(outline,style);
            if(error!=null){Status=error;return false;}
            shapes.Add(Launch(new Part{points=outline,style=TurnBoards.Plain(style.Copy()),axis=new List<Vector2>(pathAxis),pathWidth=pathWidth}));
            pathAxis.Clear();
            pathMode=false;
            if(pathTrail!=null)pathTrail.Hide();
            Committed();
            return true;
        }
        List<Vector2> PathBand()=>WalkPath.Outline(pathAxis,pathWidth,PathRings());
        void PathUpdate(Mouse mouse,Vector2 pos,bool blocked,bool shift){
            // A click on a built pier chooses it, unless the walkway starts at its edge.
            if(!Editing&&!HasDraft&&!blocked&&!shift&&Cam&&mouse.leftButton.wasPressedThisFrame&&
               !DeckEdge(Cam.ScreenPointToRay(pos),out _,out _)){
                selected=store.Pick(Cam.ScreenPointToRay(pos));
                if(selected!=null){shown=false;return;}
            }
            PathInput(mouse,pos,blocked);
            if(editing!=null)store.Visible(editing,false);
        }
        void PathInput(Mouse mouse,Vector2 pos,bool blocked){
            if(blocked||!DrawingEnabled){
                shown=false;
                if(dirty&&PreviewDue){DrawPreview();ShowPathTrail();last=null;dirty=false;}
                // The piece up to the cursor goes with the cursor.
                else if(last.HasValue){last=null;ShowPathTrail();}
                return;
            }
            if(dirty)last=null;
            if(mouse.rightButton.wasPressedThisFrame&&pathAxis.Count>0)Undo();
            Vector2 q;
            shown=false;closing=false;along=across=-1;diagA=diagB=-1;segment=0;pathGuides.Clear();
            var cam=Cam;if(!cam)return;
            var ray=cam.ScreenPointToRay(pos);
            if(drawFloat&&pathAxis.Count==0){
                if(!WaterUnder(ray,out q)){Status=NoWater;return;}
                q=AimPath(q);
            }else if(pathAxis.Count==0&&shapes.Count==0){
                if(DeckEdge(ray,out q,out float level))draft.height=level-style.level;
                else{
                    if(!GetRaycastResult(out ControlPoint cp))return;
                    var hit=cp.m_Position;
                    q=AimPath(new Vector2(hit.x,hit.z));draft.height=hit.y+offset;
                }
            }else{
                if(!new Plane(Vector3.up,-draftHeight).Raycast(ray,out float t))return;
                var raw=ray.GetPoint(t).xz();
                q=AimPath(raw);
                if(pathAxis.Count>0){
                    var end=pathAxis[pathAxis.Count-1];
                    var screen=cam.WorldToScreenPoint(new Vector3(end.x,draftHeight,end.y));
                    // Finishing depends on the cursor alone: a length step may round a short segment to nothing.
                    if(pathAxis.Count>=2&&((raw-end).sqrMagnitude<.09f||(screen.z>0&&((Vector2)screen-pos).magnitude<=(magnet?14:5)))){q=end;closing=true;pathGuides.Clear();}
                    segment=(q-end).magnitude;
                }
            }
            top=new Vector3(q.x,draftHeight,q.y);
            var data=terrain.GetHeightData(true);
            foot=new Vector3(q.x,TerrainUtils.SampleHeight(ref data,new float3(q.x,draft.height,q.y)),q.y);
            shown=true;
            if(mouse.leftButton.wasPressedThisFrame){
                // A built pier is changed only by its own apply button, the path just joins its contours.
                if(closing){if(Editing)CommitPath();else Finish();return;}
                if(pathAxis.Count>=PointLimit){Status="Максимум "+PointLimit+" точек";return;}
                if(pathAxis.Count>0&&segment<.3f){Status=pathAxis.Count<2?"Для дорожки нужны две точки":"Слишком близко к последней точке";return;}
                if(pathAxis.Count==0&&shapes.Count==0)liftBase=draft.height-liftCm*.01f;
                if(pathAxis.Count==0)BeginNextContour();
                pathAxis.Add(q);if(pathAxis.Count==1)RememberPathStart(q);pathGuides.Clear();last=null;dirty=true;Status="";
            }
            // The walkway being drawn is a strip of its own, the decks beside it change only with the ready contours.
            if(dirty&&PreviewDue){DrawPreview();dirty=false;}
            if(last.HasValue&&(q-last.Value).sqrMagnitude<.0001f)return;
            last=q;
            ShowPathTrail();
            var outline=PathOutline();
            if(outline==null)Status="";
            else{var look=style.Copy();look.afloat=drawFloat;look.FitRim(outline);Status=ContourError(outline,look)??"";}
        }
        internal readonly List<Vector2> pathGuides=new List<Vector2>();
        // The contours a walkway can stand on: those of this pier, and the built piers when snapping to them is on.
        List<List<Vector2>> PathRings(){
            var rings=new List<List<Vector2>>();
            foreach(var part in shapes)rings.Add(part.points);
            if(EnabledSnap(Mask.ExistingGeometry))foreach(var pier in store.Items)if(pier!=editing)rings.AddRange(pier.Borders);
            return rings;
        }
        void OnEdge(Vector2 axis){site.Label="Край контура";site.Axis=axis.normalized;}
        Vector2 AimPath(Vector2 raw){
            pathGuides.Clear();
            var candidate=Match(raw);
            var rings=PathRings();
            int n=pathAxis.Count;
            var from=n==0?raw:pathAxis[n-1];Vector2 q=raw,dir=default;bool caught=false;
            if(n>0){
                q=PathAim.Turn(from,n>1?from-pathAxis[n-2]:pathStart,n>1?default:pathStart2,raw,right,grid,angle45,lengthStep,out caught);
                if(caught)dir=(q-from).normalized;
                if(caught&&PathAim.Meet(rings,from,dir,raw,PathAim.Reach,out var meet)){OnEdge(default);return meet;}
            }
            if(PathAim.Edge(rings,raw,caught?ContourSnap:PathAim.Reach,out var edge,out var axis)){OnEdge(axis);return edge;}
            if(grid&&n>0)return q;
            if(site.Label!=null){
                if(!caught)return candidate;
                var along=from+dir*Vector2.Dot(candidate-from,dir);
                if((along-candidate).sqrMagnitude<.0625f)return along;
                site.Label=null;
            }
            if(!guides)return q;
            if(n>1)rings.Add(pathAxis);
            return PathAim.Guide(rings,q,from,dir,pathGuides);
        }
        // The edge of a built pier under the cursor, at the height of its deck and not of the ground behind it.
        bool DeckEdge(Ray ray,out Vector2 point,out float level){
            point=default;level=0;float best=float.MaxValue;
            if(!EnabledSnap(Mask.ExistingGeometry))return false;
            foreach(var pier in store.Items)for(int i=0;i<pier.Borders.Count;i++){
                float h=pier.Plan.Level(i);
                if(!new Plane(Vector3.up,-h).Raycast(ray,out float t))continue;
                var raw=ray.GetPoint(t).xz();
                if(!PathAim.Edge(new List<List<Vector2>>{pier.Borders[i]},raw,PathAim.Reach,out var q,out var axis))continue;
                float d=(q-raw).sqrMagnitude;
                if(d>=best)continue;
                best=d;point=q;level=h;OnEdge(axis);
            }
            return best<float.MaxValue;
        }
        void ShowPathTrail(){
            if(!pathMode){if(pathTrail!=null)pathTrail.Hide();return;}
            var axis=PathAxisNow();
            if(axis.Count<2){if(pathTrail!=null)pathTrail.Hide();return;}
            if(pathTrail==null)pathTrail=new PathTrail(mats[5]);
            pathTrail.Show(axis,pathWidth,draftHeight,PathRings());
        }
    }
}

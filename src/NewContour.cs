using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using Game.Simulation;
using Game.Tools;

namespace PierBuilder
{
    // Draws one new contour. The ready ones only hold its points and are never changed here.
    public partial class PierTool
    {
        // The player has asked for one more contour. Lasts until it is closed or called off.
        bool adding;
        const string DrawHint=Hints.Draw;
        string NewHint=>drawFloat?FloatHint:DrawHint;
        internal ContourStep Step=>ContourSteps.Of(PointsOn,pathMode,shapes.Count,Count,adding);
        internal bool Adding=>shapes.Count>0&&Step==ContourStep.Draw;
        void AddContour(bool pontoon){
            if(placing)SetPlacement(false);
            if(!LeavePath())return;
            if(Editing)EditNodes=true;else DrawingEnabled=true;
            if(Count>0){Status="Сначала замкните начатый контур";return;}
            // The first contour is drawn without asking, only its kind is chosen.
            if(shapes.Count==0){drawFloat=pontoon;last=null;dirty=true;Status=pontoon?FloatHint:"";return;}
            if(adding&&drawFloat==pontoon){StopAdding();return;}
            adding=true;drawFloat=pontoon;
            ClearHold();ClearBranch();drag=dragRing=-1;InsertionMark=null;ClearStartAxis();
            last=null;dirty=true;Status=NewHint;
        }
        void StopAdding(){
            adding=drawFloat=false;reopened=null;draft.points.Clear();ClearStartAxis();
            RememberActive();
            shown=closing=false;last=null;dirty=true;Status=EditHint;
        }
        void DrawContour(Mouse mouse,Vector2 pos,bool blocked){
            if(blocked)RestDrawing();
            else{
                PointInput(mouse,pos);
                // The new contour is a line for now, only the ready ones are drawn.
                if(dirty&&Step==ContourStep.Draw&&PreviewDue){DrawPreview();dirty=false;}
            }
            if(editing!=null)store.Visible(editing,false);
        }
        // The cursor is over the panel or the points are off: the started contour stays as it is.
        void RestDrawing(){
            shown=false;
            if(dirty||last.HasValue){
                if(dirty){
                    if(!PreviewDue)return;
                    DrawPreview();
                }
                style.afloat=drawFloat;
                Status=Count>=3?style.Error(draft.points)??"":Adding?NewHint:"";
            }
            last=null;dirty=false;
        }
        // A corner or an edge of a ready contour under the cursor holds the point, as far as the screen shows it.
        Vector2 HoldOn(Vector2 q,Vector2 pos){
            int corner=PointUnder(pos,out int ring,out int slot,out var edge);
            if(ring<0)return q;
            var to=corner>=0?shapes[ring].points[corner]:edge;
            // On an edge the point may already be lined up with the other ones.
            if((to-q).sqrMagnitude<=(corner>=0?0:ContourSnap*ContourSnap))return q;
            along=across=diagA=diagB=-1;
            return to;
        }
        // The angle and the edge under the cursor together. A corner under the cursor wins over both.
        bool HoldDrawn(Vector2 raw,Vector2 candidate,Vector2 pos,ref Vector2 q){
            int corner=PointUnder(pos,out int ring,out _,out _);
            if(corner>=0||!HoldAngle(draft.points,Count,raw,candidate,ring>=0||OnContourEdge(draft.points,raw),out var held))return false;
            q=held;return true;
        }
        void PointInput(Mouse mouse,Vector2 pos){
            if(dirty)last=null;
            if(mouse.rightButton.wasPressedThisFrame){
                Undo();
                if(Step!=ContourStep.Draw)return;
            }
            var p=draft.points;
            Vector2 q;
            shown=false;closing=false;along=across=-1;diagA=diagB=-1;
            if(drawFloat&&Count==0){
                if(!Cam)return;
                if(!WaterUnder(Cam.ScreenPointToRay(pos),out q)){Status=NoWater;return;}
                q=HoldOn(SnapContour(Match(q)),pos);
                if(Status==NoWater)Status=NewHint;
            }else if(Count==0&&shapes.Count==0&&!Editing){
                if(!GetRaycastResult(out ControlPoint cp))return;
                var hit=cp.m_Position;
                q=SnapContour(Match(new Vector2(hit.x,hit.z)));
                draft.height=hit.y+offset;
            }else{
                var cam=Cam;if(!cam)return;
                var ray=cam.ScreenPointToRay(pos);
                if(!new Plane(Vector3.up,-draftHeight).Raycast(ray,out float t))return;
                var hit=ray.GetPoint(t);
                var raw=new Vector2(hit.x,hit.z);
                if(Count==0)q=HoldOn(SnapContour(Match(raw)),pos);
                else{
                    var screen=cam.WorldToScreenPoint(First);
                    if(Count>=3 && screen.z>0 && ((Vector2)screen-pos).magnitude<=(magnet?14:5))raw=p[0];
                    q=Snap.Resolve(p,raw,right,grid,magnet,out closing,lengthStep,angle45,Count==1?startAxis:default,Count==1?startAxis2:default);
                    Vector2 candidate=raw;
                    if(!closing&&!grid){
                        candidate=Match(raw);
                        if(site.Label!=null)q=candidate;
                    }
                    if(!closing)q=SnapContour(q);
                    if(guides&&!closing&&(grid||site.Label==null)){
                        var aligned=Snap.Align(p,q,out along,out across);
                        if(!grid||(aligned-q).sqrMagnitude<.000001f)q=aligned;
                        else along=across=-1;
                        if(Count>=3&&(q-p[0]).sqrMagnitude<.0001f)closing=true;
                    }
                    if(angle45&&!closing&&Count>=2&&(grid||site.Label==null)&&Snap.Diagonal(p[Count-1]-p[Count-2],raw-p[Count-1],out _)){
                        q=Snap.Resolve(p,raw,false,grid,magnet,out closing,lengthStep,true);
                        diagA=Count-1;along=across=-1;
                    }
                    if(!closing&&!(!grid&&HoldDrawn(raw,candidate,pos,ref q)))q=HoldOn(SnapContour(q),pos);
                    if(Count>=3&&((raw-p[0]).sqrMagnitude<=ContourSnap*ContourSnap||(q-p[0]).sqrMagnitude<.09f)){closing=true;q=p[0];}
                    if((q-p[0]).sqrMagnitude>65536){Status="Предел от начала — 256 м";return;}
                }
            }
            if(Count>=3 && (q-p[0]).sqrMagnitude<.09f){closing=true;q=p[0];}
            segment=Count==0?0:(q-p[Count-1]).magnitude;
            top=new Vector3(q.x,draftHeight,q.y);
            var data=terrain.GetHeightData(true);
            foot=new Vector3(q.x,TerrainUtils.SampleHeight(ref data,new float3(q.x,draft.height,q.y)),q.y);
            shown=true;
            if(mouse.leftButton.wasPressedThisFrame){
                if(closing){CommitOpen();return;}
                if(Count>=PointLimit){Status="Максимум "+PointLimit+" точек";return;}
                if(Count>0 && segment<.3f){Status="Слишком близко к последней точке";return;}
                if(Count==0)liftBase=draft.height-liftCm*.01f;
                if(Count==0)BeginNextContour();
                p.Add(q);if(p.Count==1)RememberStart(q);last=null;dirty=true;Status="";segment=0;
            }
            if(Count==0 || (last.HasValue&&(q-last.Value).sqrMagnitude<.0001f))return;
            last=q;
            var outline=new List<Vector2>(p);
            if(!closing && Count<PointLimit && segment>=.3f)outline.Add(q);
            if(outline.Count>=3){var check=new List<Vector2>(outline);SeatOnContours(check);Status=ContourError(check,style)??"";}
            else Status="";
        }
    }
}

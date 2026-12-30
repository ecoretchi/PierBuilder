using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Jobs;
using Unity.Mathematics;
using Game.Simulation;
using Game.Tools;

namespace PierBuilder
{
    public partial class PierTool
    {
        internal Style style=new Style();
        
        internal int along=-1,across=-1;
        internal bool dirty,requestFinish; public bool grid=false,magnet=true,shown,closing;
        internal Vector3 top,foot;
        internal float segment;
        internal int Count=>draft.points.Count;
        internal Camera Cam=>cameraSystem.activeCamera;
        internal Vector3 First=>new Vector3(draft.points[0].x,draftHeight,draft.points[0].y);
        Vector2? last;
        float offset=.35f;
        static readonly int[] LiftSteps={5,10,25,50,100,200};
        int liftIndex=3,liftCm;
        float liftBase;
        void Raise(int direction){
            if(liftCm==0)liftBase=draft.height;
            liftCm+=direction*LiftSteps[liftIndex];
            if(Count==0&&shapes.Count==0&&pathAxis.Count==0)offset=.35f+liftCm*.01f;
            else draft.height=liftBase+liftCm*.01f;
            nextGateCheck=0;last=null;dirty=true;
        }
        internal void Finish(){
            if(pathAxis.Count>=2&&!CommitPath())return;
            if(Count>=3&&!CommitOpen())return;
            if(shapes.Count==0){Status=pathMode||pathAxis.Count>0?"Для дорожки нужны две точки":"Нужно минимум три точки";return;}
            var plan=LivePlan(false);
            if(!Build(plan)){
                Refusal.Show(editing==null?"Пирс не построен":"Изменения не применены",Status);
                dirty=true;last=null;return;
            }
            ResetDraft();Status="Пирс построен";
        }
        internal void Undo(){
            if(pathMode){UndoPath();return;}
            if(Count==0){
                if(Editing||shapes.Count==0)return;
                var lastPart=shapes[shapes.Count-1];
                shapes.RemoveAt(shapes.Count-1);
                style=lastPart.style.Copy();MatchCard();
                if(lastPart.axis!=null&&lastPart.axis.Count>0)ReopenPath(lastPart);
                else{pathMode=false;draft.points.Clear();draft.points.AddRange(lastPart.points);}
                activeContour=shapes.Count;startedFrom=-1;DrawingEnabled=true;last=null;dirty=true;Status="";return;
            }
            draft.points.RemoveAt(Count-1);style.Ensure(Count);if(!style.openEntry&&shapes.Count==0)ResetEntrance();last=null;dirty=true;
            if(Count==0)ClearStartAxis();
            if(Count==0&&shapes.Count==0)ResetDraft();
            Status="";
        }
        protected override JobHandle OnUpdate(JobHandle deps){
            var k=Keyboard.current;var mouse=Mouse.current;
            if(!Ready||!Active||k==null||mouse==null||!Init())return deps;
            if(confirming){
                if(removeNow||k.escapeKey.wasPressedThisFrame||mouse.rightButton.wasPressedThisFrame)ResolveRemoval(removeNow);
                return deps;
            }
            if(k.deleteKey.wasPressedThisFrame&&(selected!=null||Editing||HasDraft)){AskRemoval();return deps;}
            if(placing&&k.escapeKey.wasPressedThisFrame){SetPlacement(false);return deps;}
            if(attachId!=0){AttachSelected();return deps;}
            if(k.escapeKey.wasPressedThisFrame){
                if(Editing)CancelEdit();else if(selected!=null)StartNew();else Toggle();
                return deps;
            }
            var pos=mouse.position.ReadValue();
            bool blocked=Controller.OverUI(pos);
            if(selected!=null){
                if(!blocked && mouse.leftButton.wasPressedThisFrame && Cam){
                    selected=store.Pick(Cam.ScreenPointToRay(pos));
                    if(selected==null)StartNew();
                }
                return deps;
            }
            if(!pathMode && !Editing && !HasDraft && !blocked && mouse.leftButton.wasPressedThisFrame && Cam && !k.shiftKey.isPressed){
                selected=store.Pick(Cam.ScreenPointToRay(pos));
                
            if(selected!=null){shown=false;return deps;}
            }
            if(requestFinish||k.enterKey.wasPressedThisFrame){requestFinish=false;Finish();return deps;}
            if(k.pageUpKey.wasPressedThisFrame)Raise(1);
            if(k.pageDownKey.wasPressedThisFrame)Raise(-1);
            if(placing){EntranceInput(mouse,pos,blocked);return deps;}
            // From here on the two modes part: the walkway has its own clicks, snaps and finish in PathDrawing.cs.
            if(pathMode){PathUpdate(mouse,pos,blocked,k.shiftKey.isPressed);return deps;}
            if(pathTrail!=null)pathTrail.Hide();
            if(!blocked&&mouse.leftButton.wasPressedThisFrame&&
               (Editing?!EditNodes:!DrawingEnabled)&&PickContour(pos))return deps;
            if(Editing){
                if(EditNodes&&shapes.Count>0&&Count>0){
                    shapeTaken=!blocked&&ShapeHold(mouse,pos,blocked);
                    if(!blocked)PointInput(mouse,pos);
                    shapeTaken=false;
                    if(preview==null)preview=new Structure(mats);
                    if(dirty){DrawPreview(null,draft.height);dirty=false;}
                    if(editing!=null)store.Visible(editing,false);
                    return deps;
                }
                EditInput(mouse,pos,blocked);return deps;
            }
            if(blocked||!DrawingEnabled){
                shown=false;
                if(preview!=null && (dirty||last.HasValue)){
                    DrawPreview(shapes.Count>0?null:draft.points,draft.height);
                    Status=Count>=3?style.Error(draft.points)??"":"";
                    last=null;dirty=true;
                }
                dirty=false;return deps;
            }
            if(shapes.Count>0){
                if(Count>0){
                    shapeTaken=ShapeHold(mouse,pos,blocked);
                    if(!blocked)PointInput(mouse,pos);
                    shapeTaken=false;
                    return deps;
                }
                EditInput(mouse,pos,blocked);return deps;
            }
            PointInput(mouse,pos);
            return deps;
        }
        void PointInput(Mouse mouse,Vector2 pos){
            if(dirty){last=null;dirty=false;}
            if(mouse.rightButton.wasPressedThisFrame&&!shapeTaken)Undo();
            var p=draft.points;
            Vector2 q;
            shown=false;closing=false;along=across=-1;diagA=diagB=-1;
            if(Count==0){
                if(!GetRaycastResult(out ControlPoint cp))return;
                var hit=cp.m_Position;
                q=SnapContour(Match(new Vector2(hit.x,hit.z)));
                if(shapes.Count==0)draft.height=hit.y+offset;
            }else{
                var cam=Cam;if(!cam)return;
                var ray=cam.ScreenPointToRay(pos);
                if(!new Plane(Vector3.up,-draftHeight).Raycast(ray,out float t))return;
                var hit=ray.GetPoint(t);
                var raw=new Vector2(hit.x,hit.z);
                var screen=cam.WorldToScreenPoint(First);
                if(Count>=3 && screen.z>0 && ((Vector2)screen-pos).magnitude<=(magnet?14:5))raw=p[0];
                q=Snap.Resolve(p,raw,right,grid,magnet,out closing,lengthStep,angle45,Count==1?startAxis:default,Count==1?startAxis2:default);
                if(!closing&&!grid){
                    var candidate=Match(raw);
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
                if(!closing)q=SnapContour(q);
                if(Count>=3&&((raw-p[0]).sqrMagnitude<=ContourSnap*ContourSnap||(q-p[0]).sqrMagnitude<.09f)){closing=true;q=p[0];}
                if((q-p[0]).sqrMagnitude>65536){Status="Предел от начала — 256 м";return;}
            }
            if(Count>=3 && (q-p[0]).sqrMagnitude<.09f){closing=true;q=p[0];}
            segment=Count==0?0:(q-p[Count-1]).magnitude;
            top=new Vector3(q.x,draftHeight,q.y);
            var data=terrain.GetHeightData(true);
            foot=new Vector3(q.x,TerrainUtils.SampleHeight(ref data,new float3(q.x,draft.height,q.y)),q.y);
            shown=true;
            if(mouse.leftButton.wasPressedThisFrame&&!shapeTaken){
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
            if(preview==null)preview=new Structure(mats);
            DrawPreview(outline,draft.height);
            if(outline.Count>=3){var check=new List<Vector2>(outline);SeatOnContours(check);Status=ContourError(check,style)??"";}
            else Status="";
        }
    }
}

static class PierPoint
{
    internal static Vector2 xz(this Vector3 p)=>new Vector2(p.x,p.z);
}








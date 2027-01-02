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
        internal Style style=BoardRun.Ready(new Style(),1);
        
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
            Moor();
            if(Stranded() is string ashore){
                Status=ashore;Refusal.Show(editing==null?"Пирс не построен":"Изменения не применены",Status);
                dirty=true;last=null;return;
            }
            var plan=LivePlan(false);
            if(!Build(plan)){
                Refusal.Show(editing==null?"Пирс не построен":"Изменения не применены",Status);
                dirty=true;last=null;return;
            }
            ResetDraft();Status=Hints.Built;
        }
        internal void Undo(){
            if(pathMode){UndoPath();return;}
            if(Count==0){
                if(adding&&shapes.Count>0){StopAdding();return;}
                if(Editing||shapes.Count==0)return;
                var lastPart=shapes[shapes.Count-1];
                shapes.RemoveAt(shapes.Count-1);reopened=lastPart;if(shapes.Count==0)DropMarina();
                drawFloat=lastPart.floats;openWater=lastPart.water;
                style=lastPart.style.Copy();MatchCard();
                if(lastPart.axis!=null&&lastPart.axis.Count>0)ReopenPath(lastPart);
                else{pathMode=false;adding=true;draft.points.Clear();draft.points.AddRange(lastPart.points);}
                activeContour=shapes.Count;startedFrom=-1;DrawingEnabled=true;last=null;dirty=true;Status="";return;
            }
            draft.points.RemoveAt(Count-1);style.Ensure(Count);if(!style.openEntry&&shapes.Count==0)ResetEntrance();last=null;dirty=true;
            if(Count==0){ClearStartAxis();reopened=null;}
            if(Count==0&&shapes.Count==0){bool kind=drawFloat;ResetDraft();drawFloat=kind;}
            Status="";
        }
        protected override JobHandle OnUpdate(JobHandle deps){
            var k=Keyboard.current;var mouse=Mouse.current;
            if(!Ready||!Active||k==null||mouse==null||!Init())return deps;
            overBerth=null;ClearHover();SeeBoats();
            if(confirming){
                if(removeNow||k.escapeKey.wasPressedThisFrame||mouse.rightButton.wasPressedThisFrame)ResolveRemoval(removeNow);
                return deps;
            }
            bool typing=Typing();
            if(!typing&&k.deleteKey.wasPressedThisFrame&&(selected!=null||Editing||HasDraft)){AskRemoval();return deps;}
            if(!typing&&placing&&k.escapeKey.wasPressedThisFrame){SetPlacement(false);return deps;}
            if(attachId!=0){AttachSelected();return deps;}
            if(!typing&&k.escapeKey.wasPressedThisFrame){
                if(adding&&shapes.Count>0)StopAdding();
                else if(Editing){KeepDraft();CancelEdit();}else if(selected!=null)StartNew();else Toggle();
                return deps;
            }
            var pos=mouse.position.ReadValue();
            bool blocked=Controller.OverUI(pos);
            if(!blocked&&mouse.rightButton.wasPressedThisFrame){TakeBack(pos);return deps;}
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
            if(requestFinish||(!typing&&k.enterKey.wasPressedThisFrame)){requestFinish=false;Finish();return deps;}
            if(!typing&&k.pageUpKey.wasPressedThisFrame)Raise(1);
            if(!typing&&k.pageDownKey.wasPressedThisFrame)Raise(-1);
            KeepPreviewRails();
            if(SlideInput(mouse,pos))return deps;
            if(placing){EntranceInput(mouse,pos,blocked);return deps;}
            // From here on the two modes part: the walkway has its own clicks, snaps and finish in PathDrawing.cs.
            if(pathMode){PathUpdate(mouse,pos,blocked,k.shiftKey.isPressed);return deps;}
            if(pathTrail!=null)pathTrail.Hide();
            if(BerthInput(mouse,pos,blocked))return deps;
            Hover(pos,blocked);
            if(!blocked&&!PointsOn&&mouse.leftButton.wasPressedThisFrame&&PickUnder(pos))return deps;
            // One step at a time: a new contour never changes the ready ones, and their points never start a new one.
            switch(Step){
                case ContourStep.Draw:DrawContour(mouse,pos,blocked);break;
                case ContourStep.Points:EditPoints(mouse,pos,blocked);break;
                default:if(Count>0||shapes.Count==0)RestDrawing();else ShowContours();break;
            }
            return deps;
        }
    }
}

static class PierPoint
{
    internal static Vector2 xz(this Vector3 p)=>new Vector2(p.x,p.z);
}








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
        internal Vector3 First=>new Vector3(draft.points[0].x,draft.height,draft.points[0].y);
        Vector2? last;
        float offset=.35f;
        static readonly int[] LiftSteps={5,10,25,50,100,200};
        int liftIndex=3,liftCm;
        float liftBase;
        void Raise(int direction){
            if(liftCm==0)liftBase=draft.height;
            liftCm+=direction*LiftSteps[liftIndex];
            if(Count==0)offset=.35f+liftCm*.01f;
            else draft.height=liftBase+liftCm*.01f;
            nextGateCheck=0;last=null;dirty=true;
        }
        internal void Finish(){
            Status=style.Error(draft.points);
            if(Status!=null)return;
            if(!Build(draft))return;ResetDraft();Status="Пирс построен";
        }
        internal void Undo(){
            if(Count==0)return;
            draft.points.RemoveAt(Count-1);style.Ensure(Count);if(!style.openEntry)ResetEntrance();last=null;dirty=true;
            if(Count==0)ResetDraft();
            Status="";
        }
        protected override JobHandle OnUpdate(JobHandle deps){
            var k=Keyboard.current;var mouse=Mouse.current;
            if(!Ready||!Active||k==null||mouse==null||!Init())return deps;
            if(confirming){
                if(removeNow||k.escapeKey.wasPressedThisFrame||mouse.rightButton.wasPressedThisFrame)ResolveRemoval(removeNow);
                return deps;
            }
            if(k.deleteKey.wasPressedThisFrame&&(selected!=null||Editing||Count>0)){AskRemoval();return deps;}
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
            if(!Editing && Count==0 && !blocked && mouse.leftButton.wasPressedThisFrame && Cam && !k.shiftKey.isPressed){
                selected=store.Pick(Cam.ScreenPointToRay(pos));
                
            if(selected!=null){shown=false;return deps;}
            }
            if(requestFinish||k.enterKey.wasPressedThisFrame){requestFinish=false;Finish();return deps;}
            if(k.pageUpKey.wasPressedThisFrame)Raise(1);
            if(k.pageDownKey.wasPressedThisFrame)Raise(-1);
            if(placing){EntranceInput(mouse,pos,blocked);return deps;}
            if(Editing){EditInput(mouse,pos,blocked);return deps;}
            if(blocked||!DrawingEnabled){
                shown=false;
                if(preview!=null && (dirty||last.HasValue)){
                    Draw(preview,p: draft.points,h:draft.height);
                    Status=Count>=3?style.Error(draft.points)??"":"";
                    last=null;dirty=true;
                }
                dirty=false;return deps;
            }
            if(dirty){last=null;dirty=false;}
            if(mouse.rightButton.wasPressedThisFrame)Undo();
            var p=draft.points;
            Vector2 q;
            shown=false;closing=false;along=across=-1;
            if(Count==0){
                if(!GetRaycastResult(out ControlPoint cp))return deps;
                var hit=cp.m_Position;
                q=Match(new Vector2(hit.x,hit.z));draft.height=hit.y+offset;
            }else{
                var cam=Cam;if(!cam)return deps;
                var ray=cam.ScreenPointToRay(pos);
                if(!new Plane(Vector3.up,-draft.height).Raycast(ray,out float t))return deps;
                var hit=ray.GetPoint(t);
                var raw=new Vector2(hit.x,hit.z);
                var screen=cam.WorldToScreenPoint(First);
                if(Count>=3 && screen.z>0 && ((Vector2)screen-pos).magnitude<=(magnet?14:5))raw=p[0];
                q=Snap.Resolve(p,raw,right,grid,magnet,out closing,lengthStep);
                if(!closing&&!grid){
                    var candidate=Match(raw);
                    if(site.Label!=null)q=candidate;
                }
                if(guides&&!closing&&(grid||site.Label==null)){
                    var aligned=Snap.Align(p,q,out along,out across);
                    if(!grid||(aligned-q).sqrMagnitude<.000001f)q=aligned;
                    else along=across=-1;
                    if(Count>=3&&(q-p[0]).sqrMagnitude<.0001f)closing=true;
                }
                if((q-p[0]).sqrMagnitude>65536){Status="Предел от начала — 256 м";return deps;}
            }
            if(Count>=3 && (q-p[0]).sqrMagnitude<.09f){closing=true;q=p[0];}
            segment=Count==0?0:(q-p[Count-1]).magnitude;
            top=new Vector3(q.x,draft.height,q.y);
            var data=terrain.GetHeightData(true);
            foot=new Vector3(q.x,TerrainUtils.SampleHeight(ref data,new float3(q.x,draft.height,q.y)),q.y);
            shown=true;
            if(mouse.leftButton.wasPressedThisFrame){
                if(closing){Finish();return deps;}
                if(Count>=64){Status="Максимум 64 точки";return deps;}
                if(Count>0 && segment<.3f){Status="Слишком близко к последней точке";return deps;}
                if(Count==0)liftBase=draft.height-liftCm*.01f;
                p.Add(q);last=null;dirty=true;Status="";segment=0;
            }
            if(Count==0 || (last.HasValue&&(q-last.Value).sqrMagnitude<.0001f))return deps;
            last=q;
            var outline=new List<Vector2>(p);
            if(!closing && Count<64 && segment>=.3f)outline.Add(q);
            if(preview==null)preview=new Structure(mats);
            Draw(preview,outline,draft.height);
            Status=outline.Count>=3?style.Error(outline)??"":"";
            return deps;
        }
    }
}








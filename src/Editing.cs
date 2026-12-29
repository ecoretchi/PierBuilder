using UnityEngine;
using UnityEngine.InputSystem;
using Game.Tools;

namespace PierBuilder
{
    public partial class PierTool
    {
        Pier selected,editing;
        internal int drag=-1;
        internal int branchRing=-1,branchIndex=-1;
        internal bool branchHover;
        readonly Vector3[] projected=new Vector3[PointLimit];
        Vector2 press;
        int holdRing=-1,holdIndex=-1,holdSlot=-1;
        Vector2 holdPoint;
        bool holdMoved,holdInserted;
        float holdSince;
        // Holding an edge this long or dragging it puts a point into it, a shorter click starts the next contour there.
        const float HoldTime=.8f;
        // The hand shakes while the button goes down, movement counts only after this.
        const float ShakeTime=.1f;
        bool shapeTaken;
        internal Vector3? InsertionMark;
        internal bool DrawingEnabled=true;
        internal bool EditNodes { get; private set; }
        internal bool PointsOn=>Editing?EditNodes:DrawingEnabled;
        string EditHint=>PointsOn?(Count>0?"Ставьте точки следующего контура. ЛКМ по первой точке замыкает его.":"Клик по точке или грани начинает следующий контур. Удержание точки двигает её, удержание грани 0,8 с или движение добавляет точку. ПКМ по узлу — удалить."):"Контур закреплён. Можно менять параметры пирса";
        internal void ToggleNodes(){
            if(!Editing)return;
            EditNodes=!EditNodes;
            drag=-1;InsertionMark=null;ClearHold();ClearBranch();dirty=true;
        }
        Style previousStyle;
        internal Pier Selected=>selected;
        internal bool Editing=>editing!=null;
        internal Vector3 Node(int i)=>new Vector3(draft.points[i].x,draftHeight,draft.points[i].y);
        internal Pier Hovered {get;private set;}
        internal void PickFromDefaultTool(){
            Hovered=null;
            var mouse=Mouse.current;
            if(confirming||store.Last==null||Editing||HasDraft||(!Active&&!Removing&&m_ToolSystem.activeTool!=m_DefaultToolSystem)||
                mouse==null||!Cam)return;
            var pos=mouse.position.ReadValue();
            if(Controller.OverUI(pos))return;
            Hovered=store.Pick(Cam.ScreenPointToRay(pos));
            if(Removing||Active||Hovered==null||!mouse.leftButton.wasPressedThisFrame)return;
            Toggle();selected=Hovered;
        }
        internal void StartNew(){
            ResetEntrance();DrawingEnabled=true;selected=null;style.through=false;Status="Выбери начальную точку";
        }
        internal void BeginEdit(){
            if(selected==null)return;
            editing=selected;selected=null;ShowBenches(editing.Id,false);
            previousStyle=style;style.walking=true;
            ClearShapes();
            foreach(var part in editing.Plan.parts)shapes.Add(part.Copy());
            activeContour=0;style=shapes[0].style.Copy();style.walking=true;MatchCard();
            draft=new Plan{height=editing.Plan.height};liftCm=0;offset=.35f;
            EditNodes=false;drag=-1;InsertionMark=null;ClearHold();ClearBranch();dirty=true;shown=false;
            Status=EditHint;
        }
        internal void CancelEdit(){
            if(!Editing)return;
            ClearPreviewRails();
            store.Visible(editing,true);ShowBenches(editing.Id,true);
            selected=editing;editing=null;drag=-1;
            style=previousStyle;previousStyle=null;MatchCard();
            ResetDraft();Status="";
        }
        void EndSelection(){CancelEdit();selected=null;}
        bool ShapeHold(Mouse mouse,Vector2 pos,bool blocked){
            InsertionMark=null;
            if(!PointsOn||pathMode||!Cam){ClearHold();return false;}
            if(holdRing>=0&&mouse.leftButton.isPressed){
                if(UnityEngine.Time.unscaledTime-holdSince<ShakeTime)press=pos;
                else if((pos-press).sqrMagnitude>=9)holdMoved=true;
                if(holdIndex<0&&holdSlot>=0){
                    if(!holdMoved&&UnityEngine.Time.unscaledTime-holdSince<HoldTime){InsertionMark=new Vector3(holdPoint.x,RingHeight(holdRing),holdPoint.y);return true;}
                    // Dragging the edge puts the point in at once and takes it along, holding still does it after the wait.
                    InsertHeld();holdInserted=true;
                }
                if(holdMoved&&holdIndex>=0)DragHeld(pos);
                return true;
            }
            if(holdRing>=0&&!mouse.leftButton.isPressed){
                bool moved=holdMoved||holdInserted;
                int ring=holdRing,index=holdIndex,slot=holdSlot;
                var point=holdPoint;
                ClearHold();
                if(!moved){
                    if(index>=0&&ring>=0&&ring<shapes.Count&&index<shapes[ring].points.Count)UseContourPoint(shapes[ring].points[index]);
                    else if(slot>=0&&ring>=0)UseContourEdge(point);
                }
                drag=-1;dragRing=-1;
                return true;
            }
            if(blocked)return holdRing>=0;
            var camera=Cam;
            int handle=-1,slotHit=-1,ringHit=-1;var hitPoint=Vector2.zero;float best=16*16;
            for(int r=0;r<shapes.Count;r++){
                var nodes=shapes[r].points;
                if(projected.Length<nodes.Count)continue;
                for(int i=0;i<nodes.Count;i++)projected[i]=camera.WorldToScreenPoint(new Vector3(nodes[i].x,RingHeight(r),nodes[i].y));
                int found=EdgePick.Find(nodes,projected,pos,!camera.orthographic,out int foundSlot,out var foundPoint);
                if(found>=0){
                    float d=((Vector2)projected[found]-pos).sqrMagnitude;
                    if(d<best){best=d;handle=found;slotHit=-1;ringHit=r;}
                }else if(foundSlot>=0&&handle<0){
                    ringHit=r;slotHit=foundSlot;hitPoint=foundPoint;
                }
            }
            if(slotHit>=0)InsertionMark=new Vector3(hitPoint.x,RingHeight(ringHit),hitPoint.y);
            if(mouse.rightButton.wasPressedThisFrame&&handle>=0&&ringHit>=0){
                var nodes=shapes[ringHit].points;
                if(nodes.Count<=3){Status="Нужно минимум 3 точки";dirty=true;}
                else{
                    if(Count==0)SelectContour(ringHit);
                    shapes[ringHit].style.DropPoint(nodes,handle);
                    nodes.RemoveAt(handle);
                    shapes[ringHit].style.Ensure(nodes.Count);if(ringHit==activeContour)style=shapes[ringHit].style.Copy();
                    shapes[ringHit].axis.Clear();
                    InsertionMark=null;dirty=true;
                }
                return true;
            }
            if(!mouse.leftButton.wasPressedThisFrame||ringHit<0)return false;
            // While the next contour is being drawn the style belongs to it, not to the contour under the cursor.
            if(Count==0&&ringHit!=activeContour)SelectContour(ringHit);
            press=pos;holdRing=ringHit;holdMoved=holdInserted=false;holdSince=UnityEngine.Time.unscaledTime;holdPoint=hitPoint;
            if(handle>=0){holdIndex=handle;holdSlot=-1;drag=handle;dragRing=ringHit;}
            else if(shapes[ringHit].points.Count>=PointLimit){ClearHold();Status="Максимум "+PointLimit+" точек";}
            else{holdIndex=-1;holdSlot=slotHit;}
            return true;
        }
        void InsertHeld(){
            if(holdRing<0||holdSlot<0)return;
            if(!InsertPoint(holdRing,holdSlot,holdPoint)){ClearHold();return;}
            holdIndex=holdSlot;holdSlot=-1;drag=holdIndex;dragRing=holdRing;
        }
        bool InsertPoint(int ring,int slot,Vector2 point){
            if(ring<0||ring>=shapes.Count||slot<=0)return false;
            var nodes=shapes[ring].points;
            if(nodes.Count>=PointLimit){Status="Максимум "+PointLimit+" точек";return false;}
            if(Count==0)SelectContour(ring);
            var a=nodes[slot-1];
            float span=(nodes[slot%nodes.Count]-a).magnitude;
            shapes[ring].style.SplitEdge(slot,span<=.0001f?.5f:(point-a).magnitude/span);
            if(ring==activeContour)style=shapes[ring].style.Copy();
            nodes.Insert(slot,point);
            shapes[ring].axis.Clear();
            InsertionMark=null;dirty=true;
            return true;
        }
        void DragHeld(Vector2 pos){
            if(holdRing<0||holdIndex<0||holdRing>=shapes.Count)return;
            var ray=Cam.ScreenPointToRay(pos);
            if(!new Plane(Vector3.up,-RingHeight(holdRing)).Raycast(ray,out float distance))return;
            var hit=ray.GetPoint(distance);
            var nodes=shapes[holdRing].points;
            if(holdIndex>=nodes.Count)return;
            var q=MoveNode(holdIndex,new Vector2(hit.x,hit.z),nodes);
            if((nodes[holdIndex]-q).sqrMagnitude<=.0001f)return;
            nodes[holdIndex]=q;shapes[holdRing].axis.Clear();dirty=true;
            drag=holdIndex;dragRing=holdRing;
        }
        // A click on an edge: a point of the next contour, the edge itself stays as it is.
        void UseContourEdge(Vector2 q){
            if(Count>=3&&(closing||(q-draft.points[0]).sqrMagnitude<=ContourSnap*ContourSnap)){CommitOpen();return;}
            // The preview has already lined the point up with the other ones.
            if(Count>0&&shown&&(top.xz()-q).sqrMagnitude<=ContourSnap*ContourSnap)q=top.xz();
            UseContourPoint(q);
        }
        void UseContourPoint(Vector2 q){
            if(Count>=PointLimit){Status="Максимум "+PointLimit+" точек";return;}
            if(Count>=3&&(q-draft.points[0]).sqrMagnitude<.09f){CommitOpen();return;}
            if(Count>0&&(q-draft.points[Count-1]).sqrMagnitude<.09f){Status="Слишком близко к последней точке";return;}
            if(Count==0)BeginNextContour();
            draft.points.Add(q);
            if(draft.points.Count==1)RememberStart(q);
            top=new Vector3(q.x,draftHeight,q.y);
            shown=true;segment=0;dirty=true;last=null;Status=EditHint;
        }
        void ClearHold(){holdRing=-1;holdIndex=-1;holdSlot=-1;holdMoved=holdInserted=false;holdPoint=default;}
        void EditInput(Mouse mouse,Vector2 pos,bool blocked){
            string notice=null;
            branchHover=false;shown=Count>0;
            bool held=ShapeHold(mouse,pos,blocked);
            if(!held&&PointsOn&&!blocked&&Cam&&Count==0&&mouse.leftButton.wasPressedThisFrame&&!PickContour(pos))StartContour(pos);
            if(Count>0){
                if(preview==null)preview=new Structure(mats);
                if(dirty){DrawPreview(null,draft.height);dirty=false;}
                if(editing!=null)store.Visible(editing,false);
                return;
            }
            if(!dirty&&(!style.rail||shapes.Count==0||PreviewRailsLive())){if(notice!=null)Status=notice;return;}
            if(preview==null)preview=new Structure(mats);
            DrawPreview(null,draft.height);
            if(editing!=null)store.Visible(editing,false);
            Status=notice??EditHint;
            dirty=false;
        }
        void ClearBranch(){branchRing=-1;branchIndex=-1;branchHover=false;}
        void StartContour(Vector2 pos){
            var cam=Cam;if(!cam)return;
            var ray=cam.ScreenPointToRay(pos);
            if(!new Plane(Vector3.up,-draftHeight).Raycast(ray,out float distance))return;
            BeginNextContour();
            var raw=ray.GetPoint(distance).xz();
            var matched=Match(raw);
            var q=SnapContour(matched);
            draft.points.Add(q);
            RememberStart(q);
            top=new Vector3(q.x,draftHeight,q.y);
            shown=true;segment=0;dirty=true;Status=EditHint;
        }
    }
}




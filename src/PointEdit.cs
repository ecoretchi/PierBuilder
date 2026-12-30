using UnityEngine;
using UnityEngine.InputSystem;

namespace PierBuilder
{
    // Changes the points of the ready contours. Never starts a new one: that is the work of NewContour.cs.
    public partial class PierTool
    {
        // The point under the cursor, ready to be dragged.
        internal int branchRing=-1,branchIndex=-1;
        internal bool branchHover;
        readonly Vector3[] projected=new Vector3[PointLimit];
        Vector2 press;
        int holdRing=-1,holdIndex=-1;
        bool holdMoved;
        float holdSince;
        // The hand shakes while the button goes down, movement counts only after this.
        const float ShakeTime=.1f;
        string EditHint=>PointsOn?"Клик по грани добавляет точку. Точку двигайте ЛКМ, ПКМ убирает её. Новый контур — кнопка «+».":"Контур закреплён. Можно менять параметры пирса";
        // A point of a ready contour is on its way.
        internal bool Dragging=>holdRing>=0&&holdMoved;
        void ClearHold(){holdRing=holdIndex=-1;holdMoved=false;}
        void ClearBranch(){branchRing=branchIndex=-1;branchHover=false;}
        void EditPoints(Mouse mouse,Vector2 pos,bool blocked){
            shown=false;InsertionMark=null;ClearBranch();
            PointHold(mouse,pos,blocked);
            ShowContours();
        }
        void PointHold(Mouse mouse,Vector2 pos,bool blocked){
            if(!Cam)return;
            if(holdRing>=0){
                if(!mouse.leftButton.isPressed){
                    // Now the rails come back.
                    if(Dragging)dirty=true;
                    ClearHold();drag=dragRing=-1;return;
                }
                if(UnityEngine.Time.unscaledTime-holdSince<ShakeTime)press=pos;
                else if((pos-press).sqrMagnitude>=9)holdMoved=true;
                if(holdMoved)DragHeld(pos);
                return;
            }
            if(blocked)return;
            int index=PointUnder(pos,out int ring,out int slot,out var point);
            if(index>=0){branchHover=true;branchRing=ring;branchIndex=index;}
            else if(ring>=0)InsertionMark=new Vector3(point.x,RingHeight(ring),point.y);
            if(mouse.rightButton.wasPressedThisFrame){
                if(index>=0)RemovePoint(ring,index);
                return;
            }
            if(!mouse.leftButton.wasPressedThisFrame)return;
            if(ring<0){
                if(!PickContour(pos))Status="Здесь нет грани. Новый контур — кнопка «+»";
                return;
            }
            // Also for the chosen one: its look may have been changed since.
            SelectContour(ring);
            if(index<0){
                if(!InsertPoint(ring,slot,point))return;
                index=slot;
            }
            press=pos;holdSince=UnityEngine.Time.unscaledTime;holdMoved=false;
            holdRing=dragRing=ring;holdIndex=drag=index;
        }
        // The chosen contour goes first, so on a shared border its own points are changed.
        int PointUnder(Vector2 pos,out int ring,out int slot,out Vector2 point){
            var cam=Cam;
            return EdgePick.Over(shapes.Count,r=>shapes[r].points,
                (r,q)=>cam.WorldToScreenPoint(new Vector3(q.x,RingHeight(r),q.y)),
                projected,activeContour,pos,!cam.orthographic,out ring,out slot,out point);
        }
        void RemovePoint(int ring,int index){
            var nodes=shapes[ring].points;
            if(nodes.Count<=3){Status="Нужно минимум 3 точки";return;}
            SelectContour(ring);
            shapes[ring].style.DropPoint(nodes,index);
            nodes.RemoveAt(index);
            shapes[ring].style.Ensure(nodes.Count);style=shapes[ring].style.Copy();
            shapes[ring].axis.Clear();
            ClearBranch();dirty=true;
        }
        bool InsertPoint(int ring,int slot,Vector2 point){
            if(ring<0||ring>=shapes.Count||slot<=0)return false;
            var nodes=shapes[ring].points;
            if(nodes.Count>=PointLimit){Status="Максимум "+PointLimit+" точек";return false;}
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
        void ShowContours(){
            if(!dirty||!PreviewDue)return;
            DrawPreview();
            if(editing!=null)store.Visible(editing,false);
            Status=EditHint;
            dirty=false;
        }
    }
}

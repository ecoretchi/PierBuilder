using System.Collections.Generic;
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
        // Nothing is wrong and nothing has to be done while the points are off, so the line stays away.
        string EditHint=>!PointsOn?"":LineOf(activeContour)!=null?Hints.Bend:Hints.Edit;
        // A walkway as it was when its point was taken. Null: the point moves alone.
        List<Vector2> holdLine,holdOutline;
        // The contour as it was when its point was taken, for the right button.
        List<Vector2> holdPoints,holdAxis;
        // With Alt one point of a walkway is changed by itself, and the walkway becomes a contour.
        static bool Alone=>Keyboard.current!=null&&Keyboard.current.altKey.isPressed;
        List<Vector2> LineOf(int ring)=>ring>=0&&ring<shapes.Count?PathBend.Line(shapes[ring]):null;
        // A point of a ready contour or an entrance is on its way.
        internal bool Dragging=>holdRing>=0&&holdMoved||slideMoved;
        void ClearHold(){holdRing=holdIndex=-1;holdMoved=false;holdLine=holdOutline=holdPoints=holdAxis=null;ClearSlide();}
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
            // A chosen entrance is held by the edge it stands on, so there the edge gives way. A corner does not.
            if(index<0&&ring>=0&&DoorUnder(pos) is Aim door&&DoorChosen(door.part,door.entry))ring=-1;
            if(index>=0){branchHover=true;branchRing=ring;branchIndex=index;}
            else if(ring>=0&&!AtEnd(ring,slot))InsertionMark=new Vector3(point.x,RingHeight(ring),point.y);
            // A click here is for the point or the edge.
            if(ring>=0){hoverRing=ring;hoverDoor=-1;}
            if(!mouse.leftButton.wasPressedThisFrame)return;
            if(ring<0){
                if(!PickUnder(pos))Status="Здесь нет грани. Новый контур — кнопка «+»";
                return;
            }
            // Said before the choice: a new drawing would put the hint over it.
            if(index<0&&AtEnd(ring,slot)){Status="У торца дорожки точку добавляет клик с Alt, но дорожка станет обычным контуром";return;}
            if(ring!=activeContour)contourPick++;
            // Also for the chosen one: its look may have been changed since.
            SelectContour(ring);
            if(index<0){
                if(!InsertPoint(ring,ref slot,point))return;
                index=slot;
            }
            press=pos;holdSince=UnityEngine.Time.unscaledTime;holdMoved=false;
            holdRing=dragRing=ring;holdIndex=drag=index;
            holdLine=Alone?null:LineOf(ring);holdOutline=holdLine==null?null:new List<Vector2>(shapes[ring].points);
            holdPoints=new List<Vector2>(shapes[ring].points);holdAxis=new List<Vector2>(shapes[ring].axis);
        }
        bool AtEnd(int ring,int slot){
            var line=Alone?null:LineOf(ring);
            return line!=null&&PathBend.Stretch(slot-1,line.Count)<0;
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
            var line=Alone?null:LineOf(ring);
            if(line!=null){DropJoint(ring,index,line);return;}
            if(nodes.Count<=3){Status="Нужно минимум 3 точки";return;}
            SelectContour(ring);
            shapes[ring].style.DropPoint(nodes,index);
            nodes.RemoveAt(index);
            shapes[ring].style.Ensure(nodes.Count);style=shapes[ring].style.Copy();
            shapes[ring].axis.Clear();
            ClearBranch();dirty=true;
        }
        void DropJoint(int ring,int index,List<Vector2> line){
            if(line.Count<3){Status="У дорожки должны остаться две точки";return;}
            SelectContour(ring);
            var part=shapes[ring];
            var made=PathBend.Drop(line,part.points,part.pathWidth,part.style,index,OtherRings(part),out var outline);
            if(made==null)return;
            Lay(part,made,outline);style=part.style.Copy();
            ClearBranch();
        }
        // The same list stays: the panel and the overlay hold on to it.
        void Lay(Part part,List<Vector2> line,List<Vector2> outline){
            part.axis=line;part.points.Clear();part.points.AddRange(outline);dirty=true;
        }
        List<List<Vector2>> OtherRings(Part part){var rings=PathRings();rings.Remove(part.points);return rings;}
        bool InsertPoint(int ring,ref int slot,Vector2 point){
            if(ring<0||ring>=shapes.Count||slot<=0)return false;
            var nodes=shapes[ring].points;
            if(nodes.Count>=PointLimit){Status="Максимум "+PointLimit+" точек";return false;}
            var line=Alone?null:LineOf(ring);
            if(line!=null){
                if(nodes.Count+2>PointLimit){Status="Максимум "+PointLimit+" точек";return false;}
                var made=PathBend.Add(line,nodes,shapes[ring].style,slot,point,out var outline,out slot);
                if(made==null)return false;
                Lay(shapes[ring],made,outline);
                if(ring==activeContour)style=shapes[ring].style.Copy();
                InsertionMark=null;return true;
            }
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
            if(holdLine!=null){DragJoint(shapes[holdRing],new Vector2(hit.x,hit.z));return;}
            var q=MoveNode(holdIndex,new Vector2(hit.x,hit.z),nodes);
            if((nodes[holdIndex]-q).sqrMagnitude<=.0001f)return;
            nodes[holdIndex]=q;shapes[holdRing].axis.Clear();dirty=true;
            drag=holdIndex;dragRing=holdRing;
        }
        // Always from the walkway as it was taken, so a hand that rests changes nothing.
        void DragJoint(Part part,Vector2 cursor){
            int n=holdLine.Count,k=PathBend.Joint(holdIndex,n);
            var near=PathBend.Around(holdLine,k,out var at);
            var q=MoveNode(2,PathBend.Under(holdLine,holdOutline,part.pathWidth,holdIndex,cursor),near,part.points);
            // The guides run along the side that is held.
            int Side(int i)=>i<0?-1:holdIndex<n?at[i]:2*n-1-at[i];
            diagA=Side(diagA);diagB=Side(diagB);along=across=-1;
            drag=holdIndex;dragRing=holdRing;
            if(part.axis.Count==n&&(part.axis[k]-q).sqrMagnitude<=.0001f)return;
            if(PathBend.Move(holdLine,holdOutline,part.pathWidth,k,q,OtherRings(part),out var line,out var outline))Lay(part,line,outline);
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

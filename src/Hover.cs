using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The mouse over the contours and entrances of the pier being drawn or changed: what it would choose, and the choice itself.
    public partial class PierTool
    {
        // The contour under the cursor, and its entrance when the cursor is on one.
        internal int hoverRing=-1,hoverDoor=-1;
        void ClearHover(){hoverRing=hoverDoor=-1;}
        void Hover(Vector2 pos,bool blocked){
            if(blocked||!Cam||Dragging||Count!=0||pathAxis.Count!=0||Step==ContourStep.Draw)return;
            var door=DoorUnder(pos);
            if(door!=null){hoverRing=door.part;hoverDoor=door.entry;}
            else hoverRing=ContourUnder(pos);
        }
        Aim DoorUnder(Vector2 pos){
            var cam=Cam;if(!cam)return null;
            var aim=DoorFace.Under(previewAims,activeContour,RingHeight,p=>{var q=cam.WorldToScreenPoint(p);return q.z>0?(Vector2)q:(Vector2?)null;},pos);
            // The last preview may know an entrance that is gone by now.
            return aim!=null&&aim.part<shapes.Count&&aim.entry<RingDoors(aim.part)?aim:null;
        }
        int RingDoors(int ring)=>(ring==activeContour?style:shapes[ring].style).entries?.Count??0;
        // An entrance or a contour, whichever is under the cursor. An entrance brings its contour with it.
        bool PickUnder(Vector2 pos){
            if(!Cam||shapes.Count==0||Count!=0||pathAxis.Count!=0)return false;
            var door=DoorUnder(pos);
            if(door==null){
                if(!PickContour(pos))return false;
                doorPick.Clear();return true;
            }
            if(door.part!=activeContour)ChooseContour(door.part);
            if(doorPick.Many)doorPick.Click(door.entry);else doorPick.Only(door.entry);
            return true;
        }
        // The entrance as the last preview has it.
        internal void DrawDoor(PierLines lines,int ring,int door,Color color,float weight){
            var aim=previewAims?.Find(a=>a.part==ring&&a.entry==door);
            if(aim==null||aim.width<=0||ring>=ShapeCount)return;
            var way=DoorFace.Way(aim.flight);
            if(way!=null)lines.Ring(way,color,weight);
            else lines.Ring(DoorFace.Gate(aim,RingHeight(ring)),color,weight);
        }
    }
}

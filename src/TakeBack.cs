using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Carries out what RightClicks.Of has decided.
    public partial class PierTool
    {
        void TakeBack(Vector2 pos){
            int corner=-1,ring=-1,door=-1;
            bool drawing=Count>0||Step==ContourStep.Draw;
            if(Cam&&selected==null&&!pathMode){
                if(placing)AimEdge(pos);
                if(placing&&hoverEntry>=0)door=hoverEntry;
                else if(DoorUnder(pos) is Aim aim&&DoorChosen(aim.part,aim.entry))door=aim.entry;
                if(Step==ContourStep.Points)corner=PointUnder(pos,out ring,out _,out _);
            }
            switch(RightClicks.Of(selected!=null,holdRing>=0||slideDoor>=0,pathMode,placing,drawing,corner>=0,door>=0,doorPick.Count>0,activeContour>=0&&activeContour<shapes.Count)){
                case RightClick.Card:StartNew();break;
                case RightClick.Held:if(slideDoor>=0)SlideBack();else HoldBack();break;
                case RightClick.Path:UndoPath();break;
                case RightClick.Drawing:
                    if(Count>0||adding&&shapes.Count>0)Undo();else StopPoints();
                    break;
                case RightClick.Corner:RemovePoint(ring,corner);break;
                case RightClick.Door:RemoveDoor(door);break;
                case RightClick.Doors:doorPick.Clear();break;
                case RightClick.Placing:SetPlacement(false);break;
                case RightClick.Contour:LeaveContour();break;
            }
        }
        // The very first contour has nothing to go back to, so the points themselves are switched off.
        void StopPoints(){
            if(Editing)EditNodes=false;else DrawingEnabled=false;
            shown=closing=false;last=null;dirty=true;
        }
        // No contour is chosen. The settings in the panel are then those of the next one.
        void LeaveContour(){
            RememberActive();
            ClearHold();ClearBranch();drag=dragRing=-1;InsertionMark=null;
            doorPick.Clear();activeContour=-1;dirty=true;Status=EditHint;
        }
        void RemoveDoor(int door){
            // The panel may have changed the entrance since the contour last got its settings.
            RememberActive();
            var nodes=EdgeHost(out var host,out var look);
            if(door>=look.entries.Count)return;
            DropDoor(look,door,nodes.Count);hoverEntry=-1;
            if(host!=null)style=look.Copy();
            dirty=true;nextGateCheck=0;
            if(placing)Status=look.openEntry?PlaceHint:"Укажите вход на краю пирса";
        }
        void HoldBack(){
            if(holdRing<shapes.Count&&holdPoints!=null){
                var part=shapes[holdRing];
                part.axis=new List<Vector2>(holdAxis);part.points.Clear();part.points.AddRange(holdPoints);
            }
            ClearHold();drag=dragRing=-1;dirty=true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace PierBuilder
{
    // The settings of every single entrance. The tool panel says what the next one will be like, the first column
    // of the panel changes those that already stand.
    public partial class PierTool
    {
        [Serializable] class DoorMark { public string kind,note;public float rise,width,length;public int way,angle;public bool on,missed,railable,railed,movable,shifted;public int shift; }
        // The entrances of the chosen contour whose settings are open.
        readonly DoorPick doorPick=new DoorPick();
        // The contour the entrances belong to. A drawn one counts only while entrances are being placed.
        List<Vector2> DoorRing()=>activeContour>=0&&activeContour<shapes.Count?shapes[activeContour].points:
            placing&&Count>=3?draft.points:null;
        DoorMark[] Doors(){
            var nodes=selected==null?DoorRing():null;
            if(nodes==null)return null;
            style.Ensure(nodes.Count);
            doorPick.Trim(style.entries.Count);
            var ring=style.Border(nodes);int part=Mathf.Min(activeContour,shapes.Count);
            var marks=new DoorMark[style.entries.Count];
            for(int i=0;i<marks.Length;i++){
                var entry=style.entries[i];int index=i;
                var aim=previewAims?.Find(a=>a.part==part&&a.entry==index);
                float length=(ring[(entry.edge+1)%ring.Count]-ring[entry.edge]).magnitude;
                marks[i]=new DoorMark{kind=Stairs.Kind(aim),note=style.Overlaps(i,length)?"Входы пересекаются":ExitNote(style,entry,aim),
                    rise=aim==null?0:aim.ladder?.drop??Math.Abs(aim.delta),width=style.DoorWidth(entry),length=Ladder.Length(entry),angle=aim?.flight!=null&&aim.flight.truss?0:Incline.Of(entry),way=(int)style.DoorWay(entry),on=doorPick.Has(i),missed=NoLadder(style,entry,aim)!=null,
                    railable=aim!=null&&aim.railable,railed=aim!=null&&aim.railed,
                    movable=aim!=null&&aim.movable,shifted=entry.shift>=1,shift=aim==null?0:Mathf.RoundToInt(aim.shift*100)};
            }
            return marks;
        }
        // What the exit gets, when it is not what the player expects.
        static string ExitNote(Style look,Opening entry,Aim aim){
            if(aim?.ladder!=null)return aim.ladder.Note();
            // About the ladder first: it was asked for, the rest is only what came instead.
            string missing=NoLadder(look,entry,aim);
            if(missing!=null)return missing;
            if(aim?.reason!=null)return aim.reason;
            string kind=Stairs.Kind(aim);
            if(aim!=null&&aim.displaced)return "На выбранном месте тесно, переход сдвинут";
            if(look.DoorWay(entry)==Way.Ramp&&Incline.Steeper(entry,aim?.flight) is int steep&&steep>0)return Hints.Steep+steep+"°";
            return look.DoorWay(entry)==Way.Ramp&&kind=="stairs"?"Пандус не помещается":null;
        }
        static string NoLadder(Style look,Opening entry,Aim aim)=>
            aim==null||look.DoorWay(entry)!=Way.Ladder||aim.ladder!=null||Stairs.Kind(aim)=="flat"?null:Ladder.Missing(aim);
        // A setting for the entrances to come. Those that stand keep what they have.
        void NextDoors(Action<Style> set){
            RememberActive();
            foreach(var part in shapes){part.style.Settle();set(part.style);}
            if(DoorRing()!=null||Count>=3)style.Settle();
            set(style);
        }
        // Commands of the panel name the entrance, so one that comes late cannot change another.
        bool DoorCommand(string[] parts){
            if(parts[0]=="doorsMany"){doorPick.Switch();return true;}
            if(parts[0]=="addDoor"){
                if(!placing&&!LeavePath())return true;
                SetPlacement(!placing);return true;
            }
            if(parts[0]!="door"&&parts[0]!="doorWay"&&parts[0]!="doorWidth"&&parts[0]!="doorLadder"&&parts[0]!="doorAngle"&&parts[0]!="doorRail"&&parts[0]!="doorShift"&&parts[0]!="removeDoor")return false;
            var nodes=DoorRing();
            if(nodes==null||parts.Length<2||!int.TryParse(parts[1],out int index))return true;
            style.Ensure(nodes.Count);
            if(index<0||index>=style.entries.Count)return true;
            float value=0;
            if(parts.Length>2&&(!float.TryParse(parts[2],NumberStyles.Float,CultureInfo.InvariantCulture,out value)||float.IsNaN(value)||float.IsInfinity(value)))return true;
            switch(parts[0]){
                case "door":doorPick.Click(index);return true;
                case "doorWay":style.Settle();foreach(int i in doorPick.Targets(index))style.entries[i].way=Mathf.Clamp(Mathf.RoundToInt(value),0,3)+1;break;
                case "doorWidth":style.Settle();foreach(int i in doorPick.Targets(index))style.entries[i].width=Style.FitDoor(value);break;
                case "doorLadder":foreach(int i in doorPick.Targets(index))style.entries[i].ladder=Ladder.Fit(value);break;
                case "doorAngle":AngleDoors(doorPick.Targets(index),Incline.Fit(value));break;
                case "doorRail":RailDoors(doorPick.Targets(index),value>0?1:2);break;
                case "doorShift":foreach(int i in doorPick.Targets(index))ShiftDoor(i,value<0?0:1+Mathf.Clamp01(value/100));break;
                case "removeDoor":DropDoor(style,index,nodes.Count);break;
            }
            RememberActive();dirty=true;nextGateCheck=0;
            return true;
        }
        // An entrance of another contour may lead to the same flight, so it is told as well and the last word counts.
        void RailDoors(List<int> doors,int rail){
            foreach(int i in doors){style.entries[i].rail=rail;Across(i,other=>other.rail=rail);}
        }
        void AngleDoors(List<int> doors,int angle){
            foreach(int i in doors){style.entries[i].angle=angle;Across(i,other=>other.angle=angle);}
        }
        // The share on this contour is the rest of the share on the other one.
        void ShiftDoor(int i,float shift){
            style.entries[i].shift=shift;Across(i,other=>other.shift=shift<1?0:3-shift);
        }
        // Entrances of other contours that share the flight of this one.
        void Across(int door,Action<Opening> set){
            int own=Mathf.Min(activeContour,shapes.Count);
            var flight=previewAims?.Find(a=>a.part==own&&a.entry==door)?.flight;
            if(flight!=null)foreach(var aim in previewAims)
                if(aim.flight==flight&&aim.part!=own&&aim.part<shapes.Count&&aim.entry<shapes[aim.part].style.entries.Count)set(shapes[aim.part].style.entries[aim.entry]);
        }
        void DropDoor(Style look,int index,int count){
            ClearSlide();look.entries.RemoveAt(index);look.Ensure(count);
            doorPick.Drop(index);
        }
        // Shows on the pier which entrances the open settings belong to.
        internal void DrawOpenDoors(PierLines lines,Color color){
            if(doorPick.Count==0||activeContour>=shapes.Count)return;
            for(int i=0;i<RingDoors(activeContour);i++)if(doorPick.Has(i))DrawDoor(lines,activeContour,i,color,2.4f);
        }
        internal bool DoorChosen(int ring,int door)=>ring==activeContour&&doorPick.Has(door);
        static readonly Color OpenDoor=new Color(.3f,.95f,.45f);
    }
}

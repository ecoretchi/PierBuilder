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
        [Serializable] class DoorMark { public string kind,note;public float rise,width;public int way;public bool on; }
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
                    rise=aim==null?0:aim.ladder?.drop??Math.Abs(aim.delta),width=style.DoorWidth(entry),way=(int)style.DoorWay(entry),on=doorPick.Has(i)};
            }
            return marks;
        }
        // What the exit gets, when it is not what the player expects.
        static string ExitNote(Style look,Opening entry,Aim aim){
            if(aim?.ladder!=null)return "Жители по ней не ходят";
            if(aim?.reason!=null)return aim.reason;
            string kind=Stairs.Kind(aim);
            if(look.DoorWay(entry)==Way.Ladder&&(kind=="stairs"||kind=="ramp"))
                return aim.kind==AimKind.Deck?"К контуру лестница не ставится":-aim.delta>Ladder.Most?"Лестница бывает до 2,5 м":"Лестница не помещается";
            return look.DoorWay(entry)==Way.Ramp&&kind=="stairs"?"Пандус не помещается":null;
        }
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
            if(parts[0]!="door"&&parts[0]!="doorWay"&&parts[0]!="doorWidth"&&parts[0]!="removeDoor")return false;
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
                case "removeDoor":DropDoor(style,index,nodes.Count);break;
            }
            RememberActive();dirty=true;nextGateCheck=0;
            return true;
        }
        void DropDoor(Style look,int index,int count){
            look.entries.RemoveAt(index);look.Ensure(count);
            doorPick.Drop(index);
        }
        // Shows on the pier which entrances the open settings belong to.
        internal void DrawOpenDoor(PierLines lines){
            var nodes=DoorRing();
            if(nodes==null||doorPick.Count==0||style.entries==null)return;
            var ring=style.Border(nodes);
            for(int i=0;i<style.entries.Count;i++){
            var entry=style.entries[i];
            if(!doorPick.Has(i)||entry.edge<0||entry.edge>=ring.Count)continue;
            var a=ring[entry.edge];var span=ring[(entry.edge+1)%ring.Count]-a;float width=style.DoorWidth(entry);
            var center=a+span.normalized*Style.Center(span.magnitude,entry.t,width);
            var half=span.normalized*Mathf.Min(span.magnitude,width)*.5f;
            lines.Gate(center-half,center+half,draftHeight,OpenDoor);
            }
        }
        static readonly Color OpenDoor=new Color(.3f,.95f,.45f);
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace PierBuilder
{
    public partial class PierTool
    {
        bool placing;
        int candidate=-1,hoverEntry=-1;
        float fraction;
        internal bool Placing=>placing;
        void ResetEntrance(){
            style.entries=new System.Collections.Generic.List<Opening>{new Opening()};
            style.entryEdge=0;style.entryT=.5f;style.openEntry=true;style.through=false;
        }
        void SetPlacement(bool value){
            if(value&&shapes.Count==0&&Count<3){Status="Сначала поставьте три точки";return;}
            placing=value;candidate=-1;hoverEntry=-1;shown=false;dirty=true;drag=-1;InsertionMark=null;last=null;
            if(value){if(Count==0&&activeContour<0)SelectContour(0);if(Count==0){adding=false;DropKind();}DrawingEnabled=false;EditNodes=false;pathMode=false;}
            Status=value?PlaceHint:"";exitNote=null;
        }
        const string PlaceHint=Hints.Place;
        string exitNote;
        // What the exit under the pointer gets, when it is not what the player expects.
        void NoteExit(Style look){
            string note=null;int part=shapes.Count>0?Mathf.Clamp(activeContour,0,shapes.Count-1):0;
            if(hoverEntry>=0){
                var aim=previewAims?.Find(a=>a.part==part&&a.entry==hoverEntry);
                note=ExitNote(look,look.entries[hoverEntry],aim);
                if(aim?.ladder!=null)note=Hints.Ladder+char.ToLower(note[0])+note.Substring(1);
                else if(note!=null)note=aim.reason!=null?Hints.NoWay+char.ToLower(note[0])+note.Substring(1):note.StartsWith(Hints.Steep,System.StringComparison.Ordinal)?note:note+(Stairs.Kind(aim)=="ramp"?", будет пандус":", будут ступени");
            }
            if(note==exitNote)return;
            exitNote=note;Status=note??PlaceHint;
        }
        // The contour whose entrances are placed. host is null while the very first one is not closed yet.
        List<Vector2> EdgeHost(out Part host,out Style look){
            host=shapes.Count>0?shapes[Mathf.Clamp(activeContour,0,shapes.Count-1)]:null;
            look=host!=null?host.style:style;
            return host!=null?host.points:draft.points;
        }
        // The edge under the cursor and the entrance on it.
        void AimEdge(Vector2 pos){
            candidate=-1;hoverEntry=-1;
            var nodes=EdgeHost(out var host,out var look);
            if(nodes.Count<3)return;
            look.Ensure(nodes.Count);
            var ring=look.Border(nodes);
            float best=18*18,deck=host!=null?draft.Level(host):draftHeight;
            for(int i=0;i<nodes.Count;i++){
                var a=ring[i];var b=ring[(i+1)%nodes.Count];
                var p=Cam.WorldToScreenPoint(new Vector3(a.x,deck,a.y));
                var q=Cam.WorldToScreenPoint(new Vector3(b.x,deck,b.y));
                Vector2 delta=q-p;
                if(p.z<=0||q.z<=0||delta.sqrMagnitude<1)continue;
                float t=Mathf.Clamp01(Vector2.Dot(pos-(Vector2)p,delta)/delta.sqrMagnitude);
                float d=((Vector2)p+delta*t-pos).sqrMagnitude;
                if(d>=best)continue;
                best=d;candidate=i;
                fraction=Cam.orthographic?t:t*p.z/((1-t)*q.z+t*p.z);
            }
            if(candidate>=0){
                float length=(ring[(candidate+1)%nodes.Count]-ring[candidate]).magnitude;
                hoverEntry=look.Hit(candidate,fraction,length);
            }
        }
        void EntranceInput(Mouse mouse,Vector2 pos,bool blocked){
            var nodes=EdgeHost(out var host,out var look);
            if(nodes.Count<3){SetPlacement(false);return;}
            candidate=hoverEntry=-1;
            if(!blocked)AimEdge(pos);
            if(candidate>=0&&mouse.leftButton.wasPressedThisFrame){
                if(hoverEntry>=0)TakeDoor(hoverEntry,pos);
                else{
                    look.entries.Add(look.NewDoor(candidate,fraction));look.Ensure(nodes.Count);
                    if(host!=null)style=look.Copy();
                    doorPick.Only(look.entries.Count-1);TakeDoor(look.entries.Count-1,pos,true);
                    dirty=true;nextGateCheck=0;Status=PlaceHint;
                }
            }
            // Away from the edge a click goes to the stairs of any contour.
            else if(candidate<0&&!blocked&&DoorUnder(pos) is Aim door){
                hoverRing=door.part;hoverDoor=door.entry;
                if(mouse.leftButton.wasPressedThisFrame){PickUnder(pos);return;}
            }
            if(!dirty||!PreviewDue){NoteExit(look);return;}
            DrawPreview();
            if(Editing)store.Visible(editing,false);
            dirty=false;
        }
        internal void DrawEntrance(PierLines lines){
            var host=shapes.Count>0?shapes[Mathf.Clamp(activeContour,0,shapes.Count-1)]:null;
            var nodes=host!=null?host.points:draft.points;
            var look=host!=null?host.style:style;
            if(nodes.Count<3)return;
            look.Ensure(nodes.Count);
            var ring=look.Border(nodes);
            float deck=host!=null?draft.Level(host):draftHeight;
            lines.Border(ring,deck,new Color(.12f,.92f,1,.5f));
            void Mark(int edge,float t,float width,Color color){
                if(edge<0||edge>=nodes.Count)return;
                var a=ring[edge];var span=ring[(edge+1)%nodes.Count]-a;
                var center=a+span.normalized*Style.Center(span.magnitude,t,width);
                var half=span.normalized*Mathf.Min(span.magnitude,width)*.5f;
                lines.Gate(center-half,center+half,deck,color);
            }
            for(int i=0;i<look.entries.Count;i++){
                var entry=look.entries[i];
                float length=(ring[(entry.edge+1)%nodes.Count]-ring[entry.edge]).magnitude;
                bool clash=look.Overlaps(i,length);
                var color=clash?new Color(1,.28f,.19f):hoverEntry==i?new Color(1,.55f,.2f):doorPick.Has(i)?OpenDoor:new Color(1,.76f,.18f);
                Mark(entry.edge,entry.t,look.DoorWidth(entry),color);
            }
            if(candidate>=0&&hoverEntry<0){
                float length=(ring[(candidate+1)%nodes.Count]-ring[candidate]).magnitude;
                var color=look.OverlapsNew(candidate,fraction,length)?new Color(1,.28f,.19f):new Color(.18f,.91f,1);
                Mark(candidate,fraction,look.entryWidth,color);
            }
        }
    }
}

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
            if(value){DrawingEnabled=false;EditNodes=false;pathMode=false;}
            Status=value?PlaceHint:"";exitNote=null;
        }
        const string PlaceHint="ЛКМ на краю — добавить вход. Повторный клик по входу — убрать его.";
        string exitNote;
        // What the exit under the pointer gets, when it is not what the player expects.
        void NoteExit(Style look){
            string note=null;int part=shapes.Count>0?Mathf.Clamp(activeContour,0,shapes.Count-1):0;
            var aim=hoverEntry<0?null:previewAims?.Find(a=>a.part==part&&a.entry==hoverEntry);
            if(aim?.reason!=null)note="Перехода не будет: "+char.ToLower(aim.reason[0])+aim.reason.Substring(1);
            else if(look.Climb==Way.Ramp&&(aim?.flight?.kind==FlightKind.Stairs||aim?.flight?.kind==FlightKind.SmallSteps))note="Пандус здесь не помещается, будут ступени";
            if(note==exitNote)return;
            exitNote=note;Status=note??PlaceHint;
        }
        void EntranceInput(Mouse mouse,Vector2 pos,bool blocked){
            candidate=-1;hoverEntry=-1;
            var host=shapes.Count>0?shapes[Mathf.Clamp(activeContour,0,shapes.Count-1)]:null;
            var nodes=host!=null?host.points:draft.points;
            var look=host!=null?host.style:style;
            if(nodes.Count<3){SetPlacement(false);return;}
            look.Ensure(nodes.Count);
            var ring=look.Border(nodes);
            float best=18*18;
            if(!blocked)for(int i=0;i<nodes.Count;i++){
                var a=ring[i];var b=ring[(i+1)%nodes.Count];
                var p=Cam.WorldToScreenPoint(new Vector3(a.x,draft.height+look.level,a.y));
                var q=Cam.WorldToScreenPoint(new Vector3(b.x,draft.height+look.level,b.y));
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
            if(candidate>=0&&mouse.leftButton.wasPressedThisFrame){
                if(hoverEntry>=0){
                    look.entries.RemoveAt(hoverEntry);look.Ensure(nodes.Count);
                    if(host!=null)style=look.Copy();
                    dirty=true;nextGateCheck=0;Status=look.openEntry?"Вход убран. ЛКМ — добавить, повторный клик — убрать.":"Укажите вход на краю пирса";
                }else{
                    look.entries.Add(new Opening{edge=candidate,t=fraction});look.Ensure(nodes.Count);
                    if(host!=null)style=look.Copy();
                    dirty=true;nextGateCheck=0;Status="Вход добавлен. ЛКМ на краю — ещё вход, повторный клик — убрать.";
                }
            }
            if(!dirty){NoteExit(look);return;}
            if(preview==null)preview=new Structure(mats);
            DrawPreview(null,draft.height);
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
            lines.Border(ring,draft.height+look.level,new Color(.69f,.86f,1,.95f));
            void Mark(int edge,float t,Color color){
                if(edge<0||edge>=nodes.Count)return;
                var a=ring[edge];var span=ring[(edge+1)%nodes.Count]-a;
                var center=a+span.normalized*look.Center(span.magnitude,t);
                var half=span.normalized*Mathf.Min(span.magnitude,look.entryWidth)*.5f;
                lines.Gate(center-half,center+half,draft.height+look.level,color);
            }
            for(int i=0;i<look.entries.Count;i++){
                var entry=look.entries[i];
                float length=(ring[(entry.edge+1)%nodes.Count]-ring[entry.edge]).magnitude;
                bool clash=look.Overlaps(i,length);
                var color=clash?new Color(1,.28f,.19f):hoverEntry==i?new Color(1,.55f,.2f):new Color(1,.76f,.18f);
                Mark(entry.edge,entry.t,color);
            }
            if(candidate>=0&&hoverEntry<0){
                float length=(ring[(candidate+1)%nodes.Count]-ring[candidate]).magnitude;
                var color=look.OverlapsNew(candidate,fraction,length)?new Color(1,.28f,.19f):new Color(.18f,.91f,1);
                Mark(candidate,fraction,color);
            }
        }
    }
}

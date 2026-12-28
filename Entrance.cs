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
            if(value&&Count<3){Status="Сначала поставьте три точки";return;}
            placing=value;candidate=-1;hoverEntry=-1;shown=false;dirty=true;drag=-1;InsertionMark=null;last=null;
            if(value){DrawingEnabled=false;EditNodes=false;}
            Status=value?"ЛКМ на краю — добавить вход. Повторный клик по входу — убрать его.":"";
        }
        void EntranceInput(Mouse mouse,Vector2 pos,bool blocked){
            candidate=-1;hoverEntry=-1;
            if(Count<3){SetPlacement(false);return;}
            style.Ensure(Count);
            var ring=style.Border(draft.points);
            float best=18*18;
            if(!blocked)for(int i=0;i<Count;i++){
                var a=ring[i];var b=ring[(i+1)%Count];
                var p=Cam.WorldToScreenPoint(new Vector3(a.x,draft.height,a.y));
                var q=Cam.WorldToScreenPoint(new Vector3(b.x,draft.height,b.y));
                Vector2 delta=q-p;
                if(p.z<=0||q.z<=0||delta.sqrMagnitude<1)continue;
                float t=Mathf.Clamp01(Vector2.Dot(pos-(Vector2)p,delta)/delta.sqrMagnitude);
                float d=((Vector2)p+delta*t-pos).sqrMagnitude;
                if(d>=best)continue;
                best=d;candidate=i;
                fraction=Cam.orthographic?t:t*p.z/((1-t)*q.z+t*p.z);
            }
            if(candidate>=0){
                float length=(ring[(candidate+1)%Count]-ring[candidate]).magnitude;
                hoverEntry=style.Hit(candidate,fraction,length);
            }
            if(candidate>=0&&mouse.leftButton.wasPressedThisFrame){
                if(hoverEntry>=0){
                    style.entries.RemoveAt(hoverEntry);style.Ensure(Count);
                    dirty=true;nextGateCheck=0;Status=style.openEntry?"Вход убран. ЛКМ — добавить, повторный клик — убрать.":"Укажите вход на краю пирса";
                }else{
                    style.entries.Add(new Opening{edge=candidate,t=fraction});style.Ensure(Count);
                    dirty=true;nextGateCheck=0;Status="Вход добавлен. ЛКМ на краю — ещё вход, повторный клик — убрать.";
                }
            }
            if(!dirty)return;
            if(preview==null)preview=new Structure(mats);
            Draw(preview,draft.points,draft.height);
            if(Editing)store.Visible(editing,false);
            dirty=false;
        }
        internal void DrawEntrance(PierLines lines){
            if(Count<3)return;
            style.Ensure(Count);
            var ring=style.Border(draft.points);
            lines.Border(ring,draft.height,new Color(.69f,.86f,1,.95f));
            void Mark(int edge,float t,Color color){
                if(edge<0||edge>=Count)return;
                var a=ring[edge];var span=ring[(edge+1)%Count]-a;
                var center=a+span.normalized*style.Center(span.magnitude,t);
                var half=span.normalized*Mathf.Min(span.magnitude,style.entryWidth)*.5f;
                lines.Gate(center-half,center+half,draft.height,color);
            }
            for(int i=0;i<style.entries.Count;i++){
                var entry=style.entries[i];
                float length=(ring[(entry.edge+1)%Count]-ring[entry.edge]).magnitude;
                bool clash=style.Overlaps(i,length);
                var color=clash?new Color(1,.28f,.19f):hoverEntry==i?new Color(1,.55f,.2f):new Color(1,.76f,.18f);
                Mark(entry.edge,entry.t,color);
            }
            if(candidate>=0&&hoverEntry<0){
                float length=(ring[(candidate+1)%Count]-ring[candidate]).magnitude;
                var color=style.OverlapsNew(candidate,fraction,length)?new Color(1,.28f,.19f):new Color(.18f,.91f,1);
                Mark(candidate,fraction,color);
            }
        }
    }
}

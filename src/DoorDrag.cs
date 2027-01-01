using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PierBuilder
{
    public partial class PierTool
    {
        // The entrance held with the left button. It goes along its own edge and nowhere else.
        int slideDoor=-1;
        // Metres along the edge from the cursor to the middle of the entrance, so it does not jump when taken.
        float slideGrab,slideFrom,slideSince;
        Vector2 slidePress;
        // With the tick for several a click on a chosen entrance lets it go, but only when it has not been moved.
        bool slideMoved,slideDrop;
        void ClearSlide(){slideDoor=-1;slideMoved=slideDrop=false;}
        // Chooses the entrance and holds it. The choice is made at once, the move begins with the hand.
        void TakeDoor(int door,Vector2 pos,bool fresh=false){
            bool drop=!fresh&&doorPick.Many&&doorPick.Has(door);
            if(!drop&&!fresh){if(doorPick.Many)doorPick.Click(door);else doorPick.Only(door);}
            ClearSlide();
            // With a contour begun beside ready ones the entrances in hand are not those of the drawn one.
            if(Count>0&&shapes.Count>0||!AlongEdge(door,pos,out float at,out float length)){if(drop)doorPick.Click(door);return;}
            var entry=style.entries[door];
            slideDoor=door;slideDrop=drop;slideFrom=entry.t;slidePress=pos;slideSince=UnityEngine.Time.unscaledTime;
            slideGrab=Style.Center(length,entry.t,style.DoorWidth(entry))-at;
        }
        bool AlongEdge(int door,Vector2 pos,out float at,out float length){
            at=length=0;
            var nodes=DoorRing();
            if(nodes==null||!Cam)return false;
            style.Ensure(nodes.Count);
            if(door<0||door>=style.entries.Count)return false;
            var ring=style.Border(nodes);int edge=style.entries[door].edge;
            var span=ring[(edge+1)%ring.Count]-ring[edge];length=span.magnitude;
            var ray=Cam.ScreenPointToRay(pos);
            if(length<.01f||!new Plane(Vector3.up,-RingHeight(activeContour)).Raycast(ray,out float far))return false;
            at=Vector2.Dot(ray.GetPoint(far).xz()-ring[edge],span/length);
            return true;
        }
        // True while the entrance is held, then nothing else listens to the mouse.
        bool SlideInput(Mouse mouse,Vector2 pos){
            if(slideDoor<0)return false;
            if(!mouse.leftButton.isPressed||slideDoor>=style.entries.Count){
                if(slideMoved){dirty=true;nextGateCheck=0;}
                else if(slideDrop)doorPick.Click(slideDoor);
                ClearSlide();return false;
            }
            shown=false;candidate=-1;hoverEntry=slideDoor;InsertionMark=null;ClearBranch();
            if(UnityEngine.Time.unscaledTime-slideSince<ShakeTime)slidePress=pos;
            else if((pos-slidePress).sqrMagnitude>=9)slideMoved=true;
            if(slideMoved&&AlongEdge(slideDoor,pos,out float at,out float length)){
                var entry=style.entries[slideDoor];
                float t=DoorSlide.At(style,slideDoor,length,at+slideGrab)/length;
                if(Math.Abs(t-entry.t)*length>.005f){entry.t=t;style.Ensure();RememberActive();dirty=true;}
            }
            if(dirty&&PreviewDue){
                DrawPreview();
                if(editing!=null)store.Visible(editing,false);
                dirty=false;
            }
            return true;
        }
        void SlideBack(){
            if(slideDoor<style.entries.Count){style.entries[slideDoor].t=slideFrom;style.Ensure();RememberActive();}
            ClearSlide();dirty=true;nextGateCheck=0;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace PierBuilder
{
    // A click on a place on the water closes it for boats, the next click opens it again.
    public partial class PierTool
    {
        // The key of the place under the cursor, null when a click would mean something else.
        internal string overBerth;
        string berthHint;
        // True when the click was for a place.
        bool BerthInput(Mouse mouse,Vector2 pos,bool blocked){
            var berth=blocked?null:BerthUnder(pos);
            overBerth=berth?.key;
            if(berth==null){
                if(berthHint!=null&&Status==berthHint)Status=EditHint;
                berthHint=null;return false;
            }
            Status=berthHint=berth.barred?"Клик вернёт это место судам":"Клик закроет это место: судно здесь не встанет";
            if(!mouse.leftButton.wasPressedThisFrame||!marina.Toggle(berth))return false;
            dirty=true;return true;
        }
        Berth BerthUnder(Vector2 pos){
            // While a contour is drawn or a point is on its way, clicks belong to them.
            if(marina==null||!Cam||holdRing>=0||Count>0||Step==ContourStep.Draw)return null;
            var ray=Cam.ScreenPointToRay(pos);
            var berth=marina.Under(height=>{
                if(!new Plane(Vector3.up,-height).Raycast(ray,out float far))return null;
                var p=ray.GetPoint(far);return new Vector2(p.x,p.z);
            });
            // The deck covers the water behind it, and a point or an edge is easier to miss than a place.
            if(berth==null||ContourUnder(pos)>=0)return null;
            if(PointsOn){PointUnder(pos,out int ring,out _,out _);if(ring>=0)return null;}
            return berth;
        }
    }
}

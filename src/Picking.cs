using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class Picking
    {
        internal static bool Contains(List<Vector2> polygon,Vector2 point){
            bool inside=false;
            for(int i=0,j=polygon.Count-1;i<polygon.Count;j=i++){
                var a=polygon[i];var b=polygon[j];
                if((a.y>point.y)!=(b.y>point.y) &&
                   point.x<a.x+(point.y-a.y)*(b.x-a.x)/(b.y-a.y))inside=!inside;
            }
            return inside;
        }

        internal static Pier Nearest(IEnumerable<Pier> objects,Vector3 origin,Vector3 direction){
            return Hit(objects,origin,direction,out var pier,out _,out _)?pier:null;
        }

        // Something the ray meets before the deck, or that lies on it. What is under the deck does not count.
        internal static bool Before(Vector3 origin,Vector3 met,float deck)=>Vector3.Distance(origin,met)<deck+.1f;

        internal static bool Hit(IEnumerable<Pier> objects,Vector3 origin,Vector3 direction,out Pier pier,out Vector3 point,out float distance){
            pier=null;point=default;distance=float.MaxValue;
            if(System.Math.Abs(direction.y)<.00001f)return false;
            foreach(var item in objects){
                for(int i=0;i<item.Borders.Count;i++){
                    float t=(item.Plan.Level(i)-origin.y)/direction.y;
                    if(t<=0||t>distance)continue;
                    var hit=origin+direction*t;
                    if(!Contains(item.Borders[i],new Vector2(hit.x,hit.z)))continue;
                    pier=item;point=hit;distance=t;
                }
            }
            return pier!=null;
        }
    }
}

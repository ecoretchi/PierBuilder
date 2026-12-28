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
            if(System.Math.Abs(direction.y)<.00001f)return null;
            float distance=float.MaxValue;
            Pier hit=null;
            foreach(var pier in objects){
                float t=(pier.Plan.height-origin.y)/direction.y;
                if(t<=0||t>distance)continue;
                var point=origin+direction*t;
                if(!Contains(pier.Border,new Vector2(point.x,point.z)))continue;
                hit=pier;distance=t;
            }
            return hit;
        }
    }
}

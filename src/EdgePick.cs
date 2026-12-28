using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class EdgePick
    {
        internal const int Limit=256;
        // Return either a handle to drag or an insertion slot, never both.
        internal static int Find(List<Vector2> ring,Vector3[] screen,Vector2 mouse,bool perspective,
            out int slot,out Vector2 point){
            slot=-1;point=default;
            float best=16*16;
            int handle=-1;
            for(int i=0;i<ring.Count;i++){
                float d=((Vector2)screen[i]-mouse).sqrMagnitude;
                if(screen[i].z>0 && d<best){best=d;handle=i;}
            }
            if(handle>=0||ring.Count>=Limit)return handle;
            best=9*9;
            for(int i=0;i<ring.Count;i++){
                int j=(i+1)%ring.Count;
                var a=screen[i];var b=screen[j];
                if(a.z<=0||b.z<=0)continue;
                Vector2 edge=b-a;
                if(edge.sqrMagnitude<1)continue;
                float t=Vector2.Dot(mouse-(Vector2)a,edge)/edge.sqrMagnitude;
                if(t<=0||t>=1)continue;
                float distance=((Vector2)a+t*edge-mouse).sqrMagnitude;
                if(distance>=best)continue;
                // Perspective projection is nonlinear along a receding edge.
                if(perspective)t=t*a.z/((1-t)*b.z+t*a.z);
                var q=ring[i]+(ring[j]-ring[i])*t;
                if((q-ring[i]).sqrMagnitude<.09f||(q-ring[j]).sqrMagnitude<.09f)continue;
                best=distance;point=q;slot=i+1;
            }
            return -1;
        }
    }
}

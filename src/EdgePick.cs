using System;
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
        // The same over several rings. A corner wins over an edge, the nearest corner over the others,
        // and the ring named first over the rest when they share a border. No ring: nothing is there.
        internal static int Over(int count,Func<int,List<Vector2>> ringOf,Func<int,Vector2,Vector3> project,Vector3[] screen,
            int first,Vector2 mouse,bool perspective,out int ring,out int slot,out Vector2 point){
            ring=slot=-1;point=default;
            int handle=-1;float best=float.MaxValue;
            for(int k=-1;k<count;k++){
                int r=k<0?first:k;
                if(r<0||r>=count||(k>=0&&r==first))continue;
                var nodes=ringOf(r);
                if(nodes.Count>screen.Length)continue;
                for(int i=0;i<nodes.Count;i++)screen[i]=project(r,nodes[i]);
                int found=Find(nodes,screen,mouse,perspective,out int at,out var q);
                if(found>=0){
                    float d=((Vector2)screen[found]-mouse).sqrMagnitude;
                    if(d>=best)continue;
                    best=d;handle=found;ring=r;slot=-1;point=nodes[found];
                }else if(at>=0&&ring<0){ring=r;slot=at;point=q;}
            }
            return handle;
        }
    }
}

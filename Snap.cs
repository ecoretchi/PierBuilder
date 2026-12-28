using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class Snap
    {
        internal static Vector2 Align(List<Vector2> p,Vector2 q,out int along,out int across,int ignore=-1){
            along=across=-1;
            if(p.Count<2)return q;
            var u=(ignore==0||ignore==1?(p[(ignore+2)%p.Count]-p[(ignore+1)%p.Count]):p[1]-p[0]).normalized;var v=new Vector2(-u.y,u.x);
            float x=.55f,y=.55f;
            for(int i=0;i<p.Count;i++){
                if(i==ignore)continue;
                var delta=p[i]-q;
                float dx=Vector2.Dot(delta,u),dy=Vector2.Dot(delta,v);
                if(Math.Abs(dx)<Math.Abs(x)){x=dx;across=i;}
                if(Math.Abs(dy)<Math.Abs(y)){y=dy;along=i;}
            }
            return q+(across<0?Vector2.zero:u*x)+(along<0?Vector2.zero:v*y);
        }
        internal static Vector2 Resolve(List<Vector2> p,Vector2 cursor,bool right,bool grid,bool magnet,out bool close,int step=8)
        {
            int n=p.Count;
            close=false;
            if(n==0)return cursor;
            var start=p[n-1];
            bool Near(Vector2 q)=>n>=3 && (q-p[0]).sqrMagnitude<=(magnet?1.44f:.09f);
            if(Near(cursor)){close=true;return p[0];}
            var delta=cursor-start;
            float length=delta.magnitude;
            if(length<.001f)return start;
            var dir=delta/length;
            if(right && n>=2){
                var previous=(start-p[n-2]).normalized;
                if(Math.Abs(Vector2.Dot(previous,dir))>.985f)dir=previous*(Vector2.Dot(previous,dir)<0?-1:1);
                else if(Math.Abs(Vector2.Dot(previous,dir))<.174f){
                    var normal=new Vector2(-previous.y,previous.x);
                    dir=Vector2.Dot(normal,dir)<0?-normal:normal;
                    length=Vector2.Dot(delta,dir);
                }
            }
            if(grid)length=step*(float)Math.Round(length/step,MidpointRounding.AwayFromZero);
            var result=start+dir*length;
            if(Near(result)){close=true;return p[0];}
            return result;
        }
    }
}


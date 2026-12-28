using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal static class WalkPath
    {
        internal static List<Vector2> Outline(List<Vector2> axis,float width){
            if(axis==null||axis.Count<2||width<.5f)return null;
            var clean=new List<Vector2>();
            foreach(var q in axis)if(clean.Count==0||(q-clean[clean.Count-1]).sqrMagnitude>.01f)clean.Add(q);
            if(clean.Count<2)return null;
            float half=width*.5f;
            var left=new List<Vector2>();
            var right=new List<Vector2>();
            for(int i=0;i<clean.Count;i++){
                Vector2 dir;
                if(i==0)dir=(clean[1]-clean[0]).normalized;
                else if(i==clean.Count-1)dir=(clean[i]-clean[i-1]).normalized;
                else{
                    var a=(clean[i]-clean[i-1]).normalized;
                    var b=(clean[i+1]-clean[i]).normalized;
                    dir=(a+b).sqrMagnitude<.0001f?b:(a+b).normalized;
                }
                var n=new Vector2(-dir.y,dir.x);
                float scale=half;
                if(i>0&&i<clean.Count-1){
                    var prev=(clean[i]-clean[i-1]).normalized;
                    float turn=Mathf.Abs(Vector2.Dot(n,new Vector2(-prev.y,prev.x)));
                    scale=half/Mathf.Max(.35f,turn);
                }
                left.Add(clean[i]+n*scale);
                right.Add(clean[i]-n*scale);
            }
            var ring=new List<Vector2>(left);
            for(int i=right.Count-1;i>=0;i--)ring.Add(right[i]);
            return ring;
        }
    }
}

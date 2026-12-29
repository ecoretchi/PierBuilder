using System;
using UnityEngine;
namespace PierBuilder
{
    internal static class TimberFrame
    {
        internal static float Width(Style s)=>Math.Min(.34f,Math.Max(.14f,s.diameter*.76f));
        internal static float Depth(Style s)=>Math.Max(.19f,Width(s)*1.15f);
        // Heights refer to the upper edge at each vertical end cut.
        internal static void Span(Vector2 a,Vector2 b,float deck,Style s,Func<Vector2,float> ground,
            Action<Vector2,Vector2,float,float,float,float> beam){
            if(!s.posts)return;
            float length=(b-a).magnitude;
            if(length<1.19f)return;
            float da=ground(a),db=ground(b);
            float top=deck-s.thickness+.012f;
            if(Math.Max(da,db)>top+.55f)return;
            float width=Width(s);
            float depth=Depth(s);
            beam(a,b,top,top,width,depth);
            if(!s.braces)return;
            float timber=Math.Min(.22f,width*.76f);
            float cut=timber*1.414214f;
            float seat=top-depth+cut*.62f;
            void Brace(Vector2 foot,Vector2 toward,float floor){
                float run=Math.Min(Math.Min(length*.38f,s.braceHeight),seat-cut-floor-.08f);
                if(run<Math.Max(.42f,s.diameter*.75f))return;
                var end=foot+(toward-foot)*(run/length);
                if(ground(end)>seat-cut||ground((foot+end)*.5f)>seat-run*.5f-cut)return;
                beam(foot,end,seat-run,seat,timber,cut);
            }
            Brace(a,b,da);Brace(b,a,db);
        }
    }
}

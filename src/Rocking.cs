using System;
using UnityEngine;

namespace PierBuilder
{
    // A built pontoon rocks a little on the waves. It is only a look: areas, places and what is saved know nothing of it,
    // so it stays small enough for furniture and people that stand still.
    internal static class Rocking
    {
        internal const float Heave=.025f,Edge=.02f;
        // Metres from the middle to the edge up to which a pontoon rocks fully.
        const float Small=10;
        internal static float Share(float reach)=>Math.Max(.3f,Math.Min(1,Small/Math.Max(.1f,reach)));
        // up in metres, the tilts in radians around x and z. A tilt moves the edge by no more than Edge.
        internal static void At(Vector2 center,float reach,float time,out float up,out float x,out float z){
            float share=Share(reach),phase=(center.x*.13f+center.y*.17f)%6.2831853f,tilt=Edge*.6f*share/Math.Max(1,reach);
            float Wave(float period,float shift)=>(float)Math.Sin(time*6.2831853f/period+phase+shift);
            up=Heave*share*(.6f*Wave(4.3f,0)+.4f*Wave(2.9f,1.3f));
            x=tilt*Wave(5.1f,2.1f);z=tilt*Wave(3.7f,.7f);
        }
    }
}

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
        // Vanilla render waterline ignores the placement offset, with clearance from the bed.
        internal static float BoatWaterline(float water,float ground,float bottom)=>
            Math.Max(water,ground+Math.Max(0,-bottom*.75f));
        // Percentages span 0 to 150% of the original maximum, with 70% near the old full motion.
        internal static float BoatScale(int percent)=>Math.Max(0,Math.Min(100,percent))*.015f;
        // Percent, until the player moves the sliders in the game's options.
        internal const int UsualSpeed=70,UsualAmount=70;
        // Stationary boats use a slower, bounded visual motion, with independent speed and amplitude.
        internal static void BoatAt(float phase,float length,float seed,int speed,int amount,out float up,out float x,out float z){
            up=x=z=0;
            if(speed<=0||amount<=0)return;
            float scale=BoatScale(amount);
            float size=Math.Max(.65f,Math.Min(2.5f,(float)Math.Sqrt(Math.Max(1,length)/5f)));
            float Wave(float period,float shift)=>(float)Math.Sin(phase*6.2831853f/(period*size)+seed+shift);
            up=.10f*scale*(.7f*Wave(2.8f,0)+.3f*Wave(4.1f,1.3f));
            x=.045f*scale/size*Wave(3.2f,2.1f);z=.06f*scale/size*Wave(2.4f,.7f);
        }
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

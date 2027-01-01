using System;
using System.Collections.Generic;

namespace PierBuilder
{
    // The angle of a ramp the player asked for, in degrees. Inside the mod a slope is metres of run per metre of rise.
    internal static class Incline
    {
        internal const int Least=5,Most=25,Rest=11;
        // Such a ramp may go further than the ones the mod chooses itself.
        internal const float Long=30;
        // Between two tries when the ramp has to get steeper.
        const int Step=2;
        internal static int Fit(float angle)=>float.IsNaN(angle)||float.IsInfinity(angle)||angle<=0?Rest:Math.Max(Least,Math.Min(Most,(int)Math.Round(angle)));
        internal static int Of(Opening entry)=>Fit(entry.angle);
        // Eleven degrees are the metre over five all ramps had before.
        internal static float Slope(int angle)=>angle==Rest?Stairs.Slope:(float)(1/Math.Tan(angle*Math.PI/180));
        internal static int Angle(float slope)=>(int)Math.Round(Math.Atan(1/slope)*180/Math.PI);
        // The angle asked for, then steeper and steeper ones.
        internal static List<float> Tries(int angle){
            var tries=new List<float>{Slope(angle)};
            while(angle<Most){angle=Math.Min(Most,angle+Step);tries.Add(Slope(angle));}
            return tries;
        }
        // The angle of a ramp that had to be steeper than asked for, zero for the others.
        internal static int Steeper(Opening entry,Flight flight){
            if(flight==null||flight.kind!=FlightKind.Ramp||flight.truss||flight.slope<=0)return 0;
            int made=Angle(flight.slope);
            return made>Of(entry)?made:0;
        }
    }
}

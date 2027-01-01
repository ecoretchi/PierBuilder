using System;
using PierBuilder;

static class BoatWaterlineCheck
{
    internal static void Run(){
        void Is(float actual,float expected,string what){if(Math.Abs(actual-expected)>.001f)throw new Exception(what+": "+actual);}
        foreach(float bottom in new[]{-7f,-3f,-.1f,0f,1f})
            Is(Rocking.BoatWaterline(500,480,bottom),500,"deep water, different hulls");
        Is(Rocking.BoatWaterline(500,499,-4),502,"shallow water, bed clearance");
        Is(Rocking.BoatWaterline(500,499,1),500,"no extra clearance above the origin");
        Is(Rocking.BoatWaterline(500,501,-2),502.5f,"dry land, bed clearance");
        Is(Rocking.BoatScale(100),1.5f,"maximum motion is 50% stronger");
        Is(Rocking.BoatScale(70),1.05f,"default is near previous maximum");
        Is(Rocking.BoatScale(0),0,"motion is off");
        Is(Rocking.BoatScale(150),1.5f,"clamped maximum");
        Rocking.BoatAt(1,10,2,0,100,out float up,out _,out _);
        Is(Rocking.BoatWaterline(500,490,-3)+up,500,"rocking off stays at waterline");
        Console.WriteLine("PASS boat waterline: deep water, bed clearance, rocking off");
    }
}

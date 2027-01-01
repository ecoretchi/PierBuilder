using System;
using System.Collections.Generic;
using PierBuilder;

// What the right button takes back, and an entrance carried along its edge.
static class RightClickCheck
{
    internal static void Run(){
        void Is(bool ok,string what){if(!ok)throw new Exception("right click: "+what);}
        RightClick Of(bool card=false,bool held=false,bool path=false,bool placing=false,bool drawing=false,bool corner=false,bool door=false,bool doors=false,bool contour=false)=>
            RightClicks.Of(card,held,path,placing,drawing,corner,door,doors,contour);
        Is(Of()==RightClick.Nothing,"nothing to take back");
        Is(Of(contour:true)==RightClick.Contour,"the contour");
        Is(Of(doors:true,contour:true)==RightClick.Doors,"the entrance before its contour");
        Is(Of(door:true,doors:true,contour:true)==RightClick.Door,"on the entrance itself");
        Is(Of(corner:true,doors:true,contour:true)==RightClick.Corner,"a point");
        Is(Of(placing:true,contour:true)==RightClick.Placing&&Of(placing:true,doors:true,contour:true)==RightClick.Doors&&Of(placing:true,door:true,contour:true)==RightClick.Door,"while entrances are placed");
        Is(Of(drawing:true,doors:true,contour:true)==RightClick.Drawing&&Of(drawing:true,placing:true)==RightClick.Placing,"while a contour is drawn");
        Is(Of(path:true,contour:true)==RightClick.Path,"the walkway");
        Is(Of(held:true,corner:true,doors:true,contour:true)==RightClick.Held,"a point on its way");
        Is(Of(card:true,contour:true)==RightClick.Card,"a built pier");

        var style=new Style{entries=new List<Opening>{new Opening{edge=1,t=.5f,width=2},new Opening{edge=1,t=.21f,width=4},new Opening{edge=2,t=.5f,width=9}},openEntry=true};
        // Twenty metres: the other entrance takes 2.2 to 6.2.
        float At(float wanted)=>DoorSlide.At(style,0,20,wanted);
        bool Near(float a,float b)=>Math.Abs(a-b)<.01f;
        Is(Near(At(12),12),"free");
        Is(Near(At(25),19)&&Near(At(-50),1),"the ends");
        Is(Near(At(6.5f),7.2f),"beside the other one");
        Is(Near(At(2.5f),1.2f),"over it, where there is room");
        for(float x=-3;x<23;x+=.37f){style.entries[0].t=At(x)/20;Is(!style.Overlaps(0,20),"crossing at "+x);}
        style.entries[1].width=20;Is(Near(DoorSlide.At(style,0,20,12),12),"no room at all");
        Console.WriteLine("PASS right click and sliding entrances");
    }
}

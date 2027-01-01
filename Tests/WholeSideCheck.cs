using System;
using System.Collections.Generic;
using PierBuilder;
using UnityEngine;

// Points in the middle of a straight side, left there by a narrower deck, do not narrow the stairs to it.
static class WholeSideCheck
{
    internal static void Run(){
        void Is(bool ok,string what){if(!ok)throw new Exception("whole side: "+what);}
        bool Near(float a,float b)=>Math.Abs(a-b)<.02f;
        // The same pier twice, the second time with two points four metres apart on the side it is met at.
        var plain=new List<Vector2>{new(0,0),new(30,0),new(30,12),new(0,12)};
        var split=new List<Vector2>{new(0,0),new(13,0),new(17,0),new(30,0),new(30,12),new(0,12)};
        Is(Join.SameSide(split,0,2)&&Join.SameSide(split,2,1)&&!Join.SameSide(split,2,3)&&!Join.SameSide(split,5,0),"edges of one side");
        Is(Join.Whole(split,1,out int side).Count==4&&side==0&&Join.Whole(plain,1,out side)==plain&&side==1,"without the points");
        // The side may begin before the first point of the ring.
        var turned=new List<Vector2>{new(13,0),new(17,0),new(30,0),new(30,12),new(0,12),new(0,0)};
        Is(Join.SameSide(turned,5,1)&&Join.Whole(turned,0,out _).Count==4,"over the start of the ring");
        // A bend is a bend, however slight.
        Is(!Join.SameSide(new List<Vector2>{new(0,0),new(15,-.1f),new(30,0),new(30,12),new(0,12)},0,1),"a bend");

        foreach(float gap in new[]{0,1,3.5f})foreach(float aside in new[]{0f,1.5f,-1.5f,2.1f})foreach(float rise in new[]{1.5f,-1.5f}){
            (float width,float open) Lay(List<Vector2> far){
                float x=15+aside;
                var walk=new Part{points=new(){new(x-3,-20-gap),new(x+3,-20-gap),new(x+3,-gap),new(x-3,-gap)},style=new Style{rim=0,level=rise,entries=new List<Opening>{new Opening{edge=2,t=.5f,width=12,way=2}},openEntry=true}};
                var pier=new Part{points=far,style=new Style{rim=0,entries=new List<Opening>()}};
                var plan=new Plan{height=10,parts=new List<Part>{walk,pier}};
                var links=Stairs.Of(plan,new Site());
                string at=$" at gap {gap}, {aside} aside, {rise} up";
                Is(links.Count==1,"stairs"+at);
                var rings=new List<List<Vector2>>{walk.points,far};float open=0;
                foreach(var spans in Passage.Openings(rings,1,far,links))foreach(var span in spans)open+=span.y-span.x;
                return (links[0].flight.width,open);
            }
            var one=Lay(plain);var two=Lay(split);
            Is(Near(one.width,6),"full width "+one.width);
            Is(Near(one.width,two.width)&&Near(one.open,two.open),$"gap {gap}, {aside} aside, {rise} up: {two.width} wide and {two.open} open, {one.width} and {one.open} without the points");
        }
        Console.WriteLine("PASS points in the middle of a side do not narrow the stairs");
    }
}

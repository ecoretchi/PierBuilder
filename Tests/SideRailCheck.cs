using System;
using System.Collections.Generic;
using PierBuilder;
using UnityEngine;

// A climb cut into a walkway and a little narrower than it: the rest of the deck beside it goes together with its rail.
static class SideRailCheck
{
    internal static void Run(){
        int narrow=0,wider=0;
        foreach(float lean in new[]{0f,.5f,1.5f})foreach(float wide in new[]{2f,3f,4f,6f})foreach(float door in new[]{2f,3f,4f})foreach(var way in new[]{Way.Auto,Way.Ramp}){
            // The walkway runs to the right of a lower pier, aslant by lean metres on ten.
            var low=new List<Vector2>{new(0,0),new(10,0),new(10,40),new(0,40)};
            var path=new List<Vector2>{new(10,20),new(30,20+lean*2),new(30,20+wide+lean*2),new(10,20+wide)};
            var plan=new Plan{parts=new(){new Part{points=low,style=new Style{rim=0,level=0,entries=new()}},
                new Part{points=path,style=new Style{rim=0,level=1,rail=true,railBar=true,entries=new(){new Opening{edge=3,t=.5f,width=door,way=1+(int)way}}}}}};
            foreach(var p in plan.parts)p.style.Ensure(4);
            string name=$"lean {lean} wide {wide} door {door} {way}: ";
            void Is(bool ok,string what){if(!ok)throw new Exception("rail beside a climb, "+name+what);}
            var made=Stairs.Of(plan,null,out _);Is(made.Count==1,"no climb");
            var f=made[0].flight;if(f.outside)continue;
            var cuts=Passage.Cuts(plan.Rings(1),1,path,made);var ledges=Passage.Ledges(made,1,path);
            var blocks=new List<Block>();FlightShape.Build(f,plan.parts[1].style,blocks.Add,area=>Join.Covers(path,area),path);
            foreach(int sign in new[]{-1,1}){
                // The side of the walkway the climb has on this hand.
                int side=f.At(sign,0).y<f.At(-sign,0).y?0:2;
                var a=path[side];var u=(path[side+1]-a).normalized;
                var gone=Passage.Narrow(f,path,sign);
                for(float d=.1f;d<f.run-.05f;d+=.1f){
                    float left=Passage.Left(f,path,sign,d),half=f.width*.5f;
                    bool thin=left<Passage.Strip,cut=false;
                    // Right where the strip passes the limit either answer is fine.
                    if(Passage.Left(f,path,sign,Math.Max(0,d-.15f))<Passage.Strip!=thin||Passage.Left(f,path,sign,d+.15f)<Passage.Strip!=thin)continue;
                    float along=Vector2.Dot(f.At(sign*(half+left),d)-a,u);
                    foreach(var span in cuts[side])cut|=along>span.x-.02f&&along<span.y+.02f;
                    if(thin)narrow++;else wider++;
                    Is(cut==thin,$"rail of the side at {d}, {left} left");
                    if(left>.1f){
                        var q=f.At(sign*(half+left*.5f),d);
                        Is(ledges.Exists(h=>Picking.Contains(h,q))==thin,$"deck at {d}, {left} left");
                    }
                    // No level rail of the climb's own over the piece that is gone.
                    if(thin)foreach(var b in blocks)if(b.kind==Timber.Rail&&b.top[0].y>f.high+.5f&&b.top[1].y>f.high+.5f&&b.top[2].y>f.high+.5f){
                        var ring=new List<Vector2>();foreach(var p in b.top)ring.Add(new Vector2(p.x,p.z));
                        Is(!Picking.Contains(ring,f.At(sign*(half+FlightShape.RailInset),d)),"a level rail at "+d);
                    }
                }
                // What is left of the deck behind it is closed across.
                float rest=gone.y>gone.x?Passage.Left(f,path,sign,gone.y+FlightShape.RailInset):0;
                if(rest>.3f)Is(blocks.Exists(b=>{
                    if(b.kind!=Timber.Rail||b.top[0].y<f.high+.5f)return false;
                    var ring=new List<Vector2>();foreach(var p in b.top)ring.Add(new Vector2(p.x,p.z));
                    return Picking.Contains(ring,f.At(sign*(f.width*.5f+rest*.5f),gone.y+FlightShape.RailInset));
                }),"open end");
            }
        }
        if(narrow<100||wider<100)throw new Exception("rail beside a climb: too few cases");
        Console.WriteLine("PASS no second rail beside a climb in a walkway");
    }
}

using System;
using System.Collections.Generic;
using PierBuilder;
using UnityEngine;

// Every contour has a walk of its own width along its edge, also where several are one deck.
static class PassageWidthCheck
{
    internal static void Run(){
        void Is(bool ok,string what){if(!ok)throw new Exception("width of the walk: "+what);}
        bool On(List<List<Vector2>> zones,float x,float y)=>zones.Exists(z=>Picking.Contains(z,new Vector2(x,y)));
        float Area(List<List<Vector2>> zones){double sum=0;foreach(var z in zones)sum+=Math.Abs(Flight.Turn(z))*.5;return (float)sum;}
        Part Deck(float x,float width,float level=0)=>new Part{points=new(){new(x,0),new(x+40,0),new(x+40,40),new(x,40)},style=new Style{rim=0,level=level,walkWidth=width,entries=new List<Opening>()}};
        foreach(bool park in new[]{false,true})foreach(float apart in new[]{0f,.05f}){
            var plan=new Plan{parts=new(){Deck(0,2),Deck(40+apart,6)}};
            foreach(var part in plan.parts)part.style.tileSize=300;
            var zone=ZoneLayout.Create(plan,park);string at=$" park {park}, {apart} apart";
            Is(zone!=null&&zone.walks.Count==1,"one walk"+at);
            Is(On(zone.walks,20,2.3f)&&!On(zone.walks,20,2.6f),"two metres on the first"+at);
            Is(On(zone.walks,60,6.3f)&&!On(zone.walks,60,6.6f),"six metres on the second"+at);
            // Nothing runs along the joint in the middle of the common deck.
            for(float x=38;x<=42;x+=.02f)Is(!On(zone.walks,x,20),"the joint at "+x+at);
            if(park)Is(Math.Abs(Area(zone.walks)+Area(zone.parks)-(79.16f+apart)*39.16f)<.5f,"no floor is lost"+at);
        }
        {
            // Each at a height of its own.
            var zone=ZoneLayout.Create(new Plan{parts=new(){Deck(0,2),Deck(40,6,2)}},false);
            Is(On(zone.walks,20,2.3f)&&!On(zone.walks,20,2.6f)&&On(zone.walks,60,6.3f)&&!On(zone.walks,60,6.6f),"on two levels");
        }
        {
            // The strips between the cells go on in one line over the joint, wide on one side and narrow on the other.
            var plan=new Plan{parts=new(){Deck(0,2),Deck(40,6)}};foreach(var part in plan.parts)part.style.tileSize=12;
            var zone=ZoneLayout.Create(plan,true);int strips=0;
            Is(zone.walks.Count==1,"cells in one walk "+zone.walks.Count);
            for(float y=8;y<32;y+=.1f){
                // Right beside the joint, clear of the strips that run across.
                bool narrow=true,wide=true;
                for(float x=4;x<36;x+=1)narrow&=On(zone.walks,x,y);
                for(float x=44;x<74;x+=1)wide&=On(zone.walks,x,y);
                if(narrow){strips++;Is(wide,"a strip ends at the joint, "+y);}
            }
            Is(strips>10,"no strips");
        }
        Console.WriteLine("PASS every contour has a walk of its own width");
    }
}

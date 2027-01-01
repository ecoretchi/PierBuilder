using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // What an entrance looks like to the mouse: the strip of deck before it and everything it leads down or up by.
    internal static class DoorFace
    {
        // Metres of the strip into the deck and past its edge.
        const float Inside=.9f,Past=.3f;
        // The line lies over the noses of the steps.
        const float Lift=.1f;
        // The strip at the edge, on the deck.
        internal static List<Vector3> Gate(Aim aim,float deck)=>aim.Box(-Inside,Past).ConvertAll(p=>new Vector3(p.x,deck,p.y));
        // Around the stairs, the ramp or the bridge. Null when nothing is built at the entrance.
        internal static List<Vector3> Way(Flight flight){
            if(flight==null||flight.bare||flight.run<=0)return null;
            var line=new List<Vector2>();
            foreach(var knot in Walkway.Knots(flight))line.Add(new Vector2(Mathf.Clamp(knot.x,0,flight.run),knot.y));
            if(line.Count<2)line=new List<Vector2>{new Vector2(0,flight.low),new Vector2(flight.run,flight.high)};
            var ring=new List<Vector3>();float half=flight.width*.5f;
            void Put(float side,Vector2 at){var p=flight.At(side,at.x);ring.Add(new Vector3(p.x,at.y+Lift,p.y));}
            foreach(var at in line)Put(-half,at);
            for(int i=line.Count-1;i>=0;i--)Put(half,line[i]);
            return ring;
        }
        // The entrance under the cursor. Two contours may share one flight: the chosen contour answers first, then the nearer entrance.
        // screen gives the place on the screen, null behind the camera.
        internal static Aim Under(List<Aim> aims,int chosen,Func<int,float> level,Func<Vector3,Vector2?> screen,Vector2 cursor){
            Aim found=null;float best=float.MaxValue;
            if(aims!=null)foreach(var aim in aims){
                if(aim.width<=0||found!=null&&found.part==chosen&&aim.part!=chosen)continue;
                var gate=Gate(aim,level(aim.part));
                if(!Inner(gate,screen,cursor)&&!Inner(Way(aim.flight),screen,cursor))continue;
                if(!(screen(new Vector3(aim.center.x,level(aim.part),aim.center.y)) is Vector2 middle))continue;
                float d=(middle-cursor).sqrMagnitude;
                if(d<best||found.part!=chosen&&aim.part==chosen){best=d;found=aim;}
            }
            return found;
        }
        static bool Inner(List<Vector3> ring,Func<Vector3,Vector2?> screen,Vector2 cursor){
            if(ring==null)return false;
            var flat=new List<Vector2>();
            foreach(var p in ring){if(!(screen(p) is Vector2 q))return false;flat.Add(q);}
            return Picking.Contains(flat,cursor);
        }
    }
}

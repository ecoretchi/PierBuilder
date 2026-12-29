using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal enum SectionMark { Start, SlopeStart, LowerEdge, UpperEdge, SlopeEnd, End }

    // One line across the walking strip. Left and right are seen by someone walking the strip in its order.
    internal struct Section
    {
        internal Vector2 left,right;
        internal float leftHeight,rightHeight;
        internal SectionMark mark;
        internal Vector2 Middle=>(left+right)*.5f;
        internal float Height=>(leftHeight+rightHeight)*.5f;
    }

    // The strip walkers use to change decks: it starts on one deck, ends on the other and has no jumps in height.
    // It is geometry only, the game's own paths and areas are made from it elsewhere.
    internal sealed class Walkway
    {
        // Handrails and posts stand this far into the opening, and into the deck where the strip ends near another side.
        internal const float Side=.15f,Narrowest=.5f,Reach=Flight.Clear-Side;
        internal readonly List<Section> sections=new List<Section>();
        // The first section lies on part A of the flight's contact.
        internal bool fromA;

        internal static Walkway Create(Flight flight,List<Vector2> a,List<Vector2> b,out string reason){
            reason=null;
            if(flight==null||a==null||b==null){reason="Нет перехода";return null;}
            var ring=flight.UpperIsB?b:a;var floor=flight.UpperIsB?a:b;
            flight.Opening(out var from,out var to);
            float x=Vector2.Dot(from-flight.foot,flight.along),y=Vector2.Dot(to-flight.foot,flight.along);
            // A level joint is walked along its whole length when both decks are deep enough there, otherwise by the chosen width.
            var spans=new List<Vector2>{new Vector2(Math.Min(x,y),Math.Max(x,y))};
            if(flight.kind==FlightKind.Flat)spans.Add(new Vector2(-flight.width*.5f,flight.width*.5f));
            foreach(var span in spans){
                float low=span.x+Side,high=span.y-Side;
                if(high-low<Narrowest){reason="Проход уже "+Flight.Metres(Narrowest+Side*2);continue;}
                if(!Join.Covers(ring,new List<Vector2>{flight.At(low,0),flight.At(high,0),flight.At(high,flight.run+Flight.Clear),flight.At(low,flight.run+Flight.Clear)})||
                   !Join.Covers(floor,new List<Vector2>{flight.At(low,-flight.Gap(low)),flight.At(high,-flight.Gap(high)),
                       flight.At(high,-flight.Gap(high)-Flight.Clear),flight.At(low,-flight.Gap(low)-Flight.Clear)})){
                    reason="По обе стороны прохода нужно "+Flight.Metres(Flight.Clear)+" свободного места";continue;
                }
                reason=null;
                return new Walkway(flight,low,high);
            }
            return null;
        }
        Walkway(Flight flight,float low,float high){
            fromA=flight.UpperIsB;
            var knots=Knots(flight);
            // Travel goes into the upper deck; its left hand is on either end of the edge, depending on the winding.
            bool turned=Vector2.Dot(new Vector2(-flight.inward.y,flight.inward.x),flight.along)>0;
            float left=turned?high:low,right=turned?low:high;
            void Add(float leftDepth,float rightDepth,SectionMark mark)=>sections.Add(new Section{
                left=flight.At(left,leftDepth),right=flight.At(right,rightDepth),
                leftHeight=Level(knots,leftDepth,flight),rightHeight=Level(knots,rightDepth,flight),mark=mark});
            float gapLeft=flight.Gap(left),gapRight=flight.Gap(right);
            Add(-gapLeft-Reach,-gapRight-Reach,SectionMark.Start);
            int next=0;
            void Knot(){
                Add(knots[next].x,knots[next].x,next%2==0?SectionMark.SlopeStart:SectionMark.SlopeEnd);
                next++;
            }
            // Steps begin to climb before the edge, further out than any gap.
            while(next<knots.Count&&knots[next].x<-Join.Touch)Knot();
            // A wedge that closes to nothing on one side would give a zero side, the strip simply runs over it.
            if(Math.Min(gapLeft,gapRight)>=Join.Depth)Add(-gapLeft,-gapRight,SectionMark.LowerEdge);
            // A ramp starts right at the edge, one section is enough for both.
            if(next<knots.Count&&Math.Abs(knots[next].x)<1e-4f)Knot();
            else Add(0,0,SectionMark.UpperEdge);
            while(next<knots.Count)Knot();
            Add(flight.run+Reach,flight.run+Reach,SectionMark.End);
        }
        // Depths and heights where the slope begins and ends, in pairs. Over steps the line runs through the middle of every riser,
        // so it starts half a step early, ends half a step late and is as steep as the steps themselves.
        internal static List<Vector2> Knots(Flight flight){
            var knots=new List<Vector2>();
            if(flight.high-flight.low<=Contact.Even)return knots;
            float early=flight.kind==FlightKind.Ramp?0:(flight.kind==FlightKind.Stairs?Flight.Tread:Flight.SmallTread)*.5f;
            knots.Add(new Vector2(-early,flight.low));
            foreach(var piece in flight.pieces)if(piece.pad){
                knots.Add(new Vector2(piece.near+early,piece.low));
                knots.Add(new Vector2(piece.far-early,piece.low));
            }
            knots.Add(new Vector2(flight.run+early,flight.high));
            return knots;
        }
        internal static float Level(List<Vector2> knots,float depth,Flight flight){
            if(knots.Count==0)return depth>0?flight.high:flight.low;
            if(depth<=knots[0].x)return flight.low;
            for(int i=1;i<knots.Count;i++)
                if(depth<=knots[i].x)return Mathf.Lerp(knots[i-1].y,knots[i].y,(depth-knots[i-1].x)/(knots[i].x-knots[i-1].x));
            return flight.high;
        }
        Walkway(List<Section> order,bool a){sections=order;fromA=a;}
        // The same strip walked the other way.
        internal Walkway Back(){
            var order=new List<Section>();
            for(int i=sections.Count-1;i>=0;i--){
                var s=sections[i];
                var mark=s.mark==SectionMark.Start?SectionMark.End:s.mark==SectionMark.End?SectionMark.Start:
                    s.mark==SectionMark.SlopeStart?SectionMark.SlopeEnd:s.mark==SectionMark.SlopeEnd?SectionMark.SlopeStart:s.mark;
                order.Add(new Section{left=s.right,right=s.left,leftHeight=s.rightHeight,rightHeight=s.leftHeight,mark=mark});
            }
            return new Walkway(order,!fromA);
        }
        internal List<Vector2> Outline(){
            var ring=new List<Vector2>();
            foreach(var s in sections)ring.Add(s.right);
            for(int i=sections.Count-1;i>=0;i--)ring.Add(sections[i].left);
            return ring;
        }
    }
}

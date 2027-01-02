using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace PierBuilder
{
    internal enum Way { Auto, Steps, Ramp, Ladder }
    internal enum FlightKind { Flat, SmallSteps, Stairs, Ramp }

    // The way from the lower deck to the upper one. It is cut into the upper deck and its foot lies on the upper edge,
    // or it stands outside, its top against that edge and its foot on the lower deck or on the ground.
    internal sealed class Flight
    {
        internal const float FlatRise=.15f,SmallRise=.6f,StairRise=1.8f,MaxRise=12f;
        internal const float SmallRiser=.15f,SmallTread=.35f,Riser=.18f,Tread=.3f;
        internal const int StepsBetweenPads=12;
        internal const float RampRun=9f,Pad=1.2f,Clear=.9f,MinWidth=1f;
        static readonly int[] Slopes={8,7,6,5};
        static readonly float[] Seats={.5f,.25f,.75f,0,1};
        const float Tiny=.0001f;

        // Depths are metres from the edge into the upper deck. A step and a pad are level, a ramp piece rises.
        internal struct Piece
        {
            internal float near,far,low,high;
            internal bool pad;
        }

        internal Contact contact;
        internal FlightKind kind;
        internal float width,low,high,run;
        internal bool outside;
        // Metres of a climb between two contours that stand on the lower deck, the rest is cut into the upper one. Zero when all of it lies on one side.
        internal float over;
        // Less than this on either side is not worth a cut.
        internal const float Bite=.15f;
        // Share of the climb on the lower deck.
        internal float Lower=>outside?1:run>0?over/run:0;
        // Middle of the foot as a share of the upper contour's own edge.
        internal float seat;
        internal Vector2 foot,along,inward;
        // Metres of run per metre of rise, zero for steps.
        internal float slope;
        internal readonly List<Piece> pieces=new List<Piece>();
        // Hole in the upper deck, null for a flat passage.
        internal List<Vector2> cut;
        // The hole with the free floor before and after it: no rails, furniture or other flights here.
        internal List<Vector2> zone;
        // Free floor on the lower deck. Its first two points lie on the lower deck's own edge, which may stand apart from the foot.
        internal List<Vector2> landing;
        // Strip between the two edges to be closed at the lower height, null when the decks meet. A level joint closes the whole contact.
        internal List<Vector2> sill;
        // The lower edge may lean, so its distance from the upper one changes along the foot.
        float apart,lean;
        internal float Gap(float side)=>Math.Max(0,apart+lean*side);
        internal bool UpperIsB=>contact.upper==Upper.B;

        internal Vector2 At(float side,float depth)=>foot+along*side+inward*depth;
        internal List<Vector2> Box(float near,float far)=>new List<Vector2>{
            At(-width*.5f,near),At(width*.5f,near),At(width*.5f,far),At(-width*.5f,far)};
        // Ends of the gap in the rails, on the upper edge.
        internal void Opening(out Vector2 from,out Vector2 to){
            if(kind==FlightKind.Flat){from=contact.from;to=contact.to;}
            else{
                // Stairs on the lower deck start away from the border of the two.
                float border=contact.edgeB>=0&&shore==null?Lower*run:0;
                from=At(-width*.5f,border);to=At(width*.5f,border);
            }
        }
        // The zone with room for the rails on both sides of it.
        internal List<Vector2> Room(){
            var edge=along*Walkway.Side;
            return new List<Vector2>{zone[0]-edge,zone[1]+edge,zone[2]+edge,zone[3]-edge};
        }
        // Walking height at a depth from the edge.
        internal float Height(float depth){
            if(depth<0)return low;
            foreach(var p in pieces)if(depth<p.far)return Mathf.Lerp(p.low,p.high,(depth-p.near)/(p.far-p.near));
            return high;
        }
        internal List<Vector2> Body()=>Box(0,run);
        // The climb without the level floor that leads on to a path.
        internal float Steps=>run-approach;
        // A flight that leaves the deck may end short of a path. Level floor covers the rest of the way, it is a part of the run.
        internal float approach;
        // Where the walk ends outside: a line across the exit, past the boards and the rails, on the path or on the land.
        // Null when the way ends on a deck.
        internal List<Vector2> tip;
        // The path already touches the deck: people walk here, nothing is built.
        internal bool bare;
        // A gangway to a pontoon: one straight span between two girders, with nothing standing under it.
        internal bool truss;
        // Metres of run per metre of rise a gangway has at least.
        internal const int Steep=3;
        // Its boards end this far from the upper deck, and hinges reach over the gap. People walk on as if it were floor.
        internal const float HingeGap=.15f;
        // Where the axle of the hinges lies.
        internal float Axle=>run-HingeGap*.5f;
        // The corner between the end of the floor and such a path, at the height of the outer end.
        internal List<Vector2> wedge;
        // Ends of the opening in the far contour of a bridge over a gap, null for every other flight. slack: how much further
        // the far edge is on its other side. back: the climb lies in the far contour, so that one is part A of the link.
        internal List<Vector2> shore;
        internal float slack;
        internal bool back;
        // Turns a flight that leaves the deck into a bridge to the edge of another contour.
        internal void Land(int other,List<Vector2> ends,float lean,bool from){
            contact.edgeB=other;shore=ends;slack=lean;back=from;
            zone=Box(-Clear-(UpperIsB?0:slack),run+Clear+(UpperIsB?slack:0));
        }
        // What its entrances say about rails, the same numbers as Opening.rail.
        internal int rail;
        internal bool Railed(Style look)=>rail==0?look.rail:rail==1;
        // The look of the contour with the rails this flight should have. A contour without rails lends no pattern, so they are the plain custom ones.
        internal Style Look(Style look){
            if(Railed(look)==look.rail)return look;
            var own=look.Copy();own.rail=!look.rail;
            if(own.rail){
                own.railBar=true;own.railBaluster=own.railV=own.railCross=false;
                own.railHeight=1.05f;own.railMid=own.railHeight*.48f;own.railStep=2;
            }
            return own;
        }
        // A flight that leaves the deck: down or up, it starts at the edge and never covers the deck itself. center is on the edge.
        internal static Flight Out(int edge,Vector2 center,Vector2 along,Vector2 outward,float width,float deck,float end,float steepness=0,float reach=0){
            float rise=Math.Abs(end-deck);bool up=end>deck;
            var next=new Flight{contact=new Contact{edgeA=edge,edgeB=-1,from=center-along*(width*.5f),to=center+along*(width*.5f),delta=end-deck,upper=up?Upper.B:Upper.A},
                kind=steepness>0?FlightKind.Ramp:rise<=SmallRise+Tiny?FlightKind.SmallSteps:FlightKind.Stairs,slope=steepness,
                outside=true,width=width,along=along,inward=up?outward:-outward,low=Math.Min(deck,end),high=Math.Max(deck,end)};
            next.Lay();next.Stand(up?center+outward*next.run:center);
            float left=reach-next.run;
            if(left<Join.Touch)return next;
            next.approach=left;
            if(up)next.pieces.Add(new Piece{near=next.run,far=reach,low=end,high=end,pad=true});
            else{
                for(int i=0;i<next.pieces.Count;i++){var p=next.pieces[i];p.near+=left;p.far+=left;next.pieces[i]=p;}
                next.pieces.Insert(0,new Piece{near=0,far=left,low=end,high=end,pad=true});
            }
            next.run=reach;
            // The climb starts at the deck, so the way up keeps its foot and the way down moves it out.
            next.Stand(up?center+outward*reach:center);
            return next;
        }
        // The climb lies inside its own deck: down it is cut into it, up it stands on it. Only the level floor to a path goes past the edge.
        internal bool within;
        // Metres the flight goes past the edge of the deck.
        internal float Beyond=>within?approach:run;
        // Where the deck begins, as a depth of a flight that is cut into it.
        internal float Start=>over>0?over:within&&!outside?approach:0;
        // The same climb as Out makes, moved back into the deck by its own length.
        internal static Flight Into(int edge,Vector2 center,Vector2 along,Vector2 outward,float width,float deck,float end,float steepness=0,float free=0){
            float steps=Out(edge,center,along,outward,width,deck,end,steepness).run;
            var next=Out(edge,center-outward*steps,along,outward,width,deck,end,steepness,free<Join.Touch?0:steps+free);
            next.contact.from+=outward*steps;next.contact.to+=outward*steps;
            next.within=true;next.outside=end>deck;
            return next;
        }
        // A floor from the edge to a path at almost the same height.
        internal static Flight Level(int edge,Vector2 center,Vector2 along,Vector2 outward,float width,float deck,float end,float reach){
            bool up=end>deck;
            var next=new Flight{contact=new Contact{edgeA=edge,edgeB=-1,from=center-along*(width*.5f),to=center+along*(width*.5f),delta=end-deck,upper=up?Upper.B:Upper.A},
                kind=FlightKind.Ramp,outside=true,width=width,along=along,inward=up?outward:-outward,low=Math.Min(deck,end),high=Math.Max(deck,end),run=reach};
            next.pieces.Add(new Piece{near=0,far=reach,low=next.low,high=next.high,pad=next.high-next.low<=Contact.Even});
            next.Stand(up?center+outward*reach:center);
            return next;
        }
        // One straight slope from inside its own deck to a place past its edge. onto: metres on the deck, only when that is the lower one.
        internal static Flight Gangway(int edge,Vector2 center,Vector2 along,Vector2 outward,float width,float deck,float end,float onto,float reach){
            var next=Level(edge,center-outward*onto,along,outward,width,deck,end,onto+reach);
            next.contact.from+=outward*onto;next.contact.to+=outward*onto;
            next.truss=true;next.slope=Steep;
            if(onto>0){next.within=true;next.approach=reach;}
            return next;
        }
        // top is where the flight reaches its upper height.
        void Stand(Vector2 top){
            foot=top-inward*run;cut=Box(0,run);
            landing=Box(-Clear,0);zone=Box(-Clear,run+Clear);
        }

        // seat keeps the place chosen by the player; without it the middle of the contact is tried first.
        internal static Flight Create(List<Vector2> a,int edgeA,float heightA,List<Vector2> b,int edgeB,float heightB,
            Way way,float width,out string reason,List<Flight> others=null,float? seat=null,bool outside=false,float steepness=0,float split=0,bool truss=false){
            reason=null;
            if(!Contact.Find(a,edgeA,heightA,b,edgeB,heightB,out var contact)){reason="Настилы не соприкасаются сторонами";return null;}
            float rise=Math.Abs(contact.delta);
            bool flat=contact.upper==Upper.Level||way!=Way.Ramp&&rise<=FlatRise+Tiny;
            bool upperB=contact.upper==Upper.B;
            var ring=upperB?b:a;var floor=upperB?a:b;
            int edge=upperB?edgeB:edgeA,floorEdge=upperB?edgeA:edgeB;
            float from=upperB?contact.b0:contact.a0,to=upperB?contact.b1:contact.a1;
            var start=ring[edge];var span=ring[(edge+1)%ring.Count]-start;
            float length=span.magnitude,reach=(to-from)*length;
            if(float.IsNaN(width)||width<MinWidth-Tiny){reason="Ширина прохода меньше "+Metres(MinWidth);return null;}
            if(flat)width=Math.Min(width,reach);
            else if(width>reach+.001f){reason="Общая сторона "+Metres(reach)+", для прохода нужно "+Metres(width);return null;}
            if(rise>MaxRise){reason="Перепад больше "+Metres(MaxRise);return null;}

            var along=span/length;
            var inward=Turn(ring)>0?new Vector2(-along.y,along.x):new Vector2(along.y,-along.x);
            float first=(from*length+width*.5f)/length,last=(to*length-width*.5f)/length;
            if(last<first)first=last=(from+to)*.5f;
            int worst=0;
            foreach(var option in truss&&!flat?new[]{(kind:FlightKind.Ramp,slope:(float)Steep)}:Options(flat,way,rise,steepness)){
                worst=0;
                var next=new Flight{truss=truss&&!flat,outside=outside&&!flat,contact=contact,kind=option.kind,slope=option.slope,width=width,along=along,inward=inward,
                    low=Math.Min(heightA,heightB),high=Math.Max(heightA,heightB)};
                next.Lay();
                if(!flat&&split>0){
                    float over=split*next.run;
                    if(next.run-over<Bite)next.outside=true;else if(over>=Bite)next.over=over;
                }
                for(int i=0;i<(seat.HasValue?1:Seats.Length);i++){
                    next.seat=seat.HasValue?Mathf.Clamp(seat.Value,first,last):Mathf.Lerp(first,last,Seats[i]);
                    next.foot=start+span*next.seat;
                    if(next.outside){
                        next.Stand(next.foot);
                        int block=next.Blocked(ring,floor,others);
                        if(block==0){reason=null;return next;}
                        worst=Math.Max(worst,block);continue;
                    }
                    if(next.over>0){
                        next.Stand(next.foot+inward*(next.run-next.over));
                        int stop=next.Astride(ring,floor,others);
                        if(stop==0){reason=null;return next;}
                        worst=Math.Max(worst,stop);continue;
                    }
                    next.cut=flat?null:next.Box(0,next.run);
                    next.lean=(next.Apart(1,floor,floorEdge)-next.Apart(-1,floor,floorEdge))*.5f;
                    next.apart=next.Apart(0,floor,floorEdge);
                    float left=next.apart-next.lean*width*.5f,right=next.apart+next.lean*width*.5f;
                    next.landing=new List<Vector2>{next.At(-width*.5f,-left),next.At(width*.5f,-right),
                        next.At(width*.5f,-right-Clear),next.At(-width*.5f,-left-Clear)};
                    next.zone=new List<Vector2>{next.landing[3],next.landing[2],
                        next.At(width*.5f,next.run+Clear),next.At(-width*.5f,next.run+Clear)};
                    int fault=next.Fault(ring,floor,others);
                    if(fault==0){next.Close();reason=null;return next;}
                    worst=Math.Max(worst,fault);
                }
                reason=worst==3?"Проход пересекается с соседним":
                    worst==2?"Перед "+(next.slope>0?"трапом":"лестницей")+" на нижнем настиле нужно "+Metres(Clear)+" свободного места":
                    (next.slope>0?"Трапу":"Лестнице")+" нужно "+Metres(next.run-next.over+Clear)+" вглубь верхнего настила при ширине "+Metres(width);
            }
            return null;
        }
        // The last option is the shortest one, so its reason tells the least space that would do.
        static IEnumerable<(FlightKind kind,float slope)> Options(bool flat,Way way,float rise,float steepness){
            if(flat){yield return (FlightKind.Flat,0);yield break;}
            if(way==Way.Ramp||way==Way.Auto&&rise>StairRise+Tiny)
                if(steepness>0)yield return (FlightKind.Ramp,steepness);
                else foreach(int slope in Slopes)yield return (FlightKind.Ramp,slope);
            if(way!=Way.Ramp)yield return (rise<=SmallRise+Tiny?FlightKind.SmallSteps:FlightKind.Stairs,0);
        }
        void Lay(){
            float rise=high-low,at=0;
            if(kind==FlightKind.Ramp){
                float total=rise*slope;
                int parts=truss?1:Math.Max(1,(int)Math.Ceiling(total/RampRun-.001f));
                for(int i=0;i<parts;i++){
                    float bottom=low+rise*i/parts,top=low+rise*(i+1)/parts;
                    if(i>0){pieces.Add(new Piece{near=at,far=at+Pad,low=bottom,high=bottom,pad=true});at+=Pad;}
                    pieces.Add(new Piece{near=at,far=at+total/parts,low=bottom,high=top});at+=total/parts;
                }
            }else if(kind!=FlightKind.Flat){
                bool small=kind==FlightKind.SmallSteps;
                // The last riser ends on the deck itself, so there is one step fewer than risers.
                int risers=Math.Max(2,(int)Math.Ceiling(rise/(small?SmallRiser:Riser)-.001f));
                // Pads split the risers evenly, a pad never ends up right below the deck.
                int groups=(risers+StepsBetweenPads-1)/StepsBetweenPads;
                for(int i=1,group=1;i<risers;i++){
                    bool pad=group<groups&&i==(risers*group+groups-1)/groups;
                    if(pad)group++;
                    float deep=pad?Pad:small?SmallTread:Tread,top=low+rise*i/risers;
                    pieces.Add(new Piece{near=at,far=at+deep,low=top,high=top,pad=pad});at+=deep;
                }
            }
            run=at;
        }
        // The same for stairs that stand on the lower deck.
        int Blocked(List<Vector2> ring,List<Vector2> floor,List<Flight> others){
            if(!Join.Covers(floor,Box(-Clear,run-Join.Touch)))return 2;
            if(!Join.Covers(ring,Box(run,run+Clear)))return 1;
            if(others!=null)foreach(var other in others)if(other!=null&&Join.InteriorsOverlap(zone,other.zone))return 3;
            return 0;
        }
        // The same for a climb that lies on both decks.
        int Astride(List<Vector2> ring,List<Vector2> floor,List<Flight> others){
            if(!Join.Covers(floor,Box(-Clear,over-Join.Touch)))return 2;
            if(!Join.Covers(ring,Box(over,run+Clear)))return 1;
            if(others!=null)foreach(var other in others)if(other!=null&&Join.InteriorsOverlap(zone,other.zone))return 3;
            return 0;
        }
        // 1: no room in the upper deck, 2: no room on the lower deck, 3: another flight is in the way.
        int Fault(List<Vector2> ring,List<Vector2> floor,List<Flight> others){
            if(cut!=null){
                if(!Join.Covers(ring,Box(0,run+Clear)))return 1;
                if(!Join.Covers(floor,landing))return 2;
            }
            if(others!=null)foreach(var other in others){
                if(other==null)continue;
                if(cut!=null&&Join.InteriorsOverlap(cut,other.zone)||other.cut!=null&&Join.InteriorsOverlap(zone,other.cut))return 3;
            }
            return 0;
        }
        void Close(){
            Opening(out var a,out var b);
            float x=Vector2.Dot(a-foot,along),y=Vector2.Dot(b-foot,along);
            float left=Gap(x),right=Gap(y);
            if(Math.Max(left,right)>=Join.Depth)
                sill=new List<Vector2>{At(x,0),At(y,0),At(y,-right),At(x,-left)};
        }
        // Distance from the upper edge out to the line of the lower one. The edges are nearly parallel, Join.Overlap has checked that.
        float Apart(float side,List<Vector2> floor,int edge){
            var p=floor[edge];var d=floor[(edge+1)%floor.Count]-p;var o=At(side,0);
            return (d.x*(p.y-o.y)-d.y*(p.x-o.x))/(d.y*inward.x-d.x*inward.y);
        }
        internal static float Turn(List<Vector2> ring){
            float twice=0;
            for(int i=1;i<ring.Count-1;i++){
                var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];
                twice+=a.x*b.y-a.y*b.x;
            }
            return twice;
        }
        internal static string Metres(float value)=>value.ToString("0.0#",CultureInfo.InvariantCulture)+" м";
    }
}

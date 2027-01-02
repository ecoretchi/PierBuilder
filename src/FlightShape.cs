using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal enum Timber { Board, Beam, Rail, Steel, Side, Rubber }

    // A timber with a flat or sloped top and vertical sides. The top is wound for Structure.Solid: width first, then length.
    internal struct Block
    {
        internal Vector3[] top;
        internal float depth;
        internal Timber kind;
        internal int row;
    }

    // Everything a flight is built of. Preview and construction draw the same list.
    internal sealed class FlightShape
    {
        internal const float Sliver=.25f;
        internal const float Cheek=.05f,RiserBoard=.03f,Post=.106f,RailWidth=.125f,RailDepth=.085f,RailInset=.065f;
        const float Between=1.5f,Apart=1.2f;
        // Thin timbers over a slope sag where a deck does not: posts stand closer than under it.
        internal const float Bay=3f;
        readonly Flight f;
        readonly Style s;
        readonly Action<Block> block;
        readonly bool ccw;
        readonly float half;
        // Steps are thinner than a heavy deck, otherwise they look like stacked beams.
        readonly float board;

        FlightShape(Flight flight,Style style,Action<Block> to){
            f=flight;s=style;block=to;half=f.width*.5f;board=Math.Min(s.thickness,.08f);
            ccw=f.along.x*f.inward.y-f.along.y*f.inward.x>0;
        }
        // Steps, pads or a ramp with their sides and the strip over the gap. guard tells whether the deck beside the cut can carry a rail,
        // ring is that deck: what is too narrow beside the cut is gone, see Passage.Narrow.
        internal static void Build(Flight flight,Style style,Action<Block> to,Func<List<Vector2>,bool> guard=null,List<Vector2> ring=null){
            if(flight.bare)return;
            style=flight.Look(style);
            var shape=new FlightShape(flight,style,to);
            shape.Strip();
            if(flight.cut==null)return;
            shape.Floor();
            shape.Corner();
            if(flight.truss){shape.Girders();shape.Leaves(false);return;}
            shape.Sides();
            // A sliver between a deck and the corner of a path has no room for a rail or a post.
            if(!style.rail||flight.outside&&flight.run<Sliver)return;
            var knots=Walkway.Knots(flight);
            // The open side of the corner before a far contour that leans.
            if(flight.shore!=null&&flight.wedge!=null&&flight.slack>.4f){
                float side=Mathf.Sign(Vector2.Dot(flight.wedge[2]-flight.foot,flight.along))*(shape.half-RailInset),deep=flight.slack*(1-RailInset*2/flight.width);
                shape.Fence(side,flight.UpperIsB?flight.run:-deep,flight.UpperIsB?flight.run+deep:0,null,_=>flight.UpperIsB?flight.high:flight.low,0);
            }
            foreach(int sign in new[]{-1,1}){
                shape.Fence(sign*(shape.half-RailInset),0,flight.run,knots,d=>Walkway.Level(knots,d,flight),shape.Rise()*.5f);
                // The rail along the upper edge already ends in a post here. Closer than two rails to the side of the deck
                // the deck's own rail is the guard.
                float from=flight.Start+RailInset*2,near=sign*shape.half,far=sign*(shape.half+RailInset*4);
                if(flight.outside)continue;
                void Guard(float start,float d0,float d1){
                    if(d1-d0<.4f)return;
                    if(guard==null||guard(shape.Area(Math.Min(near,far),Math.Max(near,far),start,d1)))
                        shape.Fence(sign*(shape.half+RailInset),d0,d1,null,_=>flight.high,0);
                }
                var gone=Passage.Narrow(flight,ring,sign);
                if(gone.y<=gone.x){Guard(flight.Start,from,flight.run);continue;}
                Guard(flight.Start,from,gone.x);Guard(gone.y,gone.y,flight.run);
                // The deck ends across where the strip begins again.
                if(gone.x>flight.Start+.01f)shape.Across(sign,Passage.Left(flight,ring,sign,gone.x-RailInset),gone.x-RailInset);
                shape.Across(sign,Passage.Left(flight,ring,sign,gone.y+RailInset),gone.y+RailInset);
            }
        }
        // A short rail from the handrail to the rail of the side, over the end of the deck. Both of those end in posts.
        void Across(int sign,float wide,float depth){
            if(wide<RailInset*2)return;
            float a=sign*(half-RailInset),b=sign*(half+wide-RailInset);
            void Rail(float size,float height,float thick)=>
                Box(Math.Min(a,b),Math.Max(a,b),depth-size*.5f,depth+size*.5f,f.high+height+thick,f.high+height+thick,thick,Timber.Rail,true);
            Rail(RailWidth,s.railHeight,RailDepth);
            if(s.railBar)Rail(.065f,s.railMid,.07f);
        }
        float Rise()=>f.pieces.Count==0||f.kind==FlightKind.Ramp?0:f.pieces[0].low-f.low;
        List<Vector2> Area(float s0,float s1,float d0,float d1)=>new List<Vector2>{f.At(s0,d0),f.At(s1,d0),f.At(s1,d1),f.At(s0,d1)};
        Vector3 Point(float side,float depth,float height){var q=f.At(side,depth);return new Vector3(q.x,height,q.y);}
        // across: the timber is long from side to side, otherwise along the flight. y0 and y1 are the top at d0 and d1.
        void Box(float s0,float s1,float d0,float d1,float y0,float y1,float depth,Timber kind,bool across,int row=0){
            if(s1-s0<.002f||d1-d0<.002f||depth<.002f)return;
            var a=Point(s0,d0,y0);var b=Point(s1,d0,y0);var c=Point(s1,d1,y1);var d=Point(s0,d1,y1);
            block(new Block{depth=depth,kind=kind,row=row,
                top=across?(ccw?new[]{a,d,c,b}:new[]{b,c,d,a}):(ccw?new[]{d,c,b,a}:new[]{a,b,c,d})});
        }
        // Closes the corner before a path that runs aslant, without lying on the path.
        void Corner(){
            if(f.wedge==null)return;
            float level=f.UpperIsB?f.high:f.low,twice=0;var ring=new List<Vector2>(f.wedge);
            for(int i=1;i<ring.Count-1;i++){var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];twice+=a.x*b.y-a.y*b.x;}
            if(twice>0)ring.Reverse();
            block(new Block{top=ring.ConvertAll(q=>new Vector3(q.x,level,q.y)).ToArray(),depth=board,kind=Timber.Board});
        }
        void Strip(){
            if(f.sill==null)return;
            var ring=new List<Vector2>();
            foreach(var q in f.sill)if(ring.Count==0||(q-ring[ring.Count-1]).magnitude>.002f)ring.Add(q);
            while(ring.Count>1&&(ring[0]-ring[ring.Count-1]).magnitude<=.002f)ring.RemoveAt(ring.Count-1);
            if(ring.Count<3)return;
            float twice=0;
            for(int i=1;i<ring.Count-1;i++){var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];twice+=a.x*b.y-a.y*b.x;}
            if(twice>0)ring.Reverse();
            block(new Block{top=ring.ConvertAll(q=>new Vector3(q.x,f.low,q.y)).ToArray(),depth=s.thickness,kind=Timber.Board});
        }
        void Floor(){
            float inner=half-Cheek,below=f.low;
            int row=0;
            foreach(var p in f.pieces){
                bool tread=!p.pad&&f.kind!=FlightKind.Ramp;
                if(p.low>below+.001f)Front(p.near,p.low-board,below);
                float deep=p.far-p.near,all=deep;if(f.truss)deep-=Flight.HingeGap;
                // Boards share the length evenly, no narrow one is left at the end.
                int count=tread?1:Math.Max(1,(int)Math.Round((deep+s.gap)/(s.width+s.gap)));
                float width=(deep-s.gap*(count-1))/count;
                for(int i=0;i<count;i++){
                    float a=i*(width+s.gap),b=i==count-1?deep:a+width;
                    Box(-inner,inner,p.near+a,p.near+b,Mathf.Lerp(p.low,p.high,a/all),Mathf.Lerp(p.low,p.high,b/all),board,Timber.Board,true,row++);
                }
                below=p.high;
            }
            if(f.high>below+.001f)Front(f.run,f.high-s.thickness,below);
        }
        // The upright board under the nose of a step.
        void Front(float depth,float top,float below)=>
            Box(-half+Cheek,half-Cheek,depth,depth+RiserBoard,top,top,top-below,Timber.Board,true);
        // Straight stretches of the line over the noses of the steps, or of the floor itself on pads and ramps.
        IEnumerable<(float d0,float d1,float y0,float y1,float drop)> Runs(){
            float rise=Rise();
            for(int i=0;i<f.pieces.Count;i++){
                var p=f.pieces[i];
                if(p.pad||f.kind==FlightKind.Ramp){yield return (p.near,p.far,p.low,p.high,0);continue;}
                int last=i;
                while(last+1<f.pieces.Count&&!f.pieces[last+1].pad)last++;
                yield return (p.near,f.pieces[last].far,p.low,f.pieces[last].low+rise,rise);
                i=last;
            }
        }
        void Sides(){
            int middle=Math.Max(0,(int)Math.Ceiling(f.width/Between)-1);
            foreach(var (d0,d1,y0,y1,drop) in Runs()){
                float deep=drop+board+(drop>0?.04f:.16f);
                Box(-half,-half+Cheek,d0,d1,y0,y1,deep,Timber.Beam,false);
                Box(half-Cheek,half,d0,d1,y0,y1,deep,Timber.Beam,false);
                float under=drop+board;
                for(int i=1;i<=middle;i++){
                    float at=-half+f.width*i/(middle+1);
                    Box(at-.04f,at+.04f,d0,d1,y0-under,y1-under,.14f,Timber.Beam,false);
                }
            }
        }
        // The rubber over the joint at the foot of a gangway, one half on each side of it, so that both halves go with what they lie on.
        internal static void Lap(Flight flight,Style style,Action<Block> to,bool deck)=>new FlightShape(flight,flight.Look(style),to).Apron(deck);
        void Apron(bool deck){
            const float thick=.02f,edge=.03f,reach=.2f,sunk=.03f;
            float side=half-.075f,slope=(f.high-f.low)/f.run;
            // Both ends run out thin, nobody stumbles over them.
            if(deck){
                Box(-side,side,-reach,edge-reach,f.low+.003f,f.low+thick,sunk,Timber.Rubber,true);
                Box(-side,side,edge-reach,.01f,f.low+thick,f.low+thick,sunk,Timber.Rubber,true);
                return;
            }
            float end=Math.Min(reach,f.run*.3f);
            float Top(float d,float over)=>f.low+slope*d+over;
            Box(-side,side,0,end-edge,Top(0,thick),Top(end-edge,thick),sunk,Timber.Rubber,true);
            Box(-side,side,end-edge,end,Top(end-edge,thick),Top(end,.003f),sunk,Timber.Rubber,true);
        }
        // Two steel girders carry a gangway. With rails they are as high as a rail, without them only their lower half is left.
        void Girders(){
            const float bar=.07f,high=1.05f,low=.06f;
            float slope=(f.high-f.low)/f.run,end=f.run-Flight.HingeGap;
            float Floor(float d)=>f.low+slope*d;
            foreach(int sign in new[]{-1,1}){
                float side=sign*(half-bar*.5f);
                void Bar(float size,float d0,float d1,float y0,float y1,float depth)=>
                    Box(side-size*.5f,side+size*.5f,d0,d1,Floor(d0)+y0,Floor(d1)+y1,depth,Timber.Side,false);
                Bar(bar,0,end,low,low,.2f);
                if(!s.rail)continue;
                Bar(bar,0,end,high,high,bar);
                int bays=Math.Max(1,(int)Math.Round(end/1.1f));float bay=end/bays;
                for(int i=0;i<=bays;i++){
                    float at=Mathf.Clamp(i*bay,bar*.5f,end-bar*.5f);
                    Box(side-.025f,side+.025f,at-.025f,at+.025f,Floor(at)+high-bar,Floor(at)+high-bar,high-bar-low,Timber.Side,false);
                    if(i<bays)Bar(.04f,i*bay,(i+1)*bay,i%2==0?low+.02f:high-.02f,i%2==0?high-.02f:low+.02f,.05f);
                }
            }
            // Under the floor between them, a beam at the top. The foot lies under the rubber.
            int across=Math.Max(1,(int)Math.Round(end/1.5f));
            for(int i=0;i<=across;i++){
                float at=Mathf.Clamp(end*i/across,.04f,end-.04f);
                Box(-half+bar,half-bar,at-.03f,at+.03f,Floor(at)-board-.005f,Floor(at)-board-.005f,.08f,Timber.Steel,true);
            }
            Box(-half+bar,half-bar,end-.1f,end,Floor(end-.1f)-board-.005f,Floor(end)-board-.005f,.12f,Timber.Steel,true);
        }
        // Width of one hinge. On a narrow gangway two of them still have to fit side by side.
        internal static float Hinge(float width)=>Math.Min(.64f,(width-.3f)*.5f);
        // Places of the hinges over the width of a gangway: about two metres from one to the next, never less than two of them.
        internal static List<float> Hinges(float width){
            float far=(width-Hinge(width))*.5f-.1f;
            int gaps=Math.Max(1,(int)Math.Round(far*2/2f));var places=new List<float>();
            for(int i=0;i<=gaps;i++)places.Add(-far+far*2*i/gaps);
            return places;
        }
        // The plates of the hinges that are bolted to the upper deck or to the shore. They stay when the gangway turns.
        internal static void Anchor(Flight flight,Style style,Action<Block> to)=>new FlightShape(flight,flight.Look(style),to).Leaves(true);
        // One half of every hinge: a plate with four bolts as far as the axle. The axle goes with the gangway.
        void Leaves(bool deck){
            const float thick=.02f,bolt=.025f;
            float slope=(f.high-f.low)/f.run,axle=f.Axle,begin=f.run-Flight.HingeGap,wide=Hinge(f.width);
            // The shortest gangways are hardly longer than a plate.
            float length=deck?.6f:Math.Min(.6f,begin*.8f);
            float Floor(float d)=>deck?f.high:f.low+slope*d;
            float near=deck?axle:begin-length,far=deck?f.run+length:axle;
            foreach(float side in Hinges(f.width)){
                Box(side-wide*.5f,side+wide*.5f,near,far,Floor(near)+thick,Floor(far)+thick,thick,Timber.Steel,false);
                foreach(float share in new[]{.25f,.75f})foreach(int sign in new[]{-1,0,1}){
                    float at=deck?f.run+length*share:begin-length*share,to=side+sign*wide*.36f;
                    Box(to-bolt,to+bolt,at-bolt,at+bolt,Floor(at-bolt)+thick+bolt,Floor(at+bolt)+thick+bolt,bolt,Timber.Steel,false);
                }
                if(!deck)Box(side-wide*.5f-.02f,side+wide*.5f+.02f,axle-.035f,axle+.035f,f.high+.035f,f.high+.035f,.07f,Timber.Steel,true);
            }
        }
        // Top of a post under the flight, sunk a little into the beams above it.
        float Under(float depth){
            foreach(var (d0,d1,y0,y1,drop) in Runs())
                if(depth<=d1)return Mathf.Lerp(y0,y1,(depth-d0)/(d1-d0))-drop-board-.05f;
            return f.high-board-.05f;
        }
        // Posts, rails and fillings over a floor line that may bend at the given depths.
        void Fence(float side,float from,float to,List<Vector2> bends,Func<float,float> floor,float foot){
            var breaks=new List<float>{from};
            if(bends!=null)foreach(var bend in bends)if(bend.x>breaks[breaks.Count-1]+Post&&bend.x<to-Post)breaks.Add(bend.x);
            breaks.Add(to);
            void Rail(float width,float height,float thick){
                for(int i=1;i<breaks.Count;i++)
                    Box(side-width*.5f,side+width*.5f,breaks[i-1],breaks[i],floor(breaks[i-1])+height+thick,floor(breaks[i])+height+thick,thick,Timber.Rail,false);
            }
            Rail(RailWidth,s.railHeight,RailDepth);
            if(s.railBar)Rail(.065f,s.railMid,.07f);
            float step=s.railStep>0?s.railStep:2f;
            float reach=Mathf.Clamp(s.railBaluster?(s.railPostStep>0?s.railPostStep:2.2f):step,.4f,3f);
            var posts=new List<float>();
            for(int i=1;i<breaks.Count;i++){
                // A post flush with the end of the sides would flicker against them.
                const float inset=Post*.5f+.01f;
                float a=i==1?breaks[0]+inset:breaks[i-1],b=i==breaks.Count-1?breaks[i]-inset:breaks[i];
                int count=Math.Max(1,(int)Math.Ceiling((b-a)/reach-.001f));
                for(int j=i==1?0:1;j<=count;j++)posts.Add(a+(b-a)*j/count);
            }
            void Upright(float at,float size,float bottom,float top)=>
                Box(side-size*.5f,side+size*.5f,at-size*.5f,at+size*.5f,floor(at)+top,floor(at)+top,top-bottom,Timber.Rail,false);
            foreach(float at in posts)Upright(at,Post,-foot,s.railHeight);
            for(int i=1;i<posts.Count;i++){
                float a=posts[i-1],b=posts[i],length=b-a;
                if(s.railBaluster){
                    int slats=Math.Max(1,(int)Math.Floor(length/Math.Max(.2f,step)));
                    for(int j=1;j<slats;j++)Upright(a+length*j/slats,.055f,.04f-foot,s.railHeight-.04f);
                }
                float mid=s.railMid+.07f,top=s.railHeight;
                void Bar(float d0,float d1,float y0,float y1)=>
                    Box(side-.0275f,side+.0275f,d0,d1,floor(d0)+y0,floor(d1)+y1,.055f,Timber.Rail,false);
                if(s.railCross){Bar(a,b,mid,top);Bar(a,b,top,mid);}
                if(s.railV){Bar(a,(a+b)*.5f,top,mid);Bar((a+b)*.5f,b,mid,top);}
            }
        }

        // The cut takes piles and beams away. New ones stand beside it and carry both the deck edge and the flight;
        // where the deck is too narrow for that, posts stand under the flight. piles are the ones the deck still has, new ones are added to them.
        internal static void Support(Flight flight,Style style,List<Vector2> ring,List<List<Vector2>> holes,List<Vector2> piles,
            Action<Vector2,float> pile,Action<Block> beam){
            if(flight.cut==null||!style.posts||flight.bare||flight.truss||flight.outside&&flight.run<Sliver)return;
            var shape=new FlightShape(flight,style,beam);
            var own=new List<(Vector2 at,int row)>();
            float radius=style.diameter*.5f,wide=TimberFrame.Width(style),deep=TimberFrame.Depth(style);
            float top=flight.high-style.thickness+.012f,half=shape.half,end=flight.run+RiserBoard;
            bool Free(List<Vector2> area)=>Join.Covers(ring,area)&&!Passage.Meets(area.ToArray(),holes);
            var stations=new List<float>();
            float first=Math.Min(Math.Max(style.rim,radius),flight.run*.5f);
            // Outside, a post keeps off the deck at one end and off the path at the other.
            float last=flight.outside?Math.Max(first,flight.run-radius):flight.run;
            float begin=flight.Start;
            // Every pad between two climbs has a post under its middle, the rest is shared evenly.
            var marks=new List<float>{first};
            for(int i=1;i+1<flight.pieces.Count;i++){
                var p=flight.pieces[i];float mid=(p.near+p.far)*.5f;
                if(p.pad&&mid>=marks[marks.Count-1]+Apart&&mid<=last-Apart)marks.Add(mid);
            }
            marks.Add(last);stations.Add(first);
            for(int k=1;k<marks.Count;k++){
                float from=marks[k-1],way=marks[k]-from;
                int bays=Math.Max(1,(int)Math.Ceiling(way/Mathf.Clamp(style.spacing,1,Bay)-.001f));
                for(int i=1;i<=bays;i++)stations.Add(from+way*i/bays);
            }
            // At the edge of the lower deck a post would stand half in its boards.
            if(flight.over>0)for(int i=0;i<stations.Count;i++)
                if(Math.Abs(stations[i]-flight.over)<radius+.02f)stations[i]=flight.over+radius+.02f<=flight.run?flight.over+radius+.02f:flight.over-radius-.02f;
            void Stand(int row,Vector2 at,float height){
                if(piles.Exists(q=>(q-at).sqrMagnitude<Apart*Apart))return;
                foreach(var (q,line) in own)if((q-at).magnitude<(line==row?Apart:style.diameter+.05f))return;
                own.Add((at,row));pile(at,height);
            }
            bool both=true;
            foreach(int sign in new[]{-1,1}){
                float near=sign*half,far=sign*(half+Math.Max(wide,radius*2));
                bool beside=Free(shape.Area(Math.Min(near,far),Math.Max(near,far),begin,end+wide));
                both&=beside;
                if(beside){
                    float a=near,b=sign*(half+wide);
                    shape.Box(Math.Min(a,b),Math.Max(a,b),begin,end+wide,top,top,deep,Timber.Beam,false);
                }
                foreach(float depth in stations){
                    if(beside&&depth>=begin)Stand(sign,flight.At(sign*(half+radius),depth),flight.high-style.thickness*.5f);
                    else Stand(sign,flight.At(sign*(half-radius),depth),shape.Under(depth));
                }
            }
            // The beam behind the top step closes the frame.
            if(both)shape.Box(-half,half,end,end+wide,top,top,deep,Timber.Beam,true);
            int inner=Math.Max(0,(int)Math.Ceiling(flight.width/Math.Max(1f,style.spacing)-.001f)-1);
            for(int i=1;i<=inner;i++)foreach(float depth in stations)
                Stand(i+1,flight.At(-half+flight.width*i/(inner+1),Math.Min(depth,flight.run-radius)),shape.Under(Math.Min(depth,flight.run-radius)));
            foreach(var (at,_) in own)piles.Add(at);
        }
    }
}

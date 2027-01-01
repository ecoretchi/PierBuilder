using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // A straight piece of a path or a sidewalk. Its ends are x, height and z of its middle line.
    internal struct Lane
    {
        internal Vector3 from,to;
        internal float width;
        internal bool sidewalk;
        // The game's lane this is a piece of, zero when there is none, and the places on its curve where the piece starts and ends.
        internal ulong id;
        internal float start,end;
        internal List<Vector2> Outline(){
            var a=new Vector2(from.x,from.z);var b=new Vector2(to.x,to.z);
            var u=(b-a).normalized;var n=new Vector2(-u.y,u.x)*(width*.5f);
            return new List<Vector2>{a-n,b-n,b+n,a+n};
        }
        // A curve as straight pieces that stay within a few centimetres of it.
        internal static List<Lane> Pieces(Func<float,Vector3> at,float width,bool sidewalk,ulong id=0){
            var pieces=new List<Lane>();
            void Add(float t0,float t1,int depth){
                var a=at(t0);var b=at(t1);bool bent=depth<2;
                if(depth<6)foreach(float t in new[]{.25f,.5f,.75f})bent|=(at(Mathf.Lerp(t0,t1,t))-Vector3.Lerp(a,b,t)).magnitude>.05f;
                if(bent&&depth<6){float middle=(t0+t1)*.5f;Add(t0,middle,depth+1);Add(middle,t1,depth+1);return;}
                if((new Vector2(b.x-a.x,b.z-a.z)).magnitude>.01f)pieces.Add(new Lane{from=a,to=b,width=width,sidewalk=sidewalk,id=id,start=t0,end=t1});
            }
            Add(0,1,0);
            return pieces;
        }
    }
    // Everything around a pier an exit can lead to or run into. Whatever is not known stays null.
    internal sealed class Site
    {
        internal Func<Vector2,float> ground;
        // Null while the water level is not known.
        internal Func<Vector2,bool?> dry;
        // Height of the water where it is not dry.
        internal Func<Vector2,float> water;
        internal List<Lane> lanes;
        // Outlines of carriageways, and of buildings and other things that cannot be walked through.
        internal List<List<Vector2>> roads,obstacles;
    }
    internal enum AimKind { None, Deck, Path, Sidewalk, Ground }
    // Where one exit leads.
    internal sealed class Aim
    {
        internal int part,entry;
        internal AimKind kind;
        // The contour on the other side, -1 for the rest.
        internal int neighbour=-1;
        // Middle of the exit on the edge, and the way out of the deck.
        internal Vector2 center,outward,target;
        internal float width;
        // Level metres from the edge to the target.
        internal float free;
        // Height of the target over the deck, below zero when it is lower.
        internal float delta;
        // The lane of the path the exit leads to, and the place on it.
        internal ulong lane;
        internal float curve;
        // The water level has to be known first.
        internal bool waiting;
        // Why nothing can be built here.
        internal string reason;
        internal Flight flight;
        // Whether the flight has something to put rails on, and whether they are there.
        internal bool railable,railed;
        // Whether the climb can lie on either contour, the share of it on the other one, and whether it is not where the player wants it.
        internal bool movable,displaced;
        internal float shift;
        // Stands where no flight fits. The exit still leads nowhere, so the reason stays.
        internal Ladder ladder;
        // Why there is no ladder, where one could be looked for.
        internal string unhung;
        internal Vector2 Along=>new Vector2(-outward.y,outward.x);
        internal Vector2 At(float side,float depth)=>center+new Vector2(-outward.y,outward.x)*side+outward*depth;
        internal List<Vector2> Box(float near,float far)=>new List<Vector2>{
            At(-width*.5f,near),At(width*.5f,near),At(width*.5f,far),At(-width*.5f,far)};
    }

    // Stairs appear by themselves where an exit is, and nowhere else. An exit on a side shared with a contour leads
    // to that contour, otherwise to the nearest path, sidewalk or contour straight ahead, otherwise down to dry land.
    // Nothing here is saved: the exits and the heights are, and the stairs follow from them.
    internal static partial class Stairs
    {
        // Higher than this nobody builds stairs by itself, and further than this no path is looked for.
        internal const float Most=5f,Reach=12f;
        // A bank a little lower than the first step is still walked onto.
        const float Sink=.3f;
        // The least floor in front of a deck that a path touches by a corner.
        const float Sliver=.1f;
        // Ramps made by themselves rise a metre over this many.
        internal const int Slope=5;

        internal static List<Link> Of(Plan plan,Site site=null)=>Of(plan,site,out _);
        // Middles of all exits.
        internal static List<Vector2> Exits(Plan plan)=>Exits(plan,out _);
        // reach: how far from each of them its way may go.
        internal static List<Vector2> Exits(Plan plan,out List<float> reach){
            plan.Ensure();var exits=new List<Vector2>();reach=new List<float>();
            foreach(var part in plan.parts){
                if(part.points.Count<3)continue;
                part.style.Ensure(part.points.Count);
                foreach(var entry in part.style.entries){var aim=new Aim();if(!Spot(part,entry,aim))continue;
                    exits.Add(aim.center);reach.Add(part.style.DoorWay(entry)==Way.Ramp?Incline.Long:Reach);}
            }
            return exits;
        }
        // Which exits lead to which place on a path. Water rises and falls, so the ways down to the land are left out.
        internal static string Paths(List<Aim> aims){
            var text=new System.Text.StringBuilder();
            foreach(var aim in aims){
                if(aim.kind!=AimKind.Path&&aim.kind!=AimKind.Sidewalk)continue;
                text.Append(aim.part).Append('.').Append(aim.entry);
                foreach(float value in new[]{aim.target.x,aim.target.y,aim.free,aim.delta})text.Append(' ').Append(Mathf.RoundToInt(value*50));
                text.Append(aim.flight==null?" level;":";");
            }
            return text.ToString();
        }
        // Tells one set of stairs from another.
        internal static string Text(List<Link> links){
            var text=new System.Text.StringBuilder();
            if(links!=null)foreach(var link in links){
                var f=link.flight;
                text.Append(link.partA).Append('>').Append(link.partB).Append(' ').Append(f.kind);
                foreach(float value in new[]{f.foot.x,f.foot.y,f.inward.x,f.inward.y,f.width,f.run,f.approach,f.low,f.high})
                    text.Append(' ').Append(Mathf.RoundToInt(value*100));
                if(f.rail>0)text.Append(" r").Append(f.rail);
                if(f.truss)text.Append(" g");
                if(f.shore!=null)foreach(var q in f.shore)text.Append(' ').Append(Mathf.RoundToInt(q.x*100)).Append(' ').Append(Mathf.RoundToInt(q.y*100));
                text.Append(';');
            }
            // Waves move the water a little all the time.
            foreach(var ladder in Ways.Of(links))text.Append('L').Append(ladder.part).Append(' ').Append(Mathf.RoundToInt(ladder.center.x*100))
                .Append(' ').Append(Mathf.RoundToInt(ladder.center.y*100)).Append(' ').Append(Mathf.RoundToInt(ladder.bottom*4)).Append(';');
            return text.ToString();
        }
        // An aim for every exit, in the order of the contours and of their exits.
        internal static List<Link> Of(Plan plan,Site site,out List<Aim> aims){
            plan.Ensure();
            var links=new Ways();var flights=new List<Flight>();var chosen=new List<Aim>();
            aims=new List<Aim>();
            for(int i=0;i<plan.parts.Count;i++){
                var part=plan.parts[i];
                if(part.points.Count<3)continue;
                part.style.Ensure(part.points.Count);
                for(int n=0;n<part.style.entries.Count;n++){
                    var entry=part.style.entries[n];
                    var aim=new Aim{part=i,entry=n};aims.Add(aim);
                    if(!Spot(part,entry,aim)){aim.reason="Сторона короче "+Flight.Metres(Flight.MinWidth);continue;}
                    // Next to another contour there is no way elsewhere, even when the stairs to it do not fit.
                    if(Asked(plan,aim)==Way.Ladder)chosen.Add(aim);else Lay(aim);
                }
            }
            // A ladder that was asked for keeps clear of the flights around it. Where it cannot stand, the exit gets what the mod would choose.
            foreach(var aim in chosen)Lay(aim);
            void Lay(Aim aim){
                int edge=plan.parts[aim.part].style.entries[aim.entry].edge;
                if(!Beside(plan,aim,edge,links,flights)){
                    if(Asked(plan,aim)==Way.Ladder){
                        aim.reason="Выбрана вертикальная лестница";
                        if(Hang(aim)||aim.waiting)return;
                        aim.reason=null;
                    }
                    bool across=Across(plan,aim,out var bank);
                    if(!Walk(plan,aim,edge,site,flights,across?bank.axis:Reach)&&!(across&&Bridge(plan,aim,edge,site,bank,links,flights)))Down(plan,aim,edge,site,flights);
                }
                if(aim.flight==null)return;
                // Two entrances may share a flight, then rails asked for by either are there.
                int asked=plan.parts[aim.part].style.entries[aim.entry].rail;
                if(asked>0)aim.flight.rail=aim.flight.rail==0?asked:Math.Min(aim.flight.rail,asked);
                if(flights.Contains(aim.flight))return;
                bool back=aim.flight.back;
                links.Add(new Link{partA=back?aim.neighbour:aim.part,partB=back?aim.part:aim.neighbour,flight=aim.flight});flights.Add(aim.flight);
            }
            // The way onto a pontoon has its rails unless the player takes them off, although the pontoon itself has none.
            foreach(var link in links)
                if(link.flight.rail==0&&(plan.parts[link.partA].floats||link.partB>=0&&plan.parts[link.partB].floats))link.flight.rail=1;
            foreach(var aim in aims){
                aim.railable=aim.flight!=null&&!aim.flight.bare&&aim.flight.kind!=FlightKind.Flat;
                aim.movable=aim.railable&&aim.neighbour>=0&&aim.flight.shore==null&&!aim.flight.truss;
                if(aim.movable){
                    float lower=aim.flight.Lower,asked=plan.parts[aim.part].style.entries[aim.entry].shift-1;
                    aim.shift=aim.delta<0?lower:1-lower;
                    // A few centimetres at the ends are left out on purpose.
                    aim.displaced=asked>=0&&Math.Abs(aim.shift-asked)*aim.flight.run>Flight.Bite+.01f;
                    if(asked>=0&&!aim.displaced)aim.shift=asked;
                }
                aim.railed=aim.railable&&aim.flight.Railed(plan.parts[links.Find(link=>link.flight==aim.flight).Owner].style);
            }
            // Ladders come after all the flights, so they never take the place of one.
            foreach(var aim in aims)if(aim.ladder==null)Hang(aim);
            bool Hang(Aim aim){
                var entry=plan.parts[aim.part].style.entries[aim.entry];
                aim.ladder=Ladder.At(aim,plan.Level(aim.part),site,Ladder.Length(entry),Asked(plan,aim)==Way.Ladder||entry.ladder>0,(box,level)=>Clear(plan,box,site)==null&&Lies(site,box,level,plan.Level(aim.part),null)==null
                    &&!flights.Exists(o=>Join.InteriorsOverlap(o.Body(),box))&&!links.ladders.Exists(o=>(o.center-aim.center).magnitude<Ladder.Wide));
                if(aim.ladder!=null)links.ladders.Add(aim.ladder);
                return aim.ladder!=null;
            }
            return links;
        }
        internal static bool Spot(Part part,Opening entry,Aim aim){
            var ring=part.style.Border(part.points);
            if(entry.edge<0||entry.edge>=ring.Count)return false;
            var a=ring[entry.edge];var span=ring[(entry.edge+1)%ring.Count]-a;float length=span.magnitude;
            aim.center=aim.target=a;
            if(length<Flight.MinWidth)return false;
            var along=span/length;aim.center=aim.target=a+along*part.style.Center(length,entry);
            aim.outward=Flight.Turn(ring)>0?new Vector2(along.y,-along.x):new Vector2(-along.y,along.x);
            aim.width=Math.Min(length,Math.Max(Flight.MinWidth,part.style.DoorWidth(entry)));
            return true;
        }
        static Way Asked(Plan plan,Aim aim){var look=plan.parts[aim.part].style;return look.DoorWay(look.entries[aim.entry]);}
        // What a flight should be. A ladder is no flight, so without it the mod decides.
        static Way Wish(Plan plan,Aim aim)=>Flying(Asked(plan,aim));
        static Way Flying(Way way)=>way==Way.Ladder?Way.Auto:way;
        static int Angle(Plan plan,Aim aim)=>Incline.Of(plan.parts[aim.part].style.entries[aim.entry]);
        // What is tried one after another. A ramp that was asked for gets steeper sooner than it gives way to steps.
        static List<float[]> Groups(float rise,Way wish,int angle){
            if(wish!=Way.Ramp)return new List<float[]>{Shapes(rise,wish)};
            var groups=Incline.Tries(angle).ConvertAll(slope=>new[]{slope});
            groups.Add(new[]{0f});return groups;
        }
        // The nearest entrance of the neighbour on the shared side.
        static Way Facing(Part next,int edge,Vector2 at,out int angle){
            var way=Way.Auto;angle=Incline.Rest;float best=float.MaxValue;
            next.style.Ensure(next.points.Count);
            foreach(var entry in next.style.entries){
                var there=new Aim();
                if(!Join.SameSide(next.points,edge,entry.edge)||!Spot(next,entry,there))continue;
                float d=(there.center-at).magnitude;
                if(d<best){best=d;way=Flying(next.style.DoorWay(entry));angle=Incline.Of(entry);}
            }
            return way;
        }
        // Shares of the climb on the lower deck, in the order they are tried. Where the player's place is too narrow, the nearest one that fits.
        static float[] Places(Part own,Part next,int edge,Aim aim,float width){
            float share=own.style.entries[aim.entry].shift-1;
            if(share<0){
                // The entrance of the other contour in this very place has the same stairs.
                float best=float.MaxValue;next.style.Ensure(next.points.Count);
                foreach(var entry in next.style.entries){
                    var there=new Aim();
                    if(entry.shift<1||!Join.SameSide(next.points,edge,entry.edge)||!Spot(next,entry,there))continue;
                    float d=(there.center-aim.center).magnitude;
                    if(d<best&&d<(there.width+width)*.5f){best=d;share=2-entry.shift;}
                }
            }
            if(share<0)return new[]{0f,1f};
            share=Mathf.Clamp01(share);
            float low=aim.delta<0?share:1-share;
            var places=new List<float>{0,.25f,.5f,.75f,1};
            places.Sort((a,b)=>{int by=Math.Abs(a-low).CompareTo(Math.Abs(b-low));return by!=0?by:a.CompareTo(b);});
            places.Remove(low);places.Insert(0,low);
            return places.ToArray();
        }
        // What stands at an exit, as the panel names it.
        internal static string Kind(Aim aim)=>
            aim?.ladder!=null?"ladder":aim==null||aim.reason!=null||aim.kind==AimKind.None?"none":
            aim.flight==null||aim.flight.bare||aim.flight.kind==FlightKind.Flat||Math.Abs(aim.delta)<=Flight.FlatRise+.0001f?"flat":
            aim.flight.kind==FlightKind.Ramp?"ramp":"stairs";
        static readonly float[] Whole={1};
        static readonly float[] Shares={1,.9f,.8f,.7f,.6f,.5f,.4f,.3f},Shifts={0,.5f,-.5f,1,-1};
        // The contour on the other side of an exit. True when there is one.
        static bool Beside(Plan plan,Aim aim,int edge,List<Link> links,List<Flight> others){
            int part=aim.part;var own=plan.parts[part];
            for(int j=0;j<plan.parts.Count;j++){
                var next=plan.parts[j];
                if(j==part||next.points.Count<3)continue;
                for(int k=0;k<next.points.Count;k++){
                    // The side of the neighbour as a whole, or the stairs would be no wider than the piece between two of its points.
                    if(!Contact.Find(own.points,edge,plan.Level(part),next.points,k,plan.Level(j),out _))continue;
                    var sides=Join.Whole(next.points,k,out int whole0);
                    if(!Contact.Find(own.points,edge,plan.Level(part),sides,whole0,plan.Level(j),out var contact))continue;
                    var span=contact.to-contact.from;float length=span.magnitude,at=Vector2.Dot(aim.center-contact.from,span)/length;
                    if(at<0||at>length)continue;
                    aim.kind=AimKind.Deck;aim.neighbour=j;aim.delta=contact.delta;
                    // One surface, there is nothing to climb.
                    if(plan.Flush(part,j))return true;
                    if(Math.Abs(contact.delta)>Most){aim.reason=High;return true;}
                    float width=Math.Max(Flight.MinWidth,Math.Min(own.style.DoorWidth(own.style.entries[aim.entry]),length));
                    // An exit of the other contour may already have made the stairs in this very place.
                    foreach(var link in links){
                        if(link.partA!=j||link.partB!=part)continue;
                        link.flight.Opening(out var from0,out var to0);
                        if(((from0+to0)*.5f-aim.center).magnitude<(link.flight.width+width)*.5f){aim.flight=link.flight;return true;}
                    }
                    // The upper contour's own edge measures the place.
                    bool b=contact.upper==Upper.B;
                    var ring=b?sides:own.points;int side=b?whole0:edge;
                    var from=ring[side];var whole=ring[(side+1)%ring.Count]-from;
                    float seat=Vector2.Dot(aim.center-from,whole)/whole.sqrMagnitude;
                    // Into the upper deck, and where that is too narrow, out onto the lower one.
                    // A walkway that meets the contour at a slant has no room for its whole width, so narrower ones
                    // are tried too, anywhere within the exit.
                    // The choice of the player comes first, and steps where a ramp has no room.
                    var wish=Wish(plan,aim);int angle=Angle(plan,aim);if(wish==Way.Auto)wish=Facing(next,k,aim.center,out angle);
                    if(wish==Way.Ramp&&Math.Abs(contact.delta)<=Flight.FlatRise+.0001f)wish=Way.Auto;
                    var places=Places(own,next,k,aim,width);
                    // Down to a pontoon a gangway takes the place of a ramp, all of it on the lower deck. A place chosen by the player waits for steps.
                    bool hung=(own.floats||next.floats)&&Math.Abs(contact.delta)>Flight.FlatRise+.0001f&&(wish==Way.Ramp||wish==Way.Auto&&Math.Abs(contact.delta)>Flight.StairRise+.0001f);
                    var ways=new List<(Way way,bool truss,float slope)>();
                    if(hung)ways.Add((Way.Ramp,true,Slope));
                    if(wish!=Way.Ramp)ways.Add((wish,false,Slope));
                    else{
                        foreach(float slope in Incline.Tries(angle))ways.Add((Way.Ramp,false,slope));
                        ways.Add((Way.Steps,false,Slope));
                    }
                    foreach(var (way,truss,slope) in ways)foreach(float share in Shares){
                        float slim=Math.Max(Flight.MinWidth,width*share),spare=(width-slim)*.5f/whole.magnitude;
                        foreach(float shift in Shifts){
                            if(shift!=0&&spare<.0001f)break;
                            foreach(float place in truss?Whole:places){
                                aim.flight=Flight.Create(own.points,edge,plan.Level(part),sides,whole0,plan.Level(j),way,slim,out var why,others,seat+spare*shift,false,slope,place,truss);
                                if(aim.flight!=null){aim.flight.contact.edgeB=k;aim.reason=null;return true;}
                                aim.reason=aim.reason??why;
                            }
                        }
                        if(slim<=Flight.MinWidth)break;
                    }
                    return true;
                }
            }
            return false;
        }
        const string High="Перепад больше 5 м",Blocked="Путь перекрыт",Crossing="Путь идёт через дорогу",Unknown="Высота берега неизвестна",
            NoFloor="За выходом на настиле нет места для площадки";

        // The nearest path or sidewalk straight ahead that can be reached.
        static bool Walk(Plan plan,Aim aim,int edge,Site site,List<Flight> others,float most){
            if(site?.lanes==null)return false;
            var found=new List<(float free,float axis,float far,Lane lane,float level)>();
            foreach(var lane in site.lanes)
                if(Ahead(aim,lane,out float free,out float axis,out float far,out float level)&&free<=most)found.Add((free,axis,far,lane,level));
            found.Sort((a,b)=>a.free.CompareTo(b.free));
            foreach(var (free,axis,far,lane,level) in found){
                var target=aim.At(0,axis);
                Flight flight=null;
                string why=Within(site.roads,target)?Crossing:Within(site.obstacles,target)?Blocked:Lead(plan,aim,edge,site,others,lane,free,axis,far,level,out flight);
                if(why!=null){aim.reason=aim.reason??why;continue;}
                aim.kind=lane.sidewalk?AimKind.Sidewalk:AimKind.Path;aim.flight=flight;
                aim.target=target;aim.free=free;aim.delta=level-plan.Level(aim.part);aim.reason=null;
                var a=new Vector2(lane.from.x,lane.from.z);var span=new Vector2(lane.to.x,lane.to.z)-a;
                aim.lane=lane.id;aim.curve=Mathf.Lerp(lane.start,lane.end,Vector2.Dot(target-a,span)/span.sqrMagnitude);
                return true;
            }
            return false;
        }
        // The flight to a path: it keeps its own length and the floor goes on level from its end.
        static string Lead(Plan plan,Aim aim,int edge,Site site,List<Flight> others,Lane lane,float free,float axis,float far,float level,out Flight flight){
            flight=null;
            float deck=plan.Level(aim.part),rise=Math.Abs(level-deck);
            if(rise>Most+.001f)return High;
            if(!Room(plan,aim))return NoFloor;
            string Close(Flight way,float gap){
                way.wedge=Corner(aim,lane,gap);
                return Overlap(plan,aim,site,lane,way,level);
            }
            if(rise<=Flight.FlatRise+.0001f){
                string shut=Clear(plan,aim.Box(0,Math.Max(free,Sliver)),site);
                if(shut!=null)return shut;
                // A strip that touches the deck all along the exit needs no floor, only the walk through the exit.
                // One that touches it by a corner leaves a gap beside, and that is floored.
                bool bare=free<Join.Touch&&(axis<Join.Touch||Corner(aim,lane,free)==null);
                free=Math.Max(free,Sliver);
                var floor=Flight.Level(edge,aim.center,aim.Along,aim.outward,aim.width,deck,level,free);
                shut=Meets(floor,others);
                floor.bare=bare;
                shut=shut??Close(floor,free);
                if(shut==null)flight=floor;
                return shut;
            }
            var wish=Wish(plan,aim);
            if(plan.parts[aim.part].floats&&wish!=Way.Steps&&Span(plan,aim,edge,site,others,lane,free,far,level,Close,out flight)==null)return null;
            // Each angle is tried before the path and inside the pier.
            string why=null;
            foreach(var shapes in Groups(rise,wish,Angle(plan,aim))){
                string no=Climb(plan,aim,edge,site,others,lane,free,far,level,shapes,Close,out flight);
                if(no==null)return null;
                why=no;
            }
            return why;
        }
        // Metres a gangway has to stand on the lower deck when the way past the edge is too short for it. Null when that deck is the upper one.
        static float? Lap(float deck,float end,float free){
            float more=Math.Abs(end-deck)*Flight.Steep-free;
            return more<=.001f?0:end>deck?Math.Max(more,.3f):(float?)null;
        }
        static bool Stood(Plan plan,Aim aim,float onto){
            var part=plan.parts[aim.part];
            return onto<=0||Join.Covers(part.style.Border(part.points),aim.Box(-onto-Flight.Clear,-Join.Touch));
        }
        static readonly float[] Narrower={1,.8f,.6f,.4f};
        // A gangway from a pontoon to a path.
        static string Span(Plan plan,Aim aim,int edge,Site site,List<Flight> others,Lane lane,float free,float far,float level,Func<Flight,float,string> close,out Flight flight){
            flight=null;float deck=plan.Level(aim.part),whole=aim.width;string why=null;
            foreach(float share in Narrower){
                aim.width=Math.Max(Math.Min(whole,Flight.MinWidth),whole*share);
                if(share<1&&!Ahead(aim,lane,out free,out _,out far,out _))continue;
                if(free+Flight.Clear>far+.001f){why=why??"На тропе нет места для трапа";continue;}
                if(!(Lap(deck,level,free) is float onto)||!Stood(plan,aim,onto)){why=why??"Трап не помещается";continue;}
                var trial=Flight.Gangway(edge,aim.center,aim.Along,aim.outward,aim.width,deck,level,onto,free);
                string no=Clear(plan,aim.Box(0,free+Flight.Clear),site)??(free<Join.Touch?null:Lies(site,aim.Box(0,free),trial.low,trial.high,lane))??Meets(trial,others)??close(trial,free);
                if(no!=null){why=why??no;continue;}
                flight=trial;return null;
            }
            aim.width=whole;
            return why;
        }
        // A gangway from a pontoon to the nearest dry and even land straight ahead, which may be higher than the pontoon.
        static string Ashore(Plan plan,Aim aim,int edge,Site site,List<Flight> others){
            float deck=plan.Level(aim.part),whole=aim.width;string why=null;
            foreach(float share in Narrower){
                aim.width=Math.Max(Math.Min(whole,Flight.MinWidth),whole*share);
                for(float free=.25f;free<=Reach;free+=.25f){
                    bool good=true;float land=site.ground(aim.At(0,free));
                    foreach(float depth in new[]{free,free+Flight.Clear})foreach(float side in new[]{-.5f,0,.5f}){
                        if(!good)break;
                        var q=aim.At(aim.width*side,depth);var dry=site.dry(q);float ground=site.ground(q);
                        if(dry==null){aim.waiting=true;aim.width=whole;return "Уровень воды ещё неизвестен";}
                        if(dry==false){good=false;continue;}
                        if(!(Math.Abs(ground-land)<=Sink)){good=false;why=why??"Берег перед выходом слишком крутой";}
                    }
                    if(!good)continue;
                    if(Math.Abs(land-deck)>Most+.001f){why=why??High;continue;}
                    float? onto=Math.Abs(land-deck)<=Flight.FlatRise+.0001f?0:Lap(deck,land,free);
                    if(!(onto is float on)||!Stood(plan,aim,on)){why=why??"Трап до берега не помещается на понтоне";continue;}
                    var trial=Flight.Gangway(edge,aim.center,aim.Along,aim.outward,aim.width,deck,land,on,free);
                    string no=Stand(plan,aim,site,others,trial,land);
                    if(no==null)return null;
                    why=why??no;
                }
            }
            aim.width=whole;
            return why??"Под выходом вода";
        }
        // Before the path when there is room, else inside the pier.
        static string Climb(Plan plan,Aim aim,int edge,Site site,List<Flight> others,Lane lane,float free,float far,float level,float[] shapes,Func<Flight,float,string> close,out Flight flight){
            flight=null;string why=null;float deck=plan.Level(aim.part);
            foreach(float steepness in shapes){
                var trial=Flight.Out(edge,aim.center,aim.Along,aim.outward,aim.width,deck,level,steepness,free);
                // The steps end before the path begins, the floor after them may lie on the path.
                float need=trial.Steps+Flight.Clear;
                if(trial.Steps>free+.001f||need>far+.001f){why="До тропы "+Flight.Metres(free)+", для перехода нужно "+Flight.Metres(trial.Steps);continue;}
                why=Clear(plan,aim.Box(0,Math.Max(free,need)),site)??Lies(site,aim.Box(0,trial.Steps),trial.low,trial.high,lane)??Meets(trial,others)??close(trial,free);
                if(why!=null)continue;
                flight=trial;return null;
            }
            // Never over the path: where there is no room before it, the climb goes back into the pier and ends at its edge.
            float whole=aim.width;var ring=plan.parts[aim.part];var border=ring.style.Border(ring.points);
            foreach(float steepness in shapes)foreach(float share in new[]{1,.85f,.7f,.55f}){
                aim.width=Math.Max(Math.Min(whole,Flight.MinWidth),whole*share);
                if(!Ahead(aim,lane,out float gap,out _,out _,out _))continue;
                var trial=Flight.Into(edge,aim.center,aim.Along,aim.outward,aim.width,deck,level,steepness,gap);
                float need=trial.Steps+Flight.Clear;
                if(!Join.Covers(border,aim.Box(-need,-Join.Touch))){why="Для перехода внутри пирса нужно "+Flight.Metres(need);continue;}
                why=Clear(plan,aim.Box(0,Math.Max(gap,Sliver)),site)??Meets(trial,others)??close(trial,gap);
                if(why!=null)continue;
                flight=trial;return null;
            }
            aim.width=whole;
            return why;
        }
        // Steps on a path that is not the one they lead to. A bridge high above or a path deep below is not in the way.
        static string Lies(Site site,List<Vector2> area,float low,float high,Lane? to){
            if(site?.lanes==null)return null;
            foreach(var lane in site.lanes){
                if(to is Lane own&&(own.id!=0?own.id==lane.id:own.from==lane.from&&own.to==lane.to))continue;
                if(Math.Min(lane.from.y,lane.to.y)>high+2.5f||Math.Max(lane.from.y,lane.to.y)<low-1.5f)continue;
                if(Join.InteriorsOverlap(area,lane.Outline()))return "Ступени легли бы на тропу";
            }
            return null;
        }
        // An area that only touches a path is joined to it by nobody, so the walk goes on past the outer end of an exit:
        // this far from the edge or from the end of the floor, and at least Onto inside a path that lies further.
        internal const float Over=1f,Onto=.2f;
        // A path is never walked over right up to its far side, the road starts there.
        const float Kerb=.1f;
        // The end of the walk outside. Where water, a road or a wall is too close it goes less far, at first aside from the axis.
        // lane is null for an exit to the land, which always gets at least the floor it stands on.
        static string Overlap(Plan plan,Aim aim,Site site,Lane? lane,Flight flight,float level){
            var strips=new List<List<Vector2>>();
            if(lane is Lane path){
                strips.Add(path.Outline());
                // The other pieces of a path that bends in front of the exit, and the wedges that open between them on the outer side.
                if(path.id!=0){
                    var pieces=site.lanes.FindAll(other=>other.id==path.id);
                    foreach(var piece in pieces){
                        var ring=piece.Outline();
                        if(piece.start!=path.start||piece.end!=path.end)strips.Add(ring);
                        foreach(var next in pieces){
                            if(next.start!=piece.end)continue;
                            var after=next.Outline();var joint=new Vector2(next.from.x,next.from.z);
                            strips.Add(new List<Vector2>{joint,ring[1],after[0]});strips.Add(new List<Vector2>{joint,ring[2],after[3]});
                        }
                    }
                }
            }
            // Dry land at the height of the floor's end.
            bool Land(Vector2 q){
                if(site.ground==null||site.dry==null||site.dry(q)!=true)return false;
                return Math.Abs(site.ground(q)-level)<=Sink;
            }
            string why=null;float half=flight.width*.5f-Walkway.Side;
            foreach(bool whole in new[]{true,false})foreach(float share in new[]{1,.75f,.5f,.25f,.1f,.05f}){
                var tip=Tip(aim,strips,flight.bare?0:flight.Beyond,half,share,whole,Land);
                var area=new List<Vector2>(tip);
                area.Add(aim.At(half,0));area.Add(aim.At(-half,0));
                string shut=Clear(plan,area,site);
                if(shut==null){flight.tip=tip;return null;}
                why=why??shut;
            }
            return why;
        }
        // Goes across the exit from its one side to the other. Where there is neither a path nor good land it stays at the floor.
        static List<Vector2> Tip(Aim aim,List<List<Vector2>> strips,float floor,float half,float share,bool whole,Func<Vector2,bool> land){
            var shapes=strips.ConvertAll(ring=>ring.ConvertAll(p=>new Vector2(Vector2.Dot(p-aim.center,aim.Along),Vector2.Dot(p-aim.center,aim.outward))));
            // The near and the far side of the nearest strip. Pieces of a bend that follow one another are one strip.
            bool Near(float side,out float near,out float far){
                near=far=0;
                var spans=new List<Vector2>();
                foreach(var shape in shapes){
                    float low=float.MaxValue,high=float.MinValue;
                    for(int i=0;i<shape.Count;i++){
                        var a=shape[i];var b=shape[(i+1)%shape.Count];
                        if(a.x>side==b.x>side)continue;
                        float y=a.y+(b.y-a.y)*(side-a.x)/(b.x-a.x);
                        low=Math.Min(low,y);high=Math.Max(high,y);
                    }
                    if(high>Math.Max(0,low))spans.Add(new Vector2(Math.Max(0,low),high));
                }
                if(spans.Count==0)return false;
                spans.Sort((x,y)=>x.x.CompareTo(y.x));
                near=spans[0].x;far=spans[0].y;
                foreach(var span in spans)if(span.x<=far+.02f)far=Math.Max(far,span.y);
                return true;
            }
            float Depth(float near,float far)=>Math.Min(near+Math.Max((far-near)*.5f,far-near-Kerb),Math.Max(near+Onto*share,floor+Over*share));
            const float Hair=.0005f;
            // The rest of an exit in a tight place goes no further than its axis.
            float most=!whole&&Near(0,out float n,out float f)?Depth(n,f):float.MaxValue;
            var stops=new List<float>{-half,half};
            foreach(var shape in shapes)foreach(var p in shape)if(Math.Abs(p.x)<half-.02f)stops.Add(p.x);
            stops.Sort();
            var line=new List<Vector2>();
            for(int i=1;i<stops.Count;i++){
                float a=stops[i-1],b=stops[i];
                if(b-a<.004f)continue;
                float y0=floor,y1=floor;
                if(Near(a+Hair,out float n0,out float f0)&Near(b-Hair,out float n1,out float f1)){y0=Depth(n0,f0);y1=Depth(n1,f1);}
                else{
                    // As far as all of the land is good.
                    bool good=true;
                    for(int m=1;m<=10&&good;m++){
                        float end=floor+Over*share*m*.1f;
                        for(int k=0;k<=4&&good;k++)good=land(aim.At(Mathf.Lerp(a,b,k/4f),end));
                        if(good)y0=y1=end;
                    }
                }
                y0=Math.Min(y0,most);y1=Math.Min(y1,most);
                if(line.Count>0&&Math.Abs(line[line.Count-1].y-y0)<.15f)line[line.Count-1]=new Vector2(line[line.Count-1].x,Math.Min(line[line.Count-1].y,y0));
                else line.Add(new Vector2(a,y0));
                line.Add(new Vector2(b,y1));
            }
            for(int i=line.Count-2;i>0;i--){
                var a=line[i-1];var span=line[i+1]-a;
                if(Math.Abs((line[i].x-a.x)*span.y-(line[i].y-a.y)*span.x)<.01f*span.magnitude)line.RemoveAt(i);
            }
            return line.ConvertAll(p=>aim.At(p.x,p.y));
        }
        // What is left between the square end of the floor and a path that runs aslant. Null when they meet squarely or the path ends right here.
        static List<Vector2> Corner(Aim aim,Lane lane,float free){
            var strip=lane.Outline();float half=aim.width*.5f;
            if(!Side(aim,strip,-half+.001f,out float left)||!Side(aim,strip,half-.001f,out float right))return null;
            float most=Math.Max(left,right),least=Math.Min(left,right);
            // The nearest point may be the end of the strip and not its side, then there is no straight edge to follow.
            if(most-free<.03f||least-free>.03f)return null;
            return left>right?new List<Vector2>{aim.At(-half,free),aim.At(half,free),aim.At(-half,left)}:
                new List<Vector2>{aim.At(-half,free),aim.At(half,free),aim.At(half,right)};
        }
        static bool Side(Aim aim,List<Vector2> strip,float side,out float depth){
            var moved=new Aim{center=aim.At(side,0),outward=aim.outward};
            return Nearest(moved,strip,0,out depth,out _);
        }
        // Above the limit for steps a ramp is tried first. The last shape is the shortest one, so its refusal tells the least that would do.
        static float[] Shapes(float rise,Way wish)=>wish==Way.Auto&&rise>Flight.StairRise+.0001f?new[]{Slope,0f}:new[]{0f};
        static string Meets(Flight flight,List<Flight> others)=>
            others.Exists(o=>Join.InteriorsOverlap(o.Body(),flight.zone)||Join.InteriorsOverlap(flight.Body(),o.zone)||Join.InteriorsOverlap(flight.Body(),o.Body()))?"Проход пересекается с соседним":null;
        // Free floor on the deck right inside the exit.
        static bool Room(Plan plan,Aim aim){
            var part=plan.parts[aim.part];
            return Join.Covers(part.style.Border(part.points),aim.Box(-Flight.Clear,-Join.Touch));
        }
        // The axis of the exit has to meet the strip. free is measured where the exit first touches it anywhere across its width.
        static bool Ahead(Aim aim,Lane lane,out float free,out float axis,out float far,out float level){
            free=axis=far=level=0;
            var a=new Vector2(lane.from.x,lane.from.z);var span=new Vector2(lane.to.x,lane.to.z)-a;
            float length=span.magnitude,half=lane.width*.5f;
            if(length<.01f||half<=0)return false;
            var u=span/length;var strip=lane.Outline();
            if(!Nearest(aim,strip,0,out axis,out far)||!Nearest(aim,strip,aim.width*.5f,out free,out _))return false;
            var target=aim.At(0,axis);
            level=Mathf.Lerp(lane.from.y,lane.to.y,Vector2.Dot(target-a,u)/length);
            return !float.IsNaN(level);
        }
        // The least and the greatest distance ahead at which a strip this wide on either side of the axis meets a convex shape.
        static bool Nearest(Aim aim,List<Vector2> shape,float half,out float depth,out float far){
            var cut=shape.ConvertAll(p=>new Vector2(Vector2.Dot(p-aim.center,new Vector2(-aim.outward.y,aim.outward.x)),Vector2.Dot(p-aim.center,aim.outward)));
            // Half a millimetre keeps the axis itself from falling between two points.
            half=Math.Max(half,.0005f);
            cut=Keep(cut,p=>p.x+half);cut=Keep(cut,p=>half-p.x);cut=Keep(cut,p=>p.y);
            depth=float.MaxValue;far=0;
            foreach(var p in cut){depth=Math.Min(depth,p.y);far=Math.Max(far,p.y);}
            return cut.Count>0;
        }
        static List<Vector2> Keep(List<Vector2> ring,Func<Vector2,float> side){
            var left=new List<Vector2>();
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var b=ring[(i+1)%ring.Count];float x=side(a),y=side(b);
                if(x>=0)left.Add(a);
                if(x>=0!=y>=0)left.Add(a+(b-a)*(x/(x-y)));
            }
            return left;
        }
        static bool Within(List<List<Vector2>> shapes,Vector2 point){
            if(shapes!=null)foreach(var shape in shapes)if(Picking.Contains(shape,point))return true;
            return false;
        }
        // Not over a road, not through anything that stands there and not through a contour, whatever its height.
        static string Clear(Plan plan,List<Vector2> area,Site site){
            if(site?.roads!=null)foreach(var road in site.roads)if(Join.InteriorsOverlap(area,road))return Crossing;
            if(site?.obstacles!=null)foreach(var item in site.obstacles)if(Join.InteriorsOverlap(area,item))return Blocked;
            foreach(var part in plan.parts)if(Join.InteriorsOverlap(area,part.points))return Blocked;
            return null;
        }
        // Down to the land, when all of the floor in front of the stairs is dry.
        static void Down(Plan plan,Aim aim,int edge,Site site,List<Flight> others){
            bool floats=plan.parts[aim.part].floats&&site?.ground!=null&&site.dry!=null&&Room(plan,aim),steps=floats&&Wish(plan,aim)==Way.Steps;
            if(floats&&!steps&&Ashore(plan,aim,edge,site,others)==null)return;
            string why=Descend(plan,aim,edge,site,others);
            if(why!=null&&steps&&Ashore(plan,aim,edge,site,others)==null)return;
            if(why!=null)aim.reason=aim.reason??why;
        }
        static string Descend(Plan plan,Aim aim,int edge,Site site,List<Flight> others){
            if(site?.ground==null||site.dry==null)return "Рядом нет настила, тропы или берега";
            float deck=plan.Level(aim.part),near=site.ground(aim.center);
            if(float.IsNaN(near))return Unknown;
            if(!Room(plan,aim))return NoFloor;
            if(near>deck+Flight.FlatRise)return "Берег выше настила";
            string why;
            if(near>=deck-Flight.FlatRise){
                // Nothing is built, people just walk on.
                var floor=Flight.Level(edge,aim.center,aim.Along,aim.outward,aim.width,deck,near,Sliver);floor.bare=true;
                why=Stand(plan,aim,site,others,floor,near);
            }
            else{
                var wish=Wish(plan,aim);
                why=Land(aim,edge,site,deck,0,Reach,Flight.FlatRise,out var steps);
                if(why!=null)return why;
                // A long ramp needs a long beach, steps take over where there is none.
                bool asked=wish==Way.Ramp;float least=asked?Flight.FlatRise:Flight.StairRise;
                if(wish!=Way.Steps&&deck-steps.low>least+.0001f)
                    foreach(float slope in asked?Incline.Tries(Angle(plan,aim)):new List<float>{Slope})
                        if(Land(aim,edge,site,deck,slope,asked?Incline.Long:Reach,least,out var ramp)==null&&Stand(plan,aim,site,others,ramp,ramp.low)==null)return null;
                why=Stand(plan,aim,site,others,steps,steps.low);
            }
            return why;
        }
        // The further a flight goes, the lower it gets. The first length that reaches the land will do.
        static string Land(Aim aim,int edge,Site site,float deck,float steepness,float most,float least,out Flight flight){
            flight=null;
            for(float rise=least+.01f;;rise=Math.Min(rise+.02f,Most)){
                var trial=Flight.Out(edge,aim.center,aim.Along,aim.outward,aim.width,deck,deck-rise,steepness);
                if(steepness>0&&trial.run>most)return "Пандус длиннее "+Flight.Metres(most);
                float land=site.ground(trial.foot),low=land;
                foreach(float side in new[]{-.5f,.5f})low=Math.Min(low,site.ground(trial.At(aim.width*side,0)));
                if(float.IsNaN(land)||float.IsNaN(low))return Unknown;
                if(land>deck-least)return "Берег поднимается выше ступеней";
                low=Math.Max(low,land-Sink);
                if(low>=deck-rise-.001f){flight=trial;return null;}
                if(rise>=Most)return High;
            }
        }
        // Dry and free floor for a flight, or for a level way out when there is none.
        static string Stand(Plan plan,Aim aim,Site site,List<Flight> others,Flight flight,float low){
            float run=flight?.Beyond??0;
            foreach(float depth in new[]{run,run+Flight.Clear*.5f,run+Flight.Clear})foreach(float side in new[]{-.5f,0,.5f}){
                var dry=site.dry(aim.At(aim.width*side,depth));
                if(dry==null){aim.waiting=true;return "Уровень воды ещё неизвестен";}
                if(dry==false)return "Под выходом вода";
            }
            string why=Clear(plan,aim.Box(0,run+Flight.Clear),site)??(flight==null?null:Meets(flight,others));
            if(why==null&&flight!=null&&!flight.bare)why=Lies(site,aim.Box(0,run),flight.low,flight.high,null);
            if(why==null&&flight!=null)why=Overlap(plan,aim,site,null,flight,low);
            if(why!=null)return why;
            aim.kind=AimKind.Ground;aim.flight=flight;aim.free=run;aim.delta=low-plan.Level(aim.part);aim.target=aim.At(0,run);
            aim.reason=null;aim.waiting=false;
            return null;
        }
    }
}

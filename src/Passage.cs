using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // A flight between two parts of one plan, or from a part to a path or the ground, and then partB is -1. Deck, rails, furniture and later boats all read their gaps from here.
    internal struct Link
    {
        internal int partA,partB;
        internal Flight flight;
        internal int Upper=>flight.UpperIsB?partB:partA;
        // The part its lower end lies on, -1 on a path or on the land.
        internal int Foot=>flight.UpperIsB?partA:partB;
        // The part whose wood the flight is made of.
        internal int Owner=>Upper<0||flight.shore!=null?partA:Upper;
    }

    internal static class Passage
    {
        const float Slack=.002f;
        // Rails end in a post centred on the end, so they stop half a post earlier and leave the opening to the handrail.
        const float Beside=FlightShape.Post*.5f;

        internal static List<List<Vector2>> Holes(List<Link> links,int part){
            var holes=new List<List<Vector2>>();
            if(links!=null)foreach(var link in links)
                if(link.flight!=null&&link.flight.cut!=null&&!link.flight.outside&&link.Upper==part)holes.Add(link.flight.cut);
            return holes;
        }
        // Metres of the deck left beside a flight at this depth, up to Strip.
        internal static float Left(Flight f,List<Vector2> ring,int sign,float depth){
            const int steps=30;
            for(int i=1;i<=steps;i++)if(!Picking.Contains(ring,f.At(sign*(f.width*.5f+Strip*i/steps),depth)))return Strip*(i-1)/steps;
            return Strip;
        }
        // Depths between which the deck beside a climb cut into it is narrower than Strip. Nobody walks there, and its rail would stand
        // right beside the handrail of the climb, so that piece goes with its rail. Both are zero when nothing goes.
        internal static Vector2 Narrow(Flight f,List<Vector2> ring,int sign){
            if(f==null||f.cut==null||f.outside||f.truss||ring==null||ring.Count<3)return Vector2.zero;
            float start=f.Start,length=f.run-start,from=-1,to=-1;bool any=false;
            if(length<.4f)return Vector2.zero;
            int steps=Math.Max(2,(int)Math.Ceiling(length/.1f));float one=length/steps;
            for(int i=0;i<steps;i++){
                float left=Left(f,ring,sign,start+one*(i+.5f));
                if(left>=Strip){if(from>=0)break;continue;}
                any|=left>.03f;
                if(from<0)from=start+one*i;
                to=start+one*(i+1);
            }
            return any&&to-from>=.4f?new Vector2(from,to):Vector2.zero;
        }
        // Those pieces as holes in the upper deck. Past its edge there is nothing, so they may reach over it.
        internal static List<List<Vector2>> Ledges(List<Link> links,int part,List<Vector2> ring){
            var holes=new List<List<Vector2>>();
            if(links!=null)foreach(var link in links){
                if(link.flight==null||link.Upper!=part)continue;
                foreach(int sign in new[]{-1,1}){
                    var f=link.flight;var d=Narrow(f,ring,sign);
                    if(d.y<=d.x)continue;
                    float near=sign*f.width*.5f,far=sign*(f.width*.5f+Strip+.5f);
                    holes.Add(new List<Vector2>{f.At(near,d.x),f.At(far,d.x),f.At(far,d.y),f.At(near,d.y)});
                }
            }
            return holes;
        }
        // A strip of a deck beside the steps that is narrower than this goes together with the floor in their place.
        internal const float Strip=.6f;
        // Holes in the lower of two decks that touch, under the steps or the ramp that stand on it: nobody walks there, and the boards
        // would show through the steps. A gangway lies on its deck, and one that leaves the pier has no deck to cut.
        internal static List<List<Vector2>> Under(List<Link> links,int part,List<Vector2> ring){
            var holes=new List<List<Vector2>>();
            if(links!=null)foreach(var link in links){
                var f=link.flight;
                if(f==null||f.cut==null||f.truss||f.shore!=null||link.partB<0||link.partA!=part&&link.partB!=part||link.Upper==part)continue;
                float far=f.Lower*f.run,half=f.width*.5f;
                if(far<Flight.Bite)continue;
                // Past the edge there is nothing of this deck, so the hole may reach over it.
                float Side(int sign){
                    foreach(float share in new[]{.1f,.5f,.9f})if(Picking.Contains(ring,f.At(sign*(half+Strip),far*share)))return half;
                    return half+Strip+.5f;
                }
                float left=Side(-1),right=Side(1);
                holes.Add(new List<Vector2>{f.At(-left,0),f.At(right,0),f.At(right,far+.2f),f.At(-left,far+.2f)});
            }
            return holes;
        }
        // Floor that has to stay free on either side of a passage.
        internal static List<List<Vector2>> Zones(List<Link> links,int part=-1){
            var zones=new List<List<Vector2>>();
            if(links!=null)foreach(var link in links)
                if(link.flight!=null&&(part<0||link.partA==part||link.partB==part))zones.Add(link.flight.Room());
            return zones;
        }
        // Zones of every flight but one.
        internal static List<List<Vector2>> Others(List<Link> links,Flight flight)=>
            Zones(links?.FindAll(link=>link.flight!=flight));
        // Openings together with the stretches where the rail of another side would hang over a cut that runs along it.
        // The handrail of the flight guards those stretches instead.
        internal static List<Vector2>[] Cuts(List<List<Vector2>> rings,int part,List<Vector2> border,List<Link> links){
            var cuts=Openings(rings,part,border,links);
            var holes=Holes(links,part);
            var points=rings[part];
            var under=Under(links,part,points);var ledges=Ledges(links,part,points);
            if(holes.Count+under.Count==0||cuts.Length==0||points.Count!=cuts.Length)return cuts;
            float turn=0;
            for(int i=1;i<points.Count-1;i++){
                var a=points[i]-points[0];var b=points[i+1]-points[0];
                turn+=a.x*b.y-a.y*b.x;
            }
            for(int i=0;i<points.Count;i++){
                var a=points[i];var b=points[(i+1)%points.Count];
                float length=(b-a).magnitude;
                if(length<.05f)continue;
                var u=(b-a)/length;var inset=new Vector2(-u.y,u.x)*(Math.Sign(turn)*FlightShape.RailInset*2);
                float scale=(border[(i+1)%points.Count]-border[i]).magnitude/length;
                var spans=new List<Vector2>(cuts[i]);
                void Without(List<Vector2> hole){
                    var shared=Deck.Common(new[]{a,b,b+inset,a+inset},hole);
                    if(shared==null)return;
                    float low=length,high=0;
                    foreach(var q in shared){float at=Along(a,b,q);low=Math.Min(low,at);high=Math.Max(high,at);}
                    if(high-low>.02f)spans.Add(new Vector2(Math.Max(0,low-Beside),Math.Min(length,high+Beside))*scale);
                }
                foreach(var hole in under)Without(hole);
                foreach(var hole in ledges)Without(hole);
                foreach(var link in links){
                    if(link.flight==null||link.flight.cut==null||link.flight.outside||link.Upper!=part)continue;
                    if((link.flight.UpperIsB?link.flight.contact.edgeB:link.flight.contact.edgeA)==i)continue;
                    Without(link.flight.cut);
                }
                if(spans.Count>cuts[i].Count)cuts[i]=Join.Merge(spans);
            }
            return cuts;
        }
        // Openings in the rails of one part, by border edge. A side joined by a flight opens only as wide as the flight,
        // a level joint and a side without a flight stay open along the whole contact.
        internal static List<Vector2>[] Openings(List<List<Vector2>> rings,int part,List<Vector2> border,List<Link> links){
            var points=rings[part];
            var others=new List<List<Vector2>>();
            for(int j=0;j<rings.Count;j++)if(j!=part)others.Add(rings[j]);
            bool any=false;
            if(links!=null)foreach(var link in links)any|=link.flight!=null&&(link.partA==part||link.partB==part);
            if(!any)return Join.Cuts(points,border,others);
            int n=border==null?0:border.Count;
            var cuts=new List<Vector2>[n];
            if(points==null||points.Count!=n)return cuts;
            for(int i=0;i<n;i++){
                var a=points[i];var b=points[(i+1)%n];
                float length=(b-a).magnitude;
                cuts[i]=new List<Vector2>();
                if(length<.05f)continue;
                var spans=new List<Vector2>();
                var joined=new HashSet<(int,int)>();
                foreach(var link in links){
                    if(link.flight==null)continue;
                    var contact=link.flight.contact;
                    // Points in the middle of a straight side do not stop an opening.
                    bool first=link.partA==part&&Join.SameSide(points,contact.edgeA,i),second=link.partB==part&&Join.SameSide(points,contact.edgeB,i);
                    if(!first&&!second)continue;
                    int other=first?link.partB:link.partA,far=first?contact.edgeB:contact.edgeA;
                    if(other>=0&&other<rings.Count)for(int k=0;k<rings[other].Count;k++)if(Join.SameSide(rings[other],far,k))joined.Add((other,k));
                    link.flight.Opening(out var from,out var to);
                    if(second&&link.flight.shore!=null){from=link.flight.shore[0];to=link.flight.shore[1];}
                    float x=Along(a,b,from),y=Along(a,b,to);
                    // The opening lies on another piece of this side.
                    if(Math.Abs(x-y)<.01f)continue;
                    float beside=link.flight.cut==null?0:Beside;
                    spans.Add(new Vector2(Math.Max(0,Math.Min(x,y)-beside),Math.Min(length,Math.Max(x,y)+beside)));
                }
                for(int j=0;j<rings.Count;j++){
                    if(j==part)continue;
                    var ring=rings[j];
                    for(int k=0;k<ring.Count;k++)
                        if(!joined.Contains((j,k))&&Join.Overlap(a,b,ring[k],ring[(k+1)%ring.Count],out float t0,out float t1))
                            spans.Add(new Vector2(t0*length,t1*length));
                }
                float scale=(border[(i+1)%n]-border[i]).magnitude/length;
                foreach(var span in Join.Merge(spans))cuts[i].Add(span*scale);
            }
            return cuts;
        }
        static float Along(Vector2 a,Vector2 b,Vector2 point){
            var span=b-a;float length=span.magnitude;
            return Mathf.Clamp(Vector2.Dot(point-a,span)/length,0,length);
        }

        // A pile reaches up to the deck, so inside the outline of a flight it would stand in the steps.
        internal static bool Stands(Vector2 center,float radius,List<List<Vector2>> holes){
            if(holes!=null)foreach(var hole in holes){
                if(Picking.Contains(hole,center))return false;
                for(int i=0;i<hole.Count;i++){
                    var a=hole[i];var span=hole[(i+1)%hole.Count]-a;
                    float t=Mathf.Clamp01(Vector2.Dot(center-a,span)/span.sqrMagnitude);
                    if((center-(a+span*t)).magnitude<radius-Slack)return false;
                }
            }
            return true;
        }
        // The beam lies right under the deck, above any flight below it, so an overlap in plan is a collision.
        // Without the beam or one of its piles the braces would hang, so the bay goes as a whole.
        internal static bool Spans(Vector2 a,Vector2 b,Style style,List<List<Vector2>> holes){
            if(holes==null||holes.Count==0)return true;
            if(!Stands(a,style.diameter*.5f,holes)||!Stands(b,style.diameter*.5f,holes))return false;
            var side=(b-a).normalized;side=new Vector2(-side.y,side.x)*(TimberFrame.Width(style)*.5f);
            return !Meets(new[]{a-side,a+side,b+side,b-side},holes);
        }
        internal static bool Meets(Vector2[] shape,List<List<Vector2>> areas){
            if(areas!=null)foreach(var area in areas)if(Deck.Common(shape,area)!=null)return true;
            return false;
        }
    }
}

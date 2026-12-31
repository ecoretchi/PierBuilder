using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Sun loungers along the middle of a pontoon or a pier. What is drawn, what is built and where people walk all ask here,
    // that is why they agree. Nothing here knows of the game.
    internal sealed class Lounge
    {
        internal struct Seat
        {
            internal Vector2 at,facing;
            // 0..2, the models DeckChair01..03.
            internal int model;
        }
        // Loungers side by side, from and to in metres along the line they stand on.
        struct Run { internal float from,to; }

        // A lounger, the free way on either side of a row, and the gap between the heads of two rows.
        internal const float Long=2f,Wide=.75f,Aisle=1.2f,Heads=.4f;
        const float Slim=.3f,Around=.4f,Bend=.94f;
        internal const float Least=1.5f,Most=6,Rest=2.5f;
        internal static float Fit(float v)=>float.IsNaN(v)||float.IsInfinity(v)||v<=0?Rest:Math.Max(Least,Math.Min(Most,(float)Math.Round(v*2)/2f));

        internal readonly List<Seat> seats=new List<Seat>();
        internal readonly List<Vector2> shades=new List<Vector2>();
        // The floor the groups take.
        internal readonly List<List<Vector2>> blocks=new List<List<Vector2>>();
        // One pontoon has one kind of umbrella, 0..2.
        internal int shade;
        readonly List<Vector2> line;
        readonly float[] marks;
        readonly List<Run> runs=new List<Run>();
        float half;

        Lounge(List<Vector2> line){
            this.line=line;marks=new float[line.Count];
            for(int i=1;i<line.Count;i++)marks[i]=marks[i-1]+(line[i]-line[i-1]).magnitude;
        }
        float Length=>marks[marks.Length-1];
        void At(float s,out Vector2 p,out Vector2 u){
            int i=1;while(i<line.Count-1&&marks[i]<s)i++;
            u=(line[i]-line[i-1]).normalized;p=line[i-1]+u*(s-marks[i-1]);
        }
        // links: the passages of the plan, null while they are not known.
        internal static Lounge Of(Plan plan,int index,List<Link> links){
            var part=plan.parts[index];var style=part.style;
            if(style.loungers==0||part.points.Count<3)return null;
            style.Ensure(part.points.Count);
            if(style.Error(part.points)!=null)return null;
            var ring=style.Border(part.points);
            bool path=part.axis!=null&&part.axis.Count>1&&part.pathWidth>0;
            var keep=Keep(plan,index,ring,links,path?part.pathWidth:Rest);
            var benches=part.floats?new List<List<Vector2>>():Benches(plan,index,ring,links);
            var lines=path?new List<List<Vector2>>{Clean(part.axis)}:Middles(ring);
            Lounge best=null;
            foreach(bool pair in style.loungerLayout==0?new[]{false}:new[]{true,false}){
                foreach(var one in lines){
                    if(one.Count<2)continue;
                    var next=new Lounge(one);
                    next.Fill(plan,index,ring,keep,benches,pair);
                    if(next.seats.Count>(best?.seats.Count??0))best=next;
                }
                if(best!=null)break;
            }
            if(best==null)return null;
            int seed=0;foreach(char c in part.id??"")seed=(seed*31+c)&0xffff;
            best.shade=seed%3;
            return best;
        }
        static List<Vector2> Clean(List<Vector2> axis){
            var clean=new List<Vector2>();
            foreach(var q in axis)if(clean.Count==0||(q-clean[clean.Count-1]).magnitude>.1f)clean.Add(q);
            return clean;
        }
        // The strips along the sides of a pier where its benches stand, as deep as people keep off them.
        static List<List<Vector2>> Benches(Plan plan,int index,List<Vector2> ring,List<Link> links){
            var strips=new List<List<Vector2>>();var style=plan.parts[index].style;
            if(style.seating==0)return strips;
            var shared=Passage.Openings(plan.Rings(index),index,ring,links);
            var stretches=Seating.Stretches(ring,style,shared);
            if(stretches==null){
                stretches=new List<Vector2>[ring.Count];
                for(int i=0;i<ring.Count;i++)stretches[i]=new List<Vector2>{new Vector2(0,(ring[(i+1)%ring.Count]-ring[i]).magnitude)};
            }
            float turn=Flight.Turn(ring)>0?1:-1;
            foreach(var line in Seating.Lines(ring,style,stretches,shared))for(int i=1;i<line.Count;i++){
                var u=(line[i]-line[i-1]).normalized;var deep=new Vector2(-u.y,u.x)*(turn*Seating.Taken);
                if((line[i]-line[i-1]).magnitude>.01f)strips.Add(new List<Vector2>{line[i-1],line[i],line[i]+deep,line[i-1]+deep});
            }
            return strips;
        }
        // Floor before the entrances and the passages.
        static List<List<Vector2>> Keep(Plan plan,int index,List<Vector2> ring,List<Link> links,float deep){
            var keep=Passage.Zones(links,index);
            if(links!=null)foreach(var link in links)
                if(link.flight!=null&&link.flight.run>0&&(link.partA==index||link.partB==index))keep.Add(link.flight.Box(-Flight.Clear-deep,link.flight.run+Flight.Clear+deep));
            for(int i=0;i<plan.parts.Count;i++){
                var part=plan.parts[i];
                if(part.points.Count<3)continue;
                part.style.Ensure(part.points.Count);
                foreach(var entry in part.style.entries){
                    var aim=new Aim();
                    if(!Stairs.Spot(part,entry,aim))continue;
                    // The entrance of a neighbour right at this side opens onto this deck as well.
                    if(i==index)keep.Add(aim.Box(-deep,0));
                    else if(Join.NearEdge(ring,aim.center,out _,Join.Touch*4))keep.Add(aim.Box(0,deep));
                }
            }
            return keep;
        }
        // Straight lines along the long side: through the middle, and through the middle of its parts where the shape is not a plain one.
        static List<List<Vector2>> Middles(List<Vector2> ring){
            Vector2 u=Vector2.right;float x0=0,x1=0,y0=0,y1=0,least=float.MaxValue;
            for(int i=0;i<ring.Count;i++){
                var side=ring[(i+1)%ring.Count]-ring[i];
                if(side.magnitude<.5f)continue;
                var d=side.normalized;Box(d,out float a0,out float a1,out float b0,out float b1);
                float area=(a1-a0)*(b1-b0);
                if(area>=least-.01f)continue;
                least=area;
                if(a1-a0<b1-b0){d=new Vector2(-d.y,d.x);Box(d,out a0,out a1,out b0,out b1);}
                u=d;x0=a0;x1=a1;y0=b0;y1=b1;
            }
            var v=new Vector2(-u.y,u.x);
            void Box(Vector2 d,out float a0,out float a1,out float b0,out float b1){
                a0=b0=float.MaxValue;a1=b1=float.MinValue;
                foreach(var q in ring){
                    float a=Vector2.Dot(q-ring[0],d),b=Vector2.Dot(q-ring[0],new Vector2(-d.y,d.x));
                    a0=Math.Min(a0,a);a1=Math.Max(a1,a);b0=Math.Min(b0,b);b1=Math.Max(b1,b);
                }
            }
            var heights=new List<float>{(y0+y1)*.5f};
            foreach(float share in new[]{.1f,.3f,.5f,.7f,.9f}){
                float x=Mathf.Lerp(x0,x1,share);var cross=new List<float>();
                for(int i=0;i<ring.Count;i++){
                    var a=ring[i]-ring[0];var b=ring[(i+1)%ring.Count]-ring[0];
                    float ax=Vector2.Dot(a,u),bx=Vector2.Dot(b,u);
                    if(ax>x==bx>x)continue;
                    cross.Add(Mathf.Lerp(Vector2.Dot(a,v),Vector2.Dot(b,v),(x-ax)/(bx-ax)));
                }
                cross.Sort();float wide=0,middle=0;
                for(int i=1;i<cross.Count;i+=2)if(cross[i]-cross[i-1]>wide){wide=cross[i]-cross[i-1];middle=(cross[i]+cross[i-1])*.5f;}
                if(wide>0&&!heights.Exists(h=>Math.Abs(h-middle)<.25f))heights.Add(middle);
            }
            return heights.ConvertAll(h=>new List<Vector2>{ring[0]+u*x0+v*h,ring[0]+u*x1+v*h});
        }
        List<Vector2> Piece(Vector2 p,Vector2 u,float along,float across){
            var n=new Vector2(-u.y,u.x)*across;u*=along;
            return new List<Vector2>{p-u-n,p-u+n,p+u+n,p+u-n};
        }
        void Fill(Plan plan,int index,List<Vector2> ring,List<List<Vector2>> keep,List<List<Vector2>> benches,bool pair){
            var style=plan.parts[index].style;
            half=pair?Long+Heads*.5f:Long*.5f;
            bool Free(float s){
                At(s,out var p,out var u);
                if(line.Count>2){
                    At(Math.Max(0,s-Wide),out _,out var before);At(Math.Min(Length,s+Wide),out _,out var after);
                    if(Vector2.Dot(before,after)<Bend)return false;
                }
                return Join.Covers(ring,Piece(p,u,Slim,half+Aisle))&&!Passage.Meets(Piece(p,u,Slim,half+Aisle).ToArray(),benches)&&!Passage.Meets(Piece(p,u,Slim,half+Slim).ToArray(),keep);
            }
            // One row looks away from the decks beside it.
            At(Length*.5f,out var middle,out var way);
            float side=1,near=float.MaxValue;
            for(int i=0;i<plan.parts.Count;i++){
                if(i==index)continue;
                foreach(var q in plan.parts[i].points){
                    float d=(q-middle).magnitude;if(d>=near)continue;
                    near=d;side=Vector2.Dot(q-middle,new Vector2(-way.y,way.x))>0?-1:1;
                }
            }
            var models=new List<int>();
            for(int i=0;i<3;i++)if((style.loungers&1<<i)!=0)models.Add(i);
            float step=Fit(style.loungerStep),look=Math.Max(.25f,Length/1200);
            int count=Math.Max(1,(int)Math.Ceiling(Length/look));float start=-1;
            for(int k=0;k<=count+1;k++){
                float s=Math.Min(Length,k*look);bool free=k<=count&&Free(s);
                if(free&&start<0)start=s;
                if(free||start<0)continue;
                Group(start,(k-1)*look);start=-1;
            }
            void Group(float from,float to){
                to=Math.Min(to,Length);
                float room=to-from-2*(Aisle-Slim);
                if(room<Wide)return;
                int places=1+(int)Math.Floor((room-Wide)/step+.001f);
                float first=(from+to)*.5f-(places-1)*step*.5f;
                bool check=pair&&style.loungerLayout==2;
                for(int i=0;i<places;i++){
                    float s=first+i*step;At(s,out var p,out var u);var n=new Vector2(-u.y,u.x);
                    foreach(int sign in !pair?new[]{0}:check?new[]{i%2==0?1:-1}:new[]{1,-1}){
                        var facing=n*(sign==0?side:sign);
                        var at=p+n*(sign*(Heads+Long)*.5f);
                        seats.Add(new Seat{at=at,facing=facing,model=models[seats.Count%models.Count]});
                        if(!style.parasols)continue;
                        // Between two neighbours at their heads. One without a neighbour, and every one that stands apart, has its own.
                        var head=at-facing*(Long*.5f-.2f);
                        if(check||i%2==0&&i==places-1)shades.Add(head+u*(Wide*.5f+.2f));
                        else if(i%2==0)shades.Add(head+u*(step*.5f));
                    }
                }
                var run=new Run{from=first-Wide*.5f-Around,to=first+(places-1)*step+Wide*.5f+Around};
                runs.Add(run);
                var left=Beside(run.from,run.to,half+.1f);var right=Beside(run.from,run.to,-half-.1f);
                right.Reverse();left.AddRange(right);blocks.Add(left);
            }
        }
        // The line moved aside, from one place on it to another.
        List<Vector2> Beside(float from,float to,float aside){
            from=Math.Max(0,from);to=Math.Min(Length,to);
            At(from,out var a,out var ua);At(to,out var b,out var ub);
            var made=new List<Vector2>{a+new Vector2(-ua.y,ua.x)*aside};
            for(int i=1;i<line.Count-1;i++){
                if(marks[i]<=from+.05f||marks[i]>=to-.05f)continue;
                var u=((line[i]-line[i-1]).normalized+(line[i+1]-line[i]).normalized).normalized;
                made.Add(line[i]+new Vector2(-u.y,u.x)*aside);
            }
            made.Add(b+new Vector2(-ub.y,ub.x)*aside);
            return made;
        }
        // The axis of a walkway led around the loungers, for the line people walk along. wide is the width of the walkway.
        internal List<Vector2> Detour(float wide){
            var way=new List<Vector2>();float done=-1;
            float aside=Math.Min(half+Aisle*.5f,Math.Max(half+.3f,(half+wide*.5f-.42f)*.5f));
            void Plain(float to){for(int i=0;i<line.Count;i++)if(marks[i]>done&&marks[i]<to)way.Add(line[i]);}
            foreach(var run in runs){
                float from=Math.Max(0,run.from-.5f),to=Math.Min(Length,run.to+.5f);
                Plain(from);
                At(from,out var a,out _);if(way.Count==0||(way[way.Count-1]-a).magnitude>.1f)way.Add(a);
                way.AddRange(Beside(run.from,run.to,aside));
                At(to,out var b,out _);way.Add(b);done=to+.1f;
            }
            Plain(float.MaxValue);
            if((way[way.Count-1]-line[line.Count-1]).magnitude>.1f)way.Add(line[line.Count-1]);
            return way;
        }
    }
}

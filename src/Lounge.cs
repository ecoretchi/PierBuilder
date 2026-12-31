using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PierBuilder
{
    // Sun loungers in rows on a pontoon or a pier: one along the middle, or several from edge to edge. What is drawn, what is built and where people walk all ask here,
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
        struct Run { internal float from,to,outer; }

        // A lounger, the free way on either side of a row, and the gap between the heads of two rows.
        internal const float Long=2f,Wide=.75f,Aisle=1.2f,Heads=.4f;
        // From one umbrella to the next, so that the canopies do not run into each other.
        internal const float Canopy=3;
        const float Slim=.3f,Around=.4f,Bend=.94f;
        // The most of everything: rows, noise, and loungers on one contour, each of them is an object of the game.
        internal const int Rows=20,Noise=10,Many=1000;
        // At full noise a lounger is off its place by this much, in metres, and turned by this much, in degrees.
        const float Astray=.4f,Aback=.2f,Tilt=15;
        internal static int FitTurn(float v)=>float.IsNaN(v)||float.IsInfinity(v)?0:((int)Math.Round(v%360)+360)%360;
        // The distance between the middles of two neighbours, by a quarter of a metre.
        internal const float Least=1.25f,Most=6,Rest=2.5f;
        internal static float Fit(float v)=>float.IsNaN(v)||float.IsInfinity(v)||v<=0?Rest:Math.Max(Least,Math.Min(Most,(float)Math.Round(v*4)/4f));

        // The free way between two rows, as small as the player likes. 0 spreads them from edge to edge.
        internal const float Tight=.25f,Widest=8;
        internal static float FitGap(float v)=>float.IsNaN(v)||v<Tight*.5f?0:Math.Min(Widest,(float)Math.Round(v*4)/4f);

        internal readonly List<Seat> seats=new List<Seat>();
        internal readonly List<Vector2> shades=new List<Vector2>();
        // The floor the groups take.
        internal readonly List<List<Vector2>> blocks=new List<List<Vector2>>();
        // The kind of every umbrella, 0..2, the models Parasol01..03. The chosen ones take turns.
        internal readonly List<int> covers=new List<int>();
        readonly List<Vector2> line;
        readonly float[] marks;
        readonly List<Run> runs=new List<Run>();
        // How far a lounger may reach across its row and along it.
        float half,wide;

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
            int turn=style.loungerTurn,rows=style.loungerRows;
            Lounge best=null;
            Lounge Laid(List<Vector2> line,List<float> rows0,float shift){
                var next=new Lounge(line);next.Fill(plan,index,ring,keep,benches,rows0,path?turn:0,shift);return next;
            }
            void Better(Lounge next){if(next.seats.Count>(best?.seats.Count??0))best=next;}
            // The rows of a walkway follow its bends, and there the angle turns every lounger where it stands.
            var axis=path?Clean(part.axis):null;
            if(path&&axis.Count<2)return null;
            var u=Vector2.right;if(!path)u=Turned(LongWay(ring),-turn);
            var probe=new Lounge(new List<Vector2>{Vector2.zero,Vector2.right});probe.Measure(style,path?turn:0);
            // Staggered: every other lounger of a row stands halfway to the next one. That makes two rows of each, half as dense.
            bool check=style.loungerLayout==2;
            if(rows>1||check||style.loungerEdge){
                float low,high;List<Vector2> line=axis;
                if(path){high=part.pathWidth*.5f;low=-high;}
                else{Box(ring,u,out float a0,out float a1,out low,out high);line=new List<Vector2>{ring[0]+u*a0,ring[0]+u*a1};}
                float edge=Aisle+probe.half+.01f+(benches.Count>0?Seating.Taken:0);
                low+=edge;high-=edge;
                float gap=style.loungerGap,pitch=(probe.half*2+(gap>0?gap:rows>1?Tight:Aisle))/(check?2:1);
                int fit=high<low?0:Math.Min(check?rows*2:rows,1+(int)Math.Floor((high-low)/pitch+.001f));
                if(fit>1||fit==1&&style.loungerEdge){
                    var offs=new List<float>();
                    if(fit>1&&rows>1&&gap<=0)for(int i=0;i<fit;i++)offs.Add(Mathf.Lerp(low,high,i/(fit-1f)));
                    // From the edge the loungers look at, or evenly around the middle.
                    else if(style.loungerEdge){float side=new Lounge(line).Side(plan,index);for(int i=0;i<fit;i++)offs.Add(side>0?high-i*pitch:low+i*pitch);}
                    else for(int i=0;i<fit;i++)offs.Add((low+high)*.5f+(i-(fit-1)*.5f)*pitch);
                    foreach(float shift in new[]{0,.5f})Better(Laid(line,offs,shift));
                }
            }
            var single=new List<float>{0};
            if(best==null)foreach(var one in path?new List<List<Vector2>>{axis}:Middles(ring,u))Better(Laid(one,single,0));
            if(best==null)return null;
            var kinds=new List<int>();for(int i=0;i<3;i++)if((style.parasolKinds&1<<i)!=0)kinds.Add(i);
            for(int i=0;i<best.shades.Count;i++)best.covers.Add(kinds.Count==0?0:kinds[i%kinds.Count]);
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
        static Vector2 Turned(Vector2 v,float degrees){
            float a=degrees*Mathf.Deg2Rad,c=(float)Math.Cos(a),s=(float)Math.Sin(a);return new Vector2(v.x*c-v.y*s,v.x*s+v.y*c);
        }
        static void Box(List<Vector2> ring,Vector2 d,out float a0,out float a1,out float b0,out float b1){
            a0=b0=float.MaxValue;a1=b1=float.MinValue;
            foreach(var q in ring){
                float a=Vector2.Dot(q-ring[0],d),b=Vector2.Dot(q-ring[0],new Vector2(-d.y,d.x));
                a0=Math.Min(a0,a);a1=Math.Max(a1,a);b0=Math.Min(b0,b);b1=Math.Max(b1,b);
            }
        }
        // The way of the long side.
        static Vector2 LongWay(List<Vector2> ring){
            var u=Vector2.right;float least=float.MaxValue;
            for(int i=0;i<ring.Count;i++){
                var side=ring[(i+1)%ring.Count]-ring[i];
                if(side.magnitude<.5f)continue;
                var d=side.normalized;Box(ring,d,out float a0,out float a1,out float b0,out float b1);
                float area=(a1-a0)*(b1-b0);
                if(area>=least-.01f)continue;
                least=area;u=a1-a0<b1-b0?new Vector2(-d.y,d.x):d;
            }
            return u;
        }
        // Straight lines that way: through the middle, and through the middle of its parts where the shape is not a plain one.
        static List<List<Vector2>> Middles(List<Vector2> ring,Vector2 u){
            Box(ring,u,out float x0,out float x1,out float y0,out float y1);var v=new Vector2(-u.y,u.x);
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
        // Room of a lounger that is turned by the angle of its row and by the noise.
        void Measure(Style style,int turn){
            float noise=style.loungerNoise/(float)Noise,shade=style.parasols&&turn%180!=0?.6f:Wide*.5f;
            half=wide=0;
            for(int i=-3;i<=3;i++){
                float a=(turn+Tilt*noise*i/3f)*Mathf.Deg2Rad,c=Math.Abs((float)Math.Cos(a)),s=Math.Abs((float)Math.Sin(a));
                half=Math.Max(half,c*Long*.5f+s*shade);wide=Math.Max(wide,s*Long*.5f+c*Wide*.5f);
            }
            half+=Aback*style.loungerShift/Noise;
        }
        // The rows look away from the decks beside them: 1 to the left of the line, -1 to the right.
        float Side(Plan plan,int index){
            float side=1,near=float.MaxValue;
            At(Length*.5f,out var middle,out var way);
            var part=plan.parts[index];if(!(part.axis!=null&&part.axis.Count>1&&part.pathWidth>0))way=Turned(way,part.style.loungerTurn);
            for(int i=0;i<plan.parts.Count;i++){
                if(i==index)continue;
                foreach(var q in plan.parts[i].points){
                    float d=(q-middle).magnitude;if(d>=near)continue;
                    near=d;side=Vector2.Dot(q-middle,new Vector2(-way.y,way.x))>0?-1:1;
                }
            }
            return side;
        }
        // offs: how far each row lies from the line. turn: the angle of a lounger to its row. shift: where the common grid of the rows begins, in steps.
        void Fill(Plan plan,int index,List<Vector2> ring,List<List<Vector2>> keep,List<List<Vector2>> benches,List<float> offs,int turn,float shift){
            var style=plan.parts[index].style;float noise=style.loungerNoise/(float)Noise;
            Measure(style,turn);
            float step=Math.Max(Fit(style.loungerStep),wide*2+.4f),drift=style.loungerShift/(float)Noise,astray=drift*Math.Min(Astray,(step-wide*2-.1f)*.5f);
            var fences=Bounds(benches);var stops=Bounds(keep);
            bool Free(float s,float off){
                At(s,out var p,out var u);p+=new Vector2(-u.y,u.x)*off;
                if(line.Count>2){
                    At(Math.Max(0,s-Wide),out _,out var before);At(Math.Min(Length,s+Wide),out _,out var after);
                    if(Vector2.Dot(before,after)<Bend)return false;
                }
                var room=Piece(p,u,Slim,half+Aisle);
                return Within(ring,room)&&!Hits(room,benches,fences)&&!Hits(Piece(p,u,Slim,half+Slim),keep,stops);
            }
            float side=Side(plan,index);
            var models=new List<int>();
            for(int i=0;i<3;i++)if((style.loungers&1<<i)!=0)models.Add(i);
            bool check=style.loungerLayout==2,own=check||turn%180!=0;
            // Every other place of the grid belongs to the row beside it.
            float pace=check&&offs.Count>1?step*2:step,apart=offs.Count>1?Math.Abs(offs[1]-offs[0]):float.MaxValue;
            bool rowsApart=apart-half*2>=Aisle-.01f;
            float look=Math.Max(.25f,Length/1200);
            int count=Math.Max(1,(int)Math.Ceiling(Length/look));
            for(int row=0;row<offs.Count;row++){
                float start=-1;
                for(int k=0;k<=count+1;k++){
                    float s=Math.Min(Length,k*look);bool free=k<=count&&Free(s,offs[row]);
                    if(free&&start<0)start=s;
                    if(free||start<0)continue;
                    Group(row,start,(k-1)*look);start=-1;
                }
            }
            void Group(int row,float from,float to){
                to=Math.Min(to,Length);
                from+=Aisle-Slim+wide+astray;to-=Aisle-Slim+wide+astray;
                if(to<from-.0001f)return;
                float first;int places;
                if(offs.Count==1){places=1+(int)Math.Floor((to-from)/step+.001f);first=(from+to)*.5f-(places-1)*step*.5f;}
                else{
                    // All rows share one grid, so that they stand in line, or exactly between each other.
                    float grid=Middle((from+to)*.5f)+(shift+(check&&row%2==1?.5f:0))*pace;
                    int low=(int)Math.Ceiling((from-grid)/pace-.001f),high=(int)Math.Floor((to-grid)/pace+.001f);
                    first=grid+low*pace;places=high-low+1;
                }
                places=Math.Min(places,Many-seats.Count);
                if(places<1)return;
                var heads=new List<Vector2>();var sides=new List<Vector2>();
                for(int i=0;i<places;i++){
                    float s=first+i*pace;At(s,out var p,out var u);var n=new Vector2(-u.y,u.x);
                    // The same place gets the same noise every time.
                    int place=(int)Math.Round(s/step*2);
                    var facing=Turned(n*side,-turn+noise*Tilt*Chance(row,place,0));
                    var at=p+n*(offs[row]+drift*Aback*Chance(row,place,1))+u*(astray*Chance(row,place,2));
                    seats.Add(new Seat{at=at,facing=facing,model=models[seats.Count%models.Count]});
                    heads.Add(at-facing*(Long*.5f-.2f));
                    sides.Add(new Vector2(facing.y,-facing.x)*(Wide*.5f+.2f));
                }
                // One umbrella for as many loungers as its canopy needs room for: between two of them at their heads,
                // or beside the head of one that has no neighbour or stands apart.
                int share=Math.Max(own?1:2,(int)Math.Ceiling(Canopy/pace-.001f)),before=shades.Count;
                if(style.parasols)for(int i=0;i<places;i+=share){
                    int last=Math.Min(places,i+share)-1,mid=Math.Max(i,(i+last-1)/2);
                    var at=own||last==i?heads[mid]+sides[mid]:(heads[mid]+heads[mid+1])*.5f;
                    bool near=false;for(int k=0;k<before&&!near;k++)near=(shades[k]-at).magnitude<Canopy-.4f;
                    if(!near)shades.Add(at);
                }
                float off=offs[row],reach=wide+astray+Around;
                var run=new Run{from=first-reach,to=first+(places-1)*pace+reach,outer=Math.Abs(off)+half};
                runs.Add(run);
                // Rows with no way between them stand on one floor.
                float above=half+.1f,below=above;
                if(!rowsApart&&offs.Count>1){if(offs.Exists(o=>o>off+.01f))above=Math.Max(above,apart*.5f+.05f);if(offs.Exists(o=>o<off-.01f))below=Math.Max(below,apart*.5f+.05f);}
                var left=Beside(run.from,run.to,off+above);var right=Beside(run.from,run.to,off-below);
                right.Reverse();left.AddRange(right);blocks.Add(left);
            }
        }
        // From -1 to 1.
        static float Chance(int row,int place,int what){
            uint h=(uint)(row*73856093^place*19349663^what*83492791);h^=h>>13;h*=0x5bd1e995;h^=h>>15;h*=0x27d4eb2d;h^=h>>13;
            return (h&0xffff)/32767.5f-1;
        }
        // The middle of the stretch between two bends that s lies on.
        float Middle(float s){
            float from=0,to=Length;
            for(int i=1;i<line.Count-1;i++){
                if(Vector2.Dot((line[i]-line[i-1]).normalized,(line[i+1]-line[i]).normalized)>=Bend)continue;
                if(marks[i]<=s)from=marks[i];else{to=marks[i];break;}
            }
            return (from+to)*.5f;
        }
        // Whether a small four-sided piece lies on the deck whole. Asked thousands of times for a large pier.
        static bool Within(List<Vector2> ring,List<Vector2> piece){
            var middle=(piece[0]+piece[2])*.5f;
            if(!Picking.Contains(ring,middle))return false;
            var u=piece[2]-piece[1];var v=piece[1]-piece[0];float a=u.magnitude,b=v.magnitude;u/=a;v/=b;a=a*.5f-.002f;b=b*.5f-.002f;
            for(int i=0;i<ring.Count;i++){
                var p=ring[i]-middle;var d=ring[(i+1)%ring.Count]-ring[i];float t0=0,t1=1;
                if(Slab(Vector2.Dot(p,u),Vector2.Dot(d,u),a,ref t0,ref t1)&&Slab(Vector2.Dot(p,v),Vector2.Dot(d,v),b,ref t0,ref t1))return false;
            }
            return true;
        }
        // The part of a side that lies between -room and room. False when there is none.
        static bool Slab(float at,float way,float room,ref float t0,ref float t1){
            if(Math.Abs(way)<1e-6f)return Math.Abs(at)<room;
            float a=(-room-at)/way,b=(room-at)/way;if(a>b){float c=a;a=b;b=c;}
            t0=Math.Max(t0,a);t1=Math.Min(t1,b);return t0<t1;
        }
        static List<Rect> Bounds(List<List<Vector2>> areas)=>areas.ConvertAll(area=>{
            var low=area[0];var high=low;foreach(var q in area){low=Vector2.Min(low,q);high=Vector2.Max(high,q);}
            return Rect.MinMaxRect(low.x,low.y,high.x,high.y);
        });
        static bool Hits(List<Vector2> piece,List<List<Vector2>> areas,List<Rect> bounds){
            Vector2 low=piece[0],high=low;foreach(var q in piece){low=Vector2.Min(low,q);high=Vector2.Max(high,q);}
            for(int i=0;i<areas.Count;i++){
                var b=bounds[i];
                if(b.xMin<high.x&&b.xMax>low.x&&b.yMin<high.y&&b.yMax>low.y&&Deck.Common(piece.ToArray(),areas[i])!=null)return true;
            }
            return false;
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
            // Rows side by side are passed together.
            var groups=new List<Run>();
            foreach(var run in runs.OrderBy(r=>r.from)){
                var last=groups.Count>0?groups[groups.Count-1]:default;
                if(groups.Count>0&&run.from<last.to+1)groups[groups.Count-1]=new Run{from=last.from,to=Math.Max(last.to,run.to),outer=Math.Max(last.outer,run.outer)};
                else groups.Add(run);
            }
            void Plain(float to){for(int i=0;i<line.Count;i++)if(marks[i]>done&&marks[i]<to)way.Add(line[i]);}
            foreach(var run in groups){
                float aside=Math.Min(run.outer+Aisle*.5f,Math.Max(run.outer+.3f,(run.outer+wide*.5f-.42f)*.5f));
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

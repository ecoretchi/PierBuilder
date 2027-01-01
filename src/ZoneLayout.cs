using System;
using System.Collections.Generic;
using Clipper2Lib;
using UnityEngine;

namespace PierBuilder
{
    // Local millimetres keep clipping independent of map coordinates.
    internal sealed class ZoneLayout
    {
        const long Scale=1000;
        internal readonly List<List<Vector2>> boundaries=new List<List<Vector2>>();
        readonly Vector2 origin,u,v;
        internal readonly List<List<Vector2>> walks=new List<List<Vector2>>();
        internal readonly List<List<Vector2>> parks=new List<List<Vector2>>();
        // The height of every outline above, in the same order.
        internal readonly List<float> boundaryLevels=new List<float>(),parkLevels=new List<float>();
        // Walks climb the stairs, so every point of theirs has a height of its own.
        internal readonly List<List<float>> walkLevels=new List<List<float>>();
        // Decks at one height with everything that is walked and grown on them.
        sealed class Floor
        {
            internal Paths64 deck,bare,safe,core;
            internal float level;
            internal int net;
        }
        // People change decks along this strip. It reaches this far onto a deck, past the furniture.
        const float Onto=1.7f,Past=.5f,Aside=.3f,Apron=1.2f;
        sealed class Strip
        {
            internal Flight flight;
            internal List<Vector2> knots;
            internal float half,start,end;
            internal Paths64 path;
        }
        readonly List<Strip> strips=new List<Strip>();

        ZoneLayout(List<Vector2> p){
            origin=p[0];u=(p[1]-origin).normalized;v=new Vector2(-u.y,u.x);
        }
        Path64 Local(List<Vector2> points){
            var loop=new Path64();
            foreach(var p in points)loop.Add(new Point64((long)Math.Round(Vector2.Dot(p-origin,u)*Scale),
                (long)Math.Round(Vector2.Dot(p-origin,v)*Scale)));
            if(!Clipper.IsPositive(loop))loop.Reverse();
            return loop;
        }
        static Path64 Box(long x,long y,long right,long top)=>new Path64{
            new Point64(x,y),new Point64(right,y),new Point64(right,top),new Point64(x,top)};

        // Game Areas have one boundary per entity. Cut rings through the middle
        // of a hole so the empty centre never becomes a walkable polygon.
        void Halve(Paths64 paths,List<List<Vector2>> result,int depth=0){
            if(paths.Count==0)return;
            if(depth>48)throw new InvalidOperationException("Invalid area subdivision");
            var holes=paths.FindAll(p=>!Clipper.IsPositive(p));
            if(holes.Count>0){
                holes.Sort((a,b)=>Clipper.GetBounds(a).left.CompareTo(Clipper.GetBounds(b).left));
                var h=Clipper.GetBounds(holes[holes.Count/2]);
                var b=Clipper.GetBounds(paths);
                long x=(h.left+h.right)/2;
                if(x<=b.left||x>=b.right)throw new InvalidOperationException("Degenerate area");
                foreach(var rect in new[]{Box(b.left,b.top,x,b.bottom),Box(x,b.top,b.right,b.bottom)})
                    Halve(Clipper.Intersect(paths,new Paths64{rect},FillRule.NonZero),result,depth+1);
                return;
            }
            Emit(paths,result);
        }
        void Emit(Paths64 paths,List<List<Vector2>> result){
            foreach(var path in paths){
                if(Clipper.Area(path)<.05*Scale*Scale)continue;
                var loop=new List<Vector2>();
                foreach(var p in Clipper.TrimCollinear(path))
                    loop.Add(origin+u*((float)p.X/Scale)+v*((float)p.Y/Scale));
                if(loop.Count>=3)result.Add(loop);
            }
        }
        // People do not cross from one area to another, even side by side. So a walk around holes stays in one piece: a cut opens
        // every hole to the next one or to the outside. Its two sides are laid on each other again, so no floor is lost.
        // Null when a hole cannot be opened.
        List<List<Vector2>> Whole(Paths64 paths){
            var walks=new List<List<Vector2>>();
            var cuts=new List<(Vector2 from,Vector2 to)>();
            if(paths.Exists(p=>!Clipper.IsPositive(p))){
                var root=new int[paths.Count];for(int i=0;i<root.Length;i++)root[i]=i;
                int Top(int i){while(root[i]!=i)i=root[i];return i;}
                var slits=new Paths64();
                for(int h=0;h<paths.Count;h++){
                    if(Clipper.IsPositive(paths[h]))continue;
                    if(!Cut(paths,h,j=>Top(j)!=Top(h),cuts,out var cut,out int target))return null;
                    // A cut leads out of the tree of its own hole, so no two of them ever close a ring.
                    root[Top(h)]=Top(target);
                    cuts.Add(cut);
                    var way=(cut.to-cut.from).normalized;var side=new Vector2(-way.y,way.x)*Half;
                    var from=cut.from-way*2;var to=cut.to+way*2;
                    slits.Add(new Path64{Round(from-side),Round(from+side),Round(to+side),Round(to-side)});
                    if(!Clipper.IsPositive(slits[slits.Count-1]))slits[slits.Count-1].Reverse();
                }
                int outside=0,pieces=0;foreach(var p in paths)if(Clipper.IsPositive(p))outside++;
                paths=Clipper.Difference(paths,slits,FillRule.NonZero);
                foreach(var p in paths){if(!Clipper.IsPositive(p))return null;pieces++;}
                if(pieces!=outside)return null;
            }
            foreach(var path in paths){
                if(Clipper.Area(path)<.05*Scale*Scale)continue;
                var loop=new List<Vector2>();
                foreach(var p in Clipper.TrimCollinear(path)){
                    var q=new Vector2(p.X,p.Y);
                    foreach(var (from,to) in cuts){
                        var way=to-from;float length=way.magnitude;way/=length;
                        float at=Vector2.Dot(q-from,way),off=Math.Abs((q.x-from.x)*way.y-(q.y-from.y)*way.x);
                        if(off<Half+1.5f&&at>-4&&at<length+4){q=from+way*Mathf.Clamp(at,0,length);break;}
                    }
                    loop.Add(origin+u*(q.x/Scale)+v*(q.y/Scale));
                }
                if(loop.Count>=3)walks.Add(loop);
            }
            return walks;
        }
        // Millimetres to either side of a cut while it is made.
        const float Half=3;
        static Point64 Round(Vector2 p)=>new Point64((long)Math.Round(p.x),(long)Math.Round(p.y));
        // The shortest way from a hole across the floor to another outline, away from the stairs and from the other cuts.
        bool Cut(Paths64 paths,int hole,Func<int,bool> allowed,List<(Vector2 from,Vector2 to)> cuts,out (Vector2 from,Vector2 to) best,out int target){
            best=default;target=-1;double least=double.MaxValue;var ring=paths[hole];
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var b=ring[(i+1)%ring.Count];
                double dx=b.X-a.X,dy=b.Y-a.Y,length=Math.Sqrt(dx*dx+dy*dy);
                if(length<60)continue;
                dx/=length;dy/=length;
                // The walk lies to the left of its outline, around a hole too.
                double nx=-dy,ny=dx;
                foreach(double share in new[]{.5,.3,.7,.12,.88}){
                    double x=a.X+(b.X-a.X)*share,y=a.Y+(b.Y-a.Y)*share,far=double.MaxValue,rest=0;int hit=-1;
                    for(int j=0;j<paths.Count;j++){
                        var other=paths[j];
                        for(int k=0;k<other.Count;k++){
                            if(j==hole&&k==i)continue;
                            var c=other[k];var d=other[(k+1)%other.Count];
                            double ex=d.X-c.X,ey=d.Y-c.Y,cross=nx*ey-ny*ex;
                            if(Math.Abs(cross)<1e-6)continue;
                            double t=((c.X-x)*ey-(c.Y-y)*ex)/cross,s=((c.X-x)*ny-(c.Y-y)*nx)/cross;
                            if(t>1&&s>=-1e-6&&s<=1+1e-6&&t<far){far=t;hit=j;rest=Math.Min(s,1-s)*Math.Sqrt(ex*ex+ey*ey);}
                        }
                    }
                    // Not into a corner, and never back to where it came from.
                    if(hit<0||rest<20||far>=least||!allowed(hit))continue;
                    var from=new Vector2((float)x,(float)y);var to=new Vector2((float)(x+nx*far),(float)(y+ny*far));
                    if(cuts.Exists(cut=>Close(from,to,cut.from,cut.to)))continue;
                    double cost=far;
                    if(cost<least&&strips.Count>0){
                        var way=new Vector2((float)dx,(float)dy)*Half;
                        var slit=new Path64{Round(from-way),Round(from+way),Round(to+way),Round(to-way)};if(!Clipper.IsPositive(slit))slit.Reverse();
                        foreach(var strip in strips)if(Clipper.Intersect(strip.path,new Paths64{slit},FillRule.NonZero).Count>0)cost+=1e9;
                    }
                    if(cost<least){least=cost;best=(from,to);target=hit;}
                }
            }
            return target>=0;
        }
        // Two cuts that cross or come nearer than a few steps would leave a sliver between them.
        static bool Close(Vector2 a,Vector2 b,Vector2 c,Vector2 d){
            float Turn(Vector2 p,Vector2 q,Vector2 r)=>(q.x-p.x)*(r.y-p.y)-(q.y-p.y)*(r.x-p.x);
            if(Turn(a,b,c)>0!=Turn(a,b,d)>0&&Turn(c,d,a)>0!=Turn(c,d,b)>0)return true;
            float Far(Vector2 p,Vector2 q,Vector2 r)=>(q+(r-q)*Mathf.Clamp01(Vector2.Dot(p-q,r-q)/Math.Max(1,(r-q).sqrMagnitude))-p).magnitude;
            return Math.Min(Math.Min(Far(a,c,d),Far(b,c,d)),Math.Min(Far(c,a,b),Far(d,a,b)))<250;
        }
        // Cut a regular lattice out of the usable interior. Only the tiles at
        // the outside are clipped; a full tile never includes the gap.
        // widest: the widest walk of this floor. The lattice is made for it, and a contour with a narrower one has its strips
        // in the same lines, so they go on over the joint.
        static void Bands(Paths64 cuts,Rect64 bounds,bool horizontal,long tile,long gap,long widest){
            long lo=horizontal?bounds.top:bounds.left, hi=horizontal?bounds.bottom:bounds.right;
            long pitch=tile+widest;
            long count=(hi-lo+widest+pitch-1)/pitch;
            long first=(lo+hi-(count-2)*pitch-widest)/2+(widest-gap)/2;
            for(long i=0;i<count-1;i++){
                long start=first+i*pitch;
                cuts.Add(horizontal?Box(bounds.left,start,bounds.right,start+gap):
                                    Box(start,bounds.top,start+gap,bounds.bottom));
            }
        }
        internal static ZoneLayout Create(Plan plan,bool park,List<Link> links=null){
            plan.Ensure();
            if(plan.parts[0].points.Count<3)return null;
            var layout=new ZoneLayout(plan.parts[0].points);
            // Decks at different heights are different surfaces, even side by side.
            var floors=new List<Floor>();
            var home=new Floor[plan.parts.Count];
            var rests=new List<Lounge>();for(int i=0;i<plan.parts.Count;i++)rests.Add(Lounge.Of(plan,i,links));
            for(int first=0;first<home.Length;first++){
                if(home[first]!=null)continue;
                var taken=new List<List<Vector2>>();
                var together=new List<Part>();var shared=new List<List<Vector2>[]>();
                var floor=new Floor{level=plan.Level(first),net=floors.Count};
                for(int i=first;i<home.Length;i++)if(home[i]==null&&plan.Flush(first,i)){
                    home[i]=floor;together.Add(plan.parts[i]);if(rests[i]!=null)taken.AddRange(rests[i].blocks);
                    shared.Add(Passage.Openings(plan.Rings(i),i,plan.parts[i].style.Border(plan.parts[i].points),links));
                }
                if(!layout.Lay(floor,together,shared,plan.parts[0].style,park,taken))return null;
                floors.Add(floor);
            }
            // Stairs join the floors they lead to into one net.
            if(links!=null)foreach(var link in links){
                if(link.flight==null||link.flight.cut==null)continue;
                var own=home[link.partA];var other=link.partB<0?null:home[link.partB];
                layout.Climb(link.flight,link.Upper==link.partA?own:other,link.Upper==link.partA?other:own);
                if(other==null)continue;
                int from=other.net;
                foreach(var floor in floors)if(floor.net==from)floor.net=own.net;
            }
            for(int i=0;i<floors.Count;i++){
                var floor=floors[i];
                foreach(var path in floor.core)layout.boundaries.Add(path.ConvertAll(layout.World));
                while(layout.boundaryLevels.Count<layout.boundaries.Count)layout.boundaryLevels.Add(floor.level);
                if(park&&plan.parts[0].style.tileSize>0){
                    layout.Halve(floor.core,layout.parks);
                    while(layout.parkLevels.Count<layout.parks.Count)layout.parkLevels.Add(floor.level);
                }
            }
            for(int net=0;net<floors.Count;net++){
                var walk=new Paths64();
                foreach(var floor in floors)if(floor.net==net)
                    walk.AddRange(Clipper.Difference(floor.safe,floor.core,FillRule.NonZero));
                if(walk.Count==0)continue;
                foreach(var strip in layout.strips)if(home[Of(links,strip.flight)].net==net)walk.AddRange(strip.path);
                int before=layout.walks.Count;
                // Everything that hangs together is one area, whether by stairs or side by side. Decks that stand apart stay apart.
                walk=Clipper.Union(walk,FillRule.NonZero);
                var whole=layout.Whole(walk);
                if(whole!=null)layout.walks.AddRange(whole);else layout.Halve(walk,layout.walks);
                for(int i=before;i<layout.walks.Count;i++)layout.Raise(layout.walks[i],floors);
            }
            return layout.walks.Count==0?null:layout;
        }
        static int Of(List<Link> links,Flight flight)=>links.Find(link=>link.flight==flight).partA;
        Vector2 World(Point64 p)=>origin+u*((float)p.X/Scale)+v*((float)p.Y/Scale);
        Paths64 Box(Flight flight,float half,float near,float far)=>new Paths64{Local(new List<Vector2>{
            flight.At(-half,near),flight.At(half,near),flight.At(half,far),flight.At(-half,far)})};
        // Opens a way on both floors around the stairs, closes the stairs themselves and lays the strip through them.
        void Climb(Flight flight,Floor upper,Floor lower){
            var knots=Walkway.Knots(flight);
            float early=(knots.Count>0?-knots[0].x:0)+.1f,half=flight.width*.5f;
            float gap=Math.Max(flight.Gap(-half),flight.Gap(half)),end=flight.run;
            // The far side of a bridge may lean away.
            if(flight.UpperIsB)end+=flight.slack;else gap+=flight.slack;
            var strip=new Strip{flight=flight,knots=knots,half=half-Walkway.Side,start=-gap-Past,end=end+Past};
            // Up to the edge the stairs take floor of the lower deck, from there on of the upper one.
            float edge=flight.outside?flight.run:flight.over;
            var around=Box(flight,half+Aside+Apron,-gap-Onto,end+Onto);
            foreach(var floor in new[]{upper,lower})if(floor!=null)floor.core=Clipper.Difference(floor.core,around,FillRule.NonZero);
            if(edge>0&&lower!=null)lower.safe=Clipper.Difference(lower.safe,Box(flight,half+Aside,-early,edge+Past),FillRule.NonZero);
            if(!flight.outside&&upper!=null)upper.safe=Clipper.Difference(upper.safe,Box(flight,half+Aside,edge-Past,flight.run+early),FillRule.NonZero);
            var path=Box(flight,strip.half,strip.start,strip.end);
            if(flight.tip!=null){
                // On to the path at the outer end, along its side and not square.
                bool down=lower==null;
                var ring=new List<Vector2>(flight.tip);
                float inner=down?strip.end:strip.start,most=down?0:flight.run;
                foreach(var p in ring){float depth=Vector2.Dot(p-flight.foot,flight.inward);most=down?Math.Min(most,depth):Math.Max(most,depth);}
                ring.Add(flight.At(strip.half,inner));ring.Add(flight.At(-strip.half,inner));
                path=new Paths64{Local(ring)};
                if(down)strip.start=most;else strip.end=most;
            }
            var ends=new List<(Floor floor,float near,float far)>{(upper,end,end+Onto),(lower,-gap-Onto,-gap)};
            foreach(var (floor,near,far) in ends)if(floor!=null)
                path.AddRange(Clipper.Intersect(Box(flight,strip.half,near,far),floor.bare,FillRule.NonZero));
            strip.path=Clipper.Union(path,FillRule.NonZero);
            strip.start=Math.Min(strip.start,-gap-Onto);strip.end=Math.Max(strip.end,end+Onto);
            strips.Add(strip);
        }
        // Heights of a walk, with points added where a slope begins and ends. The added ones stand out a little,
        // because the game cannot divide an area along points in one line.
        void Raise(List<Vector2> ring,List<Floor> floors){
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var b=ring[(i+1)%ring.Count];
                foreach(var strip in strips){
                    var f=strip.flight;
                    float s0=Vector2.Dot(a-f.foot,f.along),s1=Vector2.Dot(b-f.foot,f.along);
                    if(Math.Abs(Math.Abs(s0)-strip.half)>.005f||Math.Abs(s0-s1)>.005f)continue;
                    float d0=Vector2.Dot(a-f.foot,f.inward),d1=Vector2.Dot(b-f.foot,f.inward),low=Math.Min(d0,d1),high=Math.Max(d0,d1);
                    // Right before the end of the walk a point is left out when the floor is level from there on, the game cannot divide such a stub.
                    bool Stub(float x,float end)=>Math.Abs(x-end)<.15f&&Math.Abs(Walkway.Level(strip.knots,x,f)-Walkway.Level(strip.knots,end,f))<.02f;
                    var more=strip.knots.FindAll(k=>k.x>low+.02f&&k.x<high-.02f&&!Stub(k.x,low)&&!Stub(k.x,high));
                    // Two slopes may meet in one place, it is one point all the same.
                    for(int k=more.Count-1;k>0;k--)if(more[k].x-more[k-1].x<.02f)more.RemoveAt(k);
                    if(d1<d0)more.Reverse();
                    ring.InsertRange(i+1,more.ConvertAll(k=>{
                        float t=(k.x-low)/(high-low);
                        return f.At(s0+Math.Sign(s0)*(.01f+.16f*t*(1-t)),k.x);
                    }));
                    i+=more.Count;break;
                }
            }
            var levels=new List<float>();
            foreach(var p in ring)levels.Add(Height(p,floors));
            walkLevels.Add(levels);
        }
        float Height(Vector2 p,List<Floor> floors){
            foreach(var strip in strips){
                var f=strip.flight;
                float side=Math.Abs(Vector2.Dot(p-f.foot,f.along)),depth=Vector2.Dot(p-f.foot,f.inward);
                if(side<strip.half+.06f&&depth>strip.start-.01f&&depth<strip.end+.01f)return Walkway.Level(strip.knots,depth,f);
            }
            var at=new Point64((long)Math.Round(Vector2.Dot(p-origin,u)*Scale),(long)Math.Round(Vector2.Dot(p-origin,v)*Scale));
            foreach(var floor in floors){
                int inside=0;
                foreach(var path in floor.deck)if(Clipper.PointInPolygon(at,path)!=PointInPolygonResult.IsOutside)inside+=Clipper.IsPositive(path)?1:-1;
                if(inside>0)return floor.level;
            }
            return floors[0].level;
        }
        // The walk around a floor and the cells inside it, before any stairs.
        bool Lay(Floor floor,List<Part> parts,List<List<Vector2>[]> shared,Style settings,bool park,List<List<Vector2>> taken){
            var deck=new Paths64();
            var furniture=new Paths64();
            for(int i=0;i<parts.Count;i++){
                var part=parts[i];
                if(part.points.Count<3)return false;
                var border=part.style.Border(part.points);var path=Local(border);
                deck.Add(path);
                if(part.style.seating==0||part.floats)continue;
                var stretches=Seating.Stretches(border,part.style,shared[i]);
                if(stretches==null){furniture.Add(path);continue;}
                // On a narrow deck the walk gives way only to the sides that have furniture.
                var lines=new Paths64();
                foreach(var line in Seating.Lines(border,part.style,stretches,shared[i])){
                    var one=new Path64();foreach(var q in line)one.Add(new Point64((long)Math.Round(Vector2.Dot(q-origin,u)*Scale),(long)Math.Round(Vector2.Dot(q-origin,v)*Scale)));
                    lines.Add(one);
                }
                if(lines.Count>0)furniture.AddRange(Clipper.Intersect(Clipper.InflatePaths(lines,1380,JoinType.Miter,EndType.Butt),new Paths64{path},FillRule.NonZero));
            }
            deck=Clipper.Union(deck,FillRule.NonZero);
            // Sides this close are one side for the exits and the rails, so they are for the walk.
            if(parts.Count>1&&deck.Count>1){
                double touch=Join.Touch*Scale*.5+1;
                deck.AddRange(Clipper.InflatePaths(Clipper.InflatePaths(deck,touch,JoinType.Miter,EndType.Polygon),-touch,JoinType.Miter,EndType.Polygon));
                deck=Clipper.Union(deck,FillRule.NonZero);
            }
            var bare=Clipper.InflatePaths(deck,-420,JoinType.Miter,EndType.Polygon);
            var safe=bare;
            if(furniture.Count>0){
                var deeper=Clipper.InflatePaths(deck,-1380,JoinType.Miter,EndType.Polygon);
                safe=Clipper.Union(Clipper.Difference(safe,furniture,FillRule.NonZero),deeper,FillRule.NonZero);
            }
            // People walk around the loungers.
            if(taken.Count>0)safe=Clipper.Difference(safe,Clipper.Union(new Paths64(taken.ConvertAll(Local)),FillRule.NonZero),FillRule.NonZero);
            foreach(var part in parts)
                if(Clipper.Intersect(safe,new Paths64{Local(part.points)},FillRule.NonZero).Count==0)return false;
            // Every contour has a walk of its own width along its edge.
            long Gap(Part part)=>(long)Math.Round(Math.Max(1,Math.Min(10,part.style.walkWidth))*Scale);
            var gaps=new SortedSet<long>();foreach(var part in parts)gaps.Add(Gap(part));
            // The contours with this width, a little over the joint: the decks may stand a few centimetres apart.
            Paths64 Area(long gap){
                var area=new Paths64();foreach(var part in parts)if(Gap(part)==gap)area.Add(Local(part.style.Border(part.points)));
                return Clipper.InflatePaths(Clipper.Union(area,FillRule.NonZero),Join.Touch*Scale*.5+1,JoinType.Miter,EndType.Polygon);
            }
            long tile=(long)Math.Round(Math.Max(0,Math.Min(300,settings.tileSize))*Scale);
            var core=Clipper.InflatePaths(safe,-gaps.Min,JoinType.Miter,EndType.Polygon);
            foreach(long gap in gaps)if(gap!=gaps.Min){
                var wide=Clipper.Difference(Area(gap),Clipper.InflatePaths(safe,-gap,JoinType.Miter,EndType.Polygon),FillRule.NonZero);
                core=Clipper.Difference(core,wide,FillRule.NonZero);
            }
            if(park&&core.Count!=0&&tile>0){
                var cuts=new Paths64();
                var bounds=Clipper.GetBounds(core);
                foreach(long gap in gaps){
                    var bands=new Paths64();
                    Bands(bands,bounds,true,tile,gap,gaps.Max);
                    Bands(bands,bounds,false,tile,gap,gaps.Max);
                    if(gaps.Count>1&&bands.Count>0)bands=Clipper.Intersect(bands,Area(gap),FillRule.NonZero);
                    cuts.AddRange(bands);
                }
                if(cuts.Count>0)core=Clipper.Difference(core,cuts,FillRule.NonZero);
            }
            floor.deck=deck;floor.bare=bare;floor.safe=safe;floor.core=core;
            return true;
        }
    }
}

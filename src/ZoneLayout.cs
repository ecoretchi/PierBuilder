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
        // People do not cross from one area to another, even side by side. So a walk around a hole stays in one piece
        // and gets a slit no wider than a finger, which opens the hole to the outside.
        Paths64 Slit(Paths64 paths){
            for(int guard=0;guard<4096;guard++){
                var hole=paths.Find(p=>!Clipper.IsPositive(p));
                if(hole==null)return paths;
                Path64 best=null;double least=double.MaxValue;
                for(int i=0;i<hole.Count;i++){
                    var a=hole[i];var b=hole[(i+1)%hole.Count];
                    double dx=b.X-a.X,dy=b.Y-a.Y,length=Math.Sqrt(dx*dx+dy*dy);
                    if(length<20)continue;
                    dx/=length;dy/=length;
                    // The walk lies to the left of its outline, around a hole too.
                    double nx=-dy,ny=dx;
                    foreach(double share in new[]{.5,.3,.7}){
                        double x=a.X+(b.X-a.X)*share,y=a.Y+(b.Y-a.Y)*share,far=double.MaxValue;
                        bool own=false;
                        foreach(var other in paths)for(int k=0;k<other.Count;k++){
                            if(other==hole&&k==i)continue;
                            var c=other[k];var d=other[(k+1)%other.Count];
                            double ex=d.X-c.X,ey=d.Y-c.Y,cross=nx*ey-ny*ex;
                            if(Math.Abs(cross)<1e-6)continue;
                            double t=((c.X-x)*ey-(c.Y-y)*ex)/cross,s=((c.X-x)*ny-(c.Y-y)*nx)/cross;
                            // A cut that ends at its own hole would tear a piece off.
                            if(t>1&&s>=-1e-6&&s<=1+1e-6&&t<far){far=t;own=other==hole;}
                        }
                        if(own||far==double.MaxValue)continue;
                        Point64 At(double along,double out_)=>new Point64((long)Math.Round(x+dx*along+nx*out_),(long)Math.Round(y+dy*along+ny*out_));
                        var cut=new Path64{At(-3,-2),At(3,-2),At(3,far+2),At(-3,far+2)};
                        double cost=far;
                        foreach(var strip in strips)if(Clipper.Intersect(strip.path,new Paths64{cut},FillRule.NonZero).Count>0)cost+=1e9;
                        if(cost<least){least=cost;best=cut;}
                    }
                }
                if(best==null)throw new InvalidOperationException("Area hole without a way out");
                paths=Clipper.Difference(paths,new Paths64{best},FillRule.NonZero);
            }
            throw new InvalidOperationException("Invalid area subdivision");
        }
        // Cut a regular lattice out of the usable interior. Only the tiles at
        // the outside are clipped; a full tile never includes the gap.
        static void Bands(Paths64 cuts,Rect64 bounds,bool horizontal,long tile,long gap){
            long lo=horizontal?bounds.top:bounds.left, hi=horizontal?bounds.bottom:bounds.right;
            long pitch=tile+gap;
            long count=(hi-lo+gap+pitch-1)/pitch;
            long first=(lo+hi-(count-2)*pitch-gap)/2;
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
            for(int first=0;first<home.Length;first++){
                if(home[first]!=null)continue;
                var together=new List<Part>();
                var floor=new Floor{level=plan.Level(first),net=floors.Count};
                for(int i=first;i<home.Length;i++)if(home[i]==null&&plan.Flush(first,i)){home[i]=floor;together.Add(plan.parts[i]);}
                if(!layout.Lay(floor,together,plan.parts[0].style,park))return null;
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
                // Only decks joined by stairs are kept in one piece, all the others are divided as they always were.
                bool joined=links!=null&&links.Exists(link=>link.flight?.cut!=null&&home[link.partA].net==net);
                if(joined)layout.Emit(layout.Slit(Clipper.Union(walk,FillRule.NonZero)),layout.walks);
                else layout.Halve(walk,layout.walks);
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
            float gap=Math.Max(flight.Gap(-half),flight.Gap(half));
            var strip=new Strip{flight=flight,knots=knots,half=half-Walkway.Side,start=-gap-Past,end=flight.run+Past};
            // On to the path at the outer end.
            if(lower==null)strip.start-=flight.beyond;
            if(upper==null)strip.end+=flight.beyond;
            var stands=flight.outside?lower:upper;
            var closed=flight.outside?Box(flight,half+Aside,-early,flight.run+Past):Box(flight,half+Aside,-Past,flight.run+early);
            var around=Box(flight,half+Aside+Apron,-gap-Onto,flight.run+Onto);
            foreach(var floor in new[]{upper,lower})if(floor!=null)floor.core=Clipper.Difference(floor.core,around,FillRule.NonZero);
            if(stands!=null)stands.safe=Clipper.Difference(stands.safe,closed,FillRule.NonZero);
            var path=Box(flight,strip.half,strip.start,strip.end);
            var ends=new List<(Floor floor,float near,float far)>{(upper,flight.run,flight.run+Onto),(lower,-gap-Onto,-gap)};
            foreach(var (floor,near,far) in ends)if(floor!=null)
                path.AddRange(Clipper.Intersect(Box(flight,strip.half,near,far),floor.bare,FillRule.NonZero));
            strip.path=Clipper.Union(path,FillRule.NonZero);
            strip.start=Math.Min(strip.start,-gap-Onto);strip.end=Math.Max(strip.end,flight.run+Onto);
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
                    var more=strip.knots.FindAll(k=>k.x>low+.02f&&k.x<high-.02f);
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
        bool Lay(Floor floor,List<Part> parts,Style settings,bool park){
            var deck=new Paths64();
            var furniture=new Paths64();
            foreach(var part in parts){
                if(part.points.Count<3)return false;
                var path=Local(part.style.Border(part.points));
                deck.Add(path);
                if(part.style.seating!=0)furniture.Add(path);
            }
            deck=Clipper.Union(deck,FillRule.NonZero);
            var bare=Clipper.InflatePaths(deck,-420,JoinType.Miter,EndType.Polygon);
            var safe=bare;
            if(furniture.Count>0){
                var deeper=Clipper.InflatePaths(deck,-1380,JoinType.Miter,EndType.Polygon);
                safe=Clipper.Union(Clipper.Difference(safe,furniture,FillRule.NonZero),deeper,FillRule.NonZero);
            }
            foreach(var part in parts)
                if(Clipper.Intersect(safe,new Paths64{Local(part.points)},FillRule.NonZero).Count==0)return false;
            long gap=(long)Math.Round(Math.Max(1,Math.Min(10,settings.walkWidth))*Scale);
            long tile=(long)Math.Round(Math.Max(0,Math.Min(300,settings.tileSize))*Scale);
            var core=Clipper.InflatePaths(safe,-gap,JoinType.Miter,EndType.Polygon);
            if(park&&core.Count!=0&&tile>0){
                var cuts=new Paths64();
                var bounds=Clipper.GetBounds(core);
                Bands(cuts,bounds,true,tile,gap);
                Bands(cuts,bounds,false,tile,gap);
                if(cuts.Count>0)core=Clipper.Difference(core,cuts,FillRule.NonZero);
            }
            floor.deck=deck;floor.bare=bare;floor.safe=safe;floor.core=core;
            return true;
        }
    }
}

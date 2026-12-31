using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    [Flags] internal enum MoorSide { Left=1, Right=2, Both=3 }

    // Why nothing fits into a berth. Ordered by how far the checks got.
    internal enum BerthIssue { None, Deck, Passage, Boat, Land, Shallow, UnknownDepth, UnknownDraft }

    // A walkway by its axis, left and right being those of somebody walking along it,
    // or a contour by its ring, with boats along every outer edge that has room for them.
    // Every one has its own boats and its own settings.
    internal sealed class Branch
    {
        internal string id;
        internal List<Vector2> axis;
        internal float width=2.5f;
        // A contour, walked either way from any corner. The axis, the width and the sides mean nothing then.
        internal List<Vector2> ring;
        internal MoorSide sides=MoorSide.Both;
        internal List<BoatType> types=new List<BoatType>();
        // Boats lie along the edge, or with an end to it.
        internal bool alongside;
        internal float interval=3,fill=1;
        internal bool random=true;
        internal int seed;
        // Spots on the water the player keeps free: a place with one of them inside takes no boat.
        internal List<Vector2> bars=new List<Vector2>();
    }

    // A chosen type by the measures the layout was made for. A model that is
    // gone stays in the list with here=false: it keeps its berths, unseen.
    internal struct BoatType
    {
        internal BoatModel model;
        internal bool here;
    }

    internal sealed class Marina
    {
        internal List<Branch> branches=new List<Branch>();
        // Other decks and Passage.Zones. The pontoons themselves are added by the layout.
        internal List<List<Vector2>> decks,zones;
        // Depth in metres from the water level down to the bed, zero or less on land, null when not known.
        internal Func<Vector2,float?> depth;
        internal float underKeel=.3f;
    }

    internal sealed class Berth
    {
        // The branch, the segment of its axis, the side and the number on that side.
        // On a contour the edge, counted from the leftmost corner against the clock, and the number on it. No side there.
        internal string key,branch;
        internal MoorSide side;
        internal int segment,index;
        internal Vector2 edge,outward;
        // Metres of the edge from the middle of this place to the middle of the gap beside it.
        internal float half;
        internal BerthIssue issue;
        // Types that can lie here, as indices of Branch.types.
        internal readonly List<int> fits=new List<int>();
        // Types that only lack a known depth.
        internal readonly List<int> unsure=new List<int>();
        internal bool Open=>fits.Count>0;
        // Chosen for every open berth, filled or not.
        internal int type=-1;
        internal bool filled,visible;
        // Closed by the player. On its own contour it still holds its room and its turn in the filling, so no boat there moves.
        // The boats of other contours may use the water.
        internal bool barred;
        // Outline of the chosen boat, the origin of its prefab and the direction of its local z.
        // Which end is the bow is not known, so the direction says nothing about it.
        internal Vector2 origin,forward;
        internal List<Vector2> hull;
    }

    internal struct BerthCount { internal int capacity,filled,visible; }

    internal sealed class Berths
    {
        // Between a hull and any deck, its own pontoon included.
        internal const float Fender=.3f;
        // Distance between depth samples under a hull. A shoal narrower than this can slip through.
        internal const float Sample=1;

        // Every place of the grid, blocked ones included.
        internal readonly List<Berth> all=new List<Berth>();
        // Over all branches.
        internal int Capacity,Filled,Visible;
        readonly Dictionary<string,BerthCount> counts=new Dictionary<string,BerthCount>(StringComparer.Ordinal);
        internal BerthCount Of(string branch)=>counts.TryGetValue(branch,out var count)?count:default;

        internal static Berths Lay(Marina m){
            var result=new Berths();
            // The caller's order of branches does not matter: the lower id goes first and keeps its boats,
            // whatever the later ones are set to.
            var branches=new List<Branch>(m.branches);
            branches.Sort((a,b)=>string.CompareOrdinal(a.id,b.id));
            for(int i=1;i<branches.Count;i++)if(branches[i].id==branches[i-1].id)throw new ArgumentException("Branch id twice: "+branches[i].id);
            var decks=new List<List<Vector2>>(m.decks??new List<List<Vector2>>());
            var sides=new List<(List<Vector2> left,List<Vector2> right)>();
            var rings=new List<List<Vector2>>();
            foreach(var branch in branches){
                var ring=branch.ring==null?null:Ring(branch.ring);
                rings.Add(ring);
                if(branch.ring!=null){sides.Add((null,null));if(ring!=null)decks.Add(ring);continue;}
                WalkPath.Sides(branch.axis,branch.width,out var left,out var right);
                sides.Add((left,right));
                if(left!=null)for(int i=0;i+1<left.Count;i++)decks.Add(new List<Vector2>{left[i],left[i+1],right[i+1],right[i]});
            }
            var taken=new List<Taken>();
            for(int i=0;i<branches.Count;i++){
                var branch=branches[i];
                var usable=Usable(branch);
                float cell=0;
                foreach(int t in usable){Measure(branch,branch.types[t].model,out float across,out _);cell=Math.Max(cell,across);}
                int start=result.all.Count;
                if(cell>0&&sides[i].left!=null)
                    for(int segment=0;segment+1<sides[i].left.Count;segment++)
                        foreach(var side in new[]{MoorSide.Left,MoorSide.Right}){
                            if((branch.sides&side)==0)continue;
                            var line=side==MoorSide.Left?sides[i].left:sides[i].right;
                            var other=side==MoorSide.Left?sides[i].right:sides[i].left;
                            result.Row(m,branch,usable,segment,side,line[segment],line[segment+1],
                                (line[segment+1]+other[segment+1]-line[segment]-other[segment])*.5f,cell,decks,taken);
                        }
                if(cell>0&&rings[i]!=null)
                    for(int edge=0;edge<rings[i].Count;edge++)result.Edge(m,branch,usable,edge,rings[i],cell,decks,taken);
                result.Choose(branch,result.all.GetRange(start,result.all.Count-start));
            }
            return result;
        }
        struct Taken { internal string branch;internal List<Vector2> hull;internal bool barred; }
        // A boat of unknown draft lies nowhere, so it has no say in the grid either.
        // Alone it still gets one, for the reason to be seen at the places.
        static List<int> Usable(Branch branch){
            var known=new List<int>();var unknown=new List<int>();
            for(int t=0;t<branch.types.Count;t++){
                var model=branch.types[t].model;
                if(model!=null)(model.TryDraft(out _)?known:unknown).Add(t);
            }
            return known.Count>0?known:unknown;
        }
        // Metres of the edge from one place to the next, zero without boats.
        internal static float Step(Branch branch){
            float cell=0;
            foreach(int t in Usable(branch)){Measure(branch,branch.types[t].model,out float across,out _);cell=Math.Max(cell,across);}
            return cell>0?cell+Interval(branch):0;
        }
        static float Interval(Branch branch)=>Finite(branch.interval)?Math.Max(0,branch.interval):0;

        // The grid stands in the middle of the edge, so the same edge walked the other way has the same places.
        void Row(Marina m,Branch branch,List<int> usable,int segment,MoorSide side,Vector2 from,Vector2 to,Vector2 axis,float cell,
            List<List<Vector2>> decks,List<Taken> taken){
            var span=to-from;float length=span.magnitude;
            // A corner can turn a short inner edge inside out.
            if(length<cell-.001f||Vector2.Dot(span,axis)<=0)return;
            var u=span/length;
            Fill(m,branch,usable,segment,side,0,from,u,side==MoorSide.Left?new Vector2(-u.y,u.x):new Vector2(u.y,-u.x),0,length,cell,decks,taken);
        }
        // One edge of a contour. What other decks and passages leave of it gets a grid of its own,
        // so a neighbour at one end does not cost the other end its places.
        void Edge(Marina m,Branch branch,List<int> usable,int edge,List<Vector2> ring,float cell,List<List<Vector2>> decks,List<Taken> taken){
            var from=ring[edge];var span=ring[(edge+1)%ring.Count]-from;float length=span.magnitude;
            if(length<cell-.001f)return;
            var u=span/length;var outward=new Vector2(u.y,-u.x);
            float away=float.MaxValue;
            foreach(int t in usable){Measure(branch,branch.types[t].model,out _,out float deep);away=Math.Min(away,deep);}
            var shut=new List<Vector2>();
            foreach(var deck in decks)Shade(deck,from,u,outward,Touching,away+2*Fender,Fender,length,shut);
            if(m.zones!=null)foreach(var zone in m.zones)Shade(zone,from,u,outward,Fender+Touching,away+Fender,0,length,shut);
            shut.Sort((a,b)=>a.x.CompareTo(b.x));
            float at=0;int number=0;
            foreach(var s in shut){
                if(s.x>at)number=Fill(m,branch,usable,edge,0,number,from,u,outward,at,Math.Min(s.x,length),cell,decks,taken);
                at=Math.Max(at,s.y);
            }
            Fill(m,branch,usable,edge,0,number,from,u,outward,at,length,cell,decks,taken);
        }
        // Less than this is contact, not water taken away.
        const float Touching=.02f;
        // Parts of the edge in front of which the area comes between two distances from it, widened by the margin.
        static void Shade(List<Vector2> area,Vector2 from,Vector2 u,Vector2 outward,float near,float far,float margin,float length,List<Vector2> shut){
            if(area==null||area.Count<3)return;
            int n=area.Count;var p=new List<Vector2>(n);var cuts=new List<float>{-margin,length+margin};
            bool reaches=false;
            foreach(var q in area){var local=new Vector2(Vector2.Dot(q-from,u),Vector2.Dot(q-from,outward));p.Add(local);reaches|=local.y>near;}
            if(!reaches)return;
            // Between two neighbouring cuts the area looks the same all the way, so the middle speaks for the whole.
            for(int i=0;i<n;i++){
                Vector2 a=p[i],b=p[(i+1)%n];cuts.Add(a.x);
                foreach(float level in new[]{near,far})if(a.y>level!=b.y>level)cuts.Add(a.x+(b.x-a.x)*((level-a.y)/(b.y-a.y)));
            }
            cuts.Sort();
            var heights=new List<float>();
            for(int i=0;i+1<cuts.Count;i++){
                float lo=Math.Max(cuts[i],-margin),hi=Math.Min(cuts[i+1],length+margin),x=(lo+hi)*.5f;
                if(hi-lo<1e-4f)continue;
                heights.Clear();
                for(int k=0;k<n;k++){Vector2 a=p[k],b=p[(k+1)%n];if(a.x>x!=b.x>x)heights.Add(a.y+(b.y-a.y)*((x-a.x)/(b.x-a.x)));}
                heights.Sort();
                for(int k=0;k+1<heights.Count;k+=2)if(heights[k]<far&&heights[k+1]>near){shut.Add(new Vector2(lo-margin,hi+margin));break;}
            }
        }
        // The same ring whichever corner it starts at and whichever way it is walked: against the clock from
        // the leftmost corner, and without points that stand in the middle of a straight edge.
        static List<Vector2> Ring(List<Vector2> points){
            var p=new List<Vector2>();
            foreach(var q in points){
                if(!Finite(q.x)||!Finite(q.y))return null;
                if(p.Count==0||(p[p.Count-1]-q).sqrMagnitude>1e-6f)p.Add(q);
            }
            while(p.Count>1&&(p[0]-p[p.Count-1]).sqrMagnitude<=1e-6f)p.RemoveAt(p.Count-1);
            int n=p.Count,first=0;double area=0;
            if(n<3)return null;
            for(int i=0;i<n;i++){
                Vector2 a=p[i]-p[0],b=p[(i+1)%n]-p[0];area+=(double)a.x*b.y-(double)a.y*b.x;
                if(p[i].x<p[first].x||p[i].x==p[first].x&&p[i].y<p[first].y)first=i;
            }
            if(Math.Abs(area)<.02)return null;
            int step=area>0?1:n-1;
            var ring=new List<Vector2>{p[first]};var passed=new List<Vector2>();
            for(int i=1;i<n;i++){
                var q=p[(first+i*step)%n];var next=p[(first+(i+1)*step)%n];
                passed.Add(q);
                Vector2 a=ring[ring.Count-1],way=next-a;float length=way.magnitude;
                // All the points left out so far have to lie on the new edge, or a slow curve would come out straight.
                bool straight=length>.001f;
                foreach(var o in passed){
                    if(!straight)break;
                    var d=o-a;float along=Vector2.Dot(d,way)/length;
                    straight=along>=0&&along<=length&&Math.Abs(d.x*way.y-d.y*way.x)/length<.01f;
                }
                if(!straight){ring.Add(q);passed.Clear();}
            }
            return ring.Count<3?null:ring;
        }
        // A row between two marks on an edge, in the middle of them. Returns the number for the next place.
        int Fill(Marina m,Branch branch,List<int> usable,int segment,MoorSide side,int number,Vector2 from,Vector2 u,Vector2 outward,
            float start,float end,float cell,List<List<Vector2>> decks,List<Taken> taken){
            float length=end-start,interval=Interval(branch);
            if(length<cell-.001f)return number;
            int count=(int)Math.Floor((length+interval)/(cell+interval)+1e-4f);
            float first=start+(length-count*cell-(count-1)*interval)*.5f+cell*.5f;
            for(int i=0;i<count;i++){
                int k=number+i;
                var berth=new Berth{branch=branch.id,key=branch.id+"/"+segment+(side==MoorSide.Left?"/L/":side==MoorSide.Right?"/R/":"/E/")+k,segment=segment,side=side,index=k,
                    edge=from+u*(first+i*(cell+interval)),outward=outward,half=(cell+interval)*.5f};
                float across=0,away=0;
                foreach(int t in usable){
                    var model=branch.types[t].model;
                    var issue=Check(m,branch,model,berth,decks,taken);
                    if(issue>berth.issue)berth.issue=issue;
                    if(issue==BerthIssue.UnknownDepth)berth.unsure.Add(t);
                    if(issue!=BerthIssue.None)continue;
                    berth.fits.Add(t);
                    Measure(branch,model,out float wide,out float deep);
                    across=Math.Max(across,wide);away=Math.Max(away,deep);
                }
                all.Add(berth);
                if(!berth.Open)continue;
                berth.issue=BerthIssue.None;
                berth.type=branch.random?Draw(branch,berth):Turn(usable,berth);
                Seat(branch,berth);
                berth.barred=Barred(branch.bars,berth.hull);
                // Room for any type that fits, so neither the choice nor the filling moves the neighbours.
                taken.Add(new Taken{branch=branch.id,hull=Box(berth,across,away,0),barred=berth.barred});
            }
            return number+count;
        }
        static void Measure(Branch m,BoatModel model,out float across,out float away){
            across=m.alongside?model.Length:model.Width;away=m.alongside?model.Width:model.Length;
        }
        static List<Vector2> Box(Berth b,float across,float away,float margin){
            var u=new Vector2(b.outward.y,-b.outward.x)*(across*.5f+margin);
            var near=b.edge+b.outward*(Fender-margin);var far=b.edge+b.outward*(Fender+away+margin);
            return new List<Vector2>{near-u,near+u,far+u,far-u};
        }
        static BerthIssue Check(Marina m,Branch branch,BoatModel model,Berth berth,List<List<Vector2>> decks,List<Taken> taken){
            Measure(branch,model,out float across,out float away);
            var hull=Box(berth,across,away,0);
            if(Hits(Box(berth,across,away,Fender),decks))return BerthIssue.Deck;
            // A zone has its own margin already.
            if(Hits(hull,m.zones))return BerthIssue.Passage;
            // The interval is a matter of one pontoon. Boats of another one stay a fender away.
            var own=Box(berth,across,away,Math.Min(Interval(branch),Fender));var foreign=Box(berth,across,away,Fender);
            foreach(var other in taken){
                if(other.barred&&other.branch!=branch.id)continue;
                var mine=other.branch==branch.id?own:foreign;
                if(!Apart(mine,other.hull)&&!Apart(other.hull,mine)&&Join.InteriorsOverlap(mine,other.hull))return BerthIssue.Boat;
            }
            if(!model.TryDraft(out float draft))return BerthIssue.UnknownDraft;
            float need=draft+(Finite(m.underKeel)?Math.Max(0,m.underKeel):0);
            if(m.depth==null)return BerthIssue.UnknownDepth;
            var a=hull[0];var side=hull[1]-a;var deep=hull[3]-a;
            int n=Math.Max(1,(int)Math.Ceiling(side.magnitude/Sample)),k=Math.Max(1,(int)Math.Ceiling(deep.magnitude/Sample));
            bool shallow=false,unknown=false;
            for(int i=0;i<=n;i++)for(int j=0;j<=k;j++){
                var d=m.depth(a+side*(i/(float)n)+deep*(j/(float)k));
                if(d==null||!Finite(d.Value)){unknown=true;continue;}
                if(d.Value<=0)return BerthIssue.Land;
                shallow|=d.Value<need;
            }
            return shallow?BerthIssue.Shallow:unknown?BerthIssue.UnknownDepth:BerthIssue.None;
        }
        static bool Hits(List<Vector2> hull,List<List<Vector2>> areas){
            if(areas!=null)foreach(var area in areas)if(!Apart(hull,area)&&Join.InteriorsOverlap(hull,area))return true;
            return false;
        }
        // A side of the box with the whole area beyond it. Tells most of the pairs apart without cutting outlines.
        static bool Apart(List<Vector2> box,List<Vector2> area){
            if(area==null||area.Count<3)return true;
            var middle=(box[0]+box[2])*.5f;
            for(int i=0;i<4;i++){
                var a=box[i];var span=box[(i+1)%4]-a;var out1=new Vector2(-span.y,span.x);
                // A millimetre of rounding. The exact test forgives five.
                float slack=-.001f*span.magnitude;
                if(Vector2.Dot(middle-a,out1)>0)out1=-out1;
                bool beyond=true;
                for(int k=0;k<area.Count&&beyond;k++)beyond=Vector2.Dot(area[k]-a,out1)>=slack;
                if(beyond)return true;
            }
            return false;
        }

        void Choose(Branch branch,List<Berth> places){
            var open=places.FindAll(b=>b.Open);
            // The filled berths are the first ones in an order that depends on the seed and the keys alone:
            // a higher filling adds boats and moves none.
            var order=new List<Berth>(open);
            order.Sort((a,b)=>{int by=Hash(branch.seed,"fill",a.key).CompareTo(Hash(branch.seed,"fill",b.key));return by!=0?by:string.CompareOrdinal(a.key,b.key);});
            int full=(int)Math.Floor(open.Count*(Finite(branch.fill)?Mathf.Clamp01(branch.fill):0)+.5f);
            var count=new BerthCount{capacity=open.FindAll(b=>!b.barred).Count};
            for(int i=0;i<full;i++){
                if(order[i].barred)continue;
                order[i].filled=true;count.filled++;
                order[i].visible=branch.types[order[i].type].here;
                if(order[i].visible)count.visible++;
            }
            counts[branch.id]=count;
            Capacity+=count.capacity;Filled+=count.filled;Visible+=count.visible;
        }
        internal static bool Barred(List<Vector2> bars,List<Vector2> hull)=>bars.Exists(q=>Picking.Contains(hull,q));
        // The spot that closes a place: near the edge, in the middle of it, so a boat of any size there covers it.
        internal static Vector2 Bar(Berth b)=>b.edge+b.outward*(Fender+Math.Min(1,(b.hull[2]-b.hull[1]).magnitude*.5f));
        // The highest draw of the types wins. A new type only takes berths over, the others keep their boats.
        static int Draw(Branch m,Berth b){
            int best=-1;ulong top=0;
            foreach(int t in b.fits){
                ulong roll=Hash(m.seed,"type",b.key+"|"+m.types[t].model.key);
                if(best<0||roll>top||roll==top&&string.CompareOrdinal(m.types[t].model.key,m.types[best].model.key)<0){best=t;top=roll;}
            }
            return best;
        }
        // Without the draw the types take turns along the edge. One that does not fit gives way to the next.
        static int Turn(List<int> usable,Berth b){
            for(int i=0;i<usable.Count;i++){int t=usable[(b.index+i)%usable.Count];if(b.fits.Contains(t))return t;}
            return -1;
        }
        static void Seat(Branch m,Berth b){
            var model=m.types[b.type].model;
            Measure(m,model,out float across,out float away);
            b.hull=Box(b,across,away,0);
            var keel=m.alongside?new Vector2(b.outward.y,-b.outward.x):b.outward;
            // Local x points to (f.y,-f.x) when local z points to f.
            b.forward=model.AlongZ?keel:new Vector2(-keel.y,keel.x);
            var right=new Vector2(b.forward.y,-b.forward.x);
            b.origin=b.edge+b.outward*(Fender+away*.5f)-right*model.Middle.x-b.forward*model.Middle.y;
        }
        // FNV-1a with a final mix. string.GetHashCode differs between runs.
        static ulong Hash(int seed,string use,string key){
            unchecked{
                ulong h=14695981039346656037;
                for(int i=0;i<4;i++)h=(h^(byte)(seed>>(8*i)))*1099511628211;
                foreach(char c in use+":"+key){h=(h^(byte)c)*1099511628211;h=(h^(byte)(c>>8))*1099511628211;}
                h^=h>>33;h*=0xff51afd7ed558ccd;h^=h>>33;h*=0xc4ceb9fe1a85ec53;h^=h>>33;
                return h;
            }
        }
        static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
    }
}

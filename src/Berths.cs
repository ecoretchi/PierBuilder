using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    [Flags] internal enum MoorSide { Left=1, Right=2, Both=3 }

    // Why nothing fits into a berth. Ordered by how far the checks got.
    internal enum BerthIssue { None, Deck, Passage, Boat, Land, Shallow, UnknownDepth, UnknownDraft }

    // A pontoon by its axis. Left and right are those of somebody walking along it.
    // Every pontoon has its own boats and its own settings.
    internal sealed class Branch
    {
        internal string id;
        internal List<Vector2> axis;
        internal float width=2.5f;
        internal MoorSide sides=MoorSide.Both;
        internal List<BoatType> types=new List<BoatType>();
        // Boats lie along the edge, or with an end to it.
        internal bool alongside;
        internal float interval=3,fill=1;
        internal bool random=true;
        internal int seed;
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
        internal string key,branch;
        internal MoorSide side;
        internal int segment,index;
        internal Vector2 edge,outward;
        internal BerthIssue issue;
        // Types that can lie here, as indices of Branch.types.
        internal readonly List<int> fits=new List<int>();
        // Types that only lack a known depth.
        internal readonly List<int> unsure=new List<int>();
        internal bool Open=>fits.Count>0;
        // Chosen for every open berth, filled or not.
        internal int type=-1;
        internal bool filled,visible;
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
            foreach(var branch in branches){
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
                result.Choose(branch,usable,result.all.GetRange(start,result.all.Count-start));
            }
            return result;
        }
        struct Taken { internal string branch;internal List<Vector2> hull; }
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
        static float Interval(Branch branch)=>Finite(branch.interval)?Math.Max(0,branch.interval):0;

        // The grid stands in the middle of the edge, so the same edge walked the other way has the same places.
        void Row(Marina m,Branch branch,List<int> usable,int segment,MoorSide side,Vector2 from,Vector2 to,Vector2 axis,float cell,
            List<List<Vector2>> decks,List<Taken> taken){
            var span=to-from;float length=span.magnitude;
            // A corner can turn a short inner edge inside out.
            if(length<cell-.001f||Vector2.Dot(span,axis)<=0)return;
            var u=span/length;float interval=Interval(branch);
            var outward=side==MoorSide.Left?new Vector2(-u.y,u.x):new Vector2(u.y,-u.x);
            int count=(int)Math.Floor((length+interval)/(cell+interval)+1e-4f);
            float first=(length-count*cell-(count-1)*interval)*.5f+cell*.5f;
            for(int k=0;k<count;k++){
                var berth=new Berth{branch=branch.id,key=branch.id+"/"+segment+(side==MoorSide.Left?"/L/":"/R/")+k,segment=segment,side=side,index=k,
                    edge=from+u*(first+k*(cell+interval)),outward=outward};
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
                // Room for any type that fits, so neither the choice nor the filling moves the neighbours.
                taken.Add(new Taken{branch=branch.id,hull=Box(berth,across,away,0)});
            }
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
            foreach(var other in taken)if(Join.InteriorsOverlap(other.branch==branch.id?own:foreign,other.hull))return BerthIssue.Boat;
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
            if(areas!=null)foreach(var area in areas)if(Join.InteriorsOverlap(hull,area))return true;
            return false;
        }

        void Choose(Branch branch,List<int> usable,List<Berth> places){
            var open=places.FindAll(b=>b.Open);
            foreach(var b in open){
                b.type=branch.random?Draw(branch,b):Turn(usable,b);
                Seat(branch,b);
            }
            // The filled berths are the first ones in an order that depends on the seed and the keys alone:
            // a higher filling adds boats and moves none.
            var order=new List<Berth>(open);
            order.Sort((a,b)=>{int by=Hash(branch.seed,"fill",a.key).CompareTo(Hash(branch.seed,"fill",b.key));return by!=0?by:string.CompareOrdinal(a.key,b.key);});
            var count=new BerthCount{capacity=open.Count,filled=(int)Math.Floor(open.Count*(Finite(branch.fill)?Mathf.Clamp01(branch.fill):0)+.5f)};
            for(int i=0;i<count.filled;i++){
                order[i].filled=true;
                order[i].visible=branch.types[order[i].type].here;
                if(order[i].visible)count.visible++;
            }
            counts[branch.id]=count;
            Capacity+=count.capacity;Filled+=count.filled;Visible+=count.visible;
        }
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

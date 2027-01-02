using UnityEngine;
using System.Collections.Generic;
using System;

namespace PierBuilder
{
    internal sealed partial class Structure : IDisposable
    {
        // Six colors of the boards, the wood of the supports, and the rails and furniture of a preview.
        // After them come what a pontoon has besides wood: its floats, the rubber and the metal,
        // and its posts, its guide piles and the sides of its gangways when they have a colour of their own.
        const int Span=7,Ghost=Span,Hull=Span+1,Rubber=Span+2,Metal=Span+3,Post=Span+4,Pile=Span+5,Side=Span+6,Paints=Span+7;
        // Each contour is a mesh of its own, so changing one leaves the others alone.
        sealed class Contour
        {
            internal GameObject root,still;
            internal readonly Mesh mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            internal readonly Material[] palette=new Material[Paints];
            // What it was drawn from.
            internal string key;
            internal int benches,seats,piles,loungers;
            // Of a pontoon: what stands still while it rocks, and how it does that.
            internal Mesh fixedMesh;internal bool floats;internal Vector3 middle;internal float reach,over;
            internal readonly List<Gangway> gangways=new List<Gangway>();
            internal void Show(bool on){
                root.SetActive(on);if(still!=null)still.SetActive(on);
                foreach(var way in gangways)way.root.SetActive(on&&way.used);
            }
        }
        // A gangway hangs on its hinges and its foot lies on a pontoon, so it moves on its own.
        // upper and lower are the contours at its ends, -1 is the shore.
        sealed class Gangway
        {
            internal GameObject root;
            internal readonly Mesh mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            // The colour belongs to the pontoon, and the contour that draws the gangway may be another one.
            internal Material side;
            internal bool used;internal int upper,lower;internal Vector3 axle,foot;
        }
        readonly GameObject root;
        readonly List<Contour> contours=new List<Contour>();
        readonly Material[] seeds;
        // A preview is drawn again and again, and a contour that is the same as before stays as it is.
        readonly bool preview;
        internal int Benches,Seats,Piles,Loungers;
        // Of the part being drawn, for the benches of the game.
        internal float Level;
        // Shared by all piers: only one is drawn at a time.
        static readonly MeshPen pen=new MeshPen(Paints);
        static Vector3 At(Vector2 p,float h)=>new Vector3(p.x,h,p.y);
        // grain is that of whatever is being built now, deckGrain and postGrain are the two of the part.
        Grain grain,deckGrain,postGrain;
        void Cylinder(Vector2 center,float top,float radius,float depth,int sides,int color)=>
            pen.Cylinder(At(center,top),radius,depth,sides,color,BoardGrain.Seed(At(center,0)),postGrain);
        void Solid(Vector3[] top,float depth,int color)=>
            pen.Solid(top,top[0],BoardGrain.Length(top),BoardGrain.Seed(top[0]),grain,depth,color,color==5?5:4);
        const int brace=Span-1;
        void Beam(Vector2 a,Vector2 b,float y0,float y1,float width,float depth)=>RailBeam(a,b,y0,y1,width,depth,brace);
        void RailBeam(Vector2 a,Vector2 b,float y0,float y1,float width,float depth,int material){
            var axis=(b-a).normalized;
            var side=new Vector2(-axis.y,axis.x)*(width*.5f);
            Solid(new[]{At(a-side,y0),At(a+side,y0),At(b+side,y1),At(b-side,y1)},depth,material);
        }
        public Structure(Material[] mats,bool preview=false){
            root=new GameObject("PierBuilder");
            UnityEngine.Object.DontDestroyOnLoad(root);
            seeds=mats;this.preview=preview;
        }
        static readonly Color Steel=new Color(.46f,.48f,.50f);
        Contour Take(int index){
            while(contours.Count<=index){
                var next=new Contour{root=new GameObject("PierBuilderContour")};
                next.root.transform.SetParent(root.transform,false);
                next.root.AddComponent<MeshFilter>().sharedMesh=next.mesh;
                for(int i=0;i<=Span;i++)next.palette[i]=new Material(seeds[Math.Min(i==Ghost?5:i==Span-1?4:i%4,seeds.Length-1)]);
                next.palette[Post]=new Material(seeds[Math.Min(4,seeds.Length-1)]);
                for(int i=Hull;i<Paints;i++){
                    if(i==Post)continue;
                    var mat=next.palette[i]=new Material(seeds[0]);
                    if(i==Hull)PreviewMaterial.Plain(mat,new Color(.20f,.24f,.28f),.45f,0);
                    else if(i==Rubber)PreviewMaterial.Plain(mat,new Color(.045f,.045f,.05f),.25f,0);
                    else PreviewMaterial.Plain(mat,Steel,.6f,.85f);
                }
                next.root.AddComponent<MeshRenderer>().sharedMaterials=next.palette;
                contours.Add(next);
            }
            return contours[index];
        }
        // Everything the look of one contour depends on, apart from the land.
        static string Key(Plan plan,int index,List<List<Vector2>> rings,bool proceduralRails,List<Link> links){
            var part=plan.parts[index];var text=new System.Text.StringBuilder();
            void Ring(List<Vector2> ring){foreach(var q in ring)text.Append(q.x.ToString("R")).Append(',').Append(q.y.ToString("R")).Append(' ');text.Append('|');}
            text.Append(plan.Level(part).ToString("R")).Append(proceduralRails?"r|":"n|");
            Ring(part.points);
            // The boards of a walkway turn with its axis, and it loses the axis when a point is moved.
            if(part.axis!=null&&part.axis.Count>2)Ring(part.axis);text.Append(part.pathWidth.ToString("R"));
            text.Append(Newtonsoft.Json.JsonConvert.SerializeObject(part.style));
            Bounds(part.points,out var low,out var high);
            // Its rubber gives way to a deck beside it at any height.
            if(part.floats){
                text.Append('~');foreach(var ring in Beside(plan,index))Ring(ring);
                foreach(var (at,half) in MarinaSite.Places(plan,index,links))text.Append(at.x.ToString("R")).Append(',').Append(at.y.ToString("R")).Append(' ').Append(half.ToString("R")).Append(';');
            }
            // The entrances of the others keep loungers away, and a single row turns its back to the other decks.
            if(part.style.loungers!=0)for(int i=0;i<plan.parts.Count;i++)if(i!=index){
                Ring(plan.parts[i].points);
                foreach(var entry in plan.parts[i].style.entries??new List<Opening>())
                    text.Append(i).Append('@').Append(entry.edge).Append(' ').Append(entry.t.ToString("R")).Append(' ').Append(entry.width.ToString("R")).Append(';');
            }
            for(int i=0;i<rings.Count;i++)if(i!=index&&rings[i].Count>0){
                Bounds(rings[i],out var from,out var to);
                if(from.x>high.x+.5f||from.y>high.y+.5f||to.x<low.x-.5f||to.y<low.y-.5f)continue;
                text.Append(i).Append(':');Ring(rings[i]);
            }
            bool linked=Ways.Of(links).Exists(ladder=>ladder.part==index);
            if(links!=null)foreach(var link in links)linked|=link.partA==index||link.partB==index;
            if(linked)text.Append(Stairs.Text(links));
            // A gangway has the colour of its pontoon, which may be another contour.
            if(links!=null)foreach(var link in links)if(link.flight!=null&&link.flight.truss&&link.Owner==index)text.Append('c').Append(SideOf(plan,link));
            return text.ToString();
        }
        static int SideOf(Plan plan,Link link){
            int part=plan.parts[link.Owner].floats?link.Owner:link.Owner==link.partA?link.partB:link.partA;
            return part>=0&&plan.parts[part].floats?plan.parts[part].style.gangColor:-1;
        }
        static List<List<Vector2>> Beside(Plan plan,int index){
            var near=new List<List<Vector2>>();var own=plan.parts[index].points;
            for(int i=0;i<plan.parts.Count;i++)
                if(i!=index&&own.Count>2&&plan.parts[i].points.Count>2&&MarinaSite.Close(own,plan.parts[i].points,1))near.Add(plan.parts[i].points);
            return near;
        }
        void Fitting(Afloat.Box box,float deck,int material){
            var top=box.Area().ConvertAll(q=>At(q,deck+box.top)).ToArray();
            pen.Solid(top,top[0],BoardGrain.Length(top),0,grain,box.depth,material,material);
        }
        static void Bounds(List<Vector2> ring,out Vector2 low,out Vector2 high){
            low=new Vector2(float.MaxValue,float.MaxValue);high=-low;
            foreach(var q in ring){low=Vector2.Min(low,q);high=Vector2.Max(high,q);}
        }
        // links are the flights between the parts of the plan.
        public void Draw(Plan plan,Func<Vector2,float> ground,Func<int,Vector2,Vector2,bool> native=null,bool proceduralRails=true,List<Link> links=null){
            plan.Ensure();
            Benches=Seats=Piles=Loungers=0;
            for(int partIndex=0;partIndex<plan.parts.Count;partIndex++){
                var part=plan.parts[partIndex];
                var style=part.style;style.Ensure(part.points.Count);
                // Without a flight a step between two decks stays railed.
                var rings=plan.Rings(partIndex);
                var view=Take(partIndex);
                string key=preview&&native==null?Key(plan,partIndex,rings,proceduralRails,links):null;
                if(key==null||key!=view.key){
                    int benches=Benches,seats=Seats,piles=Piles,loungers=Loungers;
                    view.key=null;
                    Draw(view,plan,partIndex,rings,ground,native,proceduralRails,links);
                    view.benches=Benches-benches;view.seats=Seats-seats;view.piles=Piles-piles;view.loungers=Loungers-loungers;
                    view.key=key;
                }else{Benches+=view.benches;Seats+=view.seats;Piles+=view.piles;Loungers+=view.loungers;}
                view.Show(true);
            }
            for(int i=plan.parts.Count;i<contours.Count;i++)contours[i].Show(false);
        }
        void Draw(Contour view,Plan plan,int partIndex,List<List<Vector2>> rings,Func<Vector2,float> ground,Func<int,Vector2,Vector2,bool> native,bool proceduralRails,List<Link> links){
                pen.Clear();
                var part=plan.parts[partIndex];var style=part.style;var palette=view.palette;
                const int tint=0;
                float h=Level=plan.Level(part);
                deckGrain=new Grain{turn=style.textureTurn,scale=style.textureScale<=0?1f:style.textureScale};
                postGrain=new Grain{turn=style.postTextureTurn,scale=style.postTextureScale<=0?1f:style.postTextureScale};
                
                var first=style.textureColor?style.BoardWood(0):Color.white;
                int boards=style.Boards();
                bool mixed=style.MixedBoards();
                bool pair=mixed&&boards==2;
                bool trio=mixed&&boards==3;
                var second=style.textureColor?style.BoardWood(1):Color.white;
                var third=style.textureColor?style.BoardWood(2):Color.white;
                for(int i=0;i<Span;i++){
                    Color c;
                    if(i==Span-1)c=(style.postTextureColor?style.BoardWood(0):Color.white)*.58f;
                    else if(trio)c=(i<2?first:i<4?second:third)*(style.variation&&(i%2)==1?.92f:1f);
                    else if(!pair)c=first*(style.variation&&i<4?.88f+.08f*i:1f);
                    else c=(i<2?first:second)*(style.variation&&(i%2)==1?.92f:1f);
                    c.a=1;
                    foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})if(palette[tint+i].HasProperty(key))palette[tint+i].SetColor(key,c);
                    if(i==Span-1)postGrain.tiles=WoodTexture.Apply(palette[tint+i],!preview,style.postTextureGrain,style.postTextureKnots,style.postTextureNoise,style.postTextureWave,style.postTexturePhoto,style.postTextureSharp,style.postTextureKnotSize,!style.postTextureColor,style.postTextureTurn);
                    else deckGrain.tiles=WoodTexture.Apply(palette[tint+i],!preview,style.textureGrain,style.textureKnots,style.textureNoise,style.textureWave,style.texturePhoto,style.textureSharp,style.textureKnotSize,!style.textureColor,style.textureTurn);
                }
                if(style.moorColor>=0){
                    // Painted wood: the grain of the supports under a colour of its own.
                    foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})if(palette[Post].HasProperty(key))palette[Post].SetColor(key,Style.Coat(style.moorColor));
                    WoodTexture.Apply(palette[Post],!preview,style.postTextureGrain,style.postTextureKnots,style.postTextureNoise,style.postTextureWave,style.postTexturePhoto,style.postTextureSharp,style.postTextureKnotSize,false,style.postTextureTurn);
                }
                if(style.pileColor>=0)PreviewMaterial.Plain(palette[Pile],Style.Coat(style.pileColor),.5f,.1f);
                grain=deckGrain;var guides=new List<Vector2>();
                // A contour that has only been started has no points yet.
                var corner=part.points.Count>0?At(part.points[0],h):default;
                var open=Passage.Holes(links,partIndex);var under=Passage.Under(links,partIndex,part.points);open.AddRange(under);open.AddRange(Passage.Ledges(links,partIndex,part.points));
                var boardCuts=open;
                // Guide piles go through holes in the boards. Passage cuts stay on their own list: a stair post must not vanish into a pile hole.
                if(part.floats&&style.Error(part.points)==null){
                    var edge=style.Border(part.points);
                    var beside=Beside(plan,partIndex);var keep=Passage.Zones(links,partIndex);keep.AddRange(under);
                    guides=Afloat.Guides(edge,style,beside,keep,MarinaSite.Places(plan,partIndex,links));
                    if(guides.Count>0){
                        boardCuts=new List<List<Vector2>>(open);
                        foreach(var q in guides)boardCuts.Add(Afloat.Hole(q));
                    }
                }
                var standing=new List<Vector2>();
                // A narrow walkway with turns has boards of its own, everything under them stays the same.
                var turned=style.Error(part.points)==null?TurnBoards.Of(part):null;
                // Nothing of a pontoon stands on the bed, its stairs included.
                var frame=style;var slices=new List<(Vector2[] shape,int row)>();
                if(part.floats){frame=style.Copy();frame.posts=false;}
                if(style.Error(part.points)==null)
                    Deck.Generate(part.points,(a,b,c,d,row)=>{
                        if(turned==null)slices.Add((new[]{a,b,c,d},row));
                    },q=>{
                        if(!Passage.Stands(q,style.diameter*.5f,open))return;
                        standing.Add(q);
                        float depth=h-ground(q)+.6f;
                        if(depth<=style.thickness)return;
                        Piles++;
                        Cylinder(q,h-style.thickness*.5f,style.diameter*.5f,depth,10,tint+Span-1);
                    },frame,(a,b)=>{
                        if(!Passage.Spans(a,b,style,open))return;
                        grain=postGrain;
                        TimberFrame.Span(a,b,h,style,ground,Beam);
                        grain=deckGrain;
                    });
                // What a hole leaves of a board keeps its grain, measured from the same corner.
                if(style.Error(part.points)==null)foreach(var board in turned!=null?BoardRun.Of(turned,style,boardCuts):BoardRun.Of(slices,part.points,style,boardCuts)){
                    float y=h-.003f*(board.row%2);
                    pen.Solid(Array.ConvertAll(board.shape,q=>At(q,y)),corner,board.along,BoardGrain.Seed(partIndex,board.seed,board.number),deckGrain,style.thickness,tint+style.BoardSlot(board.row,board.number),4);
                }
                void Put(Block item){
                    int plain=item.kind==Timber.Steel?Metal:item.kind==Timber.Side?Side:item.kind==Timber.Rubber?Rubber:-1;
                    if(plain>=0){pen.Solid(item.top,item.top[0],BoardGrain.Length(item.top),0,deckGrain,item.depth,plain,plain);return;}
                    bool beam=item.kind==Timber.Beam;
                    grain=beam?postGrain:deckGrain;
                    Solid(item.top,item.depth,beam?brace:item.kind==Timber.Rail?tint+1:tint+style.BoardSlot(item.row));
                }
                // Gangways of this contour, and those whose hinges are bolted to the shore.
                var hung=new List<Link>();var ashore=new List<Flight>();
                if(links!=null&&style.Error(part.points)==null)foreach(var link in links){
                    var flight=link.flight;
                    if(flight!=null&&flight.truss&&link.Upper==partIndex)FlightShape.Anchor(flight,style,Put);
                    if(flight!=null&&flight.truss&&link.Foot==partIndex)FlightShape.Lap(flight,style,Put,true);
                    if(flight==null||link.Owner!=partIndex)continue;
                    if(flight.truss){
                        hung.Add(link);if(link.Upper<0)ashore.Add(flight);
                        continue;
                    }
                    FlightShape.Build(flight,style,Put,area=>Join.Covers(part.points,area)&&!Passage.Meets(area.ToArray(),Passage.Others(links,flight)),flight.outside?null:part.points);
                    FlightShape.Support(flight,frame,part.points,open,standing,(q,top)=>{
                        // Stairs on another deck stand on its boards and do not go through them.
                        bool onDeck=flight.over>0?Vector2.Dot(q-flight.foot,flight.inward)<flight.over:
                            flight.outside&&(link.partB>=0&&flight.shore==null||flight.within&&Picking.Contains(part.points,q));
                        // Where that deck is cut away they go down to the bed, but nothing goes through a pontoon.
                        int lower=link.partB<0?-1:link.Upper==link.partA?link.partB:link.partA;
                        if(onDeck&&lower>=0&&Passage.Under(links,lower,plan.parts[lower].points).Exists(hole=>Picking.Contains(hole,q))){
                            if(plan.parts[lower].floats)return;
                            onDeck=false;
                        }
                        float depth=onDeck?top-flight.low:top-ground(q)+.6f;
                        if(depth<=(onDeck?.05f:style.thickness))return;
                        Piles++;
                        Cylinder(q,top,style.diameter*.5f,depth,10,brace);
                    },Put);
                }
                if(style.Error(part.points)==null)foreach(var ladder in Ways.Of(links))if(ladder.part==partIndex){
                    grain=postGrain;ladder.Build(item=>Solid(item.top,item.depth,brace));
                }
                grain=deckGrain;
                void Piece(Vector2 center,Vector2 u,float width,float depth,float bottom,float height,int material){
                    var x=u*(width*.5f);var z=new Vector2(-u.y,u.x)*(depth*.5f);
                    float y=h+bottom+height;
                    Solid(new[]{At(center-x-z,y),At(center-x+z,y),At(center+x+z,y),At(center+x-z,y)},height,material);
                }
                if(style.Error(part.points)==null){
                    var border=style.Border(part.points);
                    var cuts=Passage.Openings(rings,partIndex,border,links);
                    if(part.floats){
                        var others=Beside(plan,partIndex);var zones=Passage.Zones(links,partIndex);zones.AddRange(under);
                        foreach(var box in Afloat.Floats(part.points,style,open))Fitting(box,h,Hull);
                        Afloat.Edges(border,style,others,zones,box=>{if(!Passage.Meets(box.Area().ToArray(),under))Fitting(box,h,Rubber);},box=>Fitting(box,h,Metal));
                        var places=MarinaSite.Places(plan,partIndex,links);
                        guides=Afloat.Guides(border,style,others,zones,places);
                        foreach(var q in guides)CollarFrame(q,h);
                        foreach(var q in Afloat.Posts(border,style,others,zones,guides,places)){
                            Cylinder(q,h+style.moorHeight,Afloat.PostRadius,style.moorHeight+style.thickness*.5f,10,style.moorColor>=0?Post:brace);
                            Fitting(Collar(q,Afloat.PostRadius+.02f,style.moorHeight+.04f),h,Metal);
                        }
                        // Loungers come after the benches, whose numbers in a save stay the same.
                    }
                    var furnish=style;
                    // The edge of a pontoon belongs to the posts and its middle to the loungers.
                    if(part.floats){furnish=style.Copy();furnish.rail=false;furnish.seating=0;}
                    bool network=proceduralRails==false&&part.Railed&&!RailPath.CustomFenceType(style.railFence);
                    if(network){furnish=style.Copy();furnish.rail=false;}
                    int wood=native==null?Ghost:tint+1;
                    Furnish.Layout(border,furnish,
                        (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,wood),
                        bench=>{Seats++;if(bench)Benches++;},native,
                        (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,tint+1),cuts,
                        (from,to,y0,y1)=>RailBeam(from,to,h+y0,h+y1,.055f,.055f,tint+1),Passage.Zones(links,partIndex),Passage.Cuts(rings,partIndex,border,links));
                    Relax(Lounge.Of(plan,partIndex,links),native,Piece);
                }
                Pour(view.mesh);
                view.floats=part.floats;
                if(part.floats&&part.points.Count>0){
                    Bounds(part.points,out var low,out var high);
                    view.middle=At((low+high)*.5f,h);view.reach=(high-low).magnitude*.5f;view.over=style.overWater;
                }
                view.root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                Guide(view,guides,h+style.pileHeight,style.pileColor>=0?Pile:Metal,ground,ashore.Count==0?(Action)null:()=>{foreach(var flight in ashore)FlightShape.Anchor(flight,style,Put);});
                Hang(view,hung,link=>SideOf(plan,link),link=>{
                    FlightShape.Build(link.flight,style,Put);
                    if(link.Foot>=0)FlightShape.Lap(link.flight,style,Put,false);
                });
        }
        static Afloat.Box Collar(Vector2 q,float half,float top)=>new Afloat.Box{a=q-Vector2.right*half,b=q+Vector2.right*half,width=half*2,top=top,depth=.05f};
        // A square ring around the hole. The solid plate used to sit on the pile and hide the gap.
        void CollarFrame(Vector2 q,float deck){
            float outer=Afloat.Collar,inner=Afloat.HoleRadius,band=outer-inner,mid=(outer+inner)*.5f;
            Fitting(new Afloat.Box{a=q+Vector2.up*mid-Vector2.right*outer,b=q+Vector2.up*mid+Vector2.right*outer,width=band,top=.05f,depth=.05f},deck,Metal);
            Fitting(new Afloat.Box{a=q-Vector2.up*mid-Vector2.right*outer,b=q-Vector2.up*mid+Vector2.right*outer,width=band,top=.05f,depth=.05f},deck,Metal);
            Fitting(new Afloat.Box{a=q-Vector2.right*mid-Vector2.up*inner,b=q-Vector2.right*mid+Vector2.up*inner,width=band,top=.05f,depth=.05f},deck,Metal);
            Fitting(new Afloat.Box{a=q+Vector2.right*mid-Vector2.up*inner,b=q+Vector2.right*mid+Vector2.up*inner,width=band,top=.05f,depth=.05f},deck,Metal);
        }
        // Each gangway is a mesh of its own, drawn where it lies at rest.
        void Hang(Contour view,List<Link> links,Func<Link,int> color,Action<Link> build){
            foreach(var way in view.gangways)way.used=false;
            for(int i=0;i<links.Count;i++){
                if(i==view.gangways.Count){
                    var next=new Gangway{root=new GameObject("PierBuilderGangway")};next.root.transform.SetParent(root.transform,false);
                    next.root.AddComponent<MeshFilter>().sharedMesh=next.mesh;
                    var mats=(Material[])view.palette.Clone();mats[Side]=next.side=new Material(view.palette[Metal]);
                    next.root.AddComponent<MeshRenderer>().sharedMaterials=mats;
                    view.gangways.Add(next);
                }
                var way=view.gangways[i];var flight=links[i].flight;
                way.used=true;way.upper=links[i].Upper;way.lower=links[i].Foot;
                int paint=color(links[i]);
                if(paint>=0)PreviewMaterial.Plain(way.side,Style.Coat(paint),.5f,.1f);else PreviewMaterial.Plain(way.side,Steel,.6f,.85f);
                way.axle=At(flight.At(0,flight.Axle),flight.high);way.foot=At(flight.foot,flight.low);
                way.root.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                pen.Clear();build(links[i]);Pour(way.mesh);
            }
        }
        // The piles stand on the bed and do not rock, so they are a mesh of their own. more is what else stands still.
        void Guide(Contour view,List<Vector2> guides,float top,int color,Func<Vector2,float> ground,Action more){
            if(guides.Count==0&&more==null){if(view.fixedMesh!=null)view.fixedMesh.Clear();return;}
            if(view.fixedMesh==null){
                view.fixedMesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
                view.still=new GameObject("PierBuilderGuides");view.still.transform.SetParent(root.transform,false);
                view.still.AddComponent<MeshFilter>().sharedMesh=view.fixedMesh;
                view.still.AddComponent<MeshRenderer>().sharedMaterials=view.palette;
            }
            pen.Clear();
            foreach(var q in guides){
                Piles++;
                pen.Cylinder(At(q,top),Afloat.PileRadius,Math.Max(1,top-ground(q)+.6f),14,color,0,postGrain);
                pen.Dome(At(q,top),Afloat.PileRadius,14,5,color);
            }
            more?.Invoke();
            Pour(view.fixedMesh);
        }
        // Models of the game when it is built, plain shapes in a preview.
        void Relax(Lounge lounge,Func<int,Vector2,Vector2,bool> native,Action<Vector2,Vector2,float,float,float,float,int> piece){
            if(lounge==null)return;
            foreach(var seat in lounge.seats){
                Loungers++;
                if(native!=null){native(Chair<<seat.model,seat.at,seat.facing);continue;}
                var u=new Vector2(-seat.facing.y,seat.facing.x);
                piece(seat.at+seat.facing*.25f,u,.65f,1.4f,.28f,.08f,Ghost);
                piece(seat.at-seat.facing*.7f,u,.65f,.5f,.36f,.35f,Ghost);
            }
            for(int i=0;i<lounge.shades.Count;i++){
                var q=lounge.shades[i];
                if(native!=null){native(Shade<<lounge.covers[i],q,Vector2.up);continue;}
                piece(q,Vector2.right,.06f,.06f,0,2.2f,Ghost);piece(q,Vector2.right,2,2,2.2f,.06f,Ghost);
            }
        }
        // Numbers of the models after those of the benches.
        internal const int Chair=16,Shade=128;
        // Only finished piers rock, never a preview.
        internal void Rock(float time){
            if(preview)return;
            foreach(var view in contours){
                if(!view.floats)continue;
                Rocking.At(new Vector2(view.middle.x,view.middle.z),view.reach,view.over,PierSettings.Heave,time,out float up,out float x,out float z);
                var turn=Quaternion.Euler(x*Mathf.Rad2Deg,0,z*Mathf.Rad2Deg);
                view.root.transform.SetPositionAndRotation(view.middle+Vector3.up*up-turn*view.middle,turn);
            }
            // A gangway turns on its hinges after the contours at its ends.
            Vector3 Moved(int part,Vector3 at)=>part>=0&&part<contours.Count&&contours[part].floats?contours[part].root.transform.TransformPoint(at):at;
            foreach(var view in contours)foreach(var way in view.gangways){
                if(!way.used)continue;
                var axle=Moved(way.upper,way.axle);
                var turn=Quaternion.FromToRotation(way.foot-way.axle,Moved(way.lower,way.foot)-axle);
                way.root.transform.SetPositionAndRotation(axle-turn*way.axle,turn);
            }
        }
        static void Pour(Mesh mesh){
                mesh.Clear();mesh.SetVertices(pen.vertices);mesh.SetNormals(pen.normals);mesh.SetTangents(pen.tangents);mesh.SetUVs(0,pen.uv);
                mesh.subMeshCount=pen.faces.Length;
                for(int i=0;i<pen.faces.Length;i++)mesh.SetTriangles(pen.faces[i],i,false);
                mesh.RecalculateBounds();
        }
        internal void Visible(bool value)=>root.SetActive(value);
        public void Dispose(){
            foreach(var view in contours){
                foreach(var m in view.palette)if(m)UnityEngine.Object.Destroy(m);
                UnityEngine.Object.Destroy(view.mesh);
                if(view.fixedMesh!=null)UnityEngine.Object.Destroy(view.fixedMesh);
                foreach(var way in view.gangways){UnityEngine.Object.Destroy(way.mesh);UnityEngine.Object.Destroy(way.side);}
            }
            contours.Clear();
            UnityEngine.Object.Destroy(root);
        }
    }
}

using UnityEngine;
using System.Collections.Generic;
using System;

namespace PierBuilder
{
    internal sealed class Structure : IDisposable
    {
        // Six colors of the boards, the wood of the supports, and the rails and furniture of a preview.
        // After them come what a pontoon has besides wood: its floats, the rubber and the metal.
        const int Span=7,Ghost=Span,Hull=Span+1,Rubber=Span+2,Metal=Span+3,Paints=Span+4;
        // Each contour is a mesh of its own, so changing one leaves the others alone.
        sealed class Contour
        {
            internal GameObject root;
            internal readonly Mesh mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            internal readonly Material[] palette=new Material[Paints];
            // What it was drawn from.
            internal string key;
            internal int benches,seats,piles;
        }
        readonly GameObject root;
        readonly List<Contour> contours=new List<Contour>();
        readonly Material[] seeds;
        // A preview is drawn again and again, and a contour that is the same as before stays as it is.
        readonly bool preview;
        internal int Benches,Seats,Piles;
        // Of the part being drawn, for the benches of the game.
        internal float Level;
        // Shared by all piers: only one is drawn at a time.
        static readonly MeshPen pen=new MeshPen(Paints);
        static Vector3 At(Vector2 p,float h)=>new Vector3(p.x,h,p.y);
        // grain is that of whatever is being built now, deckGrain and postGrain are the two of the part.
        Grain grain,deckGrain,postGrain;
        void Cylinder(Vector2 center,float top,float radius,float depth,int sides,int color)=>
            pen.Cylinder(At(center,top),radius,depth,sides,color,BoardGrain.Seed(At(center,0)),postGrain);
        void Solid(Vector3[] top,float depth,int color)=>Solid(top,top,top[0],BoardGrain.Seed(top[0]),depth,color);
        // A piece of a cut board keeps the grain of the whole board, measured from the origin.
        void Solid(Vector3[] top,Vector3[] board,Vector3 origin,int seed,float depth,int color)=>
            pen.Solid(top,origin,BoardGrain.Length(board),seed,grain,depth,color,color==5?5:4);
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
        Contour Take(int index){
            while(contours.Count<=index){
                var next=new Contour{root=new GameObject("PierBuilderContour")};
                next.root.transform.SetParent(root.transform,false);
                next.root.AddComponent<MeshFilter>().sharedMesh=next.mesh;
                for(int i=0;i<=Span;i++)next.palette[i]=new Material(seeds[Math.Min(i==Ghost?5:i==Span-1?4:i%4,seeds.Length-1)]);
                for(int i=Hull;i<Paints;i++){
                    var mat=next.palette[i]=new Material(seeds[0]);
                    if(i==Hull)PreviewMaterial.Plain(mat,new Color(.20f,.24f,.28f),.45f,0);
                    else if(i==Rubber)PreviewMaterial.Plain(mat,new Color(.045f,.045f,.05f),.25f,0);
                    else PreviewMaterial.Plain(mat,new Color(.46f,.48f,.50f),.6f,.85f);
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
            text.Append(Newtonsoft.Json.JsonConvert.SerializeObject(part.style));
            Bounds(part.points,out var low,out var high);
            // Its rubber gives way to a deck beside it at any height.
            if(part.floats){text.Append('~');foreach(var ring in Beside(plan,index))Ring(ring);}
            for(int i=0;i<rings.Count;i++)if(i!=index&&rings[i].Count>0){
                Bounds(rings[i],out var from,out var to);
                if(from.x>high.x+.5f||from.y>high.y+.5f||to.x<low.x-.5f||to.y<low.y-.5f)continue;
                text.Append(i).Append(':');Ring(rings[i]);
            }
            bool linked=Ways.Of(links).Exists(ladder=>ladder.part==index);
            if(links!=null)foreach(var link in links)linked|=link.partA==index||link.partB==index;
            if(linked)text.Append(Stairs.Text(links));
            return text.ToString();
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
            Benches=Seats=Piles=0;
            for(int partIndex=0;partIndex<plan.parts.Count;partIndex++){
                var part=plan.parts[partIndex];
                var style=part.style;style.Ensure(part.points.Count);
                // Without a flight a step between two decks stays railed.
                var rings=plan.Rings(partIndex);
                var view=Take(partIndex);
                string key=preview&&native==null?Key(plan,partIndex,rings,proceduralRails,links):null;
                if(key==null||key!=view.key){
                    int benches=Benches,seats=Seats,piles=Piles;
                    view.key=null;
                    Draw(view,plan,partIndex,rings,ground,native,proceduralRails,links);
                    view.benches=Benches-benches;view.seats=Seats-seats;view.piles=Piles-piles;
                    view.key=key;
                }else{Benches+=view.benches;Seats+=view.seats;Piles+=view.piles;}
                view.root.SetActive(true);
            }
            for(int i=plan.parts.Count;i<contours.Count;i++)contours[i].root.SetActive(false);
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
                grain=deckGrain;
                // A contour that has only been started has no points yet.
                var corner=part.points.Count>0?At(part.points[0],h):default;
                var open=Passage.Holes(links,partIndex);
                var standing=new List<Vector2>();
                // Nothing of a pontoon stands on the bed, its stairs included.
                var frame=style;
                if(part.floats){frame=style.Copy();frame.posts=false;}
                if(style.Error(part.points)==null)
                    Deck.Generate(part.points,(a,b,c,d,row)=>{
                        float y=h-.003f*(row%2);
                        int board=style.BoardSlot(row);
                        var whole=new[]{At(a,y),At(b,y),At(c,y),At(d,y)};
                        int seed=BoardGrain.Seed(partIndex,row);
                        if(open.Count==0){Solid(whole,whole,corner,seed,style.thickness,tint+board);return;}
                        foreach(var piece in Deck.Rest(new[]{a,b,c,d},open))
                            Solid(Array.ConvertAll(piece,q=>At(q,y)),whole,corner,seed,style.thickness,tint+board);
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
                if(links!=null&&style.Error(part.points)==null)foreach(var link in links){
                    var flight=link.flight;
                    if(flight==null||link.Owner!=partIndex)continue;
                    void Put(Block item){
                        bool beam=item.kind==Timber.Beam;
                        grain=beam?postGrain:deckGrain;
                        Solid(item.top,item.depth,beam?brace:item.kind==Timber.Rail?tint+1:tint+style.BoardSlot(item.row));
                    }
                    FlightShape.Build(flight,style,Put,area=>Join.Covers(part.points,area)&&!Passage.Meets(area.ToArray(),Passage.Others(links,flight)));
                    FlightShape.Support(flight,frame,part.points,open,standing,(q,top)=>{
                        // Stairs on another deck stand on its boards and do not go through them.
                        bool onDeck=flight.over>0?Vector2.Dot(q-flight.foot,flight.inward)<flight.over:
                            flight.outside&&(link.partB>=0&&flight.shore==null||flight.within&&Picking.Contains(part.points,q));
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
                        foreach(var box in Afloat.Floats(part.points,style,open))Fitting(box,h,Hull);
                        Afloat.Edges(border,style,Beside(plan,partIndex),Passage.Zones(links,partIndex),box=>Fitting(box,h,Rubber),box=>Fitting(box,h,Metal));
                    }
                    var furnish=style;
                    bool network=proceduralRails==false&&style.rail&&!RailPath.CustomFenceType(style.railFence);
                    if(network){furnish=style.Copy();furnish.rail=false;}
                    int wood=native==null?Ghost:tint+1;
                    Furnish.Layout(border,furnish,
                        (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,wood),
                        bench=>{Seats++;if(bench)Benches++;},native,
                        (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,tint+1),cuts,
                        (from,to,y0,y1)=>RailBeam(from,to,h+y0,h+y1,.055f,.055f,tint+1),Passage.Zones(links,partIndex),Passage.Cuts(rings,partIndex,border,links));
                }
                var mesh=view.mesh;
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
            }
            contours.Clear();
            UnityEngine.Object.Destroy(root);
        }
    }
}

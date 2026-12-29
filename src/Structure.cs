using UnityEngine;
using System.Collections.Generic;
using System;

namespace PierBuilder
{
    internal sealed class Structure : IDisposable
    {
        readonly GameObject root;
        internal int Benches,Seats,Piles;
        Material[] palette=new Material[6];
        readonly Mesh mesh=new Mesh { indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>();
        List<int>[] faces=new List<int>[6];
        Material[] seeds;
        static Vector3 At(Vector2 p,float h)=>new Vector3(p.x,h,p.y);
        bool textureTurn,postTextureTurn;
        float textureScale=1f,postTextureScale=1f;
        static Vector2 BoardUv(Vector3 point,Vector3 origin,Vector3 along,Vector3 across,bool turn,float scale){
            var flat=new Vector3(point.x-origin.x,0,point.z-origin.z);
            float length=Mathf.Max(.05f,new Vector2(along.x,along.z).magnitude);
            float width=Mathf.Max(.05f,new Vector2(across.x,across.z).magnitude);
            var u=new Vector3(along.x,0,along.z)/length;
            var v=new Vector3(across.x,0,across.z)/width;
            float x=Vector3.Dot(flat,u)*scale,y=Vector3.Dot(flat,v)*scale;
            return turn?new Vector2(y*.72f,x):new Vector2(x*.72f,y);
        }
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,Vector2 ua,Vector2 ub,Vector2 uc,Vector2 ud){
            int i=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            uv.Add(ua);uv.Add(ub);uv.Add(uc);uv.Add(ud);
            faces[color].AddRange(new[]{i,i+1,i+2,i,i+2,i+3});
        }
        void Cylinder(Vector2 center,float top,float radius,float depth,int sides,int color){
            int start=vertices.Count;
            var down=Vector3.down*depth;
            for(int i=0;i<=sides;i++){
                double angle=i*Math.PI*2/sides;
                var rim=At(center,top)+new Vector3((float)Math.Cos(angle),0,(float)Math.Sin(angle))*radius;
                vertices.Add(rim);vertices.Add(rim+down);
                float u=i/(float)sides*postTextureScale,v=postTextureScale;
                uv.Add(postTextureTurn?new Vector2(v,u):new Vector2(u,v));
                uv.Add(postTextureTurn?new Vector2(0,u):new Vector2(u,0));
            }
            for(int i=0;i<sides;i++){
                int a=start+i*2,b=start+(i+1)*2;
                faces[color].AddRange(new[]{a,b,b+1,a,b+1,a+1});
            }
        }
        void Fan(Vector3[] points,int color,Func<Vector3,Vector2> map){
            int start=vertices.Count;
            foreach(var point in points){vertices.Add(point);uv.Add(map(point));}
            for(int i=1;i<points.Length-1;i++)faces[color].AddRange(new[]{start,start+i,start+i+1});
        }
        void Solid(Vector3[] top,float depth,int color)=>Solid(top,top,depth,color);
        // A piece of a cut board keeps the grain of the whole board.
        void Solid(Vector3[] top,Vector3[] board,float depth,int color){
            var down=Vector3.down*depth;
            var along=board[1]-board[0];
            var across=board[board.Length-1]-board[0];
            Vector2 Map(Vector3 point)=>BoardUv(point,board[0],along,across,textureTurn,textureScale);
            for(int i=0;i<top.Length;i++){
                var a=top[i];var b=top[(i+1)%top.Length];
                Face(a,a+down,b+down,b,color==5?5:4,Map(a),Map(a+down),Map(b+down),Map(b));
            }
            Fan(top,color,Map);
            var under=new Vector3[top.Length];
            for(int i=0;i<top.Length;i++)under[i]=top[top.Length-1-i]+down;
            Fan(under,4,Map);
        }
        int brace=4;
        void Beam(Vector2 a,Vector2 b,float y0,float y1,float width,float depth){
            var axis=(b-a).normalized;
            var side=new Vector2(-axis.y,axis.x)*(width*.5f);
            Solid(new[]{At(a-side,y0),At(a+side,y0),At(b+side,y1),At(b-side,y1)},depth,brace);
        }
        void RailBeam(Vector2 a,Vector2 b,float y0,float y1,float width,float depth,int material){
            var axis=(b-a).normalized;
            var side=new Vector2(-axis.y,axis.x)*(width*.5f);
            Solid(new[]{At(a-side,y0),At(a+side,y0),At(b+side,y1),At(b-side,y1)},depth,material);
        }
        public Structure(Material[] mats){
            root=new GameObject("PierBuilder");
            UnityEngine.Object.DontDestroyOnLoad(root);
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            seeds=mats;
            for(int i=0;i<6;i++)palette[i]=new Material(mats[i]);
            root.AddComponent<MeshRenderer>().sharedMaterials=palette;
            for(int i=0;i<faces.Length;i++) faces[i]=new List<int>();
        }
        public void Draw(List<Vector2> p,float h,Func<Vector2,float> ground,Style style,Func<int,Vector2,Vector2,bool> native=null,bool proceduralRails=true){
            var plan=new Plan{height=h,points=p};
            plan.parts[0].style=style;
            Draw(plan,ground,native,proceduralRails);
        }
        // links are the flights between the parts of the plan.
        public void Draw(Plan plan,Func<Vector2,float> ground,Func<int,Vector2,Vector2,bool> native=null,bool proceduralRails=true,List<Link> links=null){
            plan.Ensure();
            const int span=7;
            int slots=plan.parts.Count*span+1;
            if(palette.Length!=slots){
                foreach(var old in palette)if(old)UnityEngine.Object.Destroy(old);
                palette=new Material[slots];
                faces=new List<int>[slots];
                for(int i=0;i<slots;i++){
                    palette[i]=new Material(seeds[Math.Min(i==slots-1?5:i%span==span-1?4:i%span%4,seeds.Length-1)]);
                    if(i!=slots-1)WoodTexture.Apply(palette[i]);
                    faces[i]=new List<int>();
                }
                root.GetComponent<MeshRenderer>().sharedMaterials=palette;
            }
            Benches=Seats=Piles=0;vertices.Clear();uv.Clear();foreach(var f in faces) f.Clear();
            float h=plan.height;
            var rings=new List<List<Vector2>>();
            foreach(var part in plan.parts)rings.Add(part.points);
            for(int partIndex=0;partIndex<plan.parts.Count;partIndex++){
                var part=plan.parts[partIndex];
                var style=part.style;style.Ensure(part.points.Count);
                textureTurn=style.textureTurn;
                textureScale=style.textureScale<=0?1f:style.textureScale;
                postTextureTurn=style.postTextureTurn;
                postTextureScale=style.postTextureScale<=0?1f:style.postTextureScale;
                int tint=partIndex*span;brace=tint+span-1;
                var first=style.textureColor?style.BoardWood(0):Color.white;
                int boards=style.Boards();
                bool mixed=style.MixedBoards();
                bool pair=mixed&&boards==2;
                bool trio=mixed&&boards==3;
                var second=style.textureColor?style.BoardWood(1):Color.white;
                var third=style.textureColor?style.BoardWood(2):Color.white;
                for(int i=0;i<span;i++){
                    Color c;
                    if(i==span-1)c=(style.postTextureColor?style.BoardWood(0):Color.white)*.58f;
                    else if(trio)c=(i<2?first:i<4?second:third)*(style.variation&&(i%2)==1?.92f:1f);
                    else if(!pair)c=first*(style.variation&&i<4?.88f+.08f*i:1f);
                    else c=(i<2?first:second)*(style.variation&&(i%2)==1?.92f:1f);
                    c.a=1;
                    foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})if(palette[tint+i].HasProperty(key))palette[tint+i].SetColor(key,c);
                    if(i==span-1)WoodTexture.Apply(palette[tint+i],style.postTextureGrain,style.postTextureKnots,style.postTextureNoise,style.postTextureWave,style.postTexturePhoto,style.postTextureSharp,style.postTextureKnotSize,!style.postTextureColor);
                    else WoodTexture.Apply(palette[tint+i],style.textureGrain,style.textureKnots,style.textureNoise,style.textureWave,style.texturePhoto,style.textureSharp,style.textureKnotSize,!style.textureColor);
                }
                var open=Passage.Holes(links,partIndex);
                var standing=new List<Vector2>();
                if(style.Error(part.points)==null)
                    Deck.Generate(part.points,(a,b,c,d,row)=>{
                        float y=h-.003f*(row%2);
                        int board=style.BoardSlot(row);
                        var whole=new[]{At(a,y),At(b,y),At(c,y),At(d,y)};
                        if(open.Count==0){Solid(whole,style.thickness,tint+board);return;}
                        foreach(var piece in Deck.Rest(new[]{a,b,c,d},open))
                            Solid(Array.ConvertAll(piece,q=>At(q,y)),whole,style.thickness,tint+board);
                    },q=>{
                        if(!Passage.Stands(q,style.diameter*.5f,open))return;
                        standing.Add(q);
                        float depth=h-ground(q)+.6f;
                        if(depth<=style.thickness)return;
                        Piles++;
                        Cylinder(q,h-style.thickness*.5f,style.diameter*.5f,depth,10,tint+span-1);
                    },style,(a,b)=>{
                        if(!Passage.Spans(a,b,style,open))return;
                        textureTurn=style.postTextureTurn;
                        textureScale=postTextureScale;
                        TimberFrame.Span(a,b,h,style,ground,Beam);
                        textureTurn=style.textureTurn;
                        textureScale=style.textureScale<=0?1f:style.textureScale;
                    });
                if(links!=null&&style.Error(part.points)==null)foreach(var link in links){
                    var flight=link.flight;
                    if(flight==null||link.Upper!=partIndex)continue;
                    void Put(Block item){
                        bool beam=item.kind==Timber.Beam;
                        textureTurn=beam?style.postTextureTurn:style.textureTurn;
                        textureScale=beam?postTextureScale:style.textureScale<=0?1f:style.textureScale;
                        Solid(item.top,item.depth,beam?brace:item.kind==Timber.Rail?tint+1:tint+style.BoardSlot(item.row));
                    }
                    FlightShape.Build(flight,style,Put,area=>Join.Covers(part.points,area)&&!Passage.Meets(area.ToArray(),Passage.Others(links,flight)));
                    FlightShape.Support(flight,style,part.points,open,standing,(q,top)=>{
                        float depth=top-ground(q)+.6f;
                        if(depth<=style.thickness)return;
                        Piles++;
                        Cylinder(q,top,style.diameter*.5f,depth,10,brace);
                    },Put);
                }
                textureTurn=style.textureTurn;
                textureScale=style.textureScale<=0?1f:style.textureScale;
                void Piece(Vector2 center,Vector2 u,float width,float depth,float bottom,float height,int material){
                    var x=u*(width*.5f);var z=new Vector2(-u.y,u.x)*(depth*.5f);
                    float y=h+bottom+height;
                    Solid(new[]{At(center-x-z,y),At(center-x+z,y),At(center+x+z,y),At(center+x-z,y)},height,material);
                }
                if(style.Error(part.points)==null){
                    var border=style.Border(part.points);
                    var cuts=Passage.Openings(rings,partIndex,border,links);
                    var furnish=style;
                    bool network=proceduralRails==false&&style.rail&&!RailPath.CustomFenceType(style.railFence);
                    if(network){furnish=style.Copy();furnish.rail=false;}
                    int wood=native==null?slots-1:tint+1;
                    Furnish.Layout(border,furnish,
                        (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,wood),
                        bench=>{Seats++;if(bench)Benches++;},native,
                        (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,tint+1),cuts,
                        (from,to,y0,y1)=>RailBeam(from,to,h+y0,h+y1,.055f,.055f,tint+1),Passage.Zones(links,partIndex),Passage.Cuts(rings,partIndex,border,links));
                }
            }
            mesh.Clear();mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=faces.Length;
            for(int i=0;i<faces.Length;i++)mesh.SetTriangles(faces[i],i);
            mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
        }
        internal void Visible(bool value)=>root.SetActive(value);
        public void Dispose(){foreach(var m in palette)if(m)UnityEngine.Object.Destroy(m);UnityEngine.Object.Destroy(root);UnityEngine.Object.Destroy(mesh);}
    }
}





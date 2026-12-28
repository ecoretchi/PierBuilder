using UnityEngine;
using System.Collections.Generic;
using System;

namespace PierBuilder
{
    internal sealed class Structure : IDisposable
    {
        readonly GameObject root;
        internal int Benches,Seats,Piles;
        readonly Material[] palette=new Material[6];
        readonly Mesh mesh=new Mesh { indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<int>[] faces=new List<int>[6];
        static Vector3 At(Vector2 p,float h)=>new Vector3(p.x,h,p.y);
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color){
            int i=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            faces[color].AddRange(new[]{i,i+1,i+2,i,i+2,i+3});
        }
        void Solid(Vector3[] top,float depth,int color){
            var down=Vector3.down*depth;
            for(int i=0;i<top.Length;i++){
                var a=top[i];var b=top[(i+1)%top.Length];
                Face(a,a+down,b+down,b,color==5?5:4);
            }
            Face(top[0],top[1],top[2],top[3],color);
            Face(top[3]+down,top[2]+down,top[1]+down,top[0]+down,4);
        }
        void Beam(Vector2 a,Vector2 b,float y0,float y1,float width,float depth){
            var axis=(b-a).normalized;
            var side=new Vector2(-axis.y,axis.x)*(width*.5f);
            Solid(new[]{At(a-side,y0),At(a+side,y0),At(b+side,y1),At(b-side,y1)},depth,4);
        }
        public Structure(Material[] mats){
            root=new GameObject("PierBuilder");
            UnityEngine.Object.DontDestroyOnLoad(root);
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            for(int i=0;i<6;i++)palette[i]=new Material(mats[i]);
            root.AddComponent<MeshRenderer>().sharedMaterials=palette;
            for(int i=0;i<faces.Length;i++) faces[i]=new List<int>();
        }
        public void Draw(List<Vector2> p,float h,Func<Vector2,float> ground,Style style,Func<int,Vector2,Vector2,bool> native=null,bool proceduralRails=true){
            for(int i=0;i<5;i++){
                var c=style.Wood()*(i==4?.58f:style.variation?.88f+.08f*i:1f);c.a=1;
                foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})if(palette[i].HasProperty(key))palette[i].SetColor(key,c);
            }
            Benches=Seats=Piles=0;vertices.Clear();foreach(var f in faces) f.Clear();
            if(style.Error(p)==null)
                Deck.Generate(p,(a,b,c,d,row)=>{
                    float y=h-.003f*(row%2);
                    Solid(new[]{At(a,y),At(b,y),At(c,y),At(d,y)},style.thickness,(row*13+row/3)%4);
                },q=>{
                    float depth=h-ground(q)+.6f;
                    if(depth<=style.thickness)return;
                    Piles++;
                    for(int i=0;i<10;i++){
                        Vector3 Rim(int j){
                            double angle=j*Math.PI/5;
                            return At(q,h-style.thickness*.5f)+new Vector3((float)Math.Cos(angle),0,(float)Math.Sin(angle))*(style.diameter*.5f);
                        }
                        var a=Rim(i);var b=Rim(i+1);var down=Vector3.down*depth;
                        Face(a,b,b+down,a+down,4);
                    }
                },style,(a,b)=>TimberFrame.Span(a,b,h,style,ground,Beam));
            void Piece(Vector2 center,Vector2 u,float width,float depth,float bottom,float height,int material){
                var x=u*(width*.5f);var z=new Vector2(-u.y,u.x)*(depth*.5f);
                float y=h+bottom+height;
                Solid(new[]{At(center-x-z,y),At(center-x+z,y),At(center+x+z,y),At(center+x-z,y)},height,material);
            }
            if(style.Error(p)==null){
                var furnish=style;
                if(!proceduralRails&&style.rail){furnish=style.Copy();furnish.rail=false;}
                Furnish.Layout(style.Border(p),furnish,
                    (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,native==null?5:2),
                    bench=>{Seats++;if(bench)Benches++;},native,
                    (c,u,w,d,b,y)=>Piece(c,u,w,d,b,y,2));
            }
            mesh.Clear();mesh.SetVertices(vertices);mesh.subMeshCount=faces.Length;
            for(int i=0;i<faces.Length;i++)mesh.SetTriangles(faces[i],i);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
        }
        internal void Visible(bool value)=>root.SetActive(value);
        public void Dispose(){foreach(var m in palette)UnityEngine.Object.Destroy(m);UnityEngine.Object.Destroy(root);UnityEngine.Object.Destroy(mesh);}
    }
}





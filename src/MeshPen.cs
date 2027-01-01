using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Collects the faces of a deck with their normals and tangents. The lists live on between drawings, so moving a point
    // leaves next to nothing behind for the garbage collector.
    internal sealed class MeshPen
    {
        internal readonly List<Vector3> vertices=new List<Vector3>(),normals=new List<Vector3>();
        internal readonly List<Vector4> tangents=new List<Vector4>();
        internal readonly List<Vector2> uv=new List<Vector2>();
        internal readonly List<int>[] faces;
        internal MeshPen(int colors){faces=new List<int>[colors];for(int i=0;i<colors;i++)faces[i]=new List<int>();}
        internal void Clear(){vertices.Clear();normals.Clear();tangents.Clear();uv.Clear();foreach(var list in faces)list.Clear();}

        void Add(Vector3 point,Vector2 at){vertices.Add(point);uv.Add(at);}
        void Triangle(int color,int a,int b,int c){var list=faces[color];list.Add(a);list.Add(b);list.Add(c);}
        // A flat convex face of everything added since start.
        void Flat(int start,int color){
            int count=vertices.Count-start;
            var origin=vertices[start];var sum=Vector3.zero;
            float best=-1;var tangent=new Vector4(1,0,0,-1);
            for(int i=1;i<count-1;i++){
                Triangle(color,start,start+i,start+i+1);
                sum+=Vector3.Cross(vertices[start+i]-origin,vertices[start+i+1]-origin);
            }
            float size=sum.magnitude;
            var normal=size>0?sum/size:Vector3.up;
            // The widest triangle tells best how the texture lies.
            for(int i=1;i<count-1;i++){
                float wide=Vector3.Cross(vertices[start+i]-origin,vertices[start+i+1]-origin).sqrMagnitude;
                if(wide<=best)continue;
                best=wide;tangent=Tangent(origin,vertices[start+i],vertices[start+i+1],uv[start],uv[start+i],uv[start+i+1],normal);
            }
            for(int i=0;i<count;i++){normals.Add(normal);tangents.Add(tangent);}
        }
        internal void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector2 ua,Vector2 ub,Vector2 uc,Vector2 ud,int color){
            int start=vertices.Count;
            Add(a,ua);Add(b,ub);Add(c,uc);Add(d,ud);
            Flat(start,color);
        }
        // A piece with a flat top and upright sides: its top, its underside and its sides.
        internal void Solid(Vector3[] top,Vector3 origin,Vector2 length,int seed,Grain grain,float depth,int color,int side){
            var down=Vector3.down*depth;int n=top.Length;
            for(int i=0;i<n;i++){
                var a=top[i];var b=top[(i+1)%n];
                var ua=BoardGrain.On(a,origin,length,seed,grain);var ub=BoardGrain.On(b,origin,length,seed,grain);
                Quad(a,a+down,b+down,b,ua,ua,ub,ub,side);
            }
            int start=vertices.Count;
            for(int i=0;i<n;i++)Add(top[i],BoardGrain.On(top[i],origin,length,seed,grain));
            Flat(start,color);
            start=vertices.Count;
            for(int i=n-1;i>=0;i--)Add(top[i]+down,BoardGrain.On(top[i],origin,length,seed,grain));
            Flat(start,side>5?side:4);
        }
        // An upright round pile without its ends.
        internal void Cylinder(Vector3 top,float radius,float depth,int sides,int color,int seed,Grain grain){
            int start=vertices.Count;var down=Vector3.down*depth;
            for(int i=0;i<=sides;i++){
                double angle=i*Math.PI*2/sides;
                var out1=new Vector3((float)Math.Cos(angle),0,(float)Math.Sin(angle));
                var rim=top+out1*radius;
                float u=i/(float)sides*grain.scale,v=grain.scale;
                Add(rim,BoardGrain.Place(grain.turn?new Vector2(v,u):new Vector2(u,v),seed,grain));
                Add(rim+down,BoardGrain.Place(grain.turn?new Vector2(0,u):new Vector2(u,0),seed,grain));
                normals.Add(out1);normals.Add(out1);
            }
            for(int i=0;i<=sides;i++){
                // Every edge takes the face after it, the last one the face before.
                int a=start+Math.Min(i,sides-1)*2;
                var tangent=Tangent(vertices[a],vertices[a+1],vertices[a+3],uv[a],uv[a+1],uv[a+3],normals[start+i*2]);
                tangents.Add(tangent);tangents.Add(tangent);
                if(i==sides)break;
                Triangle(color,a,a+2,a+3);Triangle(color,a,a+3,a+1);
            }
        }
        // The round end of a pile: half a ball of the same radius, smooth like the side of the pile.
        internal void Dome(Vector3 rim,float radius,int sides,int rings,int color){
            int start=vertices.Count,row=sides+1;
            for(int k=0;k<=rings;k++){
                double rise=k*Math.PI*.5/rings;float wide=k==rings?0:(float)Math.Cos(rise),tall=(float)Math.Sin(rise);
                for(int i=0;i<=sides;i++){
                    double angle=i*Math.PI*2/sides;float x=(float)Math.Cos(angle),z=(float)Math.Sin(angle);
                    var out1=new Vector3(x*wide,tall,z*wide);
                    Add(rim+out1*radius,new Vector2(i/(float)sides,k/(float)rings));
                    normals.Add(out1);tangents.Add(new Vector4(-z,0,x,-1));
                }
            }
            for(int k=0;k<rings;k++)for(int i=0;i<sides;i++){
                int low=start+k*row+i,high=low+row;
                if(k<rings-1)Triangle(color,high,high+1,low+1);
                Triangle(color,high,low+1,low);
            }
        }
        // The direction of the texture over a face, w tells whether it lies there mirrored.
        internal static Vector4 Tangent(Vector3 a,Vector3 b,Vector3 c,Vector2 ua,Vector2 ub,Vector2 uc,Vector3 normal){
            var e1=b-a;var e2=c-a;var d1=ub-ua;var d2=uc-ua;
            float det=d1.x*d2.y-d2.x*d1.y;
            Vector3 along,across;
            if(Math.Abs(det)<1e-12f){along=e2;across=Vector3.zero;}
            else{along=(e1*d2.y-e2*d1.y)/det;across=(e2*d1.x-e1*d2.x)/det;}
            along-=normal*Vector3.Dot(normal,along);
            float size=along.magnitude;
            if(size<1e-9f){along=Vector3.Cross(normal,Math.Abs(normal.y)<.9f?Vector3.up:Vector3.right);size=along.magnitude;}
            along/=size;
            return new Vector4(along.x,along.y,along.z,Vector3.Dot(Vector3.Cross(normal,along),across)>0?1:-1);
        }
    }

    // How often the preview may be drawn: the longer a drawing took, the longer the pause after it.
    // What has changed meanwhile is drawn at the end of the pause, so the last state always shows.
    internal struct Pace
    {
        internal const float Share=3,Longest=.2f;
        float next;
        internal bool Due(float now)=>now>=next;
        internal void Took(float now,float seconds,float least=0)=>next=now+Math.Min(Longest,Math.Max(least,seconds*Share));
    }
}

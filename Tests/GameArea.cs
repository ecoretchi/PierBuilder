using System;
using System.Collections.Generic;
using UnityEngine;

// What the game makes of an area, after GeometrySystem.Triangulate and AreaConnectionSystem: ears are cut off an outline
// drawn in by ten centimetres, and lanes join the middles of triangles that share a side.
static class GameArea
{
    static float Turn(List<Vector3> n){
        // The game measures from the first node in x and z, a positive value is its counter-clockwise.
        float sum=0;var o=n[0];
        for(int i=n.Count-1,j=0;j<n.Count;i=j++)sum+=(n[i].x-o.x)*(n[j].z-o.z)-(n[i].z-o.z)*(n[j].x-o.x);
        return sum*.5f;
    }
    static Vector2 Flat(Vector3 p)=>new Vector2(p.x,p.z);
    static Vector2 Unit(Vector2 v){float l=v.magnitude;return l>1e-12f?v/l:default;}
    static List<Vector2> Shrunk(List<Vector3> n,bool ccw){
        var made=new List<Vector2>();
        for(int i=0;i<n.Count;i++){
            var p=Flat(n[i]);var u=Unit(Flat(n[(i+n.Count-1)%n.Count])-p);var v=Unit(Flat(n[(i+1)%n.Count])-p);
            // Left is (-y, x) in the game's plan view.
            var side=ccw?new Vector2(-u.y,u.x):new Vector2(u.y,-u.x);
            float angle=(float)Math.Acos(Math.Clamp(Vector2.Dot(u,v),-1f,1f)),sign=Math.Sign(Vector2.Dot(side,v)),tan=(float)Math.Tan(angle*.5f);
            side+=u*(tan<.001f?0:sign/tan);
            made.Add(p-side*.1f);
        }
        return made;
    }
    static bool Inside(Vector2 a,Vector2 b,Vector2 c,Vector2 p){
        float x=Cross(b-a,p-a),y=Cross(c-b,p-b),z=Cross(a-c,p-c);
        return x>=0&&y>=0&&z>=0||x<=0&&y<=0&&z<=0;
    }
    static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
    internal static List<(int a,int b,int c)> Triangles(List<Vector3> nodes){
        var cut=new List<(int,int,int)>();int count=nodes.Count;
        if(count<3)return cut;
        bool ccw=Turn(nodes)>0;var p=Shrunk(nodes,ccw);
        var node=new int[count];var prev=new int[count];var next=new int[count];var skip=new int[count];
        for(int i=0;i<count;i++){node[i]=ccw?i:count-1-i;prev[i]=(i+count-1)%count;next[i]=skip[i]=(i+1)%count;}
        int left=count,tries=2*left,behind=left-2,at=left-1;
        bool Snip(int i0,int i1,int i2){
            var a=p[node[i0]];var b=p[node[i1]];var c=p[node[i2]];
            if(Cross(b-a,c-a)<float.Epsilon)return false;
            if(count>20){
                // Larger outlines are looked up in a tree that also holds the ears cut off before.
                for(int i=0;i<count;i++)if(i!=node[i0]&&i!=node[i1]&&i!=node[i2]&&Inside(a,b,c,p[i]))return false;
            }else for(int j=3,i=next[i2];j<left;j++,i=next[i])if(Inside(a,b,c,p[node[i]]))return false;
            return true;
        }
        while(left>2){
            if(0>=tries--)return new List<(int,int,int)>();
            int one=next[at],two=next[one];
            if(Snip(at,one,two)){
                cut.Add((node[at],node[one],node[two]));
                if(skip[at]==next[at])skip[at]=skip[one];
                next[at]=two;prev[two]=at;
                if(behind!=prev[at]){skip[behind]=prev[at];skip[prev[at]]=at;}
                behind=at;tries=2*--left;
            }
            at=skip[at];
        }
        return cut;
    }
    // Lanes from middle to middle through the middle of the shared side, and into how many separate nets they fall.
    internal static List<Func<float,Vector3>> Lanes(List<Vector3> n,List<(int a,int b,int c)> cut,out int groups){
        var lanes=new List<Func<float,Vector3>>();var root=new int[cut.Count];
        for(int i=0;i<root.Length;i++)root[i]=i;
        int Top(int i){while(root[i]!=i)i=root[i];return i;}
        Vector3 Middle(int i)=>(n[cut[i].a]+n[cut[i].b]+n[cut[i].c])/3f;
        var sides=new Dictionary<(int,int),int>();
        for(int i=0;i<cut.Count;i++){
            var (a,b,c)=cut[i];
            foreach(var (x,y) in new[]{(a,b),(b,c),(c,a)}){
                if(sides.TryGetValue((y,x),out int other)){
                    var from=Middle(other);var over=(n[x]+n[y])*.5f;var to=Middle(i);
                    lanes.Add(t=>t<.5f?Vector3.Lerp(from,over,t*2):Vector3.Lerp(over,to,t*2-1));
                    root[Top(i)]=Top(other);
                }
                sides[(x,y)]=i;
            }
        }
        if(cut.Count==1){
            var m=Middle(0);var from=Vector3.Lerp(m,n[cut[0].a],.5f);var to=m+(n[cut[0].b]-m)*.25f+(n[cut[0].c]-m)*.25f;
            lanes.Add(t=>Vector3.Lerp(from,to,t));
        }
        groups=0;for(int i=0;i<root.Length;i++)if(root[i]==i)groups++;
        return lanes;
    }
}

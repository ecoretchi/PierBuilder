using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    internal sealed class PathTrail : System.IDisposable
    {
        readonly GameObject root;
        readonly Mesh mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        readonly Material material;
        public PathTrail(Material source){
            root=new GameObject("PierBuilderPath");
            UnityEngine.Object.DontDestroyOnLoad(root);
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            material=new Material(source);
            root.AddComponent<MeshRenderer>().sharedMaterial=material;
            root.SetActive(false);
        }
        public void Show(List<Vector2> axis,float width,float height,List<List<Vector2>> rings){
            if(!WalkPath.Sides(axis,width,out var left,out var right,rings)||left.Count<2){Hide();return;}
            var vertices=new List<Vector3>();
            var triangles=new List<int>();
            float y=height+.05f;
            for(int i=0;i<left.Count-1;i++){
                int start=vertices.Count;
                vertices.Add(new Vector3(left[i].x,y,left[i].y));
                vertices.Add(new Vector3(right[i].x,y,right[i].y));
                vertices.Add(new Vector3(right[i+1].x,y,right[i+1].y));
                vertices.Add(new Vector3(left[i+1].x,y,left[i+1].y));
                triangles.AddRange(new[]{start,start+1,start+2,start,start+2,start+3,start,start+2,start+1,start,start+3,start+2});
            }
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            root.SetActive(true);
        }
        public void Hide(){if(root)root.SetActive(false);}
        public void Dispose(){
            if(material)UnityEngine.Object.Destroy(material);
            UnityEngine.Object.Destroy(root);
            UnityEngine.Object.Destroy(mesh);
        }
    }
}

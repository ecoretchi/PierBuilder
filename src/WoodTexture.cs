using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace PierBuilder
{
    internal static class WoodTexture
    {
        static Texture2D albedo,normal;
        internal static void Apply(Material mat){
            if(mat==null)return;
            Ensure();
            if(mat.HasProperty("_BaseColorMap"))mat.SetTexture("_BaseColorMap",albedo);
            if(mat.HasProperty("_MainTex"))mat.SetTexture("_MainTex",albedo);
            if(mat.HasProperty("_NormalMap")){
                mat.SetTexture("_NormalMap",normal);
                mat.EnableKeyword("_NORMALMAP");
                mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");
            }
            if(mat.HasProperty("_BumpMap"))mat.SetTexture("_BumpMap",normal);
            if(mat.HasProperty("_NormalScale"))mat.SetFloat("_NormalScale",.55f);
            if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",.18f);
            if(mat.shader!=null&&mat.shader.name.StartsWith("HDRP/"))HDMaterial.ValidateMaterial(mat);
        }
        static void Ensure(){
            if(albedo!=null&&normal!=null)return;
            const int size=512;
            var height=new float[size*size];
            albedo=new Texture2D(size,size,TextureFormat.RGBA32,true){name="PierBuilderWood",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4,hideFlags=HideFlags.HideAndDontSave};
            normal=new Texture2D(size,size,TextureFormat.RGBA32,true){name="PierBuilderWoodNormal",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,hideFlags=HideFlags.HideAndDontSave};
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float u=x/(float)size,v=y/(float)size;
                float warp=Noise(u*3.1f,v*1.7f)*.045f+Noise(u*9.4f,v*4.2f)*.012f;
                float grain=.5f+.5f*Mathf.Sin((v+warp)*Mathf.PI*46f);
                float fine=.5f+.5f*Mathf.Sin((v+warp*1.8f)*Mathf.PI*118f+Noise(u*18f,v*18f)*2.4f);
                float fiber=Noise(u*2.2f,v*28f);
                float knot=Knot(u,v);
                float tone=.78f+.16f*grain+.05f*fine+.04f*fiber-.22f*knot;
                height[y*size+x]=grain*.55f+fine*.2f+fiber*.15f-knot*.7f;
                pixels[y*size+x]=new Color(tone,tone*.97f,tone*.92f,1);
            }
            albedo.SetPixels(pixels);albedo.Apply(true,true);
            var bumps=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float dx=height[y*size+(x+1)%size]-height[y*size+(x+size-1)%size];
                float dy=height[((y+1)%size)*size+x]-height[((y+size-1)%size)*size+x];
                var n=new Vector3(-dx*3.2f,-dy*3.2f,1f).normalized;
                bumps[y*size+x]=new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);
            }
            normal.SetPixels(bumps);normal.Apply(true,true);
        }
        static float Knot(float u,float v){
            float best=0;
            for(int i=0;i<5;i++){
                float cx=Hash(i,3),cy=Hash(i,9);
                float dx=Mathf.Abs(u-cx);dx=Mathf.Min(dx,1-dx);
                float dy=Mathf.Abs(v-cy);dy=Mathf.Min(dy,1-dy);
                float d=Mathf.Sqrt(dx*dx*1.8f+dy*dy*18f);
                best=Mathf.Max(best,Mathf.Clamp01(1f-d*7.5f));
            }
            return best*best;
        }
        static float Noise(float x,float y){
            int x0=Mathf.FloorToInt(x),y0=Mathf.FloorToInt(y);
            float tx=x-x0,ty=y-y0;
            tx=tx*tx*(3-2*tx);ty=ty*ty*(3-2*ty);
            float a=Hash(x0,y0),b=Hash(x0+1,y0),c=Hash(x0,y0+1),d=Hash(x0+1,y0+1);
            return Mathf.Lerp(Mathf.Lerp(a,b,tx),Mathf.Lerp(c,d,tx),ty);
        }
        static float Hash(int x,int y){
            int n=x*374761393+y*668265263;
            n=(n^(n>>13))*1274126177;
            return ((n^(n>>16))&0x7fffffff)/2147483647f;
        }
    }
}

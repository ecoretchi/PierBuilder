using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace PierBuilder
{
    internal static class WoodTexture
    {
        static readonly System.Collections.Generic.Dictionary<int,Texture2D> albedos=new System.Collections.Generic.Dictionary<int,Texture2D>();
        static readonly System.Collections.Generic.Dictionary<int,Texture2D> normals=new System.Collections.Generic.Dictionary<int,Texture2D>();
        static readonly string[] Photos={"","woodFine.jpg","woodOak.jpg"};
        static bool photoWarned;
        static readonly float[] GrainHz={22f,30f,38f,46f};
        static readonly float[] NoiseAmp={.2f,.55f,1f,1.7f,2.5f,3.4f};
        static readonly float[] WaveAmp={.35f,.65f,1f,1f,1f,1f};
        static readonly float[] WaveShape={1f,1f,1f,1.25f,1.55f,1.9f};
        static readonly float[] SharpAmp={.55f,.78f,1f,1.28f,1.62f,2.05f};
        internal static void Apply(Material mat)=>Apply(mat,4,5,3,3);
        internal static void Apply(Material mat,int grain,int knots)=>Apply(mat,grain,knots,3,3);
        internal static void Apply(Material mat,int grain,int knots,int noise)=>Apply(mat,grain,knots,noise,3);
        internal static void Apply(Material mat,int grain,int knots,int noise,int wave)=>Apply(mat,grain,knots,noise,wave,0);
        internal static void Apply(Material mat,int grain,int knots,int noise,int wave,int photo)=>Apply(mat,grain,knots,noise,wave,photo,3);
        internal static void Apply(Material mat,int grain,int knots,int noise,int wave,int photo,int sharp){
            if(mat==null)return;
            grain=Mathf.Clamp(grain,1,4);knots=Mathf.Clamp(knots,0,5);noise=Mathf.Clamp(noise,1,6);wave=Mathf.Clamp(wave,1,6);photo=Mathf.Clamp(photo,0,Photos.Length-1);sharp=Mathf.Clamp(sharp,1,6);
            Texture2D albedo=null,normal=null;
            if(photo>0){
                try{LoadPhoto(photo,sharp,out albedo,out normal);}
                catch(System.Exception error){albedo=null;normal=null;PierLog.Error(error);}
            }
            if(albedo==null||normal==null){
                int key=((grain*10+knots)*10+noise)*100+wave*10+sharp;
                if(!albedos.TryGetValue(key,out albedo)||!normals.TryGetValue(key,out normal)){
                    Build(grain,knots,noise,wave,sharp,out albedo,out normal);
                    albedos[key]=albedo;normals[key]=normal;
                }
            }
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
        static void Build(int grainStep,int knots,int noiseStep,int waveStep,int sharpStep,out Texture2D albedo,out Texture2D normal){
            const int size=512;
            float grainHz=GrainHz[grainStep-1],fineHz=grainHz*(118f/46f),fiberHz=grainHz*(28f/46f),chaos=NoiseAmp[noiseStep-1],wave=WaveAmp[waveStep-1],shape=WaveShape[waveStep-1],sharp=SharpAmp[sharpStep-1];
            var height=new float[size*size];
            albedo=new Texture2D(size,size,TextureFormat.RGBA32,true){name="PierBuilderWood",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4,hideFlags=HideFlags.HideAndDontSave};
            normal=new Texture2D(size,size,TextureFormat.RGBA32,true){name="PierBuilderWoodNormal",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,hideFlags=HideFlags.HideAndDontSave};
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float u=x/(float)size,v=y/(float)size;
                float warp=(Noise(u*3.1f,v*1.7f)*.045f+Noise(u*9.4f,v*4.2f)*.012f)*chaos;
                float sine=Mathf.Sin((v+warp)*Mathf.PI*grainHz);
                float grain=.5f+.5f*wave*Mathf.Sign(sine)*Mathf.Pow(Mathf.Abs(sine),shape);
                float fine=.5f+.5f*Mathf.Sin((v+warp*1.8f)*Mathf.PI*fineHz+Noise(u*18f,v*18f)*2.4f*chaos);
                float fiber=Noise(u*2.2f,v*fiberHz);
                float knot=Knot(u,v,knots);
                float tone=Crisp(.78f+.16f*grain+.05f*fine+.04f*fiber-.22f*knot,sharp);
                float relief=grain*.55f+fine*.2f+fiber*.15f-knot*.7f;
                height[y*size+x]=.5f+(relief-.5f)*sharp;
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
        static void LoadPhoto(int photo,int sharpStep,out Texture2D albedo,out Texture2D normal){
            albedo=null;normal=null;
            int key=-(photo*10+sharpStep);
            float sharp=SharpAmp[sharpStep-1];
            if(albedos.TryGetValue(key,out albedo)&&normals.TryGetValue(key,out normal))return;
            string path=PhotoFile(Photos[photo]);
            if(path==null){if(!photoWarned){photoWarned=true;PierLog.Warn("wood photo missing "+Photos[photo]);}return;}
            try{
            var loaded=new Texture2D(2,2,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
            if(!loaded.LoadImage(System.IO.File.ReadAllBytes(path))){UnityEngine.Object.Destroy(loaded);return;}
            int width=loaded.height,height=loaded.width;
            var source=loaded.GetPixels();
            var pixels=new Color[width*height];
            var relief=new float[width*height];
            for(int y=0;y<height;y++)for(int x=0;x<width;x++){
                var sample=source[x*loaded.width+(loaded.width-1-y)];
                float tone=Crisp(sample.grayscale,sharp);
                pixels[y*width+x]=new Color(tone,tone*.97f,tone*.92f,1);
                relief[y*width+x]=tone;
            }
            UnityEngine.Object.Destroy(loaded);
            albedo=new Texture2D(width,height,TextureFormat.RGBA32,true){name="PierBuilderPhoto",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=4,hideFlags=HideFlags.HideAndDontSave};
            normal=new Texture2D(width,height,TextureFormat.RGBA32,true){name="PierBuilderPhotoNormal",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,hideFlags=HideFlags.HideAndDontSave};
            albedo.SetPixels(pixels);albedo.Apply(true,true);
            var bumps=new Color[width*height];
            for(int y=0;y<height;y++)for(int x=0;x<width;x++){
                float dx=relief[y*width+(x+1)%width]-relief[y*width+(x+width-1)%width];
                float dy=relief[((y+1)%height)*width+x]-relief[((y+height-1)%height)*width+x];
                var n=new Vector3(-dx*3.2f,-dy*3.2f,1f).normalized;
                bumps[y*width+x]=new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);
            }
            normal.SetPixels(bumps);normal.Apply(true,true);
            albedos[key]=albedo;normals[key]=normal;
            }catch(System.Exception error){
                albedo=null;normal=null;
                PierLog.Error(error);
            }
        }
        static string PhotoFile(string file){
            foreach(var root in new[]{ModFolder(),AssemblyFolder()}){
                if(string.IsNullOrEmpty(root))continue;
                try{
                    string path=System.IO.Path.Combine(root,"images","pierbuilder",file);
                    if(System.IO.File.Exists(path))return path;
                }catch(System.Exception){}
            }
            return null;
        }
        static string ModFolder(){
            try{
                string folder=System.IO.Path.GetDirectoryName(WoodStyles.DefaultPath);
                return !string.IsNullOrEmpty(folder)&&System.IO.Directory.Exists(folder)?folder:null;
            }catch(System.Exception){return null;}
        }
        static string AssemblyFolder(){
            try{
                string location=typeof(WoodTexture).Assembly.Location;
                if(string.IsNullOrEmpty(location))return null;
                string folder=System.IO.Path.GetDirectoryName(location);
                return !string.IsNullOrEmpty(folder)&&System.IO.Directory.Exists(folder)?folder:null;
            }catch(System.Exception){return null;}
        }
        static float Crisp(float value,float sharp)=>Mathf.Clamp01(.5f+(value-.5f)*sharp);
        static float Knot(float u,float v,int knots){
            float best=0;
            for(int i=0;i<knots;i++){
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

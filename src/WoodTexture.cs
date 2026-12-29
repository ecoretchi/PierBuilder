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
        // Which texture each live material wears, so the others can be let go.
        static readonly System.Collections.Generic.Dictionary<Material,int> worn=new System.Collections.Generic.Dictionary<Material,int>();
        const int Spare=6;
        internal static void Apply(Material mat)=>Apply(mat,4,5,3,3,0,3,3,false,false);
        // Returns how many tiles the map holds, across and down. A photograph is a single one.
        internal static Vector2 Apply(Material mat,int grain,int knots,int noise,int wave,int photo,int sharp,int knotSize,bool keepColor,bool turn){
            var tiles=new Vector2(1,1);
            if(mat==null)return tiles;
            grain=Mathf.Clamp(grain,1,4);knots=Mathf.Clamp(knots,0,5);knotSize=Mathf.Clamp(knotSize<=0?3:knotSize,1,6);noise=Mathf.Clamp(noise,1,10);wave=Mathf.Clamp(wave,1,6);photo=Mathf.Clamp(photo,0,Photos.Length-1);sharp=Mathf.Clamp(sharp,1,6);
            Texture2D albedo=null,normal=null;int key=0;
            if(photo>0){
                key=PhotoKey(photo,sharp,keepColor);
                try{LoadPhoto(photo,sharp,keepColor,out albedo,out normal);}
                catch(System.Exception error){albedo=null;normal=null;PierLog.Error(error);}
            }
            if(albedo==null||normal==null){
                // The long side of the map lies along the board.
                int tilesU=turn?WoodMap.Long:1,tilesV=turn?1:WoodMap.Long;
                tiles=new Vector2(tilesU,tilesV);
                key=((((grain*10+knots)*10+noise)*100+wave*10+sharp)*10+knotSize)*2+(turn?1:0);
                if(!albedos.TryGetValue(key,out albedo)||!normals.TryGetValue(key,out normal)){
                    Build(tilesU,tilesV,grain,knots,knotSize,noise,wave,sharp,out albedo,out normal);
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
            worn[mat]=key;
            if(albedos.Count>Spare)LetGo();
            return tiles;
        }
        // Every step of a generator slider makes a map of some 20 MB. Those on no material go.
        static void LetGo(){
            var gone=new System.Collections.Generic.List<Material>();
            foreach(var mat in worn.Keys)if(!mat)gone.Add(mat);
            foreach(var mat in gone)worn.Remove(mat);
            var used=new System.Collections.Generic.HashSet<int>(worn.Values);
            foreach(int key in new System.Collections.Generic.List<int>(albedos.Keys)){
                if(used.Contains(key))continue;
                UnityEngine.Object.Destroy(albedos[key]);albedos.Remove(key);
                if(normals.TryGetValue(key,out var normal)){UnityEngine.Object.Destroy(normal);normals.Remove(key);}
            }
        }
        static void Build(int tilesU,int tilesV,int grain,int knots,int knotSize,int noise,int wave,int sharp,out Texture2D albedo,out Texture2D normal){
            const int size=512;
            int width=size*tilesU,height=size*tilesV;
            WoodMap.Build(size,tilesU,tilesV,grain,knots,knotSize,noise,wave,sharp,out var tones,out var relief);
            var pixels=new Color32[width*height];
            for(int i=0;i<pixels.Length;i++){float tone=tones[i]*255;pixels[i]=new Color32((byte)(tone+.5f),(byte)(tone*.97f+.5f),(byte)(tone*.92f+.5f),255);}
            albedo=Texture("PierBuilderWood",width,height,pixels,8);
            normal=Texture("PierBuilderWoodNormal",width,height,Bumps(relief,width,height),4);
        }
        static Texture2D Texture(string name,int width,int height,Color32[] pixels,int aniso){
            var texture=new Texture2D(width,height,TextureFormat.RGBA32,true){name=name,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=aniso,hideFlags=HideFlags.HideAndDontSave};
            texture.SetPixels32(pixels);texture.Apply(true,true);
            return texture;
        }
        static Color32[] Bumps(float[] relief,int width,int height){
            var bumps=new Color32[width*height];
            System.Threading.Tasks.Parallel.For(0,height,y=>{
                int below=(y+height-1)%height*width,above=(y+1)%height*width;
                for(int x=0;x<width;x++){
                    float dx=(relief[y*width+(x+1)%width]-relief[y*width+(x+width-1)%width])*3.2f;
                    float dy=(relief[above+x]-relief[below+x])*3.2f;
                    float unit=127.5f/(float)System.Math.Sqrt(dx*dx+dy*dy+1);
                    bumps[y*width+x]=new Color32((byte)(128-dx*unit),(byte)(128-dy*unit),(byte)(128+unit),255);
                }
            });
            return bumps;
        }
        static int PhotoKey(int photo,int sharp,bool keepColor)=>-((keepColor?1000:0)+photo*10+sharp);
        static void LoadPhoto(int photo,int sharpStep,bool keepColor,out Texture2D albedo,out Texture2D normal){
            albedo=null;normal=null;
            int key=PhotoKey(photo,sharpStep,keepColor);
            float sharp=WoodMap.Sharp(sharpStep);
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
                float tone=WoodMap.Crisp(sample.grayscale,sharp);
                pixels[y*width+x]=keepColor?new Color(WoodMap.Crisp(sample.r,sharp),WoodMap.Crisp(sample.g,sharp),WoodMap.Crisp(sample.b,sharp),1):new Color(tone,tone*.97f,tone*.92f,1);
                relief[y*width+x]=tone;
            }
            UnityEngine.Object.Destroy(loaded);
            albedo=Texture("PierBuilderPhoto",width,height,System.Array.ConvertAll(pixels,c=>(Color32)c),8);
            normal=Texture("PierBuilderPhotoNormal",width,height,Bumps(relief,width,height),4);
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
    }
}

using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace PierBuilder
{
    internal static class WoodTexture
    {
        static readonly System.Collections.Generic.Dictionary<int,Texture2D> albedos=new System.Collections.Generic.Dictionary<int,Texture2D>();
        static readonly System.Collections.Generic.Dictionary<int,Texture2D> normals=new System.Collections.Generic.Dictionary<int,Texture2D>();
        static readonly string[] Photos={"","woodFine.jpg","woodOak.jpg"};
        // Which texture each live material wears, so the others can be let go.
        static readonly System.Collections.Generic.Dictionary<Material,int> worn=new System.Collections.Generic.Dictionary<Material,int>();
        // What a material should wear once it is made. Until then it keeps the texture it has.
        static readonly System.Collections.Generic.Dictionary<Material,Order> wanted=new System.Collections.Generic.Dictionary<Material,Order>();
        static readonly System.Collections.Generic.HashSet<int> failed=new System.Collections.Generic.HashSet<int>();
        static System.Threading.Tasks.Task<Baked> work;static int workKey;
        const int Spare=6;
        // The numbers of one texture, for a generated one or a photograph.
        struct Order
        {
            internal int key,grain,knots,knotSize,noise,wave,sharp,photo;
            internal bool turn,keepColor;
        }
        // A finished pair with all its smaller copies, still without the engine.
        sealed class Baked { internal int width,height;internal Color32[][] albedo,normal; }
        internal static void Apply(Material mat)=>Apply(mat,true,4,5,3,3,0,3,3,false,false);
        // Returns how many tiles the map holds, across and down. A photograph is a single one.
        // A texture that is not made yet is made aside, and only a material without any may wait for it with now.
        internal static Vector2 Apply(Material mat,bool now,int grain,int knots,int noise,int wave,int photo,int sharp,int knotSize,bool keepColor,bool turn){
            if(mat==null)return new Vector2(1,1);
            var order=new Order{grain=Mathf.Clamp(grain,1,4),knots=Mathf.Clamp(knots,0,5),knotSize=Mathf.Clamp(knotSize<=0?3:knotSize,1,6),noise=Mathf.Clamp(noise,1,10),
                wave=Mathf.Clamp(wave,1,6),photo=Mathf.Clamp(photo,0,Style.Photos),sharp=Mathf.Clamp(sharp,1,6),keepColor=keepColor,turn=turn};
            if(order.photo>0){
                order.key=PhotoKey(order.photo,order.sharp,keepColor);
                if(failed.Contains(order.key))order.photo=0;
            }
            if(order.photo==0)order.key=((((order.grain*10+order.knots)*10+order.noise)*100+order.wave*10+order.sharp)*10+order.knotSize)*2+(turn?1:0);
            wanted.Remove(mat);
            if(!worn.TryGetValue(mat,out int has)||has!=order.key){
                if(!Made(order.key)&&now&&!worn.ContainsKey(mat)){
                    try{Keep(order.key,Plan(order)());}
                    catch(System.Exception error){PierLog.Error(error);failed.Add(order.key);}
                }
                if(Made(order.key))Wear(mat,order.key);
                else if(!failed.Contains(order.key)){wanted[mat]=order;Start();}
            }
            if(order.photo>0){
                if(!failed.Contains(order.key))return GameWood.Has(order.photo)?GameWood.Tiles:new Vector2(1,1);
                // Without its file a photograph gives way to the generated wood.
                return Apply(mat,now,grain,knots,noise,wave,0,sharp,knotSize,keepColor,turn);
            }
            // The long side of the map lies along the board.
            return turn?new Vector2(WoodMap.Long,1):new Vector2(1,WoodMap.Long);
        }
        static bool Made(int key)=>albedos.TryGetValue(key,out var albedo)&&albedo&&normals.TryGetValue(key,out var normal)&&normal;
        static void Wear(Material mat,int key){
            var albedo=albedos[key];var normal=normals[key];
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
        }
        // One texture at a time. A slider that moves on replaces what is wanted, so the steps in between are never made.
        static void Start(){
            if(work!=null)return;
            Forget();
            foreach(var order in wanted.Values){
                if(Made(order.key)||failed.Contains(order.key))continue;
                workKey=order.key;
                try{work=System.Threading.Tasks.Task.Run(Plan(order));}
                catch(System.Exception error){PierLog.Error(error);failed.Add(order.key);continue;}
                return;
            }
        }
        // Called on every frame: hands a finished texture to those that wait for it.
        internal static void Finish(){
            if(work==null||!work.IsCompleted)return;
            var done=work;work=null;
            try{
                if(done.IsFaulted){PierLog.Error(done.Exception.GetBaseException());failed.Add(workKey);}
                else Keep(workKey,done.Result);
            }catch(System.Exception error){PierLog.Error(error);failed.Add(workKey);}
            Forget();
            foreach(var pair in new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<Material,Order>>(wanted)){
                if(failed.Contains(pair.Value.key))wanted.Remove(pair.Key);
                else if(Made(pair.Value.key)){wanted.Remove(pair.Key);Wear(pair.Key,pair.Value.key);}
            }
            Start();
        }
        static void Forget(){
            foreach(var mat in new System.Collections.Generic.List<Material>(wanted.Keys))if(!mat)wanted.Remove(mat);
        }
        static void Keep(int key,Baked baked){
            var albedo=Texture("PierBuilderWood",baked,baked.albedo,8);
            normals[key]=Texture("PierBuilderWoodNormal",baked,baked.normal,4);albedos[key]=albedo;
        }
        // What is left to do needs no engine and can run aside. Only the picture of a photograph is opened here.
        static System.Func<Baked> Plan(Order order){
            if(order.photo==0)return ()=>Build(order);
            if(GameWood.Has(order.photo)){
                var drawn=GameWood.Read(order.photo,out int wide,out int high);
                return ()=>Photo(GameWood.Planks(drawn,wide,high),wide,high,order);
            }
            string path=PhotoFile(Photos[order.photo])??throw new System.IO.FileNotFoundException("wood photo missing "+Photos[order.photo]);
            var loaded=new Texture2D(2,2,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
            try{
                if(!loaded.LoadImage(System.IO.File.ReadAllBytes(path)))throw new System.IO.InvalidDataException("wood photo unreadable "+path);
                int across=loaded.width,down=loaded.height;var source=loaded.GetPixels32();
                return ()=>Photo(source,across,down,order);
            }finally{UnityEngine.Object.Destroy(loaded);}
        }
        // Every step of a generator slider makes a map of some 20 MB. Those on no material go.
        static void LetGo(){
            var gone=new System.Collections.Generic.List<Material>();
            foreach(var mat in worn.Keys)if(!mat)gone.Add(mat);
            foreach(var mat in gone)worn.Remove(mat);
            var used=new System.Collections.Generic.HashSet<int>(worn.Values);
            foreach(var order in wanted.Values)used.Add(order.key);
            foreach(int key in new System.Collections.Generic.List<int>(albedos.Keys)){
                if(used.Contains(key))continue;
                UnityEngine.Object.Destroy(albedos[key]);albedos.Remove(key);
                if(normals.TryGetValue(key,out var normal)){UnityEngine.Object.Destroy(normal);normals.Remove(key);}
            }
        }
        static Baked Build(Order order){
            const int size=512;
            int tilesU=order.turn?WoodMap.Long:1,tilesV=order.turn?1:WoodMap.Long,width=size*tilesU,height=size*tilesV;
            WoodMap.Build(size,tilesU,tilesV,order.grain,order.knots,order.knotSize,order.noise,order.wave,order.sharp,out var tones,out var relief);
            var pixels=new Color32[width*height];
            for(int i=0;i<pixels.Length;i++){float tone=tones[i]*255;pixels[i]=new Color32((byte)(tone+.5f),(byte)(tone*.97f+.5f),(byte)(tone*.92f+.5f),255);}
            return Bake(pixels,relief,width,height);
        }
        static Baked Bake(Color32[] pixels,float[] relief,int width,int height)=>
            new Baked{width=width,height=height,albedo=MipChain.Of(pixels,width,height),normal=MipChain.Of(Bumps(relief,width,height),width,height)};
        static Texture2D Texture(string name,Baked baked,Color32[][] levels,int aniso){
            var texture=new Texture2D(baked.width,baked.height,TextureFormat.RGBA32,true){name=name,wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=aniso,hideFlags=HideFlags.HideAndDontSave};
            for(int i=0;i<levels.Length&&i<texture.mipmapCount;i++)texture.SetPixels32(levels[i],i);
            texture.Apply(false,true);
            return texture;
        }
        static Color32[] Bumps(float[] relief,int width,int height){
            var bumps=new Color32[width*height];
            System.Threading.Tasks.Parallel.For(0,height,WoodMap.Aside,y=>{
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
        static Baked Photo(Color32[] source,int across,int down,Order order){
            float sharp=WoodMap.Sharp(order.sharp);
            int width=down,height=across;
            var pixels=new Color32[width*height];var relief=new float[width*height];
            byte Part(float value)=>(byte)(value*255+.5f);
            for(int y=0;y<height;y++)for(int x=0;x<width;x++){
                var sample=source[x*across+(across-1-y)];
                float r=sample.r/255f,g=sample.g/255f,b=sample.b/255f;
                float tone=WoodMap.Crisp(.299f*r+.587f*g+.114f*b,sharp);
                // The wood of the game keeps its stains, its tone as a whole is even already.
                pixels[y*width+x]=GameWood.Has(order.photo)?new Color32(Part(WoodMap.Crisp(r,sharp)),Part(WoodMap.Crisp(g,sharp)*.97f),Part(WoodMap.Crisp(b,sharp)*.92f),255):
                    order.keepColor?new Color32(Part(WoodMap.Crisp(r,sharp)),Part(WoodMap.Crisp(g,sharp)),Part(WoodMap.Crisp(b,sharp)),255):new Color32(Part(tone),Part(tone*.97f),Part(tone*.92f),255);
                relief[y*width+x]=tone;
            }
            return Bake(pixels,relief,width,height);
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

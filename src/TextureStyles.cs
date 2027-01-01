using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PierBuilder
{
    [Serializable]
    internal sealed class TextureCard
    {
        public string name;
        public bool preset;
        public int photo,grain=4,knots=5,knotSize=3,noise=3,wave=3,sharp=3;
        public float scale=1f;
    }

    [Serializable]
    internal sealed class TextureLibrary
    {
        public List<TextureCard> custom=new List<TextureCard>();
        public long nextNumber=1;
        internal const int Limit=6;

        internal void IncludeName(string name){
            const string prefix="Текстура ";
            if(name!=null&&name.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)
               &&long.TryParse(name.Substring(prefix.Length),out long n)&&n>=nextNumber&&n<long.MaxValue)
                nextNumber=n+1;
        }
        internal string NextName(){
            foreach(var card in custom)IncludeName(card.name);
            return "Текстура "+nextNumber++;
        }
        internal bool TryAdd(TextureCard card){
            if(custom.Count>=Limit)return false;
            card.name=NextName();
            card.preset=false;card.photo=0;
            TextureStyles.Clamp(card);
            custom.Add(card);
            return true;
        }
    }

    internal static class TextureStyles
    {
        internal const int PresetCount=9;
        internal static string DefaultPath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),@"AppData\LocalLow\Colossal Order\Cities Skylines II\Mods\PierBuilder\texture-styles.json");

        internal static TextureCard[] Presets()=>new[]{
            Photo("Мелкое",1),
            Photo("Дуб",2),
            Photo("Причал 1",GameWood.First),
            Photo("Причал 2",GameWood.First+1),
            Fresh("Сосна",4,5,3,3,3),
            Fresh("Дуб",3,4,4,3,4),
            Fresh("Кедр",2,2,2,4,3),
            Fresh("Тик",3,1,5,2,3),
            Fresh("Ясень",1,0,2,5,4)
        };

        internal static TextureCard Photo(string name,int photo){
            var card=new TextureCard{name=name,preset=true,photo=photo};
            Clamp(card);
            return card;
        }

        internal static TextureCard Fresh(string name,int grain,int knots,int noise,int wave,int sharp){
            var card=new TextureCard{name=name,preset=true,photo=0,grain=grain,knots=knots,noise=noise,wave=wave,sharp=sharp};
            Clamp(card);
            return card;
        }

        internal static void Clamp(TextureCard card){
            if(card==null)return;
            card.photo=Math.Max(0,Math.Min(Style.Photos,card.photo));
            card.grain=Math.Max(1,Math.Min(4,card.grain<=0?4:card.grain));
            card.knots=Math.Max(0,Math.Min(5,card.knots));
            card.knotSize=Math.Max(1,Math.Min(6,card.knotSize<=0?3:card.knotSize));
            card.noise=Math.Max(1,Math.Min(10,card.noise<=0?3:card.noise));
            card.wave=Math.Max(1,Math.Min(6,card.wave<=0?3:card.wave));
            card.sharp=Math.Max(1,Math.Min(6,card.sharp<=0?3:card.sharp));
            card.scale=Style.SnapTextureScale(card.scale);
            card.name=CleanName(card.name);
        }

        internal static string CleanName(string name){
            if(string.IsNullOrEmpty(name))return "";
            name=name.Trim().Replace("\r","").Replace("\n","");
            return name.Length<=32?name:name.Substring(0,32);
        }

        internal static TextureLibrary Load(string path){
            var library=new TextureLibrary();
            try{
                if(string.IsNullOrEmpty(path)||!File.Exists(path))return library;
                var token=JToken.Parse(File.ReadAllText(path));
                var saved=token is JArray?new TextureLibrary{custom=token.ToObject<List<TextureCard>>()}:
                    token.ToObject<TextureLibrary>();
                if(saved?.custom==null)return library;
                library.nextNumber=Math.Max(1,saved.nextNumber);
                foreach(var item in saved.custom)library.IncludeName(CleanName(item?.name));
                var used=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach(var item in saved.custom){
                    if(item==null)continue;
                    var card=Copy(item);
                    card.preset=false;card.photo=0;
                    Clamp(card);
                    if(card.name.Length==0||used.Contains(card.name))card.name=library.NextName();
                    used.Add(card.name);
                    library.custom.Add(card);
                }
            }catch(Exception error){PierLog.Warn("texture styles: "+error.Message);}
            return library;
        }

        internal static void Save(string path,TextureLibrary library){
            try{
                var folder=Path.GetDirectoryName(path);
                if(!string.IsNullOrEmpty(folder))Directory.CreateDirectory(folder);
                File.WriteAllText(path,JsonConvert.SerializeObject(library));
            }catch(Exception error){PierLog.Warn("texture styles save: "+error.Message);}
        }

        internal static TextureCard Copy(TextureCard card){
            if(card==null)return Fresh("Сосна",4,5,3,3,3);
            return new TextureCard{name=card.name,preset=card.preset,photo=card.photo,grain=card.grain,knots=card.knots,knotSize=card.knotSize,noise=card.noise,wave=card.wave,sharp=card.sharp,scale=card.scale};
        }

        internal static TextureCard[] Cards(List<TextureCard> custom){
            var presets=Presets();
            int extra=custom==null?0:custom.Count;
            var cards=new TextureCard[presets.Length+extra];
            for(int i=0;i<presets.Length;i++)cards[i]=presets[i];
            for(int i=0;i<extra;i++){
                var card=Copy(custom[i]);
                card.preset=false;
                card.photo=0;
                Clamp(card);
                cards[presets.Length+i]=card;
            }
            return cards;
        }

        internal static TextureCard Capture(Style style,bool posts){
            style.Ensure();
            return new TextureCard{
                photo=0,
                grain=posts?style.postTextureGrain:style.textureGrain,
                knots=posts?style.postTextureKnots:style.textureKnots,
                knotSize=posts?style.postTextureKnotSize:style.textureKnotSize,
                noise=posts?style.postTextureNoise:style.textureNoise,
                wave=posts?style.postTextureWave:style.textureWave,
                sharp=posts?style.postTextureSharp:style.textureSharp,
                scale=posts?style.postTextureScale:style.textureScale
            };
        }

        internal static void Apply(Style style,TextureCard card,int slot,bool posts){
            if(style==null||card==null)return;
            Clamp(card);
            if(posts){
                style.postTexturePhoto=card.photo;
                style.postTextureGrain=card.grain;
                style.postTextureKnots=card.knots;
                style.postTextureKnotSize=card.knotSize;
                style.postTextureNoise=card.noise;
                style.postTextureWave=card.wave;
                style.postTextureSharp=card.sharp;
                style.postTextureScale=card.scale;
                style.postTextureSlot=slot;
                style.postTextureSet=true;
            }else{
                style.texturePhoto=card.photo;
                style.textureGrain=card.grain;
                style.textureKnots=card.knots;
                style.textureKnotSize=card.knotSize;
                style.textureNoise=card.noise;
                style.textureWave=card.wave;
                style.textureSharp=card.sharp;
                style.textureScale=card.scale;
                style.textureSlot=slot;
                style.texturePick=true;
            }
            style.Ensure();
        }

        internal static void ShiftSlot(ref int slot,int removed,int fallback){
            if(slot==removed)slot=fallback;
            else if(slot>removed)slot--;
        }
    }
}

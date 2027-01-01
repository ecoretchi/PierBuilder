using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Colossal.IO.AssetDatabase;
using Newtonsoft.Json;
using UnityEngine;

namespace PierBuilder
{
    // The wood of the piers of the fishing harbour. The pictures belong to the game and are not in the mod:
    // they are read from the player's own game. Without them the boards get the generated wood.
    internal static class GameWood
    {
        // The first of them in Style.texturePhoto, after the two files of the mod.
        internal const int First=3;
        // PierWood01 and PierWood02, the world space colour.
        static readonly string[] Ids={"02bf584a44e789a7b92fbbce5a1542cc","3748c2918389a7a4ec4134d02727f9d2"};
        // Metres of one picture: 4 m along the planks, and across them what is left without the gaps.
        const float Along=4,Across=2.85f;
        const float Light=190;
        internal static bool Has(int photo)=>photo>=First&&photo<First+Ids.Length;
        // BoardGrain draws the grain .72 as wide.
        internal static Vector2 Tiles=>new Vector2(Across*.72f,Along);

        // Needs the engine, so it is called on the main thread.
        internal static Color32[] Read(int photo,out int across,out int down){
            if(!AssetDatabase.global.TryGetAsset<TextureAsset>(Colossal.Hash128.Parse(Ids[photo-First]),out var asset)||asset==null)
                throw new System.IO.FileNotFoundException("the game has no wood "+Ids[photo-First]);
            Texture2D packed=null,plain=null;RenderTexture target=null;var before=RenderTexture.active;
            asset.LoadData(0);
            try{
                packed=new Texture2D(asset.width,asset.height,asset.format,asset.mipsCount>1?UnityEngine.Experimental.Rendering.TextureCreationFlags.MipChain:UnityEngine.Experimental.Rendering.TextureCreationFlags.None){hideFlags=HideFlags.HideAndDontSave};
                packed.LoadRawTextureData(asset.rawData);packed.Apply(false,false);
                // The picture is packed for the graphics card, and only the card can unpack it.
                target=RenderTexture.GetTemporary(asset.width,asset.height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
                Graphics.Blit(packed,target);
                RenderTexture.active=target;
                plain=new Texture2D(asset.width,asset.height,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
                plain.ReadPixels(new Rect(0,0,asset.width,asset.height),0,0);
                across=plain.width;down=plain.height;
                return plain.GetPixels32();
            }finally{
                asset.ReleaseData();
                RenderTexture.active=before;
                if(target)RenderTexture.ReleaseTemporary(target);
                if(packed)UnityEngine.Object.Destroy(packed);
                if(plain)UnityEngine.Object.Destroy(plain);
            }
        }
        // The planks without the gaps between them, in an even tone. Needs no engine.
        internal static Color32[] Planks(Color32[] source,int across,int down){
            var joined=PlankCut.Join(source,across,down);
            PlankCut.Level(joined,Light);
            return joined;
        }

        // The pictures of the cards: the panel cannot open the files of the game, so they are sent to it.
        // A card without a picture is not shown.
        const int Side=160;
        static readonly Dictionary<int,string> cards=new Dictionary<int,string>();
        static int next=First;
        static Task<Color32[]> work;
        // One step on each call while the tool is open. True when there is something new for the panel.
        internal static bool Step(){
            if(next>=First+Ids.Length)return false;
            try{
                if(work==null){
                    var source=Read(next,out int across,out int down);
                    work=Task.Run(()=>PlankCut.Piece(Planks(source,across,down),across,down,Side,2));
                    return false;
                }
                if(!work.IsCompleted)return false;
                var picture=new Texture2D(Side,Side,TextureFormat.RGBA32,false){hideFlags=HideFlags.HideAndDontSave};
                try{
                    picture.SetPixels32(work.GetAwaiter().GetResult());
                    cards[next]="data:image/png;base64,"+Convert.ToBase64String(picture.EncodeToPNG());
                }finally{UnityEngine.Object.Destroy(picture);}
                work=null;next++;
                return true;
            }catch(Exception error){PierLog.Warn("wood of the game: "+error.Message);work=null;next++;return false;}
        }
        internal static string Json=>JsonConvert.SerializeObject(new{pictures=cards});
    }
}

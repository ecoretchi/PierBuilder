using System;
using System.Linq;
using PierBuilder;
using UnityEngine;

// The drawn planks of the game without the gaps between them, and where the cards of textures moved.
static class PlankCutCheck
{
    static void Is(bool ok,string what){if(!ok)throw new Exception("Wood of the game: "+what);}
    internal static void Run(){
        const int across=64,down=256;
        // Gaps that wander by a row, one of them at the very edge.
        int[] gaps={0,44,94,134,178,220};
        var source=new Color32[across*down];
        for(int y=0;y<down;y++)for(int x=0;x<across;x++){
            bool gap=gaps.Any(g=>{int off=Math.Abs(((y-g-(x/16%2))%down+down+down/2)%down-down/2);return off<=1;});
            int tone=gap?20:110+(x*7+y*13)%21;
            source[y*across+x]=new Color32((byte)(tone*1.1f),(byte)tone,(byte)(tone*.7f),255);
        }
        Is(PlankCut.Planks(source,across,down).Count==gaps.Length,"every plank is found, the one over the edge too");
        var joined=PlankCut.Join(source,across,down);
        Is(joined.Length==source.Length,"the size stays");
        Is(joined.Min(c=>c.g)>=105,"no gap is left, darkest "+joined.Min(c=>c.g));
        PlankCut.Level(joined,190);
        foreach(double mean in new[]{joined.Average(c=>(double)c.r),joined.Average(c=>(double)c.g),joined.Average(c=>(double)c.b)})Is(Math.Abs(mean-190)<2,"an even tone "+mean);
        var even=Enumerable.Repeat(new Color32(90,90,90,255),across*down).ToArray();
        Is(PlankCut.Join(even,across,down)==even,"without gaps the picture stays");
        Is(PlankCut.Piece(source,across,down,16,2).Length==256,"the piece for the card");

        // Saved before the two woods of the game: the files stay, the rest moves by two.
        Is(Style.ShiftGameSlot(-1)==-1&&Style.ShiftGameSlot(0)==0&&Style.ShiftGameSlot(1)==1&&Style.ShiftGameSlot(2)==4&&Style.ShiftGameSlot(7)==9,"cards moved");
        var old=new Style{texturePick=true,textureRev=2,textureSlot=7,postTextureSet=true,postTextureSlot=1,postTexturePhoto=2};
        old.Ensure();old.Ensure();
        Is(old.textureSlot==9&&old.postTextureSlot==1&&old.postTexturePhoto==2&&old.textureRev==3,"moved once");
        var wharf=new Style{texturePick=true,textureRev=3,textureSlot=3,texturePhoto=4};wharf.Ensure();
        Is(wharf.texturePhoto==4&&wharf.textureSlot==3,"the wood of the game is kept");
        Console.WriteLine("PASS wood of the game: planks without gaps, even tone, cards moved by two");
    }
}

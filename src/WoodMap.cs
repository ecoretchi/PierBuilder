using System;
using System.Threading.Tasks;

namespace PierBuilder
{
    // The generated wood as numbers, without the engine. One tile is a unit square of the map,
    // and the map is several different tiles long that join without a seam, the last to the first too.
    internal static class WoodMap
    {
        // Tiles in a row along a board: 8 m, or 11 m with the texture turned.
        internal const int Long=8;
        static readonly float[] GrainHz={22f,30f,38f,46f};
        static readonly float[] NoiseAmp={.2f,.55f,1f,1.7f,2.5f,3.4f,4.4f,5.5f,6.7f,8f};
        static readonly float[] WaveAmp={.018f,.036f,.055f,.080f,.110f,.145f};
        static readonly float[] SharpAmp={.55f,.78f,1f,1.28f,1.62f,2.05f};
        // Part of the processor alone, the city keeps the rest.
        internal static readonly ParallelOptions Aside=new ParallelOptions{MaxDegreeOfParallelism=Math.Max(1,Environment.ProcessorCount/3)};
        internal static float Sharp(int step)=>SharpAmp[step-1];

        // tone and height by rows, size*tilesU by size*tilesV of them.
        internal static void Build(int size,int tilesU,int tilesV,int grainStep,int knots,int knotSize,int noiseStep,int waveStep,int sharpStep,out float[] tone,out float[] height){
            int width=size*tilesU,rows=size*tilesV;
            var tones=new float[width*rows];var heights=new float[width*rows];
            var wood=new Wood(tilesU,tilesV,grainStep,knots,knotSize,noiseStep,waveStep,sharpStep);
            Parallel.For(0,rows,Aside,y=>{for(int x=0;x<width;x++)wood.At(x/(float)size,y/(float)size,out tones[y*width+x],out heights[y*width+x]);});
            tone=tones;height=heights;
        }
        internal sealed class Wood
        {
            readonly float grainHz,fineHz,chaos,wave,sharp;
            readonly KnotGrain.Field field;
            readonly Lattice broad,small,shake,fibers,shift,swell;
            internal Wood(int tilesU,int tilesV,int grainStep,int knots,int knotSize,int noiseStep,int waveStep,int sharpStep){
                field=new KnotGrain.Field(knots,knotSize,tilesU,tilesV);
                grainHz=GrainHz[grainStep-1];chaos=NoiseAmp[noiseStep-1];wave=WaveAmp[waveStep-1];sharp=SharpAmp[sharpStep-1];
                // An even count of half waves joins with itself.
                fineHz=2*MathF.Round(grainHz*(59f/46f));
                broad=new Lattice(3.1f,1.7f,tilesU,tilesV,0);small=new Lattice(9.4f,4.2f,tilesU,tilesV,0);
                shake=new Lattice(18,18,tilesU,tilesV,0);fibers=new Lattice(2.2f,grainHz*(28f/46f),tilesU,tilesV,0);
                // Without these two the wave would repeat twice in every tile.
                shift=new Lattice(.625f,.375f,tilesU,tilesV,71);swell=new Lattice(.5f,.5f,tilesU,tilesV,113);
            }
            internal void At(float u,float v,out float tone,out float height){
                field.At(u,v,out float wv,out float knot);float wu=u;
                float bend=wave*(.5f+swell.At(wu,wv))*MathF.Sin(wu*MathF.PI*4f+5f*(shift.At(wu,wv)-.5f));
                float warp=(broad.At(wu,wv)*.045f+small.At(wu,wv)*.012f)*chaos;
                float grain=.5f+.5f*MathF.Sin((wv+bend+warp)*MathF.PI*grainHz);
                float fine=.5f+.5f*MathF.Sin((wv+bend+warp*1.8f)*MathF.PI*fineHz+shake.At(wu,wv)*2.4f*chaos);
                float fiber=fibers.At(wu,wv);
                tone=Crisp(.78f+.16f*grain+.05f*fine+.04f*fiber-.38f*knot,sharp);
                height=.5f+(grain*.55f+fine*.2f+fiber*.15f-knot*.7f-.5f)*sharp;
            }
        }
        internal static float Crisp(float value,float sharp)=>Math.Max(0,Math.Min(1,.5f+(value-.5f)*sharp));

        // Smooth noise with a whole number of cells on the map, so its edges meet.
        readonly struct Lattice
        {
            readonly int across,down;
            // The noise of every corner of the cells, by rows.
            readonly float[] corners;
            readonly float fx,fy;
            internal Lattice(float perTileU,float perTileV,int tilesU,int tilesV,int salt){
                across=Math.Max(1,(int)MathF.Round(perTileU*tilesU));down=Math.Max(1,(int)MathF.Round(perTileV*tilesV));
                fx=across/(float)tilesU;fy=down/(float)tilesV;
                corners=new float[across*down];
                for(int y=0;y<down;y++)for(int x=0;x<across;x++)corners[y*across+x]=KnotGrain.Hash(x+salt,y);
            }
            internal float At(float u,float v){
                float x=u*fx,y=v*fy;
                int x0=(int)MathF.Floor(x),y0=(int)MathF.Floor(y);
                float tx=x-x0,ty=y-y0;
                tx=tx*tx*(3-2*tx);ty=ty*ty*(3-2*ty);
                int x1=Mod(x0+1,across),y1=Mod(y0+1,down)*across;x0=Mod(x0,across);y0=Mod(y0,down)*across;
                float a=corners[y0+x0],b=corners[y0+x1],c=corners[y1+x0],d=corners[y1+x1];
                float top=a+(b-a)*tx;
                return top+(c+(d-c)*tx-top)*ty;
            }
            static int Mod(int i,int n){i%=n;return i<0?i+n:i;}
        }
    }
}

using System;

namespace PierBuilder
{
    internal static class KnotGrain
    {
        static readonly float[] Size={.55f,.75f,1f,1.35f,1.75f,2.2f};
        internal static void Center(int index,out float cx,out float cy){
            cx=Hash(index,3);cy=Hash(index,9);
        }
        internal static void Warp(float u,float v,int knots,int knotSize,out float wu,out float wv)=>Warp(u,v,knots,knotSize,1,1,out wu,out wv);
        // Each tile of the map has knots of its own. A knot reaches half a tile, so only the tiles next to the point matter.
        internal static void Warp(float u,float v,int knots,int knotSize,int tilesU,int tilesV,out float wu,out float wv){
            knots=Math.Max(0,Math.Min(5,knots));
            float radius=Size[Step(knotSize)]/4.6f*1.7f,r2=radius*radius,dv=0;
            Around(u,tilesU,out int fromU,out int toU);Around(v,tilesV,out int fromV,out int toV);
            for(int a=fromU;a<=toU;a++)for(int b=fromV;b<=toV;b++)for(int i=0;i<knots;i++){
                Offset(u,v,a,b,i,tilesU,tilesV,out float dx,out float dy);
                if(Math.Abs(dx)>=.5f||Math.Abs(dy)>=.5f)continue;
                float x=dx*StretchU,y=dy*StretchV,d2=x*x+y*y;
                float fade=(float)Math.Exp(-d2/(r2*12f))*Edge(dx)*Edge(dy);
                float block=Math.Min(r2/Math.Max(d2,1e-8f),1f);
                dv-=y*block*fade/StretchV;
            }
            wu=u;wv=v+dv;
        }
        // How dark the knot is at a point, from 0 to 1.
        internal static float Knot(float u,float v,int knots,int knotSize,int tilesU,int tilesV){
            float best=0,fall=4.6f/Size[Step(knotSize)];
            Around(u,tilesU,out int fromU,out int toU);Around(v,tilesV,out int fromV,out int toV);
            for(int a=fromU;a<=toU;a++)for(int b=fromV;b<=toV;b++)for(int i=0;i<knots;i++){
                Offset(u,v,a,b,i,tilesU,tilesV,out float dx,out float dy);
                best=Math.Max(best,1f-(float)Math.Sqrt(dx*dx*2.2f+dy*dy*7f)*fall);
            }
            return best*best;
        }
        // Warp and Knot at once for a whole map, with the places of the knots counted beforehand.
        internal sealed class Field
        {
            readonly int knots,tilesU,tilesV;
            readonly float r2,fall;
            readonly float[] across,down;
            internal Field(int knots,int knotSize,int tilesU,int tilesV){
                this.knots=Math.Max(0,Math.Min(5,knots));this.tilesU=tilesU;this.tilesV=tilesV;
                float radius=Size[Step(knotSize)]/4.6f*1.7f;r2=radius*radius;fall=4.6f/Size[Step(knotSize)];
                across=new float[tilesU*tilesV*5];down=new float[across.Length];
                for(int tile=0;tile<tilesU*tilesV;tile++)for(int i=0;i<5;i++)Center(i+7*tile,out across[tile*5+i],out down[tile*5+i]);
            }
            internal void At(float u,float v,out float wv,out float knot){
                float dv=0,best=0;
                Around(u,tilesU,out int fromU,out int toU);Around(v,tilesV,out int fromV,out int toV);
                for(int a=fromU;a<=toU;a++)for(int b=fromV;b<=toV;b++){
                    int tile=((a%tilesU+tilesU)%tilesU+(b%tilesV+tilesV)%tilesV*tilesU)*5;
                    for(int i=0;i<knots;i++){
                        float dx=Wrap(u-a-across[tile+i],tilesU),dy=Wrap(v-b-down[tile+i],tilesV);
                        float near=dx*dx*2.2f+dy*dy*7f;
                        // Further away the root is only taken to find that the knot does not reach.
                        if(near*fall*fall<1.001f)best=Math.Max(best,1f-(float)Math.Sqrt(near)*fall);
                        if(Math.Abs(dx)>=.5f||Math.Abs(dy)>=.5f)continue;
                        float x=dx*StretchU,y=dy*StretchV,d2=x*x+y*y;
                        float fade=(float)Math.Exp(-d2/(r2*12f))*Edge(dx)*Edge(dy);
                        float block=Math.Min(r2/Math.Max(d2,1e-8f),1f);
                        dv-=y*block*fade/StretchV;
                    }
                }
                wv=v+dv;knot=best*best;
            }
        }
        static readonly float StretchU=(float)Math.Sqrt(2.2),StretchV=(float)Math.Sqrt(7);
        static int Step(int knotSize)=>Math.Max(1,Math.Min(6,knotSize<=0?3:knotSize))-1;
        static void Around(float at,int tiles,out int from,out int to){
            from=to=0;
            if(tiles<2)return;
            int tile=(int)Math.Floor(at);from=tile-1;to=tiles<3?tile:tile+1;
        }
        static void Offset(float u,float v,int tileU,int tileV,int index,int tilesU,int tilesV,out float dx,out float dy){
            int a=(tileU%tilesU+tilesU)%tilesU,b=(tileV%tilesV+tilesV)%tilesV;
            Center(index+7*(a+b*tilesU),out float cx,out float cy);
            dx=Wrap(u-a-cx,tilesU);dy=Wrap(v-b-cy,tilesV);
        }
        static float Wrap(float d,int tiles)=>d-tiles*(float)Math.Round(d/tiles);
        static float Edge(float d){
            float t=Math.Min(1f,Math.Abs(d)*2f);
            float w=1f-t;
            return w*w;
        }
        internal static float Hash(int x,int y){
            int n=x*374761393+y*668265263;
            n=(n^(n>>13))*1274126177;
            return ((n^(n>>16))&0x7fffffff)/2147483647f;
        }
    }
}

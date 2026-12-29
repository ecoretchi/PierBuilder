using System;

namespace PierBuilder
{
    internal static class KnotGrain
    {
        static readonly float[] Size={.55f,.75f,1f,1.35f,1.75f,2.2f};
        internal static void Center(int index,out float cx,out float cy){
            cx=Hash(index,3);cy=Hash(index,9);
        }
        internal static void Warp(float u,float v,int knots,int knotSize,out float wu,out float wv){
            knots=Math.Max(0,Math.Min(5,knots));
            knotSize=Math.Max(1,Math.Min(6,knotSize<=0?3:knotSize));
            float radius=Size[knotSize-1]/4.6f*1.7f;
            float sx=(float)Math.Sqrt(2.2),sy=(float)Math.Sqrt(7);
            float dv=0;
            for(int i=0;i<knots;i++){
                Center(i,out float cx,out float cy);
                float dx=Wrap(u-cx),dy=Wrap(v-cy);
                float x=dx*sx,y=dy*sy;
                float d2=x*x+y*y,r2=radius*radius;
                float fade=(float)Math.Exp(-d2/(r2*12f))*Edge(dx)*Edge(dy);
                float block=Math.Min(r2/Math.Max(d2,1e-8f),1f);
                float bent=y*(1f-block*fade);
                dv+=(bent-y)/sy;
            }
            wu=u;wv=v+dv;
        }
        static float Wrap(float d){
            if(d>.5f)d-=1f;
            if(d<-.5f)d+=1f;
            return d;
        }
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

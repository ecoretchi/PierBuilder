using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The game draws the planks of its own piers into one picture, with dark gaps between them. Our boards are
    // real and have gaps of their own, so the drawn ones are cut out and the planks are joined. Without the engine.
    internal static class PlankCut
    {
        // Rows over which two planks run into each other, and rows cut beside a gap that is not quite straight.
        const int Blend=8,Beside=3,Near=30;

        // The planks as rows [from, to) of a picture with the grain across it. The last one may go on past the edge.
        internal static List<(int from,int to)> Planks(Color32[] source,int across,int down){
            var light=new float[down];
            for(int y=0;y<down;y++){
                float sum=0;
                for(int x=0;x<across;x++){var c=source[y*across+x];sum+=.299f*c.r+.587f*c.g+.114f*c.b;}
                light[y]=sum/across;
            }
            var dark=new bool[down];var around=new float[Near*2+1];
            for(int y=0;y<down;y++){
                for(int k=-Near;k<=Near;k++)around[k+Near]=light[((y+k)%down+down)%down];
                Array.Sort(around);
                if(light[y]>=around[Near]*.84f)continue;
                for(int k=-Beside;k<=Beside;k++)dark[((y+k)%down+down)%down]=true;
            }
            var planks=new List<(int,int)>();
            int first=Array.IndexOf(dark,true);
            if(first<0)return planks;
            int start=-1;
            for(int i=1;i<=down;i++){
                int y=first+i;bool gap=dark[y%down];
                if(!gap&&start<0)start=y;
                if(!gap||start<0)continue;
                if(y-start>=Blend*3)planks.Add((start,y));
                start=-1;
            }
            return planks;
        }

        // A picture of the same size without the gaps. Its edges still meet.
        internal static Color32[] Join(Color32[] source,int across,int down){
            var planks=Planks(source,across,down);
            if(planks.Count==0)return source;
            // Every row is one of the picture, or two of them mixed.
            var rows=new List<(int a,int b,float mix)>();
            for(int i=0;i<planks.Count;i++){
                var plank=planks[i];var last=planks[(i+planks.Count-1)%planks.Count];
                for(int r=0;r<plank.to-plank.from-Blend;r++)
                    rows.Add(r<Blend?((last.to-Blend+r)%down,(plank.from+r)%down,(r+1f)/(Blend+1)):((plank.from+r)%down,(plank.from+r)%down,0));
            }
            var joined=new Color32[across*down];
            for(int y=0;y<down;y++){
                float at=y*(float)rows.Count/down;int low=(int)at;
                var one=rows[low];var two=rows[(low+1)%rows.Count];float part=at-low;
                for(int x=0;x<across;x++){
                    var a=source[one.a*across+x];var b=source[one.b*across+x];var c=source[two.a*across+x];var d=source[two.b*across+x];
                    byte Mix(byte p,byte q,byte r,byte s)=>(byte)((p+(q-p)*one.mix)*(1-part)+(r+(s-r)*two.mix)*part+.5f);
                    joined[y*across+x]=new Color32(Mix(a.r,b.r,c.r,d.r),Mix(a.g,b.g,c.g,d.g),Mix(a.b,b.b,c.b,d.b),255);
                }
            }
            return joined;
        }

        // The colour of the board is laid over the wood, so its own colour is taken out as a whole.
        // What differs from it stays: red cracks, pale weathered places.
        internal static void Level(Color32[] pixels,float mean){
            double r=0,g=0,b=0;
            foreach(var c in pixels){r+=c.r;g+=c.g;b+=c.b;}
            if(r<=0||g<=0||b<=0)return;
            float kr=(float)(mean*pixels.Length/r),kg=(float)(mean*pixels.Length/g),kb=(float)(mean*pixels.Length/b);
            byte Part(float value)=>(byte)Math.Min(255,value+.5f);
            for(int i=0;i<pixels.Length;i++){var c=pixels[i];pixels[i]=new Color32(Part(c.r*kr),Part(c.g*kg),Part(c.b*kb),255);}
        }

        // A square piece from the middle, size pixels wide, each the mean of step by step of them.
        internal static Color32[] Piece(Color32[] pixels,int across,int down,int size,int step){
            var piece=new Color32[size*size];
            int left=Math.Max(0,(across-size*step)/2),low=Math.Max(0,(down-size*step)/2);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                int r=0,g=0,b=0;
                for(int j=0;j<step;j++)for(int i=0;i<step;i++){
                    var c=pixels[(low+y*step+j)%down*across+(left+x*step+i)%across];r+=c.r;g+=c.g;b+=c.b;
                }
                int n=step*step;piece[y*size+x]=new Color32((byte)(r/n),(byte)(g/n),(byte)(b/n),255);
            }
            return piece;
        }
    }
}

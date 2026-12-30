using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The smaller copies of a texture, each pixel the mean of four. Made aside, so the game does not have to stop for them.
    internal static class MipChain
    {
        internal static Color32[][] Of(Color32[] pixels,int width,int height){
            var levels=new List<Color32[]>{pixels};
            while(width>1||height>1){
                int w=Math.Max(1,width/2),h=Math.Max(1,height/2);
                var from=levels[levels.Count-1];var to=new Color32[w*h];
                for(int y=0;y<h;y++){
                    int low=Math.Min(y*2,height-1)*width,high=Math.Min(y*2+1,height-1)*width;
                    for(int x=0;x<w;x++){
                        int left=Math.Min(x*2,width-1),right=Math.Min(x*2+1,width-1);
                        var a=from[low+left];var b=from[low+right];var c=from[high+left];var d=from[high+right];
                        to[y*w+x]=new Color32((byte)((a.r+b.r+c.r+d.r+2)>>2),(byte)((a.g+b.g+c.g+d.g+2)>>2),(byte)((a.b+b.b+c.b+d.b+2)>>2),(byte)((a.a+b.a+c.a+d.a+2)>>2));
                    }
                }
                levels.Add(to);width=w;height=h;
            }
            return levels.ToArray();
        }
    }
}

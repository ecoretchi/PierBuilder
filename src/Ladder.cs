using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The flights of a pier and the ladders of the exits that got none. Walkers' areas and paths look at the flights only.
    internal sealed class Ways : List<Link>
    {
        internal readonly List<Ladder> ladders=new List<Ladder>();
        static readonly List<Ladder> Nothing=new List<Ladder>();
        internal static List<Ladder> Of(List<Link> links)=>(links as Ways)?.ladders??Nothing;
    }
    // Two posts with rungs at the edge of the deck, down to the land or into the water. Nobody walks on it.
    internal sealed class Ladder
    {
        internal const float Most=2.5f;
        // Metres it takes along the edge, and the free place before the edge.
        internal const float Wide=.6f,Deep=.6f;
        // The posts end this far over the deck, as something to hold on to, and this far under the water or the ground.
        const float Grip=.9f,Under=.6f,Into=.1f;
        const float Stile=.07f,Rung=.045f,Step=.3f,Off=.03f;
        internal int part;
        internal Vector2 center,along,outward;
        // drop: metres from the deck to the land or to the water. bottom: height of the lower end.
        internal float deck,drop,bottom;

        // The choice of the player, or the last resort of an exit. Null when it is too high, level anyway, or when something stands there.
        internal static Ladder At(Aim aim,float deck,Site site,Func<List<Vector2>,float,bool> free){
            if(aim.flight!=null||aim.reason==null||aim.kind==AimKind.Deck||aim.width<=0||site?.ground==null||site.dry==null)return null;
            var foot=aim.At(0,Off+Stile*.5f);
            float land=site.ground(foot);
            if(float.IsNaN(land))return null;
            var dry=site.dry(foot);
            if(dry==null){aim.waiting=true;return null;}
            float level=land;
            if(dry==false){
                if(site.water==null)return null;
                level=Math.Max(land,site.water(foot));
                if(float.IsNaN(level))return null;
            }
            float drop=deck-level;
            if(drop<=Flight.FlatRise+.0001f||drop>Most+.0001f)return null;
            var box=new List<Vector2>{aim.At(-Wide*.5f,0),aim.At(Wide*.5f,0),aim.At(Wide*.5f,Deep),aim.At(-Wide*.5f,Deep)};
            if(!free(box,level))return null;
            return new Ladder{part=aim.part,center=aim.center,along=aim.Along,outward=aim.outward,deck=deck,drop=drop,
                bottom=dry==false?Math.Max(land-Into,level-Under):land-Into};
        }
        internal void Build(Action<Block> to){
            float middle=Off+Stile*.5f,side=(Wide-Stile)*.5f;
            foreach(int sign in new[]{-1,1})Put(sign*side,middle,Stile,Stile,deck+Grip,deck+Grip-bottom);
            for(float down=Step*.5f;deck-down-Rung>bottom;down+=Step)Put(0,middle,side*2-Stile,Rung,deck-down,Rung);

            void Put(float s,float d,float length,float thick,float top,float depth){
                var q=center+along*s+outward*d;var a=along*(length*.5f);var b=new Vector2(-along.y,along.x)*(thick*.5f);
                Vector3 Up(Vector2 p)=>new Vector3(p.x,top,p.y);
                to(new Block{top=new[]{Up(q-a-b),Up(q-a+b),Up(q+a+b),Up(q+a-b)},depth=depth,kind=Timber.Beam});
            }
        }
    }
}

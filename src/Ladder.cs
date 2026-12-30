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
        internal static float Fit(float v)=>Math.Max(1,Math.Min(10,(float)Math.Round(v*2)/2));
        internal static float Length(Opening entry)=>entry.ladder>0?entry.ladder:Most;
        // Metres it takes along the edge, and the free place before the edge.
        internal const float Wide=.6f,Deep=.6f;
        // The posts end this far over the deck, as something to hold on to, and this far under the water or the ground.
        const float Grip=.9f,Under=.6f,Into=.1f;
        const float Stile=.07f,Rung=.045f,Step=.3f,Off=.03f;
        internal int part;
        internal Vector2 center,along,outward;
        // drop: metres from the deck to the land or to the water. bottom: height of the lower end.
        internal float deck,drop,bottom;
        // Metres from the lower end of a ladder that hangs in the air to the land or the water, zero for the others.
        internal float gap;
        internal bool wet;

        // The choice of the player, or the last resort of an exit. Null when the exit is level anyway or something stands there.
        // One that was asked for, or whose length the player has set,
        // hangs from the deck where it does not reach down. By itself a ladder never hangs.
        internal static Ladder At(Aim aim,float deck,Site site,float most,bool may,Func<List<Vector2>,float,bool> free){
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
            if(drop<=Flight.FlatRise+.0001f)return null;
            bool hangs=drop>most+.0001f;
            if(hangs&&!may)return null;
            if(hangs)level=deck-most;
            var box=new List<Vector2>{aim.At(-Wide*.5f,0),aim.At(Wide*.5f,0),aim.At(Wide*.5f,Deep),aim.At(-Wide*.5f,Deep)};
            if(!free(box,level)){aim.unhung="Место под лестницу занято";return null;}
            aim.unhung=null;
            return new Ladder{part=aim.part,center=aim.center,along=aim.Along,outward=aim.outward,deck=deck,drop=drop,gap=hangs?drop-most:0,wet=dry==false,
                bottom=hangs?level:dry==false?Math.Max(land-Into,level-Under):land-Into};
        }
        // What the panel tells about it. Rounded up, so that a small gap does not read as none.
        internal string Note()=>(gap>0?"До "+(wet?"воды":"земли")+" не достаёт "+
            (Math.Ceiling(gap*10-.001f)/10).ToString("0.#",System.Globalization.CultureInfo.InvariantCulture).Replace('.',',')+" м, жители":"Жители")+" по ней не ходят";
        // Why an exit that was asked for a ladder has none.
        internal static string Missing(Aim aim)=>aim.kind==AimKind.Deck?"К контуру лестница не ставится":aim.unhung;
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

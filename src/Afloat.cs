using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // A pontoon: a deck that floats. Its height counts from the water and not from the pier,
    // and floats, fenders and cleats stand in for the piles. Nothing here knows of the game.
    internal static class Afloat
    {
        // Metres from the water up to the deck.
        internal const float Over=.35f,Lowest=.15f,Highest=1;
        internal static float Fit(float v)=>float.IsNaN(v)||float.IsInfinity(v)||v<=0?Over:Math.Max(Lowest,Math.Min(Highest,(float)Math.Round(v*20)/20f));
        // A pontoon needs this much water under all of it.
        internal const float Draft=.3f;
        // Waves are no reason to move: in the editor, and for a built pier, where all of it has to be made anew.
        internal const float Calm=.1f,Tide=.15f;
        // Without water, or while it is not known, the pontoon stays where it was.
        internal static float Settle(float had,float? now,float slack)=>
            now is float level&&!float.IsNaN(level)&&!float.IsInfinity(level)&&!(Math.Abs(level-had)<=slack)?level:had;

        internal const string Ashore="Понтон заходит на сушу, ему нужна вода",Shoal="Под понтоном мелко, нужно хотя бы 0,3 м воды",Unknown="Глубина воды пока неизвестна";
        // Why a pontoon cannot lie here, null when it can. Looks along the edges and over the whole inside.
        internal static string Refuse(List<Vector2> ring,Func<Vector2,float?> depth){
            if(ring==null||ring.Count<3)return null;
            float least=float.MaxValue;
            bool Look(Vector2 q){
                if(!(depth(q) is float deep)||float.IsNaN(deep))return false;
                least=Math.Min(least,deep);return true;
            }
            Vector2 low=ring[0],high=ring[0];
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var b=ring[(i+1)%ring.Count];
                low=Vector2.Min(low,a);high=Vector2.Max(high,a);
                int steps=Math.Max(1,(int)Math.Ceiling((b-a).magnitude/2));
                for(int k=0;k<steps;k++)if(!Look(a+(b-a)*(k/(float)steps)))return Unknown;
            }
            float step=Math.Max(2,Math.Max(high.x-low.x,high.y-low.y)/32);
            for(float x=low.x+step*.5f;x<high.x;x+=step)for(float y=low.y+step*.5f;y<high.y;y+=step){
                var q=new Vector2(x,y);
                if(Picking.Contains(ring,q)&&!Look(q))return Unknown;
            }
            return least<.05f?Ashore:least<Draft?Shoal:null;
        }

        // A box with a level top: its middle line from a to b, its width, and the height of its top over the deck.
        internal struct Box
        {
            internal Vector2 a,b;
            internal float width,top,depth;
            internal List<Vector2> Area(){
                var side=(b-a).normalized;side=new Vector2(-side.y,side.x)*(width*.5f);
                return new List<Vector2>{a-side,a+side,b+side,b-side};
            }
        }
        const float Long=1.6f,Wide=.6f,Apart=2.4f,Inset=.45f,Sunk=.3f;
        // Closed floats under the deck: a row along every edge, and rows over the inside of a wide one.
        internal static List<Box> Floats(List<Vector2> ring,Style style,List<List<Vector2>> holes){
            var made=new List<Box>();var areas=new List<List<Vector2>>();
            float depth=Math.Max(.2f,style.overWater-style.thickness+Sunk),turn=Turn(ring);
            void Put(Vector2 center,Vector2 u){
                var box=new Box{a=center-u*(Long*.5f),b=center+u*(Long*.5f),width=Wide,top=-style.thickness,depth=depth};
                var area=box.Area();
                if(!Join.Covers(ring,area)||holes!=null&&Passage.Meets(area.ToArray(),holes))return;
                for(int i=0;i<made.Count;i++)
                    if(((made[i].a+made[i].b)*.5f-center).sqrMagnitude<(Long+Wide)*(Long+Wide)&&Join.InteriorsOverlap(areas[i],area))return;
                made.Add(box);areas.Add(area);
            }
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var span=ring[(i+1)%ring.Count]-a;float length=span.magnitude;
                if(length<Long)continue;
                var u=span/length;var inward=new Vector2(-u.y,u.x)*turn;
                int count=Math.Max(1,(int)Math.Floor(length/Apart));
                for(int k=0;k<count;k++)Put(a+u*(length*(k+.5f)/count)+inward*Inset,u);
            }
            var along=(ring[1]-ring[0]).normalized;var across=new Vector2(-along.y,along.x);
            float x0=0,x1=0,y0=0,y1=0;
            foreach(var q in ring){
                float x=Vector2.Dot(q-ring[0],along),y=Vector2.Dot(q-ring[0],across);
                x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
            }
            // Hidden under a big deck, they need not stand as close.
            float pitch=Math.Max(Apart,Math.Max(x1-x0,y1-y0)/24);
            for(float y=y0+pitch;y<y1;y+=pitch)for(float x=x0+pitch;x<x1;x+=pitch)Put(ring[0]+along*x+across*y,along);
            return made;
        }
        internal const float PostStep=5,PostHeight=.6f,PostRadius=.09f;
        static float Fit(float v,float rest,float least,float most,float grid)=>
            float.IsNaN(v)||float.IsInfinity(v)||v<=0?rest:Math.Max(least,Math.Min(most,(float)Math.Round(v/grid)*grid));
        internal static float FitStep(float v)=>Fit(v,PostStep,2,10,.5f);
        internal static float FitHeight(float v)=>Fit(v,PostHeight,.3f,1.2f,.05f);
        static List<Vector2> Around(Vector2 q,float half)=>new List<Vector2>{
            q+new Vector2(-half,-half),q+new Vector2(half,-half),q+new Vector2(half,half),q+new Vector2(-half,half)};
        // A place on the edge with nothing of another deck, an entrance or a passage near it. out is half a step outside.
        static bool Open(List<Vector2> border,Style style,List<List<Vector2>> others,List<List<Vector2>> zones,int side,float at,float beside,out Vector2 q,out Vector2 outward){
            var a=border[side];var span=border[(side+1)%border.Count]-a;float length=span.magnitude;var u=span/length;
            outward=new Vector2(u.y,-u.x)*Turn(border);q=a+u*at;
            foreach(float s in new[]{-beside,0,beside})if(style.Hit(side,(at+s)/length,length)>=0)return false;
            foreach(float s in new[]{-beside,0,beside}){
                var past=q+u*s+outward*.3f;
                if(others!=null&&others.Exists(ring=>Picking.Contains(ring,past)))return false;
            }
            return zones==null||!Passage.Meets(Around(q-outward*Set,beside).ToArray(),zones);
        }
        // Posts and piles stand this far in from the edge.
        const float Set=.16f,Deep=.5f;
        // Where posts can stand on one side, in metres along it. Between the places for boats and at both ends of their row,
        // so that no post stands in front of a boat. Null on a side without places.
        static List<float> Gaps(List<Vector2> border,int side,List<(Vector2 at,float half)> places){
            if(places==null||places.Count==0)return null;
            var a=border[side];var span=border[(side+1)%border.Count]-a;float length=span.magnitude;var u=span/length;
            List<float> made=null;
            foreach(var (at,half) in places){
                float s=Vector2.Dot(at-a,u);
                if(s<0||s>length||(a+u*s-at).magnitude>.05f)continue;
                if(made==null)made=new List<float>();
                foreach(float edge in new[]{s-half,s+half}){
                    float spot=Mathf.Clamp(edge,.3f,length-.3f);
                    if(!made.Exists(o=>Math.Abs(o-spot)<.05f))made.Add(spot);
                }
            }
            made?.Sort();return made;
        }
        // Mooring posts along the outer edges, in place of rails. places: those for boats, they set the step where there are any. piles: the ones that guide the pontoon, they are posts enough.
        internal static List<Vector2> Posts(List<Vector2> border,Style style,List<List<Vector2>> others,List<List<Vector2>> zones,List<Vector2> piles=null,List<(Vector2 at,float half)> places=null){
            var made=new List<Vector2>();
            if(!style.moorPosts)return made;
            for(int i=0;i<border.Count;i++){
                float length=(border[(i+1)%border.Count]-border[i]).magnitude;
                if(length<.8f)continue;
                var spots=Gaps(border,i,places);
                int count=spots?.Count??Math.Max(1,(int)Math.Floor(length/FitStep(style.moorStep)+.001f));
                for(int k=0;k<count;k++){
                    if(!Open(border,style,others,zones,i,spots?[k]??length*(k+.5f)/count,PostRadius,out var q,out var outward))continue;
                    q-=outward*Set;
                    if(!Join.Covers(border,Around(q,PostRadius))||made.Exists(p=>(p-q).magnitude<1)||piles!=null&&piles.Exists(p=>(p-q).magnitude<.7f))continue;
                    made.Add(q);
                }
            }
            return made;
        }
        internal const float PileRadius=.2f,PileGap=.06f,Collar=.34f,PileApart=20,PileTall=2;
        // The hole is wider than the pile, so the deck can ride the pile without looking joined to it.
        internal static float HoleRadius=>PileRadius+PileGap;
        internal static List<Vector2> Hole(Vector2 q){
            var ring=new List<Vector2>(16);
            for(int i=0;i<16;i++){
                double a=i*Math.PI*2/16;
                ring.Add(q+new Vector2((float)Math.Cos(a),(float)Math.Sin(a))*HoleRadius);
            }
            return ring;
        }
        internal static float FitPile(float v)=>Fit(v,PileTall,.5f,4,.1f);
        // Tall piles through the deck beside its outer corners, and between them where the corners are far apart.
        internal static List<Vector2> Guides(List<Vector2> border,Style style,List<List<Vector2>> others,List<List<Vector2>> zones,List<(Vector2 at,float half)> places=null){
            var made=new List<Vector2>();
            if(!style.guidePiles||border.Count<3)return made;
            int n=border.Count;float turn=Turn(border),along=0;var marks=new List<float>();var whole=0f;
            for(int i=0;i<n;i++)whole+=(border[(i+1)%n]-border[i]).magnitude;
            bool Put(Vector2 q){
                if(!Join.Covers(border,Around(q,Collar))||zones!=null&&Passage.Meets(Around(q,Collar).ToArray(),zones)||made.Exists(p=>(p-q).magnitude<1.5f))return false;
                made.Add(q);return true;
            }
            for(int i=0;i<n;i++){
                var last=border[(i+n-1)%n];var p=border[i];var next=border[(i+1)%n];
                float before=(p-last).magnitude,after=(next-p).magnitude;
                if(before>1&&after>1){
                    var a=(p-last)/before;var b=(next-p)/after;
                    float bend=(a.x*b.y-a.y*b.x)*turn;
                    // Outer corners between a gentle bend and a sharp tip.
                    if(bend>.7f||bend>.3f&&Vector2.Dot(a,b)<0){
                        var inward=(b-a).normalized;float deep=Deep/Math.Max(.35f,Math.Abs(Vector2.Dot(inward,new Vector2(-b.y,b.x))));
                        if(Open(border,style,others,zones,i,Math.Min(after*.5f,Deep),Collar,out _,out _)&&
                            Open(border,style,others,zones,(i+n-1)%n,Math.Max(before*.5f,before-Deep),Collar,out _,out _)&&Put(p+inward*deep))marks.Add(along);
                    }
                }
                along+=after;
            }
            along=0;
            for(int i=0;i<n;i++){
                float length=(border[(i+1)%n]-border[i]).magnitude;
                // A corner that got no pile, at a joint for example, gets none right beside it.
                float off=Math.Min(2,length*.5f);
                var spots=Gaps(border,i,places);
                if(spots!=null)spots.RemoveAll(s=>s<off||s>length-off);
                else{spots=new List<float>();for(float s=off;s<=length-off+.01f;s+=1)spots.Add(s);}
                foreach(float s in spots){
                    float here=along+s;
                    // On a long side the piles between two corners share it evenly.
                    float prior=float.MaxValue,coming=float.MaxValue;
                    foreach(float m in marks){float back=(here-m+whole)%whole;prior=Math.Min(prior,back);coming=Math.Min(coming,whole-back);}
                    if(marks.Count>0){
                        float gap=prior+coming;int parts=(int)Math.Ceiling(gap/PileApart-.001f);
                        if(parts<2||prior<gap/parts-.5f)continue;
                    }
                    if(Open(border,style,others,zones,i,s,Collar,out var q,out var outward)&&Put(q-outward*Deep))marks.Add(here);
                }
                along+=length;
            }
            return made;
        }
        // Rubber along the outer edges and cleats beside them, unless there are posts to tie the boats to. others: the decks next to this one, zones: floor kept free for passages.
        internal static void Edges(List<Vector2> border,Style style,List<List<Vector2>> others,List<List<Vector2>> zones,Action<Box> fender,Action<Box> cleat){
            float turn=Turn(border);
            bool Outer(Vector2 q)=>others==null||!others.Exists(ring=>Picking.Contains(ring,q));
            void Along(float every,float half,Action<int,Vector2,Vector2,Vector2,float,float> at){
                for(int i=0;i<border.Count;i++){
                    var a=border[i];var span=border[(i+1)%border.Count]-a;float length=span.magnitude;
                    if(length<half*4)continue;
                    var u=span/length;var outward=new Vector2(u.y,-u.x)*turn;
                    int count=Math.Max(1,(int)Math.Floor(length/every));
                    for(int k=0;k<count;k++){
                        float s=length*(k+.5f)/count;var q=a+u*s;
                        if(Outer(q+outward*.2f-u*half)&&Outer(q+outward*.2f+u*half))at(i,q,u,outward,s,length);
                    }
                }
            }
            Along(2.5f,.3f,(i,q,u,outward,s,length)=>fender(new Box{a=q+outward*.06f-u*.3f,b=q+outward*.06f+u*.3f,width=.12f,top=-.04f,depth=Math.Max(.16f,style.thickness+.08f)}));
            if(!style.moorPosts)Along(5,.2f,(i,q,u,outward,s,length)=>{
                if(style.Hit(i,s/length,length)>=0)return;
                var c=q-outward*.26f;
                var horn=new Box{a=c-u*.18f,b=c+u*.18f,width=.05f,top=.15f,depth=.045f};
                if(zones!=null&&Passage.Meets(horn.Area().ToArray(),zones))return;
                cleat(horn);
                foreach(int sign in new[]{-1,1})cleat(new Box{a=c+u*(sign*.07f-.025f),b=c+u*(sign*.07f+.025f),width=.05f,top=.11f,depth=.11f});
            });
        }
        // 1 when the ring goes against the clock and its inside is on the left.
        static float Turn(List<Vector2> ring){
            float twice=0;
            for(int i=1;i<ring.Count-1;i++){var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];twice+=a.x*b.y-a.y*b.x;}
            return Math.Sign(twice);
        }
    }
}

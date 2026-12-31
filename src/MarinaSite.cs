using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace PierBuilder
{
    // Turns the contours of a pier into the scene boats are laid out in. The same for the editor, for building and after loading.
    internal static class MarinaSite
    {
        // Water kept free in front of a ladder.
        const float Before=2;
        // Decks and boats further than this from a pier cannot be in the way of its boats.
        internal const float Near=70;

        // The settings belong to the parts themselves: what the panel changes is changed there.
        internal static void Fill(MarinaScene scene,List<Part> parts,Func<Part,float> level,List<Link> links,List<List<Vector2>> decks,Func<List<Vector2>,float?> water){
            scene.sections.Clear();
            foreach(var part in parts){
                if(part.points==null||part.points.Count<3)continue;
                bool path=part.axis!=null&&part.axis.Count>1&&part.pathWidth>0;
                scene.sections.Add(new MarinaSection{id=part.id,boats=part.boats,level=level(part),
                    axis=path?part.axis:null,width=path?part.pathWidth:0,ring=path?null:part.points,
                    water=part.boats.on?water?.Invoke(part.points):null});
            }
            scene.decks=decks;
            scene.zones=Passage.Zones(links);
            foreach(var ladder in Ways.Of(links)){
                var side=ladder.along*(Ladder.Wide*.5f+Berths.Fender);var far=ladder.outward*Before;
                scene.zones.Add(new List<Vector2>{ladder.center-side,ladder.center+side,ladder.center+side+far,ladder.center-side+far});
            }
        }
        static readonly BoatCatalog None=BoatCatalog.Build(null);
        // The places at one contour, for the posts that stand between them: a middle on the edge and half the way to the next one.
        // Neither the water nor the boats of others matter, so the posts stay where they are when a boat comes or goes.
        internal static List<(Vector2 at,float half)> Places(Plan plan,int index,List<Link> links){
            var made=new List<(Vector2 at,float half)>();var part=plan.parts[index];
            if(!part.boats.on||part.points.Count<3)return made;
            var scene=new MarinaScene();
            Fill(scene,plan.parts,plan.Level,links,null,null);
            var marina=new Marina{zones=scene.zones,decks=new List<List<Vector2>>()};
            foreach(var section in scene.sections)if(section.id==part.id)marina.branches.Add(part.boats.Lay(section,None));
            for(int i=0;i<plan.parts.Count;i++)if(i!=index&&plan.parts[i].points.Count>2)marina.decks.Add(plan.parts[i].points);
            foreach(var berth in Berths.Lay(marina).all)made.Add((berth.edge,berth.half));
            return made;
        }
        internal static float Step(Part part)=>part.boats.on?Berths.Step(part.boats.Lay(new MarinaSection{id=part.id},None)):0;
        // Everything the places depend on besides the settings and the water. While it is the same, the layout stands.
        internal static string Key(MarinaScene scene){
            var text=new StringBuilder();
            void Put(List<Vector2> points){
                if(points!=null)foreach(var q in points)text.Append(q.x.ToString("R",Plain)).Append(',').Append(q.y.ToString("R",Plain)).Append(' ');
                text.Append(';');
            }
            foreach(var s in scene.sections){text.Append(s.id).Append(':').Append(s.width.ToString("R",Plain)).Append(':');Put(s.axis);Put(s.ring);}
            text.Append('|');if(scene.decks!=null)foreach(var d in scene.decks)Put(d);
            text.Append('|');if(scene.zones!=null)foreach(var z in scene.zones)Put(z);
            return text.ToString();
        }
        static readonly System.Globalization.CultureInfo Plain=System.Globalization.CultureInfo.InvariantCulture;
        // The level of the water around a contour: the middle one of what is measured along its edges.
        // Waves and a shore under a part of it do not matter then. Null over dry land.
        internal static float? Water(List<Vector2> ring,Func<Vector2,float?> surface){
            var found=new List<float>();
            for(int i=0;i<ring.Count;i++){
                var a=ring[i];var b=ring[(i+1)%ring.Count];
                int steps=Math.Max(1,Math.Min(64,(int)Math.Ceiling((b-a).magnitude/4)));
                for(int k=0;k<steps;k++)if(surface(a+(b-a)*(k/(float)steps)) is float h&&!float.IsNaN(h)&&!float.IsInfinity(h))found.Add(h);
            }
            if(found.Count==0)return null;
            found.Sort();return found[found.Count/2];
        }
        internal static bool Close(List<Vector2> a,List<Vector2> b,float gap){
            Vector2 la=a[0],ha=a[0],lb=b[0],hb=b[0];
            foreach(var q in a){la=Vector2.Min(la,q);ha=Vector2.Max(ha,q);}
            foreach(var q in b){lb=Vector2.Min(lb,q);hb=Vector2.Max(hb,q);}
            return la.x-gap<=hb.x&&lb.x-gap<=ha.x&&la.y-gap<=hb.y&&lb.y-gap<=ha.y;
        }
        // After loading only lost boats are put back, and no more of them than are missing. The water is measured anew each time,
        // so a place on the edge of too shallow may come or go: that alone must not move a boat of a finished pier.
        internal static List<BoatStep> Missing(BoatPlan plan,int alive,int wanted){
            var made=plan.steps.FindAll(s=>s.act==BoatAct.Create);
            int lack=Math.Max(0,wanted-alive);
            if(made.Count>lack)made.RemoveRange(lack,made.Count-lack);
            return made;
        }
    }
}

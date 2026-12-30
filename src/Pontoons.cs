using System.Collections.Generic;
using UnityEngine;
using Unity.Entities;
using Game.Tools;

namespace PierBuilder
{
    // Pontoons in the game: where the water is while one is drawn, and what follows when the water moves under a built one.
    public partial class PierTool
    {
        // The contour or the walkway being drawn, or the next one, is a pontoon. The water it lies on is that of its first point.
        bool drawFloat;
        float openWater;
        // Nothing ready is being changed: a new contour or walkway is drawn or waited for.
        bool Starting=>shapes.Count==0||pathMode||adding||Count>0||pathAxis.Count>0;
        internal bool Floating=>Starting?drawFloat:shapes[Mathf.Clamp(activeContour,0,shapes.Count-1)].floats;
        // The kind lasts for one contour. For the very first one it stays until it is drawn.
        void DropKind(){if(shapes.Count>0)drawFloat=false;}
        const string FloatHint="Новый понтон: ставьте точки на воде, ЛКМ по первой точке замыкает. «Дорожка» рисует понтон полосой. Esc — отмена";
        const string NoWater="Понтон ставится на воду";

        // Where the cursor meets a pontoon that would lie on the water there. The ray of the game goes through the water
        // down to the bed, and that place is near enough to learn the level from.
        bool WaterUnder(Ray ray,out Vector2 point){
            point=default;
            float? level=null;
            if(GetRaycastResult(out ControlPoint bed)){
                level=Surface(new Vector2(bed.m_Position.x,bed.m_Position.z));
                // The cursor is on dry land: whatever water lies behind it does not count.
                if(level==null)return false;
            }
            for(int i=0;i<4;i++){
                float height=level.HasValue?level.Value+style.overWater:draft.height;
                if(!new Plane(Vector3.up,-height).Raycast(ray,out float far))return false;
                point=ray.GetPoint(far).xz();
                if(!(Surface(point) is float now))return false;
                bool settled=level.HasValue&&Mathf.Abs(now-level.Value)<.02f;
                level=now;
                if(settled)break;
            }
            openWater=level.Value;
            if(shapes.Count==0&&!Editing)draft.height=openWater+style.overWater;
            return true;
        }
        // A new pontoon has its boats from the start, unless it is an old one closed again.
        Part Launch(Part part){
            part.floats=drawFloat;part.water=openWater;
            if(part.floats&&reopened==null){
                part.boats.on=true;
                part.boats.Pick(boatCatalog.Current);
            }
            Again(part);Moor(part);
            return part;
        }
        void Moor(Part part){
            if(!part.floats)return;
            part.water=Afloat.Settle(part.water,MarinaSite.Water(part.points,Surface),Afloat.Calm);
            part.note=Afloat.Refuse(part.points,Depth);
        }
        void Moor(){foreach(var part in shapes)Moor(part);}
        // A pontoon the water has left may stay as it was built, but a new or a changed one has to lie on the water.
        string Stranded(){
            for(int i=0;i<shapes.Count;i++){
                var part=shapes[i];
                if(!part.floats||part.note==null)continue;
                var old=editing?.Plan.parts.Find(p=>p.id==part.id&&p.floats);
                bool same=old!=null&&old.points.Count==part.points.Count;
                for(int k=0;same&&k<part.points.Count;k++)same=old.points[k]==part.points[k];
                if(same)continue;
                return "Понтон "+(i+1)+". "+part.note;
            }
            return null;
        }

        // Once a second one built pier with a pontoon is looked at. The deck, the stairs, the rails, the areas and the boats
        // follow the water only when it has moved well away and is still away at the next look.
        readonly Watch tides=new Watch();
        float nextTide;int tideTurn;
        internal void KeepAfloat(){
            if(!Ready||restore||recheck.Active||UnityEngine.Time.unscaledTime<nextTide)return;
            nextTide=UnityEngine.Time.unscaledTime+1f;
            var items=new List<Pier>(store.Items);
            items.RemoveAll(p=>p==editing||!p.Plan.parts.Exists(part=>part.floats));
            if(items.Count==0||!Sea()||!Init())return;
            var item=items[tideTurn++%items.Count];
            var levels=item.Plan.parts.ConvertAll(part=>part.floats?Afloat.Settle(part.water,MarinaSite.Water(part.points,Surface),Afloat.Tide):part.water);
            bool moved=false;
            for(int i=0;i<levels.Count;i++)moved|=item.Plan.parts[i].floats&&levels[i]!=item.Plan.parts[i].water;
            if(!moved){tides.Forget(item.Id);return;}
            if(!tides.Change(item.Id,"moved"))return;
            for(int i=0;i<levels.Count;i++)item.Plan.parts[i].water=levels[i];
            if(surfaces.TryGetValue(item.Id,out var area)&&EntityManager.Exists(area)&&EntityManager.HasComponent<PierRecord>(area)){
                EntityManager.SetComponentData(area,SavedDeck.Capture(item.Plan,item.Style));
                WriteBlob(area,SavedDeck.Json(item.Plan,item.Style));
            }
            var links=Links(item.Plan,true,out var aims);
            Renew(item,links,aims,true);
        }

        Game.Simulation.SimulationSystem clock;
        float rocked;
        // Every frame. The time stands still together with the game.
        internal void RockPontoons(){
            if(clock==null)clock=World.GetOrCreateSystemManaged<Game.Simulation.SimulationSystem>();
            if(clock.selectedSpeed<=0)return;
            rocked=(rocked+UnityEngine.Time.deltaTime)%100000;
            foreach(var item in store.Items)if(item!=editing)store.View(item).Rock(rocked);
        }
    }
}

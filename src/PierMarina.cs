using System;
using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game.Common;
using Game.Prefabs;
using Game.Simulation;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Hidden=Game.Tools.Hidden;

namespace PierBuilder
{
    // Marks a boat the mod has put at a pier. It is saved with the boat, so after loading every boat is found at its place again.
    public struct PierBoat : IComponentData, ISerializable
    {
        // The root area of the pier.
        public Entity pier;
        public FixedString64Bytes branch,berth;
        public FixedString512Bytes model;
        public void Serialize<T>(T w) where T:IWriter {w.Write(pier);w.Write(branch.ToString());w.Write(berth.ToString());w.Write(model.ToString());}
        public void Deserialize<T>(T r) where T:IReader {
            r.Read(out pier);r.Read(out string a);r.Read(out string b);r.Read(out string c);
            branch=Text64(a);berth=Text64(b);model=Text512(c);
        }
        internal static FixedString64Bytes Text64(string s){var t=new FixedString64Bytes();t.CopyFromTruncated(s??"");return t;}
        internal static FixedString512Bytes Text512(string s){var t=new FixedString512Bytes();t.CopyFromTruncated(s??"");return t;}
    }

    public partial class PierTool
    {
        const string Me="pier";
        PierBoatCatalog boatCatalog;
        EntityQuery boats,boatCopies;
        void InitBoats(){
            boatCatalog=World.GetOrCreateSystemManaged<PierBoatCatalog>();
            boats=GetEntityQuery(ComponentType.ReadOnly<PierBoat>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
            boatCopies=GetEntityQuery(ComponentType.ReadOnly<Game.Tools.Temp>(),ComponentType.ReadWrite<Game.Rendering.InterpolatedTransform>(),ComponentType.Exclude<Deleted>());
        }

        // The water is read once a frame, however many places ask for it.
        WaterSurfaceData<SurfaceWater> seaData;
        TerrainHeightData landData;
        int seaFrame=-1;
        bool seaKnown;
        bool Sea(){
            if(seaFrame==UnityEngine.Time.frameCount)return seaKnown;
            seaFrame=UnityEngine.Time.frameCount;
            if(waters==null)waters=World.GetOrCreateSystemManaged<WaterSystem>();
            seaData=waters.GetSurfaceData(out var wait);wait.Complete();
            landData=terrain.GetHeightData(true);
            return seaKnown=waters.Loaded&&seaData.isCreated&&seaData.hasDepths;
        }
        float? Depth(Vector2 q)=>Sea()?WaterUtils.SampleDepth(ref seaData,new float3(q.x,0,q.y)):(float?)null;
        // Null over land.
        float? Surface(Vector2 q){
            if(!Sea())return null;
            float height=WaterUtils.SampleHeight(ref seaData,ref landData,new float3(q.x,0,q.y),out float depth);
            return depth>.2f?height:(float?)null;
        }

        // Other piers and the boats at them.
        List<List<Vector2>> Neighbours(List<Part> parts,Entity own,Pier except){
            var near=new List<List<Vector2>>();
            var mine=parts.FindAll(p=>p.points!=null&&p.points.Count>2);
            void Add(List<Vector2> outline){if(outline.Count>2&&mine.Exists(p=>MarinaSite.Close(p.points,outline,MarinaSite.Near)))near.Add(outline);}
            foreach(var pier in store.Items)if(pier!=except)foreach(var part in pier.Plan.parts)Add(part.points);
            if(boats.IsEmptyIgnoreFilter)return near;
            using(var all=boats.ToEntityArray(Allocator.Temp))foreach(var e in all){
                if(EntityManager.GetComponentData<PierBoat>(e).pier==own)continue;
                var prefab=EntityManager.GetComponentData<PrefabRef>(e).m_Prefab;
                if(!EntityManager.Exists(prefab)||!EntityManager.HasComponent<ObjectGeometryData>(prefab))continue;
                var at=EntityManager.GetComponentData<Game.Objects.Transform>(e);
                var q=Game.Objects.ObjectUtils.CalculateBaseCorners(at.m_Position,at.m_Rotation,EntityManager.GetComponentData<ObjectGeometryData>(prefab).m_Bounds);
                Add(new List<Vector2>{new Vector2(q.a.x,q.a.z),new Vector2(q.b.x,q.b.z),new Vector2(q.c.x,q.c.z),new Vector2(q.d.x,q.d.z)});
            }
            return near;
        }
        void FillScene(MarinaScene scene,List<Part> parts,Func<Part,float> level,List<Link> links,Entity own,Pier except){
            scene.depth=Depth;scene.depthReady=Sea();
            // Piers without boats are not worth a look round.
            var others=parts.Exists(p=>p.boats.on)?Neighbours(parts,own,except):null;
            MarinaSite.Fill(scene,parts,level,links,others,ring=>MarinaSite.Water(ring,Surface));
        }

        // The marina of the pier in the editor. Its settings are those of the contours themselves.
        MarinaScene marinaScene;
        string marinaKey;
        void SyncMarina(List<Link> links){
            // A point on its way: the places are laid out when it is let go, like the rails.
            if(Dragging)return;
            if(shapes.Count==0){DropMarina();return;}
            if(marina==null){marinaScene=new MarinaScene();marinaKey=null;marina=new MarinaPanel(marinaScene,()=>boatCatalog.Current,boatCatalog.Icon);}
            bool measured=marinaScene.depthReady;
            FillScene(marinaScene,shapes,draft.Level,links,editing!=null&&surfaces.TryGetValue(editing.Id,out var area)?area:Entity.Null,editing);
            string key=MarinaSite.Key(marinaScene);
            if(key!=marinaKey||measured!=marinaScene.depthReady){marinaKey=key;marina.Touch();}
        }
        void DropMarina(){marina=null;marinaScene=null;marinaKey=null;}
        // Tells the panel which contour is chosen, before it is asked or told anything.
        MarinaPanel MarinaNow(){
            marina?.Follow(activeContour>=0&&activeContour<shapes.Count?shapes[activeContour].id:"");
            return marina;
        }

        List<Entity> BoatsOf(Entity area){
            var own=new List<Entity>();
            if(area==Entity.Null||boats.IsEmptyIgnoreFilter)return own;
            using(var all=boats.ToEntityArray(Allocator.Temp))foreach(var e in all)if(EntityManager.GetComponentData<PierBoat>(e).pier==area)own.Add(e);
            return own;
        }
        void ClearBoats(Entity area){foreach(var e in BoatsOf(area))EntityManager.AddComponent<Deleted>(e);}
        // The pier has been built anew: its boats stay and belong to the new one.
        void HandBoats(Entity from,Entity to){
            foreach(var e in BoatsOf(from)){var mark=EntityManager.GetComponentData<PierBoat>(e);mark.pier=to;EntityManager.SetComponentData(e,mark);}
        }
        void ShowBoat(Entity e,bool visible){
            if(visible!=EntityManager.HasComponent<Hidden>(e))return;
            if(visible)EntityManager.RemoveComponent<Hidden>(e);else EntityManager.AddComponent<Hidden>(e);
            EntityManager.AddComponent<Updated>(e);
        }
        void ShowBoats(Entity area){seenLayout=null;foreach(var e in BoatsOf(area))ShowBoat(e,true);}
        // While a pier is edited only the boats of the chosen contour are hidden, and those that Apply would move or take away.
        // Looked at again when another contour is chosen or the places have been laid out anew.
        Berths seenLayout;
        string seenChosen;
        void SeeBoats(){
            if(editing==null||boats.IsEmptyIgnoreFilter||!surfaces.TryGetValue(editing.Id,out var area))return;
            if(shapes.Count==0){foreach(var e in BoatsOf(area))ShowBoat(e,false);seenLayout=null;return;}
            var panel=MarinaNow();if(panel==null)return;
            string chosen=activeContour>=0&&activeContour<shapes.Count?shapes[activeContour].id:"";
            var layout=panel.Layout;
            if(layout==seenLayout&&chosen==seenChosen)return;
            seenLayout=layout;seenChosen=chosen;
            var there=BoatsOf(area);
            var seen=BoatPlan.Make(BoatIntent.Apply,Me,there.ConvertAll(Held),marinaScene,layout).Seen(chosen);
            foreach(var e in there)ShowBoat(e,seen.Contains(unchecked((long)SiteSnap.Id(e))));
        }

        // Brings the boats of a built pier in line with its settings. The pier itself stands whatever comes of it.
        void PlaceBoats(Pier item,bool onlyLost){
            if(item==null||!surfaces.TryGetValue(item.Id,out var area)||!EntityManager.Exists(area))return;
            try{
                var there=BoatsOf(area);
                if(there.Count==0&&!item.Plan.parts.Exists(p=>p.boats.on))return;
                var scene=new MarinaScene();
                FillScene(scene,item.Plan.parts,item.Plan.Level,Built(item),area,item);
                var layout=new MarinaPanel(scene,()=>boatCatalog.Current).Layout;
                var plan=BoatPlan.Make(BoatIntent.Apply,Me,there.ConvertAll(Held),scene,layout);
                int made=0,moved=0,gone=0;
                foreach(var step in onlyLost?MarinaSite.Missing(plan,there.Count,layout.Visible):plan.steps){
                    var e=SiteSnap.Of(unchecked((ulong)step.id));
                    if(step.act==BoatAct.Remove){EntityManager.AddComponent<Deleted>(e);gone++;}
                    else if(step.act==BoatAct.Move){Seat(e,step);EntityManager.AddComponent<Updated>(e);moved++;}
                    else if(step.act==BoatAct.Create||step.act==BoatAct.Replace){
                        if(!Launch(area,step))continue;
                        made++;
                        if(step.act==BoatAct.Replace){EntityManager.AddComponent<Deleted>(e);gone++;}
                    }
                }
                if(made+moved+gone>0)PierLog.Info($"boats of pier {item.Id}: {made} put, {moved} moved, {gone} removed, {plan.waiting.Count} waiting, {layout.Filled} of {layout.Capacity} places filled");
            }catch(Exception error){PierLog.Error(error);}
        }
        HeldBoat Held(Entity e){
            var mark=EntityManager.GetComponentData<PierBoat>(e);var at=EntityManager.GetComponentData<Game.Objects.Transform>(e);
            var forward=math.normalizesafe(math.forward(at.m_Rotation).xz,new float2(0,1));
            return new HeldBoat{id=unchecked((long)SiteSnap.Id(e)),owner=Me,branch=mark.branch.ToString(),berth=mark.berth.ToString(),model=mark.model.ToString(),alive=true,
                origin=new Vector2(at.m_Position.x,at.m_Position.z),forward=new Vector2(forward.x,forward.y),height=at.m_Position.y};
        }
        void Seat(Entity e,BoatStep step){
            var at=new float3(step.origin.x,step.height,step.origin.y);
            EntityManager.SetComponentData(e,new Game.Objects.Transform{m_Position=at,m_Rotation=quaternion.LookRotationSafe(new float3(step.forward.x,0,step.forward.y),math.up())});
            // Counted from the bed, as the game does it for everything afloat.
            var up=new Game.Objects.Elevation{m_Elevation=math.max(0,step.height-Ground(at)),m_Flags=0};
            if(EntityManager.HasComponent<Game.Objects.Elevation>(e))EntityManager.SetComponentData(e,up);else EntityManager.AddComponentData(e,up);
        }
        bool Launch(Entity area,BoatStep step){
            if(!boatCatalog.TryReady(step.model,out var prefab))return false;
            Entity e=Entity.Null;
            try{
                e=EntityManager.CreateEntity(EntityManager.GetComponentData<ObjectData>(prefab).m_Archetype);
                EntityManager.SetComponentData(e,new PrefabRef{m_Prefab=prefab});
                Seat(e,step);
                NativeBoatStill(e);
                if(EntityManager.HasComponent<PseudoRandomSeed>(e))EntityManager.SetComponentData(e,new PseudoRandomSeed((ushort)(e.Index%65534+1)));
                EntityManager.AddComponentData(e,new PierBoat{pier=area,branch=PierBoat.Text64(step.branch),berth=PierBoat.Text64(step.berth),model=PierBoat.Text512(step.model.key)});
                EntityManager.AddComponent<Applied>(e);
                return true;
            }catch{
                if(EntityManager.Exists(e))EntityManager.DestroyEntity(e);
                throw;
            }
        }

        // Piers whose boats have to be looked at: after loading for lost ones only, after new stairs for all of them.
        readonly Dictionary<int,bool> boatsDue=new Dictionary<int,bool>();
        float nextBoats;
        void AskBoats(int id,bool onlyLost){if(!boatsDue.TryGetValue(id,out bool lost)||lost)boatsDue[id]=onlyLost;}
        internal void KeepBoats(){
            if(!Ready||restore||recheck.Active||UnityEngine.Time.unscaledTime<nextBoats)return;
            nextBoats=UnityEngine.Time.unscaledTime+1f;
            // A boat whose pier is gone goes too.
            if(!boats.IsEmptyIgnoreFilter)using(var all=boats.ToEntityArray(Allocator.Temp))foreach(var e in all){
                var pier=EntityManager.GetComponentData<PierBoat>(e).pier;
                if(!EntityManager.Exists(pier)||EntityManager.HasComponent<Deleted>(pier))EntityManager.AddComponent<Deleted>(e);
            }
            if(boatsDue.Count==0||!Sea())return;
            foreach(var item in new List<Pier>(store.Items)){
                if(item==editing||!boatsDue.TryGetValue(item.Id,out bool onlyLost))continue;
                boatsDue.Remove(item.Id);PlaceBoats(item,onlyLost);return;
            }
            // Only the pier being edited is left, or none.
            if(editing==null)boatsDue.Clear();
        }
    }
}

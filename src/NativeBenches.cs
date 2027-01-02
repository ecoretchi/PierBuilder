using System;
using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game.Common;
using Game.Prefabs;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Hidden=Game.Tools.Hidden;

namespace PierBuilder
{
    public struct PierBenchLink : IBufferElementData, ISerializable
    {
        public Entity bench;
        public int slot;
        public void Serialize<T>(T w) where T:IWriter {w.Write(bench);w.Write(slot);}
        public void Deserialize<T>(T r) where T:IReader {r.Read(out bench);r.Read(out slot);}
    }

    public partial class PierTool
    {
        List<PierBenchLink> Links(Entity area){
            var result=new List<PierBenchLink>();
            if(EntityManager.Exists(area)&&EntityManager.HasBuffer<PierBenchLink>(area)){
                var links=EntityManager.GetBuffer<PierBenchLink>(area,true);
                for(int i=0;i<links.Length;i++)result.Add(links[i]);
            }
            return result;
        }
        void ClearBenches(Entity area,bool rollback=false){
            foreach(var link in Links(area)){
                if(!EntityManager.Exists(link.bench)||EntityManager.HasComponent<Deleted>(link.bench))continue;
                if(rollback)EntityManager.DestroyEntity(link.bench);
                else EntityManager.AddComponent<Deleted>(link.bench);
            }
        }
        void ShowBenches(int id,bool visible){
            if(!surfaces.TryGetValue(id,out var area))return;
            foreach(var link in Links(area)){
                var e=link.bench;
                if(!EntityManager.Exists(e)||EntityManager.HasComponent<Deleted>(e))continue;
                if(visible==EntityManager.HasComponent<Hidden>(e)){
                    if(visible)EntityManager.RemoveComponent<Hidden>(e);
                    else EntityManager.AddComponent<Hidden>(e);
                    EntityManager.AddComponent<Updated>(e);
                }
            }
            // While the pier is edited SeeBoats hides only some of the boats.
            ShowRails(id,visible);if(visible)ShowBoats(area);
        }
        static string Model(int model){
            for(int i=0;i<3;i++){
                if(model==Structure.Chair<<i)return "DeckChair0"+(i+1);
                if(model==Structure.Shade<<i)return "Parasol0"+(i+1);
            }
            return model==1?"GardenBench03":model==4?"GardenBench04":"GardenBench01";
        }
        // Snapshot before structural changes. A saved link is keyed by the
        // deterministic bench index, independent of stool and railing geometry.
        Func<int,Vector2,Vector2,bool> BenchFactory(Entity area,Structure view){
            var saved=Links(area);
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            var cache=new Dictionary<int,Entity>();
            int next=0;
            return (model,center,inward)=>{
                int slot=next++;
                foreach(var link in saved)
                    if(link.slot==slot&&EntityManager.Exists(link.bench)&&!EntityManager.HasComponent<Deleted>(link.bench))return true;
                var name=Model(model);
                Entity item=Entity.Null;
                try{
                    if(!cache.TryGetValue(model,out var prefab)){
                        if(!catalog.TryGetPrefab(new PrefabID(nameof(StaticObjectPrefab),name),out var asset)
                            ||!catalog.TryGetEntity(asset,out prefab)||!EntityManager.HasComponent<ObjectData>(prefab)){
                            Debug.LogWarning("PierBuilder: missing "+name);cache[model]=Entity.Null;return false;
                        }
                        cache[model]=prefab;
                    }
                    if(prefab==Entity.Null)return false;
                    var archetype=EntityManager.GetComponentData<ObjectData>(prefab).m_Archetype;
                    if(!archetype.Valid)return false;
                    float height=view.Level;
                    var position=new float3(center.x,height,center.y);
                    var rotation=quaternion.LookRotationSafe(new float3(inward.x,0,inward.y),math.up());
                    var heights=terrain.GetHeightData(true);
                    float ground=Game.Simulation.TerrainUtils.SampleHeight(ref heights,position);
                    item=EntityManager.CreateEntity(archetype);
                    EntityManager.SetComponentData(item,new PrefabRef{m_Prefab=prefab});
                    EntityManager.SetComponentData(item,new Game.Objects.Transform{m_Position=position,m_Rotation=rotation});
                    if(!EntityManager.HasComponent<Game.Objects.Elevation>(item))EntityManager.AddComponent<Game.Objects.Elevation>(item);
                    EntityManager.SetComponentData(item,new Game.Objects.Elevation{m_Elevation=height-ground,m_Flags=0});
                    if(EntityManager.HasComponent<PseudoRandomSeed>(item))
                        EntityManager.SetComponentData(item,new PseudoRandomSeed((ushort)(item.Index%65534+1)));
                    EntityManager.AddComponent<Applied>(item);
                    if(!EntityManager.HasBuffer<PierBenchLink>(area))EntityManager.AddBuffer<PierBenchLink>(area);
                    EntityManager.GetBuffer<PierBenchLink>(area).Add(new PierBenchLink{bench=item,slot=slot});
                    return true;
                }catch(Exception ex){
                    if(EntityManager.Exists(item))EntityManager.DestroyEntity(item);
                    cache[model]=Entity.Null;
                    Debug.LogWarning("PierBuilder: "+name+" fallback: "+ex.Message);
                    return false;
                }
            };
        }
    }
}

using Game;
using Game.Prefabs;
using Unity.Entities;
using Unity.Collections;
using UnityEngine;
using System.Collections.Generic;
namespace PierBuilder
{
    // Register a fixed set before loading saved references. No changes to the source park.
    public partial class ParkCatalog : GameSystemBase
    {
        readonly Entity[] legacy=new Entity[33];
        readonly Dictionary<string,Entity> gates=new Dictionary<string,Entity>();
        PrefabSystem prefabs;
        EntityQuery sources;
        BuildingPrefab seed;
        // Values asked for by the tool or the panel. They are added only in OnUpdate, before PrefabInitializeSystem:
        // a prefab added later in the frame loses Created at its end and never gets an archetype.
        readonly Dictionary<string,ParkQuote> asked=new Dictionary<string,ParkQuote>();
        int registered=-1;
        bool failed;
        protected override void OnCreate(){
            base.OnCreate();
            prefabs=World.GetOrCreateSystemManaged<PrefabSystem>();
            sources=GetEntityQuery(ComponentType.ReadOnly<BuildingData>(),ComponentType.ReadOnly<ParkData>(),ComponentType.ReadOnly<PrefabData>());
        }
        // The park for new slider values takes the game a few frames; after a failure it never comes.
        internal bool Coming=>!failed&&registered>=0;
        internal Entity Ready(ParkQuote quote){
            if(quote.attraction<1||registered<0||UnityEngine.Time.frameCount-registered<4)return Entity.Null;
            if(!gates.TryGetValue(quote.GateId,out var e)||!Alive(e)){
                if(!gates.ContainsKey(quote.GateId))asked[quote.GateId]=quote;
                return Entity.Null;
            }
            return e;
        }
        internal Entity Ready(int tier){
            if(tier<1||tier>32||registered<0||UnityEngine.Time.frameCount-registered<4)return Entity.Null;
            return Alive(legacy[tier])?legacy[tier]:Entity.Null;
        }
        bool Alive(Entity e)=>e!=Entity.Null&&EntityManager.Exists(e)&&EntityManager.HasComponent<ObjectData>(e)&&
            EntityManager.GetComponentData<ObjectData>(e).m_Archetype.Valid;
        protected override void OnUpdate(){
            if(asked.Count!=0&&Coming){
                foreach(var quote in asked.Values)Register(quote);
                asked.Clear();
            }
            if(failed||registered>=0||sources.IsEmptyIgnoreFilter)return;
            try{
                seed=null;
                using(var assets=sources.ToEntityArray(Allocator.Temp)){
                    foreach(var entity in assets){
                        if(!prefabs.TryGetPrefab<BuildingPrefab>(entity,out var b)||!b)continue;
                        if(b.name=="PocketPark01"||b.name=="PocketPark02"){seed=b;break;}
                    }
                }
                if(!seed)return;
                for(int i=1;i<=32;i++){
                    string id="PierBuilder_ParkEntrance_v1_"+i;
                    if(prefabs.TryGetPrefab(new PrefabID(nameof(BuildingPrefab),id),out var old)&&old){
                        legacy[i]=prefabs.GetEntity(old);continue;
                    }
                    legacy[i]=Add(id,i*10,i*10+10,250+100*i,50*i,(i*25)/100f,i*120);
                }
                registered=UnityEngine.Time.frameCount;
            }catch(System.Exception error){failed=true;Debug.LogException(error);}
        }
        void Register(ParkQuote quote){
            if(!seed||quote.attraction<1||gates.ContainsKey(quote.GateId))return;
            try{gates[quote.GateId]=Add(quote.GateId,quote.attraction,quote.leisure,quote.coverage,quote.capacity,quote.wellbeing,quote.upkeep);}
            catch(System.Exception error){failed=true;Debug.LogException(error);}
        }
        Entity Add(string id,int attraction,int leisure,int coverage,int capacity,float magnitude,int upkeep){
            if(prefabs.TryGetPrefab(new PrefabID(nameof(BuildingPrefab),id),out var old)&&old)return prefabs.GetEntity(old);
            var gate=(BuildingPrefab)seed.Clone(id);
            gate.m_LotWidth=gate.m_LotDepth=1;
            gate.Remove<UIObject>();gate.Remove<Unlockable>();gate.Remove<ObsoleteIdentifiers>();
            gate.Remove<ObjectSubNets>();gate.Remove<ObjectSubAreas>();gate.Remove<ObjectSubObjects>();
            gate.Remove<ObjectSubLanes>();gate.Remove<DefaultPolicies>();gate.Remove<EffectSource>();
            gate.AddOrGetComponent<Attraction>().m_Attractiveness=attraction;
            var activity=gate.AddOrGetComponent<LeisureProvider>();
            activity.m_LeisureType=Game.Agents.LeisureType.CityPark;
            activity.m_Efficiency=leisure;
            var service=gate.AddOrGetComponent<ServiceCoverage>();
            service.m_Capacity=capacity;service.m_Range=coverage;service.m_Magnitude=magnitude;
            var costs=gate.AddOrGetComponent<ServiceConsumption>();
            costs.m_Upkeep=upkeep;
            costs.m_WaterConsumption=0;costs.m_ElectricityConsumption=0;costs.m_GarbageAccumulation=0;costs.m_TelecomNeed=0;
            // Zero hazard stops random fires, fire from neighbours and lightning. Without this component the game takes 100.
            gate.AddOrGetComponent<DestructibleObject>().m_FireHazard=0;
            var place=gate.AddOrGetComponent<PlaceableObject>();
            place.m_ConstructionCost=0;place.m_XPReward=0;
            var park=gate.AddOrGetComponent<Park>();
            park.m_AllowHomeless=false;
            var ground=gate.AddOrGetComponent<BuildingTerraformOverride>();
            ground.m_DontLower=ground.m_DontRaise=true;
            if(!prefabs.AddPrefab(gate))throw new System.InvalidOperationException(id);
            return prefabs.GetEntity(gate);
        }
    }
}

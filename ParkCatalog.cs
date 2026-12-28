using Game;
using Game.Prefabs;
using Unity.Entities;
using Unity.Collections;
using UnityEngine;
namespace PierBuilder
{
    // Register a fixed set before loading saved references. No changes to the source park.
    public partial class ParkCatalog : GameSystemBase
    {
        readonly Entity[] types=new Entity[5];
        PrefabSystem prefabs;
        EntityQuery sources;
        int registered=-1;
        bool failed;
        protected override void OnCreate(){
            base.OnCreate();
            prefabs=World.GetOrCreateSystemManaged<PrefabSystem>();
            sources=GetEntityQuery(ComponentType.ReadOnly<BuildingData>(),ComponentType.ReadOnly<ParkData>(),ComponentType.ReadOnly<PrefabData>());
        }
        internal Entity Ready(int tier){
            if(tier<1||tier>4||registered<0||UnityEngine.Time.frameCount-registered<4)return Entity.Null;
            var e=types[tier];
            if(!EntityManager.Exists(e)||!EntityManager.HasComponent<ObjectData>(e)||
                !EntityManager.GetComponentData<ObjectData>(e).m_Archetype.Valid)return Entity.Null;
            return e;
        }
        protected override void OnUpdate(){
            if(failed||registered>=0||sources.IsEmptyIgnoreFilter)return;
            try{
                BuildingPrefab seed=null;
                using(var assets=sources.ToEntityArray(Allocator.Temp)){
                    foreach(var entity in assets){
                        if(!prefabs.TryGetPrefab<BuildingPrefab>(entity,out var b)||!b)continue;
                        if(b.name=="PocketPark01"||b.name=="PocketPark02"){seed=b;break;}
                    }
                }
                if(!seed)return;
                for(int i=1;i<=4;i++){
                    string id="PierBuilder_ParkEntrance_v1_"+i;
                    if(prefabs.TryGetPrefab(new PrefabID(nameof(BuildingPrefab),id),out var old)&&old){
                        types[i]=prefabs.GetEntity(old);continue;
                    }
                    var quote=new ParkQuote(i,0);
                    var gate=(BuildingPrefab)seed.Clone(id);
                    gate.m_LotWidth=gate.m_LotDepth=1;
                    gate.Remove<UIObject>();gate.Remove<Unlockable>();gate.Remove<ObsoleteIdentifiers>();
                    gate.Remove<ObjectSubNets>();gate.Remove<ObjectSubAreas>();gate.Remove<ObjectSubObjects>();
                    gate.Remove<ObjectSubLanes>();gate.Remove<DefaultPolicies>();gate.Remove<EffectSource>();
                    gate.AddOrGetComponent<Attraction>().m_Attractiveness=quote.attraction;
                    var activity=gate.AddOrGetComponent<LeisureProvider>();
                    activity.m_LeisureType=Game.Agents.LeisureType.CityPark;
                    activity.m_Efficiency=quote.leisure;
                    var service=gate.AddOrGetComponent<ServiceCoverage>();
                    service.m_Capacity=50*i;service.m_Range=250+100*i;service.m_Magnitude=.25f*i;
                    var costs=gate.AddOrGetComponent<ServiceConsumption>();
                    costs.m_Upkeep=quote.upkeep;
                    costs.m_WaterConsumption=0;costs.m_ElectricityConsumption=0;costs.m_GarbageAccumulation=0;costs.m_TelecomNeed=0;
                    var place=gate.AddOrGetComponent<PlaceableObject>();
                    place.m_ConstructionCost=0;place.m_XPReward=0;
                    var park=gate.AddOrGetComponent<Park>();
                    park.m_AllowHomeless=false;
                    var ground=gate.AddOrGetComponent<BuildingTerraformOverride>();
                    ground.m_DontLower=ground.m_DontRaise=true;
                    if(!prefabs.AddPrefab(gate))throw new System.InvalidOperationException(id);
                    types[i]=prefabs.GetEntity(gate);
                }
                registered=UnityEngine.Time.frameCount;
            }catch(System.Exception error){failed=true;Debug.LogException(error);}
        }
    }
}

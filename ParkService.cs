using Colossal.Serialization.Entities;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Game.Common;
using Game.City;
using Game.Prefabs;
using Game.Simulation;
using Game.Zones;
using Transform=Game.Objects.Transform;
namespace PierBuilder
{
    public struct ParkLink : IComponentData, ISerializable
    {
        public Entity gate;
        public void Serialize<T>(T w) where T:IWriter=>w.Write(gate);
        public void Deserialize<T>(T r) where T:IReader=>r.Read(out gate);
    }
    public partial class PierTool
    {
        ParkCatalog parks;
        CitySystem citySystem;
        Entity GateOf(int id){
            if(!surfaces.TryGetValue(id,out var area)||!EntityManager.HasComponent<ParkLink>(area))return Entity.Null;
            Entity b=EntityManager.GetComponentData<ParkLink>(area).gate;
            return EntityManager.Exists(b)&&!EntityManager.HasComponent<Deleted>(b)?b:Entity.Null;
        }
        int Paid()=>editing!=null && editing.Style.park?ParkQuote.Calculate(editing.Plan.points,editing.Style).price:0;
        bool FreePlay()=>citySystem!=null&&EntityManager.HasComponent<PlayerMoney>(citySystem.City)&&
            EntityManager.GetComponentData<PlayerMoney>(citySystem.City).m_Unlimited;
        string ServiceStatus(){
            if(selected==null||!selected.Style.park)return "";
            var gate=GateOf(selected.Id);
            if(gate==Entity.Null||!EntityManager.HasComponent<Game.Buildings.Building>(gate))return "Вход парка не найден";
            var building=EntityManager.GetComponentData<Game.Buildings.Building>(gate);
            return building.m_RoadEdge==Entity.Null?"Нет связи с дорогой":"Вход подключён к дороге";
        }
        string FindGate(Plan plan,out Transform location){
            location=default;
            style.Ensure(plan.points.Count);
            if(!style.openEntry)return "Укажите вход на краю пирса";
            var ring=style.Border(plan.points);
            var heights=terrain.GetHeightData(true);
            var old=editing==null?Entity.Null:GateOf(editing.Id);
            bool kept=false;
            foreach(var gate in style.entries){
                if(gate.edge<0||gate.edge>=ring.Count)return "Укажите вход на краю пирса";
                var start=ring[gate.edge];
                var edge=ring[(gate.edge+1)%ring.Count]-start;
                var entrance=start+edge.normalized*style.Center(edge.magnitude,gate.t);
                var target=new float3(entrance.x,plan.height,entrance.y);
                Transform spot;
                if(!kept&&old!=Entity.Null&&EntityManager.HasComponent<Transform>(old)&&math.distance(EntityManager.GetComponentData<Transform>(old).m_Position,target)<12f){
                    spot=EntityManager.GetComponentData<Transform>(old);kept=true;location=spot;
                }else if(!site.Frontage(target,out spot)){
                    return "Нет свободной клетки у дороги в 12 м от входа";
                }else if(!kept){location=spot;kept=true;}
                spot.m_Position.y=TerrainUtils.SampleHeight(ref heights,spot.m_Position);
                if(math.abs(spot.m_Position.y-plan.height)>2)return "Перепад высоты у входа больше 2 м";
            }
            if(!kept)return "Укажите вход на краю пирса";
            location.m_Position.y=TerrainUtils.SampleHeight(ref heights,location.m_Position);
            return null;
        }
        float nextGateCheck;
        string warning;
        string GateWarning(){
            if(!Active||selected!=null||!style.park||Count<3){nextGateCheck=0;return "";}
            if(UnityEngine.Time.unscaledTime>=nextGateCheck){
                warning=FindGate(draft,out _)??"";
                nextGateCheck=UnityEngine.Time.unscaledTime+.5f;
            }
            return warning;
        }
        bool CreatePark(Plan plan,Entity area){
            if(!style.park)return true;
            var quote=ParkQuote.Calculate(plan.points,style);
            Entity prefab=parks.Ready(quote.tier);
            if(prefab==Entity.Null||area==Entity.Null){Status="Парк недоступен. Проверьте загрузку парков.";return false;}
            var city=citySystem.City;
            if(!EntityManager.HasComponent<PlayerMoney>(city)){Status="Бюджет недоступен";return false;}
            var funds=EntityManager.GetComponentData<PlayerMoney>(city);
            int due=math.max(0,quote.price-Paid());
            if(funds.money<due&&!funds.m_Unlimited){Status="Недостаточно денег в бюджете";return false;}
            var issue=FindGate(plan,out var location);
            if(issue!=null){Status=issue;return false;}
            if(EntityManager.HasBuffer<AdditionalBuildingTerraformElement>(prefab))EntityManager.RemoveComponent<AdditionalBuildingTerraformElement>(prefab);
            if(EntityManager.HasComponent<BuildingTerraformData>(prefab)){
                var data=EntityManager.GetComponentData<BuildingTerraformData>(prefab);
                data.m_FlatX0=data.m_FlatX1=data.m_FlatZ0=data.m_FlatZ1=default;
                EntityManager.SetComponentData(prefab,data);
            }
            var entity=EntityManager.CreateEntity(EntityManager.GetComponentData<ObjectData>(prefab).m_Archetype);
            try{
                EntityManager.SetComponentData(entity,new PrefabRef{m_Prefab=prefab});
                EntityManager.SetComponentData(entity,location);
                EntityManager.AddComponent<Game.Tools.Hidden>(entity);
                if(EntityManager.HasComponent<PseudoRandomSeed>(entity))
                    EntityManager.SetComponentData(entity,new PseudoRandomSeed((ushort)(entity.Index%65534+1)));
                if(EntityManager.HasComponent<UpdateFrame>(entity))EntityManager.SetSharedComponent(entity,new UpdateFrame((uint)(entity.Index%16)));
                EntityManager.AddComponentData(area,new ParkLink{gate=entity});
                if(!funds.m_Unlimited&&due>0){funds.Subtract(due);EntityManager.SetComponentData(city,funds);}
                return true;
            }catch{EntityManager.DestroyEntity(entity);throw;}
        }
    }
}


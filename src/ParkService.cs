using Colossal.Serialization.Entities;
using System.Collections.Generic;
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
        int Paid(){
            if(editing==null||!editing.Style.park)return 0;
            editing.Style.Ensure();
            return ParkQuote.Calculate(editing.Plan,editing.Style).price;
        }
        bool FreePlay()=>citySystem!=null&&EntityManager.HasComponent<PlayerMoney>(citySystem.City)&&
            EntityManager.GetComponentData<PlayerMoney>(citySystem.City).m_Unlimited;
        string ServiceStatus(){
            if(selected==null||!selected.Style.park)return "";
            var gate=GateOf(selected.Id);
            if(gate==Entity.Null||!EntityManager.HasComponent<Game.Buildings.Building>(gate))return "Вход парка не найден";
            var building=EntityManager.GetComponentData<Game.Buildings.Building>(gate);
            return building.m_RoadEdge==Entity.Null?"Нет связи с тропинкой":"Вход подключён к тропинке";
        }
        string FindGate(Plan plan,out Transform location){
            location=default;
            plan.Ensure();
            var heights=terrain.GetHeightData(true);
            var old=editing==null?Entity.Null:GateOf(editing.Id);
            bool kept=false,onPath=false;
            bool any=false;
            foreach(var part in plan.parts){
            part.style.Ensure(part.points.Count);
            if(!part.style.openEntry)continue;
            any=true;
            var ring=part.style.Border(part.points);
            foreach(var gate in part.style.entries){
                if(gate.edge<0||gate.edge>=ring.Count)return "Укажите вход на краю пирса";
                var start=ring[gate.edge];
                var edge=ring[(gate.edge+1)%ring.Count]-start;
                var entrance=start+edge.normalized*part.style.Center(edge.magnitude,gate.t);
                var target=new float3(entrance.x,plan.Level(part),entrance.y);
                Transform spot;
                bool linked=false;
                if(!kept&&old!=Entity.Null&&EntityManager.HasComponent<Transform>(old)&&math.distance(EntityManager.GetComponentData<Transform>(old).m_Position,target)<12f){
                    spot=EntityManager.GetComponentData<Transform>(old);kept=true;location=spot;
                    linked=EntityManager.HasComponent<Game.Buildings.Building>(old)&&EntityManager.GetComponentData<Game.Buildings.Building>(old).m_RoadEdge!=Entity.Null;
                    onPath=linked;
                }else if(site.Frontage(target,out spot)){
                    linked=true;
                    if(!onPath){location=spot;kept=true;onPath=true;}
                }else{
                    spot=new Transform{m_Position=target,m_Rotation=quaternion.identity};
                    if(!kept){location=spot;kept=true;}
                }
                if(!linked)continue;
                spot.m_Position.y=TerrainUtils.SampleHeight(ref heights,spot.m_Position);
                if(math.abs(spot.m_Position.y-plan.Level(part))>2)return "Перепад высоты у входа больше 2 м";
            }
            }
            if(!any||!kept)return "Укажите вход на краю пирса";
            if(onPath)location.m_Position.y=TerrainUtils.SampleHeight(ref heights,location.m_Position);
            return null;
        }
        float nextConnect;
        internal void ConnectParks(){
            if(store==null||UnityEngine.Time.unscaledTime<nextConnect)return;
            nextConnect=UnityEngine.Time.unscaledTime+1f;
            foreach(var item in store.Items){
                if(item.Style==null||!item.Style.park||item.Plan==null)continue;
                var gate=GateOf(item.Id);
                if(gate==Entity.Null||!EntityManager.HasComponent<Game.Buildings.Building>(gate))continue;
                if(EntityManager.GetComponentData<Game.Buildings.Building>(gate).m_RoadEdge!=Entity.Null)continue;
                if(!PathSpot(item.Plan,out var spot,out float level))continue;
                var heights=terrain.GetHeightData(true);
                spot.m_Position.y=TerrainUtils.SampleHeight(ref heights,spot.m_Position);
                if(math.abs(spot.m_Position.y-level)>2)continue;
                EntityManager.SetComponentData(gate,spot);
                if(!EntityManager.HasComponent<Updated>(gate))EntityManager.AddComponent<Updated>(gate);
            }
        }
        bool PathSpot(Plan plan,out Transform location,out float level){
            location=default;level=plan.height;
            plan.Ensure();
            foreach(var part in plan.parts){
                part.style.Ensure(part.points.Count);
                if(!part.style.openEntry)continue;
                level=plan.Level(part);
                var ring=part.style.Border(part.points);
                foreach(var gate in part.style.entries){
                    if(gate.edge<0||gate.edge>=ring.Count)continue;
                    var start=ring[gate.edge];
                    var edge=ring[(gate.edge+1)%ring.Count]-start;
                    var entrance=start+edge.normalized*part.style.Center(edge.magnitude,gate.t);
                    if(site.Frontage(new float3(entrance.x,level,entrance.y),out location))return true;
                }
            }
            return false;
        }
        float nextGateCheck;
        string warning;
        string GateWarning(){
            if(!Active||selected!=null||!style.park||(!HasDraft&&Count<3)){nextGateCheck=0;return "";}
            if(UnityEngine.Time.unscaledTime>=nextGateCheck){
                warning=FindGate(LivePlan(true),out _)??"";
                nextGateCheck=UnityEngine.Time.unscaledTime+.5f;
            }
            return warning;
        }
        bool CreatePark(Plan plan,Entity area)=>SpawnPark(plan,area,style,true);
        sealed class PendingPark{public Entity area;public Plan plan;public Style style;public bool built,told;public float since;}
        readonly List<PendingPark> pendingParks=new List<PendingPark>();
        string parkIssue;
        internal void QueuePark(Entity area,Plan plan,Style saved,bool built=false){
            if(saved!=null&&saved.park)pendingParks.Add(new PendingPark{area=area,plan=plan,style=saved.Copy(),built=built,since=UnityEngine.Time.unscaledTime});
        }
        internal void RestoreParks(){
            if(pendingParks.Count==0)return;
            for(int i=pendingParks.Count-1;i>=0;i--){
                var item=pendingParks[i];
                if(!EntityManager.Exists(item.area)){pendingParks.RemoveAt(i);continue;}
                var quote=ParkQuote.Calculate(item.plan,item.style);
                if(parks.Ready(quote)==Entity.Null){Late(item,"игра не подготовила образец парка");continue;}
                var gate=EntityManager.HasComponent<ParkLink>(item.area)?EntityManager.GetComponentData<ParkLink>(item.area).gate:Entity.Null;
                if(gate!=Entity.Null&&EntityManager.Exists(gate)&&!EntityManager.HasComponent<Deleted>(gate)&&
                    EntityManager.HasComponent<PrefabRef>(gate)&&prefabName(EntityManager.GetComponentData<PrefabRef>(gate).m_Prefab)==quote.GateId){
                    pendingParks.RemoveAt(i);continue;
                }
                if(gate!=Entity.Null&&EntityManager.Exists(gate))EntityManager.AddComponent<Deleted>(gate);
                if(EntityManager.HasComponent<ParkLink>(item.area))EntityManager.RemoveComponent<ParkLink>(item.area);
                if(SpawnPark(item.plan,item.area,item.style,false))pendingParks.RemoveAt(i);
                else Late(item,parkIssue);
            }
        }
        // A park that has not come in five seconds is reported once; the pier keeps trying.
        void Late(PendingPark item,string reason){
            if(item.told||UnityEngine.Time.unscaledTime-item.since<5f)return;
            item.told=true;
            if(item.built)Refusal.Show("Парк не создан",reason+".");else PierLog.Warn("Парк не создан: "+reason);
        }
        string prefabName(Entity prefab)=>prefabsName(prefab);
        string prefabsName(Entity prefab){
            var system=World.GetOrCreateSystemManaged<PrefabSystem>();
            return system.TryGetPrefab<PrefabBase>(prefab,out var found)&&found?found.name:"";
        }
        static string Money(int sum)=>sum.ToString("#,0",System.Globalization.CultureInfo.InvariantCulture).Replace(',',' ');
        bool SpawnPark(Plan plan,Entity area,Style chosen,bool charge){
            var previous=style;style=chosen;
            try{
                if(!style.park)return true;
                style.Ensure();
                var quote=ParkQuote.Calculate(plan,style);
                Entity prefab=parks.Ready(quote);
                if(area==Entity.Null||(prefab==Entity.Null&&!(charge&&parks.Coming))){if(charge)Status="Парк не создан: игра не дала образец парка PocketPark01.";return false;}
                var city=citySystem.City;
                PlayerMoney funds=default;int due=0;
                if(charge){
                    if(!EntityManager.HasComponent<PlayerMoney>(city)){Status="Парк не создан: у города нет бюджета.";return false;}
                    funds=EntityManager.GetComponentData<PlayerMoney>(city);
                    due=math.max(0,quote.price-Paid());
                    if(funds.money<due&&!funds.m_Unlimited){Status="Парк не создан: не хватает денег. Нужно "+Money(due)+", в бюджете "+Money(funds.money)+".";return false;}
                }
                var issue=FindGate(plan,out var location);
                parkIssue=issue;
                if(issue!=null){if(charge)Status="Парк не создан: "+char.ToLowerInvariant(issue[0])+issue.Substring(1)+".";return false;}
                if(prefab==Entity.Null){
                    if(!funds.m_Unlimited&&due>0){funds.Subtract(due);EntityManager.SetComponentData(city,funds);}
                    QueuePark(area,plan,style,true);
                    return true;
                }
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
                    if(charge&&!funds.m_Unlimited&&due>0){funds.Subtract(due);EntityManager.SetComponentData(city,funds);}
                    return true;
                }catch{EntityManager.DestroyEntity(entity);throw;}
            }finally{style=previous;}
        }
    }
}


using System;
using System.Reflection;
using Game;
using Game.Common;
using Game.Prefabs;
using Game.Tools;
using HarmonyLib;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PierBuilder
{
    internal static class PropSeat
    {
        static Harmony harmony;
        static bool aimingDeck;
        static FieldInfo controlPoints;

        internal static void Install(){
            if(harmony!=null)return;
            try{
                controlPoints=AccessTools.Field(typeof(ObjectToolSystem),"m_ControlPoints");
                harmony=new Harmony("PierBuilder.PropSeat");
                var raycast=AccessTools.Method(typeof(ToolBaseSystem),"GetRaycastResult",new[]{typeof(ControlPoint).MakeByRefType(),typeof(bool).MakeByRefType()});
                // A press of a button asks for the point without the second answer: the right one that turns the object, the left one that places it.
                var press=AccessTools.Method(typeof(ToolBaseSystem),"GetRaycastResult",new[]{typeof(ControlPoint).MakeByRefType()});
                var definitions=AccessTools.Method(typeof(ObjectToolSystem),"UpdateDefinitions",new[]{typeof(Unity.Jobs.JobHandle)});
                if(raycast==null||press==null||definitions==null||controlPoints==null)throw new InvalidOperationException("prop seat patch target missing");
                harmony.Patch(raycast,postfix:new HarmonyMethod(typeof(PropSeat),nameof(AfterRaycast)));
                harmony.Patch(press,postfix:new HarmonyMethod(typeof(PropSeat),nameof(AfterRaycast)));
                harmony.Patch(definitions,prefix:new HarmonyMethod(typeof(PropSeat),nameof(BeforeDefinitions)),postfix:new HarmonyMethod(typeof(PropSeat),nameof(AfterDefinitions)));
                PierLog.Info("prop seat ready");
            }catch(Exception error){
                harmony=null;
                PierLog.Error(error);
            }
        }

        internal static void Remove(){
            harmony?.UnpatchAll("PierBuilder.PropSeat");
            harmony=null;aimingDeck=false;
        }

        internal static void LiftTemps(EntityManager manager){
            if(!aimingDeck)return;
            var tool=PierTool.Instance;
            if(tool==null||!tool.Ready)return;
            Lift(manager,ComponentType.ReadOnly<Temp>());
            Lift(manager,ComponentType.ReadOnly<Created>());
        }

        static void Lift(EntityManager manager,ComponentType mark){
            var query=manager.CreateEntityQuery(mark,ComponentType.ReadWrite<Game.Objects.Transform>(),ComponentType.ReadOnly<PrefabRef>());
            var entities=query.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in entities){
                    if(manager.HasComponent<Deleted>(entity)||manager.HasComponent<Owner>(entity)||manager.HasComponent<Game.Objects.Attached>(entity))continue;
                    var prefab=manager.GetComponentData<PrefabRef>(entity).m_Prefab;
                    if(manager.HasComponent<BuildingData>(prefab))continue;
                    var transform=manager.GetComponentData<Game.Objects.Transform>(entity);
                    float elevation=manager.HasComponent<Game.Objects.Elevation>(entity)?manager.GetComponentData<Game.Objects.Elevation>(entity).m_Elevation:0f;
                    if(!Seat(ref transform.m_Position,ref elevation))continue;
                    manager.SetComponentData(entity,transform);
                    var raised=new Game.Objects.Elevation{m_Elevation=elevation,m_Flags=0};
                    if(manager.HasComponent<Game.Objects.Elevation>(entity))manager.SetComponentData(entity,raised);
                    else manager.AddComponentData(entity,raised);
                    manager.AddComponent<Updated>(entity);
                }
            }finally{
                entities.Dispose();
                query.Dispose();
            }
        }

        static void AfterRaycast(ToolBaseSystem __instance,ref ControlPoint controlPoint,ref bool __result){
            if(!(__instance is ObjectToolSystem tool))return;
            aimingDeck=false;
            if(Skip(tool))return;
            var pierTool=PierTool.Instance;
            if(pierTool==null||!pierTool.Ready||!TryRay(pierTool,out var ray))return;
            if(!Picking.Hit(pierTool.Decks,ray.origin,ray.direction,out _,out var point,out var distance))return;
            if(__result){
                var hit=new Vector3(controlPoint.m_HitPosition.x,controlPoint.m_HitPosition.y,controlPoint.m_HitPosition.z);
                if(Vector3.Distance(ray.origin,hit)+.04f<distance)return;
            }
            var rayHit=new RaycastHit{
                m_HitEntity=Entity.Null,
                m_Position=point,
                m_HitPosition=point,
                m_HitDirection=new float3(0,1,0)
            };
            controlPoint=new ControlPoint(Entity.Null,rayHit);
            __result=true;aimingDeck=true;
        }

        static void BeforeDefinitions(ObjectToolSystem __instance){
            if(!aimingDeck||Skip(__instance)||controlPoints==null)return;
            var points=(NativeList<ControlPoint>)controlPoints.GetValue(__instance);
            if(!points.IsCreated)return;
            for(int i=0;i<points.Length;i++){
                var point=points[i];
                Seat(ref point);
                points[i]=point;
            }
        }

        static void AfterDefinitions(ObjectToolSystem __instance,Unity.Jobs.JobHandle __result){
            if(!aimingDeck||Skip(__instance))return;
            __result.Complete();
            var manager=__instance.EntityManager;
            var query=manager.CreateEntityQuery(ComponentType.ReadOnly<CreationDefinition>(),ComponentType.ReadWrite<ObjectDefinition>());
            var entities=query.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in entities){
                    var creation=manager.GetComponentData<CreationDefinition>(entity);
                    if((creation.m_Flags&CreationFlags.Attach)!=0)continue;
                    if(creation.m_Prefab!=Entity.Null&&manager.HasComponent<BuildingData>(creation.m_Prefab))continue;
                    var definition=manager.GetComponentData<ObjectDefinition>(entity);
                    if(!Seat(ref definition.m_Position,ref definition.m_Elevation))continue;
                    definition.m_LocalPosition.y=definition.m_Position.y;
                    manager.SetComponentData(entity,definition);
                }
            }finally{
                entities.Dispose();
                query.Dispose();
            }
        }

        static void Seat(ref ControlPoint point){
            var position=point.m_Position;
            float elevation=point.m_Elevation;
            if(!Seat(ref position,ref elevation))return;
            point.m_Position=position;
            point.m_HitPosition.y=position.y;
            point.m_Elevation=elevation;
        }

        static bool Seat(ref float3 position,ref float elevation){
            var tool=PierTool.Instance;
            if(tool==null||!tool.TryDeck(new Vector2(position.x,position.z),out var deck))return false;
            float ground=tool.Ground(position);
            float clearance=deck-ground;
            float extra=elevation;
            if(clearance>.05f&&position.y>=deck-.05f&&elevation>=clearance-.05f)extra=elevation-clearance;
            else if(position.y<deck-.05f)extra=Mathf.Max(elevation,position.y-ground);
            if(extra<0f)extra=0f;
            float height=deck+extra;
            if(Mathf.Abs(position.y-height)<.02f&&Mathf.Abs(elevation-(height-ground))<.02f)return false;
            elevation=height-ground;
            position.y=height;
            return true;
        }

        static bool Skip(ObjectToolSystem tool){
            var prefab=tool.prefab;
            if(prefab==null)return true;
            var prefabs=tool.World.GetExistingSystemManaged<PrefabSystem>();
            return prefabs!=null&&prefabs.TryGetEntity(prefab,out var entity)&&tool.EntityManager.HasComponent<BuildingData>(entity);
        }

        static bool TryRay(PierTool tool,out Ray ray){
            ray=default;
            var camera=tool.Cam;
            var mouse=Mouse.current;
            if(camera==null||mouse==null)return false;
            ray=camera.ScreenPointToRay(mouse.position.ReadValue());
            return true;
        }
    }

    public partial class PierPropLift : GameSystemBase
    {
        protected override void OnUpdate()=>PropSeat.LiftTemps(EntityManager);
    }
}

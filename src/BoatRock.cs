using System;
using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Prefabs;
using Game.Rendering;
using Game.Simulation;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Transform=Game.Objects.Transform;

namespace PierBuilder
{
    // After the vanilla interpolation, before relative objects and drawing. Only visual transforms change.
    public partial class PierBoatRock : GameSystemBase
    {
        protected override void OnUpdate()=>PierTool.Instance?.RockBoats();
    }

    public partial class PierTool
    {
        sealed class BoatMotion {internal float phase,water;internal bool wet;internal InterpolatedTransform view;}
        readonly Dictionary<Entity,BoatMotion> boatMotion=new Dictionary<Entity,BoatMotion>();
        readonly HashSet<(Entity,FixedString64Bytes)> boatWaves=new HashSet<(Entity,FixedString64Bytes)>();
        readonly List<Entity> oldBoatMotion=new List<Entity>();

        void ClearBoatRock(){boatMotion.Clear();boatWaves.Clear();oldBoatMotion.Clear();}
        void NativeBoatStill(Entity entity){
            // The vanilla spring and water noise are generated inside a Burst job. Do not let that
            // job also animate our boats. InterpolatedTransform still makes them dynamic for rendering.
            if(EntityManager.HasComponent<Swaying>(entity))EntityManager.RemoveComponent<Swaying>(entity);
            if(!EntityManager.HasComponent<InterpolatedTransform>(entity))
                EntityManager.AddComponentData(entity,new InterpolatedTransform(EntityManager.GetComponentData<Transform>(entity)));
        }
        float? BoatWaterline(Transform at,float2 extent,float bottom){
            if(!Sea())return null;
            float Sample(float x,float z){
                var q=at.m_Position+math.rotate(at.m_Rotation,new float3(x,0,z));
                WaterUtils.SampleHeight(ref seaData,ref landData,q,out float ground,out float water,out _);
                return Rocking.BoatWaterline(water,ground,bottom);
            }
            if(!math.any(extent>0))return Sample(0,0);
            return .25f*(Sample(-extent.x,-extent.y)+Sample(extent.x,-extent.y)
                +Sample(-extent.x,extent.y)+Sample(extent.x,extent.y));
        }
        // Under the cursor of any tool the game draws a temporary copy of a boat. ObjectInterpolateSystem gives it the place of the
        // boat before RockBoats has lifted that from the saved point to the water, so the copy gets the same place here.
        void RockShown(){
            if(boatCopies.IsEmptyIgnoreFilter)return;
            using(var all=boatCopies.ToEntityArray(Allocator.Temp))foreach(var e in all){
                var temp=EntityManager.GetComponentData<Temp>(e);
                // A boat that is being placed or moved has a place of its own.
                if((temp.m_Flags&(TempFlags.Create|TempFlags.Modify|TempFlags.Dragging))!=0)continue;
                if(EntityManager.Exists(temp.m_Original)&&boatMotion.TryGetValue(temp.m_Original,out var motion))EntityManager.SetComponentData(e,motion.view);
            }
        }
        internal void RockBoats(){
            if(!Ready||restore||boats.IsEmptyIgnoreFilter){ClearBoatRock();return;}
            if(clock==null)clock=World.GetOrCreateSystemManaged<Game.Simulation.SimulationSystem>();
            float dt=clock.selectedSpeed>0?Mathf.Min(.1f,UnityEngine.Time.deltaTime):0;
            // One setting for the boats of all piers, from the game's options.
            int speed=PierSettings.Speed,amount=PierSettings.Amount;
            boatWaves.Clear();
            foreach(var pier in store.Items){
                if(!surfaces.TryGetValue(pier.Id,out var area))continue;
                foreach(var part in pier.Plan.parts)
                    if(part.boats.on)boatWaves.Add((area,PierBoat.Text64(part.id)));
            }
            // Old saves may still have the game's own Swaying component. Remove it once, only
            // on our tagged objects and only when their contour is known.
            using(var all=boats.ToEntityArray(Allocator.Temp)){
                foreach(var e in all){
                    // A hidden boat is moved too: under the cursor the game hides it and draws a copy, which must not stop or jump.
                    var mark=EntityManager.GetComponentData<PierBoat>(e);
                    if(!boatWaves.Contains((mark.pier,mark.branch)))continue;
                    if(!EntityManager.HasComponent<Transform>(e)||!EntityManager.HasComponent<PrefabRef>(e))continue;
                    NativeBoatStill(e);
                    var at=EntityManager.GetComponentData<Transform>(e);
                    var prefab=EntityManager.GetComponentData<PrefabRef>(e).m_Prefab;
                    float length=5,lift=0,bottom=0;float2 extent=default;
                    if(EntityManager.HasComponent<ObjectGeometryData>(prefab)){
                        var geometry=EntityManager.GetComponentData<ObjectGeometryData>(prefab);
                        var bounds=geometry.m_Bounds;
                        length=math.max(bounds.max.z-bounds.min.z,bounds.max.x-bounds.min.x);
                        bottom=bounds.min.y;
                        // Same four hull samples as ObjectInterpolateSystem.UpdateWaterSwaying.
                        if(math.any((bounds.max-bounds.min).xz*.5f>=.2f))extent=geometry.m_Size.xz*.4f;
                    }
                    if(EntityManager.HasComponent<PlaceableObjectData>(prefab))
                        lift=EntityManager.GetComponentData<PlaceableObjectData>(prefab).m_PlacementOffset.y;
                    if(!boatMotion.TryGetValue(e,out var motion))boatMotion[e]=motion=new BoatMotion{water=at.m_Position.y-lift};
                    motion.phase+=dt*Rocking.BoatScale(speed);
                    // Physical placement offset is not the visual waterline. The native animation
                    // uses water directly with bed clearance, not water + lift.
                    if((dt>0||!motion.wet)&&BoatWaterline(at,extent,bottom) is float target){
                        motion.water=motion.wet?math.lerp(motion.water,target,1f-math.exp(-dt*.8f)):target;
                        motion.wet=true;
                    }
                    float seed=(at.m_Position.x*.17f+at.m_Position.z*.13f)%6.2831853f;
                    Rocking.BoatAt(motion.phase,length,seed,speed,amount,out float up,out float x,out float z);
                    var view=EntityManager.GetComponentData<InterpolatedTransform>(e);
                    view.m_Position=new float3(at.m_Position.x,motion.water+up,at.m_Position.z);
                    view.m_Rotation=math.mul(at.m_Rotation,quaternion.EulerXYZ(x,0,z));
                    EntityManager.SetComponentData(e,view);
                    motion.view=view;
                }
            }
            RockShown();
            oldBoatMotion.Clear();
            foreach(var e in boatMotion.Keys)if(!EntityManager.Exists(e)||EntityManager.HasComponent<Deleted>(e))oldBoatMotion.Add(e);
            foreach(var e in oldBoatMotion)boatMotion.Remove(e);
        }
    }
}

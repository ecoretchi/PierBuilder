using System;
using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Prefabs;
using Game.Rendering;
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
        sealed class BoatMotion {internal float phase,water;internal bool wet;}
        readonly Dictionary<Entity,BoatMotion> boatMotion=new Dictionary<Entity,BoatMotion>();
        readonly Dictionary<(Entity,FixedString64Bytes),MarinaSettings> boatWaves=new Dictionary<(Entity,FixedString64Bytes),MarinaSettings>();
        readonly List<Entity> oldBoatMotion=new List<Entity>();

        void ClearBoatRock(){boatMotion.Clear();boatWaves.Clear();oldBoatMotion.Clear();}
        void NativeBoatStill(Entity entity){
            // The vanilla spring and water noise are generated inside a Burst job. Do not let that
            // job also animate our boats. InterpolatedTransform still makes them dynamic for rendering.
            if(EntityManager.HasComponent<Swaying>(entity))EntityManager.RemoveComponent<Swaying>(entity);
            if(!EntityManager.HasComponent<InterpolatedTransform>(entity))
                EntityManager.AddComponentData(entity,new InterpolatedTransform(EntityManager.GetComponentData<Transform>(entity)));
        }
        internal void RockBoats(){
            if(!Ready||restore||boats.IsEmptyIgnoreFilter){ClearBoatRock();return;}
            if(clock==null)clock=World.GetOrCreateSystemManaged<Game.Simulation.SimulationSystem>();
            float dt=clock.selectedSpeed>0?Mathf.Min(.1f,UnityEngine.Time.deltaTime):0;
            boatWaves.Clear();
            foreach(var pier in store.Items){
                if(!surfaces.TryGetValue(pier.Id,out var area))continue;
                foreach(var part in pier.Plan.parts)
                    if(part.boats.on)boatWaves[(area,PierBoat.Text64(part.id))]=part.boats;
            }
            // Old saves may still have the game's own Swaying component. Remove it once, only
            // on our tagged objects and only when their contour is known.
            using(var all=boats.ToEntityArray(Allocator.Temp)){
                foreach(var e in all){
                    if(EntityManager.HasComponent<Hidden>(e))continue;
                    var mark=EntityManager.GetComponentData<PierBoat>(e);
                    if(!boatWaves.TryGetValue((mark.pier,mark.branch),out var settings))continue;
                    if(!EntityManager.HasComponent<Transform>(e)||!EntityManager.HasComponent<PrefabRef>(e))continue;
                    NativeBoatStill(e);
                    var at=EntityManager.GetComponentData<Transform>(e);
                    var prefab=EntityManager.GetComponentData<PrefabRef>(e).m_Prefab;
                    float length=5,lift=0;
                    if(EntityManager.HasComponent<ObjectGeometryData>(prefab)){
                        var bounds=EntityManager.GetComponentData<ObjectGeometryData>(prefab).m_Bounds;
                        length=bounds.max.z-bounds.min.z;
                    }
                    if(EntityManager.HasComponent<PlaceableObjectData>(prefab))
                        lift=EntityManager.GetComponentData<PlaceableObjectData>(prefab).m_PlacementOffset.y;
                    if(!boatMotion.TryGetValue(e,out var motion))boatMotion[e]=motion=new BoatMotion{water=at.m_Position.y};
                    motion.phase+=dt*settings.swaySpeed*.01f;
                    // The simulation surface, not the render waves, plus the model's floating offset.
                    // Smooth water changes so a small wave does not add a second fast rocking motion.
                    if((dt>0||!motion.wet)&&Surface(new Vector2(at.m_Position.x,at.m_Position.z)) is float height){
                        float target=height+lift;
                        motion.water=motion.wet?math.lerp(motion.water,target,1f-math.exp(-dt*.8f)):target;
                        motion.wet=true;
                    }
                    float seed=(at.m_Position.x*.17f+at.m_Position.z*.13f)%6.2831853f;
                    Rocking.BoatAt(motion.phase,length,seed,settings.swaySpeed,settings.swayAmount,out float up,out float x,out float z);
                    var view=EntityManager.GetComponentData<InterpolatedTransform>(e);
                    view.m_Position=new float3(at.m_Position.x,motion.water+up,at.m_Position.z);
                    view.m_Rotation=math.mul(at.m_Rotation,quaternion.EulerXYZ(x,0,z));
                    EntityManager.SetComponentData(e,view);
                }
            }
            oldBoatMotion.Clear();
            foreach(var e in boatMotion.Keys)if(!EntityManager.Exists(e)||EntityManager.HasComponent<Deleted>(e))oldBoatMotion.Add(e);
            foreach(var e in oldBoatMotion)boatMotion.Remove(e);
        }
    }
}

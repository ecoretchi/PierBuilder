using System;
using System.Collections.Generic;
using Colossal.Mathematics;
using Colossal.Serialization.Entities;
using Game.Common;
using Game.Net;
using Game.Pathfind;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace PierBuilder
{
    // Marks a lane the mod laid from a path to a walking area of a pier. It is saved, so after loading it is found again and not laid twice.
    public struct PierTie : IComponentData, ISerializable
    {
        public int part,entry;
        // The lane of the path it starts from.
        public Entity lane;
        public void Serialize<T>(T w) where T:IWriter {w.Write(part);w.Write(entry);w.Write(lane);}
        public void Deserialize<T>(T r) where T:IReader {r.Read(out part);r.Read(out entry);r.Read(out lane);}
    }

    public partial class PierTool
    {
        EntityQuery ties;
        void InitTies(){
            plainLanes=GetEntityQuery(ComponentType.ReadOnly<PedestrianLaneData>(),ComponentType.ReadOnly<NetLaneArchetypeData>());
            ties=GetEntityQuery(ComponentType.ReadOnly<PierTie>(),ComponentType.ReadOnly<Owner>(),ComponentType.ReadOnly<Game.Net.Lane>(),
            ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
        }
        // The walking areas of a pier, the parks are not walked through this way.
        List<Entity> Walks(Entity root){
            var zones=new List<Entity>{root};
            if(EntityManager.HasBuffer<PierZoneLink>(root))
                foreach(var link in EntityManager.GetBuffer<PierZoneLink>(root,true))if(!link.park&&site.Alive(link.zone))zones.Add(link.zone);
            return zones;
        }
        List<Entity> TiesOf(List<Entity> zones){
            var found=new List<Entity>();
            var all=ties.ToEntityArray(Allocator.Temp);
            foreach(var e in all)if(zones.Contains(EntityManager.GetComponentData<Owner>(e).m_Owner))found.Add(e);
            all.Dispose();return found;
        }
        void ClearTies(Entity root){
            if(!EntityManager.Exists(root))return;
            var zones=Walks(root);zones.AddRange(ParksOf(root));
            foreach(var e in TiesOf(zones))EntityManager.AddComponent<Deleted>(e);
        }
        // A join whose path or area is gone goes at once, its pier is looked at next.
        void DropTies(){
            if(ties.IsEmptyIgnoreFilter)return;
            var all=ties.ToEntityArray(Allocator.Temp);
            foreach(var e in all){
                var owner=EntityManager.GetComponentData<Owner>(e).m_Owner;
                if(site.Alive(EntityManager.GetComponentData<PierTie>(e).lane)&&site.Alive(owner))continue;
                foreach(var pair in surfaces)
                    if(EntityManager.Exists(pair.Value)&&(Walks(pair.Value).Contains(owner)||ParksOf(pair.Value).Contains(owner))&&!fresh.Contains(pair.Key))fresh.Add(pair.Key);
                EntityManager.AddComponent<Deleted>(e);
            }
            all.Dispose();
        }
        static float3 To(Vector3 p)=>new float3(p.x,p.y,p.z);
        // Joins every exit that leads to a path. False while something is missing for it.
        bool TieExits(Pier item,Entity root,List<Aim> aims){
            var zones=Walks(root);var old=TiesOf(zones);
            bool all=true;
            foreach(var aim in aims){
                if(aim.kind!=AimKind.Path&&aim.kind!=AimKind.Sidewalk)continue;
                var path=SiteSnap.Of(aim.lane);
                if(!site.Alive(path)||!EntityManager.HasComponent<Game.Net.Lane>(path)||!TiePrefab(path,out var prefab)){all=false;continue;}
                bool joined=Joined(aim,path,zones);
                if(joined)continue;
                foreach(var zone in zones){
                    if(!EntityManager.HasBuffer<Game.Net.SubLane>(zone))continue;
                    var outline=new List<Vector2>();
                    foreach(var node in EntityManager.GetBuffer<Game.Areas.Node>(zone,true))outline.Add(new Vector2(node.m_Position.x,node.m_Position.z));
                    var inner=new List<Entity>();var curves=new List<Func<float,Vector3>>();
                    foreach(var sub in EntityManager.GetBuffer<Game.Net.SubLane>(zone,true)){
                        var e=sub.m_SubLane;
                        if(!site.Alive(e)||!EntityManager.HasComponent<Game.Net.ConnectionLane>(e)||!EntityManager.HasComponent<Curve>(e))continue;
                        var flags=EntityManager.GetComponentData<Game.Net.ConnectionLane>(e).m_Flags;
                        if((flags&ConnectionLaneFlags.Area)==0||(flags&ConnectionLaneFlags.Pedestrian)==0)continue;
                        var bezier=EntityManager.GetComponentData<Curve>(e).m_Bezier;
                        inner.Add(e);curves.Add(t=>{var p=MathUtils.Position(bezier,t);return new Vector3(p.x,p.y,p.z);});
                    }
                    if(!Tie.Find(aim,item.Plan.Level(aim.part),outline,curves,out var tie))continue;
                    Lay(old,aim,zone,path,prefab,inner[tie.lane],tie);
                    joined=true;break;
                }
                all&=joined;
            }
            // Exits that are gone, and doubles.
            foreach(var e in old)EntityManager.AddComponent<Deleted>(e);
            return all;
        }
        // The game has joined an end of the path to one of these areas already. When it lets go, the next look lays the mod's own join.
        bool Joined(Aim aim,Entity path,List<Entity> zones){
            if(!EntityManager.HasComponent<LaneConnection>(path)||!EntityManager.HasComponent<Curve>(path))return false;
            var join=EntityManager.GetComponentData<LaneConnection>(path);var curve=EntityManager.GetComponentData<Curve>(path).m_Bezier;
            bool Ours(Entity lane,float3 end)=>site.Alive(lane)&&EntityManager.HasComponent<Owner>(lane)
                &&zones.Contains(EntityManager.GetComponentData<Owner>(lane).m_Owner)&&Tie.Stock(aim,new Vector3(end.x,end.y,end.z));
            return Ours(join.m_StartLane,curve.a)||Ours(join.m_EndLane,curve.d);
        }
        void Lay(List<Entity> old,Aim aim,Entity zone,Entity path,Entity prefab,Entity inner,Tie tie){
            var e=old.Find(o=>{
                var mark=EntityManager.GetComponentData<PierTie>(o);
                return mark.part==aim.part&&mark.entry==aim.entry&&EntityManager.GetComponentData<Owner>(o).m_Owner==zone&&EntityManager.GetComponentData<PrefabRef>(o).m_Prefab==prefab;
            });
            bool made=e==Entity.Null;
            if(made)e=EntityManager.CreateEntity(EntityManager.GetComponentData<NetLaneArchetypeData>(prefab).m_LaneArchetype);
            else old.Remove(e);
            // A lane is entered in the middle through its middle node and the place on its curve. The game does the same for doors and stops.
            var lane=new Game.Net.Lane{
                m_StartNode=new PathNode(EntityManager.GetComponentData<Game.Net.Lane>(path).m_MiddleNode,math.saturate(aim.curve)),
                m_MiddleNode=new PathNode(e,(ushort)0),
                m_EndNode=new PathNode(EntityManager.GetComponentData<Game.Net.Lane>(inner).m_MiddleNode,tie.at)};
            var curve=new Curve{m_Bezier=new Bezier4x3(To(tie.a),To(tie.b),To(tie.c),To(tie.d))};
            curve.m_Length=MathUtils.Length(curve.m_Bezier);
            var note=new PierTie{part=aim.part,entry=aim.entry,lane=path};
            if(!made){
                var before=EntityManager.GetComponentData<Curve>(e).m_Bezier;
                bool same=EntityManager.GetComponentData<Game.Net.Lane>(e).Equals(lane)&&EntityManager.GetComponentData<PierTie>(e).lane==path
                    &&math.distance(before.a,curve.m_Bezier.a)<.02f&&math.distance(before.d,curve.m_Bezier.d)<.02f;
                if(same)return;
            }
            EntityManager.SetComponentData(e,lane);EntityManager.SetComponentData(e,curve);
            EntityManager.SetComponentData(e,new PrefabRef{m_Prefab=prefab});
            EntityManager.SetComponentData(e,new Game.Net.PedestrianLane{m_Flags=PedestrianLaneFlags.AllowMiddle});
            if(made){EntityManager.AddComponentData(e,new Owner(zone));EntityManager.AddComponentData(e,note);}
            else{EntityManager.SetComponentData(e,note);EntityManager.AddComponent<Updated>(e);}
        }
        // People walk on it as on the path itself, so it is a lane of the same kind, unless that one has a model that would be drawn.
        bool TiePrefab(Entity path,out Entity prefab){
            prefab=EntityManager.GetComponentData<PrefabRef>(path).m_Prefab;
            if(Plain(prefab))return true;
            var all=plainLanes.ToEntityArray(Allocator.Temp);
            prefab=Entity.Null;
            foreach(var e in all)if(Plain(e)){prefab=e;break;}
            all.Dispose();
            return prefab!=Entity.Null;
        }
        EntityQuery plainLanes;
        bool Plain(Entity prefab){
            if(!EntityManager.HasComponent<PedestrianLaneData>(prefab)||!EntityManager.HasComponent<NetLaneArchetypeData>(prefab)
                ||EntityManager.HasComponent<NetLaneGeometryData>(prefab)||!EntityManager.GetComponentData<NetLaneArchetypeData>(prefab).m_LaneArchetype.Valid)return false;
            var data=EntityManager.GetComponentData<NetLaneData>(prefab);
            const LaneFlags wrong=LaneFlags.OnWater|LaneFlags.Underground|LaneFlags.Secondary;
            return data.m_PathfindPrefab!=Entity.Null&&(data.m_Flags&wrong)==0;
        }
    }
}

using System;
using System.Collections.Generic;
using Colossal.Mathematics;
using Game;
using Game.Buildings;
using Game.Common;
using Game.Net;
using Game.Pathfind;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Node=Game.Areas.Node;

namespace PierBuilder
{
    // This bench or park is in the list of places of the building. Not saved: the game builds that list anew on loading, and so does the mod.
    public struct PierSpot : IComponentData {public Entity gate;}

    // The game reads the list without asking whether a place still exists. Whoever removes one, it leaves the list in the same frame.
    public partial class PierSpotSweep : GameSystemBase
    {
        EntityQuery gone;
        protected override void OnCreate(){
            base.OnCreate();
            gone=GetEntityQuery(ComponentType.ReadOnly<PierSpot>(),ComponentType.ReadOnly<Deleted>());
            RequireForUpdate(gone);
        }
        protected override void OnUpdate(){
            using(var all=gone.ToEntityArray(Allocator.Temp))foreach(var e in all)Strike(EntityManager,e);
        }
        internal static void Strike(EntityManager manager,Entity spot){
            var gate=manager.GetComponentData<PierSpot>(spot).gate;
            if(!manager.Exists(gate)||!manager.HasBuffer<SpawnLocationElement>(gate))return;
            var list=manager.GetBuffer<SpawnLocationElement>(gate);
            for(int i=list.Length-1;i>=0;i--)if(list[i].m_SpawnLocation==spot)list.RemoveAt(i);
        }
    }

    // The hidden park building knows the benches, loungers and parks of its pier as places inside it, so its visitors come onto the pier.
    // They are not owned by it: the game deletes objects of a building that its prefab does not have, and closes its areas to passers-by.
    public partial class PierTool
    {
        // Part of a PierTie that joins a park to the walk. Exits count from nought.
        const int ParkTie=-1;
        List<Entity> ParksOf(Entity root){
            var zones=new List<Entity>();
            if(EntityManager.HasBuffer<PierZoneLink>(root))
                foreach(var link in EntityManager.GetBuffer<PierZoneLink>(root,true))if(link.park&&site.Alive(link.zone))zones.Add(link.zone);
            return zones;
        }
        void KeepSpots(Pier item,Entity root,List<Aim> aims){
            var gate=GateOf(item.Id);
            if(gate==Entity.Null||!EntityManager.HasBuffer<SpawnLocationElement>(gate))return;
            // The game does not save that it is hidden.
            if(!EntityManager.HasComponent<Game.Tools.Hidden>(gate)){EntityManager.AddComponent<Game.Tools.Hidden>(gate);EntityManager.AddComponent<Updated>(gate);}
            // Without a way from a path nobody could reach the places. Then the visitors come to the entrance, as the game does by itself.
            var walks=Walks(root);
            bool reached=aims.Exists(aim=>(aim.kind==AimKind.Path||aim.kind==AimKind.Sidewalk)
                &&(Joined(aim,SiteSnap.Of(aim.lane),walks)||TiesOf(walks).Exists(e=>{var tie=EntityManager.GetComponentData<PierTie>(e);return tie.part==aim.part&&tie.entry==aim.entry;})));
            var parks=reached?JoinParks(root,walks):new List<Entity>();
            var want=new List<(Entity place,SpawnLocationType type)>();
            foreach(var zone in parks)if(EntityManager.HasComponent<Game.Areas.HangaroundLocation>(zone))want.Add((zone,SpawnLocationType.HangaroundLocation));
            if(reached)foreach(var link in Links(root)){
                var bench=link.bench;
                if(!site.Alive(bench)||!EntityManager.HasComponent<Game.Objects.SpawnLocation>(bench))continue;
                var lane=EntityManager.GetComponentData<Game.Objects.SpawnLocation>(bench).m_ConnectedLane1;
                if(!site.Alive(lane)||!EntityManager.HasComponent<Owner>(lane))continue;
                var zone=EntityManager.GetComponentData<Owner>(lane).m_Owner;
                // The net along a walkway belongs to the pier's first area.
                if(EntityManager.HasComponent<PierWalk>(zone)&&EntityManager.HasComponent<Owner>(zone))zone=EntityManager.GetComponentData<Owner>(zone).m_Owner;
                if(walks.Contains(zone)||parks.Contains(zone))want.Add((bench,SpawnLocationType.SpawnLocation));
            }
            // A pier may have a thousand loungers, and this runs every second.
            var wanted=new HashSet<Entity>();foreach(var (place,_) in want)wanted.Add(place);
            // Marks first: they change the layout of entities, the list is taken after that.
            var gone=new HashSet<Entity>();
            foreach(var old in EntityManager.GetBuffer<SpawnLocationElement>(gate,true)){
                var e=old.m_SpawnLocation;
                if(wanted.Contains(e))continue;
                if(!EntityManager.Exists(e)||EntityManager.HasComponent<PierSpot>(e))gone.Add(e);
            }
            foreach(var e in gone)if(EntityManager.Exists(e))EntityManager.RemoveComponent<PierSpot>(e);
            foreach(var (place,_) in want){
                if(!EntityManager.HasComponent<PierSpot>(place))EntityManager.AddComponentData(place,new PierSpot{gate=gate});
                else if(EntityManager.GetComponentData<PierSpot>(place).gate!=gate){
                    PierSpotSweep.Strike(EntityManager,place);EntityManager.SetComponentData(place,new PierSpot{gate=gate});
                }
            }
            var list=EntityManager.GetBuffer<SpawnLocationElement>(gate);
            int before=list.Length;bool changed=false;
            for(int i=list.Length-1;i>=0;i--)if(gone.Contains(list[i].m_SpawnLocation)){list.RemoveAt(i);changed=true;}
            var listed=new HashSet<Entity>();for(int i=0;i<list.Length;i++)listed.Add(list[i].m_SpawnLocation);
            foreach(var (place,type) in want){
                if(listed.Add(place)){list.Add(new SpawnLocationElement(place,type));changed=true;}
            }
            if(changed)PierLog.Info($"Pier {item.Id} is one park: {before} to {list.Length} places inside, {parks.Count} of {ParksOf(root).Count} parks joined, {Links(root).Count} benches, loungers and umbrellas");
        }
        // Lanes people walk on inside an area.
        void Inner(Entity zone,out List<Vector2> outline,out List<Entity> lanes,out List<Func<float,Vector3>> curves){
            outline=new List<Vector2>();lanes=new List<Entity>();curves=new List<Func<float,Vector3>>();
            if(!EntityManager.HasBuffer<Game.Net.SubLane>(zone)||!EntityManager.HasBuffer<Node>(zone))return;
            foreach(var node in EntityManager.GetBuffer<Node>(zone,true))outline.Add(new Vector2(node.m_Position.x,node.m_Position.z));
            foreach(var sub in EntityManager.GetBuffer<Game.Net.SubLane>(zone,true)){
                var e=sub.m_SubLane;
                if(!site.Alive(e)||!EntityManager.HasComponent<Game.Net.ConnectionLane>(e)||!EntityManager.HasComponent<Curve>(e)||!EntityManager.HasComponent<PrefabRef>(e))continue;
                var flags=EntityManager.GetComponentData<Game.Net.ConnectionLane>(e).m_Flags;
                if((flags&ConnectionLaneFlags.Area)==0||(flags&ConnectionLaneFlags.Pedestrian)==0)continue;
                var bezier=EntityManager.GetComponentData<Curve>(e).m_Bezier;
                lanes.Add(e);curves.Add(t=>{var p=MathUtils.Position(bezier,t);return new Vector3(p.x,p.y,p.z);});
            }
        }
        // Joins every park to the walk beside it and returns those that are joined.
        List<Entity> JoinParks(Entity root,List<Entity> walks){
            var parks=ParksOf(root);var done=new List<Entity>();
            if(parks.Count==0)return done;
            var old=TiesOf(parks).FindAll(e=>EntityManager.GetComponentData<PierTie>(e).part==ParkTie);
            List<(List<Vector2> outline,List<Entity> lanes,List<Func<float,Vector3>> curves)> beside=null;
            foreach(var zone in parks){
                var tie=old.Find(e=>EntityManager.GetComponentData<Owner>(e).m_Owner==zone&&Holds(e,zone,walks));
                if(tie!=Entity.Null){old.Remove(tie);done.Add(zone);continue;}
                Inner(zone,out var outline,out var lanes,out var curves);
                if(lanes.Count==0)continue;
                if(beside==null){
                    beside=new List<(List<Vector2>,List<Entity>,List<Func<float,Vector3>>)>();
                    foreach(var walk in walks){Inner(walk,out var o,out var l,out var c);beside.Add((o,l,c));}
                }
                foreach(var walk in beside){
                    if(!ParkJoin.Find(walk.outline,outline,walk.curves,curves,out var join))continue;
                    var from=walk.lanes[join.walk];
                    if(!TiePrefab(from,out var prefab))return done;
                    LayParkTie(zone,prefab,from,lanes[join.park],join);
                    done.Add(zone);break;
                }
            }
            foreach(var e in old)EntityManager.AddComponent<Deleted>(e);
            return done;
        }
        // The areas number their lanes anew when they change, then the join would lead somewhere else.
        bool Holds(Entity tie,Entity zone,List<Entity> walks){
            var from=EntityManager.GetComponentData<PierTie>(tie).lane;
            if(!site.Alive(from)||!EntityManager.HasComponent<Owner>(from)||!walks.Contains(EntityManager.GetComponentData<Owner>(from).m_Owner))return false;
            var lane=EntityManager.GetComponentData<Game.Net.Lane>(tie);var way=EntityManager.GetComponentData<Curve>(tie).m_Bezier;
            bool At(Entity e,PathNode node,float3 end){
                if(!node.EqualsIgnoreCurvePos(EntityManager.GetComponentData<Game.Net.Lane>(e).m_MiddleNode))return false;
                return math.distance(MathUtils.Position(EntityManager.GetComponentData<Curve>(e).m_Bezier,node.GetCurvePos()),end)<.05f;
            }
            if(!At(from,lane.m_StartNode,way.a))return false;
            foreach(var sub in EntityManager.GetBuffer<Game.Net.SubLane>(zone,true)){
                var e=sub.m_SubLane;
                if(e!=tie&&site.Alive(e)&&EntityManager.HasComponent<Game.Net.ConnectionLane>(e)&&EntityManager.HasComponent<Curve>(e)&&At(e,lane.m_EndNode,way.d))return true;
            }
            return false;
        }
        void LayParkTie(Entity zone,Entity prefab,Entity from,Entity to,ParkJoin join){
            var e=EntityManager.CreateEntity(EntityManager.GetComponentData<NetLaneArchetypeData>(prefab).m_LaneArchetype);
            EntityManager.SetComponentData(e,new Game.Net.Lane{
                m_StartNode=new PathNode(EntityManager.GetComponentData<Game.Net.Lane>(from).m_MiddleNode,join.from),
                m_MiddleNode=new PathNode(e,(ushort)0),
                m_EndNode=new PathNode(EntityManager.GetComponentData<Game.Net.Lane>(to).m_MiddleNode,join.to)});
            var curve=new Curve{m_Bezier=new Bezier4x3(To(join.a),To(Vector3.Lerp(join.a,join.d,1/3f)),To(Vector3.Lerp(join.a,join.d,2/3f)),To(join.d))};
            curve.m_Length=MathUtils.Length(curve.m_Bezier);
            EntityManager.SetComponentData(e,curve);
            EntityManager.SetComponentData(e,new PrefabRef{m_Prefab=prefab});
            EntityManager.SetComponentData(e,new Game.Net.PedestrianLane{m_Flags=PedestrianLaneFlags.AllowMiddle});
            EntityManager.AddComponentData(e,new Owner(zone));
            EntityManager.AddComponentData(e,new PierTie{part=ParkTie,entry=0,lane=from});
        }
    }
}

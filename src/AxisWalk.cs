using System;
using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using NetNode=Game.Net.Node;
using SubNet=Game.Net.SubNet;

namespace PierBuilder
{
    // Marks nodes and edges the mod laid along the axis of a walkway. It is saved, so after loading they are found again.
    public struct PierWalk : IComponentData, ISerializable
    {
        // The root area of the pier. Null for a node that was left to somebody else's path.
        public Entity pier;
        // The planned place of a node, the game may turn or shift it a little. For an edge x is its height over the land.
        public float3 at;
        public void Serialize<T>(T w) where T:IWriter {w.Write(pier);w.Write(at);}
        public void Deserialize<T>(T r) where T:IReader {r.Read(out pier);r.Read(out at);}
    }

    // A copy of the game's invisible path for walkers. Like the fences it is made before PrefabInitializeSystem runs.
    public partial class PierWalkCatalog : GameSystemBase
    {
        internal const string Source="Invisible Pedestrian Path",Name="PierBuilder_WalkAxis";
        PrefabSystem prefabs;
        EntityQuery paths;
        Entity clone;
        bool failed;
        int waited;
        internal bool Failed=>failed;
        protected override void OnCreate(){
            base.OnCreate();
            prefabs=World.GetOrCreateSystemManaged<PrefabSystem>();
            paths=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<PathwayData>(),ComponentType.ReadOnly<NetData>());
        }
        protected override void OnUpdate(){
            if(failed)return;
            if(clone!=Entity.Null&&EntityManager.Exists(clone)){Tame(clone);return;}
            if(paths.IsEmptyIgnoreFilter)return;
            try{
                if(Find(Name,out clone))return;
                if(!Find(Source,out var entity)){
                    // Prefabs come in several goes.
                    if(++waited==600)PierLog.Warn("no prefab "+Source+", piers keep their walking areas only");
                    return;
                }
                if(!prefabs.TryGetPrefab<PathwayPrefab>(entity,out var source)||source==null||!source.Has<MarkerNet>()||!source.HasPedestrianLanes()){
                    Fail(Source+" is not an invisible path for walkers");return;
                }
                var copy=source.Clone(Name);
                copy.Remove<UIObject>();copy.Remove<Unlockable>();copy.Remove<ObsoleteIdentifiers>();
                if(!prefabs.AddPrefab(copy)||!prefabs.TryGetEntity(copy,out clone))Fail("the copy was not taken");
            }catch(Exception error){Fail(error.Message);}
        }
        void Fail(string why){failed=true;clone=Entity.Null;PierLog.Warn("walkway net unavailable, piers keep their walking areas only: "+why);}
        bool Find(string name,out Entity found){
            found=Entity.Null;
            using(var all=paths.ToEntityArray(Allocator.Temp))
                foreach(var e in all)if(prefabs.GetPrefabName(e)==name){found=e;return true;}
            return false;
        }
        internal bool TryReady(out Entity prefab){
            prefab=clone;
            if(failed||clone==Entity.Null||!EntityManager.Exists(clone)||!EntityManager.HasComponent<NetData>(clone)||!EntityManager.HasComponent<NetGeometryData>(clone))return false;
            var net=EntityManager.GetComponentData<NetData>(clone);
            if(!net.m_NodeArchetype.Valid||!net.m_EdgeArchetype.Valid||net.m_RequiredLayers==Layer.None)return false;
            Tame(clone);return true;
        }
        // The game sets these anew when it initialises the prefab. The net joins nothing by itself, or it would lead past the exits,
        // leaves the land alone, and is a bridge at any height.
        void Tame(Entity prefab){
            if(EntityManager.HasComponent<NetData>(prefab)){
                var net=EntityManager.GetComponentData<NetData>(prefab);
                if(net.m_LocalConnectLayers!=Layer.None){net.m_LocalConnectLayers=Layer.None;EntityManager.SetComponentData(prefab,net);}
            }
            if(EntityManager.HasComponent<LocalConnectData>(prefab)){
                var join=EntityManager.GetComponentData<LocalConnectData>(prefab);
                if(join.m_Layers!=Layer.None||join.m_SearchDistance!=0){join.m_Layers=Layer.None;join.m_SearchDistance=0;EntityManager.SetComponentData(prefab,join);}
            }
            if(EntityManager.HasComponent<NetGeometryData>(prefab)){
                var shape=EntityManager.GetComponentData<NetGeometryData>(prefab);
                var flags=shape.m_Flags&~(GeometryFlags.FlattenTerrain|GeometryFlags.ClipTerrain|GeometryFlags.BlockZone)|GeometryFlags.RequireElevated;
                if(flags!=shape.m_Flags){shape.m_Flags=flags;EntityManager.SetComponentData(prefab,shape);}
            }
        }
    }

    public partial class PierTool
    {
        EntityQuery axisNets;
        PierWalkCatalog axisCatalog;
        bool axisBroken;
        readonly Dictionary<int,int> axisIdle=new Dictionary<int,int>();
        void InitAxis(){
            axisCatalog=World.GetOrCreateSystemManaged<PierWalkCatalog>();
            axisNets=GetEntityQuery(ComponentType.ReadOnly<PierWalk>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.Exclude<Deleted>(),ComponentType.Exclude<Game.Tools.Temp>());
        }
        bool Live(Entity e)=>e!=Entity.Null&&EntityManager.Exists(e)&&!EntityManager.HasComponent<Deleted>(e);
        void Touch(Entity e){if(Live(e)&&!EntityManager.HasComponent<Updated>(e))EntityManager.AddComponent<Updated>(e);}
        // The edges at a node that are not in the given set, a path that only passes by does not count.
        List<Entity> Others(Entity node,HashSet<Entity> own){
            var found=new List<Entity>();
            if(!EntityManager.HasBuffer<ConnectedEdge>(node))return found;
            foreach(var item in EntityManager.GetBuffer<ConnectedEdge>(node,true)){
                if(own.Contains(item.m_Edge)||!Live(item.m_Edge)||!EntityManager.HasComponent<Edge>(item.m_Edge))continue;
                var edge=EntityManager.GetComponentData<Edge>(item.m_Edge);
                if(edge.m_Start==node||edge.m_End==node)found.Add(item.m_Edge);
            }
            return found;
        }
        // What a pier has of its net, and the nodes nobody owns.
        void ReadAxis(Entity root,List<Entity> nodes,List<AxisMatch.Node> places,List<Entity> edges,List<AxisPlan.Edge> spans){
            var all=axisNets.ToEntityArray(Allocator.Temp);
            var own=new HashSet<Entity>();
            foreach(var e in all)if(EntityManager.HasComponent<Edge>(e)&&EntityManager.GetComponentData<PierWalk>(e).pier==root)own.Add(e);
            foreach(var e in all){
                if(!EntityManager.HasComponent<NetNode>(e))continue;
                var mark=EntityManager.GetComponentData<PierWalk>(e);
                bool loose=!Live(mark.pier);
                if(!loose&&mark.pier!=root)continue;
                nodes.Add(e);places.Add(new AxisMatch.Node{at=new Vector3(mark.at.x,mark.at.y,mark.at.z),shared=Others(e,own).Count>0,loose=loose});
            }
            // The game may have merged a node with one of the player's.
            int Index(Entity node){
                int found=nodes.IndexOf(node);
                if(found>=0||!Live(node)||!EntityManager.HasComponent<NetNode>(node))return found;
                var at=EntityManager.GetComponentData<NetNode>(node).m_Position;
                nodes.Add(node);places.Add(new AxisMatch.Node{at=new Vector3(at.x,at.y,at.z),shared=true,foreign=true});
                return nodes.Count-1;
            }
            foreach(var e in own){
                var edge=EntityManager.GetComponentData<Edge>(e);
                edges.Add(e);spans.Add(new AxisPlan.Edge{from=Index(edge.m_Start),to=Index(edge.m_End),over=EntityManager.GetComponentData<PierWalk>(e).at.x});
            }
            all.Dispose();
        }
        // Takes away edges first and then what nobody needs of the nodes. Nodes with somebody else's paths stay for them.
        void DropAxis(Entity root,List<Entity> edges,List<Entity> nodes,List<Entity> shared,List<Entity> needed){
            var gone=new HashSet<Entity>(edges);
            foreach(var e in edges){
                var edge=EntityManager.GetComponentData<Edge>(e);
                EntityManager.AddComponent<Deleted>(e);
                foreach(var node in new[]{edge.m_Start,edge.m_End}){
                    if(!Live(node)||nodes.Contains(node))continue;
                    // One of the player's nodes that only our edges were left at.
                    if(!EntityManager.HasComponent<PierWalk>(node)&&!needed.Contains(node)&&Others(node,gone).Count==0)EntityManager.AddComponent<Deleted>(node);
                    else Stir(node);
                }
            }
            foreach(var e in nodes)EntityManager.AddComponent<Deleted>(e);
            foreach(var e in shared){
                if(EntityManager.HasComponent<Owner>(e))EntityManager.RemoveComponent<Owner>(e);
                var mark=EntityManager.GetComponentData<PierWalk>(e);mark.pier=Entity.Null;EntityManager.SetComponentData(e,mark);
                if(EntityManager.HasBuffer<SubNet>(root)){
                    var buffer=EntityManager.GetBuffer<SubNet>(root);
                    for(int i=buffer.Length-1;i>=0;i--)if(buffer[i].m_SubNet==e)buffer.RemoveAt(i);
                }
                Stir(e);
            }
        }
        // The game counts a crossing anew together with all that leads to it.
        void Stir(Entity node){
            Touch(node);
            foreach(var e in Others(node,new HashSet<Entity>())){
                var edge=EntityManager.GetComponentData<Edge>(e);
                Touch(e);Touch(edge.m_Start);Touch(edge.m_End);
            }
        }
        void ClearAxis(Entity root){
            if(axisNets==default||axisNets.IsEmptyIgnoreFilter)return;
            var nodes=new List<Entity>();var places=new List<AxisMatch.Node>();var edges=new List<Entity>();var spans=new List<AxisPlan.Edge>();
            ReadAxis(root,nodes,places,edges,spans);
            var drop=new List<Entity>();var shared=new List<Entity>();
            for(int i=0;i<nodes.Count;i++)if(!places[i].loose&&!places[i].foreign)(places[i].shared?shared:drop).Add(nodes[i]);
            DropAxis(root,edges,drop,shared,new List<Entity>());
        }
        // Brings the net of a pier in line with its axes. Called only when its areas are in line with its stairs.
        void LayAxis(Pier item,Entity root,List<Link> links,List<Aim> aims){
            if(axisBroken)return;
            // Without the prefab the walking area does all of it, as before.
            if(!axisCatalog.TryReady(out var prefab))return;
            var land=terrain.GetHeightData(true);float height=item.Plan.height;
            var plan=AxisPlan.Of(item.Plan,links,aims,q=>Game.Simulation.TerrainUtils.SampleHeight(ref land,new float3(q.x,height,q.y)));
            if(plan.edges.Count==0&&axisNets.IsEmptyIgnoreFilter)return;
            var nodes=new List<Entity>();var places=new List<AxisMatch.Node>();var edges=new List<Entity>();var spans=new List<AxisPlan.Edge>();
            ReadAxis(root,nodes,places,edges,spans);
            var match=AxisMatch.Of(plan,places,spans);
            if(match.Same){CheckAxis(item.Id,edges);return;}
            var net=EntityManager.GetComponentData<NetData>(prefab);
            // The game writes every new net into this list of its owner without looking whether there is one.
            if(!EntityManager.HasBuffer<SubNet>(root))EntityManager.AddBuffer<SubNet>(root);
            var made=new List<Entity>();
            void Common(Entity e,float over,float3 at){
                EntityManager.SetComponentData(e,new PrefabRef{m_Prefab=prefab});
                if(EntityManager.HasComponent<PseudoRandomSeed>(e))EntityManager.SetComponentData(e,new PseudoRandomSeed((ushort)(e.Index%65534+1)));
                EntityManager.AddComponentData(e,new Elevation(new float2(over,over)));
                EntityManager.AddComponentData(e,new PierWalk{pier=root,at=at});
                EntityManager.AddComponentData(e,new Owner(root));
                Touch(e);
            }
            var ends=new List<Entity>();
            try{
                for(int i=0;i<plan.nodes.Count;i++){
                    if(match.nodes[i]>=0){ends.Add(nodes[match.nodes[i]]);continue;}
                    var at=new float3(plan.nodes[i].x,plan.nodes[i].y,plan.nodes[i].z);
                    var node=EntityManager.CreateEntity(net.m_NodeArchetype);made.Add(node);ends.Add(node);
                    EntityManager.SetComponentData(node,new NetNode{m_Position=at,m_Rotation=quaternion.identity});
                    Common(node,at.y-Game.Simulation.TerrainUtils.SampleHeight(ref land,at),at);
                }
                for(int i=0;i<plan.edges.Count;i++){
                    if(match.edges[i]>=0)continue;
                    var want=plan.edges[i];var a=plan.nodes[want.from];var b=plan.nodes[want.to];
                    var curve=NetUtils.StraightCurve(new float3(a.x,a.y,a.z),new float3(b.x,b.y,b.z));
                    var edge=EntityManager.CreateEntity(net.m_EdgeArchetype);made.Add(edge);
                    EntityManager.SetComponentData(edge,new Edge{m_Start=ends[want.from],m_End=ends[want.to]});
                    EntityManager.SetComponentData(edge,new Curve{m_Bezier=curve,m_Length=Colossal.Mathematics.MathUtils.Length(curve)});
                    Common(edge,want.over,new float3(want.over,0,0));
                }
                // From here on nothing can fail any more. Nodes left by an earlier net and taken again belong to the pier.
                for(int i=0;i<plan.nodes.Count;i++){
                    int from=match.nodes[i];
                    if(from<0)continue;
                    var e=nodes[from];
                    if(places[from].loose&&EntityManager.HasComponent<PierWalk>(e)){
                        EntityManager.SetComponentData(e,new PierWalk{pier=root,at=new float3(plan.nodes[i].x,plan.nodes[i].y,plan.nodes[i].z)});
                        if(EntityManager.HasComponent<Owner>(e))EntityManager.SetComponentData(e,new Owner(root));else EntityManager.AddComponentData(e,new Owner(root));
                        EntityManager.GetBuffer<SubNet>(root).Add(new SubNet(e));
                    }
                    Stir(e);
                }
            }catch(Exception error){
                foreach(var e in made)if(EntityManager.Exists(e))EntityManager.DestroyEntity(e);
                axisBroken=true;PierLog.Error(error);
                PierLog.Warn("walkway nets are off until the next start, walking areas go on working");
                return;
            }
            foreach(int i in match.raise){
                var e=edges[match.edges[i]];float over=plan.edges[i].over;
                EntityManager.SetComponentData(e,new Elevation(new float2(over,over)));
                EntityManager.SetComponentData(e,new PierWalk{pier=root,at=new float3(over,0,0)});
                var edge=EntityManager.GetComponentData<Edge>(e);Touch(e);Touch(edge.m_Start);Touch(edge.m_End);
            }
            DropAxis(root,match.dropEdges.ConvertAll(i=>edges[i]),match.dropNodes.ConvertAll(i=>nodes[i]),match.freeNodes.ConvertAll(i=>nodes[i]),ends);
            axisIdle.Remove(item.Id);
            PierLog.Info($"walkway net of pier {item.Id}: {plan.nodes.Count} nodes, {plan.edges.Count} edges, {made.Count} new, {match.freeNodes.Count} left to other paths");
        }
        // Whether people can walk on the copy is known only when the game has laid its lanes.
        void CheckAxis(int id,List<Entity> edges){
            if(edges.Count==0||axisIdle.TryGetValue(id,out int count)&&count<0)return;
            foreach(var lane in EntityManager.GetBuffer<Game.Net.SubLane>(edges[0],true))
                if(EntityManager.Exists(lane.m_SubLane)&&EntityManager.HasComponent<Game.Net.PedestrianLane>(lane.m_SubLane)){axisIdle[id]=-1;return;}
            axisIdle.TryGetValue(id,out count);axisIdle[id]=++count;
            if(count==Tries)PierLog.Warn("the walkway net of pier "+id+" has no lanes for walkers, the walking area goes on working");
        }
    }
}

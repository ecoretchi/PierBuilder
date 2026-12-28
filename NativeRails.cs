using System;
using System.Collections.Generic;
using Colossal.Mathematics;
using Colossal.Serialization.Entities;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Hidden=Game.Tools.Hidden;
using NetNode=Game.Net.Node;

namespace PierBuilder
{
    public struct PierRailLink : IBufferElementData, ISerializable
    {
        public Entity item;
        public void Serialize<T>(T w) where T:IWriter {w.Write(item);}
        public void Deserialize<T>(T r) where T:IReader {r.Read(out item);}
    }

    [Serializable] internal sealed class RailChoice
    {
        public string id,label,icon;
    }

    public partial class PierTool
    {
        EntityQuery railPrefabs;
        RailChoice[] railChoices;
        void InitRails(){
            railPrefabs=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<FenceData>(),ComponentType.ReadOnly<NetData>());
        }
        internal RailChoice[] RailChoices(){
            if(railChoices!=null)return railChoices;
            var found=new Dictionary<string,RailChoice>();
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            if(railPrefabs==default)InitRails();
            if(catalog!=null){
                var list=railPrefabs.ToEntityArray(Allocator.Temp);
                try{
                    foreach(var entity in list){
                        if(!catalog.TryGetPrefab(entity,out PrefabBase asset)||asset==null)continue;
                        if(!(asset is FencePrefab)||!RailPath.NetworkFence(asset.name))continue;
                        if(asset.GetComponent<PlaceableNet>()==null)continue;
                        found[asset.name]=new RailChoice{id=asset.name,label=RailPath.Label(asset.name),icon=RailPath.Icon(asset.name)};
                    }
                }finally{list.Dispose();}
            }
            var ordered=new List<RailChoice>();
            foreach(var name in RailPath.Preferred)
                if(found.TryGetValue(name,out var choice)){ordered.Add(choice);found.Remove(name);}
            var rest=new List<string>(found.Keys);rest.Sort(StringComparer.Ordinal);
            foreach(var name in rest)ordered.Add(found[name]);
            if(ordered.Count==0)return new[]{new RailChoice{id=RailPath.DefaultFence,label=RailPath.Label(RailPath.DefaultFence),icon=RailPath.Icon(RailPath.DefaultFence)}};
            return railChoices=ordered.ToArray();
        }
        List<PierRailLink> RailLinks(Entity area){
            var result=new List<PierRailLink>();
            if(EntityManager.Exists(area)&&EntityManager.HasBuffer<PierRailLink>(area)){
                var links=EntityManager.GetBuffer<PierRailLink>(area,true);
                for(int i=0;i<links.Length;i++)result.Add(links[i]);
            }
            return result;
        }
        bool RailsLive(Entity area){
            var links=RailLinks(area);
            if(links.Count==0)return false;
            foreach(var link in links)
                if(!EntityManager.Exists(link.item)||EntityManager.HasComponent<Deleted>(link.item))return false;
            return true;
        }
        void ClearRails(Entity area,bool rollback=false){
            foreach(var link in RailLinks(area)){
                if(!EntityManager.Exists(link.item)||EntityManager.HasComponent<Deleted>(link.item))continue;
                if(rollback)EntityManager.DestroyEntity(link.item);
                else EntityManager.AddComponent<Deleted>(link.item);
            }
            if(EntityManager.Exists(area)&&EntityManager.HasBuffer<PierRailLink>(area))
                EntityManager.GetBuffer<PierRailLink>(area).Clear();
        }
        void ShowRails(int id,bool visible){
            if(!surfaces.TryGetValue(id,out var area))return;
            foreach(var link in RailLinks(area)){
                var e=link.item;
                if(!EntityManager.Exists(e)||EntityManager.HasComponent<Deleted>(e))continue;
                if(visible==EntityManager.HasComponent<Hidden>(e)){
                    if(visible)EntityManager.RemoveComponent<Hidden>(e);
                    else EntityManager.AddComponent<Hidden>(e);
                    if(!EntityManager.HasComponent<Updated>(e))EntityManager.AddComponent<Updated>(e);
                }
            }
        }
        bool SpawnRails(Entity area,Plan plan,Style s){
            s.Ensure(plan.points.Count);
            if(!s.rail)return false;
            if(RailsLive(area))return true;
            ClearRails(area,true);
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            var name=string.IsNullOrEmpty(s.railFence)?RailPath.DefaultFence:s.railFence;
            Entity prefab=Entity.Null;
            if(catalog==null||!TryFence(catalog,name,out prefab)){
                foreach(var choice in RailChoices())
                    if(TryFence(catalog,choice.id,out prefab)){name=choice.id;break;}
            }
            if(prefab==Entity.Null){Debug.LogWarning("PierBuilder: missing fence "+name);return false;}
            var created=new List<Entity>();
            try{
                var net=EntityManager.GetComponentData<NetData>(prefab);
                if(!net.m_NodeArchetype.Valid||!net.m_EdgeArchetype.Valid)return false;
                float maxLen=32f;
                if(EntityManager.HasComponent<NetGeometryData>(prefab)){
                    var geo=EntityManager.GetComponentData<NetGeometryData>(prefab);
                    if(geo.m_EdgeLengthRange.max>1f)maxLen=geo.m_EdgeLengthRange.max;
                }
                var border=s.Border(plan.points);
                var nodes=new Dictionary<long,Entity>();
                Entity NodeAt(Vector2 p){
                    long key=((long)Mathf.RoundToInt(p.x*1000)<<32)|(uint)Mathf.RoundToInt(p.y*1000);
                    if(nodes.TryGetValue(key,out var existing))return existing;
                    var position=new float3(p.x,plan.height,p.y);
                    var node=EntityManager.CreateEntity(net.m_NodeArchetype);
                    created.Add(node);
                    EntityManager.SetComponentData(node,new PrefabRef{m_Prefab=prefab});
                    EntityManager.SetComponentData(node,new NetNode{m_Position=position,m_Rotation=quaternion.identity});
                    if(EntityManager.HasComponent<PseudoRandomSeed>(node))
                        EntityManager.SetComponentData(node,new PseudoRandomSeed((ushort)(node.Index%65534+1)));
                    if(!EntityManager.HasComponent<Updated>(node))EntityManager.AddComponent<Updated>(node);
                    nodes[key]=node;return node;
                }
                void Edge(Vector2 a,Vector2 b){
                    var start=NodeAt(a);var end=NodeAt(b);
                    var pa=new float3(a.x,plan.height,a.y);var pb=new float3(b.x,plan.height,b.y);
                    var bezier=NetUtils.StraightCurve(pa,pb);
                    var edge=EntityManager.CreateEntity(net.m_EdgeArchetype);
                    created.Add(edge);
                    EntityManager.SetComponentData(edge,new PrefabRef{m_Prefab=prefab});
                    EntityManager.SetComponentData(edge,new Edge{m_Start=start,m_End=end});
                    EntityManager.SetComponentData(edge,new Curve{m_Bezier=bezier,m_Length=math.distance(pa,pb)});
                    var heights=terrain.GetHeightData(true);
                    float g0=Game.Simulation.TerrainUtils.SampleHeight(ref heights,pa);
                    float g1=Game.Simulation.TerrainUtils.SampleHeight(ref heights,pb);
                    if(!EntityManager.HasComponent<Game.Net.Elevation>(edge))EntityManager.AddComponent<Game.Net.Elevation>(edge);
                    EntityManager.SetComponentData(edge,new Game.Net.Elevation(new float2(plan.height-g0,plan.height-g1)));
                    if(EntityManager.HasComponent<PseudoRandomSeed>(edge))
                        EntityManager.SetComponentData(edge,new PseudoRandomSeed((ushort)(edge.Index%65534+1)));
                    if(!EntityManager.HasComponent<Updated>(edge))EntityManager.AddComponent<Updated>(edge);
                    if(!EntityManager.HasComponent<Updated>(start))EntityManager.AddComponent<Updated>(start);
                    if(!EntityManager.HasComponent<Updated>(end))EntityManager.AddComponent<Updated>(end);
                }
                int edges=0;
                foreach(var run in RailPath.Runs(border,s)){
                    for(int i=0;i<run.Count-1;i++){
                        var a=run[i];var b=run[i+1];
                        float length=(b-a).magnitude;
                        if(length<.4f)continue;
                        int parts=Math.Max(1,(int)Math.Ceiling(length/maxLen));
                        var prev=a;
                        for(int k=1;k<=parts;k++){
                            var next=k==parts?b:a+(b-a)*(k/(float)parts);
                            Edge(prev,next);prev=next;edges++;
                        }
                    }
                }
                if(edges==0){ClearCreated(created);return false;}
                if(!EntityManager.HasBuffer<PierRailLink>(area))EntityManager.AddBuffer<PierRailLink>(area);
                var links=EntityManager.GetBuffer<PierRailLink>(area);
                links.Clear();
                foreach(var item in created)links.Add(new PierRailLink{item=item});
                return true;
            }catch(Exception ex){
                ClearCreated(created);
                if(EntityManager.Exists(area)&&EntityManager.HasBuffer<PierRailLink>(area))
                    EntityManager.GetBuffer<PierRailLink>(area).Clear();
                Debug.LogWarning("PierBuilder: fence fallback: "+ex.Message);
                return false;
            }
        }
        bool TryFence(PrefabSystem catalog,string name,out Entity prefab){
            prefab=Entity.Null;
            if(catalog==null||string.IsNullOrEmpty(name))return false;
            if(!catalog.TryGetPrefab(new PrefabID(nameof(FencePrefab),name),out var asset)||asset==null)return false;
            if(!catalog.TryGetEntity(asset,out prefab)||!EntityManager.HasComponent<NetData>(prefab)){prefab=Entity.Null;return false;}
            return true;
        }
        void ClearCreated(List<Entity> created){
            foreach(var item in created)
                if(EntityManager.Exists(item))EntityManager.DestroyEntity(item);
            created.Clear();
        }
    }
}

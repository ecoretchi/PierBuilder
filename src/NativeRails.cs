using System;
using System.Collections.Generic;
using Colossal.Mathematics;
using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Game.Rendering;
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
        public bool channels;
    }

    // Clone fence prefabs in PrefabUpdate before PrefabInitializeSystem.
    // PrefabSystem runs PrefabUpdate at the start of MainLoop; ToolUpdate and UIUpdate
    // come later, and CleanUpSystem then strips Created. A clone added from the tool
    // never reaches LateInitialize, so NetData archetypes stay invalid.
    public partial class PierFenceCatalog : GameSystemBase
    {
        PrefabSystem prefabs;
        EntityQuery sources,nets;
        readonly Dictionary<string,Entity> clones=new Dictionary<string,Entity>();
        readonly HashSet<string> failed=new HashSet<string>();
        int registered=-1;
        bool logged,loggedEmpty;
        internal int Registered=>registered;
        protected override void OnCreate(){
            base.OnCreate();
            prefabs=World.GetOrCreateSystemManaged<PrefabSystem>();
            sources=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<FenceData>(),ComponentType.ReadOnly<NetData>());
            nets=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<NetData>());
            PierLog.Info("fence catalog created");
        }
        protected override void OnUpdate(){
            if(sources.IsEmptyIgnoreFilter&&nets.IsEmptyIgnoreFilter)return;
            try{
                var found=Collect();
                if(found.Count==0){
                    if(!loggedEmpty){loggedEmpty=true;PierLog.Warn("no fence prefabs");}
                    return;
                }
                foreach(var name in found)Ensure(name);
                if(registered<0){
                    registered=UnityEngine.Time.frameCount;
                    PierLog.Info("fence clones "+clones.Count+"/"+found.Count);
                }
            }catch(Exception error){
                if(!logged){logged=true;PierLog.Error(error);}
            }
        }
        List<string> Collect(){
            var found=new List<string>();
            Collect(sources,found);
            Collect(nets,found);
            return found;
        }
        void Collect(EntityQuery query,List<string> found){
            if(query==default||query.IsEmptyIgnoreFilter)return;
            using(var assets=query.ToEntityArray(Allocator.Temp)){
                foreach(var entity in assets){
                    string name=prefabs.GetPrefabName(entity);
                    if(name.StartsWith("PierBuilder_",StringComparison.Ordinal)||!RailPath.NetworkFence(name)||found.Contains(name))continue;
                    found.Add(name);
                }
            }
        }
        internal bool TryReady(string name,out Entity prefab){
            prefab=Entity.Null;
            if(string.IsNullOrEmpty(name)||registered<0)return false;
            if(!clones.TryGetValue(name,out prefab)||!EntityManager.Exists(prefab)||!EntityManager.HasComponent<NetData>(prefab)
                ||!EntityManager.HasComponent<NetGeometryData>(prefab)){prefab=Entity.Null;return false;}
            ClearTerrainFlags(prefab);
            var net=EntityManager.GetComponentData<NetData>(prefab);
            if(!net.m_NodeArchetype.Valid||!net.m_EdgeArchetype.Valid){prefab=Entity.Null;return false;}
            return true;
        }
        void Ensure(string name){
            if(TryReady(name,out _))return;
            if(failed.Contains(name))return;
            string id="PierBuilder_"+name;
            if(FindNamed(id,out var existing)){clones[name]=existing;return;}
            if(!FindNamed(name,out var sourceEntity)||!prefabs.TryGetPrefab<PrefabBase>(sourceEntity,out var source)||source==null)return;
            try{
                var clone=source.Clone(id);
                clone.Remove<UIObject>();clone.Remove<Unlockable>();clone.Remove<ObsoleteIdentifiers>();
                if(!prefabs.AddPrefab(clone)){
                    failed.Add(name);
                    PierLog.Warn("fence clone unavailable "+name);
                    return;
                }
                if(prefabs.TryGetEntity(clone,out var ready))clones[name]=ready;
            }catch(Exception ex){
                failed.Add(name);
                PierLog.Warn("fence clone "+name+": "+ex.Message);
            }
        }
        bool FindNamed(string name,out Entity prefab){
            return FindNamed(sources,name,out prefab)||FindNamed(nets,name,out prefab);
        }
        bool FindNamed(EntityQuery query,string name,out Entity prefab){
            prefab=Entity.Null;
            if(query==default)return false;
            var list=query.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in list){
                    if(prefabs.GetPrefabName(entity)!=name)continue;
                    prefab=entity;return true;
                }
            }finally{list.Dispose();}
            return false;
        }
        void ClearTerrainFlags(Entity prefab){
            if(!EntityManager.HasComponent<NetGeometryData>(prefab))return;
            var geo=EntityManager.GetComponentData<NetGeometryData>(prefab);
            var clear=GeometryFlags.FlattenTerrain|GeometryFlags.ClipTerrain;
            if((geo.m_Flags&clear)==0)return;
            geo.m_Flags&=~clear;
            EntityManager.SetComponentData(prefab,geo);
        }
    }

    public partial class PierTool
    {
        EntityQuery railPrefabs,netPrefabs,previewFences;
        RailChoice[] railChoices;
        readonly HashSet<string> missingFences=new HashSet<string>();
        bool spawningPreview;
        void InitRails(){
            railPrefabs=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<FenceData>(),ComponentType.ReadOnly<NetData>());
            netPrefabs=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<NetData>());
            previewFences=GetEntityQuery(ComponentType.ReadOnly<Game.Tools.Temp>(),ComponentType.ReadOnly<PrefabRef>(),ComponentType.Exclude<Deleted>());
        }
        void CollectFences(PrefabSystem catalog,EntityQuery query,Dictionary<string,RailChoice> found){
            if(catalog==null||query==default)return;
            var list=query.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in list){
                    string name=catalog.GetPrefabName(entity);
                    if(name.StartsWith("PierBuilder_",StringComparison.Ordinal)||!RailPath.NetworkFence(name)||found.ContainsKey(name))continue;
                    if(!EntityManager.HasComponent<NetData>(entity))continue;
                    found[name]=new RailChoice{id=name,label=RailPath.Label(name),icon=RailPath.Icon(name),channels=FenceHasChannel(catalog,entity)};
                }
            }finally{list.Dispose();}
        }
        bool FenceHasChannel(PrefabSystem catalog,Entity prefab){
            if(catalog==null||prefab==Entity.Null||!EntityManager.Exists(prefab))return false;
            if(EntityManager.HasComponent<NetCustomColorData>(prefab))return true;
            if(MeshHasChannel(catalog,prefab,new HashSet<Entity>(),0))return true;
            string name=catalog.GetPrefabName(prefab);
            if(string.IsNullOrEmpty(name)||!name.StartsWith("PierBuilder_",StringComparison.Ordinal))return false;
            return TryFence(catalog,name.Substring("PierBuilder_".Length),out var source)&&source!=prefab&&FenceHasChannel(catalog,source);
        }
        bool MeshHasChannel(PrefabSystem catalog,Entity entity,HashSet<Entity> seen,int depth){
            if(entity==Entity.Null||depth>6||!seen.Add(entity)||!EntityManager.Exists(entity))return false;
            if(catalog.TryGetPrefab<PrefabBase>(entity,out var asset)&&asset!=null&&asset.TryGet(out ColorProperties colors)&&colors!=null){
                for(sbyte channel=0;channel<3;channel++)if(colors.CanBeModifiedByExternal(channel))return true;
            }
            if(catalog.TryGetPrefab<NetLaneGeometryPrefab>(entity,out var lane)&&lane!=null&&lane.m_Meshes!=null){
                foreach(var mesh in lane.m_Meshes){
                    if(mesh?.m_Mesh==null||!mesh.m_Mesh.TryGet(out ColorProperties meshColors)||meshColors==null)continue;
                    for(sbyte channel=0;channel<3;channel++)if(meshColors.CanBeModifiedByExternal(channel))return true;
                }
            }
            if(EntityManager.HasBuffer<NetGeometrySection>(entity)){
                var sections=EntityManager.GetBuffer<NetGeometrySection>(entity,true);
                for(int i=0;i<sections.Length;i++)if(MeshHasChannel(catalog,sections[i].m_Section,seen,depth+1))return true;
            }
            if(EntityManager.HasBuffer<NetSectionPiece>(entity)){
                var pieces=EntityManager.GetBuffer<NetSectionPiece>(entity,true);
                for(int i=0;i<pieces.Length;i++)if(MeshHasChannel(catalog,pieces[i].m_Piece,seen,depth+1))return true;
            }
            return false;
        }
        void RefreshRailChannels(RailChoice[] choices){
            if(choices==null)return;
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            foreach(var choice in choices){
                if(choice==null||RailPath.CustomFenceType(choice.id))continue;
                if(TryFence(catalog,choice.id,out var prefab))choice.channels=FenceHasChannel(catalog,prefab);
            }
        }
        internal RailChoice[] RailChoices(){
            if(railChoices!=null){RefreshRailChannels(railChoices);return railChoices;}
            var found=new Dictionary<string,RailChoice>();
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            if(railPrefabs==default)InitRails();
            CollectFences(catalog,railPrefabs,found);
            if(found.Count==0)CollectFences(catalog,netPrefabs,found);
            var ordered=new List<RailChoice>();
            foreach(var id in RailPath.CustomFences)ordered.Add(new RailChoice{id=id,label=RailPath.Label(id),icon=RailPath.Icon(id)});
            int custom=ordered.Count;
            foreach(var name in RailPath.Preferred)
                if(found.TryGetValue(name,out var choice)){ordered.Add(choice);found.Remove(name);}
            var rest=new List<string>(found.Keys);rest.Sort(StringComparer.Ordinal);
            foreach(var name in rest)ordered.Add(found[name]);
            if(ordered.Count==custom){
                var fallback=new RailChoice{id=RailPath.DefaultFence,label=RailPath.Label(RailPath.DefaultFence),icon=RailPath.Icon(RailPath.DefaultFence)};
                if(TryFence(catalog,fallback.id,out var prefab))fallback.channels=FenceHasChannel(catalog,prefab);
                ordered.Add(fallback);
                return ordered.ToArray();
            }
            railChoices=ordered.ToArray();
            return railChoices;
        }
        bool PierFencesReady(){
            var fences=World.GetOrCreateSystemManaged<PierFenceCatalog>();
            if(fences==null||fences.Registered<0)return false;
            if(UnityEngine.Time.frameCount-fences.Registered<4)return false;
            RailChoices();
            return true;
        }
        bool TryPierFence(PrefabSystem catalog,string name,out Entity prefab){
            prefab=Entity.Null;
            var fences=World.GetOrCreateSystemManaged<PierFenceCatalog>();
            return fences!=null&&fences.TryReady(name,out prefab);
        }
        bool RailsFlatten(Entity area){
            foreach(var link in RailLinks(area)){
                if(!EntityManager.Exists(link.item)||!EntityManager.HasComponent<PrefabRef>(link.item))continue;
                var prefab=EntityManager.GetComponentData<PrefabRef>(link.item).m_Prefab;
                if(!EntityManager.HasComponent<NetGeometryData>(prefab))continue;
                var flags=EntityManager.GetComponentData<NetGeometryData>(prefab).m_Flags;
                if((flags&(GeometryFlags.FlattenTerrain|GeometryFlags.ClipTerrain))!=0)return true;
            }
            return false;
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
        bool RailsUse(Entity area,Entity prefab){
            foreach(var link in RailLinks(area)){
                if(!EntityManager.Exists(link.item)||!EntityManager.HasComponent<PrefabRef>(link.item))return false;
                if(EntityManager.GetComponentData<PrefabRef>(link.item).m_Prefab!=prefab)return false;
            }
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
        bool SpawnRails(Entity area,Plan plan){
            plan.Ensure();
            bool any=false;
            foreach(var part in plan.parts)if(part.style.rail&&!RailPath.CustomFenceType(part.style.railFence))any=true;
            if(!any){if(RailsLive(area))ClearRails(area,true);return false;}
            return SpawnRails(area,plan,plan.parts[0].style);
        }
        bool SpawnRails(Entity area,Plan plan,Style s){
            plan.Ensure();
            s=plan.parts[0].style;
            s.Ensure(plan.points.Count);
            if(!s.rail){
                bool network=false;
                foreach(var part in plan.parts)if(part.style.rail&&!RailPath.CustomFenceType(part.style.railFence))network=true;
                if(!network)return false;
            }
            var name=string.IsNullOrEmpty(s.railFence)?RailPath.DefaultFence:s.railFence;
            if(RailPath.CustomFenceType(name)){
                name=RailPath.DefaultFence;
                foreach(var part in plan.parts)if(part.style.rail&&!RailPath.CustomFenceType(part.style.railFence)){name=part.style.railFence;break;}
            }
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            Entity prefab=Entity.Null;
            if(catalog==null||!TryPierFence(catalog,name,out prefab)){
                foreach(var choice in RailChoices())
                    if(!RailPath.CustomFenceType(choice.id)&&TryPierFence(catalog,choice.id,out prefab)){name=choice.id;break;}
            }
            if(prefab==Entity.Null){
                var fences=World.GetOrCreateSystemManaged<PierFenceCatalog>();
                if(fences==null){
                    if(missingFences.Add(name))PierLog.Warn("missing fence catalog "+name);
                }else if(fences.Registered<0){
                    if(missingFences.Add("catalog"))PierLog.Warn("fence catalog not ready");
                }else if(UnityEngine.Time.frameCount-fences.Registered>=4&&missingFences.Add(name))
                    PierLog.Warn("missing fence "+name);
                return false;
            }
            if(RailsLive(area)&&!RailsFlatten(area)&&RailsUse(area,prefab)&&PaintRails(area,plan,prefab))return true;
            ClearRails(area,true);
            var created=new List<Entity>();
            try{
                var net=EntityManager.GetComponentData<NetData>(prefab);
                if(!net.m_NodeArchetype.Valid||!net.m_EdgeArchetype.Valid)return false;
                float maxLen=32f;
                if(EntityManager.HasComponent<NetGeometryData>(prefab)){
                    var geo=EntityManager.GetComponentData<NetGeometryData>(prefab);
                    if(geo.m_EdgeLengthRange.max>1f)maxLen=geo.m_EdgeLengthRange.max;
                }
                var nodes=new Dictionary<long,Entity>();
                Style railLook=s;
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
                    if(spawningPreview)MarkPreviewTemp(node);
                    PaintRail(node,railLook,prefab);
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
                    if(spawningPreview)MarkPreviewTemp(edge);
                    PaintRail(edge,railLook,prefab);
                }
                int edges=0;
                var rings=new List<List<Vector2>>();
                foreach(var part in plan.parts)rings.Add(part.points);
                for(int partIndex=0;partIndex<plan.parts.Count;partIndex++){
                    var part=plan.parts[partIndex];
                    if(!part.style.rail||RailPath.CustomFenceType(part.style.railFence))continue;
                    railLook=part.style;
                    var border=part.style.Border(part.points);
                    var others=new List<List<Vector2>>();
                    for(int j=0;j<rings.Count;j++)if(j!=partIndex)others.Add(rings[j]);
                    var cuts=Join.Cuts(part.points,border,others);
                    foreach(var run in RailPath.Runs(border,part.style,cuts)){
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
                PierLog.Warn("fence fallback: "+ex.Message);
                return false;
            }
        }
        bool TryFence(PrefabSystem catalog,string name,out Entity prefab){
            prefab=Entity.Null;
            if(catalog==null||string.IsNullOrEmpty(name))return false;
            if(catalog.TryGetPrefab(new PrefabID(nameof(FencePrefab),name),out var asset)&&asset!=null
                &&catalog.TryGetEntity(asset,out prefab)&&EntityManager.HasComponent<NetData>(prefab))return true;
            prefab=Entity.Null;
            if(railPrefabs==default)InitRails();
            if(FindFence(catalog,railPrefabs,name,out prefab)||FindFence(catalog,netPrefabs,name,out prefab))return true;
            prefab=Entity.Null;return false;
        }
        bool FindFence(PrefabSystem catalog,EntityQuery query,string name,out Entity prefab){
            prefab=Entity.Null;
            if(catalog==null||query==default)return false;
            var list=query.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in list){
                    if(catalog.GetPrefabName(entity)!=name||!EntityManager.HasComponent<NetData>(entity))continue;
                    prefab=entity;return true;
                }
            }finally{list.Dispose();}
            return false;
        }
        Entity previewRails;
        string railPreviewKey;
        internal bool PreviewRailsLive()=>previewRails!=Entity.Null&&RailsLive(previewRails);
        bool ShowPreviewRails(Plan plan){
            plan.Ensure();
            bool network=false;
            foreach(var part in plan.parts)if(part.points.Count>=3&&part.style.rail&&part.style.Error(part.points)==null&&!RailPath.CustomFenceType(part.style.railFence))network=true;
            if(!network){ClearPreviewRails();return false;}
            string key=PreviewKey(plan);
            if(key==railPreviewKey&&RailsLive(previewRails)){PaintRails(previewRails,plan,Entity.Null);return true;}
            ClearPreviewRails();
            previewRails=EntityManager.CreateEntity();
            EntityManager.AddBuffer<PierRailLink>(previewRails);
            spawningPreview=true;
            bool spawned;
            try{spawned=SpawnRails(previewRails,plan);}
            finally{spawningPreview=false;}
            if(!spawned){
                if(missingFences.Add("preview"))PierLog.Warn("prefab rails preview failed "+style.railFence);
                ClearPreviewRails();return false;
            }
            MarkPreviewTemp(previewRails);
            railPreviewKey=key;
            return true;
        }
        bool PreviewUses(string name){
            if(!TryPierFence(World.GetExistingSystemManaged<PrefabSystem>(),name,out var prefab))return false;
            return RailsUse(previewRails,prefab);
        }
        void ClearPreviewRails(){
            if(previewRails!=Entity.Null&&EntityManager.Exists(previewRails)){
                foreach(var link in RailLinks(previewRails))RetirePreviewRail(link.item);
                if(EntityManager.HasBuffer<PierRailLink>(previewRails))EntityManager.GetBuffer<PierRailLink>(previewRails).Clear();
                EntityManager.DestroyEntity(previewRails);
            }
            previewRails=Entity.Null;railPreviewKey=null;
            SweepPreviewRails();
        }
        void RetirePreviewRail(Entity item){
            if(item==Entity.Null||!EntityManager.Exists(item)||EntityManager.HasComponent<Deleted>(item))return;
            if(EntityManager.HasComponent<Edge>(item)){
                var edge=EntityManager.GetComponentData<Edge>(item);
                TouchRailNode(edge.m_Start);TouchRailNode(edge.m_End);
            }
            EntityManager.AddComponent<Deleted>(item);
            if(!EntityManager.HasComponent<Updated>(item))EntityManager.AddComponent<Updated>(item);
        }
        void TouchRailNode(Entity node){
            if(node==Entity.Null||!EntityManager.Exists(node)||EntityManager.HasComponent<Deleted>(node))return;
            if(!EntityManager.HasComponent<Updated>(node))EntityManager.AddComponent<Updated>(node);
        }
        void SweepPreviewRails(){
            if(previewFences==default)return;
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            if(catalog==null)return;
            var list=previewFences.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in list){
                    if(!EntityManager.HasComponent<Edge>(entity)&&!EntityManager.HasComponent<NetNode>(entity))continue;
                    var prefab=EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
                    string name=catalog.GetPrefabName(prefab);
                    if(string.IsNullOrEmpty(name)||!name.StartsWith("PierBuilder_",StringComparison.Ordinal))continue;
                    RetirePreviewRail(entity);
                }
            }finally{list.Dispose();}
        }
        void MarkPreviewTemp(Entity entity){
            if(entity==Entity.Null||!EntityManager.Exists(entity))return;
            var temp=new Game.Tools.Temp{m_Original=Entity.Null,m_Flags=Game.Tools.TempFlags.Create};
            if(EntityManager.HasComponent<Game.Tools.Temp>(entity))EntityManager.SetComponentData(entity,temp);
            else EntityManager.AddComponentData(entity,temp);
        }
        internal void RefreshRailColors(){
            foreach(var pair in surfaces){
                if(!EntityManager.Exists(pair.Value)||!RailsLive(pair.Value))continue;
                Pier item=null;
                foreach(var pier in store.Items)if(pier.Id==pair.Key){item=pier;break;}
                if(item?.Plan!=null)PaintRails(pair.Value,item.Plan,Entity.Null);
            }
            if(previewRails!=Entity.Null&&RailsLive(previewRails))PaintRails(previewRails,LivePlan(true),Entity.Null);
        }
        bool PaintRails(Entity area,Plan plan,Entity prefab){
            if(plan==null||!RailsLive(area))return false;
            plan.Ensure();
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            if(prefab==Entity.Null){
                foreach(var link in RailLinks(area)){
                    if(!EntityManager.Exists(link.item)||!EntityManager.HasComponent<PrefabRef>(link.item))continue;
                    prefab=EntityManager.GetComponentData<PrefabRef>(link.item).m_Prefab;break;
                }
            }
            if(prefab==Entity.Null||!FenceHasChannel(catalog,prefab)){
                foreach(var link in RailLinks(area))ClearRailColor(link.item);
                return true;
            }
            var links=RailLinks(area);
            int index=0;
            var nodes=new HashSet<long>();
            bool Take(Style look){
                if(index>=links.Count)return false;
                PaintRail(links[index++].item,look,prefab);
                return true;
            }
            float maxLen=32f;
            if(EntityManager.HasComponent<NetGeometryData>(prefab)){
                var geo=EntityManager.GetComponentData<NetGeometryData>(prefab);
                if(geo.m_EdgeLengthRange.max>1f)maxLen=geo.m_EdgeLengthRange.max;
            }
            var rings=new List<List<Vector2>>();
            foreach(var part in plan.parts)rings.Add(part.points);
            for(int partIndex=0;partIndex<plan.parts.Count;partIndex++){
                var part=plan.parts[partIndex];
                if(!part.style.rail||RailPath.CustomFenceType(part.style.railFence))continue;
                var border=part.style.Border(part.points);
                var others=new List<List<Vector2>>();
                for(int j=0;j<rings.Count;j++)if(j!=partIndex)others.Add(rings[j]);
                var cuts=Join.Cuts(part.points,border,others);
                foreach(var run in RailPath.Runs(border,part.style,cuts)){
                    for(int i=0;i<run.Count-1;i++){
                        var a=run[i];var b=run[i+1];
                        float length=(b-a).magnitude;
                        if(length<.4f)continue;
                        int steps=Math.Max(1,(int)Math.Ceiling(length/maxLen));
                        var prev=a;
                        for(int k=1;k<=steps;k++){
                            var next=k==steps?b:a+(b-a)*(k/(float)steps);
                            long start=((long)Mathf.RoundToInt(prev.x*1000)<<32)|(uint)Mathf.RoundToInt(prev.y*1000);
                            long end=((long)Mathf.RoundToInt(next.x*1000)<<32)|(uint)Mathf.RoundToInt(next.y*1000);
                            if(nodes.Add(start)&&!Take(part.style))return false;
                            if(nodes.Add(end)&&!Take(part.style))return false;
                            if(!Take(part.style))return false;
                            prev=next;
                        }
                    }
                }
            }
            return index==links.Count;
        }
        void PaintRail(Entity item,Style look,Entity prefab){
            if(item==Entity.Null||!EntityManager.Exists(item)||look==null)return;
            look.Ensure();
            var catalog=World.GetExistingSystemManaged<PrefabSystem>();
            if(!FenceHasChannel(catalog,prefab)||!look.railColorSet){ClearRailColor(item);return;}
            var color=(Color)Style.Tint(look.railColor);
            var set=new ColorSet{m_Channel0=color,m_Channel1=color,m_Channel2=color};
            if(EntityManager.HasComponent<NetCustomColorData>(prefab)||FenceHasChannel(catalog,prefab)){
                var variation=new NetCustomColorVariation{m_ColorSet=set};
                if(EntityManager.HasComponent<NetCustomColorVariation>(item))EntityManager.SetComponentData(item,variation);
                else EntityManager.AddComponentData(item,variation);
            }
            PaintLanes(item,set,true);
            TouchRailColor(item);
        }
        void ClearRailColor(Entity item){
            if(item==Entity.Null||!EntityManager.Exists(item))return;
            if(EntityManager.HasComponent<NetCustomColorVariation>(item))EntityManager.RemoveComponent<NetCustomColorVariation>(item);
            PaintLanes(item,default,false);
            TouchRailColor(item);
        }
        void PaintLanes(Entity owner,ColorSet set,bool custom){
            if(!EntityManager.HasBuffer<Game.Net.SubLane>(owner))return;
            var lanes=EntityManager.GetBuffer<Game.Net.SubLane>(owner,true);
            for(int i=0;i<lanes.Length;i++){
                var lane=lanes[i].m_SubLane;
                if(lane==Entity.Null||!EntityManager.Exists(lane)||!EntityManager.HasBuffer<CustomMeshColor>(lane))continue;
                var buffer=EntityManager.GetBuffer<CustomMeshColor>(lane);
                if(custom){
                    var color=new CustomMeshColor{m_ColorSet=set};
                    if(buffer.Length==0)buffer.Add(color);else buffer[0]=color;
                    EntityManager.SetComponentEnabled<CustomMeshColor>(lane,true);
                }else if(EntityManager.HasComponent<CustomMeshColor>(lane))EntityManager.SetComponentEnabled<CustomMeshColor>(lane,false);
                TouchRailColor(lane);
            }
        }
        void TouchRailColor(Entity item){
            if(item==Entity.Null||!EntityManager.Exists(item))return;
            if(!EntityManager.HasComponent<Updated>(item))EntityManager.AddComponent<Updated>(item);
            if(!EntityManager.HasComponent<BatchesUpdated>(item))EntityManager.AddComponent<BatchesUpdated>(item);
        }
        string PreviewKey(Plan plan){
            var text=new System.Text.StringBuilder();
            text.Append(Mathf.RoundToInt(plan.height*20));
            foreach(var part in plan.parts){
                var look=part.style;
                text.Append('|').Append(look.railFence).Append('|')
                    .Append(Mathf.RoundToInt(look.rim*100)).Append('|').Append(Mathf.RoundToInt(look.entryWidth*10))
                    .Append('|').Append(look.openEntry?1:0);
                look.Ensure(part.points.Count);
                foreach(var entry in look.entries)text.Append('|').Append(entry.edge).Append(':').Append(Mathf.RoundToInt(entry.t*100));
                foreach(var point in part.points)text.Append('|').Append(Mathf.RoundToInt(point.x*20)).Append(',').Append(Mathf.RoundToInt(point.y*20));
            }
            return text.ToString();
        }
        void ClearCreated(List<Entity> created){
            foreach(var item in created)
                if(EntityManager.Exists(item))EntityManager.DestroyEntity(item);
            created.Clear();
        }
    }
}

using Colossal.Serialization.Entities;
using Game.Common;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;
using Area=Game.Areas.Area;
using Node=Game.Areas.Node;

namespace PierBuilder
{
    // Keep the visible deck and its game-owned navigation area in the same save.
    public struct PierRecord : IComponentData, ISerializable
    {
        public FixedString4096Bytes data;
        public void Serialize<T>(T writer) where T:IWriter=>writer.Write(data.ToString());
        public void Deserialize<T>(T reader) where T:IReader{
            reader.Read(out string json);
            data=json!=null&&json.Length<4000?new FixedString4096Bytes(json):new FixedString4096Bytes("blob");
        }
    }
    public struct PierZoneLink : IBufferElementData, ISerializable
    {
        public Entity zone;
        public bool park;
        public void Serialize<T>(T w) where T:IWriter {w.Write(zone);w.Write(park);}
        public void Deserialize<T>(T r) where T:IReader {r.Read(out zone);r.Read(out park);}
    }
    public struct PierBlob : IBufferElementData, ISerializable
    {
        public FixedString512Bytes text;
        public void Serialize<T>(T w) where T:IWriter=>w.Write(text.ToString());
        public void Deserialize<T>(T r) where T:IReader{r.Read(out string s);text=new FixedString512Bytes(s??"");}
    }
    internal sealed class SavedPart
    {
        public float[] coordinates;
        public Style style;
        public float[] axis;
        public float pathWidth;
    }
    internal sealed class SavedDeck
    {
        public int version;
        public float height;
        public float[] coordinates;
        public Style style;
        public SavedPart[] parts;
        internal static string Json(Plan p,Style s){
            p.Ensure();
            var save=new SavedDeck{version=2,height=p.height,style=s??p.parts[0].style,parts=new SavedPart[p.parts.Count]};
            save.coordinates=Pack(p.parts[0].points);
            for(int n=0;n<p.parts.Count;n++){
                var part=p.parts[n];
                part.style.Ensure(part.points.Count);
                save.parts[n]=new SavedPart{coordinates=Pack(part.points),style=part.style,axis=Pack(part.axis),pathWidth=part.pathWidth};
            }
            return JsonConvert.SerializeObject(save);
        }
        internal static PierRecord Capture(Plan p,Style s){
            string json=Json(p,s);
            return new PierRecord{data=new FixedString4096Bytes(json.Length<4000?json:"blob")};
        }
        static float[] Pack(List<Vector2> points){
            if(points==null)return new float[0];
            var data=new float[points.Count*2];
            for(int i=0;i<points.Count;i++){data[2*i]=points[i].x;data[2*i+1]=points[i].y;}
            return data;
        }
        static List<Vector2> Unpack(float[] coordinates,int limit){
            var points=new List<Vector2>();
            if(coordinates==null||coordinates.Length>limit||coordinates.Length%2!=0)return null;
            for(int i=0;i<coordinates.Length;i+=2)points.Add(new Vector2(coordinates[i],coordinates[i+1]));
            return points;
        }
        internal Plan Read(){
            var plan=new Plan{height=height,parts=new List<Part>()};
            if(parts!=null&&parts.Length>0){
                foreach(var saved in parts){
                    var points=Unpack(saved?.coordinates,EdgePick.Limit*2);
                    if(points==null||saved.style==null)return null;
                    saved.style.Ensure(points.Count);
                    if(saved.style.Error(points)!=null)return null;
                    var axis=Unpack(saved.axis,EdgePick.Limit*2)??new List<Vector2>();
                    plan.parts.Add(new Part{points=points,style=saved.style,axis=axis,pathWidth=saved.pathWidth});
                }
                return plan;
            }
            var legacy=Unpack(coordinates,EdgePick.Limit*2);
            if(legacy==null)return null;
            plan.points=legacy;
            style?.Ensure(plan.points.Count);
            if(style==null||style.Error(plan.points)!=null)return null;
            plan.parts[0].style=style;
            return plan;
        }
    }

    public partial class PierTool
    {
        EntityQuery savedAreas;
        readonly Dictionary<int,Entity> surfaces=new Dictionary<int,Entity>();
        readonly Dictionary<Entity,List<Entity>> extraAreas=new Dictionary<Entity,List<Entity>>();
        void FillArea(Entity area,Entity prefab,List<Vector2> outline,float height,bool park=false){
            if(!EntityManager.HasComponent<Game.Areas.Space>(area)||(!park&&!EntityManager.HasBuffer<Game.Net.SubLane>(area))
                ||!EntityManager.HasBuffer<Node>(area)||!EntityManager.HasBuffer<Game.Areas.Triangle>(area))
                throw new System.InvalidOperationException("Space lacks required geometry");
            if(!EntityManager.HasComponent<PrefabRef>(area))EntityManager.AddComponent<PrefabRef>(area);
            EntityManager.SetComponentData(area,new PrefabRef{m_Prefab=prefab});
            EntityManager.SetComponentData(area,new Area(Game.Areas.AreaFlags.Complete));
            EntityManager.AddComponent<Applied>(area);
            var nodes=EntityManager.GetBuffer<Node>(area);
            nodes.Clear();
            foreach(var q in outline)nodes.Add(new Node(new float3(q.x,height,q.y),0f));
        }
        void WriteBlob(Entity area,string json){
            if(json==null||json.Length<4000)return;
            var buffer=EntityManager.HasBuffer<PierBlob>(area)?EntityManager.GetBuffer<PierBlob>(area):EntityManager.AddBuffer<PierBlob>(area);
            buffer.Clear();
            for(int i=0;i<json.Length;i+=480){
                int n=System.Math.Min(480,json.Length-i);
                buffer.Add(new PierBlob{text=new FixedString512Bytes(json.Substring(i,n))});
            }
        }
        string ReadSaved(Entity area){
            string data=EntityManager.GetComponentData<PierRecord>(area).data.ToString();
            if(data!="blob"||!EntityManager.HasBuffer<PierBlob>(area))return data;
            var text=new System.Text.StringBuilder();
            foreach(var chunk in EntityManager.GetBuffer<PierBlob>(area,true))text.Append(chunk.text.ToString());
            return text.ToString();
        }
        void RestoreExtras(Entity area,Plan plan){
            if(EntityManager.HasBuffer<PierZoneLink>(area)){
                var children=new List<Entity>();
                foreach(var link in EntityManager.GetBuffer<PierZoneLink>(area,true))
                    if(EntityManager.Exists(link.zone)&&!EntityManager.HasComponent<Deleted>(link.zone))children.Add(link.zone);
                extraAreas[area]=children;
                return;
            }
            // Legacy multi-part piers only stored their first surface.
            plan.Ensure();
            if(plan.parts.Count<2)return;
            var prefabs=World.GetExistingSystemManaged<PrefabSystem>();
            if(!prefabs.TryGetPrefab(new PrefabID(nameof(SpacePrefab),"Walking Area"),out var asset)||!prefabs.TryGetEntity(asset,out var prefab)||!EntityManager.HasComponent<AreaData>(prefab))return;
            var archetype=EntityManager.GetComponentData<AreaData>(prefab).m_Archetype;
            for(int i=1;i<plan.parts.Count;i++){
                var extra=WalkingOutline.Inside(plan.parts[i].points,plan.parts[i].style);
                if(extra==null)continue;
                var zone=EntityManager.CreateEntity(archetype);
                FillArea(zone,prefab,extra,plan.height);
                if(!extraAreas.TryGetValue(area,out var list))extraAreas[area]=list=new List<Entity>();
                list.Add(zone);
            }
        }
        void ClearExtras(Entity area,bool rollback=false){
            if(!extraAreas.TryGetValue(area,out var list))return;
            foreach(var zone in list)if(EntityManager.Exists(zone)){
                if(rollback)EntityManager.DestroyEntity(zone);
                else EntityManager.AddComponent<Deleted>(zone);
            }
            extraAreas.Remove(area);
        }
        bool restore;
        bool railsPending;
        int restoreWait;
        int attachId;
        void AttachSelected(){
            var item=selected;
            int id=attachId;attachId=0;
            if(item==null||item.Id!=id||surfaces.ContainsKey(id))return;
            var original=style;
            try{
                style=item.Style.Copy();style.walking=true;
                if(!MakeSurface(item.Plan,out var zone))return;
                item.Style.walking=true;surfaces[id]=zone;
                Status="Пешеходная зона добавлена";
            }catch(System.Exception ex){
                Debug.LogException(ex);Status="Не удалось добавить пешеходную зону";
            }finally{style=original;}
        }
        void InitAreas(){
            savedAreas=GetEntityQuery(new EntityQueryDesc{
                All=new[]{ComponentType.ReadOnly<PierRecord>(),ComponentType.ReadOnly<Area>()},
                None=new[]{ComponentType.ReadOnly<Deleted>(),ComponentType.ReadOnly<Game.Tools.Temp>()}
            });
        }
        bool MakeSurface(Plan plan,out Entity area){
            area=Entity.Null;
            style.walking=true;
            plan.Ensure();
            var layout=ZoneLayout.Create(plan,style.park);
            if(layout==null){Status="Слишком узко для прохода. Расширьте пирс или уберите мебель.";return false;}
            var prefabs=World.GetExistingSystemManaged<PrefabSystem>();
            if(!prefabs.TryGetPrefab(new PrefabID(nameof(SpacePrefab),"Walking Area"),out var asset)
                || !prefabs.TryGetEntity(asset,out var prefab)
                || !EntityManager.HasComponent<AreaData>(prefab)
                || !EntityManager.HasComponent<NavigationAreaData>(prefab)
                || EntityManager.GetComponentData<NavigationAreaData>(prefab).m_ConnectionType!=RouteConnectionType.Pedestrian){
                Status="Игровая Walking Area недоступна";return false;
            }
            Entity parkPrefab=Entity.Null;
            if(layout.parks.Count!=0&&(!prefabs.TryGetPrefab(new PrefabID(nameof(SpacePrefab),"Park Area"),out var parkAsset)
               ||!prefabs.TryGetEntity(parkAsset,out parkPrefab)||!EntityManager.HasComponent<AreaData>(parkPrefab))){
                Status="Игровая Park Area недоступна";return false;
            }
            var record=SavedDeck.Capture(plan,style);
            var archetype=EntityManager.GetComponentData<AreaData>(prefab).m_Archetype;
            area=EntityManager.CreateEntity(archetype);
            try{
                FillArea(area,prefab,layout.walks[0],plan.height);
                EntityManager.AddComponentData(area,record);
                WriteBlob(area,SavedDeck.Json(plan,style));
                var root=area;
                var children=new List<Entity>();
                extraAreas[root]=children;
                EntityManager.AddBuffer<PierZoneLink>(root);
                void AddZone(Entity type,List<Vector2> path,bool park){
                    var child=EntityManager.CreateEntity(EntityManager.GetComponentData<AreaData>(type).m_Archetype);
                    children.Add(child);
                    FillArea(child,type,path,plan.height,park);
                    EntityManager.GetBuffer<PierZoneLink>(root).Add(new PierZoneLink{zone=child,park=park});
                }
                for(int i=1;i<layout.walks.Count;i++)AddZone(prefab,layout.walks[i],false);
                foreach(var cell in layout.parks)AddZone(parkPrefab,cell,true);
                PierLog.Info($"Pier zones: {layout.walks.Count} walking, {layout.parks.Count} park");
                return true;
            }catch{
                ClearExtras(area,true);
                EntityManager.DestroyEntity(area);area=Entity.Null;throw;
            }
        }
        internal string SurfaceStatus(){
            if(selected==null||!selected.Style.walking)return "";
            if(!surfaces.TryGetValue(selected.Id,out var e)||!EntityManager.Exists(e)||EntityManager.HasComponent<Deleted>(e))return "Зона не найдена";
            var nodes=EntityManager.GetBuffer<Node>(e,true);
            for(int i=0;i<nodes.Length;i++)
                if(!math.isfinite(nodes[i].m_Position.y)||math.abs(nodes[i].m_Position.y-selected.Plan.height)>.05f)
                    return "Высота зоны отличается от настила";
            int n=EntityManager.GetBuffer<Game.Net.SubLane>(e,true).Length;
            int walking=1,parkCount=0;
            if(EntityManager.HasBuffer<PierZoneLink>(e)){
                foreach(var link in EntityManager.GetBuffer<PierZoneLink>(e,true)){
                    if(!EntityManager.Exists(link.zone)||EntityManager.HasComponent<Deleted>(link.zone))continue;
                    if(link.park){parkCount++;continue;}
                    walking++;
                    if(EntityManager.HasBuffer<Game.Net.SubLane>(link.zone))n+=EntityManager.GetBuffer<Game.Net.SubLane>(link.zone,true).Length;
                }
            }
            return $"Проходы: {walking} · Парк: {parkCount} · Связи: {n}";
        }
        void Retire(int id){
            if(!surfaces.TryGetValue(id,out var entity))return;
            ClearBenches(entity);ClearRails(entity);ClearExtras(entity);
            var gate=GateOf(id);if(gate!=Entity.Null)EntityManager.AddComponent<Deleted>(gate);
            if(EntityManager.Exists(entity)&&EntityManager.HasComponent<PierRecord>(entity))
                EntityManager.AddComponent<Deleted>(entity);
            surfaces.Remove(id);
        }
        internal void RestoreSurfaces(){
            if(!restore||!Ready||!Init())return;
            var list=savedAreas.ToEntityArray(Allocator.Temp);
            // The walking area can appear a few frames after the city is ready.
            // Fence clones must not hold the deck: the mesh is rebuilt here, and
            // prefab rails are spawned later if the catalog is still starting.
            if(list.Length==0){
                list.Dispose();
                if(++restoreWait<90)return;
                restore=false;restoreWait=0;
                return;
            }
            restore=false;restoreWait=0;
            bool fences=PierFencesReady();
            railsPending=!fences;
            int restored=0,skipped=0;
            try{
                foreach(var entity in list){
                    try{
                        var data=JsonConvert.DeserializeObject<SavedDeck>(ReadSaved(entity));
                        var p=data?.Read();
                        if(p==null){skipped++;PierLog.Warn("saved pier unreadable");continue;}
                        var view=new Structure(mats);
                        try{
                            var heights=terrain.GetHeightData(true);
                            bool nativeRails=fences&&SpawnRails(entity,p);
                            view.Draw(p,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new float3(q.x,p.height,q.y)),BenchFactory(entity,p.height),!nativeRails);
                            var item=store.Commit(null,p,p.parts[0].style,view);
                            surfaces[item.Id]=entity;ShowBenches(item.Id,true);ShowRails(item.Id,true);
                            RestoreExtras(entity,p);
                            QueuePark(entity,p,p.parts[0].style);
                            restored++;
                        }catch{view.Dispose();throw;}
                    }catch(System.Exception error){skipped++;PierLog.Error(error);}
                }
            }finally{list.Dispose();}
            PierLog.Info("restored "+restored+" saved piers, skipped "+skipped);
        }
        internal void FinishRails(){
            if(!railsPending||!Ready||!PierFencesReady())return;
            railsPending=false;
            var items=new System.Collections.Generic.List<Pier>(store.Items);
            int spawned=0;
            foreach(var item in items){
                if(!surfaces.TryGetValue(item.Id,out var area)||!EntityManager.Exists(area))continue;
                if(!SpawnRails(area,item.Plan))continue;
                var view=new Structure(mats);
                try{
                    var heights=terrain.GetHeightData(true);
                    view.Draw(item.Plan,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new float3(q.x,item.Plan.height,q.y)),BenchFactory(area,item.Plan.height),false);
                    store.Commit(item,item.Plan,item.Style,view);
                    ShowBenches(item.Id,true);ShowRails(item.Id,true);
                    spawned++;
                }catch(System.Exception error){view.Dispose();PierLog.Error(error);}
            }
            if(spawned>0)PierLog.Info("prefab rails restored "+spawned);
        }
    }
}


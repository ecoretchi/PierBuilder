using System;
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
        // Both are missing in older saves.
        public string id;
        public SavedMarina marina;
        // Only a pontoon has it: the water it lies on.
        [JsonProperty(NullValueHandling=NullValueHandling.Ignore)] public float? water;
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
                save.parts[n]=new SavedPart{coordinates=Pack(part.points),style=part.style,axis=Pack(part.axis),pathWidth=part.pathWidth,id=part.id,marina=SavedMarina.Of(part.boats),water=part.floats?part.water:(float?)null};
            }
            // Names of boats come from packages. WriteBlob cuts by letters, so every letter has to be one byte.
            return JsonConvert.SerializeObject(save,new JsonSerializerSettings{StringEscapeHandling=StringEscapeHandling.EscapeNonAscii});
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
                    saved.style.afloat=saved.water!=null;
                    if(saved.style.Error(points)!=null)return null;
                    var axis=Unpack(saved.axis,EdgePick.Limit*2)??new List<Vector2>();
                    var part=new Part{points=points,style=saved.style,axis=axis,pathWidth=saved.pathWidth};
                    if(!string.IsNullOrEmpty(saved.id)&&saved.id.Length<=16&&!plan.parts.Exists(p=>p.id==saved.id))part.id=saved.id;
                    if(saved.marina!=null)part.boats=saved.marina.Read();
                    if(saved.water is float water&&!float.IsNaN(water)&&!float.IsInfinity(water)){part.floats=true;part.water=water;}
                    plan.parts.Add(part);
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
        void FillArea(Entity area,Entity prefab,List<Vector2> outline,Func<int,float> height,bool park=false){
            if(!EntityManager.HasComponent<Game.Areas.Space>(area)||(!park&&!EntityManager.HasBuffer<Game.Net.SubLane>(area))
                ||!EntityManager.HasBuffer<Node>(area)||!EntityManager.HasBuffer<Game.Areas.Triangle>(area))
                throw new System.InvalidOperationException("Space lacks required geometry");
            if(!EntityManager.HasComponent<PrefabRef>(area))EntityManager.AddComponent<PrefabRef>(area);
            EntityManager.SetComponentData(area,new PrefabRef{m_Prefab=prefab});
            EntityManager.SetComponentData(area,new Area(Game.Areas.AreaFlags.Complete));
            EntityManager.AddComponent<Applied>(area);
            var nodes=EntityManager.GetBuffer<Node>(area);
            nodes.Clear();
            for(int i=0;i<outline.Count;i++)nodes.Add(new Node(new float3(outline[i].x,height(i),outline[i].y),0f));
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
                float level=plan.Level(i);
                FillArea(zone,prefab,extra,_=>level);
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
                if(!MakeSurface(item.Plan,Links(item.Plan),out var zone))return;
                item.Style.walking=true;surfaces[id]=zone;renewal.Need(id);
                Status=Hints.Walk;
            }catch(System.Exception ex){
                Debug.LogException(ex);Status="Не удалось добавить пешеходную зону";
            }finally{style=original;}
        }
        void InitAreas(){
            InitTies();InitAxis();
            savedAreas=GetEntityQuery(new EntityQueryDesc{
                All=new[]{ComponentType.ReadOnly<PierRecord>(),ComponentType.ReadOnly<Area>()},
                None=new[]{ComponentType.ReadOnly<Deleted>(),ComponentType.ReadOnly<Game.Tools.Temp>()}
            });
        }
        // Brings the walking and park areas of a built pier in line with its stairs. Only areas that differ are touched, the
        // first one stays the pier's own record and its park service is left alone. Refused leaves everything as it was.
        ZoneSync SyncZones(Pier item,Entity root,List<Link> links){
            var layout=ZoneLayout.Create(item.Plan,item.Style!=null&&item.Style.park,links);
            if(layout==null||!EntityManager.HasComponent<PrefabRef>(root))return ZoneSync.Refused;
            Entity walking=EntityManager.GetComponentData<PrefabRef>(root).m_Prefab,park=Entity.Null;
            if(!EntityManager.HasComponent<AreaData>(walking))return ZoneSync.Refused;
            if(layout.parks.Count>0){
                var prefabs=World.GetExistingSystemManaged<PrefabSystem>();
                if(!prefabs.TryGetPrefab(new PrefabID(nameof(SpacePrefab),"Park Area"),out var asset)||!prefabs.TryGetEntity(asset,out park)
                    ||!EntityManager.HasComponent<AreaData>(park))return ZoneSync.Refused;
            }
            var have=new List<Entity>{root};var kinds=new List<bool>{false};
            bool Live(Entity e)=>EntityManager.Exists(e)&&!EntityManager.HasComponent<Deleted>(e);
            if(EntityManager.HasBuffer<PierZoneLink>(root)){
                foreach(var link in EntityManager.GetBuffer<PierZoneLink>(root,true))if(Live(link.zone)){have.Add(link.zone);kinds.Add(link.park);}
            }else if(extraAreas.TryGetValue(root,out var old))foreach(var zone in old)if(Live(zone)){have.Add(zone);kinds.Add(false);}
            var want=new List<bool>();
            foreach(var _ in layout.walks)want.Add(false);
            foreach(var _ in layout.parks)want.Add(true);
            var use=ZoneMatch.Reuse(kinds,want,out var spare);
            List<Vector2> Outline(int i)=>want[i]?layout.parks[i-layout.walks.Count]:layout.walks[i];
            Func<int,float> Level(int i)=>k=>want[i]?layout.parkLevels[i-layout.walks.Count]:layout.walkLevels[i][k];
            // First what differs, so that nothing is touched when nothing has to be.
            var differ=new List<int>();
            for(int i=0;i<want.Count;i++){
                if(use[i]<0){differ.Add(i);continue;}
                var nodes=new List<Vector3>();
                foreach(var node in EntityManager.GetBuffer<Node>(have[use[i]],true))nodes.Add(new Vector3(node.m_Position.x,node.m_Position.y,node.m_Position.z));
                if(!ZoneMatch.Same(nodes,Outline(i),Level(i)))differ.Add(i);
            }
            if(differ.Count==0&&spare.Count==0)return ZoneSync.Same;
            // The lanes inside are about to be laid anew, the joins to them are made again after that.
            ClearTies(root);
            var zones=new List<Entity>();
            foreach(int n in use)zones.Add(n<0?Entity.Null:have[n]);
            var made=new List<Entity>();
            try{
                // New areas first: they are the ones that may fail, and they can be taken back.
                foreach(int i in differ)if(use[i]<0){
                    var type=want[i]?park:walking;
                    var zone=EntityManager.CreateEntity(EntityManager.GetComponentData<AreaData>(type).m_Archetype);
                    made.Add(zone);zones[i]=zone;
                    FillArea(zone,type,Outline(i),Level(i),want[i]);
                }
                foreach(int i in differ)if(use[i]>=0){
                    FillArea(zones[i],want[i]?park:walking,Outline(i),Level(i),want[i]);
                    EntityManager.AddComponent<Updated>(zones[i]);
                }
                var buffer=EntityManager.HasBuffer<PierZoneLink>(root)?EntityManager.GetBuffer<PierZoneLink>(root):EntityManager.AddBuffer<PierZoneLink>(root);
                buffer.Clear();
                for(int i=0;i<zones.Count;i++)if(zones[i]!=root)buffer.Add(new PierZoneLink{zone=zones[i],park=want[i]});
            }catch{
                foreach(var zone in made)if(EntityManager.Exists(zone))EntityManager.DestroyEntity(zone);
                throw;
            }
            extraAreas[root]=zones.FindAll(zone=>zone!=root);
            foreach(int i in spare)EntityManager.AddComponent<Deleted>(have[i]);
            PierLog.Info($"Pier zones follow the stairs: {layout.walks.Count} walking, {layout.parks.Count} park");
            return ZoneSync.Changed;
        }
        bool MakeSurface(Plan plan,List<Link> links,out Entity area){
            area=Entity.Null;
            style.walking=true;
            plan.Ensure();
            var layout=ZoneLayout.Create(plan,style.park,links);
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
                FillArea(area,prefab,layout.walks[0],n=>layout.walkLevels[0][n]);
                EntityManager.AddComponentData(area,record);
                WriteBlob(area,SavedDeck.Json(plan,style));
                var root=area;
                var children=new List<Entity>();
                extraAreas[root]=children;
                EntityManager.AddBuffer<PierZoneLink>(root);
                void AddZone(Entity type,List<Vector2> path,Func<int,float> level,bool park){
                    var child=EntityManager.CreateEntity(EntityManager.GetComponentData<AreaData>(type).m_Archetype);
                    children.Add(child);
                    FillArea(child,type,path,level,park);
                    EntityManager.GetBuffer<PierZoneLink>(root).Add(new PierZoneLink{zone=child,park=park});
                }
                for(int i=1;i<layout.walks.Count;i++){var levels=layout.walkLevels[i];AddZone(prefab,layout.walks[i],n=>levels[n],false);}
                for(int i=0;i<layout.parks.Count;i++){float level=layout.parkLevels[i];AddZone(parkPrefab,layout.parks[i],_=>level,true);}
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
            // A walk climbs the stairs, so only a deck that no point of it lies on is out of place.
            bool level=nodes.Length==0;
            for(int i=0;i<nodes.Length;i++){
                if(!math.isfinite(nodes[i].m_Position.y)){level=false;break;}
                level|=math.abs(nodes[i].m_Position.y-selected.Plan.Level(0))<=.05f;
            }
            if(!level)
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
            ClearTies(entity);ClearAxis(entity);ClearBenches(entity);ClearBoats(entity);ClearRails(entity);ClearExtras(entity);
            var gate=GateOf(id);if(gate!=Entity.Null)EntityManager.AddComponent<Deleted>(gate);
            if(EntityManager.Exists(entity)&&EntityManager.HasComponent<PierRecord>(entity))
                EntityManager.AddComponent<Deleted>(entity);
            surfaces.Remove(id);ForgetStairs(id);axisIdle.Remove(id);boatsDue.Remove(id);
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
                            var links=Links(p,true,out var aims);
                            bool nativeRails=fences&&SpawnRails(entity,p,links);
                            view.Draw(p,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new float3(q.x,p.height,q.y)),BenchFactory(entity,view),!nativeRails,links);
                            var item=store.Commit(null,p,p.parts[0].style,view);
                            surfaces[item.Id]=entity;Remember(item.Id,links,aims);
                            // The saved areas may still belong to other stairs.
                            renewal.Need(item.Id);AskBoats(item.Id,true);ShowBenches(item.Id,true);ShowRails(item.Id,true);
                            RestoreExtras(entity,p);
                            QueuePark(entity,p,p.parts[0].style);
                            restored++;
                        }catch{view.Dispose();throw;}
                    }catch(System.Exception error){skipped++;PierLog.Error(error);}
                }
            }finally{list.Dispose();}
            if(restored>0)recheck.Start();
            PierLog.Info("restored "+restored+" saved piers, skipped "+skipped);
        }
        internal void FinishRails(){
            if(!railsPending||!Ready||!PierFencesReady())return;
            railsPending=false;
            var items=new System.Collections.Generic.List<Pier>(store.Items);
            int spawned=0;
            foreach(var item in items){
                if(!surfaces.TryGetValue(item.Id,out var area)||!EntityManager.Exists(area))continue;
                var links=Built(item);
                if(!SpawnRails(area,item.Plan,links))continue;
                var view=new Structure(mats);
                try{
                    var heights=terrain.GetHeightData(true);
                    view.Draw(item.Plan,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new float3(q.x,item.Plan.height,q.y)),BenchFactory(area,view),false,links);
                    store.Commit(item,item.Plan,item.Style,view);
                    ShowBenches(item.Id,true);ShowRails(item.Id,true);
                    spawned++;
                }catch(System.Exception error){view.Dispose();PierLog.Error(error);}
            }
            if(spawned>0)PierLog.Info("prefab rails restored "+spawned);
        }
    }
}


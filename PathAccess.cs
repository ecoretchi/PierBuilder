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
            reader.Read(out string json);data=new FixedString4096Bytes(json);
        }
    }
    internal sealed class SavedDeck
    {
        public float height;
        public float[] coordinates;
        public Style style;
        internal static PierRecord Capture(Plan p,Style s){
            s.Ensure(p.points.Count);
            var save=new SavedDeck{height=p.height,style=s,coordinates=new float[p.points.Count*2]};
            for(int i=0;i<p.points.Count;i++){
                save.coordinates[2*i]=p.points[i].x;save.coordinates[2*i+1]=p.points[i].y;
            }
            return new PierRecord{data=new FixedString4096Bytes(JsonConvert.SerializeObject(save))};
        }
        internal Plan Read(){
            var plan=new Plan{height=height};
            if(coordinates==null||coordinates.Length>128||coordinates.Length%2!=0)return null;
            for(int i=0;i<coordinates.Length;i+=2)plan.points.Add(new Vector2(coordinates[i],coordinates[i+1]));
            style?.Ensure(plan.points.Count);
            return style!=null&&style.Error(plan.points)==null?plan:null;
        }
    }

    public partial class PierTool
    {
        EntityQuery savedAreas;
        readonly Dictionary<int,Entity> surfaces=new Dictionary<int,Entity>();
        bool restore;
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
            var outline=WalkingOutline.Inside(plan.points,style);
            if(outline==null){Status="Слишком узко для прохода. Расширьте пирс или уберите мебель.";return false;}
            var prefabs=World.GetExistingSystemManaged<PrefabSystem>();
            if(!prefabs.TryGetPrefab(new PrefabID(nameof(SpacePrefab),"Walking Area"),out var asset)
                || !prefabs.TryGetEntity(asset,out var prefab)
                || !EntityManager.HasComponent<AreaData>(prefab)
                || !EntityManager.HasComponent<NavigationAreaData>(prefab)
                || EntityManager.GetComponentData<NavigationAreaData>(prefab).m_ConnectionType!=RouteConnectionType.Pedestrian){
                Status="Игровая Walking Area недоступна";return false;
            }
            var record=SavedDeck.Capture(plan,style);
            var archetype=EntityManager.GetComponentData<AreaData>(prefab).m_Archetype;
            area=EntityManager.CreateEntity(archetype);
            try{
                if(!EntityManager.HasComponent<Game.Areas.Space>(area)||!EntityManager.HasBuffer<Game.Net.SubLane>(area)
                    ||!EntityManager.HasBuffer<Node>(area)||!EntityManager.HasBuffer<Game.Areas.Triangle>(area))
                    throw new System.InvalidOperationException("Walking Area lacks required geometry");
                if(!EntityManager.HasComponent<PrefabRef>(area))EntityManager.AddComponent<PrefabRef>(area);
                EntityManager.SetComponentData(area,new PrefabRef{m_Prefab=prefab});
                EntityManager.SetComponentData(area,new Area(Game.Areas.AreaFlags.Complete));
                EntityManager.AddComponentData(area,record);
                EntityManager.AddComponent<Applied>(area);
                var nodes=EntityManager.GetBuffer<Node>(area);
                nodes.Clear();
                foreach(var q in outline)nodes.Add(new Node(new float3(q.x,plan.height,q.y),0f));
                return true;
            }catch{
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
            return n==0?"Зона без внутренних связей":"Walking Area   ·   внутренних связей: "+n;
        }
        void Retire(int id){
            if(!surfaces.TryGetValue(id,out var entity))return;
            ClearBenches(entity);ClearRails(entity);
            var gate=GateOf(id);if(gate!=Entity.Null)EntityManager.AddComponent<Deleted>(gate);
            if(EntityManager.Exists(entity)&&EntityManager.HasComponent<PierRecord>(entity))
                EntityManager.AddComponent<Deleted>(entity);
            surfaces.Remove(id);
        }
        internal void RestoreSurfaces(){
            if(!restore||!Ready||!Init())return;
            restore=false;
            var list=savedAreas.ToEntityArray(Allocator.Temp);
            try{
                foreach(var entity in list){
                    try{
                        var data=JsonConvert.DeserializeObject<SavedDeck>(EntityManager.GetComponentData<PierRecord>(entity).data.ToString());
                        var p=data.Read();if(p==null)continue;
                        var view=new Structure(mats);
                        try{
                            var heights=terrain.GetHeightData(true);
                            bool nativeRails=SpawnRails(entity,p,data.style);
                            view.Draw(p.points,p.height,q=>Game.Simulation.TerrainUtils.SampleHeight(ref heights,new float3(q.x,p.height,q.y)),data.style,BenchFactory(entity,p.height),!nativeRails);
                            var item=store.Commit(null,p,data.style,view);
                            surfaces[item.Id]=entity;ShowBenches(item.Id,true);ShowRails(item.Id,true);
                        }catch{view.Dispose();throw;}
                    }catch(System.Exception error){Debug.LogException(error);}
                }
            }finally{list.Dispose();}
        }
    }
}


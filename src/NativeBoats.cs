using System;
using System.Collections.Generic;
using System.Text;
using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;

namespace PierBuilder
{
    // Reads static prefabs into BoatCatalog and keeps their entities for this
    // world. Places nothing. Vehicles are out: they have no StaticObjectData.
    // Buildings are out too: a ferry stop floats and has a ferry in its name.
    public partial class PierBoatCatalog : GameSystemBase
    {
        PrefabSystem prefabs;
        EntityQuery sources;
        BoatCatalog catalog=BoatCatalog.Build(null);
        readonly Dictionary<string,Entity> entities=new Dictionary<string,Entity>(StringComparer.Ordinal);
        bool dirty=true;
        int version;
        string logged;
        protected override void OnCreate(){
            base.OnCreate();
            prefabs=World.GetOrCreateSystemManaged<PrefabSystem>();
            sources=GetEntityQuery(ComponentType.ReadOnly<PrefabData>(),ComponentType.ReadOnly<ObjectData>(),
                ComponentType.ReadOnly<StaticObjectData>(),ComponentType.Exclude<BuildingData>(),ComponentType.Exclude<Deleted>());
            prefabs.onContentAvailabilityChanged+=Stale;
        }
        protected override void OnDestroy(){
            if(prefabs!=null)prefabs.onContentAvailabilityChanged-=Stale;
            entities.Clear();base.OnDestroy();
        }
        // IsAvailable may raise the event in the middle of a scan: only mark here.
        void Stale(){dirty=true;}
        protected override void OnUpdate(){}
        protected override void OnGamePreload(Purpose purpose,GameMode mode){base.OnGamePreload(purpose,mode);dirty=true;}
        protected override void OnGameLoadingComplete(Purpose purpose,GameMode mode){
            base.OnGameLoadingComplete(purpose,mode);
            dirty=true;
            if(mode==GameMode.Game)Report(Current);
        }
        // Scans again only after a static prefab was added, removed or finished
        // its setup, after a change of content and after a load.
        internal BoatCatalog Current{get{
            int now=EntityManager.GetComponentOrderVersion<StaticObjectData>();
            if(!dirty&&now==version)return catalog;
            dirty=false;version=now;
            try{Scan();}
            catch(Exception error){catalog=BoatCatalog.Build(null);entities.Clear();PierLog.Error(error);}
            return catalog;
        }}
        internal bool TryReady(BoatModel model,out Entity prefab){
            prefab=Entity.Null;
            // The list may have been rebuilt since the model was taken from it:
            // a boat laid out by other measures is not placed.
            return Current.Holds(model)&&entities.TryGetValue(model.key,out prefab)&&Usable(prefab);
        }
        bool Usable(Entity e)=>EntityManager.Exists(e)&&!EntityManager.HasComponent<Deleted>(e)&&EntityManager.HasComponent<ObjectData>(e)
            &&EntityManager.GetComponentData<ObjectData>(e).m_Archetype.Valid;
        void Scan(){
            var found=new List<BoatSource>();var by=new Dictionary<int,Entity>();
            using(var list=sources.ToEntityArray(Allocator.Temp))foreach(var entity in list){
                // By name, not by PrefabID: the id of a packaged asset carries its hash.
                // A negative index is a prefab the save knows and the game does not.
                int index=EntityManager.GetComponentData<PrefabData>(entity).m_Index;
                // Packages bring tens of thousands of props, so the name is asked for last.
                if(index<0||!Floats(entity)||!BoatCatalog.Wanted(prefabs.GetPrefabName(entity),true))continue;
                if(!prefabs.TryGetPrefab<PrefabBase>(entity,out var asset)||asset==null)continue;
                found.Add(Read(entity,asset,index));by[index]=entity;
            }
            var next=BoatCatalog.Build(found);
            entities.Clear();
            foreach(var m in next.Models)entities[m.key]=by[m.order];
            catalog=next;
        }
        BoatSource Read(Entity entity,PrefabBase asset,int index){
            var s=new BoatSource{id=asset.GetPrefabID().ToString(),name=asset.name,order=index};
            if(EntityManager.HasComponent<PlaceholderObjectData>(entity))s.issue=BoatIssue.Placeholder;
            else if(!prefabs.IsAvailable(asset))s.issue=BoatIssue.Unavailable;
            else if(!Usable(entity))s.issue=BoatIssue.Archetype;
            // Bounds, not m_Size: that one is rounded up for circular objects.
            if(EntityManager.HasComponent<ObjectGeometryData>(entity)){
                var bounds=EntityManager.GetComponentData<ObjectGeometryData>(entity).m_Bounds;
                s.min=bounds.min;s.max=bounds.max;
            }
            s.floating=Floats(entity);
            if(s.floating)s.lift=EntityManager.GetComponentData<PlaceableObjectData>(entity).m_PlacementOffset.y;
            return s;
        }
        bool Floats(Entity e)=>EntityManager.HasComponent<PlaceableObjectData>(e)
            &&(EntityManager.GetComponentData<PlaceableObjectData>(e).m_Flags&Game.Objects.PlacementFlags.Floating)!=0;
        // The picture the game shows in its own menus.
        internal string Icon(BoatModel model)=>entities.TryGetValue(model.key,out var e)&&prefabs.TryGetPrefab<PrefabBase>(e,out var asset)&&asset!=null
            ?Game.UI.ImageSystem.GetThumbnail(asset):null;
        void Report(BoatCatalog now){
            var text=new StringBuilder("boats "+now.Models.Count);
            var by=System.Globalization.CultureInfo.InvariantCulture;
            foreach(var m in now.Models){
                text.Append("; ").Append(m.key).Append(' ').Append(m.Length.ToString("0.00",by)).Append('x').Append(m.Width.ToString("0.00",by));
                text.Append(m.TryDraft(out float draft)?" draft "+draft.ToString("0.00",by):" draft unknown");
            }
            foreach(var r in now.Rejected)text.Append("; rejected ").Append(r.Key).Append(' ').Append(r.Value);
            if(now.Missing.Count>0)text.Append("; missing ").Append(string.Join(", ",now.Missing));
            string line=text.ToString();
            if(line==logged)return;
            logged=line;PierLog.Info(line);
        }
    }
}

using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Objects;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;
using Object=Game.Objects.Object;
using Transform=Game.Objects.Transform;
using SubObject=Game.Objects.SubObject;

namespace PierBuilder
{
    // Chairs, racks and other parts of a stall on a pier. Game.Objects.SubObjectSystem puts the parts that stand on the ground
    // on the terrain every time their owner changes, so they are lifted right after it, in previews too.
    public partial class PierPropParts : GameSystemBase
    {
        const int Deepest=8;
        EntityQuery changed,raised;
        readonly HashSet<Entity> done=new HashSet<Entity>();
        int piers;

        protected override void OnCreate(){
            base.OnCreate();
            changed=GetEntityQuery(new EntityQueryDesc{
                All=new[]{ComponentType.ReadOnly<Updated>(),ComponentType.ReadOnly<Object>(),ComponentType.ReadOnly<Owner>(),ComponentType.ReadOnly<Transform>()},
                None=new[]{ComponentType.ReadOnly<Deleted>()}});
            raised=GetEntityQuery(new EntityQueryDesc{
                All=new[]{ComponentType.ReadOnly<Object>(),ComponentType.ReadOnly<SubObject>(),ComponentType.ReadOnly<Transform>(),ComponentType.ReadOnly<Elevation>()},
                None=new[]{ComponentType.ReadOnly<Deleted>(),ComponentType.ReadOnly<Owner>()}});
        }

        protected override void OnUpdate(){
            var tool=PierTool.Instance;
            if(tool==null||!tool.Ready){piers=0;return;}
            int now=0;foreach(var pier in tool.Decks)now++;
            // Stalls placed before this was mended: looked through once the piers of a city are there.
            bool all=now>piers;piers=now;
            if(now==0||!all&&changed.IsEmptyIgnoreFilter)return;
            done.Clear();
            if(all)Lift(tool,raised);
            if(!changed.IsEmptyIgnoreFilter)Lift(tool,changed);
        }
        void Lift(PierTool tool,EntityQuery query){
            using(var found=query.ToEntityArray(Allocator.Temp))foreach(var entity in found){
                var top=Top(entity);
                if(top==Entity.Null||!done.Add(top)||!OnDeck(tool,top))continue;
                var seat=Read(top);
                Parts(tool,top,seat,seat,0);
            }
        }
        // The object that stands for itself. Nothing for the parts of a road or of a building.
        Entity Top(Entity entity){
            for(int i=0;i<Deepest&&EntityManager.HasComponent<Owner>(entity);i++){
                entity=EntityManager.GetComponentData<Owner>(entity).m_Owner;
                if(!EntityManager.HasComponent<Object>(entity)||!EntityManager.HasComponent<Transform>(entity))return Entity.Null;
            }
            return EntityManager.HasComponent<Owner>(entity)||EntityManager.HasComponent<Deleted>(entity)||EntityManager.HasComponent<Game.Buildings.Building>(entity)
                ||!EntityManager.HasComponent<Static>(entity)||Grounded(entity)||!EntityManager.HasBuffer<SubObject>(entity)?Entity.Null:entity;
        }
        bool OnDeck(PierTool tool,Entity top){
            var at=EntityManager.GetComponentData<Transform>(top).m_Position;
            return tool.TryDeck(new Vector2(at.x,at.z),out float deck)&&at.y>=deck-.05f;
        }
        bool Grounded(Entity entity)=>!EntityManager.HasComponent<Elevation>(entity)||(EntityManager.GetComponentData<Elevation>(entity).m_Flags&ElevationFlags.OnGround)!=0;
        PartSeat Read(Entity entity){
            var at=EntityManager.GetComponentData<Transform>(entity);
            return new PartSeat{at=at.m_Position,turn=at.m_Rotation,up=EntityManager.HasComponent<Elevation>(entity)?EntityManager.GetComponentData<Elevation>(entity).m_Elevation:0};
        }
        // was: where the owner stood when the game placed its parts. A part that is not on the ground moves only together with it,
        // so a stall that is already in order stays as it is.
        void Parts(PierTool tool,Entity owner,PartSeat was,PartSeat now,int depth){
            if(depth>=Deepest||!EntityManager.HasBuffer<SubObject>(owner))return;
            // A copy: new components move the buffer.
            using(var parts=EntityManager.GetBuffer<SubObject>(owner,true).ToNativeArray(Allocator.Temp))foreach(var item in parts){
                var part=item.m_SubObject;
                if(!EntityManager.Exists(part)||!EntityManager.HasComponent<Transform>(part)||!EntityManager.HasComponent<Owner>(part)||EntityManager.GetComponentData<Owner>(part).m_Owner!=owner
                    ||EntityManager.HasComponent<Deleted>(part)||EntityManager.HasComponent<Secondary>(part)||EntityManager.HasComponent<Attached>(part))continue;
                var old=Read(part);PartSeat seat;
                if(Grounded(part)){
                    var prefab=EntityManager.GetComponentData<PrefabRef>(part).m_Prefab;
                    var place=EntityManager.HasComponent<PlaceableObjectData>(prefab)?EntityManager.GetComponentData<PlaceableObjectData>(prefab):default;
                    if((place.m_Flags&(PlacementFlags.Hovering|PlacementFlags.Floating|PlacementFlags.Shoreline))!=0)continue;
                    // The same choice as in SubObjectSystem and ObjectUtils.AdjustPosition: what is laid on the terrain and what leans to it.
                    bool shaped=EntityManager.HasComponent<ObjectGeometryData>(prefab);
                    var kind=shaped?EntityManager.GetComponentData<ObjectGeometryData>(prefab).m_Flags:0;
                    bool laid=!shaped||(kind&GeometryFlags.DeleteOverridden)==0&&(kind&(GeometryFlags.Overridable|GeometryFlags.Marker|GeometryFlags.Brushable))!=0;
                    bool tilted=laid&&shaped&&(kind&(GeometryFlags.Standing|GeometryFlags.HasBase))==0;
                    float above=(laid?place.m_PlacementOffset.y:0)+(EntityManager.HasComponent<Elevation>(part)?old.up-was.up:0);
                    seat=PartSeat.Stand(old,was,now,above,tilted,q=>tool.Ground(q));
                    Put(part,seat,true,now);
                }else{
                    seat=PartSeat.Follow(old,was,now);
                    if((seat.at-old.at).sqrMagnitude>1e-6f||Mathf.Abs(Quaternion.Dot(seat.turn,old.turn))<.999999f)Put(part,seat,false,now);
                    else seat=old;
                }
                Parts(tool,part,old,seat,depth+1);
            }
        }
        void Put(Entity part,PartSeat seat,bool stood,PartSeat owner){
            var place=new Transform(seat.at,seat.turn);
            EntityManager.SetComponentData(part,place);
            if(EntityManager.HasComponent<Game.Rendering.InterpolatedTransform>(part))EntityManager.SetComponentData(part,new Game.Rendering.InterpolatedTransform(place));
            if(stood&&EntityManager.HasComponent<Relative>(part)){
                var local=EntityManager.GetComponentData<Relative>(part);local.m_Position.y=seat.at.y-owner.at.y;
                EntityManager.SetComponentData(part,local);
            }
            // Without the mark of the ground the game leaves the part alone when the terrain changes.
            var flags=EntityManager.HasComponent<Elevation>(part)?EntityManager.GetComponentData<Elevation>(part).m_Flags&~ElevationFlags.OnGround:0;
            var height=new Elevation{m_Elevation=seat.up,m_Flags=flags};
            if(EntityManager.HasComponent<Elevation>(part))EntityManager.SetComponentData(part,height);else EntityManager.AddComponentData(part,height);
            if(!EntityManager.HasComponent<Updated>(part))EntityManager.AddComponent<Updated>(part);
        }
    }
}

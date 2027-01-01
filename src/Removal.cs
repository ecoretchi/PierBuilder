using Game;
using Game.Common;
using Game.Tools;
using Unity.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PierBuilder
{
    public sealed partial class PierBulldoze : GameSystemBase
    {
        protected override void OnUpdate()=>PierTool.Instance?.CheckBulldozer();
    }
    public partial class PierTool
    {
        bool confirming,removeNow,confirmReset;
        internal int removingContour=-1;
        void AskContourRemoval(int index){
            if(index<0||index>=shapes.Count||selected!=null)return;
            AskRemoval();
            removingContour=index;
        }
        void AskReset(){
            confirmReset=true;removingContour=-1;confirming=true;removeNow=false;requestFinish=false;drag=-1;shown=false;
            Controller.hover=false;
        }
        void ApplyStyleReset(){
            style.Ensure();
            var fresh=new Style{turnWide=TurnBoards.Widest,card=style.card,level=style.level,overWater=style.overWater,climb=style.climb,entryWidth=style.entryWidth,park=style.park,walkWidth=style.walkWidth,tileSize=style.tileSize,entryEdge=style.entryEdge,entryT=style.entryT,openEntry=style.openEntry,entries=style.Copy().entries};
            // A reset of a ready preset gives back the boards of its wood.
            style=BoardRun.Ready(fresh,readyWood);
        }
        BulldozeToolSystem bulldozer;
        internal bool Removing=>confirming||m_ToolSystem.activeTool is BulldozeToolSystem;
        internal void CheckBulldozer(){
            if(!Ready||!(m_ToolSystem.activeTool is BulldozeToolSystem tool)||store.Last==null)return;
            var mouse=Mouse.current;
            if(mouse==null||!mouse.leftButton.wasPressedThisFrame)return;
            var pos=mouse.position.ReadValue();
            if(Controller.OverUI(pos))return;
            var item=PickToRemove(Cam.ScreenPointToRay(pos));
            if(item==null)return;
            m_ToolSystem.activeTool=this;
            if(!Active)return;
            selected=item;bulldozer=tool;AskRemoval();
        }
        // The pier under the bulldozer. An object of the player on the deck goes first, and the bulldozer of the game takes it.
        Pier PickToRemove(Ray ray){
            if(!Picking.Hit(store.Items,ray.origin,ray.direction,out var pier,out _,out float deck))return null;
            if(!m_ToolRaycastSystem.GetRaycastResult(out var met)||!EntityManager.Exists(met.m_Owner)||EntityManager.HasComponent<Deleted>(met.m_Owner))return pier;
            Vector3 at=met.m_Hit.m_HitPosition;
            return Picking.Before(ray.origin,at,deck)&&!OfPier(met.m_Owner)?null:pier;
        }
        // Benches, rails, boats, paths and areas the mod has made itself.
        bool OfPier(Entity entity){
            for(int i=0;i<8&&EntityManager.Exists(entity);i++){
                if(EntityManager.HasComponent<PierRecord>(entity)||EntityManager.HasComponent<PierBoat>(entity)||EntityManager.HasComponent<PierWalk>(entity)||EntityManager.HasComponent<PierTie>(entity))return true;
                foreach(var area in surfaces.Values){
                    foreach(var link in Links(area))if(link.bench==entity)return true;
                    foreach(var link in RailLinks(area))if(link.item==entity)return true;
                }
                if(!EntityManager.HasComponent<Owner>(entity))return false;
                entity=EntityManager.GetComponentData<Owner>(entity).m_Owner;
            }
            return false;
        }
        void AskRemoval(){
            if(selected==null&&!Editing&&!HasDraft)return;
            confirmReset=false;removingContour=-1;confirming=true;removeNow=false;requestFinish=false;drag=-1;shown=false;
            Controller.hover=false;
        }
        void ResolveRemoval(bool remove){
            var previous=bulldozer;
            bool reset=confirmReset;
            confirming=false;removeNow=false;confirmReset=false;bulldozer=null;Controller.hover=false;
            int index=removingContour;
            removingContour=-1;
            if(reset){
                if(remove)ApplyStyleReset();
                return;
            }
            if(index>=0){
                if(remove)DropContour(index);
                return;
            }
            if(remove){
                var target=selected??editing;
                if(Editing)CancelEdit();
                if(target!=null){kept.Drop(target.Id);Retire(target.Id);store.Remove(target);}
                ResetDraft();StartNew();
            }
            if(previous!=null)m_ToolSystem.activeTool=previous;
        }
    }
}

using System;
using System.Collections.Generic;
using Game;
using Game.Common;
using Game.Modding;
using Game.Prefabs;
using Game.SceneFlow;
using Game.Simulation;
using Game.Tools;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Jobs;
using Unity.Mathematics;

namespace PierBuilder
{
    public sealed class Mod : IMod
    {
        GameObject host;
        PierSettings settings;
        public void OnLoad(UpdateSystem updateSystem){
            PierLog.Info("loaded");
            settings=new PierSettings(this);
            settings.Install(this);
            PropSeat.Install();
            updateSystem.UpdateBefore<ParkCatalog,Game.Prefabs.PrefabInitializeSystem>(SystemUpdatePhase.PrefabUpdate);
            updateSystem.UpdateBefore<PierFenceCatalog,Game.Prefabs.PrefabInitializeSystem>(SystemUpdatePhase.PrefabUpdate);
            updateSystem.UpdateBefore<PierWalkCatalog,Game.Prefabs.PrefabInitializeSystem>(SystemUpdatePhase.PrefabUpdate);
            updateSystem.UpdateBefore<PierBulldoze,ToolSystem>(SystemUpdatePhase.MainLoop);
            updateSystem.UpdateAt<PierTool>(SystemUpdatePhase.ToolUpdate);
            updateSystem.UpdateAfter<PierPropLift,Game.Common.ModificationBarrier1>(SystemUpdatePhase.Modification1);
            updateSystem.UpdateAfter<PierPropParts,Game.Common.ModificationBarrier2B>(SystemUpdatePhase.Modification2B);
            updateSystem.UpdateBefore<PierRoutesOn,TrafficRoutesSystem>(SystemUpdatePhase.Modification2);updateSystem.UpdateAfter<PierRoutesOff,TrafficRoutesSystem>(SystemUpdatePhase.Modification2);
            updateSystem.UpdateAt<PierSpotSweep>(SystemUpdatePhase.ModificationEnd);
            updateSystem.UpdateAfter<PierBoatRock,Game.Rendering.ObjectInterpolateSystem>(SystemUpdatePhase.Rendering);
            updateSystem.UpdateAt<PierOverlay>(SystemUpdatePhase.Rendering);
            updateSystem.UpdateAt<PierMeasurement>(SystemUpdatePhase.UITooltip);
            updateSystem.UpdateAt<PierUI>(SystemUpdatePhase.UIUpdate);
            host=new GameObject("PierBuilder.Control");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<Controller>();
        }
        public void OnDispose(){settings?.UnregisterInOptionsUI();PropSeat.Remove();if(host) UnityEngine.Object.Destroy(host);}
    }

    public sealed partial class Controller : MonoBehaviour
    {
        void Update(){
            var tool=PierTool.Instance;
            if(tool==null)return;
            if(GameManager.instance.gameMode!=GameMode.Game){tool.ClearCity();return;}
            if(!tool.Ready)return;
            tool.RestoreSurfaces();
            tool.FinishRails();
            tool.FinishStairs();
            tool.KeepExits();
            tool.KeepBoats();
            tool.KeepAfloat();
            tool.RockPontoons();
            tool.RefreshRailColors();
            tool.RestoreParks();
            tool.ConnectParks();
            tool.PickFromDefaultTool();
            var k=Keyboard.current;
            if(k!=null && k.ctrlKey.isPressed && k.altKey.isPressed && k.pKey.wasPressedThisFrame) tool.Toggle();
        }
        void OnDestroy(){PierTool.Instance?.ClearCity();}
    }
    public partial class PierTool : ToolBaseSystem
    {
        internal static PierTool Instance;
        public override string toolID=>"PierBuilder.Tool";
        public override PrefabBase GetPrefab()=>null;
        public override bool TrySetPrefab(PrefabBase prefab)=>false;
        bool loaded;
        internal bool Ready=>loaded && GameManager.instance.gameMode==GameMode.Game && !GameManager.instance.isGameLoading && Cam;
        internal bool Active=>m_ToolSystem.activeTool==this;
        internal string Status="";
        TerrainSystem terrain;
        Game.Rendering.CameraUpdateSystem cameraSystem;
        Material[] mats;
        Structure preview;
        PathTrail pathTrail;
        readonly PierStore store=new PierStore();
        internal System.Collections.Generic.IEnumerable<Pier> Decks=>store.Items;
        internal bool TryDeck(Vector2 xz,out float height){
            height=0;bool any=false;
            foreach(var pier in store.Items){
                if(!pier.Over(xz,out float level)||(any&&level<=height))continue;
                height=level;any=true;
            }
            return any;
        }
        internal float Ground(float3 position){
            var data=terrain.GetHeightData(true);
            return TerrainUtils.SampleHeight(ref data,position);
        }
        Plan draft=new Plan();
        protected override void OnCreate(){
            base.OnCreate();
            InitAreas();
            parks=World.GetOrCreateSystemManaged<ParkCatalog>();
            World.GetOrCreateSystemManaged<PierFenceCatalog>();
            InitBoats();
            citySystem=World.GetOrCreateSystemManaged<Game.Simulation.CitySystem>();
            InitRails();
            railChoices=null;
            site=new SiteSnap(World);
            terrain=World.GetOrCreateSystemManaged<TerrainSystem>();
            cameraSystem=World.GetOrCreateSystemManaged<Game.Rendering.CameraUpdateSystem>();
            Instance=this;
        }
        protected override void OnDestroy(){
            ClearCity();Instance=null;base.OnDestroy();
        }
        internal void ClearCity(){
            loaded=false;Hovered=null;Controller.hover=false;
            ResetDraft();kept.Clear();
            EndSelection();
            store.Clear();surfaces.Clear();extraAreas.Clear();boatsDue.Clear();ClearBoatRock();tides.Clear();ForgetStairs();attachId=0;restore=false;railsPending=false;restoreWait=0;railChoices=null;ClearPreviewRails();
            if(mats!=null)foreach(var m in mats)UnityEngine.Object.Destroy(m);
            mats=null;
        }
        void ResetDraft(){
            zonePreview=null;DropMarina();reopened=null;
            removingContour=-1;confirming=false;confirmReset=false;removeNow=false;bulldozer=null;placing=false;candidate=-1;
            if(preview!=null){preview.Dispose();preview=null;}
            if(pathTrail!=null){pathTrail.Dispose();pathTrail=null;}
            ClearPreviewRails();
            style.level=0;style.walkWidth=walkWidth;
            if(draft.points.Count!=0||shapes.Count!=0||pathAxis.Count!=0)draft=new Plan(); ClearShapes(); DrawingEnabled=true; EditNodes=false; shown=false;  closing=false; requestFinish=false; offset=.35f;liftCm=0;
            last=null;ClearStartAxis();
        }
        internal void Toggle(){m_ToolSystem.activeTool=Active?(ToolBaseSystem)m_DefaultToolSystem:this;}
        protected override void OnGameLoadingComplete(Colossal.Serialization.Entities.Purpose purpose,GameMode mode){
            base.OnGameLoadingComplete(purpose,mode);
            ClearCity();
            loaded=mode==GameMode.Game;restore=loaded;
        }
        protected override void OnStartRunning(){
            base.OnStartRunning();
            InitializeRaycast();
            Status=Hints.Shore;ResumeLast();
        }
        protected override void OnStopRunning(){KeepDraft();EndSelection();ResetDraft();ResetEntrance();Controller.hover=false;base.OnStopRunning();}
        public override void InitializeRaycast(){
            base.InitializeRaycast();
            m_ToolRaycastSystem.typeMask=TypeMask.Terrain;
            m_ToolRaycastSystem.collisionMask=CollisionMask.OnGround;
            m_ToolRaycastSystem.raycastFlags=(RaycastFlags)0;
        }
        bool Init(){
            if(mats!=null)return true;
            var shader=Shader.Find("HDRP/Lit")??Shader.Find("Standard")??Shader.Find("HDRP/Unlit");
            if(!shader || !shader.isSupported){
                foreach(var candidate in Resources.FindObjectsOfTypeAll<Shader>())
                    if(candidate.isSupported && (candidate.name=="HDRP/Lit" || candidate.name=="HDRP/Unlit")){shader=candidate;break;}
                if(!shader || !shader.isSupported){Status="Шейдер недоступен";return false;}
            }
            mats=new Material[6];int i=0;
            foreach(int rgb in new[]{0xAA7952,0x996944,0xBB895E,0xA47655,0x60442F}){
                var mat=mats[i++]=new Material(shader);
                var color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
                foreach(var key in new[]{"_BaseColor","_Color","_UnlitColor"})if(mat.HasProperty(key))mat.SetColor(key,color);
                WoodTexture.Apply(mat);
            }
            mats[5]=PreviewMaterial.Create(shader);
            return true;
        }
        void Draw(Structure s,Plan plan,Func<int,Vector2,Vector2,bool> native=null,bool proceduralRails=true,List<Link> links=null){
            var data=terrain.GetHeightData(true);
            float h=plan.height;
            s.Draw(plan,q=>TerrainUtils.SampleHeight(ref data,new float3(q.x,h,q.y)),native,proceduralRails,links);
        }
        Pace pace;
        Plan previewPlan;
        // The preview may be drawn now. Whoever asks and hears no asks again on the next frame.
        bool PreviewDue=>pace.Due(UnityEngine.Time.unscaledTime);
        // Draws the closed contours. One that is still being drawn is only a line: it gets its boards when it is closed.
        // Entrances can already be placed on an open one, so there it is shown.
        void DrawPreview(){
            var watch=System.Diagnostics.Stopwatch.StartNew();
            Moor();
            if(preview==null)preview=new Structure(mats,true);
            var plan=LivePlan(placing);
            // Rails wait until the point is let go.
            if(Dragging)foreach(var part in plan.parts)part.style.rail=false;
            var links=previewLinks=Links(plan,false,out previewAims);
            bool native=ShowPreviewRails(plan,links);
            previewPlan=plan;
            Draw(preview,plan,null,!native,links);
            PreviewZones(plan,links);
            SyncMarina(links);
            pace.Took(UnityEngine.Time.unscaledTime,(float)watch.Elapsed.TotalSeconds,native?.1f:0);
        }
        // The game sometimes takes the rails of a preview away. Only they are put back, the deck is still right.
        void KeepPreviewRails(){
            if(railPreviewKey==null||previewPlan==null||PreviewRailsLive())return;
            if(!ShowPreviewRails(previewPlan,previewLinks))dirty=true;
        }
        bool Build(Plan plan){
            ClearPreviewRails();
            var structure=new Structure(mats);
            Unity.Entities.Entity area=Unity.Entities.Entity.Null;List<Link> links;List<Aim> aims;
            try{
                links=Links(plan,true,out aims);
                if(!MakeSurface(plan,links,out area)){structure.Dispose();return false;}
                var benches=BenchFactory(area,structure);
                bool nativeRails=SpawnRails(area,plan,links);
                Draw(structure,plan,benches,!nativeRails,links);
                if(!CreatePark(plan,area)){
                    ClearExtras(area,true);ClearBenches(area,true);ClearRails(area,true);
                    if(EntityManager.Exists(area))EntityManager.DestroyEntity(area);
                    structure.Dispose();return false;
                }
            }catch(Exception ex){ClearExtras(area,true);ClearBenches(area,true);ClearRails(area,true);if(EntityManager.Exists(area))EntityManager.DestroyEntity(area);structure.Dispose();PierLog.Error(ex);Status="Ошибка мода. Подробности в журнале: Настройки, PierBuilder, «Открыть журнал».";return false;}
            string kept=NameOf(editing);
            if(editing!=null){
                if(surfaces.TryGetValue(editing.Id,out var before))HandBoats(before,area);
                Retire(editing.Id);
            }
            selected=store.Commit(editing,plan,plan.parts[0].style,structure);
            Remember(selected.Id,links,aims);
            if(area!=Unity.Entities.Entity.Null)surfaces[selected.Id]=area;
            if(kept.Length>0)RenamePier(selected.Id,kept);
            editing=null;drag=-1;
            ShowBoats(area,true);PlaceBoats(selected,false);
            return true;
        }
    }
}





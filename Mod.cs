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
        public void OnLoad(UpdateSystem updateSystem){
            updateSystem.UpdateBefore<ParkCatalog,Game.Prefabs.PrefabInitializeSystem>(SystemUpdatePhase.PrefabUpdate);
            updateSystem.UpdateBefore<PierBulldoze,ToolSystem>(SystemUpdatePhase.MainLoop);
            updateSystem.UpdateAt<PierTool>(SystemUpdatePhase.ToolUpdate);
            updateSystem.UpdateAt<PierOverlay>(SystemUpdatePhase.Rendering);
            updateSystem.UpdateAt<PierMeasurement>(SystemUpdatePhase.UITooltip);
            updateSystem.UpdateAt<PierUI>(SystemUpdatePhase.UIUpdate);
            host=new GameObject("PierBuilder.Control");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<Controller>();
        }
        public void OnDispose(){if(host) UnityEngine.Object.Destroy(host);}
    }

    public sealed partial class Controller : MonoBehaviour
    {
        void Update(){
            var tool=PierTool.Instance;
            if(tool==null)return;
            if(GameManager.instance.gameMode!=GameMode.Game){tool.ClearCity();return;}
            if(!tool.Ready)return;
            tool.RestoreSurfaces();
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
        readonly PierStore store=new PierStore();
        Plan draft=new Plan();
        protected override void OnCreate(){
            base.OnCreate();
            InitAreas();
            parks=World.GetOrCreateSystemManaged<ParkCatalog>();
            citySystem=World.GetOrCreateSystemManaged<Game.Simulation.CitySystem>();
            InitRails();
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
            ResetDraft();
            EndSelection();
            store.Clear();surfaces.Clear();attachId=0;restore=false;railChoices=null;
            if(mats!=null)foreach(var m in mats)UnityEngine.Object.Destroy(m);
            mats=null;
        }
        void ResetDraft(){
            confirming=false;removeNow=false;bulldozer=null;placing=false;candidate=-1;
            if(preview!=null){preview.Dispose();preview=null;}
            if(draft.points.Count!=0)draft=new Plan(); DrawingEnabled=true; EditNodes=false; shown=false;  closing=false; requestFinish=false; offset=.35f;liftCm=0;
            last=null;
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
            Status="Выбери первую точку на берегу";
        }
        protected override void OnStopRunning(){EndSelection();ResetDraft();ResetEntrance();Controller.hover=false;base.OnStopRunning();}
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
                if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",.17f);
            }
            mats[5]=PreviewMaterial.Create(shader);
            return true;
        }
        void Draw(Structure s,List<Vector2> p,float h,Func<int,Vector2,Vector2,bool> native=null,bool proceduralRails=true){
            var data=terrain.GetHeightData(true);
            s.Draw(p,h,q=>TerrainUtils.SampleHeight(ref data,new float3(q.x,h,q.y)),style,native,proceduralRails);
        }
        bool Build(Plan plan){
            var structure=new Structure(mats);
            Unity.Entities.Entity area=Unity.Entities.Entity.Null;
            try{
                if(!MakeSurface(plan,out area)){structure.Dispose();return false;}
                var benches=BenchFactory(area,plan.height);
                bool nativeRails=SpawnRails(area,plan,style);
                Draw(structure,plan.points,plan.height,benches,!nativeRails);
                if(!CreatePark(plan,area)){
                    ClearBenches(area,true);ClearRails(area,true);
                    if(EntityManager.Exists(area))EntityManager.DestroyEntity(area);
                    structure.Dispose();return false;
                }
            }catch(Exception ex){ClearBenches(area,true);ClearRails(area,true);if(EntityManager.Exists(area))EntityManager.DestroyEntity(area);structure.Dispose();UnityEngine.Debug.LogException(ex);Status="Не удалось создать зону";return false;}
            if(editing!=null)Retire(editing.Id);
            selected=store.Commit(editing,plan,style,structure);
            if(area!=Unity.Entities.Entity.Null)surfaces[selected.Id]=area;
            editing=null;drag=-1;return true;
        }
    }
}





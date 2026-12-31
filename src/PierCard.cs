using Colossal.Mathematics;
using Game.Buildings;
using Game.Citizens;
using Game.Prefabs;
using Game.Simulation;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
namespace PierBuilder
{
    // What the card of a built pier shows and does beyond the plan: live park numbers and the camera.
    public partial class PierTool
    {
        // -1 stands for a number the game does not give, the card shows a dash.
        struct ParkLife{public int efficiency,maintenance,visitors,places;}
        ParkLife LifeOf(Pier pier){
            var life=new ParkLife{efficiency=-1,maintenance=-1,visitors=-1,places=-1};
            if(pier==null||!pier.Style.park)return life;
            var gate=GateOf(pier.Id);
            if(gate==Entity.Null||!EntityManager.HasComponent<PrefabRef>(gate))return life;
            var prefab=EntityManager.GetComponentData<PrefabRef>(gate).m_Prefab;
            if(EntityManager.HasBuffer<Efficiency>(gate))
                life.efficiency=(int)math.round(100f*BuildingUtils.GetEfficiency(EntityManager.GetBuffer<Efficiency>(gate,true)));
            if(EntityManager.HasComponent<Game.Buildings.Park>(gate)&&EntityManager.HasComponent<ParkData>(prefab)){
                int pool=EntityManager.GetComponentData<ParkData>(prefab).m_MaintenancePool;
                if(pool>0)life.maintenance=Mathf.Clamp(Mathf.CeilToInt(100f*EntityManager.GetComponentData<Game.Buildings.Park>(gate).m_Maintenance/pool),0,100);
            }
            // The rent share only matters for shops inside mixed buildings, never for a park.
            LeisureUtils.GetProviderVisitors(EntityManager,gate,prefab,1f,out int visitors,out int places);
            if(places>0){life.visitors=visitors;life.places=places;}
            return life;
        }
        string clearKey;int clearFrame;float clearLow,clearHigh;
        // -1 while there is no closed contour, the panel shows a dash. The land and the water are read again twice a second at most.
        void ReadClearance(Plan plan){
            var key=new System.Text.StringBuilder().Append(selected?.Id??0);
            foreach(var part in plan.parts)key.Append(';').Append(part.points.Count).Append(',').Append(plan.Level(part));
            string name=key.ToString();
            if(name==clearKey&&Mathf.Abs(UnityEngine.Time.frameCount-clearFrame)<30)return;
            clearKey=name;clearFrame=UnityEngine.Time.frameCount;
            var land=terrain.GetHeightData(true);
            if(waters==null)waters=World.GetOrCreateSystemManaged<WaterSystem>();
            var surface=waters.GetSurfaceData(out var wait);wait.Complete();
            bool known=waters.Loaded&&surface.isCreated&&surface.hasDepths;
            if(!Clearance.Of(plan,q=>{
                var at=new float3(q.x,plan.height,q.y);
                float ground=TerrainUtils.SampleHeight(ref land,at);
                return known?Mathf.Max(ground,WaterUtils.SampleHeight(ref surface,ref land,at)):ground;
            },out clearLow,out clearHigh))clearLow=clearHigh=-1;
        }
        // The game keeps names given by the player, saves them, and drops them with the entity.
        Game.UI.NameSystem Names=>World.GetOrCreateSystemManaged<Game.UI.NameSystem>();
        bool Nameable(Pier pier)=>pier!=null&&surfaces.TryGetValue(pier.Id,out var area)&&EntityManager.Exists(area);
        string NameOf(Pier pier)=>Nameable(pier)&&Names.TryGetCustomName(surfaces[pier.Id],out var name)?name:"";
        // The number comes along because the field may close after another pier was picked. An empty name brings the number back.
        void RenamePier(int id,string text){
            foreach(var pier in store.Items){
                if(pier.Id!=id||!Nameable(pier))continue;
                text=(text??"").Replace("\r","").Replace("\n","").Trim();
                if(text.Length>64)text=text.Substring(0,64);
                Names.SetCustomName(surfaces[id],text=="Пирс № "+id||text==Words.Of("Пирс № "+id)?"":text);
                return;
            }
        }
        int typedAt=-10;
        // Keys typed into a field belong to the field. Enter and Esc close it, so the next two frames count as well.
        bool Typing(){
            var input=Game.Input.InputManager.instance;
            if(input!=null&&input.hasInputFieldFocus)typedAt=UnityEngine.Time.frameCount;
            return UnityEngine.Time.frameCount-typedAt<3;
        }
        void FocusPier(Pier pier){
            var camera=cameraSystem?.gamePlayController;
            if(pier==null||!camera)return;
            var low=new float2(float.MaxValue);var high=new float2(float.MinValue);
            foreach(var border in pier.Borders)foreach(var point in border){
                low=math.min(low,new float2(point.x,point.y));high=math.max(high,new float2(point.x,point.y));
            }
            if(low.x>high.x)return;
            // A camera that follows someone lets go first, as the game's own panel does.
            var active=cameraSystem.activeCameraController;
            if(active!=null&&!ReferenceEquals(active,camera)){
                if(cameraSystem.orbitCameraController)cameraSystem.orbitCameraController.followedEntity=Entity.Null;
                camera.TryMatchPosition(active);
                cameraSystem.activeCameraController=camera;
            }
            float bottom=Reach(pier.Plan,-1),top=Reach(pier.Plan,1);
            var bounds=new Bounds3(new float3(low.x,bottom,low.y),new float3(high.x,top,high.y));
            camera.GlideToBounds(bounds,MathUtils.Center(bounds),.6f);
        }
    }
}

using System.Collections.Generic;
using Colossal.Mathematics;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Game.Simulation;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace PierBuilder
{
    // What the game has around the exits: walkers' lanes, traffic, buildings, land and water.
    internal sealed partial class SiteSnap
    {
        // Lanes of a tunnel below or of a bridge high above do not concern a pier.
        const float Under=1.5f,Over=4f;
        // Lamps and signs are thinner than this, people walk around them.
        const float Thin=.6f;

        internal void Around(List<Vector2> exits,List<float> far,float lowest,float highest,System.Func<Vector2,float> ground,Site site){
            site.lanes=new List<Lane>();site.roads=new List<List<Vector2>>();site.obstacles=new List<List<Vector2>>();
            // The game's index of lanes holds only those with a model of their own, such as markings. Those people walk
            // and cars drive on are listed by the roads, crossings and buildings they belong to.
            var tree=roads.GetNetSearchTree(true,out var jobs);jobs.Complete();
            var things=objects.GetStaticSearchTree(true,out jobs);jobs.Complete();
            var nets=new HashSet<Entity>();var regions=new List<Bounds2>();hits.Clear();
            for(int i=0;i<exits.Count;i++){
                var exit=exits[i];float reach=far[i]+Flight.Clear+2;
                var at=new float2(exit.x,exit.y);var region=new Bounds2(at-reach,at+reach);regions.Add(region);
                var near=new Nearby{ids=nets,region=region};tree.Iterate(ref near);
                near=new Nearby{ids=hits,region=region};things.Iterate(ref near);
            }
            var lanes=new HashSet<Entity>();
            void Collect(Entity owner){
                if(!Usable(owner)||!em.HasBuffer<Game.Net.SubLane>(owner))return;
                foreach(var item in em.GetBuffer<Game.Net.SubLane>(owner,true))lanes.Add(item.m_SubLane);
            }
            foreach(var e in nets)if(!Own(e))Collect(e);
            foreach(var e in hits){Collect(e);Thing(e,lowest,highest,site);}
            foreach(var e in lanes)Way(e,regions,highest,ground,site);
        }
        void Way(Entity e,List<Bounds2> regions,float highest,System.Func<Vector2,float> ground,Site site){
            if(!Usable(e)||em.HasComponent<Overridden>(e)||!em.HasComponent<Curve>(e)||!em.HasComponent<PrefabRef>(e)||em.HasComponent<Game.Net.ConnectionLane>(e))return;
            bool walk=em.HasComponent<Game.Net.PedestrianLane>(e);
            if(!walk&&!em.HasComponent<Game.Net.CarLane>(e)&&!em.HasComponent<Game.Net.TrackLane>(e)&&!em.HasComponent<Game.Net.ParkingLane>(e))return;
            var prefab=em.GetComponentData<PrefabRef>(e).m_Prefab;
            if(!em.HasComponent<NetLaneData>(prefab))return;
            float width=em.GetComponentData<NetLaneData>(prefab).m_Width;
            if(!(width>.05f))return;
            var curve=em.GetComponentData<Curve>(e).m_Bezier;
            var box=MathUtils.Expand(MathUtils.Bounds(curve).xz,width*.5f);
            if(!regions.Exists(region=>MathUtils.Intersect(region,box)))return;
            var middle=MathUtils.Position(curve,.5f);
            if(middle.y>highest+Over&&!walk||middle.y<ground(new Vector2(middle.x,middle.z))-Under)return;
            if(walk){
                var lane=em.GetComponentData<Game.Net.PedestrianLane>(e);
                const PedestrianLaneFlags closed=PedestrianLaneFlags.Crosswalk|PedestrianLaneFlags.Unsafe|PedestrianLaneFlags.OnWater|PedestrianLaneFlags.SideConnection;
                // Yards of buildings that let only their own people in are not for everybody.
                if((lane.m_Flags&closed)!=0||lane.m_AccessRestriction!=Entity.Null)return;
            }
            bool sidewalk=em.HasComponent<Owner>(e)&&em.HasComponent<Game.Net.Road>(em.GetComponentData<Owner>(e).m_Owner);
            var pieces=Lane.Pieces(t=>{var p=MathUtils.Position(curve,t);return new Vector3(p.x,p.y,p.z);},width,sidewalk,Id(e));
            if(walk)site.lanes.AddRange(pieces);
            else foreach(var piece in pieces)site.roads.Add(piece.Outline());
        }
        // The net along the walkways of a pier is no path of the city.
        bool Own(Entity e)=>em.HasComponent<PierWalk>(e)&&em.GetComponentData<PierWalk>(e).pier is var pier&&pier!=Entity.Null&&em.Exists(pier);
        internal static ulong Id(Entity e)=>(ulong)(uint)e.Index<<32|(uint)e.Version;
        internal static Entity Of(ulong id)=>new Entity{Index=(int)(uint)(id>>32),Version=(int)(uint)id};
        internal bool Alive(Entity e)=>e!=Entity.Null&&Usable(e);
        void Thing(Entity e,float lowest,float highest,Site site){
            if(!Usable(e)||em.HasComponent<Overridden>(e)||!em.HasComponent<Game.Objects.Transform>(e)||!em.HasComponent<PrefabRef>(e))return;
            // Boats give way to the stairs, not the other way round.
            if(em.HasComponent<PierBoat>(e))return;
            // The pier goes through trees everywhere, its stairs do too. The park service of a pier stands hidden at the exit itself.
            if(em.HasComponent<Game.Tools.Hidden>(e)||em.HasComponent<Game.Objects.Plant>(e))return;
            var prefab=em.GetComponentData<PrefabRef>(e).m_Prefab;
            if(!em.HasComponent<ObjectGeometryData>(prefab))return;
            var shape=em.GetComponentData<ObjectGeometryData>(prefab);
            const Game.Objects.GeometryFlags open=Game.Objects.GeometryFlags.Marker|Game.Objects.GeometryFlags.WalkThrough;
            if((shape.m_Flags&open)!=0||(shape.m_Flags&Game.Objects.GeometryFlags.Physical)==0)return;
            var size=shape.m_Bounds.max-shape.m_Bounds.min;
            if(math.max(size.x,size.z)<Thin)return;
            var at=em.GetComponentData<Game.Objects.Transform>(e);
            if(at.m_Position.y+shape.m_Bounds.max.y<lowest||at.m_Position.y+shape.m_Bounds.min.y>highest+Over)return;
            var q=Game.Objects.ObjectUtils.CalculateBaseCorners(at.m_Position,at.m_Rotation,shape.m_Bounds);
            site.obstacles.Add(new List<Vector2>{new Vector2(q.a.x,q.a.z),new Vector2(q.b.x,q.b.z),new Vector2(q.c.x,q.c.z),new Vector2(q.d.x,q.d.z)});
        }
    }

    public partial class PierTool
    {
        WaterSystem waters;
        // The preview is drawn on every move of the pointer, so what stands around the exits is read again only now and then.
        Site around;string aroundKey;int aroundFrame;
        const int Fresh=30;
        // The stairs of a pier. now: read the surroundings again, for a pier that is about to be built or was just loaded.
        internal List<Link> Links(Plan plan,bool now=false)=>Links(plan,now,out _);
        List<Link> Links(Plan plan,bool now,out List<Aim> aims){
            aims=new List<Aim>();
            if(plan==null)return null;
            var site=new Site();
            var land=terrain.GetHeightData(true);
            site.ground=q=>TerrainUtils.SampleHeight(ref land,new float3(q.x,plan.height,q.y));
            if(waters==null)waters=World.GetOrCreateSystemManaged<WaterSystem>();
            var surface=waters.GetSurfaceData(out var wait);wait.Complete();
            bool known=waters.Loaded&&surface.isCreated&&surface.hasDepths;
            site.dry=q=>known?WaterUtils.SampleDepth(ref surface,new float3(q.x,plan.height,q.y))<.05f:(bool?)null;
            site.water=q=>known?WaterUtils.SampleHeight(ref surface,ref land,new float3(q.x,plan.height,q.y)):float.NaN;
            var exits=Stairs.Exits(plan,out var far);
            if(exits.Count>0){
                float low=float.MaxValue,high=float.MinValue;
                var key=new System.Text.StringBuilder();
                foreach(var part in plan.parts){float level=plan.Level(part);low=Mathf.Min(low,level);high=Mathf.Max(high,level);}
                // Half a metre is less than the margin around the region.
                for(int i=0;i<exits.Count;i++)key.Append(Mathf.RoundToInt(exits[i].x*2)).Append(',').Append(Mathf.RoundToInt(exits[i].y*2)).Append(',').Append(Mathf.RoundToInt(far[i])).Append(';');
                key.Append(Mathf.RoundToInt(low)).Append(',').Append(Mathf.RoundToInt(high));
                string name=key.ToString();
                if(now||around==null||name!=aroundKey||UnityEngine.Time.frameCount-aroundFrame>Fresh){
                    around=new Site();aroundKey=name;aroundFrame=UnityEngine.Time.frameCount;
                    this.site.Around(exits,far,low-Stairs.Most,high,site.ground,around);
                }
                site.lanes=around.lanes;site.roads=around.roads;site.obstacles=new List<List<Vector2>>(around.obstacles);
                // Other piers are the mod's own, the game does not list them.
                foreach(var item in store.Items)if(item!=editing&&item.Plan!=plan)
                    foreach(var part in item.Plan.parts)site.obstacles.Add(part.points);
            }
            return Stairs.Of(plan,site,out aims);
        }

        // The stairs every built pier was drawn with. Rail colours are painted all the time and must not count them anew.
        readonly Dictionary<int,List<Link>> builtLinks=new Dictionary<int,List<Link>>();
        readonly Dictionary<int,string> builtPaths=new Dictionary<int,string>();
        List<Link> previewLinks;List<Aim> previewAims;
        List<Link> Built(Pier item){
            if(!builtLinks.TryGetValue(item.Id,out var links)){
                links=Links(item.Plan,false,out var aims);Remember(item.Id,links,aims);
            }
            return links;
        }
        void Remember(int id,List<Link> links,List<Aim> aims){
            builtLinks[id]=links;builtPaths[id]=Stairs.Paths(aims);
            watch.Forget(id);if(!fresh.Contains(id))fresh.Add(id);
        }
        void ForgetStairs(int id){builtLinks.Remove(id);builtPaths.Remove(id);watch.Forget(id);fresh.Remove(id);tries.Remove(id);renewal.Forget(id);}
        void ForgetStairs(){
            builtLinks.Clear();builtPaths.Clear();watch.Clear();fresh.Clear();tries.Clear();renewal.Clear();recheck.Stop();previewLinks=null;around=null;
        }
        // Right after loading the water may not be there yet, and the saved walking area may lead to a path that is gone.
        // The stairs are counted again a little later, and the areas, the rails and the look follow them.
        readonly Recheck recheck=new Recheck();
        internal void FinishStairs(){
            if(!recheck.Active||!Ready||restore||!recheck.Due())return;
            bool waiting=false;
            foreach(var item in new List<Pier>(store.Items)){
                var links=Links(item.Plan,true,out var aims);
                bool unsure=aims.Exists(aim=>aim.waiting);waiting|=unsure;
                // What is saved stays until everything is known, or until there is nothing more to wait for.
                if(!unsure||recheck.Last)Renew(item,links,aims);
            }
            recheck.Done(waiting);
        }
        // Everything of a built pier that depends on its stairs. What it was built with is replaced only when all of it worked.
        readonly Renewal renewal=new Renewal();
        bool Renew(Pier item,List<Link> links,List<Aim> aims,bool moved=false){
            int id=item.Id;
            if(item==editing){renewal.Need(id);return false;}
            bool known=builtLinks.TryGetValue(id,out var before);
            bool placed=surfaces.TryGetValue(id,out var area)&&EntityManager.Exists(area);
            void Show(){
                builtLinks[id]=links;
                try{
                    // The gaps in the rails and the places of the benches were left for the old stairs.
                    if(placed){
                        ClearBenches(area);
                        if(EntityManager.HasBuffer<PierBenchLink>(area))EntityManager.GetBuffer<PierBenchLink>(area).Clear();
                        // Otherwise FinishRails puts them up when the fences are ready.
                        if(!railsPending){ClearRails(area);SpawnRails(area,item.Plan,links);}
                    }
                    if(!RedrawPier(item))throw new System.InvalidOperationException("pier "+id+" was not redrawn");
                    ShowBenches(id,true);ShowRails(id,true);
                }catch{
                    if(known)builtLinks[id]=before;else builtLinks.Remove(id);
                    throw;
                }
            }
            bool differs=moved||!known||Stairs.Text(before)!=Stairs.Text(links);
            bool done=renewal.Run(id,UnityEngine.Time.unscaledTime,differs,
                ()=>placed?SyncZones(item,area,links):ZoneSync.Same,Show,
                error=>{if(error!=null)PierLog.Error(error);else PierLog.Warn("zones of pier "+id+" cannot follow the stairs yet, trying again later");});
            if(done){Remember(id,links,aims);if(differs)AskBoats(id,false);}
            return done;
        }

        // Once a second one pier is looked at: a path beside it may have come or gone, and its way there is kept joined.
        readonly Watch watch=new Watch();
        readonly List<int> fresh=new List<int>();
        readonly Dictionary<int,int> tries=new Dictionary<int,int>();
        const int Tries=20;
        int turn;
        float nextUpkeep;
        internal void KeepExits(){
            if(!Ready||restore||recheck.Active||UnityEngine.Time.unscaledTime<nextUpkeep)return;
            nextUpkeep=UnityEngine.Time.unscaledTime+1f;
            DropTies();
            float now=UnityEngine.Time.unscaledTime;
            var items=new List<Pier>(store.Items);
            items.RemoveAll(p=>p==editing||!surfaces.TryGetValue(p.Id,out var e)||!EntityManager.Exists(e));
            if(items.Count==0)return;
            // Whatever is out of line comes first. Its tries are spaced out, so the others get their turn.
            Pier item=items.Find(p=>renewal.Due(p.Id,now));
            while(item==null&&fresh.Count>0){item=items.Find(p=>p.Id==fresh[0]);fresh.RemoveAt(0);}
            if(item==null)item=items[turn++%items.Count];
            // Old areas are never joined to new exits, even when the paths look the same as right after loading.
            if(renewal.Waits(item.Id)&&!renewal.Due(item.Id,now))return;
            var area=surfaces[item.Id];
            var links=Links(item.Plan,true,out var aims);
            if(renewal.Waits(item.Id)){Renew(item,links,aims);return;}
            string seen=Stairs.Paths(aims);
            if(!builtPaths.TryGetValue(item.Id,out var known)||known!=seen){
                if(aims.Exists(aim=>aim.waiting))return;
                if(watch.Change(item.Id,seen))Renew(item,links,aims);else fresh.Insert(0,item.Id);
                return;
            }
            watch.Forget(item.Id);
            LayAxis(item,area,links,aims);
            bool tied=TieExits(item,area,aims);
            KeepSpots(item,area,aims);
            if(tied){tries.Remove(item.Id);return;}
            // The lanes of a new area appear a frame or two after it.
            tries.TryGetValue(item.Id,out int count);tries[item.Id]=++count;
            if(count<Tries)fresh.Add(item.Id);
            else if(count==Tries)PierLog.Warn("an exit of pier "+item.Id+" is not joined to its path");
        }
    }
}

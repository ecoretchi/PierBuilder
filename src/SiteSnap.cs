using Game.Common;
using Game.Prefabs;
using Game.Net;
using Colossal.Collections;
using Colossal.Mathematics;
using Unity.Mathematics;
using Unity.Entities;
using UnityEngine;
using System.Collections.Generic;
using Mask=Game.Tools.Snap;

namespace PierBuilder
{
    // Only query the part of the spatial index below the pointer.
    internal sealed partial class SiteSnap
    {
        readonly EntityManager em;
        readonly Game.Net.SearchSystem roads;
        readonly Game.Objects.SearchSystem objects;
        readonly Game.Areas.SearchSystem areas;
        readonly Game.Zones.SearchSystem zones;
        readonly HashSet<Entity> hits=new HashSet<Entity>();
        struct Nearby : INativeQuadTreeIterator<Entity,QuadTreeBoundsXZ>,
            INativeQuadTreeIterator<Game.Areas.AreaSearchItem,QuadTreeBoundsXZ>,
            INativeQuadTreeIterator<Entity,Bounds2>
        {
            internal Bounds2 region;
            internal HashSet<Entity> ids;
            public bool Intersect(Bounds2 b)=>MathUtils.Intersect(region,b);
            public bool Intersect(QuadTreeBoundsXZ b)=>Intersect(b.m_Bounds.xz);
            public void Iterate(QuadTreeBoundsXZ b,Entity entity){if(Intersect(b))ids.Add(entity);}
            public void Iterate(QuadTreeBoundsXZ b,Game.Areas.AreaSearchItem item){if(Intersect(b))ids.Add(item.m_Area);}
            public void Iterate(Bounds2 b,Entity entity){if(Intersect(b))ids.Add(entity);}
        }
        public SiteSnap(World w){
            em=w.EntityManager;
            roads=w.GetOrCreateSystemManaged<Game.Net.SearchSystem>();
            objects=w.GetOrCreateSystemManaged<Game.Objects.SearchSystem>();
            areas=w.GetOrCreateSystemManaged<Game.Areas.SearchSystem>();
            zones=w.GetOrCreateSystemManaged<Game.Zones.SearchSystem>();
        }
        internal bool Frontage(float3 entrance,out Game.Objects.Transform result){
            result=default;float distance=144;
            hits.Clear();
            var region=new Nearby{ids=hits,region=new Bounds2(entrance.xz-12,entrance.xz+12)};
            var tree=zones.GetSearchTree(true,out var jobs);jobs.Complete();tree.Iterate(ref region);
            foreach(var e in hits){
                if(!Usable(e)||!em.HasComponent<Game.Zones.Block>(e)||!em.HasBuffer<Game.Zones.Cell>(e))continue;
                var block=em.GetComponentData<Game.Zones.Block>(e);
                var cells=em.GetBuffer<Game.Zones.Cell>(e,true);
                if(block.m_Size.x<=0)continue;
                for(int i=0;i<cells.Length;i++){
                    const Game.Zones.CellFlags needed=Game.Zones.CellFlags.Roadside|Game.Zones.CellFlags.Visible;
                    const Game.Zones.CellFlags exclude=Game.Zones.CellFlags.Blocked|Game.Zones.CellFlags.Occupied|Game.Zones.CellFlags.Overridden|Game.Zones.CellFlags.Updating;
                    if((cells[i].m_State&(needed|exclude))!=needed)continue;
                    var p=Game.Zones.ZoneUtils.GetCellPosition(block,new int2(i%block.m_Size.x,i/block.m_Size.x));
                    float d=math.distancesq(p.xz,entrance.xz);
                    if(d>=distance)continue;
                    distance=d;result=new Game.Objects.Transform{m_Position=p,m_Rotation=Game.Zones.ZoneUtils.GetRotation(block)};
                }
            }
            if(distance<144)return true;
            return PathFrontage(entrance,out result);
        }
        bool PathFrontage(float3 entrance,out Game.Objects.Transform result){
            result=default;float distance=144;
            hits.Clear();
            var region=new Nearby{ids=hits,region=new Bounds2(entrance.xz-12,entrance.xz+12)};
            var tree=roads.GetNetSearchTree(true,out var jobs);jobs.Complete();tree.Iterate(ref region);
            foreach(var e in hits){
                if(!Usable(e)||Own(e)||!em.HasComponent<Curve>(e)||!em.HasComponent<PrefabRef>(e))continue;
                var prefab=em.GetComponentData<PrefabRef>(e).m_Prefab;
                if(!em.HasComponent<NetData>(prefab))continue;
                var net=em.GetComponentData<NetData>(prefab);
                var layers=net.m_RequiredLayers|net.m_ConnectLayers;
                if((layers&Layer.Pathway)==0||(layers&Layer.Road)!=0)continue;
                var curve=em.GetComponentData<Curve>(e).m_Bezier;
                float along=MathUtils.Distance(curve.xz,entrance.xz,out float pos);
                float d=along*along;
                if(d>=distance)continue;
                var point=MathUtils.Position(curve,pos);
                var tangent=MathUtils.Tangent(curve,pos);
                var side=math.normalizesafe(new float3(-tangent.z,0,tangent.x));
                if(math.dot(side,entrance-point)<0)side=-side;
                var spot=point+side*2.5f;
                distance=d;
                result=new Game.Objects.Transform{m_Position=spot,m_Rotation=quaternion.LookRotationSafe(math.normalizesafe(entrance-spot),math.up())};
            }
            return distance<144;
        }
        float2 cursor,chosen,aim;
        float best;
        internal string Label;
        internal Vector2 Axis;
        void Offer(float2 point,string name){
            float d=math.distancesq(point,cursor);
            if(d>=best||!math.isfinite(d))return;
            best=d;chosen=point;Label=name;Axis=new Vector2(aim.x,aim.y);
        }
        void Edge(float3 a,float3 b,string name){
            var delta=b.xz-a.xz;
            float t=math.saturate(math.dot(cursor-a.xz,delta)/math.max(.0001f,math.lengthsq(delta)));
            aim=math.normalizesafe(delta);
            Offer(a.xz+t*delta,name);
        }
        void Road(Bezier4x3 c){
            if(MathUtils.Distance(c.xz,cursor,out float pos)<1.5f){
                aim=math.normalizesafe(MathUtils.Tangent(c,pos).xz);
                Offer(MathUtils.Position(c,pos).xz,"Край дороги");
            }
        }
        void Junction(EdgeNodeGeometry g){
            Road(g.m_Left.m_Left);Road(g.m_Right.m_Right);
            if(g.m_MiddleRadius>0){Road(g.m_Left.m_Right);Road(g.m_Right.m_Left);}
        }
        bool Usable(Entity e)=>em.Exists(e)&&!em.HasComponent<Deleted>(e)&&!em.HasComponent<Game.Tools.Temp>(e)&&!em.HasComponent<PierBoat>(e);
        internal Vector2 Find(Vector2 position,Mask mask,IEnumerable<Pier> piers,Pier exclude){
            cursor=chosen=new float2(position.x,position.y);best=1.44f;Label=null;Axis=default;aim=default;
            var nearby=new Nearby{region=new Bounds2(cursor-2,cursor+2),ids=hits};
            hits.Clear();
            if((mask&Mask.NetSide)!=0){
                var tree=roads.GetNetSearchTree(true,out var jobs);jobs.Complete();tree.Iterate(ref nearby);
                foreach(var e in hits){
                    if(!Usable(e)||Own(e)||!em.HasComponent<EdgeGeometry>(e))continue;
                    if(em.HasComponent<Composition>(e)){
                        var c=em.GetComponentData<Composition>(e).m_Edge;
                        if(em.HasComponent<NetCompositionData>(c)&&(em.GetComponentData<NetCompositionData>(c).m_Flags.m_General&CompositionFlags.General.Tunnel)!=0)continue;
                    }
                    var g=em.GetComponentData<EdgeGeometry>(e);
                    Road(g.m_Start.m_Left);Road(g.m_Start.m_Right);Road(g.m_End.m_Left);Road(g.m_End.m_Right);
                    if(em.HasComponent<StartNodeGeometry>(e))Junction(em.GetComponentData<StartNodeGeometry>(e).m_Geometry);
                    if(em.HasComponent<EndNodeGeometry>(e))Junction(em.GetComponentData<EndNodeGeometry>(e).m_Geometry);
                }
            }
            if((mask&Mask.ObjectSide)!=0){
                hits.Clear();
                var tree=objects.GetStaticSearchTree(true,out var jobs);jobs.Complete();tree.Iterate(ref nearby);
                foreach(var e in hits){
                    if(!Usable(e)||!em.HasComponent<PrefabRef>(e)||!em.HasComponent<Game.Objects.Transform>(e))continue;
                    var prefab=em.GetComponentData<PrefabRef>(e).m_Prefab;
                    if(!em.HasComponent<ObjectGeometryData>(prefab))continue;
                    var geometry=em.GetComponentData<ObjectGeometryData>(prefab);
                    if((geometry.m_Flags&Game.Objects.GeometryFlags.Circular)!=0)continue;
                    var tr=em.GetComponentData<Game.Objects.Transform>(e);
                    var bounds=geometry.m_Bounds;
                    if(em.HasComponent<BuildingData>(prefab)){
                        float2 half=(float2)em.GetComponentData<BuildingData>(prefab).m_LotSize*4;
                        bounds.min.xz=-half;bounds.max.xz=half;
                    }
                    var q=Game.Objects.ObjectUtils.CalculateBaseCorners(tr.m_Position,tr.m_Rotation,bounds);
                    Edge(q.a,q.b,"Объект");Edge(q.b,q.c,"Объект");Edge(q.c,q.d,"Объект");Edge(q.d,q.a,"Объект");
                }
            }
            if((mask&Mask.ExistingGeometry)!=0){
                hits.Clear();
                var tree=areas.GetSearchTree(true,out var jobs);jobs.Complete();tree.Iterate(ref nearby);
                foreach(var e in hits){
                    if(!Usable(e)||em.HasComponent<PierRecord>(e)||!em.HasBuffer<Game.Areas.Node>(e))continue;
                    var nodes=em.GetBuffer<Game.Areas.Node>(e,true);
                    for(int i=0;i<nodes.Length;i++)Edge(nodes[i].m_Position,nodes[(i+1)%nodes.Length].m_Position,"Граница области");
                }
                foreach(var pier in piers){
                    if(pier==exclude)continue;
                    foreach(var p in pier.Borders)for(int i=0;i<p.Count;i++){
                        var a=p[i];var b=p[(i+1)%p.Count];
                        Edge(new float3(a.x,0,a.y),new float3(b.x,0,b.y),"Край пирса");
                    }
                }
            }
            if((mask&Mask.ZoneGrid)!=0){
                hits.Clear();nearby.region=new Bounds2(cursor-6,cursor+6);
                var tree=zones.GetSearchTree(true,out var jobs);jobs.Complete();tree.Iterate(ref nearby);
                foreach(var e in hits){
                    if(!Usable(e)||!em.HasComponent<Game.Zones.Block>(e)||!em.HasBuffer<Game.Zones.Cell>(e))continue;
                    var block=em.GetComponentData<Game.Zones.Block>(e);
                    if(math.any(block.m_Size<=0))continue;
                    var ij=math.clamp(Game.Zones.ZoneUtils.GetCellIndex(block,cursor),0,block.m_Size-1);
                    int index=ij.x+ij.y*block.m_Size.x;
                    var cells=em.GetBuffer<Game.Zones.Cell>(e,true);
                    if(index>=cells.Length||(cells[index].m_State&Game.Zones.CellFlags.Visible)==0)continue;
                    float2 center=Game.Zones.ZoneUtils.GetCellPosition(block,ij).xz;
                    float2 u=block.m_Direction,v=new float2(-u.y,u.x);
                    float2 d=cursor-center;
                    float x=math.dot(d,u),y=math.dot(d,v);
                    float dx=(x<0?-4:4)-x,dy=(y<0?-4:4)-y;
                    if(math.max(math.abs(dx),math.abs(dy))<1.1f){aim=default;Offer(cursor+u*dx+v*dy,"Угол клетки");}
                    else if(math.abs(x)<=5&&math.abs(y)<=5){
                        bool along=math.abs(dx)<math.abs(dy);
                        aim=along?v:u;
                        Offer(cursor+(along?u*dx:v*dy),"Сетка зонирования");
                    }
                }
            }
            return new Vector2(chosen.x,chosen.y);
        }
    }
}


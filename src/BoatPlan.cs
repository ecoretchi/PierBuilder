using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Preview and Cancel never touch what is built.
    internal enum BoatIntent { Preview, Cancel, Apply, RemoveOwner }
    // Forget drops a record without touching any object: there is none, or it is not ours.
    internal enum BoatAct { Keep, Forget, Remove, Move, Replace, Create }
    // Why a boat stays as it is, or is not placed yet, although the layout asks for something else.
    internal enum BoatWait { None, Depth, Water, Model, Room }

    // A record of a boat built earlier. The id is that of the object in the running game.
    internal struct HeldBoat
    {
        internal long id;
        internal string owner,branch,berth,model;
        internal bool alive;
        internal Vector2 origin,forward;
        internal float height;
    }

    internal struct BoatStep
    {
        internal BoatAct act;
        internal BoatWait wait;
        // Zero when nothing is built yet.
        internal long id;
        internal string branch,berth;
        // What has to stand there afterwards. Null when nothing has to.
        internal BoatModel model;
        internal Vector2 origin,forward;
        internal float height;
    }

    // The difference between the boats of one pier and the layout. Decides, but does nothing itself.
    internal sealed class BoatPlan
    {
        const float Near=.002f,Level=.05f,Turn=.0005f;
        // Removals come first, so nothing is put where something still stands.
        internal readonly List<BoatStep> steps=new List<BoatStep>();
        // Filled places with nothing built that have to wait. No object belongs to them.
        internal readonly List<BoatStep> waiting=new List<BoatStep>();
        internal int Changes{get{int n=0;foreach(var s in steps)if(s.act!=BoatAct.Keep)n++;return n;}}

        // Built boats to be seen while the pier is edited: those that Apply would leave as they are. The chosen contour shows
        // the places of its boats instead.
        internal HashSet<long> Seen(string chosen){
            var seen=new HashSet<long>();
            foreach(var s in steps)if(s.act==BoatAct.Keep&&s.id!=0&&s.branch!=chosen)seen.Add(s.id);
            return seen;
        }

        internal static BoatPlan Make(BoatIntent intent,string owner,IReadOnlyList<HeldBoat> held,MarinaScene scene=null,Berths layout=null){
            var plan=new BoatPlan();
            if(intent==BoatIntent.Preview||intent==BoatIntent.Cancel)return plan;
            // Without a plan there is no telling what was removed on purpose.
            if(intent==BoatIntent.Apply&&(scene==null||layout==null))return plan;
            var own=Own(plan,owner,held);
            if(intent==BoatIntent.RemoveOwner){foreach(var h in own)plan.Drop(h);plan.Sort();return plan;}
            var berths=new Dictionary<string,Berth>(StringComparer.Ordinal);
            foreach(var b in layout.all)berths[b.key]=b;
            var at=new Dictionary<string,List<HeldBoat>>(StringComparer.Ordinal);
            foreach(var h in own){
                // The grid does not depend on the depth: a branch, a side or a place that is gone was taken away.
                if(h.berth==null||!berths.TryGetValue(h.berth,out var b)||b.branch!=h.branch){plan.Drop(h);continue;}
                if(!at.TryGetValue(h.berth,out var list))at[h.berth]=list=new List<HeldBoat>();
                list.Add(h);
            }
            bool ready=scene.depth!=null&&scene.depthReady;
            var open=new List<(BoatStep step,HeldBoat? held)>();
            foreach(var section in scene.sections)foreach(var b in layout.all){
                if(b.branch!=section.id)continue;
                HeldBoat? here=null;
                if(at.TryGetValue(b.key,out var list)){
                    here=Best(list,b,section);
                    foreach(var h in list)if(h.id!=here.Value.id)plan.Drop(h);
                }
                open.Add((Decide(section,b,here,ready),here));
            }
            plan.Room(open,scene);
            foreach(var (step,_) in open){
                if(step.id!=0||step.act==BoatAct.Create)plan.steps.Add(step);
                else if(step.wait!=BoatWait.None)plan.waiting.Add(step);
            }
            plan.Sort();return plan;
        }
        // Records of this pier with a living object of its own, each object once.
        static List<HeldBoat> Own(BoatPlan plan,string owner,IReadOnlyList<HeldBoat> held){
            var own=new List<HeldBoat>();
            if(held==null)return own;
            var foreign=new HashSet<long>();var seen=new HashSet<long>();
            foreach(var h in held)if(h.owner!=owner)foreign.Add(h.id);
            foreach(var h in held){
                if(h.owner!=owner)continue;
                if(h.id==0||!h.alive||foreign.Contains(h.id)||!seen.Add(h.id))
                    plan.steps.Add(new BoatStep{act=BoatAct.Forget,id=h.id,branch=h.branch,berth=h.berth});
                else own.Add(h);
            }
            return own;
        }
        void Drop(HeldBoat h)=>steps.Add(new BoatStep{act=BoatAct.Remove,id=h.id,branch=h.branch,berth=h.berth});
        // Two boats in one place: the one that needs the least done to it stays.
        static HeldBoat Best(List<HeldBoat> list,Berth b,MarinaSection section){
            string model=b.type<0?null:section.boats.types[b.type].key;
            int Rank(HeldBoat h)=>h.model!=model?2:(h.origin-b.origin).magnitude>Near?1:0;
            var best=list[0];
            foreach(var h in list){int by=Rank(h).CompareTo(Rank(best));if(by<0||by==0&&h.id<best.id)best=h;}
            return best;
        }
        static BoatStep Decide(MarinaSection section,Berth b,HeldBoat? held,bool ready){
            var types=section.boats.types;
            var want=b.filled?types[b.type]:null;
            var step=new BoatStep{branch=b.branch,berth=b.key,act=BoatAct.Keep};
            float? water=section.water is float w&&Finite(w)?w:(float?)null;
            // What a boat still lacks to be put where the layout wants it. A place that is moved or
            // exchanged without it would get a stale height or lose a boat that nothing can replace.
            var lack=!b.visible?BoatWait.Model:!ready?BoatWait.Depth:water==null?BoatWait.Water:BoatWait.None;
            if(held==null){
                if(want==null)return step;
                step.model=want;step.origin=b.origin;step.forward=b.forward;step.height=(water??0)+want.lift;
                step.wait=lack;
                if(step.wait==BoatWait.None)step.act=BoatAct.Create;
                return step;
            }
            var h=held.Value;
            step.id=h.id;step.origin=h.origin;step.forward=h.forward;step.height=h.height;
            int kind=types.FindIndex(t=>t.key==h.model);
            step.model=kind<0?null:types[kind];
            bool same=want!=null&&want.key==h.model;
            // The player no longer wants this boat, whatever the water is like.
            bool dropped=kind<0||section.boats.fill<=0||b.barred||!b.Open&&Berths.Barred(section.boats.bars,Hull(types[kind],h.origin,h.forward));
            // Too little is known to say that the boat has to go. Part of the depth missing also moves
            // the filling elsewhere, so while it is being measured no known place is a verdict either.
            bool doubt=!dropped&&!same&&(b.unsure.Contains(kind)||!ready&&(b.Open||b.issue==BerthIssue.UnknownDepth));
            if(doubt){step.wait=BoatWait.Depth;return step;}
            if(want==null||dropped&&lack!=BoatWait.None){step.act=BoatAct.Remove;step.model=null;return step;}
            // A boat of the right model may move before the depth is measured: its place has passed the check.
            if(lack!=BoatWait.None&&!(same&&lack==BoatWait.Depth&&water!=null)){step.wait=lack;return step;}
            float height=water.Value+want.lift;
            // Broken numbers in a record count as a wrong place.
            if(same&&(h.origin-b.origin).magnitude<=Near&&(h.forward-b.forward).magnitude<=Turn&&Math.Abs(h.height-height)<=Level)return step;
            step.act=same?BoatAct.Move:BoatAct.Replace;step.model=want;
            step.origin=b.origin;step.forward=b.forward;step.height=height;
            return step;
        }
        // The layout does not know the boats that only stay for want of data. Nothing is put onto them.
        void Room(List<(BoatStep step,HeldBoat? held)> open,MarinaScene scene){
            var stay=new List<(string berth,List<Vector2> hull)>();
            void Stay(string berth,HeldBoat h){
                var model=scene.sections.Find(s=>s.id==h.branch)?.boats.types.Find(t=>t.key==h.model);
                if(model!=null)stay.Add((berth,Hull(model,h.origin,h.forward)));
            }
            foreach(var (step,held) in open)if(held!=null&&step.act==BoatAct.Keep&&step.wait!=BoatWait.None)Stay(step.berth,held.Value);
            // Every boat held back may stand in the way of the next one.
            for(int from=0,to=stay.Count;from<to;from=to,to=stay.Count)
                for(int i=0;i<open.Count;i++){
                    var (step,held)=open[i];
                    if(step.act!=BoatAct.Create&&step.act!=BoatAct.Move&&step.act!=BoatAct.Replace)continue;
                    var hull=Hull(step.model,step.origin,step.forward);bool hit=false;
                    for(int k=from;k<to&&!hit;k++)hit=stay[k].berth!=step.berth&&Join.InteriorsOverlap(hull,stay[k].hull);
                    if(!hit)continue;
                    step.act=BoatAct.Keep;step.wait=BoatWait.Room;
                    if(held!=null){
                        var h=held.Value;step.origin=h.origin;step.forward=h.forward;step.height=h.height;
                        step.model=scene.sections.Find(s=>s.id==h.branch).boats.types.Find(t=>t.key==h.model);
                        Stay(step.berth,h);
                    }
                    open[i]=(step,held);
                }
        }
        static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
        static List<Vector2> Hull(BoatModel m,Vector2 origin,Vector2 forward){
            var right=new Vector2(forward.y,-forward.x);
            Vector2 At(float x,float z)=>origin+right*x+forward*z;
            return new List<Vector2>{At(m.min.x,m.min.z),At(m.max.x,m.min.z),At(m.max.x,m.max.z),At(m.min.x,m.max.z)};
        }
        void Sort()=>steps.Sort((a,b)=>{
            int by=a.act.CompareTo(b.act);
            if(by==0)by=string.CompareOrdinal(a.berth,b.berth);
            return by!=0?by:a.id.CompareTo(b.id);
        });
    }
}

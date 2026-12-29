using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // When the stairs are counted again after loading: first after a short rest, then every so often while the water
    // is not known, and never longer than the whole term. The term runs from the start and nothing puts it back.
    internal sealed class Recheck
    {
        internal const int First=60,Period=30,Term=1200;
        int age=-1,next;
        internal bool Active=>age>=0;
        internal bool Last=>age>=Term;
        internal void Start(){age=0;next=First;}
        internal void Stop()=>age=-1;
        // Called every frame. True when it is time to look.
        internal bool Due(){
            if(age<0)return false;
            age++;return age>=next||age>=Term;
        }
        internal void Done(bool waiting){
            if(age<0)return;
            if(!waiting||age>=Term)age=-1;else next=age+Period;
        }
    }

    // While a road is being redrawn its lanes come and go. A change counts when it is seen twice in a row.
    internal sealed class Watch
    {
        readonly Dictionary<int,string> seen=new Dictionary<int,string>();
        internal bool Change(int id,string now){
            if(seen.TryGetValue(id,out var last)&&last==now){seen.Remove(id);return true;}
            seen[id]=now;return false;
        }
        internal void Forget(int id)=>seen.Remove(id);
        internal void Clear()=>seen.Clear();
    }

    // What came of bringing the areas of a pier in line with its stairs. Refused: nothing was touched, they are still the old ones.
    internal enum ZoneSync { Same, Changed, Refused }

    // Piers whose areas, rails and look are not yet known to match their stairs. Until they do, no exit of theirs may be joined
    // to a path. After a refusal the next try waits, twice as long each time, and it is never given up.
    internal sealed class Renewal
    {
        internal const float Shortest=2,Longest=30;
        sealed class Debt{internal float due=float.MinValue,rest=Shortest;internal bool redraw;}
        readonly Dictionary<int,Debt> debts=new Dictionary<int,Debt>();
        internal void Need(int id){if(!debts.ContainsKey(id))debts[id]=new Debt();}
        internal bool Waits(int id)=>debts.ContainsKey(id);
        internal bool Due(int id,float now)=>debts.TryGetValue(id,out var debt)&&now>=debt.due;
        internal void Forget(int id)=>debts.Remove(id);
        internal void Clear()=>debts.Clear();
        // The areas go first and the look follows, so a refusal leaves both as they were. An error after the areas are done
        // is remembered too: the next try finds them the same and still has to redraw. True when all of it is in line.
        internal bool Run(int id,float now,bool differs,Func<ZoneSync> sync,Action show,Action<Exception> report){
            Need(id);var debt=debts[id];
            bool done=false;
            try{
                var result=sync();
                if(result!=ZoneSync.Refused){
                    debt.redraw|=differs||result==ZoneSync.Changed;
                    if(debt.redraw)show();
                    done=true;
                }else if(debt.rest==Shortest)report(null);
            }catch(Exception error){debt.redraw=true;report(error);}
            if(done){debts.Remove(id);return true;}
            debt.due=now+debt.rest;debt.rest=Math.Min(debt.rest*2,Longest);
            return false;
        }
    }

    internal static class ZoneMatch
    {
        // Which of the zones there are becomes which of the wanted ones, -1 for a new one. Whatever is left over has to go.
        internal static List<int> Reuse(List<bool> have,List<bool> want,out List<int> spare){
            var use=new List<int>();var taken=new bool[have.Count];
            foreach(bool park in want){
                int found=-1;
                for(int i=0;i<have.Count&&found<0;i++)if(!taken[i]&&have[i]==park)found=i;
                if(found>=0)taken[found]=true;
                use.Add(found);
            }
            spare=new List<int>();
            for(int i=0;i<have.Count;i++)if(!taken[i])spare.Add(i);
            return use;
        }
        internal static bool Same(List<Vector3> nodes,List<Vector2> outline,Func<int,float> level){
            if(nodes.Count!=outline.Count)return false;
            for(int i=0;i<nodes.Count;i++)
                if((nodes[i]-new Vector3(outline[i].x,level(i),outline[i].y)).magnitude>.01f)return false;
            return true;
        }
    }

    // The game joins a path to a walking area only where the path ends inside it. Stairs mostly reach a sidewalk
    // somewhere along its length, so the mod lays a short lane of its own from there to a lane of the area.
    internal struct Tie
    {
        // Lane of the area and the place on it.
        internal int lane;
        internal float at;
        // The curve from the path to the area.
        internal Vector3 a,b,c,d;
        internal Vector3 Point(float t){
            float s=1-t;return a*(s*s*s)+b*(3*s*s*t)+c*(3*s*t*t)+d*(t*t*t);
        }
        const int Marks=16;
        // How far inside the exit a lane turns when the path touches the deck itself.
        const float Inside=.3f;

        // A path that ends right at the exit, inside the area, is joined to it by the game. The mod's own join would be the second one.
        internal static bool Stock(Aim aim,Vector3 end){
            var off=new Vector2(end.x,end.z)-aim.target;
            return Math.Abs(Vector2.Dot(off,aim.Along))<aim.width*.5f&&Math.Abs(Vector2.Dot(off,aim.outward))<Stairs.Over+Stairs.Onto;
        }
        // The shortest way to any lane of the area that leaves neither the area nor the exit, so it never cuts through a rail.
        internal static bool Find(Aim aim,float deck,List<Vector2> zone,List<Func<float,Vector3>> lanes,out Tie tie){
            tie=default;
            var start=new Vector3(aim.target.x,deck+aim.delta,aim.target.y);
            var turn2=aim.At(0,-Inside);var turn=new Vector3(turn2.x,deck,turn2.y);
            if(!Picking.Contains(zone,aim.target)&&!Picking.Contains(zone,turn2))return false;
            var ends=new List<(float far,int lane,float at,Vector3 end)>();
            for(int i=0;i<lanes.Count;i++)for(int k=0;k<=Marks;k++){
                float t=k/(float)Marks;var end=lanes[i](t);ends.Add(((end-start).magnitude,i,t,end));
            }
            ends.Sort((x,y)=>x.far!=y.far?x.far.CompareTo(y.far):x.lane!=y.lane?x.lane.CompareTo(y.lane):x.at.CompareTo(y.at));
            foreach(bool bent in new[]{false,true})foreach(var (_,lane,at,end) in ends){
                var way=new Tie{lane=lane,at=at,a=start,d=end,b=bent?turn:Vector3.Lerp(start,end,1/3f),c=bent?turn:Vector3.Lerp(start,end,2/3f)};
                if(!way.Free(aim,zone))continue;
                tie=way;return true;
            }
            return false;
        }
        bool Free(Aim aim,List<Vector2> zone){
            int steps=Math.Max(4,(int)Math.Ceiling(((b-a).magnitude+(c-b).magnitude+(d-c).magnitude)/.1f));
            for(int i=0;i<=steps;i++){
                var p=Point(i/(float)steps);var q=new Vector2(p.x,p.z);
                var off=q-aim.center;float side=Vector2.Dot(off,aim.Along),depth=Vector2.Dot(off,aim.outward);
                float axis=Vector2.Dot(aim.target-aim.center,aim.outward);
                bool exit=Math.Abs(side)<=aim.width*.5f-.1f&&depth>=-Inside&&depth<=axis+.01f;
                if(!exit&&!Picking.Contains(zone,q))return false;
            }
            return true;
        }
    }
}

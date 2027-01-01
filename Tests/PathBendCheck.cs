using System;
using System.Collections.Generic;
using System.Linq;
using PierBuilder;
using UnityEngine;

// A ready walkway changed by its points stays a walkway, docs/prd/walkways.md, 2.1.
static class PathBendCheck
{
    internal static void Run(){
        void Is(bool ok,string what){if(!ok)throw new Exception("Walkway bent: "+what);}
        bool Same(Vector2 a,Vector2 b,float by=.005f)=>(a-b).magnitude<by;
        var none=new List<List<Vector2>>();
        Part Walk(float wide,List<List<Vector2>> rings,params Vector2[] line)=>new Part{axis=new List<Vector2>(line),pathWidth=wide,points=WalkPath.Outline(new List<Vector2>(line),wide,rings),
            style=new Style{turnWide=TurnBoards.Widest,rim=0,openEntry=false,entries=new List<Opening>()}};
        int moved=0,worst=0;
        foreach(float wide in new[]{1f,2.4f,5f})foreach(float turn in new[]{0f,30f,60f,90f}){
            float a=turn*Mathf.Deg2Rad;var way=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            var part=Walk(wide,none,new(500,-300),new(520,-300),new Vector2(520,-300)+way*20,new Vector2(520,-300)+way*40);
            var line=PathBend.Line(part);Is(line!=null&&line.Count==4,"a walkway has its line");
            for(int i=0;i<8;i++)foreach(var by in new[]{new Vector2(.05f,0),new(0,-.4f),new(1.5f,1),new(-2,1.5f)}){
                string at=$"{wide} m, {turn} degrees, point {i} by {by}";
                var cursor=part.points[i]+by;int k=PathBend.Joint(i,4);
                var to=PathBend.Under(line,part.points,wide,i,cursor);
                Is(PathBend.Move(line,part.points,wide,k,to,none,out var next,out var ring),at);
                Is(Same(ring[i],cursor,.01f),at+" stands "+(ring[i]-cursor).magnitude+" m from the cursor");
                for(int j=0;j<4;j++)if(j!=k)Is(next[j]==line[j],at+" took another joint along");
                var whole=WalkPath.Outline(next,wide);
                for(int j=0;j<8;j++)Is(Same(ring[j],whole[j]),at+" is not as wide any more");
                var made=new Part{axis=next,points=ring,pathWidth=wide,style=part.style};
                Is(PathBend.Line(made)!=null,at+" has lost its line");
                if(turn>0||by.y!=0)Is(Deck.Check(ring)!=null||TurnBoards.Of(made)!=null||k==0&&turn==0||k==3&&turn==0,at+" has lost the boards of its turns");
                // A cursor that rests moves nothing.
                Is(Same(PathBend.Under(line,part.points,wide,i,cursor),to,1e-5f),at+" creeps");moved++;
            }
        }
        // An end seated on a contour keeps to its edge, and a joint far from it does not touch it.
        var quay=new List<Vector2>{new(0,0),new(20,0),new(20,12),new(0,12)};var rings=new List<List<Vector2>>{quay};
        var pier=Walk(2.4f,rings,new(10,0),new(14,-12),new(30,-12),new(40,-20));var axis=PathBend.Line(pier);
        for(int i=0;i<8;i++){
            int k=PathBend.Joint(i,4);var by=k==0?new Vector2(1.5f,0):new Vector2(1,-1);
            var to=PathBend.Under(axis,pier.points,2.4f,i,pier.points[i]+by);if(k==0)to.y=0;
            Is(PathBend.Move(axis,pier.points,2.4f,k,to,rings,out _,out var ring),"seated "+i);
            Is(Math.Abs(ring[0].y)<.01f&&Math.Abs(ring[7].y)<.01f,"the end has left the contour, point "+i);
            Is(!Join.InteriorsOverlap(ring,quay),"the walkway has gone into the contour, point "+i);
            if(k>1)Is(ring[0]==pier.points[0]&&ring[7]==pier.points[7],"a far joint moves the end");
            worst++;
        }
        Is(!PathBend.Move(axis,pier.points,2.4f,1,axis[2],rings,out _,out _),"two joints in one place");
        // A joint added on either side: nothing moves, the exits stay where they were.
        for(int edge=0;edge<8;edge++){
            var look=new Style{openEntry=true,entries=new List<Opening>()};
            for(int e=0;e<8;e++)look.entries.Add(new Opening{edge=e,t=.7f});
            Vector2 Exit(List<Vector2> ring,Opening o)=>ring[o.edge]+(ring[(o.edge+1)%ring.Count]-ring[o.edge])*o.t;
            var before=look.entries.Select(o=>Exit(pier.points,o)).ToList();
            var point=(pier.points[edge]+pier.points[(edge+1)%8])*.5f;
            var made=PathBend.Add(axis,pier.points,look,edge+1,point,out var ring,out int index);
            if(edge==3||edge==7){Is(made==null,"no joint at an end, side "+edge);continue;}
            Is(made!=null&&made.Count==5&&ring.Count==10,"a joint on side "+edge);
            Is(Same(ring[index],point),"the new point is not under the cursor, side "+edge);
            int k=PathBend.Joint(index,5);var mid=(ring[k]+ring[9-k])*.5f;
            Is(Same(mid,made[k])&&Math.Abs((ring[k]-ring[9-k]).magnitude-2.4f)<.01f,"the new joint is not straight across, side "+edge);
            for(int e=0;e<8;e++)Is(Same(Exit(ring,look.entries[e]),before[e],.01f),$"exit {e} went away, side {edge}");
            // And taken away again.
            var back=PathBend.Drop(made,ring,2.4f,look,index,rings,out var old);
            Is(back!=null&&back.Count==4&&old.Count==8,"dropped, side "+edge);
            for(int i=0;i<8;i++)Is(Same(old[i],pier.points[i],.01f),"the walkway is not as before, side "+edge);
            for(int e=0;e<8;e++)Is(Same(Exit(old,look.entries[e]),before[e],.02f),$"exit {e} is not back, side {edge}");
        }
        for(int i=0;i<8;i++){
            var less=PathBend.Drop(axis,pier.points,2.4f,new Style(),i,rings,out var ring);
            Is(less!=null&&less.Count==3&&ring.Count==6&&!less.Contains(axis[PathBend.Joint(i,4)]),"drop "+i);
        }
        var two=Walk(2.4f,none,new(0,0),new(10,0));
        Is(PathBend.Drop(PathBend.Line(two),two.points,2.4f,null,0,none,out _)==null,"the last stretch stays");
        // For the snaps an end has nothing behind it, and never looks at the other end.
        for(int k=0;k<4;k++){
            var near=PathBend.Around(axis,k,out var at);
            Is(near.Count==5&&at[2]==k&&at.All(i=>Math.Abs(i-k)<=2)&&near[2]==axis[k],"neighbours of "+k);
        }
        Is(PathBend.Around(new List<Vector2>{new(0,0),new(9,0)},0,out var pair).Count==5&&pair.All(i=>i<2),"two points");
        // Another width: the line and the number of points stay, every stretch is as wide as asked, an end at a contour stays on it.
        foreach(float wide in new[]{1f,2.4f,6f}){
            var ring=PathBend.Widen(axis,pier.points,2.4f,wide,rings);
            Is(ring!=null&&ring.Count==8&&Math.Abs(ring[0].y)<.01f&&Math.Abs(ring[7].y)<.01f&&!Join.InteriorsOverlap(ring,quay),"width "+wide+" at a contour");
            Is(Math.Abs((ring[3]-ring[4]).magnitude-wide)<.01f,"width of the end "+wide);
            Is(wide!=2.4f||ring.SequenceEqual(pier.points),"the same width changes nothing");
            var made=new Part{axis=axis,points=ring,pathWidth=wide};Is(PathBend.Line(made)!=null,"a wider walkway has lost its line");
            var narrow=PathBend.Widen(axis,ring,wide,2.4f,rings);for(int i=0;i<8;i++)Is(Same(narrow[i],pier.points[i],.01f),"there and back "+wide);
        }
        // A walkway made a contour and back, until a point is moved.
        var plain=pier.Copy();
        Is(PathBend.Forget(plain)&&PathBend.Line(plain)==null&&plain.points.SequenceEqual(pier.points)&&PathBend.CanReturn(plain.Copy()),"made a contour");
        Is(!PathBend.Forget(plain),"a contour has no line to lose");
        var changed=plain.Copy();changed.points[2]+=new Vector2(.5f,0);Is(!PathBend.Return(changed),"its points have moved");
        Is(PathBend.Return(plain)&&PathBend.Line(plain).SequenceEqual(PathBend.Line(pier))&&!PathBend.CanReturn(plain),"a walkway again");
        Is(!PathBend.CanReturn(new Part()),"never a walkway");
        // One point moved alone is a contour again.
        pier.axis.Clear();Is(PathBend.Line(pier)==null,"a contour has no line");
        Console.WriteLine($"PASS walkway bent by its points: {moved} moves, {worst} at a contour, joints added and dropped with the exits in place");
    }
}

using System;
using System.Collections.Generic;
using PierBuilder;
using UnityEngine;

// Boards of a narrow walkway that turn together with it, docs/prd/walkway-boards.md.
static class TurnBoardsCheck
{
    static float Area(IList<Vector2> p){float s=0;for(int i=1;i<p.Count-1;i++){var a=p[i]-p[0];var b=p[i+1]-p[0];s+=a.x*b.y-a.y*b.x;}return Math.Abs(s)*.5f;}
    internal static void Run(){
        void Is(bool ok,string what){if(!ok)throw new Exception("Boards at a turn: "+what);}
        Style Look(bool across,float gap=.04f,float width=.85f)=>new Style{turnWide=TurnBoards.Widest,rim=0,gap=gap,width=width,boardTurn=across,openEntry=false,entries=new List<Opening>()};
        Vector2 Way(float degrees)=>new Vector2(Mathf.Cos(degrees*Mathf.Deg2Rad),Mathf.Sin(degrees*Mathf.Deg2Rad));
        List<Vector2> Line(float start,params float[] legs){
            // length, turn, length, turn, length
            var line=new List<Vector2>{new(700,-300)};float at=start;
            for(int i=0;i<legs.Length;i++)if(i%2==0)line.Add(line[line.Count-1]+Way(at)*legs[i]);else at+=legs[i];
            return line;
        }
        int walks=0,boards=0,wedges=0,plain=0;
        void Test(List<Vector2> axis,float wide,bool across,float width,string name){
            name+=$" {wide} m {(across?"across":"along")} {width}";
            var ring=WalkPath.Outline(axis,wide);if(Deck.Check(ring)!=null)return;
            var tight=TurnBoards.Lay(ring,axis,wide,Look(across,0,width));var made=TurnBoards.Lay(ring,axis,wide,Look(across,.04f,width));
            Is(tight!=null==(made!=null),name+" depends on the gap");
            if(made==null){plain++;return;}
            walks++;boards+=made.Count;
            float sum=0,whole=Area(ring);foreach(var b in tight)sum+=Area(b.shape);
            Is(Math.Abs(sum-whole)<whole*.002f+.01f,name+" does not cover the deck "+sum+" of "+whole);
            // Boards whose bounds lie apart cannot overlap.
            var low=made.ConvertAll(o=>{var q=o.shape[0];foreach(var p in o.shape)q=Vector2.Min(q,p);return q;});
            var high=made.ConvertAll(o=>{var q=o.shape[0];foreach(var p in o.shape)q=Vector2.Max(q,p);return q;});
            for(int i=0;i<made.Count;i++){
                var b=made[i];
                Is(b.shape.Length>=3&&b.shape.Length<=6&&Math.Abs(b.along.magnitude-1)<.001f&&b.seed==i,name+" shape");
                float turn=0;for(int k=0;k<b.shape.Length;k++){
                    var p=b.shape[k];var q=b.shape[(k+1)%b.shape.Length];var r=b.shape[(k+2)%b.shape.Length];
                    float cross=(q.x-p.x)*(r.y-q.y)-(q.y-p.y)*(r.x-q.x);Is(cross<.0005f,name+" wound the wrong way or hollow "+cross);turn+=cross;
                    Is(Picking.Contains(ring,p)||Join.NearEdge(ring,p,out _,.003f),name+" past the edge "+p);
                }
                for(int k=i+1;k<made.Count;k++){if(low[i].x>high[k].x||low[k].x>high[i].x||low[i].y>high[k].y||low[k].y>high[i].y)continue;var both=Deck.Common(b.shape,new List<Vector2>(made[k].shape));Is(both==null||Area(both)<.002f,name+" boards overlap "+i+" "+k);}
            }
            // On a stretch a board is square to it or runs along it, and at a wedge it runs from the inner corner to the outer one.
            foreach(var b in made){
                var middle=Vector2.zero;foreach(var q in b.shape)middle+=q/b.shape.Length;
                bool found=false,slanted=false;
                for(int i=0;i+1<axis.Count;i++){
                    var span=axis[i+1]-axis[i];var u=span.normalized;float lean=Math.Abs(Vector2.Dot(u,b.along));
                    if(across?lean<.001f:lean>.999f)found=true;
                    if(i>0){var o=(axis[i]-axis[i-1]).normalized-u;if(o.magnitude>.01f&&Math.Abs(Vector2.Dot(o.normalized,b.along))>.999f&&(middle-axis[i]).magnitude<wide*1.6f)slanted=true;}
                }
                Is(found||slanted,name+" a board that lies anyhow "+b.along);if(!found)wedges++;
            }
        }
        var clock=System.Diagnostics.Stopwatch.StartNew();
        foreach(float wide in new[]{1f,1.5f,2.4f,3f,4f,6f,8f,14f})foreach(bool across in new[]{true,false})foreach(float width in new[]{.2f,.85f,1.5f}){
            foreach(float bend in new[]{1f,3f,5.5f,10f,30f,45f,60f,90f,99f,101f,120f,135f,150f,170f})foreach(int side in new[]{1,-1}){
                Test(Line(17,14,bend*side,14),wide,across,width,"bend "+bend*side);
                foreach(float middle in new[]{.6f,2f,4.5f,9f}){
                    Test(Line(200,14,bend*side,middle,bend*side*.5f,14),wide,across,width,"curve "+bend*side+" "+middle);
                    Test(Line(-70,14,bend*side,middle,-bend*side,14),wide,across,width,"zigzag "+bend*side+" "+middle);
                }
            }
            Test(Line(0,3,12,1.5f,12,1.5f,12,1.5f,12,1.5f,12,3),wide,across,width,"arc");
        }
        Is(walks>1500&&wedges>1000,"too few walkways "+walks+" "+wedges);

        // The setting is a switch, and an older save with a width in it keeps its look.
        {
            var axis=Line(0,20,40,20);bool Turns(float wide,float most){var look=Look(true);look.turnWide=most;return TurnBoards.Lay(WalkPath.Outline(axis,wide),axis,wide,look)!=null;}
            Is(Turns(4,4)&&!Turns(4.1f,4)&&Turns(6,6)&&!Turns(2.4f,2)&&!Turns(1,0)&&Turns(8,8)&&Turns(14,14)&&!Turns(14,13.5f),"the widest walkway");
            Is(new Style().turnWide==4&&TurnBoards.Fit(99)==14&&TurnBoards.Fit(-1)==0&&TurnBoards.Fit(float.NaN)==4&&TurnBoards.Fit(2.6f)==2.5f,"limits of the setting");
            foreach(var (was,now) in new[]{(0f,0f),(4f,14f),(14f,14f)}){Is(TurnBoards.Plain(new Style{turnWide=was}).turnWide==now,"a new walkway");for(float wide=1;wide<=14;wide++)Is(TurnBoards.On(new Style{turnWide=now},wide)==(now>0),"the switch at any width");}
            var saved=new Style{turnWide=99};saved.Ensure();Is(saved.turnWide==14&&saved.Copy().turnWide==14,"a saved setting");
        }
        // The walkway of the picture: square boards behind the turn, no scraps, the last wedge as wide as it should be.
        {
            var axis=Line(14,12,-42,12);var ring=WalkPath.Outline(axis,2.4f);
            var made=TurnBoards.Lay(ring,axis,2.4f,Look(true));
            int before=0,after=0,turn=0;
            foreach(var b in made){
                if(Math.Abs(Vector2.Dot(b.along,Way(14)))<.001f)before++;else if(Math.Abs(Vector2.Dot(b.along,Way(-28)))<.001f)after++;else turn++;
                Is(Area(b.shape)>.3f,"a scrap "+Area(b.shape));
            }
            Is(before==13&&after==13&&turn==2,"boards of the picture "+before+" "+turn+" "+after);
            for(int i=0;i<made.Count;i++)Is(made.Exists(b=>b.row==i),"colours out of turn");
            // Along: one board at a gentle turn, slanted ones when it is wider than a metre and a half.
            foreach(var (bend,count) in new[]{(20f,1),(35f,1),(45f,2),(90f,4)}){
                axis=Line(0,12,bend,12);var look=Look(false);var laid=TurnBoards.Lay(WalkPath.Outline(axis,2.4f),axis,2.4f,look);
                int found=laid.FindAll(b=>Math.Abs(Vector2.Dot(b.along,Way(0)))<.999f&&Math.Abs(Vector2.Dot(b.along,Way(bend)))<.999f).Count;
                Is(found==count,"boards along, turn "+bend+": "+found);
            }
        }
        // The same walkway the other way round has the same stretches and wedges.
        {
            var axis=Line(30,9,50,6,-35,9);var back=new List<Vector2>(axis);back.Reverse();
            var one=TurnBoards.Lay(WalkPath.Outline(axis,2.4f),axis,2.4f,Look(true));var two=TurnBoards.Lay(WalkPath.Outline(back,2.4f),back,2.4f,Look(true));
            Is(one.Count==two.Count,"another way round "+one.Count+" "+two.Count);
            foreach(var b in one)Is(two.Exists(o=>{var both=Deck.Common(b.shape,new List<Vector2>(o.shape));return both!=null&&Area(both)>Area(b.shape)*.98f;}),"a board moved with the direction");
        }
        // An end cut along a contour: its boards stay square, and the turn too.
        {
            var axis=Line(40,8,-40,10);var quay=new List<Vector2>{new(690,-330),new(700,-330),new(700,-270),new(690,-270)};
            var ring=WalkPath.Outline(axis,2.4f,new List<List<Vector2>>{quay});Is((ring[0]-WalkPath.Outline(axis,2.4f)[0]).magnitude>.5f,"the end is cut");
            var made=TurnBoards.Lay(ring,axis,2.4f,Look(true,0));float sum=0;foreach(var b in made)sum+=Area(b.shape);
            Is(Math.Abs(sum-Area(ring))<.05f,"a cut end is covered");
        }
        // Where the rule does not reach, everything stays the way it was.
        {
            var axis=Line(0,12,40,12);var ring=WalkPath.Outline(axis,2.4f);
            Is(TurnBoards.Lay(ring,axis,2.4f,Look(true))!=null,"a walkway with a turn");
            Is(TurnBoards.Lay(WalkPath.Outline(axis,4.5f),axis,4.5f,new Style{boardTurn=true})==null,"a wide walkway");
            Is(TurnBoards.Lay(ring,new List<Vector2>(),2.4f,Look(true))==null&&TurnBoards.Lay(ring,null,0,Look(true))==null,"a contour");
            var straight=new List<Vector2>{new(0,0),new(10,0),new(20,0)};Is(TurnBoards.Lay(WalkPath.Outline(straight,2.4f),straight,2.4f,Look(true))==null,"a straight walkway");
            var moved=new List<Vector2>(ring);moved[1]+=new Vector2(.5f,.5f);Is(TurnBoards.Lay(moved,axis,2.4f,Look(true))==null,"an outline that has left its axis");
            moved=new List<Vector2>(ring);moved.RemoveAt(0);Is(TurnBoards.Lay(moved,axis,2.4f,Look(true))==null,"a point is gone");
        }
        Console.WriteLine($"PASS boards at a turn: {walks} walkways, {boards} boards, {wedges} aslant, {plain} laid the old way, {clock.Elapsed.TotalSeconds:0.0} s");
    }
}

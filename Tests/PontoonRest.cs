using System;
using System.Collections.Generic;
using PierBuilder;
using UnityEngine;

static class PontoonRest
{
    internal static void Run()
    {
        // What a pontoon has of its own: mooring posts, loungers, gangways, guide piles, and how it rocks.
        void Is(bool ok,string what){if(!ok)throw new Exception("Pontoon rest: "+what);}
        bool Near(float a,float b)=>Math.Abs(a-b)<.002f;
        List<Vector2> Rect(float x,float y,float w,float d)=>new List<Vector2>{new(x,y),new(x+w,y),new(x+w,y+d),new(x,y+d)};
        Style Bare()=>new Style{rim=0,openEntry=false,entries=new List<Opening>()};
        Part Raft(List<Vector2> ring)=>new Part{id="raft",points=ring,floats=true,water=500,style=Bare()};
        var bend=new List<Vector2>{new(0,0),new(30,0),new(48,18),new(48,50)};
        var shapes=new List<List<Vector2>>{Rect(0,0,20,8),Rect(0,0,60,30),WalkPath.Outline(bend,2.4f),WalkPath.Outline(bend,7),new(){new(0,0),new(40,0),new(40,10),new(10,10),new(10,40),new(0,40)}};
        int posts=0,piles=0;
        foreach(var shape in shapes)foreach(bool back in new[]{false,true}){
            var ring=new List<Vector2>(shape);if(back)ring.Reverse();
            var look=Bare();look.Ensure(ring.Count);
            var guides=Afloat.Guides(ring,look,null,null);var stands=Afloat.Posts(ring,look,null,null,guides);
            Is(guides.Count>=4&&stands.Count>=4,"posts and piles on every shape "+guides.Count+" "+stands.Count);posts+=stands.Count;piles+=guides.Count;
            foreach(var q in guides)Is(Picking.Contains(ring,q)&&!Join.NearEdge(ring,q,out _,Afloat.PileRadius+.1f),"a pile at the very edge");
            foreach(var q in stands)Is(Picking.Contains(ring,q)&&Join.NearEdge(ring,q,out _,.3f)&&!guides.Exists(p=>(p-q).magnitude<.6f),"a post away from the edge or in a pile");
            // Nowhere along the edge a longer way than asked without a pile.
            for(int i=0;i<ring.Count;i++)for(float t=0;t<1;t+=.1f){var p=Vector2.Lerp(ring[i],ring[(i+1)%ring.Count],t);Is(guides.Exists(q=>(q-p).magnitude<14),"a long edge without piles "+p+" "+string.Join(" ",ring)+" piles "+string.Join(" ",guides));}
            look.moorPosts=false;look.guidePiles=false;
            Is(Afloat.Posts(ring,look,null,null).Count==0&&Afloat.Guides(ring,look,null,null).Count==0,"switched off");
            int cleats=0;Afloat.Edges(ring,look,null,null,_=>{},_=>cleats++);Is(cleats>0,"cleats without posts");
            look.moorPosts=true;cleats=0;Afloat.Edges(ring,look,null,null,_=>{},_=>cleats++);Is(cleats==0,"cleats beside posts");
        }
        {
            var ring=Rect(20,0,40,20);var look=Bare();look.entries.Add(new Opening{edge=1,t=.5f,width=6});look.openEntry=true;look.Ensure(4);
            var beside=new List<List<Vector2>>{Rect(0,0,20,20)};
            foreach(var q in Afloat.Posts(ring,look,beside,null))Is(q.x>21&&(q.x<59||Math.Abs(q.y-10)>3),"a post at the joint or in the entrance");
            foreach(var q in Afloat.Guides(ring,look,beside,null))Is(q.x>21&&(q.x<59||Math.Abs(q.y-10)>3),"a pile at the joint or in the entrance "+q);
            look.entries.Clear();look.openEntry=false;look.moorStep=2;int dense=Afloat.Posts(ring,look,null,null).Count;look.moorStep=10;Is(dense>Afloat.Posts(ring,look,null,null).Count*3,"the step of the posts");
        }
        var saved=new Style{moorStep=99,moorHeight=.01f,loungerStep=0,loungers=255,loungerLayout=7};saved.Ensure();
        Is(Near(saved.moorStep,10)&&Near(saved.moorHeight,.3f)&&Near(saved.loungerStep,2.5f)&&saved.loungers==7&&saved.loungerLayout==2,"limits");
        Is(new Style().moorPosts&&new Style().guidePiles&&new Style().loungers==0&&!new Style().parasols,"at first");
        Is(Near(Afloat.PileTop(500.35f),Afloat.PileTop(500.6f))&&Afloat.PileTop(500.35f)-500.35f>=1.8f,"a pile stays while the water moves a little");

        // Loungers keep to the middle: on the deck, apart, with a way on both sides.
        int chairs=0;
        foreach(var shape in new[]{Rect(0,0,30,5),Rect(0,0,8,30),Rect(0,0,60,24),shapes[4]})foreach(int layout in new[]{0,1,2})foreach(bool shade in new[]{false,true}){
            var raft=Raft(shape);raft.style.loungers=5;raft.style.loungerLayout=layout;raft.style.parasols=shade;
            var plan=new Plan{height=502,parts=new List<Part>{raft}};var rest=Lounge.Of(plan,0,null);
            Is(rest!=null&&rest.seats.Count>=3,"loungers fit");chairs+=rest.seats.Count;
            for(int i=0;i<rest.seats.Count;i++){
                var s=rest.seats[i];var side=new Vector2(-s.facing.y,s.facing.x)*.375f;
                List<Vector2> Bed(float more)=>new(){s.at-side-s.facing*(1+more),s.at+side-s.facing*(1+more),s.at+side+s.facing*(1+more),s.at-side+s.facing*(1+more)};
                Is(Near(s.facing.magnitude,1)&&s.model!=1&&Join.Covers(shape,Bed(1.19f*(layout==0||shape[2].x-shape[0].x<6||shape[2].y<6?1:.1f))),"no way beside a lounger");
                Is(rest.blocks.Exists(b=>Join.Covers(b,Bed(0))),"a lounger where people walk");
                for(int k=0;k<i;k++)Is((rest.seats[k].at-s.at).magnitude>1.4f,"loungers in each other");
            }
            Is(shade?rest.shades.Count>=rest.seats.Count/2&&rest.shades.Count<=rest.seats.Count:rest.shades.Count==0,"umbrellas");
            foreach(var q in rest.shades)Is(rest.blocks.Exists(b=>Picking.Contains(b,q))&&!rest.seats.Exists(s=>(s.at-q).magnitude<.4f),"an umbrella in the way");
            var zones=ZoneLayout.Create(plan,false,null);Is(zones!=null&&zones.walks.Count==1,"one walk around the loungers");
            foreach(var s in rest.seats)Is(!zones.walks.Exists(w=>Picking.Contains(w,s.at)),"people walk through a lounger");
            Is(ParkQuote.Calculate(plan,raft.style).furnitureCost==rest.seats.Count*80+rest.shades.Count*60,"price of the loungers");
        }
        {
            var raft=Raft(Rect(0,0,30,5));raft.style.loungers=1;var plan=new Plan{height=502,parts=new List<Part>{raft}};
            int row=Lounge.Of(plan,0,null).seats.Count;raft.style.loungerLayout=1;Is(Lounge.Of(plan,0,null).seats.Count==row,"one row where two have no room");
            raft.style.loungerLayout=0;raft.points=Rect(0,0,30,3);Is(Lounge.Of(plan,0,null)==null,"none on a narrow one");
            raft.points=Rect(0,0,30,5);raft.style.entries.Add(new Opening{edge=0,t=.5f,width=4});raft.style.openEntry=true;
            var parted=Lounge.Of(plan,0,null);Is(parted.seats.TrueForAll(s=>Math.Abs(s.at.x-15)>2.3f)&&parted.seats.Count<row,"a lounger before an entrance");
            raft.floats=false;Is(Lounge.Of(plan,0,null)==null,"loungers on a pier");
        }
        foreach(float wide in new[]{5f,8f}){
            // A walkway: rows follow its bends, and the line people walk along goes around them.
            var raft=Raft(WalkPath.Outline(bend,wide));raft.axis=new List<Vector2>(bend);raft.pathWidth=wide;raft.style.loungers=7;raft.style.loungerLayout=1;
            var plan=new Plan{height=502,parts=new List<Part>{raft}};var rest=Lounge.Of(plan,0,null);
            Is(rest!=null&&rest.blocks.Count==3,"a group on every straight "+rest?.blocks.Count);
            var net=WalkNet.Create(plan,null,new List<Aim>(),null);Is(net.Groups()==1,"the line fell apart");
            foreach(var span in net.spans)for(float t=0;t<=1;t+=.05f){
                var p=Vector3.Lerp(net.spots[span.from].at,net.spots[span.to].at,t);var q=new Vector2(p.x,p.z);
                Is(Picking.Contains(raft.points,q)&&!rest.seats.Exists(s=>Math.Abs(Vector2.Dot(q-s.at,s.facing))<1&&Math.Abs(Vector2.Dot(q-s.at,new Vector2(-s.facing.y,s.facing.x)))<.37f),"the line runs through a lounger");
            }
        }

        // Gangways. The pier stands at 502, the pontoon 1.65 m lower.
        Plan Pair(float gap,float depth,Way way,float height=502,bool fromRaft=false){
            var pier=new Part{points=Rect(0,0,20,20),style=Bare()};var raft=Raft(Rect(20+gap,0,depth,20));
            var own=fromRaft?raft:pier;own.style.entries.Add(new Opening{edge=fromRaft?3:1,t=.5f,width=2,way=(int)way+1});own.style.openEntry=true;
            return new Plan{height=height,parts=new List<Part>{pier,raft}};
        }
        int gangs=0;
        foreach(bool fromRaft in new[]{false,true})foreach(float gap in new[]{.5f,2f,4f,6f,11f})foreach(var way in new[]{Way.Auto,Way.Ramp,Way.Steps}){
            var plan=Pair(gap,14,way,502,fromRaft);var made=Stairs.Of(plan,null,out var aims);string at=fromRaft+" "+gap+" "+way;
            Is(made.Count==1,"no way over "+at);var f=made[0].flight;
            if(way==Way.Steps){Is(!f.truss,"a gangway instead of steps "+at);continue;}
            gangs++;
            Is(f.truss&&f.kind==FlightKind.Ramp&&f.pieces.Count==1&&f.run>=(f.high-f.low)*3-.01f&&f.run>=gap-.01f,"one gentle slope "+at+" "+f.run);
            Is(Near(f.high,502)&&Near(f.low,500.35f)&&f.rail==1&&aims[0].railed&&Stairs.Kind(aims[0])=="ramp","heights and rails "+at);
            // Its top is on the edge of the pier, its foot on the pontoon.
            Is(Near(f.At(0,f.run).x,20)&&f.At(0,0).x>=20+gap-.01f,"the ends of it "+at+" "+f.At(0,0)+f.At(0,f.run));
            Is(Passage.Holes(made,0).Count==0&&Passage.Holes(made,1).Count==0,"a cut in a deck");
            int steel=0,planks=0;FlightShape.Build(f,plan.parts[0].style,b=>{if(b.kind==Timber.Steel)steel++;else planks++;foreach(var p in b.top)Is(!float.IsNaN(p.x+p.y+p.z)&&p.y<504&&p.y>500,"a part out of place");});
            Is(steel>10&&planks>3,"girders and boards");
            FlightShape.Support(f,plan.parts[0].style,plan.parts[0].points,new List<List<Vector2>>(),new List<Vector2>(),(q,top)=>Is(false,"a pile under a gangway"),_=>{});
            var walk=ZoneLayout.Create(plan,false,made);Is(walk!=null&&walk.walks.Count==1,"one walk over the gangway "+at);
            // The tide: longer or steeper, still one way.
            plan.parts[1].water=499;var low=Stairs.Of(plan)[0].flight;Is(low.truss&&Near(low.high-low.low,2.65f)&&low.run>=2.65f*3-.01f,"after the tide "+at);
            plan.parts[1].water=501.6f;Is(!Stairs.Of(plan)[0].flight.truss,"level with the pier "+at);
            plan.parts[1].water=500;plan.parts[fromRaft?1:0].style.entries[0].rail=2;Is(!Stairs.Of(plan)[0].flight.Railed(plan.parts[0].style),"rails taken off "+at);
        }
        Is(!Stairs.Of(Pair(0,14,Way.Auto))[0].flight.truss&&Stairs.Of(Pair(0,14,Way.Ramp))[0].flight.truss&&Stairs.Of(Pair(0,14,Way.Auto,503))[0].flight.truss,"side by side");
        Is(!Stairs.Of(Pair(1,3,Way.Auto))[0].flight.truss,"no room on a narrow pontoon");
        var dryPair=Pair(4,14,Way.Auto);dryPair.parts[1].floats=false;dryPair.parts[1].style.level=-1.65f;Is(!Stairs.Of(dryPair)[0].flight.truss,"a gangway between two piers");
        {
            // To a quay that is higher than the pontoon, and to a beach.
            foreach(float land in new[]{500.4f,501.2f,503f,506f}){
                var raft=Raft(Rect(0,0,20,14));raft.style.entries.Add(new Opening{edge=1,t=.5f,width=2});raft.style.openEntry=true;
                var plan=new Plan{height=502,parts=new List<Part>{raft}};
                var shore=new Site{ground=q=>q.x<23?497:land,dry=q=>q.x>=23,water=_=>500,lanes=new List<Lane>(),roads=new List<List<Vector2>>(),obstacles=new List<List<Vector2>>()};
                var made=Stairs.Of(plan,shore,out var aims);
                if(land>505){Is(aims[0].reason!=null&&aims[0].flight==null&&Near(aims[0].width,2),"a shore too high");continue;}
                var f=made[0].flight;Is(f.truss&&aims[0].kind==AimKind.Ground&&aims[0].reason==null&&Near(f.Beyond,3)&&Near(Math.Max(f.high,f.low),land),"a gangway ashore "+land+" "+aims[0].reason);
                Is(f.run>=(f.high-f.low)*3-.01f&&ZoneLayout.Create(plan,false,made)!=null,"slope ashore");
                shore.lanes.Add(new Lane{from=new Vector3(24,land,-20),to=new Vector3(24,land,40),width=2,sidewalk=true,id=7});
                made=Stairs.Of(plan,shore,out aims);Is(made[0].flight.truss==land>500.6f&&aims[0].kind==AimKind.Sidewalk&&Near(made[0].flight.Beyond,3),"a gangway to a sidewalk "+land);
            }
            var sea=Raft(Rect(0,0,20,14));sea.style.entries.Add(new Opening{edge=1,t=.5f});sea.style.openEntry=true;
            Stairs.Of(new Plan{height=502,parts=new List<Part>{sea}},new Site{ground=_=>490,dry=_=>false,water=_=>500},out var none);Is(none[0].flight==null&&none[0].reason!=null&&!none[0].waiting,"open sea");
            Stairs.Of(new Plan{height=502,parts=new List<Part>{sea}},new Site{ground=_=>490,dry=_=>null},out none);Is(none[0].waiting,"water not known yet");
        }

        // It rocks so little that nobody standing on it is left in the air, and a big one less than a small one.
        foreach(float reach in new[]{2f,10f,40f,150f})for(float t=0;t<60;t+=.13f){
            Rocking.At(new Vector2(700,-300),reach,t,out float up,out float x,out float z);
            Is(Math.Abs(up)+(Math.Abs(x)+Math.Abs(z))*reach<=.05f*Math.Max(Rocking.Share(reach),.31f)+.001f,"rocks too much");
        }
        var clock=System.Diagnostics.Stopwatch.StartNew();
        var large=Raft(WalkPath.Outline(new List<Vector2>{new(0,0),new(250,0)},8));large.axis=new List<Vector2>{new(0,0),new(250,0)};large.pathWidth=8;large.style.loungers=7;large.style.loungerLayout=1;
        int row1=Lounge.Of(new Plan{height=502,parts=new List<Part>{large}},0,null).seats.Count;double took=clock.Elapsed.TotalMilliseconds;
        Console.WriteLine($"PASS pontoon rest: {posts} posts, {piles} guide piles, {chairs} loungers, {gangs} gangways, shore, rocking; {row1} loungers on 250 m in {took:0.0} ms");
    }
}

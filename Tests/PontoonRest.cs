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
        Is(Near(saved.moorStep,10)&&Near(saved.moorHeight,.3f)&&Near(saved.loungerStep,2.5f)&&saved.loungers==7&&saved.loungerLayout==0&&saved.loungerRows==1,"limits");
        // Older saves: two rows were a layout of their own, and an umbrella had no kind.
        foreach(var (was,now,rows) in new[]{(0,0,1),(1,0,2),(2,2,1)}){var old=new Style{loungerLayout=was,parasols=was>0};old.Ensure();old.Ensure();Is(old.loungerLayout==now&&old.loungerRows==rows&&old.parasolKinds==(was>0?1:0),"an old layout "+was);}
        {var wild=new Style{loungerRows=99,loungerTurn=-90,loungerNoise=99,loungerStep=.2f,parasolKinds=6};wild.Ensure();Is(wild.loungerRows==20&&wild.loungerTurn==270&&wild.loungerNoise==10&&Near(wild.loungerStep,1.25f)&&wild.parasolKinds==0&&Lounge.FitTurn(361)==1&&Lounge.FitTurn(359.7f)==0&&Lounge.FitTurn(-1)==359&&Near(Lounge.Fit(1.8f),1.75f),"limits of the rows");}
        Is(new Style().moorPosts&&new Style().guidePiles&&new Style().loungers==0&&!new Style().parasols,"at first");
        var coat=new Style();coat.Ensure();Is(coat.moorColor==-1&&coat.pileColor==-1&&coat.gangColor==-1,"no colour of its own at first");
        coat.moorColor=99;coat.pileColor=-7;coat.gangColor=10;coat.Ensure();Is(coat.moorColor==13&&coat.pileColor==-1&&coat.gangColor==10,"limits of the colours");
        Is(Style.Coat(0)==Style.Tint(0)&&Near(Style.Coat(8).r,0xF2/255f)&&Near(Style.Coat(13).g,0x6B/255f),"woods, then paints");
        Is(Near(new Style().pileHeight,2)&&Near(Afloat.FitPile(1.23f),1.2f)&&Near(Afloat.FitPile(9),4)&&Near(Afloat.FitPile(.1f),.5f)&&Near(Afloat.FitPile(float.NaN),2),"the height of the piles");
        // The pile passes through a hole wider than itself, and the boards leave that hole empty.
        {
            var q=new Vector2(4,3);var hole=Afloat.Hole(q);
            Is(hole.Count>=12&&Afloat.HoleRadius>Afloat.PileRadius+.04f,"a hole wider than the pile");
            foreach(var p in hole)Is(Near((p-q).magnitude,Afloat.HoleRadius),"the hole stays round");
            var board=new[]{new Vector2(2,2),new Vector2(6,2),new Vector2(6,4),new Vector2(2,4)};
            var rest=Deck.Rest(board,new List<List<Vector2>>{hole});
            Is(rest.Count>1,"the boards open around the pile");
            foreach(var piece in rest)Is(!Picking.Contains(new List<Vector2>(piece),q),"a board left over the pile");
        }
        // The rim belongs to piles under a deck: on a narrow pontoon it neither shrinks nor stops anything.
        {
            var slim=Raft(Rect(0,0,20,1.2f));slim.style.rim=1.5f;var plan=new Plan{height=502,parts=new List<Part>{slim}};
            Is(slim.style.Error(slim.points)!=null,"a rim too wide for piles");plan.Ensure();
            slim.style.FitRim(slim.points);Is(slim.style.Error(slim.points)==null&&slim.style.rim==1.5f&&slim.style.Copy().Error(slim.points)==null,"a rim on a pontoon");
            slim.floats=false;plan.Ensure();Is(slim.style.Error(slim.points)!=null,"the rim on piles");
        }
        // With boats the posts stand between their places, on every edge, whatever their own step is.
        int between=0;
        BoatModel Hull(float length,float width)=>BoatCatalog.Build(new[]{new BoatSource{id="StaticObjectPrefab:Boat"+length,name="Boat"+length,floating=true,min=new Vector3(-width/2,-.5f,-length/2),max=new Vector3(width/2,2,length/2)}}).Models[0];
        foreach(bool path in new[]{false,true})foreach(bool alongside in new[]{false,true})foreach(float gap in new[]{0f,1f,3f,7.5f}){
            var raft=Raft(path?WalkPath.Outline(bend,3):Rect(0,0,60,30));if(path){raft.axis=new List<Vector2>(bend);raft.pathWidth=3;}
            raft.boats.on=raft.boats.started=true;raft.boats.alongside=alongside;raft.boats.interval=gap;raft.boats.types.Add(Hull(7,2.5f));raft.boats.types.Add(Hull(11,3.5f));
            var plan=new Plan{height=502,parts=new List<Part>{raft}};plan.Ensure();raft.style.Ensure(raft.points.Count);string at=path+" "+alongside+" "+gap;
            var places=MarinaSite.Places(plan,0,null);float step=(alongside?11:3.5f)+gap;
            Is(places.Count>4&&Near(MarinaSite.Step(raft),step)&&places.TrueForAll(p=>Near(p.half,step/2)),"places "+at+" "+places.Count);
            var scene=new MarinaScene{depth=_=>5};MarinaSite.Fill(scene,plan.parts,plan.Level,null,null,null);
            var real=new MarinaPanel(scene,()=>BoatCatalog.Build(null)).Layout.all;
            Is(real.Count==places.Count&&real.TrueForAll(b=>places.Exists(p=>(p.at-b.edge).magnitude<.001f)),"the places the boats get "+at);
            var guides=Afloat.Guides(raft.points,raft.style,null,null,places);var stands=Afloat.Posts(raft.points,raft.style,null,null,guides,places);
            foreach(var q in stands){
                // Measured along the side it stands on. The end post is moved in when the row reaches the corner.
                bool corner=raft.points.Exists(p=>(p-q).magnitude<.5f);
                foreach(var b in real){var d=q-b.edge;float off=Vector2.Dot(d,b.outward),along=Math.Abs(d.x*b.outward.y-d.y*b.outward.x);
                    Is(Math.Abs(off)>.3f||along>b.half-.05f||corner,"a post in front of a boat "+at+" "+q);}
                between++;
            }
            foreach(var p in places){int ends=0;foreach(var list in new[]{stands,guides})foreach(var q in list)if((q-p.at).magnitude<p.half+1.2f)ends++;Is(ends>=2,"a place without posts "+at+" "+p.at+" "+ends);}
            raft.style.moorStep=2;Is(path||Afloat.Posts(raft.points,raft.style,null,null,guides,places).Count==stands.Count,"their own step has no say "+at);
            raft.boats.on=false;Is(MarinaSite.Places(plan,0,null).Count==0&&MarinaSite.Step(raft)==0&&Afloat.Posts(raft.points,raft.style,null,null).Count>stands.Count*.5f,"without boats the own step is back "+at);
        }

        // The line over the panel: what is wrong is red, what to do next is not.
        foreach(var calm in new[]{null,"",Hints.Draw,Hints.Float,Hints.Edit,Hints.Bend,Hints.Place,Hints.Built,Hints.Resumed,Hints.ResumedEdit,Hints.Shut,Hints.Open,Hints.Ladder+"низ висит",$"Пандусу мало места, будут ступени"})Is(!Hints.Alarm(calm),"a hint in red "+calm);
        foreach(var bad in new[]{Afloat.Ashore,Afloat.Shoal,Afloat.Unknown,"Контуры пересекаются",Hints.NoWay+"путь перекрыт","Нужно минимум три точки"})Is(Hints.Alarm(bad),"a warning not in red "+bad);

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
            int row=Lounge.Of(plan,0,null).seats.Count;raft.style.loungerRows=2;Is(Lounge.Of(plan,0,null).seats.Count==row,"one row where two have no room");
            raft.style.loungerRows=1;raft.points=Rect(0,0,30,3);Is(Lounge.Of(plan,0,null)==null,"none on a narrow one");
            raft.points=Rect(0,0,30,5);raft.style.entries.Add(new Opening{edge=0,t=.5f,width=4});raft.style.openEntry=true;
            var parted=Lounge.Of(plan,0,null);Is(parted.seats.TrueForAll(s=>Math.Abs(s.at.x-15)>2.3f)&&parted.seats.Count<row,"a lounger before an entrance");
            raft.floats=false;Is(Lounge.Of(plan,0,null).seats.Count==parted.seats.Count,"the same loungers on a pier without benches");
        }
        // Rows from edge to edge, turned and uneven: always on the deck, apart, with a way between the rows, and the same every time.
        {
            Vector2[] Bed(Lounge.Seat s){var side=new Vector2(-s.facing.y,s.facing.x)*.375f;return new[]{s.at-side-s.facing,s.at+side-s.facing,s.at+side+s.facing,s.at-side+s.facing};}
            List<float> Lines(Lounge rest){var ys=new List<float>();foreach(var s in rest.seats)if(!ys.Exists(y=>Math.Abs(y-s.at.y)<.01f))ys.Add(s.at.y);ys.Sort();return ys;}
            var big=Rect(0,0,60,40);var raft=Raft(big);var style=raft.style;style.loungers=7;var plan=new Plan{height=502,parts=new List<Part>{raft}};
            foreach(int layout in new[]{0,2})foreach(int rows in new[]{3,5,12,20}){
                style.loungerLayout=layout;style.loungerRows=rows;var rest=Lounge.Of(plan,0,null);var ys=Lines(rest);
                int twice=layout==2?2:1;float full=layout==2?1.12f:2.24f;Is(ys.Count==Math.Min(rows*twice,layout==2?32:16)&&ys[0]<2.3f&&ys[ys.Count-1]>37.7f,"rows from edge to edge "+rows+" "+ys.Count);
                for(int i=1;i<ys.Count;i++)Is(ys[i]-ys[i-1]>full&&Near(ys[i]-ys[i-1],ys[1]-ys[0]),"the way between rows "+rows);
                float Phase(float y){var s=rest.seats.Find(q=>Math.Abs(q.at.y-y)<.01f);return ((s.at.x-rest.seats[0].at.x)/(style.loungerStep*twice)%1+1)%1;}
                for(int i=0;i<ys.Count;i++){float p=Phase(ys[i]);Is(layout==2&&i%2==1?Math.Abs(p-.5f)<.01f:p<.01f||p>.99f,"the order of the rows "+layout+" "+i+" "+p);}
            }
            style.loungerLayout=0;style.loungerRows=5;int last=int.MaxValue;
            foreach(float step in new[]{1.25f,2,3,6}){style.loungerStep=step;int n=Lounge.Of(plan,0,null).seats.Count;Is(n<last,"the density "+step);last=n;}
            style.loungerStep=2.5f;
            foreach(int turn in new[]{0,45,90,180,270}){
                style.loungerTurn=turn;var rest=Lounge.Of(plan,0,null);float a=turn*Mathf.Deg2Rad;var to=new Vector2((float)Math.Sin(a),(float)Math.Cos(a));
                Is(rest.seats.TrueForAll(s=>Vector2.Dot(s.facing,to)>.999f),"the angle goes like a clock "+turn+" "+rest.seats[0].facing);
            }
            // The way between the rows, from the middle or from the edge they look at.
            foreach(int turn in new[]{0,90,180,270})foreach(bool edge in new[]{false,true})foreach(int rows in new[]{1,2,4})foreach(float gap in new[]{0,.25f,1.25f,3,8}){
                style.loungerTurn=turn;style.loungerEdge=edge;style.loungerRows=rows;style.loungerGap=gap;var rest=Lounge.Of(plan,0,null);string at="gap "+turn+" "+edge+" "+rows+" "+gap;
                var look=rest.seats[0].facing;var far=new List<float>();foreach(var s in rest.seats){float d=Vector2.Dot(s.at-new Vector2(30,20),look);if(!far.Exists(q=>Math.Abs(q-d)<.01f))far.Add(d);}far.Sort();
                float room=turn%180==0?20:30,front=room-far[far.Count-1],back=room+far[0];int limit=1+(int)((room*2-4.42f)/(2+(gap>0?gap:.25f)));
                Is(far.Count==Math.Min(rows,limit),"the rows "+at+" "+far.Count);
                if(rows>1&&gap==0)Is(front<2.3f&&back<2.3f,"edge to edge "+at);
                else Is(edge?front<2.3f:Math.Abs(front-back)<.01f,"where the rows begin "+at+" "+front+" "+back);
                if(gap>0)for(int i=1;i<far.Count;i++)Is(Math.Abs(far[i]-far[i-1]-2-gap)<.01f,"the way between "+at);
            }
            // One noise turns the loungers, the other moves them.
            style.loungerTurn=0;style.loungerEdge=false;style.loungerGap=0;style.loungerRows=3;var calm=Lounge.Of(plan,0,null).seats;
            foreach(var (turned,moved) in new[]{(10,0),(0,10)}){
                style.loungerNoise=turned;style.loungerShift=moved;var wild=Lounge.Of(plan,0,null).seats;Is(wild.Count>20,"loungers with noise");
                Is(wild.Exists(s=>Math.Abs(s.facing.x)>.1f)==(turned>0)&&wild.TrueForAll(s=>Math.Abs(s.facing.x)<.26f),"the noise that turns");
                if(moved==0)Is(wild.Count==calm.Count&&wild.TrueForAll(s=>calm.Exists(q=>(q.at-s.at).magnitude<.1f)),"turned in place");
                else Is(wild.Exists(s=>!calm.Exists(q=>(q.at-s.at).magnitude<.15f)),"the noise that moves");
            }
            style.loungerNoise=style.loungerShift=0;
            Is(Lounge.FitGap(.1f)==0&&Lounge.FitGap(.2f)==.25f&&Lounge.FitGap(1.3f)==1.25f&&Lounge.FitGap(99)==8&&Lounge.FitGap(float.NaN)==0,"limits of the way between rows");
            style.loungerEdge=false;style.loungerGap=0;style.loungerRows=5;
            // Close loungers share an umbrella, so that the canopies stay apart.
            style.parasols=true;
            foreach(int layout in new[]{0,2})foreach(var (step,share) in new[]{(1.25f,3),(1.5f,2),(2.5f,2),(3f,2),(6f,2)}){
                style.loungerLayout=layout;style.loungerStep=step;var rest=Lounge.Of(plan,0,null);string at="umbrellas "+layout+" "+step;
                Is(rest.shades.Count>=rest.seats.Count/share&&(layout==2?rest.shades.Count<=rest.seats.Count:rest.shades.Count<=rest.seats.Count/share+5),at+" "+rest.shades.Count+" of "+rest.seats.Count);
                for(int i=0;i<rest.shades.Count;i++){
                    for(int k=0;k<i;k++)Is((rest.shades[k]-rest.shades[i]).magnitude>2.59f,at+" run into each other");
                    Is(!rest.seats.Exists(s=>Math.Abs(Vector2.Dot(rest.shades[i]-s.at,s.facing))<1&&Math.Abs(Vector2.Dot(rest.shades[i]-s.at,new Vector2(-s.facing.y,s.facing.x)))<.39f),at+" a pole in a lounger");
                }
            }
            style.loungerLayout=0;style.loungerStep=2.5f;
            // Staggered: every other lounger of a row stands halfway to the next row.
            style.parasols=false;style.loungerLayout=2;style.loungerEdge=true;
            foreach(var (rows,gap) in new[]{(1,0f),(1,3f),(3,2f),(4,.25f)}){
                style.loungerRows=rows;style.loungerGap=gap;var rest=Lounge.Of(plan,0,null);var ys=Lines(rest);float half=(2+(gap>0?gap:1.2f))/2;string at="staggered "+rows+" "+gap;
                Is(ys.Count==rows*2,at+" "+ys.Count);for(int i=1;i<ys.Count;i++)Is(Math.Abs(ys[i]-ys[i-1]-half)<.01f,at+" halfway "+(ys[i]-ys[i-1]));
                foreach(var s in rest.seats)Is(rest.seats.TrueForAll(q=>Math.Abs(q.at.x-s.at.x)<.01f||Math.Abs(q.at.x-s.at.x)>style.loungerStep-.01f),at+" the places along a row");
                Is(rest.seats.Exists(s=>rest.seats.Exists(q=>Near(q.at.x-s.at.x,style.loungerStep)&&Math.Abs(Math.Abs(q.at.y-s.at.y)-half)<.01f)),at+" neighbours");
                Is(ZoneLayout.Create(plan,false,null)!=null,at+" the walk around");
            }
            style.loungerLayout=0;style.loungerEdge=false;style.loungerGap=0;style.loungerRows=5;
            // The kinds of umbrellas take turns.
            style.loungerTurn=0;style.parasols=true;
            for(int kinds=1;kinds<8;kinds++){
                style.parasolKinds=kinds;var rest=Lounge.Of(plan,0,null);Is(rest.covers.Count==rest.shades.Count&&rest.covers.Count>10,"umbrellas of a kind");
                for(int i=0;i<3;i++)Is(rest.covers.Contains(i)==((kinds&1<<i)!=0),"the kind of an umbrella "+kinds);
            }
            int laid=0;var time=System.Diagnostics.Stopwatch.StartNew();
            foreach(bool path in new[]{false,true})foreach(var shape in path?new[]{bend}:new[]{Rect(0,0,30,14),Rect(0,0,60,24),shapes[4]})foreach(int seating in new[]{0,1})
            foreach(int layout in new[]{0,2})foreach(int rows in new[]{1,2,6})foreach(int turn in new[]{0,30,90,215})foreach(int noise in new[]{0,4,10})foreach(float step in new[]{1.25f,2.5f}){
                var pier=Raft(path?WalkPath.Outline(bend,8):shape);if(path){pier.axis=new List<Vector2>(bend);pier.pathWidth=8;}
                pier.floats=false;var l=pier.style;l.seating=seating;l.loungers=7;l.loungerLayout=layout;l.loungerRows=rows;l.loungerTurn=turn;l.loungerNoise=noise;l.loungerShift=step<2?noise:10-noise;l.loungerStep=step;l.parasols=true;l.parasolKinds=7;l.loungerEdge=turn==30||turn==90;l.loungerGap=rows==6||turn==0?0:step*1.2f;
                var site=new Plan{height=502,parts=new List<Part>{pier}};site.Ensure();string at="rows "+path+" "+shape[2]+" "+seating+" "+layout+" "+rows+" "+turn+" "+noise+" "+step;
                var rest=Lounge.Of(site,0,null);var again=Lounge.Of(site,0,null);
                if(rest==null){Is(again==null&&(seating==1||path&&(turn!=0||noise>0)),"no loungers "+at);continue;}
                laid+=rest.seats.Count;
                Is(rest.seats.Count==again.seats.Count&&rest.shades.Count==again.shades.Count,"another arrangement "+at);
                for(int i=0;i<rest.seats.Count;i++){
                    var s=rest.seats[i];var bed=Bed(s);
                    Is(s.at==again.seats[i].at&&s.facing==again.seats[i].facing,"another place "+at);
                    Is(Join.Covers(pier.points,new List<Vector2>(bed)),"over the water "+at+" "+s.at);
                    for(int k=0;k<i;k++)if((rest.seats[k].at-s.at).sqrMagnitude<4.6f)Is(Deck.Common(bed,new List<Vector2>(Bed(rest.seats[k])))==null,"loungers in each other "+at);
                }
                foreach(var q in rest.shades)Is(Picking.Contains(pier.points,q),"an umbrella over the water "+at);
                if(noise==4||step==1.25f)continue;
                var zones=ZoneLayout.Create(site,false,null);Is(zones!=null&&zones.walks.Count>=1,"no walk "+at);
                foreach(var s in rest.seats)Is(!zones.walks.Exists(w=>Picking.Contains(w,s.at)),"people walk through a lounger "+at);
                if(path)Is(WalkNet.Create(site,null,new List<Aim>(),null).Groups()==1,"the line fell apart "+at);
            }
            Is(laid>5000,"few loungers in rows "+laid);
            // A very large pier: bounded in number and in time.
            var huge=Raft(Rect(0,0,230,100));huge.style.loungers=7;huge.style.loungerRows=20;huge.style.loungerStep=1.25f;huge.style.parasols=true;var wide=new Plan{height=502,parts=new List<Part>{huge}};
            time.Restart();var most=Lounge.Of(wide,0,null);long spent=time.ElapsedMilliseconds;Is(most.seats.Count==Lounge.Many,"the most loungers "+most.seats.Count);Is(spent<400,"slow rows "+spent+" ms");
            time.Restart();Is(ZoneLayout.Create(wide,false,null)!=null,"the walk of a large pier");Console.WriteLine("Rows of loungers: "+laid+", large pier "+spent+" ms, its zone "+time.ElapsedMilliseconds+" ms");
        }
        // On a pier they leave a way to the benches at its sides, and the benches stay where they are.
        {
            int beside=0;
            foreach(var shape in new[]{Rect(0,0,30,5),Rect(0,0,30,6.5f),Rect(0,0,30,8),Rect(0,0,9,40),Rect(0,0,60,24),shapes[4]})foreach(int seating in new[]{0,1,4,15})foreach(int layout in new[]{0,1,2})foreach(bool shade in new[]{false,true}){
                var pier=Raft(shape);pier.floats=false;pier.style.seating=seating;var plan=new Plan{height=502,parts=new List<Part>{pier}};plan.Ensure();
                List<Vector2> Benches(){var at=new List<Vector2>();Furnish.Layout(pier.style.Border(pier.points),pier.style,(c,u,w,d,b,y)=>{},bench=>{},(m,q,f)=>{at.Add(q);return true;});return at;}
                var before=Benches();int paid=ParkQuote.Calculate(plan,pier.style).furnitureCost;
                pier.style.loungers=7;pier.style.loungerLayout=layout;pier.style.parasols=shade;
                var rest=Lounge.Of(plan,0,null);string at="pier "+shape[2]+" "+seating+" "+layout;
                var after=Benches();Is(before.Count==after.Count&&before.TrueForAll(q=>after.Contains(q)),"the benches moved "+at);
                if(seating==0)Is(rest!=null,"no loungers without benches "+at);
                if(shape[2].y==8&&seating==1)Is(rest!=null&&before.Count>3,"loungers between benches "+at);
                Is(ParkQuote.Calculate(plan,pier.style).furnitureCost==paid+(rest==null?0:rest.seats.Count*80+rest.shades.Count*60),"price on a pier "+at);
                var zones=ZoneLayout.Create(plan,true,null);Is(zones!=null&&zones.walks.Count>=1,"the walk of a pier "+at);
                if(rest==null)continue;
                beside+=rest.seats.Count;
                foreach(var s in rest.seats){
                    Is(!zones.walks.Exists(w=>Picking.Contains(w,s.at))&&!zones.parks.Exists(w=>Picking.Contains(w,s.at)),"a lounger inside a zone "+at);
                    foreach(var q in before)Is((q-s.at).magnitude>2.2f,"a lounger at a bench "+at);
                }
            }
            Is(beside>500,"few loungers on piers "+beside);
        }
        foreach(float wide in new[]{5f,8f,14f}){
            // A walkway: rows follow its bends, and the line people walk along goes around them.
            var raft=Raft(WalkPath.Outline(bend,wide));raft.axis=new List<Vector2>(bend);raft.pathWidth=wide;raft.style.loungers=7;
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
            Is(steel>6&&planks>3,"girders and boards");
            // The rubber at the foot: a half on each side of the joint, over the boards, from one girder to the other.
            Is(made[0].Foot==1,"the foot lies on the pontoon "+at);
            foreach(bool deck in new[]{true,false}){
                var pads=new List<Block>();FlightShape.Lap(f,plan.parts[0].style,pads.Add,deck);Is(pads.Count==2,"rubber "+at);
                foreach(var pad in pads){
                    Is(pad.kind==Timber.Rubber,"not rubber "+at);
                    foreach(var p in pad.top){
                        var q=new Vector2(p.x,p.z)-f.foot;float depth=Vector2.Dot(q,f.inward),side=Vector2.Dot(q,f.along),floor=f.low+Math.Max(0,depth)*(f.high-f.low)/f.run;
                        Is(Math.Abs(side)<f.width*.5f-.07f&&Math.Abs(side)>f.width*.5f-.08f,"between the girders "+at);
                        Is(deck?depth<.011f&&depth>-.201f:depth>-.001f&&depth<.201f,"its half "+at+" "+depth);
                        Is(p.y>floor-.002f&&p.y-pad.depth<floor&&p.y<floor+.021f,"on the boards "+at+" "+(p.y-floor));
                    }
                }
            }
            FlightShape.Support(f,plan.parts[0].style,plan.parts[0].points,new List<List<Vector2>>(),new List<Vector2>(),(q,top)=>Is(false,"a pile under a gangway"),_=>{});
            var walk=ZoneLayout.Create(plan,false,made);Is(walk!=null&&walk.walks.Count==1,"one walk over the gangway "+at);
            // The tide: longer or steeper, still one way.
            plan.parts[1].water=499;var low=Stairs.Of(plan)[0].flight;Is(low.truss&&Near(low.high-low.low,2.65f)&&low.run>=2.65f*3-.01f,"after the tide "+at);
            plan.parts[1].water=501.6f;Is(!Stairs.Of(plan)[0].flight.truss,"level with the pier "+at);
            plan.parts[1].water=500;plan.parts[fromRaft?1:0].style.entries[0].rail=2;Is(!Stairs.Of(plan)[0].flight.Railed(plan.parts[0].style),"rails taken off "+at);
        }
        Is(Stairs.Of(Pair(0,14,Way.Auto))[0].flight.truss&&!Stairs.Of(Pair(0,14,Way.Steps))[0].flight.truss&&Stairs.Of(Pair(0,14,Way.Ramp))[0].flight.truss&&Stairs.Of(Pair(0,14,Way.Auto,503))[0].flight.truss,"side by side");
        foreach(float gap in new[]{0f,1f})foreach(var way in new[]{Way.Auto,Way.Ramp}){
            Is(Stairs.Of(Pair(gap,3,way),null,out var tight).Count==0&&!string.IsNullOrEmpty(tight[0].reason),"steps where a gangway has no room "+gap+" "+way);
            Is(Stairs.Of(Pair(gap,3,Way.Steps)).Count==1,"steps the player asked for "+gap);
        }
        foreach(float width in new[]{1f,1.5f,2f,3f,6f,10f}){
            var way=Pair(0,20,Way.Auto);way.parts[0].style.entries[0].width=width;var f=Stairs.Of(way)[0].flight;string at="hinges "+width+" ";
            var places=FlightShape.Hinges(f.width);Is(Near(f.width,width)&&places.Count==(width<4?2:width<8?4:6),at+places.Count);
            float leaf=FlightShape.Hinge(f.width);Is(leaf>.3f&&(width<2||Near(leaf,.64f)),at+"leaf "+leaf);
            for(int i=1;i<places.Count;i++)Is(places[i]-places[i-1]>leaf+.05f&&(width<4||Math.Abs(places[i]-places[i-1]-2)<.5f),at+"apart "+(places[i]-places[i-1]));
            foreach(float side in places)Is(Math.Abs(side)+leaf*.5f+.05f<=width*.5f,at+"past the edge");
            float upper=f.run;foreach(bool deck in new[]{false,true}){
                var parts=new List<Block>();if(deck)FlightShape.Anchor(f,way.parts[0].style,parts.Add);else FlightShape.Build(f,way.parts[0].style,parts.Add);
                float near=float.MaxValue,far=float.MinValue;int plates=0;
                foreach(var b in parts){
                    float low=float.MaxValue,high=float.MinValue;foreach(var p in b.top){float d=Vector2.Dot(new Vector2(p.x,p.z)-f.foot,f.inward);low=Math.Min(low,d);high=Math.Max(high,d);}
                    near=Math.Min(near,low);far=Math.Max(far,high);
                    if(b.kind==Timber.Board)Is(high<=upper-Flight.HingeGap+.001f,at+"a board in the gap "+high);
                    if(high-low>.6f&&high-low<.75f&&(deck?low:high)>upper-.2f&&b.depth<.021f)plates++;
                }
                Is(plates==places.Count,at+"plates "+deck+" "+plates);
                Is(deck?near>=f.Axle-.001f&&far>upper+.55f:far<=f.Axle+.04f,at+"one half reaches over "+near+" "+far);
            }
        }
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

        // The end of a narrow pontoon goes away under the steps with the strips beside them, a wide one keeps its floor on both sides.
        foreach(float wide in new[]{2f,2.5f,3f,8f})foreach(float shift in new[]{0f,.5f,1f}){
            var pier=new Part{points=Rect(0,0,20,20),style=Bare()};var raft=Raft(Rect(20,10-wide*.5f,30,wide));raft.style.rail=true;
            raft.style.entries.Add(new Opening{edge=3,t=.5f,width=2,way=(int)Way.Steps+1,shift=2-shift});raft.style.openEntry=true;
            var plan=new Plan{height=501.35f,parts=new List<Part>{pier,raft}};var made=Stairs.Of(plan);string at="cut "+wide+" "+shift;
            Is(made.Count==1&&!made[0].flight.outside==shift<1,at+" steps "+made.Count);var f=made[0].flight;float end=20+f.Lower*f.run;
            var under=Passage.Under(made,1,raft.points);Is(under.Count==(shift>0?1:0)&&Passage.Under(made,0,pier.points).Count==0,at+" holes");
            bool Gone(float x,float y)=>under.Exists(h=>Picking.Contains(h,new Vector2(x,y)));
            var walk=ZoneLayout.Create(plan,false,made);Is(walk!=null&&walk.walks.Count==1,at+" walk");
            for(float x=20.05f;x<49;x+=x<25?.1f:2)for(float y=10-wide*.5f+.03f;y<10+wide*.5f;y+=.09f){
                bool below=x<end&&Math.Abs(y-10)<f.width*.5f,beside=x<end&&wide-f.width<1.2f;
                if(Math.Abs(x-end)<.02f||Math.Abs(Math.Abs(y-10)-f.width*.5f)<.02f)continue;
                Is(Gone(x,y)==(below||beside),at+" floor at "+x+" "+y);
                Is(!Gone(x,y)||below||!Picking.Contains(walk.walks[0],new Vector2(x,y)),at+" people over the water at "+x+" "+y);
            }
            // No rail is left over the hole.
            var cuts=Passage.Cuts(plan.Rings(1),1,raft.points,made);
            if(shift>0&&wide<4)foreach(int side in new[]{0,2}){float p=side==0?.1f:29.9f;Is(cuts[side].Exists(c=>c.x<=p&&c.y>=p),at+" a rail over the hole");}
            if(wide>4)Is(cuts[0].Count==0&&cuts[2].Count==0,at+" a rail is missing");
        }

        // Right beside the pier the kind can be changed there and back, also after the player has moved the climb: a ramp is a gangway again.
        foreach(bool fromRaft in new[]{false,true})foreach(float shift in new[]{0f,1f,1.4f,2f})foreach(bool narrow in new[]{false,true}){
            var plan=Pair(0,14,Way.Auto,502,fromRaft);if(narrow)plan.parts[1].points=Rect(20,8.8f,30,2.4f);
            var door=plan.parts[fromRaft?1:0].style.entries[0];door.shift=shift;string at="kind "+fromRaft+" "+shift+" "+narrow+" ";
            Flight Now(Way way,out Aim aim){door.way=(int)way+1;var made=Stairs.Of(plan,null,out var aims);Is(made.Count==1&&aims[0].reason==null,at+way+" "+aims[0].reason);aim=aims[0];return made[0].flight;}
            foreach(var way in new[]{Way.Ramp,Way.Steps,Way.Ramp,Way.Auto,Way.Ramp}){
                var f=Now(way,out var aim);
                Is(f.truss==(way!=Way.Steps),at+way+(f.truss?" is a gangway":" is no gangway"));
                // A gangway lies on the pontoon as a whole, there is nothing to move.
                if(f.truss)Is(!aim.movable&&!aim.displaced&&f.Lower==1,at+"a gangway moved");
                else Is(aim.movable&&(shift<1||!aim.displaced),at+"steps stay where they were put");
            }
        }
        // The editor fills the scene anew on every drawing while the layout stands: the chosen contour keeps its places on the screen.
        {
            var plan=Pair(0,14,Way.Steps);foreach(var part in plan.parts){part.boats.on=part.boats.started=true;part.boats.types.Add(Hull(7,2.5f));}
            plan.parts[0].id="pier";
            var scene=new MarinaScene{depth=_=>5};void Draw()=>MarinaSite.Fill(scene,plan.parts,plan.Level,null,null,_=>500);
            Draw();var stock=BoatCatalog.Build(null);var panel=new MarinaPanel(scene,()=>stock);
            foreach(var id in new[]{"pier","raft","pier"}){
                panel.Follow(id);int before=panel.Shown.Count;Is(before>3&&panel.Shown.TrueForAll(m=>m.section.id==id),"places of the chosen contour "+id+" "+before);
                for(int k=0;k<3;k++){
                    Draw();Is(panel.Shown.Count==before,"places gone after drawing again "+id+" "+panel.Shown.Count);
                    var mark=panel.Shown.Find(m=>m.berth!=null);var middle=(mark.points[0]+mark.points[2])*.5f;
                    Is(panel.Under(_=>middle)==mark.berth,"a place that cannot be clicked "+id);
                }
                Is(ReferenceEquals(panel.Shown,panel.Shown),"kept between frames");
            }
            panel.Follow("");Is(panel.Shown.Count==0,"places without a chosen contour");
        }
        // Its edge never dips under the water, and a big one rocks less than a small one.
        foreach(float reach in new[]{2f,10f,40f,150f})for(float t=0;t<60;t+=.13f){
            foreach(float over in new[]{.15f,.35f,1f}){
            Rocking.At(new Vector2(700,-300),reach,over,Rocking.Heave,t,out float up,out float x,out float z);
            Is(Math.Abs(up)+(Math.Abs(x)+Math.Abs(z))*reach<=Math.Min(over*.61f,.2f*Rocking.Share(reach)),"rocks too much");
            // The height of the player: never under the water, still at zero, more with more.
            Rocking.At(new Vector2(700,-300),reach,over,.3f,t,out float high,out float highX,out float highZ);
            Is(Math.Abs(high)+(Math.Abs(highX)+Math.Abs(highZ))*reach<=over*.91f&&Math.Abs(high)<=.3f*Rocking.Share(reach)+.0001f,"the highest rocking goes under the water");
            Is(Math.Abs(high)>=Math.Abs(up)-.0001f,"a greater height moves it less");
            Rocking.At(new Vector2(700,-300),reach,over,.06f,t,out float low,out _,out _);Is(Math.Abs(low)<=Math.Abs(up)+.0001f,"a smaller height moves it more");
            Rocking.At(new Vector2(700,-300),reach,over,0,t,out low,out highX,out highZ);Is(low==0&&highX==0&&highZ==0,"moves at zero");}
        }
        var clock=System.Diagnostics.Stopwatch.StartNew();
        var large=Raft(WalkPath.Outline(new List<Vector2>{new(0,0),new(250,0)},8));large.axis=new List<Vector2>{new(0,0),new(250,0)};large.pathWidth=8;large.style.loungers=7;large.style.loungerLayout=1;
        int row1=Lounge.Of(new Plan{height=502,parts=new List<Part>{large}},0,null).seats.Count;double took=clock.Elapsed.TotalMilliseconds;
        Console.WriteLine($"PASS pontoon rest: {posts} posts, {between} between boats, {piles} guide piles, {chairs} loungers, {gangs} gangways, shore, rocking; {row1} loungers on 250 m in {took:0.0} ms");
    }
}

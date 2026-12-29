using System;
using System.Collections.Generic;
using UnityEngine;
using PierBuilder;
static void Test(List<Vector2> p,float expected,Func<Vector2,bool> inside){
    if(Deck.Check(p)!=null)throw new Exception(Deck.Check(p));
    float area=0;int posts=0;
    Deck.Generate(p,(a,b,c,d,r)=>{
        var u=c-a;var v=d-b;
        area+=Math.Abs(u.x*v.y-v.x*u.y)/2;
        if(!inside((a+b+c+d)/4))throw new Exception("Outside deck");
    },q=>{posts++;if(!inside(q))throw new Exception("Outside post");});
    if(Math.Abs(area-expected)>.02||posts<3)throw new Exception("Area "+area);
    Console.WriteLine($"PASS {area:F2} m2, {posts} posts");
}
Test(new(){new(0,0),new(20,0),new(20,10),new(0,10)},200,q=>q.x>=0&&q.x<=20&&q.y>=0&&q.y<=10);
var bay=new List<Vector2>{new(0,0),new(20,0),new(20,20),new(15,20),new(15,5),new(5,5),new(5,20),new(0,20)};
for(int i=0;i<2;i++){Test(bay,250,q=>q.y<=5.001||q.x<=5.001||q.x>=14.999);bay.Reverse();}
Test(new(){new(0,0),new(10,10),new(0,20)},100,q=>q.x>=-.001&&q.x<=10.001);
if(Deck.Check(new(){new(0,0),new(5,5),new(5,0),new(0,5)})==null)throw new Exception();
Console.WriteLine("PASS crossing rejected");
var nodes=new List<Vector2>{new(0,0),new(16,0)};
var q=Snap.Resolve(nodes,new(16.7f,10),true,true,true,out bool close);
if(close||q.x!=16||q.y!=8)throw new Exception("Angle/grid");
nodes.Add(q);nodes.Add(new(0,8));
q=Snap.Resolve(nodes,new(.8f,.2f),true,true,true,out close);
if(!close||q.x!=0||q.y!=0||Deck.Check(nodes)!=null||nodes.Count!=4)throw new Exception("Close");
q=Snap.Resolve(nodes,new(.8f,.2f),false,false,false,out close);
if(close||q.x!=.8f)throw new Exception("Free");
var fromEdge=Snap.Resolve(new List<Vector2>{new(4,0)},new(4.3f,6),true,false,false,out close,8,false,new Vector2(1,0));
if(close||Math.Abs(fromEdge.x-4)>.02f||Math.Abs(fromEdge.y-6)>.02f)throw new Exception("Right angle from start edge");
var alongEdge=Snap.Resolve(new List<Vector2>{new(4,0)},new(10,.25f),true,false,false,out close,8,false,new Vector2(1,0));
if(close||Math.Abs(alongEdge.y)>.02f||Math.Abs(alongEdge.x-10)>.02f)throw new Exception("Straight from start edge");
Console.WriteLine("PASS angle, grid, closure, free positioning");
var slant=Snap.Resolve(new List<Vector2>{new(0,0),new(16,0)},new(20.2f,4.1f),false,false,false,out close,8,true);
if(close||Math.Abs(slant.x-16-(slant.y))>.02f||slant.y<3.5f)throw new Exception("Diagonal");
var pulled=new List<Vector2>{new(0,0),new(10,0),new(10,6),new(5,6),new(0,6)};
var corner=Snap.Pull(pulled,3,new Vector2(5.1f,10.8f),out int fromA,out int fromB);
if(fromA<0||fromB<0||Math.Abs(corner.x-5)>.05f||Math.Abs(corner.y-11)>.08f)throw new Exception("Corner guides");
var loose=Snap.Pull(pulled,3,new Vector2(5,8),out fromA,out fromB);
if(fromA>=0||fromB>=0||Math.Abs(loose.y-8)>.001f)throw new Exception("Loose pull");
Console.WriteLine("PASS 45 degree guides from neighboring corners");
var edgeRing=new List<Vector2>{new(0,4),new(2,2),new(6,2),new(8,0)};
var guided=Snap.Follow(edgeRing,2,new Vector2(4.1f,.05f),out fromA,out fromB,out bool caughtEdge);
if(!caughtEdge||fromA!=1||fromB>=0||Math.Abs(guided.x+guided.y-4)>.05f)throw new Exception("Neighbor edge guide");
var away=Snap.Follow(edgeRing,2,new Vector2(5,3),out fromA,out fromB,out caughtEdge);
if(caughtEdge||Math.Abs(away.x-5)>.001f)throw new Exception("Far from edge guide");
var drop=new Style{entries=new List<Opening>{new Opening{edge=1,t=.5f},new Opening{edge=3,t=.25f}}};
var dropRing=new List<Vector2>{new(0,0),new(4,0),new(4,4),new(0,4)};
drop.DropPoint(dropRing,2);dropRing.RemoveAt(2);
if(drop.entries[0].edge!=1||Math.Abs(drop.entries[0].t-.25f)>.001f||drop.entries[1].edge!=2||Math.Abs(drop.entries[1].t-.25f)>.001f)throw new Exception("Drop point entries");
Console.WriteLine("PASS neighbor edge guide and point deletion");
var settings=new Style{rim=.5f,width=.45f,gap=.05f,spacing=4};
foreach(bool reverse in new[]{false,true}){
    if(reverse)nodes.Reverse();
    if(settings.Error(nodes)!=null)throw new Exception(settings.Error(nodes));
    float total=0;int count=0;
    Deck.Generate(nodes,(a,b,c,d,row)=>{
        var u=c-a;var v=d-b;
        total+=Math.Abs(u.x*v.y-v.x*u.y)/2;
        if(Math.Abs(a.y-b.y)>.451)throw new Exception("Width");
    },pt=>{
        count++;
        if(pt.x<.45f||pt.x>15.55f||pt.y<.45f||pt.y>7.55f)throw new Exception("Post outside support");
    },settings);
    if(Math.Abs(total-16*8*.9)>.01||count<8)throw new Exception($"Overhang/gaps {total} {count}");
    Console.WriteLine($"PASS overhang/gaps {total:F2}, contour kept, {count} piles inset");
}
settings.posts=false;
Deck.Generate(nodes,(a,b,c,d,row)=>{},pt=>throw new Exception("Unexpected post"),settings);
Console.WriteLine("PASS no posts");
settings.boardTurn=true;
float turned=0;
Deck.Generate(nodes,(a,b,c,d,row)=>{
    var u=c-a;var v=d-b;
    turned+=Math.Abs(u.x*v.y-v.x*u.y)/2;
    if(Math.Abs(a.x-b.x)>.451)throw new Exception("Turned width");
},pt=>throw new Exception("Unexpected post"),settings);
if(Math.Abs(turned-16*8*.9)>.01)throw new Exception("Turned boards "+turned);
settings.boardTurn=false;
Console.WriteLine("PASS boards turn 90 degrees");
var original=new Plan{points=bay,height=2};
var wood=new Style{rim=0};
var lower=new Pier(1,original,wood);
original.height=5;
var upper=new Pier(2,original,wood);
var down=new Vector3(0,-1,0);
if(Picking.Nearest(new[]{upper,lower},new Vector3(2,12,2),down)!=upper)throw new Exception("Top deck");
if(Picking.Nearest(new[]{upper,lower},new Vector3(10,12,12),down)!=null)throw new Exception("Concave bay");
var edit=upper.Plan.Copy();var finish=upper.Style.Copy();
edit.points.Clear();finish.width=.6f;
if(upper.Plan.points.Count!=8||upper.Style.width!=.85f||lower.Plan.height!=2)throw new Exception("Snapshot mutation");
Console.WriteLine("PASS nearest deck, concave gap, independent style and shape");
var path=new Plan{points=new(){new(0,-4),new(0,4),new(20,4),new(20,-4)},height=2};
var furniture=new Style{rail=true,through=true,seating=1};
int pieces=0;
Furnish.Layout(path.points,furniture,(q,axis,w,d,y,height)=>{
    if((q.x<.2||q.x>19.8)&&Math.Abs(q.y)<1.9)throw new Exception("Blocked entrance");
    pieces++;
});
if(pieces<50)throw new Exception("Furniture");
var aligned=Snap.Align(path.points,new Vector2(19.8f,3.7f),out int along,out int across);
if(along<0||across<0||Math.Abs(aligned.x-20)>.001||Math.Abs(aligned.y-4)>.001)throw new Exception("Guides");
Console.WriteLine($"PASS two entrances, {pieces} elements, guides");
for(int cm=1;cm<=10;cm++)
    if(Style.Centimeters(cm*.01f,1,10)!=cm/100f)throw new Exception("Gap");
for(int cm=20;cm<=150;cm++)
    if(Style.Centimeters(cm*.01f,20,150)!=cm/100f)throw new Exception("Width");
if(Style.Centimeters(0,1,10)!=.01f||Style.Centimeters(.12f,1,10)!=.1f||
   Style.Centimeters(.163f,20,150)!=.2f||Style.Centimeters(2,20,150)!=1.5f)throw new Exception("Clamp");
var toneTest=new Style();
if(toneTest.tone!=-30||Math.Abs(toneTest.ToneValue()+10f)>.01f)throw new Exception("Default tone");
toneTest.tone=-20;if(Math.Abs(toneTest.ToneValue())>.01f)throw new Exception("Tone zero");
toneTest.tone=50;if(Math.Abs(toneTest.ToneValue()-50f)>.01f)throw new Exception("Tone max");
toneTest.tone=-70;if(Math.Abs(toneTest.ToneValue()+50f)>.01f)throw new Exception("Tone min");
var legacyTone=new Style{tone=0,toneShift=false};legacyTone.Ensure();
if(legacyTone.tone!=-20||Math.Abs(legacyTone.ToneValue())>.01f)throw new Exception("Legacy tone");
if(legacyTone.shade!=100||legacyTone.shade2!=100||legacyTone.shade3!=100)throw new Exception("Legacy board shade");
var legacyBoards=new Style{color=3,color2=0,boardColors=false};legacyBoards.Ensure();
if(legacyBoards.color2!=3)throw new Exception("Legacy board colors");
if(new Style().color2!=1||new Style().color3!=1||new Style().twoBoards||new Style().threeBoards)throw new Exception("Default board colors");
var boardSteps=new Style{color=2};boardSteps.Ensure();
boardSteps.AddBoard();if(!boardSteps.twoBoards||boardSteps.threeBoards||boardSteps.Boards()!=2||boardSteps.color2!=2)throw new Exception("Add second board");
boardSteps.color2=5;boardSteps.AddBoard();if(!boardSteps.threeBoards||boardSteps.Boards()!=3||boardSteps.color3!=5)throw new Exception("Add third board");
boardSteps.color3=7;boardSteps.DropBoard();if(boardSteps.threeBoards||boardSteps.Boards()!=2||boardSteps.color2!=5)throw new Exception("Drop third board");
boardSteps.DropBoard();if(boardSteps.twoBoards||boardSteps.Boards()!=1||boardSteps.color2!=2||boardSteps.color3!=2)throw new Exception("Drop second board");
var legacyTriple=new Style{color=1,color2=4,twoBoards=true,threeBoards=true,color3=6};legacyTriple.Ensure();
if(legacyTriple.Boards()!=3||legacyTriple.color3!=6)throw new Exception("Saved third board");
var legacyShade=new Style{tone=-40,twoBoards=true,threeBoards=true,color=1,color2=4,color3=6};legacyShade.Ensure();
if(legacyShade.tone!=-40||legacyShade.shade!=100||legacyShade.shade2!=100)throw new Exception("Legacy board tone");
var splitShade=new Style{color=1,color2=1,twoBoards=true,tone=-40,shade=100,shade2=200,shadePercent=true};splitShade.Ensure();
if(!splitShade.MixedBoards()||splitShade.tone!=-40)throw new Exception("Separate board tone");
if(Math.Abs(splitShade.BoardToneValue(0)+20f)>.01f||Math.Abs(splitShade.BoardToneValue(1)-80f)>.01f)throw new Exception("Board tone offset");
splitShade.shade=0;
if(Math.Abs(splitShade.BoardToneValue(0)+120f)>.01f)throw new Exception("Board tone dark end");
splitShade.shade=100;
var plainBoard=splitShade.BoardWood(0);var lightBoard=splitShade.BoardWood(1);
if(!(plainBoard.r<lightBoard.r))throw new Exception("Board tone differs");
var darkEnds=new Style{color=1,tone=-40,shade=0,shadePercent=true};darkEnds.Ensure();
if(!(darkEnds.BoardWood(0).r<plainBoard.r))throw new Exception("Board tone darkens");
splitShade.tone=10;
if(splitShade.shade!=100||splitShade.shade2!=200)throw new Exception("Shared tone stays separate");
var orderedShades=new Style{variation=true};orderedShades.Ensure();
if(orderedShades.BoardSlot(0)!=0||orderedShades.BoardSlot(1)!=13%4||orderedShades.BoardSlot(3)!=(3*13+1)%4)throw new Exception("Ordered board shades");
var randomShades=new Style{variation=true,randomShades=true,shadeSeed=17};randomShades.Ensure();
bool shuffled=false;var seen=new bool[4];
for(int row=0;row<24;row++){
    int shadeSlot=randomShades.BoardSlot(row);
    if(shadeSlot<0||shadeSlot>3||shadeSlot!=randomShades.BoardSlot(row))throw new Exception("Random board shade");
    seen[shadeSlot]=true;
    if(shadeSlot!=orderedShades.BoardSlot(row))shuffled=true;
}
if(!shuffled||Array.IndexOf(seen,false)>=0)throw new Exception("Random shade order");
var pairShades=new Style{color=1,color2=4,twoBoards=true,variation=true,randomShades=true,shadeSeed=9};pairShades.Ensure();
for(int row=0;row<12;row++){
    int shadeSlot=pairShades.BoardSlot(row);
    if((row%2==0&&shadeSlot>1)||(row%2==1&&shadeSlot<2))throw new Exception("Random shade keeps board color");
}
var railTint=new Style{railColor=99};railTint.Ensure();
if(railTint.railColorSet||railTint.railColor!=Style.LastColor)throw new Exception("Default rail color");
for(int i=0;i<Style.Colors.Length;i++){
    toneTest.color=i;toneTest.tone=-20;var neutral=toneTest.Wood();
    toneTest.tone=-70;var dark=toneTest.Wood();toneTest.tone=50;var light=toneTest.Wood();
    if(!(dark.r<neutral.r&&neutral.r<light.r))throw new Exception("Tone");
}
if(Style.Colors.Length!=8||Style.Names.Length!=8)throw new Exception("Wood colors");
Console.WriteLine("PASS 10 gaps, 131 widths, limits and wood tones");

foreach(var shape in new[]{path.points,bay}){
    foreach(bool reverse in new[]{false,true}){
        var p=new List<Vector2>(shape);
        if(reverse)p.Reverse();
        var inner=WalkingOutline.Inside(p,new Style{rim=0,walking=true});
        if(inner==null||inner.Count!=p.Count)throw new Exception("Missing walking surface");
        for(int i=0;i<inner.Count;i++)
            for(int k=0;k<=50;k++){
                var a=inner[i];var b=inner[(i+1)%inner.Count];
                if(!Picking.Contains(p,a+(b-a)*(k/50f)))throw new Exception("Unsafe edge");
            }
    }
}
if(WalkingOutline.Inside(new(){new(0,0),new(8,0),new(8,1),new(0,1)},new Style{rim=0,seating=1})!=null)throw new Exception("Narrow area");
Console.WriteLine("PASS walking area inset, both windings, concave pier, narrow deck rejection");
var plain=new Style{rim=0,posts=true};
var rates=ParkQuote.Calculate(path.points,plain);
if(rates.price!=5800||rates.attraction!=rates.attractionSuggested||rates.attraction<1||rates.leisure!=rates.leisureSuggested||rates.coverage!=rates.coverageSuggested||rates.capacity!=rates.capacitySuggested)
    throw new Exception("Base price "+rates.attraction+" "+rates.leisure+" "+rates.coverage+" "+rates.capacity+" "+rates.upkeep);
if(ParkQuote.MaxAppeal(80)>ParkQuote.MaxAppeal(400)||ParkQuote.MaxAppeal(400)>ParkQuote.MaxAppeal(10000)||ParkQuote.MaxAppeal(10000)<=ParkQuote.MaxAppeal(160))
    throw new Exception("Appeal ceiling");
plain.seating=1;
var upgrade=ParkQuote.Calculate(path.points,plain);
if(upgrade.price!=7120||upgrade.Due(rates)!=1320||rates.Due(upgrade)!=0||ParkQuote.MaxAppeal(upgrade.area)!=ParkQuote.MaxAppeal(rates.area))throw new Exception("Upgrade");
var hectare=new List<Vector2>{new(0,0),new(100,0),new(100,100),new(0,100)};
var wide=ParkQuote.Calculate(hectare,new Style{rim=0,posts=true});
if(wide.attractionSuggested<=rates.attractionSuggested||wide.attractionMax<wide.attractionSuggested)throw new Exception("Size appeal");
Console.WriteLine("PASS park costs, appeal, upkeep, upgrades and downgrades");
var ring=new List<Vector2>{new(0,0),new(12,0),new(12,12),new(0,12)};
var pixels=new Vector3[EdgePick.Limit];
pixels[0]=new(0,0,10);pixels[1]=new(120,0,20);pixels[2]=new(120,120,20);pixels[3]=new(0,120,10);
int pick=EdgePick.Find(ring,pixels,new(60,4),true,out int slot,out var onEdge);
if(pick!=-1||slot!=1||Math.Abs(onEdge.x-4)>.001||onEdge.y!=0)throw new Exception("Perspective insertion");
if(EdgePick.Find(ring,pixels,new(8,0),true,out slot,out _)!=0||slot!=-1)throw new Exception("Handle priority");
EdgePick.Find(ring,pixels,new(60,60),false,out slot,out _);
if(slot!=-1)throw new Exception("Interior click");
for(int i=0;i<4;i++){
    var next=(i+1)%4;
    var click=(Vector2)((pixels[i]+pixels[next])*.5f);
    EdgePick.Find(ring,pixels,click,false,out slot,out onEdge);
    if(slot!=i+1)throw new Exception("Ring order");
    var split=new List<Vector2>(ring);split.Insert(slot,onEdge);
    if(new Style().Error(split)!=null||WalkingOutline.Inside(split,new Style())==null)throw new Exception("Split geometry");
}
while(ring.Count<EdgePick.Limit)ring.Add(new(0,0));
EdgePick.Find(ring,pixels,new(60,0),true,out slot,out _);
if(slot!=-1)throw new Exception("Vertex cap");
Console.WriteLine("PASS click insert, perspective, all four sides, dragging priority, walking surface and cap");
var frameStyle=new Style();
int beams=0,braces=0;
void Member(Vector2 a,Vector2 b,float y0,float y1,float w,float d){
 if(y0==y1){beams++;return;}
 if(Math.Abs(y1-y0-(b-a).magnitude)>.0001f||y0-d<0)throw new Exception("Brace angle or footing");
 braces++;
}
TimberFrame.Span(new(0,0),new(5,0),4,frameStyle,_=>0,Member);
if(beams!=1||braces!=2)throw new Exception("Full frame");
TimberFrame.Span(new(0,0),new(5,0),4,frameStyle,q=>q.x<1?3.7f:0,Member);
if(beams!=2||braces!=3)throw new Exception("Sloping shore");
frameStyle.braces=false;
TimberFrame.Span(new(0,0),new(5,0),4,frameStyle,_=>0,Member);
if(beams!=3||braces!=3)throw new Exception("Bracing off");
frameStyle.posts=false;
TimberFrame.Span(new(0,0),new(5,0),4,frameStyle,_=>0,Member);
if(beams!=3)throw new Exception("Floating beam");
var supports=new List<Vector2>();
int spans=0;
Deck.Generate(bay,(a,b,c,d,i)=>{},q=>supports.Add(q),new Style(),(a,b)=>{
 if(!supports.Contains(a)||!supports.Contains(b))throw new Exception("Missing support");
 var mid=(a+b)*.5f;
 if(mid.y>5 && mid.x>5 && mid.x<15)throw new Exception("Beam across bay");
 spans++;
});
if(spans<10)throw new Exception("Missing perimeter");
Console.WriteLine("PASS paired 45 degree braces, sloped shore, toggles, concave footprint");

for(int step=1;step<=8;step++){
    var v=Snap.Resolve(new List<Vector2>{new(0,0)},new(step*2.6f,0),false,true,false,out _,step);
    if(Math.Abs(v.x-step*3)>.001f)throw new Exception("Step "+step);
}
var angled=new Style{braceHeight=1.2f};
int measured=0;
TimberFrame.Span(new(0,0),new(6,0),5,angled,_=>0,(a,b,h,k,w,d)=>{
    if(h==k)return;
    if(Math.Abs(k-h-1.2f)>.001f)throw new Exception("Height");
    measured++;
});
if(measured!=2)throw new Exception("No braces");
var mix=new Style{seating=3,entryEdge=1,entryT=.7f,seatSpacing=3};
string LayoutTypes(){
    string result="";
    Furnish.Layout(path.points,mix,(a,b,c,d,e,f)=>{},bench=>result+=bench?"B":"S");
    return result;
}
if(!LayoutTypes().StartsWith("BSB"))throw new Exception("Mixed seats");
mix.randomSeats=true;mix.furnitureSeed=1234;
if(LayoutTypes()!=LayoutTypes())throw new Exception("Unstable furniture");
mix.Ensure();
mix.SplitEdge(2,.5f);
if(mix.entryEdge!=2||Math.Abs(mix.entryT-.4f)>.001f||mix.Center(2)!=1)throw new Exception("Entry split");
mix.entries.Add(new Opening{edge=2,t=.15f});
if(mix.entries.Count!=2||mix.Hit(2,.4f,8)<0||mix.Hit(2,.15f,8)<0)throw new Exception("Shared edge openings");
Console.WriteLine("PASS 1-8 m steps, brace height, mixed seats, stable randomization, entrance split");

mix.rim=0;mix.entries[0].edge=1;mix.entryEdge=1;
for(int mask=1;mask<=3;mask++){
    mix.seating=mask;mix.randomSeats=false;
    var full=LayoutTypes();
    mix.randomSeats=true;
    bool skipped=false;
    for(int seed=0;seed<32;seed++){
        mix.furnitureSeed=seed;
        string actual=LayoutTypes();
        if(actual!=LayoutTypes()||(mask==1&&actual.Contains("S"))||(mask==2&&actual.Contains("B")))throw new Exception("Spawn types");
        if(actual.Length<full.Length)skipped=true;
        int cost=0;
        foreach(char ch in actual)cost+=ch=='B'?120:50;
        if(ParkQuote.Calculate(path.points,mix).furnitureCost!=cost)throw new Exception("Spawn cost");
    }
    if(!skipped)throw new Exception("Missing skips");
}
mix.seating=1;mix.randomSeats=false;mix.skipChance=0;mix.skipChanceSet=true;
var kept=LayoutTypes();
mix.randomSeats=true;mix.furnitureSeed=7;
if(kept.Length==0||LayoutTypes()!=kept||LayoutTypes()!=LayoutTypes())throw new Exception("Zero skip");
mix.skipChance=100;
if(LayoutTypes().Length!=0)throw new Exception("Full skip");
mix.skipChance=25;
var snapSkip=new Style{skipChance=37,skipChanceSet=true};snapSkip.Ensure();
if(snapSkip.skipChance!=35)throw new Exception("Skip chance snaps to 5 percent");
var keepSkip=new Style{skipChance=99,skipChanceSet=true};keepSkip.Ensure();
if(keepSkip.skipChance!=99)throw new Exception("Skip chance keeps 99");
Console.WriteLine("PASS spawn gaps, enabled types, repeatability and quote for 96 layouts");

foreach(int mask in new[]{1,4,8,13,15,2}){
    var picks=new System.Collections.Generic.HashSet<int>();
    var styleTest=new Style{seating=mask,seatSpacing=3};
    Furnish.Layout(path.points,styleTest,(a,b,c,d,e,f)=>{},null,(model,center,inward)=>{
        if((mask&model)==0||model==2||!Picking.Contains(path.points,center+inward*.1f))throw new Exception("Wrong bench");
        picks.Add(model);return true;
    });
    foreach(int bit in new[]{1,4,8})if(picks.Contains(bit)!=((mask&bit)!=0))throw new Exception("Missing bench type");
}
Console.WriteLine("PASS bench model selection, cycling and stool exclusion");

foreach(int seat in new[]{0,1,2,4,8,15}){
    int props=0,rails=0;
    Furnish.Layout(path.points,new Style{rail=true,seating=seat},(a,b,c,d,e,f)=>props++,railBox:(a,b,c,d,e,f)=>rails++);
    if(rails==0||(props==0)!=(seat==0))throw new Exception("Preview material routing");
}
Console.WriteLine("PASS preview furniture isolated from wooden rails");

var loop=new List<Vector2>{new(0,0),new(20,0),new(20,10),new(0,10)};
var closedRails=RailPath.Runs(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>()});
if(closedRails.Count!=1||closedRails[0].Count<5||(closedRails[0][0]-closedRails[0][closedRails[0].Count-1]).sqrMagnitude>.0001f)
    throw new Exception("Closed fence loop");
var gapped=new Style{rail=true,rim=0,entryWidth=4,entries=new List<Opening>{new Opening{edge=0,t=.5f}}};
var openRails=RailPath.Runs(loop,gapped);
if(openRails.Count!=1)throw new Exception("Single entrance should leave one open run");
foreach(var run in openRails)foreach(var p in run)if(p.y<.001f&&p.x>8&&p.x<12)throw new Exception("Fence crossed entrance");
gapped.entries.Add(new Opening{edge=2,t=.5f});
if(RailPath.Runs(loop,gapped).Count!=2)throw new Exception("Two entrances split fence");
if(!RailPath.NetworkFence("FenceCityParkHigh01")||RailPath.NetworkFence("FenceResidentialPieceLow01")||RailPath.NetworkFence("EU_Railing01")||RailPath.NetworkFence(RailPath.CustomFence))
    throw new Exception("Fence catalog filter");
if(!RailPath.SelectableFence(RailPath.CustomFence)||RailPath.Label(RailPath.CustomFence)!="Кастомные перила")
    throw new Exception("Custom rail type");
if(!RailPath.CustomFenceType(RailPath.CustomBaluster)||RailPath.NetworkFence(RailPath.CustomBaluster)||RailPath.Label(RailPath.CustomBaluster)!="Кастомные балясины")
    throw new Exception("Custom baluster type");
if(!RailPath.CustomFenceType(RailPath.CustomDiagonal)||!RailPath.DiagonalFence(RailPath.CustomDiagonal)||RailPath.NetworkFence(RailPath.CustomDiagonal)||RailPath.Label(RailPath.CustomDiagonal)!="Кастомные диагонали")
    throw new Exception("Custom diagonal type");
int classic=0,balusters=0,diagonals=0;float diagonalLow=9,diagonalHigh=0;
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomFence},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>classic++);
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomBaluster},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>balusters++);
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomDiagonal,railHeight=1.05f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>{},railDiag:(a,b,y0,y1)=>{diagonals++;diagonalLow=Math.Min(diagonalLow,Math.Min(y0,y1));diagonalHigh=Math.Max(diagonalHigh,Math.Max(y0,y1));});
if(classic==0||balusters<=classic)throw new Exception("Custom rail designs");
if(diagonals<4||diagonalLow<.4f||diagonalHigh>1.06f||diagonalLow>=diagonalHigh)throw new Exception("Diagonal rails stop at the middle rail");
int vees=0,crosses=0;bool veeDown=false,crossUp=false,crossDown=false;
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomDiagonal,railHeight=1.05f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>{},railDiag:(a,b,y0,y1)=>{vees++;if(y0>y1)veeDown=true;});
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomDiagonal,railHeight=1.05f,railCross=true},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>{},railDiag:(a,b,y0,y1)=>{crosses++;if(y0<y1)crossUp=true;if(y0>y1)crossDown=true;});
if(!veeDown||!crossUp||!crossDown||crosses!=vees)throw new Exception("Diagonal V and X");
float closeBay=0,wideBay=0;
bool NearPost(List<Vector2> posts,Vector2 p){foreach(var post in posts)if((post-p).sqrMagnitude<.0004f)return true;return false;}
void CheckDiags(float step,bool cross,ref float bay){
    var posts=new List<Vector2>();var bars=new List<(Vector2 a,Vector2 b,float y0,float y1)>();
    Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomDiagonal,railHeight=1.05f,railStep=step,railCross=cross},(a,b,c,d,e,f)=>{},railBox:(c,u,w,d,b,h)=>{if(Math.Abs(w-.106f)<.001f&&Math.Abs(h-1.05f)<.001f)posts.Add(c);},railDiag:(from,to,y0,y1)=>bars.Add((from,to,y0,y1)));
    if(bars.Count<4)throw new Exception("Diagonal bay");
    foreach(var bar in bars){
        bay=Math.Max(bay,(bar.b-bar.a).magnitude);
        bool aPost=NearPost(posts,bar.a),bPost=NearPost(posts,bar.b);
        if(cross){if(!aPost||!bPost)throw new Exception("X ends miss the posts");}
        else if((Math.Abs(bar.y0-1.05f)<.001f&&!aPost)||(Math.Abs(bar.y1-1.05f)<.001f&&!bPost))throw new Exception("V ends miss the posts");
    }
}
CheckDiags(2f,false,ref closeBay);CheckDiags(3f,false,ref wideBay);
if(wideBay<=closeBay+.2f)throw new Exception("V follows the post step");
closeBay=0;wideBay=0;
CheckDiags(2f,true,ref closeBay);CheckDiags(3f,true,ref wideBay);
if(wideBay<=closeBay+.2f)throw new Exception("X follows the post step");
float lowMid=0,highMid=0,lowBar=9,highBar=9;
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomDiagonal,railHeight=1.05f,railMid=.35f},(a,b,c,d,e,f)=>{},railBox:(c,u,w,d,b,h)=>{if(Math.Abs(d-.065f)<.001f&&Math.Abs(h-.07f)<.001f)lowMid=b;},railDiag:(from,to,y0,y1)=>{lowBar=Math.Min(lowBar,Math.Min(y0,y1));});
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomDiagonal,railHeight=1.05f,railMid=.80f},(a,b,c,d,e,f)=>{},railBox:(c,u,w,d,b,h)=>{if(Math.Abs(d-.065f)<.001f&&Math.Abs(h-.07f)<.001f)highMid=b;},railDiag:(from,to,y0,y1)=>{highBar=Math.Min(highBar,Math.Min(y0,y1));});
if(Math.Abs(lowMid-.35f)>.001f||Math.Abs(highMid-.80f)>.001f||highBar<=lowBar+.3f)throw new Exception("Middle rail height");
var oldMid=new Style{rail=true,railHeight=1.05f};oldMid.Ensure();
if(Math.Abs(oldMid.railMid-1.05f*.48f)>.001f)throw new Exception("Old saves keep the middle rail");
var followMid=new Style{rail=true,railHeight=1.05f};followMid.Ensure();
followMid.SetRailHeight(.5f);
if(Math.Abs(followMid.railMid-.5f*.48f)>.001f)throw new Exception("Middle rail follows the short top rail");
followMid.SetRailHeight(1.6f);
if(Math.Abs(followMid.railMid-1.6f*.48f)>.001f)throw new Exception("Middle rail follows the tall top rail");
followMid.SetRailHeight(1.05f);
if(Math.Abs(followMid.railMid-1.05f*.48f)>.001f)throw new Exception("Middle rail returns with the top rail");
var stuckMid=new Style{rail=true,railHeight=1.05f,railMid=.32f};stuckMid.Ensure();
if(Math.Abs(stuckMid.railMid-1.05f*.48f)>.001f)throw new Exception("Stuck middle rail returns under the top rail");
var keptMid=new Style{rail=true,railHeight=1.05f,railMid=.80f};keptMid.Ensure();
keptMid.SetRailHeight(1.6f);
if(Math.Abs(keptMid.railMid-.80f/1.05f*1.6f)>.001f)throw new Exception("Custom middle rail keeps its share of the top rail");
var diagonalChoice=new Style{railParts=true,railV=true,railCross=true,railBar=true,railBaluster=true};
diagonalChoice.Ensure();
if(diagonalChoice.railV||!diagonalChoice.railCross)throw new Exception("Legacy diagonal conflict");
foreach(bool selectCross in new[]{false,true,false,true}){
    diagonalChoice.ToggleDiagonal(selectCross);
    diagonalChoice.Ensure();
    if(diagonalChoice.railV==selectCross||diagonalChoice.railCross!=selectCross||!diagonalChoice.railBar||!diagonalChoice.railBaluster)
        throw new Exception("Exclusive rail diagonals");
}
diagonalChoice.ToggleDiagonal(true);
if(diagonalChoice.railV||diagonalChoice.railCross)throw new Exception("Disable diagonals");
Console.WriteLine("PASS exclusive rail V/X");
int mixed=0;
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomFence,railParts=true,railBar=true,railBaluster=true,railV=true,railCross=true,railHeight=1.05f,railStep=.25f,railPostStep=2f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>mixed++,railDiag:(a,b,y0,y1)=>mixed++);
if(mixed<=balusters)throw new Exception("Rail parts combine");
int sparse=0,dense=0;
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomBaluster,railStep=.50f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>sparse++);
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomBaluster,railStep=.20f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>dense++);
if(dense<=sparse)throw new Exception("Baluster step");
var snapBaluster=new Style{railFence=RailPath.CustomBaluster,railStep=.16f};snapBaluster.Ensure();
if(Math.Abs(snapBaluster.railStep-.25f)>.001f)throw new Exception("Baluster step outside 20-50 returns to 25 cm");
var snapBalusterStep=new Style{railFence=RailPath.CustomBaluster,railStep=.32f};snapBalusterStep.Ensure();
if(Math.Abs(snapBalusterStep.railStep-.30f)>.001f)throw new Exception("Baluster step snaps to 5 cm");
var snapPosts=new Style{railFence=RailPath.CustomFence,railStep=3.4f};snapPosts.Ensure();
if(Math.Abs(snapPosts.railStep-3f)>.001f)throw new Exception("Post step above 3 m clamps to 3 m");
var snapPostsKeep=new Style{railFence=RailPath.CustomFence,railStep=2.2f};snapPostsKeep.Ensure();
if(Math.Abs(snapPostsKeep.railStep-2.2f)>.001f)throw new Exception("Post step inside 0.8-3 stays");
var snapPostsLow=new Style{railFence=RailPath.CustomFence,railStep=.4f};snapPostsLow.Ensure();
if(Math.Abs(snapPostsLow.railStep-2f)>.001f)throw new Exception("Post step below 0.8 m returns to 2 m");
var snapBalusterPosts=new Style{railFence=RailPath.CustomBaluster,railStep=.25f,railPostStep=3.4f};snapBalusterPosts.Ensure();
if(Math.Abs(snapBalusterPosts.railPostStep-3f)>.001f)throw new Exception("Baluster post step above 3 m clamps to 3 m");
var snapBalusterPostsLow=new Style{railFence=RailPath.CustomBaluster,railStep=.25f,railPostStep=0};snapBalusterPostsLow.Ensure();
if(Math.Abs(snapBalusterPostsLow.railPostStep-2.2f)>.001f)throw new Exception("Missing baluster post step returns to 2.2 m");
int closePosts=0,widePosts=0;
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomBaluster,railStep=.25f,railPostStep=.8f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>closePosts++);
Furnish.Layout(loop,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomBaluster,railStep=.25f,railPostStep=3f},(a,b,c,d,e,f)=>{},railBox:(a,b,c,d,e,f)=>widePosts++);
if(closePosts<=widePosts)throw new Exception("Baluster post step");
Console.WriteLine("PASS network fence runs, entrance gaps and catalog filter");

plain.attraction=Math.Max(1,upgrade.attractionSuggested);
plain.leisure=upgrade.leisureSuggested+2;
var manual=ParkQuote.Calculate(path.points,plain);
if(manual.attraction!=plain.attraction||manual.leisure!=plain.leisure||manual.price!=upgrade.price||
   manual.furnitureCost!=upgrade.furnitureCost||manual.deckCost+manual.railCost+manual.furnitureCost!=manual.price)
    throw new Exception("Manual attraction");
plain.attraction=200;
if(ParkQuote.Calculate(path.points,plain).attraction!=100)throw new Exception("Appeal clamp");
plain.attraction=0;plain.leisure=0;
if(ParkQuote.Calculate(path.points,plain).price!=upgrade.price||ParkQuote.Calculate(path.points,plain).leisure!=upgrade.leisureSuggested)throw new Exception("Suggested stats");
var legacy=new Style{attraction=30};
legacy.Ensure();
if(legacy.attraction!=30||!legacy.appealUnits||!legacy.parkScale)throw new Exception("Legacy appeal");
var tiered=new Style{attraction=2,appealUnits=true};
tiered.Ensure();
if(tiered.attraction!=20||!tiered.parkScale)throw new Exception("Tier appeal");
Console.WriteLine("PASS park slider, cost breakdown, upkeep, leisure and size ceiling");
var left=new List<Vector2>{new(0,0),new(8,0),new(8,6),new(0,6)};
var right=new List<Vector2>{new(8,0),new(16,0),new(16,6),new(8,6)};
var shared=Join.Shared(left,1,new List<List<Vector2>>{right});
if(shared.Count!=1||Math.Abs(shared[0].x)>0.01||Math.Abs(shared[0].y-6)>0.01)throw new Exception("Shared edge");
if(Join.InteriorsOverlap(left,right))throw new Exception("Touching contours");
if(!Join.NearEdge(left,new Vector2(8.3f,3f),out var seated,.45f)||Math.Abs(seated.x-8f)>.001f||Math.Abs(seated.y-3f)>.001f)throw new Exception("Edge snap");
if(Join.NearEdge(left,new Vector2(8.3f,3f),out _))throw new Exception("Tight edge snap");
var overlap=new List<Vector2>{new(4,1),new(12,1),new(12,5),new(4,5)};
if(!Join.InteriorsOverlap(left,overlap))throw new Exception("Overlapping contours");
var cuts=new List<Vector2>[4];
cuts[1]=shared;
var openFence=RailPath.Runs(left,new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>()},cuts);
foreach(var run in openFence)for(int i=0;i<run.Count-1;i++){
    var a=run[i];var b=run[i+1];
    if(Math.Abs(a.x-8)<.01&&Math.Abs(b.x-8)<.01)throw new Exception("Fence on shared edge");
}
var strip=WalkPath.Outline(new List<Vector2>{new(0,0),new(10,0),new(10,6)},2.4f);
if(strip==null||strip.Count<6||Deck.Check(strip)!=null)throw new Exception("Path outline");
if(Math.Abs((strip[1]-strip[0]).normalized.y)>.05)throw new Exception("Path first edge");
if(!WalkPath.Sides(new List<Vector2>{new(0,0),new(10,0)},2.4f,out var pathLeft,out var pathRight)||pathLeft.Count!=2||pathRight.Count!=2)throw new Exception("Path sides");
if(Math.Abs((pathLeft[0]-pathRight[0]).magnitude-2.4f)>.02f)throw new Exception("Path width");
Console.WriteLine("PASS shared passage, overlap rejection and path outline");
var deckPlan=new Plan{height=4,points=new List<Vector2>{new(0,0),new(10,0),new(10,6),new(0,6)}};
deckPlan.parts[0].style=new Style();
var deckPier=new Pier(1,deckPlan,deckPlan.parts[0].style);
if(!Picking.Hit(new[]{deckPier},new Vector3(5,10,3),new Vector3(0,-1,0),out _,out var deckHit,out var deckDistance)
   ||Math.Abs(deckHit.y-4)>.01f||Math.Abs(deckDistance-6)>.01f)throw new Exception("Deck ray");
if(Picking.Hit(new[]{deckPier},new Vector3(12,10,3),new Vector3(0,-1,0),out _,out _,out _))throw new Exception("Missed deck");
Console.WriteLine("PASS deck ray hits the pier plane");
{
    Plan RectPier(float w,float h)=>new Plan{points=new List<Vector2>{new(0,0),new(w,0),new(w,h),new(0,h)}};
    bool InZone(List<List<Vector2>> zones,float x,float y)=>zones.Exists(r=>Picking.Contains(r,new Vector2(x,y)));
    double ZoneArea(List<List<Vector2>> zones){
        double sum=0;
        foreach(var ring in zones){
            double twice=0;
            for(int j=0;j<ring.Count;j++){
                var a=ring[j];var b=ring[(j+1)%ring.Count];
                twice+=(double)a.x*b.y-(double)a.y*b.x;
            }
            sum+=Math.Abs(twice)/2;
        }
        return sum;
    }
    foreach(int w in new[]{8,16,20,21,32,40,65,100}){
        var shape=RectPier(w,w);
        foreach(bool park in new[]{false,true}){
            var z=ZoneLayout.Create(shape,park)??throw new Exception("No zones");
            var whole=(w-.84)*(w-.84);var core=Math.Pow(Math.Max(0,w-10.84),2);
            if(Math.Abs(ZoneArea(z.walks)+ZoneArea(z.parks)-(park?whole:whole-core))>.05)throw new Exception("Zone coverage "+w);
            if(!park&&z.parks.Count>0)throw new Exception("Park off");
            if(w>=16&&InZone(z.walks,w*.5f,w*.5f)!=(park&&w>60.84))throw new Exception("Centre "+w);
            if(w==32){
                if(!InZone(z.walks,5.41f,9)||InZone(z.walks,5.43f,9))throw new Exception("Perimeter width");
                if(park&&!InZone(z.parks,16,16))throw new Exception("Small park must remain uncut");
            }
        }
    }
    var square=RectPier(170.84f,170.84f);
    var gridZones=ZoneLayout.Create(square,true);
    if(gridZones.parks.Count!=9||Math.Abs(ZoneArea(gridZones.parks)-22500)>.1||
        !InZone(gridZones.walks,55.43f,12)||!InZone(gridZones.walks,60.41f,12)||
        !InZone(gridZones.parks,60.43f,12)||!InZone(gridZones.parks,55.41f,12))throw new Exception("Tile and gap");
    var custom=RectPier(40.84f,40.84f);
    custom.parts[0].style.tileSize=17;custom.parts[0].style.walkWidth=2;
    var customZones=ZoneLayout.Create(custom,true);
    if(customZones.parks.Count!=4||Math.Abs(ZoneArea(customZones.parks)-4*17*17)>.1||
       !InZone(customZones.walks,20,11)||InZone(customZones.walks,3,11))throw new Exception("Custom width");
    if(InZone(ZoneLayout.Create(custom,false).walks,20,11))throw new Exception("Grid without park");
    var joined=RectPier(15,30);
    joined.parts.Add(new Part{points=new List<Vector2>{new(15,30),new(30,30),new(30,0),new(15,0)}});
    var combined=ZoneLayout.Create(joined,false);
    if(InZone(combined.walks,14.8f,15))throw new Exception("Internal seam");
    var concavePier=new Plan{points=new List<Vector2>{new(0,0),new(40,0),new(40,15),new(12,15),new(12,40),new(0,40)}};
    var cells=ZoneLayout.Create(concavePier,true);
    if(InZone(cells.parks,25,25)||InZone(cells.walks,25,25))throw new Exception("Outside pier");
    Console.WriteLine("PASS 50m tiles, adjustable gaps, perimeter, park cells, joined and concave decks");
}
if(Style.SnapTileSize(0)!=0||Style.SnapTileSize(3)!=2||Style.SnapTileSize(30)!=25||Style.SnapTileSize(50)!=50||Style.SnapTileSize(90)!=100||Style.SnapTileSize(280)!=300||Style.SnapTileSize(300)!=300)throw new Exception("Park zone steps");
Console.WriteLine("PASS park zone snaps to growing steps");
var legacyTextureColor=new Style{textureColor=false,postTextureColor=false};legacyTextureColor.Ensure();
if(!legacyTextureColor.textureColor||!legacyTextureColor.postTextureColor)throw new Exception("Legacy texture color");
var keptTextureColor=new Style();keptTextureColor.Ensure();keptTextureColor.textureColor=false;keptTextureColor.postTextureColor=false;keptTextureColor.Ensure();
if(keptTextureColor.textureColor||keptTextureColor.postTextureColor)throw new Exception("Texture color stays off");
Console.WriteLine("PASS texture color defaults on and stays when turned off");
KnotGrain.Warp(.2f,.2f,0,3,out float clearU,out float clearV);
if(Math.Abs(clearU-.2f)>1e-5f||Math.Abs(clearV-.2f)>1e-5f)throw new Exception("No knots leave grain straight");
KnotGrain.Center(2,out float knotU,out float knotV);
KnotGrain.Warp(knotU,knotV+.03f,5,3,out _,out float nearV);
KnotGrain.Warp(knotU,knotV+.28f,5,3,out _,out float farV);
if(!(nearV<knotV+.03f-.004f))throw new Exception("Grain sample moves toward the knot");
if(Math.Abs(farV-(knotV+.28f))>Math.Abs(nearV-(knotV+.03f)))throw new Exception("Far grain stays straighter");
float seamV=knotV+.5f;if(seamV>=1f)seamV-=1f;
KnotGrain.Warp(knotU,seamV-.001f,5,6,out _,out float seamA);
float seamNext=seamV+.001f;if(seamNext>=1f)seamNext-=1f;
KnotGrain.Warp(knotU,seamNext,5,6,out _,out float seamB);
if(Math.Abs(seamB-seamA)>=.01f)throw new Exception("Large knots keep grain continuous across the tile seam");
Console.WriteLine("PASS knot grain bends around the knot and fades with distance");
foreach(float pathWide in new[]{1f,2.4f,3.9f,8f}){
    var pathAxisCheck=new List<Vector2>{new(0,0),new(12,0),new(12,8)};
    var pathRing=WalkPath.Outline(pathAxisCheck,pathWide);
    var pathLook=new Style();
    if(Deck.Check(pathRing)!=null)throw new Exception("Path outline "+pathWide);
    pathLook.FitRim(pathRing);
    if(pathLook.Error(pathRing)!=null)throw new Exception("Path rim "+pathWide+" "+pathLook.Error(pathRing));
    var pathPlan=new Plan{height=2,parts=new List<Part>{new Part{points=pathRing,style=pathLook,axis=pathAxisCheck,pathWidth=pathWide}}};
    if(ZoneLayout.Create(pathPlan,false)==null)throw new Exception("Path zone "+pathWide);
}
var quayRing=new List<Vector2>{new(0,0),new(16,0),new(16,10),new(0,10)};
var outwardPath=WalkPath.Outline(new List<Vector2>{new(8,0),new(8,-9)},2.4f);
if(Join.InteriorsOverlap(quayRing,outwardPath)||new Style().Error(outwardPath)!=null)throw new Exception("Path join");
var shortPath=WalkPath.Outline(new List<Vector2>{new(0,0),new(1.2f,0)},2.4f);
var shortLook=new Style();
if(shortLook.Error(shortPath)==null)throw new Exception("Short path rim");
shortLook.FitRim(shortPath);
if(shortLook.Error(shortPath)!=null||ZoneLayout.Create(new Plan{parts=new List<Part>{new Part{points=shortPath,style=shortLook}}},false)==null)throw new Exception("Short path fit");
Console.WriteLine("PASS path width, rim fit and contour join");
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Contact: "+what);}
    bool Near(float x,float y,float by=.001f)=>Math.Abs(x-y)<=by;
    var low=new List<Vector2>{new(0,0),new(8,0),new(8,6),new(0,6)};
    var side=new List<Vector2>{new(8,0),new(16,0),new(16,6),new(8,6)};
    var lowWas=new List<Vector2>(low);var sideWas=new List<Vector2>(side);

    Is(Contact.Find(low,1,2f,side,3,2f,out var c)&&c.upper==Upper.Level&&c.delta==0,"level dry joint");
    Is(c.edgeA==1&&c.edgeB==3&&Near(c.Length,6)&&Near(c.a0,0)&&Near(c.a1,1)&&Near(c.b0,0)&&Near(c.b1,1),"full edge");
    Is((c.from-new Vector2(8,0)).magnitude<.001f&&(c.to-new Vector2(8,6)).magnitude<.001f,"segment follows edge A");
    Is(Contact.Find(low,1,1f,side,3,2.2f,out c)&&Near(c.delta,1.2f)&&c.upper==Upper.B,"B above");
    Is(Contact.Find(low,1,1f,side,3,-.5f,out c)&&Near(c.delta,-1.5f)&&c.upper==Upper.A,"A above");
    Is(Contact.Find(side,3,2.2f,low,1,1f,out c)&&Near(c.delta,-1.2f)&&c.upper==Upper.A&&c.edgeA==3&&c.edgeB==1,"swapped contours");
    Is(Contact.Find(low,1,1f,side,3,1.0005f,out c)&&c.upper==Upper.Level&&Contact.Find(low,1,1f,side,3,1.002f,out c)&&c.upper==Upper.B,"even limit");
    Is(!Contact.Find(low,1,float.NaN,side,3,1,out _),"unknown height");

    // Reversed windings: the same segment, only the edge numbers and directions change.
    var lowBack=new List<Vector2>(low);lowBack.Reverse();
    var sideBack=new List<Vector2>(side);sideBack.Reverse();
    Is(Contact.Find(lowBack,1,0,side,3,1,out c)&&Near(c.Length,6)&&c.from.y>c.to.y&&c.upper==Upper.B,"A reversed");
    Is(Contact.Find(low,1,0,sideBack,3,1,out c)&&Near(c.Length,6)&&c.from.y<c.to.y,"B reversed");
    Is(Contact.Find(lowBack,1,0,sideBack,3,1,out c)&&Near(c.Length,6),"both reversed");

    var part=new List<Vector2>{new(8,1.5f),new(14,1.5f),new(14,9),new(8,9)};
    Is(Contact.Find(low,1,0,part,3,1,out c)&&Near(c.Length,4.5f)&&Near(c.a0,.25f)&&Near(c.a1,1)&&Near(c.b0,.4f)&&Near(c.b1,1),"partial contact");
    Is(!Contact.Find(low,1,0,part,1,1,out _)&&!Contact.Find(low,0,0,part,3,1,out _),"only the touching pair");
    Is(!Contact.Find(low,-1,0,part,3,1,out _)&&!Contact.Find(low,1,0,part,4,1,out _),"edge numbers");

    var corner8=new List<Vector2>{new(8,6),new(14,6),new(14,12),new(8,12)};
    var tip=new List<Vector2>{new(8,3),new(12,1),new(12,5)};
    for(int i=0;i<4;i++){
        for(int j=0;j<4;j++)Is(!Contact.Find(low,i,0,corner8,j,1,out _),"corner touch");
        for(int j=0;j<3;j++)Is(!Contact.Find(low,i,0,tip,j,1,out _),"corner against edge");
    }
    List<Vector2> Shift(float by)=>side.ConvertAll(q=>q+new Vector2(by,0));
    Is(Contact.Find(low,1,0,Shift(Join.Touch-.01f),3,1,out _),"gap inside the touch limit");
    Is(!Contact.Find(low,1,0,Shift(Join.Touch+.01f),3,1,out _),"gap beyond the touch limit");
    Is(Contact.Find(low,1,0,Shift(-.002f),3,1,out _)&&!Contact.Find(low,1,0,Shift(-.02f),3,1,out _),"bite");
    Is(!Contact.Find(low,1,0,new List<Vector2>{new(4,0),new(8,0),new(8,6),new(4,6)},1,1,out _),"contour inside the other");
    var stub=new List<Vector2>{new(8,0),new(16,0),new(16,6),new(8,6),new(8,6)};
    Is(!Contact.Find(low,1,0,stub,3,1,out _)&&Contact.Find(low,1,0,stub,4,1,out _),"zero edge");

    // A path drawn off a turned edge far from the map origin.
    var dice=new System.Random(1);
    for(int k=0;k<500;k++){
        double turn=dice.NextDouble()*Math.PI*2;
        var way=new Vector2((float)Math.Cos(turn),(float)Math.Sin(turn));var away8=new Vector2(-way.y,way.x);
        var o=new Vector2((float)dice.NextDouble()*2000-1000,(float)dice.NextDouble()*2000-1000);
        var quay=new List<Vector2>{o,o+way*16,o+way*16-away8*10,o-away8*10};
        var start=o+way*(3+(float)dice.NextDouble()*8);
        var ramp=WalkPath.Outline(new List<Vector2>{start,start+away8*9},2.4f);
        bool one=Contact.Find(quay,0,1,ramp,3,2,out var ab),two=Contact.Find(ramp,3,2,quay,0,1,out var ba);
        Is(one&&two&&Near(ab.Length,2.4f,.01f)&&Near(ba.Length,2.4f,.01f)&&ab.upper==Upper.B&&ba.upper==Upper.A,"turned joint "+k);
    }
    // A long edge at a slight angle to a short one gives the same answer in either order.
    var brief=new List<Vector2>{new(0,0),new(2,0),new(2,-2),new(0,-2)};
    var lengthy=new List<Vector2>{new(-10,-.05f),new(12,.16f),new(12,4),new(-10,4)};
    Is(Contact.Find(brief,0,0,lengthy,0,1,out var bl)&&Contact.Find(lengthy,0,1,brief,0,0,out var lb)&&Near(bl.Length,lb.Length,.01f),"order of edges");
    Is(low.TrueForAll(q=>lowWas.Contains(q))&&low.Count==4&&side.Count==4,"counts kept");
    for(int i=0;i<4;i++)Is(low[i]==lowWas[i]&&side[i]==sideWas[i],"source points kept");
    Console.WriteLine("PASS contact segment, height difference, corners, gaps, windings and turned joints");
}
{
    void Same(List<Vector2> a,List<Vector2> b,bool want,string what){
        var backA=new List<Vector2>(a);backA.Reverse();var backB=new List<Vector2>(b);backB.Reverse();
        if(Join.InteriorsOverlap(a,b)!=want||Join.InteriorsOverlap(b,a)!=want||
           Join.InteriorsOverlap(backA,b)!=want||Join.InteriorsOverlap(b,backA)!=want||Join.InteriorsOverlap(a,backB)!=want||Join.InteriorsOverlap(backB,a)!=want)
            throw new Exception("Overlap rule: "+what);
    }
    var dice=new System.Random(1);
    for(int k=0;k<2000;k++){
        double turn=dice.NextDouble()*Math.PI*2;
        var way=new Vector2((float)Math.Cos(turn),(float)Math.Sin(turn));var off=new Vector2(-way.y,way.x);
        var o=new Vector2((float)dice.NextDouble()*2000-1000,(float)dice.NextDouble()*2000-1000);
        List<Vector2> Ring(params float[] xy){
            var ring=new List<Vector2>();
            for(int i=0;i<xy.Length;i+=2)ring.Add(o+way*xy[i]+off*xy[i+1]);
            return ring;
        }
        var quay=Ring(0,0,16,0,16,-10,0,-10);
        var start=o+way*(3+(float)dice.NextDouble()*8);
        List<Vector2> Walk(float from)=>WalkPath.Outline(new List<Vector2>{start+off*from,start+off*9},2.4f);
        Same(quay,Walk(0),false,"flush path");
        Same(quay,Walk(-.002f),false,"2 mm bite");
        Same(quay,Walk(-.02f),true,"20 mm bite");
        Same(quay,Walk(.05f),false,"gap");
        Same(quay,Walk(-4),true,"crossing path");
        Same(quay,quay,true,"same contour");
        Same(quay,Ring(4,-3,8,-3,8,-6,4,-6),true,"nested");
        Same(quay,Ring(0,0,4,0,4,-10,0,-10),true,"nested along the edge");
        Same(quay,Ring(16,0,20,0,20,4,16,4),false,"corner to corner");
        Same(quay,Ring(8,0,10,4,6,4),false,"corner on an edge");
        var bayShape=Ring(0,0,20,0,20,20,15,20,15,5,5,5,5,20,0,20);
        Same(bayShape,Ring(5,5,15,5,15,15,5,15),false,"flush in the bay");
        Same(bayShape,Ring(7,8,13,8,13,14,7,14),false,"loose in the bay");
        Same(bayShape,Ring(5,4.5f,15,4.5f,15,15,5,15),true,"bay bottom crossed");
        Same(bayShape,Ring(-2,10,22,10,22,12,-2,12),true,"across both arms");
    }
    Console.WriteLine("PASS overlap rule on 2000 turned joints, bites, nesting, corners and bays in both orders");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Flight: "+what);}
    bool Near(float x,float y,float by=.002f)=>Math.Abs(x-y)<=by;
    var lowDeck=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)};
    List<Vector2> Upper8(float deep)=>new(){new(10,0),new(10+deep,0),new(10+deep,10),new(10,10)};
    var topDeck=Upper8(40);
    string why;
    Flight Make(float rise,Way way=Way.Auto,float width=2,List<Vector2> top=null,List<Flight> others=null,float? seat=null,int edge=3)=>
        Flight.Create(lowDeck,1,1,top??topDeck,edge,1+rise,way,width,out why,others,seat);
    void Sound(Flight f,List<Vector2> ring,List<Vector2> floor,string what){
        float at=0,level=f.low;
        foreach(var p in f.pieces){
            Is(Near(p.near,at)&&p.far>p.near,what+" pieces follow each other");
            Is(p.low-level<=Flight.Riser+.001f&&p.low>=level-.001f,what+" riser");
            Is(!p.pad||p.low==p.high&&Near(p.far-p.near,Flight.Pad),what+" level pad");
            at=p.far;level=p.high;
        }
        Is(Near(at,f.run)&&f.high-level<=Flight.Riser+.001f,what+" ends on the deck");
        Is(Near(f.Height(-.1f),f.low)&&Near(f.Height(f.run+.1f),f.high),what+" end heights");
        if(f.kind==FlightKind.Flat){Is(f.cut==null&&f.pieces.Count==0&&f.run==0,what+" nothing to cut");return;}
        Is(Join.Covers(ring,f.cut)&&Join.Covers(ring,f.Box(0,f.run+Flight.Clear))&&!Join.InteriorsOverlap(floor,f.cut),what+" inside the upper deck only");
        Is(Near((f.cut[1]-f.cut[0]).magnitude,f.width)&&Near((f.cut[2]-f.cut[1]).magnitude,f.run),what+" cut size");
    }
    // Limits belong to the lowDeck band, one millimetre above starts the next.
    foreach(var (rise,kind) in new[]{(0f,FlightKind.Flat),(.149f,FlightKind.Flat),(.15f,FlightKind.Flat),(.151f,FlightKind.SmallSteps),
        (.599f,FlightKind.SmallSteps),(.6f,FlightKind.SmallSteps),(.601f,FlightKind.Stairs),
        (1.799f,FlightKind.Stairs),(1.8f,FlightKind.Stairs),(1.801f,FlightKind.Ramp)}){
        var up=Make(rise);
        Is(up!=null&&up.kind==kind&&(rise==0||up.UpperIsB),$"{rise} {up?.kind} {why}");
        Sound(up,topDeck,lowDeck,"up "+rise);
        // The new deck is the lowDeck one: the cut moves to A and its own edge.
        var lowered=Flight.Create(topDeck,3,1+rise,lowDeck,1,1,Way.Auto,2,out why);
        Is(lowered!=null&&lowered.kind==kind&&!lowered.UpperIsB&&Near(lowered.run,up.run)&&(lowered.foot-up.foot).magnitude<.01f,"swapped "+rise);
        Sound(lowered,topDeck,lowDeck,"swapped "+rise);
        var sunk=Flight.Create(lowDeck,1,1+rise,topDeck,3,1,Way.Auto,2,out why);
        if(kind==FlightKind.Ramp){Is(sunk!=null&&sunk.kind==kind&&sunk.slope==5&&up.slope==8,"ramp gets steeper on a short deck");}
        else Is(sunk!=null&&sunk.kind==kind,"other side above "+rise);
        Sound(sunk,lowDeck,topDeck,"sunk "+rise);
        if(kind!=FlightKind.Flat)Is(sunk.inward.x<-.99f&&up.inward.x>.99f,"runs into the upper deck");
    }
    // Decimal heights whose difference is not exact in floats.
    Is(Flight.Create(lowDeck,1,2,topDeck,3,2.15f,Way.Auto,2,out _).kind==FlightKind.Flat&&Flight.Create(lowDeck,1,7.3f,topDeck,3,7.9f,Way.Auto,2,out _).kind==FlightKind.SmallSteps,"float limits");

    // A refused slope leaves no reason behind once another one fits.
    foreach(float deep in new[]{40f,14f,10f})Is(Make(2,top:Upper8(deep))!=null&&why==null,"reason after success "+deep);
    // The landing is measured from the lower deck's own edge, whatever the gap.
    foreach(float gap in new[]{0f,.04f,.079f})foreach(var (deep,fits) in new[]{(.82f,false),(.85f,false),(.89f,false),(.91f,true)}){
        float x=10-gap;
        var narrow8=new List<Vector2>{new(x-deep,0),new(x,0),new(x,10),new(x-deep,10)};
        var over=Flight.Create(narrow8,1,1,topDeck,3,2,Way.Auto,2,out why);
        Is((over!=null)==fits&&(fits?why==null:why.StartsWith("Перед лестницей")),$"landing {deep} behind a gap of {gap}");
        if(fits)Is(Near(over.landing[0].x,x)&&Near(over.landing[2].x,x-Flight.Clear)&&Near(over.zone[0].x,x-Flight.Clear),"landing starts at the lower edge");
        var swapped=Flight.Create(topDeck,3,2,narrow8,1,1,Way.Auto,2,out _);
        Is((swapped!=null)==fits,"swapped landing "+deep);
    }

    var stairs=Make(1.8f);
    Is(stairs.pieces.Count==9&&Near(stairs.run,2.7f)&&Near(stairs.pieces[0].low,1.18f)&&Near(stairs.foot.x,10)&&Near(stairs.foot.y,5),"ten risers from the edge");
    var ramp=Make(2);
    Is(ramp.slope==8&&ramp.pieces.Count==3&&ramp.pieces[1].pad&&Near(ramp.run,17.2f)&&Near(ramp.Height(4),1.5f),"ramp with a pad");
    Is(Make(2,top:Upper8(14)).slope==5&&Make(2,top:Upper8(10)).kind==FlightKind.Stairs,"steeper ramp, then stairs");
    Is(Make(2,top:Upper8(3))==null&&why.StartsWith("Лестнице нужно"),"no room at all");
    var tall=Make(3,Way.Steps);
    Is(tall.pieces.FindAll(p=>p.pad).Count==1&&tall.pieces[8].pad,"stair pad in the middle");Sound(tall,topDeck,lowDeck,"tall");

    // Manual choices keep their type and explain a refusal.
    Is(Make(.4f,Way.Ramp).kind==FlightKind.Ramp&&Make(.1f,Way.Ramp).kind==FlightKind.Ramp&&Make(0,Way.Ramp).kind==FlightKind.Flat,"manual ramp");
    Is(Make(2.5f,Way.Steps).kind==FlightKind.Stairs&&Make(.4f,Way.Steps).kind==FlightKind.SmallSteps&&Make(.1f,Way.Steps).kind==FlightKind.Flat,"manual steps");
    Is(Make(2,Way.Ramp,top:Upper8(10))==null&&why.StartsWith("Трапу нужно 12.1"),"manual ramp refusal "+why);
    Is(Make(1,width:.9f)==null&&why.StartsWith("Ширина")&&Make(1,width:10.5f)==null&&why.StartsWith("Общая сторона")&&Make(1,width:10)!=null,"width");
    Is(Make(13)==null&&why.StartsWith("Перепад"),"height limit");
    Is(Flight.Create(lowDeck,0,1,topDeck,3,2,Way.Auto,2,out why)==null&&why.StartsWith("Настилы"),"no contact");
    Is(Make(1.8f,top:Upper8(3.61f))!=null&&Make(1.8f,top:Upper8(3.59f))==null,"depth limit");
    var ledge=new List<Vector2>{new(9.5f,0),new(10,0),new(10,10),new(9.5f,10)};
    Is(Flight.Create(ledge,1,1,topDeck,3,2,Way.Auto,2,out why)==null&&why.StartsWith("Перед лестницей"),"lower landing");

    // A notch between the corners of the march: its corners lie on the deck, its middle does not.
    var notched=new List<Vector2>{new(10,0),new(12,0),new(12,4.8f),new(12.4f,4.8f),new(12.4f,0),new(50,0),new(50,10),new(10,10)};
    var middle=Make(1.8f,top:notched,seat:.5f,edge:7);
    Is(Deck.Check(notched)==null&&middle==null&&why.StartsWith("Лестнице"),"notch in the march");
    var beside=Make(1.8f,top:notched,edge:7);
    Is(beside!=null&&beside.foot.y>5.7f,"free place beside the notch");Sound(beside,notched,lowDeck,"beside");

    // Neighbours on one side.
    var one=Make(1.8f);var two=Make(1.8f,others:new List<Flight>{one});
    Is(two!=null&&!Join.InteriorsOverlap(two.cut,one.zone),"second flight moves aside");
    Is(Make(1.8f,others:new List<Flight>{one},seat:.5f)==null&&why.StartsWith("Проход пересекается"),"chosen place is taken");
    Is(Make(1.8f,width:6,others:new List<Flight>{one})==null,"no room for a wide neighbour");
    Is(Make(1.8f,seat:0).foot.y>8.99f&&Make(1.8f,seat:1).foot.y<1.01f,"seat counts along the upper edge");
    // The upper contour's edge is longer and starts elsewhere.
    var shore=new List<Vector2>{new(10,-20),new(40,-20),new(40,30),new(10,30)};
    var off=Make(1.8f,top:shore);
    Is(off.UpperIsB&&Near(off.seat,.5f)&&Near(off.foot.y,5),"own edge of B");
    var backwards=new List<Vector2>(shore);backwards.Reverse();
    int back=0;
    for(int e=0;e<4;e++){
        var other=Flight.Create(lowDeck,1,1,backwards,e,2.8f,Way.Auto,2,out _);
        if(other==null)continue;
        back++;Is(other.inward.x>.99f&&Near(other.foot.y,5),"reversed winding");Sound(other,backwards,lowDeck,"reversed");
    }
    Is(back==1,"one touching edge");

    var dice=new System.Random(1);int laid=0;
    for(int k=0;k<500;k++){
        double turn=dice.NextDouble()*Math.PI*2;
        var way=new Vector2((float)Math.Cos(turn),(float)Math.Sin(turn));var side=new Vector2(-way.y,way.x);
        var o=new Vector2((float)dice.NextDouble()*2000-1000,(float)dice.NextDouble()*2000-1000);
        // Slanted far sides, so that some marches run into them.
        var quay=new List<Vector2>{o,o+way*16,o+way*(10+(float)dice.NextDouble()*6)-side*9,o+way*(float)(dice.NextDouble()*6)-side*9};
        var start=o+way*(3+(float)dice.NextDouble()*8);
        var walk=WalkPath.Outline(new List<Vector2>{start,start+side*9},2.4f);
        float rise=(float)dice.NextDouble()*3;
        var f=Flight.Create(quay,0,1+rise,walk,3,1,Way.Auto,2,out why);
        Is(f!=null||why!=null,"reason");
        if(f==null)continue;
        laid++;Sound(f,quay,walk,"turned "+k);
        var g=Flight.Create(walk,3,1,quay,0,1+rise,Way.Auto,2,out _);
        Is(g!=null&&g.kind==f.kind&&(g.foot-f.foot).magnitude<.02f&&g.slope==f.slope,"same either way "+k);
    }
    Is(laid>400,"turned flights "+laid);
    Console.WriteLine($"PASS flight types at limits, manual modes, notches, neighbours, refusals and {laid} turned joints");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Cut boards: "+what);}
    float Size(IList<Vector2> ring){float sum=0;for(int i=1;i<ring.Count-1;i++){var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];sum+=a.x*b.y-a.y*b.x;}return sum*.5f;}
    List<Vector2[]> Boards(List<Vector2> ring,Style look){
        var list=new List<Vector2[]>();
        Deck.Generate(ring,(a,b,c,d,row)=>list.Add(new[]{a,b,c,d}),at8=>{},look);
        return list;
    }
    // Clipper answers the same question another way.
    double Expected(List<Vector2[]> boards,List<List<Vector2>> holes){
        Clipper2Lib.Path64 Path(IList<Vector2> ring){
            var path=new Clipper2Lib.Path64();
            foreach(var at8 in ring){var d=at8-boards[0][0];path.Add(new Clipper2Lib.Point64((long)Math.Round(d.x*1e4),(long)Math.Round(d.y*1e4)));}
            if(!Clipper2Lib.Clipper.IsPositive(path))path.Reverse();
            return path;
        }
        var cut=new Clipper2Lib.Paths64();foreach(var hole in holes)cut.Add(Path(hole));
        double sum=0;
        foreach(var board in boards)sum+=Clipper2Lib.Clipper.Area(Clipper2Lib.Clipper.Difference(new Clipper2Lib.Paths64{Path(board)},cut,Clipper2Lib.FillRule.NonZero))/1e8;
        return sum;
    }
    float Check8(List<Vector2[]> boards,List<List<Vector2>> holes,string what){
        float sum=0;
        foreach(var board in boards)foreach(var piece in Deck.Rest(board,holes)){
            float size=Size(piece);
            Is(size<0==Size(board)<0,what+" winding");
            for(int i=0;i<piece.Length;i++){
                var a=piece[i];var b=piece[(i+1)%piece.Length];var c=piece[(i+2)%piece.Length];
                Is(((b-a).x*(c-b).y-(b-a).y*(c-b).x)*Math.Sign(size)>-1e-3f,what+" convex");
            }
            var middle=Vector2.zero;foreach(var at8 in piece)middle+=at8;middle/=piece.Length;
            foreach(var hole in holes)Is(!Picking.Contains(hole,middle),what+" piece in the hole");
            sum+=Math.Abs(size);
        }
        double want=Expected(boards,holes);
        Is(Math.Abs(sum-want)<.03,$"{what} area {sum} instead of {want}");
        return sum;
    }
    var look8=new Style{rim=.3f,width=.3f,gap=.02f};
    var pierLow=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)};
    var pierTop=new List<Vector2>{new(10,0),new(24,0),new(24,10),new(10,10)};
    var first8=Flight.Create(pierLow,1,1,pierTop,3,2.8f,Way.Auto,2,out _);
    var second8=Flight.Create(pierLow,1,1,pierTop,3,2.8f,Way.Auto,2,out _,new List<Flight>{first8});
    var topWas=new List<Vector2>(pierTop);
    foreach(bool turnBoards in new[]{false,true}){
        look8.boardTurn=turnBoards;
        var boards=Boards(pierTop,look8);
        float full=0;foreach(var board in boards)full+=Math.Abs(Size(board));
        var both=new List<List<Vector2>>{first8.cut,second8.cut};var single=new List<List<Vector2>>{first8.cut};
        float two=Check8(boards,both,"two flights"),one=Check8(boards,single,"one flight");
        Is(full-one>first8.run*first8.width*.9f&&one-two>second8.run*second8.width*.9f,"cut size");
        // Boards that cross the flight keep an end on either side of it.
        int split=0,halves=0;
        foreach(var board in boards){
            var rest=Deck.Rest(board,single);
            if(rest.Count<2)continue;
            split++;
            bool below=false,above=false;
            foreach(var piece in rest){
                if(Array.TrueForAll(piece,at8=>at8.y<4.01f))below=true;
                if(Array.TrueForAll(piece,at8=>at8.y>5.99f))above=true;
            }
            if(below&&above)halves++;
        }
        Is(!turnBoards||split>5&&halves==split,"ends on both sides");
        // Removing a flight gives back its boards, removing the last one gives back every original board.
        Is(Math.Abs(Check8(boards,single,"after removal")-one)<1e-4f,"removal of one");
        foreach(var none in new[]{null,new List<List<Vector2>>()})foreach(var board in boards){
            var rest=Deck.Rest(board,none);
            Is(rest.Count==1&&ReferenceEquals(rest[0],board),"no holes, same board");
        }
        int whole=0;
        foreach(var board in boards)if(Array.TrueForAll(board,at8=>at8.x>13.5f)||Array.TrueForAll(board,at8=>at8.y<3.9f)){var rest=Deck.Rest(board,both);Is(rest.Count==1&&ReferenceEquals(rest[0],board),"far board untouched");whole++;}
        Is(whole>0,"far boards");
    }
    for(int i=0;i<4;i++)Is(pierTop[i]==topWas[i],"contour kept");
    // Boards lie along the first side of the contour, the flight comes in at an angle to them.
    var dice=new System.Random(3);int odd=0;
    for(int k=0;k<300;k++){
        double turn=dice.NextDouble()*Math.PI*2;
        var way=new Vector2((float)Math.Cos(turn),(float)Math.Sin(turn));var side=new Vector2(-way.y,way.x);
        var o=new Vector2((float)dice.NextDouble()*2000-1000,(float)dice.NextDouble()*2000-1000);
        var deck8=new List<Vector2>{o,o+way*16+side*(float)(dice.NextDouble()*5-2.5),o+way*15-side*12,o-side*11};
        look8.boardTurn=k%2==0;
        var boards=Boards(deck8,look8);
        // A rectangle at any angle, both windings, sometimes sticking out of the deck.
        double lean=dice.NextDouble()*Math.PI;
        var u8=new Vector2((float)Math.Cos(lean),(float)Math.Sin(lean));var v8=new Vector2(-u8.y,u8.x);
        var m=o+way*(3+(float)dice.NextDouble()*9)-side*(2+(float)dice.NextDouble()*7);
        var hole=new List<Vector2>{m-u8-v8*2,m+u8-v8*2,m+u8+v8*2,m-u8+v8*2};
        if(k%3==0)hole.Reverse();
        Check8(boards,new List<List<Vector2>>{hole},"turned "+k);
        foreach(var board in boards)foreach(var piece in Deck.Rest(board,new List<List<Vector2>>{hole}))if(piece.Length!=4)odd++;
    }
    Is(odd>100,"triangles and polygons "+odd);
    Console.WriteLine($"PASS boards around flights: areas, both board directions, two flights, removal, {odd} slanted leftovers");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Passage: "+what);}
    bool Near(float x,float y)=>Math.Abs(x-y)<=.01f;
    string Text(List<Vector2>[] cuts)=>string.Join("|",Array.ConvertAll(cuts,edge=>edge==null?"":string.Join(";",edge.ConvertAll(v9=>$"{v9.x:F2}-{v9.y:F2}"))));
    var low9=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)};
    var top9=new List<Vector2>{new(10,0),new(30,0),new(30,10),new(10,10)};
    var rings9=new List<List<Vector2>>{low9,top9};
    Flight Stair(float? seat=null,List<Flight> others=null)=>Flight.Create(low9,1,1,top9,3,2.8f,Way.Auto,2,out _,others,seat);
    var one9=Stair(.5f);var two9=Stair(.2f,new List<Flight>{one9});
    Link Tie(Flight f)=>new Link{partA=0,partB=1,flight=f};
    var single9=new List<Link>{Tie(one9)};var pair9=new List<Link>{Tie(one9),Tie(two9)};

    // Rails: the flight opens its own width on both decks, everything else on that side is closed.
    Is(Text(Passage.Cuts(rings9,0,low9,single9))=="|3.95-6.05||","lower opening "+Text(Passage.Cuts(rings9,0,low9,single9)));
    Is(Text(Passage.Cuts(rings9,1,top9,single9))=="|||3.95-6.05","upper opening");
    Is(Text(Passage.Cuts(rings9,1,top9,pair9))=="|||0.95-3.05;3.95-6.05"&&Text(Passage.Cuts(rings9,0,low9,pair9))=="|3.95-6.05;6.95-9.05||","two openings");
    foreach(var none in new[]{null,new List<Link>()})for(int part=0;part<2;part++)
        Is(Text(Passage.Cuts(rings9,part,rings9[part],none))==Text(Join.Cuts(rings9[part],rings9[part],new List<List<Vector2>>{rings9[1-part]})),"no flights, old openings");
    var level=Flight.Create(low9,1,1,top9,3,1.1f,Way.Auto,2,out _);
    Is(Text(Passage.Cuts(rings9,0,low9,new List<Link>{Tie(level)}))=="|0.00-10.00||","level joint is open");
    // A third contour on the same side keeps its own open joint.
    var third=new List<Vector2>{new(10,-6),new(10,-12),new(4,-12),new(4,-6)};
    var tallLow=new List<Vector2>{new(0,-6),new(10,-6),new(10,10),new(0,10)};
    var three=new List<List<Vector2>>{tallLow,top9,third};
    var tallFlight=Flight.Create(tallLow,1,1,top9,3,2.8f,Way.Auto,2,out _);
    var tallCuts=Passage.Cuts(three,0,tallLow,new List<Link>{Tie(tallFlight)});
    Is(tallCuts[1].Count==1&&Near(tallCuts[1][0].x,10-FlightShape.Post*.5f)&&tallCuts[0].Count==1&&Near(tallCuts[0][0].y-tallCuts[0][0].x,6),"other neighbours "+Text(tallCuts));
    // Entrances set by the player stay where they are, on the shared side and elsewhere.
    var railed=new Style{rail=true,rim=0,entryWidth=1.5f,openEntry=true,entries=new List<Opening>{new Opening{edge=1,t=.15f},new Opening{edge=3,t=.5f}}};
    var railSpans=RailPath.Intervals(railed,1,10,Passage.Cuts(rings9,0,low9,single9)[1]);
    bool Free(float at9)=>!railSpans.Exists(v9=>v9.x<at9&&v9.y>at9);
    Is(Free(railed.Center(10,.15f))&&Free(5)&&!Free(3.5f)&&!Free(8)&&railed.entries.Count==2,"entrance beside the flight");
    var fence=RailPath.Runs(low9,railed,Passage.Cuts(rings9,0,low9,single9));
    foreach(var run in fence)for(int i=1;i<run.Count;i++){
        var middle=(run[i]+run[i-1])*.5f;
        Is(!(Near(middle.x,10)&&middle.y>4&&middle.y<6),"network fence across the flight");
    }

    // Furniture: nothing inside a zone on either deck, the rest keeps its places.
    var seated9=new Style{rail=false,rim=0,seating=7,seatSpacing=2.2f,openEntry=false,entries=new List<Opening>()};
    var slim=new List<Vector2>{new(10,3),new(30,3),new(30,7.6f),new(10,7.6f)};
    var slimFlight=Flight.Create(low9,1,1,slim,3,2.8f,Way.Auto,3,out _);
    List<Vector2> Seats9(List<Vector2> ring,List<List<Vector2>> keep){
        var found=new List<Vector2>();
        Furnish.Layout(ring,seated9,(c,u,w,d,b,h)=>{if(Math.Abs(b-.43f)<.001f&&Math.Abs(h-.075f)<.001f)found.Add(c);},keep:keep);
        return found;
    }
    var allSeats=Seats9(slim,null);var slimZone=new List<List<Vector2>>{slimFlight.zone};
    var keptSeats=Seats9(slim,Passage.Zones(new List<Link>{Tie(slimFlight)},1));
    Is(allSeats.Exists(v9=>Picking.Contains(slimFlight.zone,v9))&&keptSeats.Count>0&&keptSeats.Count<allSeats.Count,"seats near the flight");
    Is(!keptSeats.Exists(v9=>Picking.Contains(slimFlight.zone,v9)),"seat in the zone");
    Is(Seats9(slim,new List<List<Vector2>>()).Count==allSeats.Count,"seats return");
    Is(Passage.Zones(pair9).Count==2&&Passage.Zones(pair9,0).Count==2&&Passage.Zones(pair9,2).Count==0,"zones for both decks");

    // Supports: only those of the upper deck, whole bays, back again after removal.
    var framed=new Style{rim=.3f,spacing=2,diameter=.3f,posts=true,braces=true};
    (List<Vector2> piles,List<(Vector2,Vector2)> bays,int beams) Frame(List<Vector2> ring,List<List<Vector2>> holes){
        var piles=new List<Vector2>();var bays=new List<(Vector2,Vector2)>();int beams=0;
        Deck.Generate(ring,(a,b,c,d,row)=>{},v9=>{if(Passage.Stands(v9,framed.diameter*.5f,holes))piles.Add(v9);},framed,(a,b)=>{
            if(!Passage.Spans(a,b,framed,holes))return;
            bays.Add((a,b));TimberFrame.Span(a,b,5,framed,_=>0,(x,y,h0,h1,w,d)=>beams++);
        });
        return (piles,bays,beams);
    }
    var holes9=Passage.Holes(pair9,1);
    Is(holes9.Count==2&&Passage.Holes(pair9,0).Count==0,"holes belong to the upper deck");
    var before=Frame(top9,null);var with=Frame(top9,holes9);var after=Frame(top9,Passage.Holes(new List<Link>(),1));
    Is(with.piles.Count<before.piles.Count&&with.bays.Count<before.bays.Count&&with.piles.Count>0,"supports in the flight");
    Is(after.piles.Count==before.piles.Count&&after.bays.Count==before.bays.Count&&after.beams==before.beams,"supports return");
    foreach(var (a,b) in with.bays)Is(with.piles.Contains(a)&&with.piles.Contains(b),"hanging bay");
    foreach(var bay9 in before.bays){
        bool hit=false;
        for(int i=0;i<=200;i++)foreach(var hole in holes9)hit|=Picking.Contains(hole,Vector2.Lerp(bay9.Item1,bay9.Item2,i/200f));
        if(hit)Is(!with.bays.Contains(bay9),"beam through the flight");
    }
    foreach(var bay9 in before.bays)if(bay9.Item1.x>14&&bay9.Item2.x>14)Is(with.bays.Contains(bay9),"outer bay kept");
    var square=new List<List<Vector2>>{new(){new(0,0),new(2,0),new(2,3),new(0,3)}};
    float half9=TimberFrame.Width(framed)*.5f;
    Is(!Passage.Spans(new(-2,1),new(4,1),framed,square),"both ends outside");
    Is(Passage.Spans(new(-2,-half9),new(4,-half9),framed,square)&&!Passage.Spans(new(-2,-half9+.01f),new(4,-half9+.01f),framed,square),"beam touching");
    Is(Passage.Stands(new(-.15f,1),.15f,square)&&!Passage.Stands(new(-.13f,1),.15f,square)&&!Passage.Stands(new(1,1),.15f,square),"pile touching");
    Is(!Passage.Spans(new(-.1f,-3),new(-.1f,1),framed,square)&&Passage.Spans(new(-2,-3),new(-2,6),framed,square),"bay with a lost pile");

    // The strip between decks that stand apart, at the lower height.
    Is(one9.sill==null&&level.sill==null,"no strip without a gap");
    foreach(float gap in new[]{.004f,.03f,.079f})foreach(float rise in new[]{.1f,1.8f,-1.8f}){
        var far=top9.ConvertAll(v9=>v9+new Vector2(gap,0));
        var joint=Flight.Create(low9,1,2,far,3,2+rise,Way.Auto,2,out _);
        if(gap<Join.Depth){Is(joint.sill==null,"noise is not a gap");continue;}
        float wide9=rise==.1f?10:2;
        Is(joint.sill!=null&&Near((joint.sill[1]-joint.sill[0]).magnitude,wide9)&&joint.sill.TrueForAll(v9=>v9.x>=10-.001f&&v9.x<=10+gap+.001f),"strip outline");
        Is(Math.Abs((joint.sill[2]-joint.sill[1]).magnitude-gap)<.001f&&!Join.InteriorsOverlap(low9,joint.sill)&&!Join.InteriorsOverlap(far,joint.sill),"strip between the decks");
        Is(Near(joint.low,Math.Min(2,2+rise)),"strip height");
    }
    Console.WriteLine("PASS passages: rails, entrances, furniture, supports, gap strip and removal");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Walkway: "+what);}
    float Size(List<Vector2> ring){float sum=0;for(int i=1;i<ring.Count-1;i++){var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];sum+=a.x*b.y-a.y*b.x;}return sum*.5f;}
    var ground0=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)};
    // lean moves the far end of the upper deck's edge away, so the gap changes along the joint.
    List<Vector2> Over(float gap,float lean=0,float deep=60)=>new(){new(10+gap,0),new(10+deep,0),new(10+deep,10),new(10+gap+lean,10)};
    void Walk(Walkway w,Flight f,string what){
        Is(w!=null,what+" missing");
        var list=w.sections;
        Is(list[0].mark==SectionMark.Start&&list[list.Count-1].mark==SectionMark.End,what+" ends");
        bool up=w.fromA==f.UpperIsB;
        float first=up?f.low:f.high,last=up?f.high:f.low;
        Is(Math.Abs(list[0].leftHeight-first)<1e-4f&&Math.Abs(list[0].rightHeight-first)<1e-4f&&Math.Abs(list[list.Count-1].Height-last)<1e-4f,what+" end heights");
        for(int i=1;i<list.Count;i++){
            var p=list[i-1];var q0=list[i];
            foreach(var (a,b,ha,hb) in new[]{(p.left,q0.left,p.leftHeight,q0.leftHeight),(p.right,q0.right,p.rightHeight,q0.rightHeight)}){
                float flat=(b-a).magnitude;
                Is(flat>=Join.Depth-.0005f,$"{what} zero segment {i} {flat}");
                float slope=Math.Abs(hb-ha)/flat;
                Is(slope<=Flight.Riser/Flight.Tread+.01f,$"{what} steep {slope}");
                Is(up?hb>=ha-1e-4f:hb<=ha+1e-4f,what+" goes one way");
            }
            // Left stays on the left hand.
            var go=q0.Middle-p.Middle;var hand=q0.left-q0.right;
            Is(go.x*hand.y-go.y*hand.x>0,what+" sides");
        }
        // The line stays within half a riser of the real surface.
        float half=f.kind==FlightKind.Ramp?0:f.kind==FlightKind.Stairs?Flight.Riser*.5f:Flight.SmallRiser*.5f;
        for(int i=1;i<list.Count;i++)for(int k=0;k<=20;k++){
            var at0=Vector2.Lerp(list[i-1].Middle,list[i].Middle,k/20f);
            float line=Mathf.Lerp(list[i-1].Height,list[i].Height,k/20f),depth=Vector2.Dot(at0-f.foot,f.inward);
            float real=Math.Min(Math.Abs(line-f.Height(depth-.001f)),Math.Abs(line-f.Height(depth+.001f)));
            Is(real<=half+.002f,$"{what} leaves the surface by {real} at {depth}");
        }
    }
    void Both(Flight f,List<Vector2> a,List<Vector2> b,string what){
        var there=Walkway.Create(f,a,b,out var why0);
        Is(why0==null,what+" "+why0);
        Walk(there,f,what);
        var back=there.Back();Walk(back,f,what+" back");
        Is(back.fromA!=there.fromA&&back.sections.Count==there.sections.Count,what+" back order");
        var again=back.Back();
        for(int i=0;i<there.sections.Count;i++)Is(again.sections[i].Equals(there.sections[i]),what+" there and back");
        // Starts on one deck and ends on the other.
        Is(Picking.Contains(there.fromA?a:b,there.sections[0].Middle)&&Picking.Contains(there.fromA?b:a,there.sections[there.sections.Count-1].Middle),what+" decks");
        // Clear of every rail on both decks.
        var rails0=new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomFence};
        var strip0=there.Outline();
        var joined0=new List<Link>{new Link{partA=0,partB=1,flight=f}};
        var pair0=new List<List<Vector2>>{a,b};
        for(int part=0;part<2;part++)
            Furnish.Layout(pair0[part],rails0,(c,u,w,d,l,h)=>{},railBox:(c,u,w,d,l,h)=>{
                var s=u*(w*.5f);var t0=new Vector2(-u.y,u.x)*(d*.5f);
                Is(!Join.InteriorsOverlap(strip0,new List<Vector2>{c-s-t0,c+s-t0,c+s+t0,c-s+t0}),what+" rail in the way");
            },shared:Passage.Cuts(pair0,part,pair0[part],joined0));
        if(f.cut!=null)foreach(var s in there.sections)foreach(var end in new[]{s.left,s.right})
            Is(Math.Abs(Vector2.Dot(end-f.foot,f.along))<=f.width*.5f-Walkway.Side+.001f,what+" inside the opening");
    }
    int walks=0;
    foreach(float rise in new[]{0f,.0005f,.02f,.15f,.151f,.3f,.6f,.601f,1.8f,1.801f,2.16f,2.17f,2.34f,3f,4.4f,6f})
    foreach(int sign in new[]{1,-1})foreach(var kind in new[]{Way.Auto,Way.Steps,Way.Ramp})
    foreach(var (gap,lean) in new[]{(0f,0f),(.004f,0f),(.03f,0f),(.079f,0f),(.01f,.06f),(0f,.07f),(.07f,-.07f)}){
        var over=Over(gap,lean);
        // The upper deck is either the second or the first contour.
        var f=sign>0?Flight.Create(ground0,1,2,over,3,2+rise,kind,2,out var no):Flight.Create(over,3,2+rise,ground0,1,2,kind,2,out no);
        Is(f!=null,$"{rise} {kind} {no}");
        Both(f,sign>0?ground0:over,sign>0?over:ground0,$"rise {rise} {kind} gap {gap}/{lean} sign {sign}");
        walks++;
    }
    // The gap has its own two sections, and the lower one follows the leaning edge.
    var apart0=Over(.02f,.05f);
    var leaning=Flight.Create(ground0,1,1,apart0,3,2.8f,Way.Auto,2,out _);
    var lines=Walkway.Create(leaning,ground0,apart0,out _).sections;
    var edge0=lines.Find(s=>s.mark==SectionMark.LowerEdge);var foot0=lines.Find(s=>s.mark==SectionMark.UpperEdge);
    Is(Math.Abs(edge0.left.x-10)<.001f&&Math.Abs(edge0.right.x-10)<.001f&&foot0.left.x-10>.02f&&Math.Abs((foot0.left.x-foot0.right.x))>.005f,"gap sections");
    Is(lines.Find(s=>s.mark==SectionMark.SlopeStart).Height==leaning.low,"climb starts on the lower deck");
    // A low step on a level joint is smoothed over, the whole contact is used.
    var kerb=Flight.Create(ground0,1,1,Over(0),3,1.15f,Way.Auto,2,out _);
    var wide0=Walkway.Create(kerb,ground0,Over(0),out _).sections;
    Is(kerb.kind==FlightKind.Flat&&wide0.Count==5&&Math.Abs((wide0[0].left-wide0[0].right).magnitude-(10-Walkway.Side*2))<.01f,"level joint width");
    // Pads: level inside, never right under the deck.
    foreach(float rise in new[]{2.3f,2.34f,4.4f}){
        var f=Flight.Create(ground0,1,1,Over(0),3,1+rise,Way.Steps,2,out _);
        Is(f.pieces.Exists(p=>p.pad)&&!f.pieces[f.pieces.Count-1].pad,"pad below the deck");
        var s=Walkway.Create(f,ground0,Over(0),out _).sections;int level0=0;
        for(int i=1;i<s.Count;i++)if(s[i-1].mark==SectionMark.SlopeEnd&&s[i].mark==SectionMark.SlopeStart){
            level0++;Is(s[i].Height==s[i-1].Height&&Math.Abs((s[i].Middle-s[i-1].Middle).magnitude-(Flight.Pad-Flight.Tread))<.001f,"level pad");
        }
        Is(level0==f.pieces.FindAll(p=>p.pad).Count,"every pad");
    }
    // No room for people: a reason instead of a strip.
    var sliver0=new List<Vector2>{new(9.4f,0),new(10,0),new(10,10),new(9.4f,10)};
    var tight=Flight.Create(sliver0,1,1,Over(0),3,1.1f,Way.Auto,2,out _);
    Is(tight!=null&&Walkway.Create(tight,sliver0,Over(0),out var tightWhy)==null&&tightWhy.StartsWith("По обе стороны"),"shallow deck");
    // Sharp corners at both ends of a level joint: the strip falls back to the chosen width.
    var sharp=new List<Vector2>{new(10,0),new(14,5),new(10,10)};
    var narrowed=Flight.Create(ground0,1,1,sharp,2,1,Way.Auto,2,out _);
    var middle0=Walkway.Create(narrowed,ground0,sharp,out _);
    Is(middle0!=null&&(middle0.sections[0].left-middle0.sections[0].right).magnitude<2,"sharp corners");

    var dice=new System.Random(5);int turned0=0;
    for(int k=0;k<300;k++){
        double turn=dice.NextDouble()*Math.PI*2;
        var way=new Vector2((float)Math.Cos(turn),(float)Math.Sin(turn));var side=new Vector2(-way.y,way.x);
        var o=new Vector2((float)dice.NextDouble()*2000-1000,(float)dice.NextDouble()*2000-1000);
        var quay=new List<Vector2>{o,o+way*16,o+way*16-side*14,o-side*14};
        if(k%2==0)quay.Reverse();
        int edge=k%2==0?2:0;
        var start=o+way*(4+(float)dice.NextDouble()*8)+side*(float)(dice.NextDouble()*.07);
        var walk=WalkPath.Outline(new List<Vector2>{start,start+side*9},2.4f);
        var f=Flight.Create(quay,edge,1+(float)dice.NextDouble()*2.5f,walk,3,1,Way.Auto,2,out _);
        if(f==null)continue;
        turned0++;Both(f,quay,walk,"turned "+k);
        Is(Math.Abs(Size(Walkway.Create(f,quay,walk,out _).Outline()))>1,"outline");
    }
    Is(turned0>250,"turned walkways "+turned0);
    Console.WriteLine($"PASS walkways both ways: {walks} rises and gaps, pads, level joints, rails, {turned0} turned joints");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Flight shape: "+what);}
    Vector2 Flat2(Vector3 v0)=>new(v0.x,v0.z);
    List<Vector2> Plan2(Block b)=>new(Array.ConvertAll(b.top,Flat2));
    float Size(List<Vector2> ring){float sum=0;for(int i=1;i<ring.Count-1;i++){var a=ring[i]-ring[0];var b=ring[i+1]-ring[0];sum+=a.x*b.y-a.y*b.x;}return sum*.5f;}
    // Height of a block's top over a point: its top is one plane.
    float Top(Block b,Vector2 at){
        var o=b.top[0];var u=b.top[1]-o;var v0=b.top[b.top.Length-1]-o;var d=at-Flat2(o);
        float det=u.x*v0.z-u.z*v0.x,x=(d.x*v0.z-d.y*v0.x)/det,y=(u.x*d.y-u.z*d.x)/det;
        return o.y+u.y*x+v0.y*y;
    }
    var allRails=new Style{rail=true,rim=.3f,posts=true,railParts=true,railBar=true,railBaluster=true,railV=true,railCross=true,railStep=.25f};
    allRails.Ensure(4);
    int shapes=0,most=0;
    void Check(Flight f,List<Vector2> a,List<Vector2> b,Style look,string what){
        var ring=f.UpperIsB?b:a;var floor=f.UpperIsB?a:b;
        var parts=new List<Block>();var again=new List<Block>();
        Func<List<Vector2>,bool> guard=area=>Join.Covers(ring,area);
        FlightShape.Build(f,look,parts.Add,guard);FlightShape.Build(f,look,again.Add,guard);
        Is(parts.Count==again.Count,what+" repeatable");
        for(int i=0;i<parts.Count;i++)for(int k=0;k<parts[i].top.Length;k++)Is(parts[i].top[k]==again[i].top[k],what+" same twice");
        shapes++;most=Math.Max(most,parts.Count);
        var walk=Walkway.Create(f,a,b,out _);
        var strip=walk.Outline();
        foreach(var part in parts){
            var plan=Plan2(part);
            Is(plan.Count>=3&&part.depth>0,what+" empty block");
            Is(Size(plan)<0,what+" faces down");
            for(int i=0;i<plan.Count;i++)Is((plan[(i+1)%plan.Count]-plan[i]).magnitude>.0015f,what+" zero side");
            foreach(var corner in part.top)Is(corner.y>f.low-1.5f&&corner.y<f.high+look.railHeight+.3f,what+" height");
            if(part.kind==Timber.Rail){
                // Real cross sections of posts and rails: within the side reserve of the walkway, or on the deck beside the cut.
                foreach(var q in plan){
                    float side=Math.Abs(Vector2.Dot(q-f.foot,f.along)),depth=Vector2.Dot(q-f.foot,f.inward);
                    Is(side>=f.width*.5f-Walkway.Side+.01f&&side<=f.width*.5f+Walkway.Side,what+" rail reach "+side);
                    Is(depth>-.003f&&depth<f.run+.003f,what+" rail length");
                }
                Is(!Join.InteriorsOverlap(strip,plan),what+" rail in the walkway");
                continue;
            }
            // Nothing sticks out of the walking surface.
            for(int i=0;i<=8;i++)for(int k=0;k<=8;k++){
                var at=(plan[0]*(8-i)+plan[1]*i)/8*(8-k)/8+(plan[plan.Count-1]*(8-i)+plan[2]*i)/8*k/8;
                if(plan.Count!=4||!Picking.Contains(strip,at))continue;
                float depth=Vector2.Dot(at-f.foot,f.inward);
                if(f.kind==FlightKind.Flat||depth<-.002f)Is(Top(part,at)<=f.low+.002f,what+" over the strip");
                else Is(Top(part,at)<=Math.Max(f.Height(depth-.002f),f.Height(depth+.002f))+.002f,$"{what} {part.kind} above the steps at {depth}");
            }
            if(depthsOnly(plan,f))Is(Join.Covers(ring,plan),what+" outside the upper deck");
        }
        // Boards carry the whole strip: a point is on a board or in a gap between two.
        if(f.cut!=null){
            var boards=parts.FindAll(p=>p.kind==Timber.Board&&p.top.Length==4);
            for(float depth=.013f;depth<f.run;depth+=.047f)foreach(float side in new[]{-.4f,0f,.4f}){
                var at=f.At(side*f.width,depth);
                bool held=boards.Exists(p=>Picking.Contains(Plan2(p),at)&&Math.Abs(Top(p,at)-f.Height(depth))<.004f);
                bool gapped=boards.Exists(p=>Picking.Contains(Plan2(p),f.At(side*f.width,depth-look.gap-.005f)))&&boards.Exists(p=>Picking.Contains(Plan2(p),f.At(side*f.width,depth+look.gap+.005f)));
                Is(held||f.pieces.Exists(p=>(p.pad||f.kind==FlightKind.Ramp)&&depth>p.near&&depth<p.far)&&gapped,$"{what} hole in the steps at {depth}");
            }
        }
        // The strip over the gap.
        var lids=parts.FindAll(p=>Array.TrueForAll(p.top,v0=>Math.Abs(v0.y-f.low)<1e-5f&&Vector2.Dot(Flat2(v0)-f.foot,f.inward)<.001f));
        if(f.sill==null)Is(lids.Count==0,what+" strip without a gap");
        else{
            Is(lids.Count==1,what+" strip over the gap");
            Is(Math.Abs(Math.Abs(Size(Plan2(lids[0])))-Math.Abs(Size(f.sill)))<.03f&&!Join.InteriorsOverlap(a,Plan2(lids[0]))&&!Join.InteriorsOverlap(b,Plan2(lids[0])),what+" strip fills the gap");
        }
    }
    static bool depthsOnly(List<Vector2> plan,Flight f)=>plan.TrueForAll(v0=>Vector2.Dot(v0-f.foot,f.inward)>-.0005f);
    var base0=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)};
    List<Vector2> Above(float gap,float lean)=>new(){new(10+gap,0),new(70,0),new(70,10),new(10+gap+lean,10)};
    var plainRails=allRails.Copy();plainRails.railBar=plainRails.railBaluster=plainRails.railV=plainRails.railCross=false;
    var bare=allRails.Copy();bare.rail=false;
    foreach(float rise in new[]{0f,.1f,.151f,.6f,.61f,1.8f,2.34f,3f,5f})foreach(int sign in new[]{1,-1})foreach(var way in new[]{Way.Steps,Way.Ramp})
    foreach(var (gap,lean) in new[]{(0f,0f),(.004f,0f),(.079f,0f),(0f,.07f),(.07f,-.07f)})foreach(float wideB in new[]{1f,2f,4f}){
        var up=Above(gap,lean);
        var f=sign>0?Flight.Create(base0,1,2,up,3,2+rise,way,wideB,out var no):Flight.Create(up,3,2+rise,base0,1,2,way,wideB,out no);
        Is(f!=null,$"{rise} {way} {no}");
        Check(f,sign>0?base0:up,sign>0?up:base0,wideB==1?allRails:wideB==2?plainRails:bare,$"rise {rise} {way} gap {gap}/{lean} width {wideB} sign {sign}");
    }
    // Rails follow the style switch, and the deck guard needs room beside the cut.
    var deck0=Above(0,0);
    var mid0=Flight.Create(base0,1,1,deck0,3,2.8f,Way.Auto,2,out _);
    int Rails0(Style look,bool room){int n=0;FlightShape.Build(mid0,look,p=>{if(p.kind==Timber.Rail)n++;},_=>room);return n;}
    Is(Rails0(bare,true)==0&&Rails0(plainRails,false)>0&&Rails0(plainRails,true)>Rails0(plainRails,false)&&Rails0(allRails,true)>Rails0(plainRails,true),"optional rails");

    // Supports of a long ramp: beside the cut on a wideB deck, under the ramp where there is no room.
    foreach(var (deep0,wide0,name) in new[]{(10f,2f,"wide"),(3f,2.6f,"narrow"),(2f,2f,"full width")}){
        var bridge=new List<Vector2>{new(10,5-deep0/2),new(50,5-deep0/2),new(50,5+deep0/2),new(10,5+deep0/2)};
        var f=Flight.Create(base0,1,1,bridge,3,4,Way.Ramp,wide0,out var no);
        Is(f!=null,name+" "+no);
        var look=new Style{rim=.3f,spacing=4,diameter=.3f,posts=true};look.Ensure(4);
        var holes=new List<List<Vector2>>{f.cut};var keptB=new List<Vector2>();
        Deck.Generate(bridge,(a,b,c,d,row)=>{},q0=>{if(Passage.Stands(q0,.15f,holes))keptB.Add(q0);},look);
        int had=keptB.Count;var fresh=new List<(Vector2 at,float top)>();var beamsB=new List<Block>();
        FlightShape.Support(f,look,bridge,holes,keptB,(q0,top)=>fresh.Add((q0,top)),beamsB.Add);
        Is(fresh.Count>0&&keptB.Count==had+fresh.Count,name+" new piles");
        foreach(var (at,top) in fresh){
            float depth=Vector2.Dot(at-f.foot,f.inward),side=Math.Abs(Vector2.Dot(at-f.foot,f.along));
            Is(Picking.Contains(bridge,at),name+" pile on the deck");
            if(side>f.width*.5f)Is(Passage.Stands(at,.15f,holes)&&top<f.high,name+" pile beside");
            else foreach(float d in new[]{-.15f,0,.15f})Is(top<f.Height(Mathf.Clamp(depth+d,.001f,f.run))-.08f,$"{name} pile through the ramp at {depth}");
        }
        for(int i=0;i<keptB.Count;i++)for(int k=0;k<i;k++)Is((keptB[i]-keptB[k]).magnitude>.3f,name+" piles in one place");
        // No stretch of the ramp is left without a pile near it.
        for(float d=0;d<=f.run;d+=.5f)Is(keptB.Exists(q0=>(q0-f.At(0,d)).magnitude<look.spacing*.5f+f.width*.5f+1.5f),$"{name} unsupported at {d}");
        foreach(var beam in beamsB){
            Is(Join.Covers(bridge,Plan2(beam))&&Size(Plan2(beam))<0&&!Join.InteriorsOverlap(f.cut,Plan2(beam)),name+" beam place");
            Is(Array.TrueForAll(beam.top,v0=>v0.y<f.high-look.thickness+.02f),name+" beam under the boards");
        }
        Is((beamsB.Count==3)==(name=="wide"),name+" frame "+beamsB.Count);
        look.posts=false;int none=0;
        FlightShape.Support(f,look,bridge,holes,new List<Vector2>(),(q0,top)=>none++,_=>none++);
        Is(none==0,"no piles when they are off");
    }
    // Two flights side by side: no beam or guard in the other's opening, no doubled piles.
    var first0=Flight.Create(base0,1,1,deck0,3,2.8f,Way.Auto,2,out _,null,.5f);
    var next0=Flight.Create(base0,1,1,deck0,3,2.8f,Way.Auto,2,out var why2,new List<Flight>{first0},.295f);
    Is(next0!=null,"neighbour "+why2);
    var links0=new List<Link>{new Link{partA=0,partB=1,flight=first0},new Link{partA=0,partB=1,flight=next0}};
    var cuts0=Passage.Holes(links0,1);var piles0=new List<Vector2>();
    foreach(var link in links0){
        FlightShape.Support(link.flight,plainRails,deck0,cuts0,piles0,(q0,top)=>{},beam=>{foreach(var cut in cuts0)Is(!Join.InteriorsOverlap(cut,Plan2(beam)),"beam in the neighbour");});
        FlightShape.Build(link.flight,plainRails,p=>{
            if(p.kind==Timber.Rail)Is(!Join.InteriorsOverlap((link.flight==first0?next0:first0).cut,Plan2(p)),"rail in the neighbour");
        },area=>Join.Covers(deck0,area)&&!Passage.Meets(area.ToArray(),Passage.Others(links0,link.flight)));
    }
    for(int i=0;i<piles0.Count;i++)for(int k=0;k<i;k++)Is((piles0[i]-piles0[k]).magnitude>plainRails.diameter,"doubled piles");

    var dice=new System.Random(8);int turned0=0;
    for(int k=0;k<150;k++){
        double turn=dice.NextDouble()*Math.PI*2;
        var way=new Vector2((float)Math.Cos(turn),(float)Math.Sin(turn));var side=new Vector2(-way.y,way.x);
        var o=new Vector2((float)dice.NextDouble()*2000-1000,(float)dice.NextDouble()*2000-1000);
        var quay=new List<Vector2>{o,o+way*16,o+way*16-side*18,o-side*18};
        if(k%2==0)quay.Reverse();
        var start=o+way*(4+(float)dice.NextDouble()*8)+side*(float)(dice.NextDouble()*.07);
        var path0=WalkPath.Outline(new List<Vector2>{start,start+side*9},2.4f);
        var f=Flight.Create(quay,k%2==0?2:0,1+(float)dice.NextDouble()*2.5f,path0,3,1,Way.Auto,2,out _);
        if(f==null)continue;
        turned0++;Check(f,quay,path0,k%3==0?allRails:plainRails,"turned "+k);
    }
    Is(turned0>120,"turned "+turned0);
    Console.WriteLine($"PASS flight shapes: {shapes} flights up to {most} blocks, walkway clear, gap strip, rails, ramp supports, neighbours");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Rail joints: "+what);}
    Vector2 Flat3(Vector3 v0)=>new(v0.x,v0.z);
    float Lift(Block b,Vector2 at){
        var o=b.top[0];var u=b.top[1]-o;var v0=b.top[3]-o;var d=at-Flat3(o);
        float det=u.x*v0.z-u.z*v0.x;
        return o.y+u.y*(d.x*v0.z-d.y*v0.x)/det+v0.y*(u.x*d.y-u.z*d.x)/det;
    }
    // Two timbers share a volume: they overlap in plan, and somewhere over that overlap also in height.
    bool Clash(Block a,Block b){
        var plan=new List<Vector2>(Array.ConvertAll(b.top,Flat3));
        var both=Deck.Common(Array.ConvertAll(a.top,Flat3),plan);
        return both!=null&&Array.Exists(both,at=>Math.Min(Lift(a,at),Lift(b,at))-Math.Max(Lift(a,at)-a.depth,Lift(b,at)-b.depth)>.002f);
    }
    var full=new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railParts=true,railBar=true,railBaluster=true,railV=true,railCross=true,railStep=.25f};
    var simple=new Style{rail=true,rim=0,openEntry=false,entries=new List<Opening>(),railFence=RailPath.CustomFence};
    full.Ensure(4);simple.Ensure(4);
    var home=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)};
    int joints=0,hung=0;
    void Joint(List<Vector2> lowRing,List<Vector2> highRing,int lowEdge,int highEdge,float rise,Way way,float size,float seat,bool upperFirst,Style look,string what){
        var f=upperFirst?Flight.Create(highRing,highEdge,2+rise,lowRing,lowEdge,2,way,size,out var no,null,seat):
            Flight.Create(lowRing,lowEdge,2,highRing,highEdge,2+rise,way,size,out no,null,seat);
        Is(f!=null,what+" "+no);
        var rings=upperFirst?new List<List<Vector2>>{highRing,lowRing}:new List<List<Vector2>>{lowRing,highRing};
        var link=new List<Link>{new Link{partA=0,partB=1,flight=f}};
        var walk=Walkway.Create(f,rings[0],rings[1],out _);var strip=walk.Outline();
        var own=new List<Block>();
        FlightShape.Build(f,look,b=>{if(b.kind==Timber.Rail)own.Add(b);},area=>Join.Covers(highRing,area));
        var deckRails=new List<Block>();
        for(int part=0;part<2;part++){
            float h=rings[part]==highRing?2+rise:2;
            void Add(Vector2 a,Vector2 b,float y0,float y1,float width,float depth){
                var u=(b-a).normalized;var s0=new Vector2(-u.y,u.x)*(width*.5f);
                Vector3 P(Vector2 q0,float y)=>new(q0.x,h+y,q0.y);
                deckRails.Add(new Block{top=new[]{P(a-s0,y0),P(a+s0,y0),P(b+s0,y1),P(b-s0,y1)},depth=depth});
            }
            Furnish.Layout(rings[part],look,(c,u,w,d,l,t0)=>{},railBox:(c,u,w,d,l,t0)=>Add(c-u*(w*.5f),c+u*(w*.5f),l+t0,l+t0,d,t0),
                shared:Passage.Openings(rings,part,rings[part],link),railDiag:(a,b,y0,y1)=>Add(a,b,y0,y1,.055f,.055f),railCuts:Passage.Cuts(rings,part,rings[part],link));
        }
        Is(deckRails.Count>0&&own.Count>0,what+" rails on both");
        foreach(var a in deckRails){
            var plan=new List<Vector2>(Array.ConvertAll(a.top,Flat3));
            Is(!Join.InteriorsOverlap(strip,plan),what+" deck rail in the walkway");
            Is(!Join.InteriorsOverlap(f.cut,plan),what+" deck rail over the cut");
            foreach(var b in own)Is(!Clash(a,b),$"{what} two timbers in one place, {a.top[0]} {a.top[2]} and {b.top[0]} {b.top[2]}");
        }
        // No post face lies in the plane where the sides and steps of the flight end.
        foreach(var b in own)if(Math.Abs(b.depth-FlightShape.RailDepth)>1e-4f&&b.depth>.5f)foreach(var v0 in b.top){
            float d=Vector2.Dot(Flat3(v0)-f.foot,f.inward);
            Is(d>.005f&&d<f.run-.005f,what+" flickering post");
        }
        // The handrail runs from the edge to the deck without a break on both sides.
        foreach(int sign in new[]{-1,1}){
            var rail=own.FindAll(b=>{
                float reach=float.MaxValue;bool wideTop=Math.Abs(b.depth-FlightShape.RailDepth)<1e-4f;
                foreach(var v0 in b.top)reach=Math.Min(reach,f.width*.5f-sign*Vector2.Dot(Flat3(v0)-f.foot,f.along));
                foreach(var v0 in b.top)wideTop&=sign*Vector2.Dot(Flat3(v0)-f.foot,f.along)<f.width*.5f;
                return wideTop&&reach<.1f;
            });
            var ends=rail.ConvertAll(b=>{
                float d0=float.MaxValue,d1=float.MinValue,y0=0,y1=0;
                foreach(var v0 in b.top){float d=Vector2.Dot(Flat3(v0)-f.foot,f.inward);if(d<d0){d0=d;y0=v0.y;}if(d>d1){d1=d;y1=v0.y;}}
                return (d0,d1,y0,y1);
            });
            ends.Sort((a,b)=>a.d0.CompareTo(b.d0));
            Is(ends.Count>0&&Math.Abs(ends[0].d0)<.002f&&Math.Abs(ends[ends.Count-1].d1-f.run)<.002f,what+" handrail ends");
            for(int i=1;i<ends.Count;i++)Is(Math.Abs(ends[i].d0-ends[i-1].d1)<.002f&&Math.Abs(ends[i].y0-ends[i-1].y1)<.002f,what+" handrail break");
        }
        joints++;
    }
    foreach(float rise in new[]{.02f,.1f,.151f,.2f,.3f,.45f,.6f,.8f,.95f,1.05f,1.2f,1.8f})foreach(bool first in new[]{false,true})
    foreach(var way in new[]{Way.Steps,Way.Ramp})foreach(var look in new[]{simple,full}){
        if(way==Way.Steps&&rise<=.15f)continue;
        foreach(float gap in new[]{0f,.05f}){
            var up=new List<Vector2>{new(10+gap,0),new(40,0),new(40,10),new(10+gap,10)};
            foreach(var (seat,size) in new[]{(.5f,2f),(0f,2f),(1f,1f),(.12f,2f),(.115f,2f),(.13f,2f)})
                Joint(home,up,1,3,rise,way,size,seat,first,look,$"rise {rise} {way} seat {seat} gap {gap} first {first}");
            // As wide as the path itself: both side rails would hang over the cut.
            var path1=new List<Vector2>{new(10+gap,4),new(40,4),new(40,6.4f),new(10+gap,6.4f)};
            Joint(home,path1,1,3,rise,way,2.4f,.5f,first,look,$"whole path {rise} {way} gap {gap} first {first}");hung++;
        }
    }
    // Beyond the flight the side rail goes on, and the furniture of that side stays.
    var lane=new List<Vector2>{new(10,4),new(40,4),new(40,8),new(10,8)};
    var laneFlight=Flight.Create(home,1,1,lane,3,1.6f,Way.Auto,4,out _);
    var laneRings=new List<List<Vector2>>{home,lane};var laneLink=new List<Link>{new Link{partA=0,partB=1,flight=laneFlight}};
    var laneCuts=Passage.Cuts(laneRings,1,lane,laneLink);
    Is(laneCuts[0].Count==1&&laneCuts[0][0].x<.001f&&Math.Abs(laneCuts[0][0].y-laneFlight.run-FlightShape.Post*.5f)<.01f&&laneCuts[2].Count==1&&laneCuts[1].Count==0,"side rail beyond the flight");
    Is(Passage.Openings(laneRings,1,lane,laneLink)[0].Count==0,"a side rail gap is no passage");
    var benches1=new Style{rail=true,rim=0,seating=1,seatSpacing=5,openEntry=false,entries=new List<Opening>()};int left1=0;
    Furnish.Layout(lane,benches1,(c,u,w,d,l,t0)=>{},bench=>left1++,shared:Passage.Openings(laneRings,1,lane,laneLink),keep:Passage.Zones(laneLink,1),railCuts:laneCuts);
    Is(left1>3,"furniture along the side "+left1);
    Console.WriteLine($"PASS rail joints: {joints} flights against the rails of both decks, {hung} as wide as the path, handrail unbroken");
}

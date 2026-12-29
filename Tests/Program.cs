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
    // Apart by their bounds they share nothing, and most pairs are: that spares the exact cut.
    bool Apart(Block a,Block b){
        float ax=float.MaxValue,aX=float.MinValue,az=ax,aZ=aX,bx=ax,bX=aX,bz=ax,bZ=aX;
        foreach(var q in a.top){ax=Math.Min(ax,q.x);aX=Math.Max(aX,q.x);az=Math.Min(az,q.z);aZ=Math.Max(aZ,q.z);}
        foreach(var q in b.top){bx=Math.Min(bx,q.x);bX=Math.Max(bX,q.x);bz=Math.Min(bz,q.z);bZ=Math.Max(bZ,q.z);}
        return ax>bX+.01f||bx>aX+.01f||az>bZ+.01f||bz>aZ+.01f;
    }
    bool Clash(Block a,Block b){
        if(Apart(a,b))return false;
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
            foreach(var b in own)if(Clash(a,b))Is(false,$"{what} two timbers in one place, {a.top[0]} {a.top[2]} and {b.top[0]} {b.top[2]}");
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
{
    void Is(bool ok,string what){if(!ok)throw new Exception(what);}
    // Numbers of the two boats that ship with the game, read from its data.
    BoatSource Hull(string name,string tag="",int order=0)=>new BoatSource{id="StaticObjectPrefab:"+name+tag,name=name,order=order,floating=true,
        min=new Vector3(-3.72f,-2.626f,-12.217f),max=new Vector3(3.72f,10.989f,13.937f)};
    string Keys(BoatCatalog c){var k=new List<string>();foreach(var m in c.Models)k.Add(m.key);return string.Join("|",k);}
    foreach(var none in new[]{BoatCatalog.Build(null),BoatCatalog.Build(new List<BoatSource>())}){
        Is(none.Models.Count==0&&none.Rejected.Count==0&&none.Missing.Count==BoatCatalog.Names.Length,"empty boat catalog");
        Is(none.Find("StaticObjectPrefab:PropBoat01","PropBoat01")==null&&none.Find(null)==null,"nothing to find in an empty catalog");
    }
    var hull=BoatCatalog.Build(new[]{Hull("PropBoat01")}).Models[0];
    Is(hull.AlongZ&&Math.Abs(hull.Length-26.154f)<.001f&&Math.Abs(hull.Width-7.44f)<.001f,"boat size");
    Is(Math.Abs(hull.Middle.x)<.001f&&Math.Abs(hull.Middle.y-.86f)<.001f,"boat middle is off its origin");
    Is(hull.TryDraft(out float draft1)&&Math.Abs(draft1-2.626f)<.001f&&hull.TryAir(out float air1)&&Math.Abs(air1-10.989f)<.001f,"boat draft from the water level");
    var raised=Hull("PropBoat01");raised.lift=.5f;
    Is(BoatCatalog.Build(new[]{raised}).Models[0].TryDraft(out draft1)&&Math.Abs(draft1-2.126f)<.001f,"boat raised over the water");
    raised.lift=5;Is(BoatCatalog.Build(new[]{raised}).Models[0].TryDraft(out draft1)&&draft1==0,"boat wholly above the water");
    var dry=Hull("Sailboat_LowTri");dry.floating=false;
    Is(!BoatCatalog.Build(new[]{dry}).Models[0].TryDraft(out _)&&!BoatCatalog.Build(new[]{dry}).Models[0].TryAir(out _),"draft of a boat that does not float is unknown");
    var broadside=Hull("PropBoat02");broadside.min=new Vector3(-6,-1,-1);broadside.max=new Vector3(4,2,2);
    var turned2=BoatCatalog.Build(new[]{broadside}).Models[0];
    Is(!turned2.AlongZ&&turned2.Length==10&&turned2.Width==3,"boat along x");
    // Broken sizes: none, reversed, not a number, endless, a toy, a giant.
    int broken=0;
    foreach(float bad in new[]{0f,-5f,float.NaN,float.PositiveInfinity,.01f,500f})for(int axis=0;axis<3;axis++){
        var s=Hull("PropBoat01");s.max[axis]=s.min[axis]+bad;
        var c=BoatCatalog.Build(new[]{s,Hull("PropBoat02")});broken++;
        Is(Keys(c)=="StaticObjectPrefab:PropBoat02"&&c.Rejected.Count==1&&c.Rejected[0].Value==BoatIssue.Size&&!((ICollection<string>)c.Missing).Contains("PropBoat01"),$"boat size {bad} axis {axis}");
    }
    var sunk=Hull("PropBoat01");sunk.lift=float.NaN;Is(BoatCatalog.Build(new[]{sunk}).Models.Count==0,"boat lift is not a number");
    foreach(var issue in new[]{BoatIssue.Placeholder,BoatIssue.Unavailable,BoatIssue.Archetype}){
        var s=Hull("PropBoat01");s.issue=issue;var c=BoatCatalog.Build(new[]{s});
        Is(c.Models.Count==0&&c.Rejected[0].Value==issue,"boat "+issue);
    }
    // Names that only look like boats, and prefabs without an id.
    var odd=BoatCatalog.Build(new[]{Hull("BoatFishing01"),Hull("PropBoat01 Mesh"),Hull("propboat01"),new BoatSource{name="PropBoat01"},default});
    Is(odd.Models.Count==0&&odd.Rejected.Count==0&&odd.Missing.Count==BoatCatalog.Names.Length,"foreign names");
    // Order does not depend on the order of the scan.
    var fleet=new List<BoatSource>();foreach(var name in BoatCatalog.Names){fleet.Add(Hull(name,"",fleet.Count));fleet.Add(Hull(name," (b)",fleet.Count));}
    string order1=Keys(BoatCatalog.Build(fleet));var dice=new System.Random(5);
    for(int turn=0;turn<200;turn++){
        for(int i=fleet.Count-1;i>0;i--){int j=dice.Next(i+1);(fleet[i],fleet[j])=(fleet[j],fleet[i]);}
        Is(Keys(BoatCatalog.Build(fleet))==order1,"boat order");
    }
    // Same id twice: one model, the earlier usable one. Same name, other id: two models.
    var twin=Hull("PropBoat01","",7);twin.max.x=5;
    Is(BoatCatalog.Build(new[]{twin,Hull("PropBoat01","",3)}) is {Models:{Count:1}} one&&one.Models[0].order==3,"boat registered twice");
    var gone=Hull("PropBoat01","",3);gone.issue=BoatIssue.Unavailable;
    Is(BoatCatalog.Build(new[]{twin,gone}).Models[0].order==7,"the usable twin stays");
    var pair=BoatCatalog.Build(new[]{Hull("Sailboat_LowTri"," (1)"),Hull("Sailboat_LowTri"," (2)")});
    Is(pair.Models.Count==2&&pair.Find("StaticObjectPrefab:Sailboat_LowTri (2)","Sailboat_LowTri")==pair.Models[1],"boat by its id");
    Is(pair.Find("StaticObjectPrefab:Sailboat_LowTri (9)","Sailboat_LowTri")==null,"an ambiguous name picks nothing");
    // The package goes away and comes back, then comes back from another source.
    var saved1=pair.Models[0];
    Is(BoatCatalog.Build(new[]{Hull("PropBoat01")}).Find(saved1.key,saved1.name)==null,"boat package gone");
    Is(BoatCatalog.Build(new[]{Hull("PropBoat01"),Hull("Sailboat_LowTri"," (1)")}).Find(saved1.key,saved1.name)?.key==saved1.key,"boat package back");
    Is(BoatCatalog.Build(new[]{Hull("Sailboat_LowTri"," (7)")}).Find(saved1.key,saved1.name)==null,"a namesake from another source is not the saved boat");
    // A and B, then B alone, then both again: A is A or nothing.
    var bAlone=BoatCatalog.Build(new[]{Hull("Sailboat_LowTri"," (2)")});
    Is(pair.Find(saved1.key,saved1.name)==saved1&&bAlone.Find(saved1.key,saved1.name)==null&&!bAlone.Holds(saved1),"A is gone, B stays");
    var both=BoatCatalog.Build(new[]{Hull("Sailboat_LowTri"," (2)"),Hull("Sailboat_LowTri"," (1)")});
    Is(both.Find(saved1.key,saved1.name)?.key==saved1.key&&both.Holds(saved1),"A is back beside B");
    foreach(var noKey in new[]{null,""})Is(bAlone.Find(noKey,"Sailboat_LowTri")==bAlone.Models[0]&&pair.Find(noKey,"Sailboat_LowTri")==null,"a name without a key");
    // The same key with other measures: the old model no longer holds.
    int changed1=0;
    foreach(var change in new Func<BoatSource,BoatSource>[]{s=>{s.min.x-=.5f;return s;},s=>{s.max.z+=.5f;return s;},s=>{s.min.y-=.00001f;return s;},s=>{s.lift=.2f;return s;},s=>{s.floating=false;return s;}}){
        var c=BoatCatalog.Build(new[]{change(Hull("Sailboat_LowTri"," (1)"))});changed1++;
        Is(!c.Holds(saved1)&&c.Find(saved1.key)!=null&&c.Holds(c.Find(saved1.key)),"stale boat measures "+changed1);
    }
    Is(!both.Holds(null),"no model holds nothing");
    Console.WriteLine($"PASS boat catalog: empty, {broken} broken sizes, 200 shuffles, twins, package gone and back, A+B to B to A+B, {changed1} stale measures");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Berths: "+what);}
    // A boat with its origin off the middle, along z or along x.
    BoatModel Craft(string key,float length,float width,float draft,bool alongX=false,bool floats=true,float offX=.4f,float offZ=-1.3f){
        float sx=alongX?length:width,sz=alongX?width:length;
        return BoatCatalog.Restore(new BoatSource{id=key,name=key,floating=floats,min=new Vector3(offX-sx/2,-draft,offZ-sz/2),max=new Vector3(offX+sx/2,3,offZ+sz/2)});
    }
    BoatType Sort1(BoatModel m,bool here=true)=>new BoatType{model=m,here=here};
    var small1=Craft("small",8,3,1);var sail1=Craft("sail",10,3.5f,2);var wide1=Craft("wide",9,3.2f,1.2f,true);
    Marina Port(List<Vector2> axis,params BoatModel[] models){
        var m=new Marina{depth=_=>5f};
        m.branches.Add(Arm("a",axis,models));
        return m;
    }
    Branch Arm(string id,List<Vector2> axis,params BoatModel[] models){
        var arm=new Branch{id=id,axis=axis,seed=11};
        foreach(var x in models)arm.types.Add(Sort1(x));
        return arm;
    }
    List<Vector2> Line(float x0,float y0,float x1,float y1)=>new List<Vector2>{new(x0,y0),new(x1,y1)};
    // Corners of the prefab as the game would turn it, by plainLaid trigonometry.
    List<Vector2> Real(BoatModel m,Berth b){
        double yaw=Math.Atan2(b.forward.x,b.forward.y),c=Math.Cos(yaw),s=Math.Sin(yaw);
        Vector2 W(float x,float z)=>new Vector2((float)(x*c+z*s)+b.origin.x,(float)(-x*s+z*c)+b.origin.y);
        return new List<Vector2>{W(m.min.x,m.min.z),W(m.max.x,m.min.z),W(m.max.x,m.max.z),W(m.min.x,m.max.z)};
    }
    string Places(Berths r)=>string.Join(";",r.all.ConvertAll(b=>b.key+":"+b.Open+b.origin+b.type));
    // Everything a result promises, checked from the outside.
    int hulls1=0;
    void Sane(Marina m,Berths r,string what){
        var keys=new HashSet<string>();var seen=new List<List<Vector2>>();int open=0,full=0,shown=0;
        foreach(var b in r.all){
            Is(keys.Add(b.key),what+" key twice");
            Is(b.Open==(b.issue==BerthIssue.None)&&b.Open==(b.type>=0)&&(b.Open||!b.filled)&&(b.filled||!b.visible),what+" states "+b.key);
            if(!b.Open)continue;
            open++;if(b.filled)full++;if(b.visible)shown++;
            var arm=m.branches.Find(x=>x.id==b.branch);var model=arm.types[b.type].model;var real=Real(model,b);hulls1++;
            foreach(var q in real){float near=float.MaxValue;foreach(var h in b.hull)near=Math.Min(near,(h-q).magnitude);Is(near<.01f,what+" the prefab lies in its outline");}
            foreach(var q in real)Is(Vector2.Dot(q-b.edge,b.outward)>Berths.Fender-.01f,what+" off the edge");
            if(m.decks!=null)foreach(var d in m.decks)Is(!Join.InteriorsOverlap(real,d),what+" boat in a deck");
            foreach(var branch in m.branches)Is(!Join.InteriorsOverlap(real,WalkPath.Outline(branch.axis,branch.width)),what+" boat in a pontoon");
            if(m.zones!=null)foreach(var z in m.zones)Is(!Join.InteriorsOverlap(real,z),what+" boat in a passage");
            foreach(var o in seen)Is(!Join.InteriorsOverlap(real,o),what+" boat in a boat");
            seen.Add(real);
            // The longer local axis points away from the edge, or along it when the boat lies alongside.
            var keel1=(model.AlongZ?real[3]:real[1])-real[0];var want1=arm.alongside?new Vector2(b.outward.y,-b.outward.x):b.outward;
            Is(Vector2.Dot(keel1.normalized,want1)>.999f,what+" direction of the hull");
            model.TryDraft(out float draft);
            for(int i=0;i<=20;i++)for(int j=0;j<=20;j++){
                var q=real[0]+(real[1]-real[0])*(i/20f)+(real[3]-real[0])*(j/20f);
                var d=m.depth(q);Is(d.HasValue&&d.Value>=draft,what+" depth under the hull");
            }
        }
        Is(open==r.Capacity&&full==r.Filled&&shown==r.Visible,what+" counts");
        foreach(var arm in m.branches){
            var mine=r.all.FindAll(b=>b.branch==arm.id);var count=r.Of(arm.id);
            Is(count.capacity==mine.FindAll(b=>b.Open).Count&&count.filled==mine.FindAll(b=>b.filled).Count&&count.visible==mine.FindAll(b=>b.visible).Count,what+" counts of "+arm.id);
            Is(count.filled==(int)Math.Floor(count.capacity*arm.fill+.5f),what+" filling of "+arm.id);
        }
    }
    var straight=Line(0,0,40,0);
    var plainLaid=Berths.Lay(Port(straight,small1));
    // 40 m, boats 3 m wide, 3 m between: seven a side, and 0.5 m left at both ends.
    Is(plainLaid.Capacity==14&&plainLaid.all.Count==14&&plainLaid.Filled==14&&plainLaid.Visible==14&&Math.Abs(plainLaid.all[0].edge.x-2)<.001f,"places on a straight pontoon "+plainLaid.Capacity);
    Sane(Port(straight,small1),plainLaid,"straight");
    Is(plainLaid.all.TrueForAll(b=>(b.side==MoorSide.Left)==(b.edge.y>0)),"left is left of the way");
    var beside=Port(straight,small1,sail1,wide1);beside.branches[0].alongside=true;
    var besideLaid=Berths.Lay(beside);Is(besideLaid.Capacity==6,"alongside "+besideLaid.Capacity);Sane(beside,besideLaid,"alongside");
    foreach(var side in new[]{MoorSide.Left,MoorSide.Right}){
        var m=Port(straight,small1);m.branches[0].sides=side;
        Is(Berths.Lay(m) is {Capacity:7} r&&r.all.TrueForAll(b=>b.side==side),"one side");
    }
    // Nothing to lay, nothing to lay it on.
    Is(Berths.Lay(Port(straight)).all.Count==0&&Berths.Lay(new Marina()).all.Count==0,"no types");
    Is(Berths.Lay(Port(Line(0,0,2.9f,0),small1)).all.Count==0&&Berths.Lay(Port(Line(0,0,3.05f,0),small1)).Capacity==2,"short pontoon");
    Is(Berths.Lay(Port(new List<Vector2>{new(0,0)},small1)).all.Count==0&&Berths.Lay(Port(null,small1)).all.Count==0,"no axis");
    Is(BoatCatalog.Restore(new BoatSource{id="x",max=new Vector3(float.NaN,1,1)})==null&&BoatCatalog.Restore(default)==null,"broken saved measures");
    // Walked the other way: the same places, left and right exchanged.
    var back1=Berths.Lay(Port(Line(40,0,0,0),small1));
    Is(back1.Capacity==14,"reversed count");
    foreach(var b in plainLaid.all)Is(back1.all.Exists(o=>(o.edge-b.edge).magnitude<.001f&&o.side!=b.side&&(o.outward-b.outward).magnitude<.001f),"reversed axis moves "+b.key);
    // Filling: exact counts, nested, and no say in the types and places.
    foreach(var random in new[]{true,false}){
        var m=Port(Line(0,0,200,0),small1,sail1,wide1);m.branches[0].random=random;
        m.branches[0].fill=1;var whole=Berths.Lay(m);var before=new HashSet<string>();Sane(m,whole,"long");
        for(int p=0;p<=100;p+=5){
            m.branches[0].fill=p/100f;var r=Berths.Lay(m);
            Is(r.Capacity==whole.Capacity&&r.Filled==(int)Math.Floor(whole.Capacity*(p/100f)+.5f)&&Places(r)==Places(whole),"filling "+p);
            var now=new HashSet<string>();foreach(var b in r.all)if(b.filled)now.Add(b.key);
            Is(now.IsSupersetOf(before),"a higher filling keeps the boats");before=now;
        }
        foreach(float odd1 in new[]{-1f,float.NaN})  {m.branches[0].fill=odd1;Is(Berths.Lay(m).Filled==0,"filling "+odd1);}
        m.branches[0].fill=.5f;
        string Full(Berths r)=>string.Join(",",r.all.FindAll(b=>b.filled).ConvertAll(b=>b.key));
        var half=Berths.Lay(m);Is(Places(Berths.Lay(m))==Places(half)&&Full(Berths.Lay(m))==Full(half),"laid twice");
        m.branches[0].random=!random;Is(Full(Berths.Lay(m))==Full(half),"the draw of types does not touch the filling");m.branches[0].random=random;
        // A model goes: its boats are unseen, all the rest stands. It comes back: as before.
        int unseen=half.all.FindAll(b=>b.filled&&b.type==1).Count;
        m.branches[0].types[1]=Sort1(sail1,false);var lost=Berths.Lay(m);
        Is(unseen>0&&Places(lost)==Places(half)&&Full(lost)==Full(half)&&lost.Capacity==half.Capacity&&lost.Filled==half.Filled&&lost.Visible==half.Visible-unseen,"model gone");
        Is(lost.all.TrueForAll(b=>b.visible==(b.filled&&b.type!=1)),"only the missing model is unseen");
        m.branches[0].types[1]=Sort1(sail1);Is(Berths.Lay(m).Visible==half.Visible,"model back");
        m.branches[0].seed=12;Is(Full(Berths.Lay(m))!=Full(half),"another seed");m.branches[0].seed=11;
        // One more type of a smaller size only takes berths over.
        if(random){
            m.branches[0].types.Add(Sort1(Craft("new",7,3,1)));var more=Berths.Lay(m);int took=0;
            for(int i=0;i<more.all.Count;i++){if(more.all[i].type==3)took++;else Is(more.all[i].type==half.all[i].type,"a new type reshuffles");}
            Is(took>0&&more.Capacity==half.Capacity,"a new type is drawn");
            var tally=new int[4];foreach(var b in more.all)tally[b.type]++;Is(Array.TrueForAll(tally,x=>x>5),"every type is drawn "+string.Join(",",tally));
        }else Is(half.all.TrueForAll(b=>b.type==b.index%3),"types take turns");
    }
    // Depth: a shoal just under the far end, under an edge, land, and what is not known.
    var probe=plainLaid.all[0];
    (Func<Vector2,float?> d,BerthIssue issue,string what)[] beds={
        (q=>q.y>1.25f+.3f+7.9f?1.2f:5f,BerthIssue.Shallow,"shoal under the far end"),
        (q=>q.x<.55f?1.29f:5f,BerthIssue.Shallow,"shoal under one edge"),(q=>q.x>3.45f&&q.x<4?1.29f:5f,BerthIssue.Shallow,"shoal under the other edge"),
        (q=>q.y>9?0f:5f,BerthIssue.Land,"land"),(q=>q.y>9?-3f:5f,BerthIssue.Land,"dry land"),
        (q=>null,BerthIssue.UnknownDepth,"nothing known"),(q=>q.y>9?null:5f,BerthIssue.UnknownDepth,"a corner not known"),
        (q=>float.NaN,BerthIssue.UnknownDepth,"not a number"),(q=>q.y>9?null:q.y>8?1f:5f,BerthIssue.Shallow,"shoal beside the unknown"),
        (null,BerthIssue.UnknownDepth,"no source")};
    foreach(var bed in beds){
        var m=Port(straight,small1);m.depth=bed.d;var r=Berths.Lay(m);
        Is(!r.all[0].Open&&r.all[0].issue==bed.issue&&r.all.Count==14&&r.all[0].key==probe.key,bed.what+" "+r.all[0].issue);
        if(bed.d!=null)Sane(m,r,bed.what);
    }
    {
        var m=Port(straight,small1);m.depth=q=>1.3f;Is(Berths.Lay(m).Capacity==14,"just enough water");
        m.underKeel=.31f;Is(Berths.Lay(m).Capacity==0,"too little under the keel");
        m=Port(straight,Craft("dry",8,3,1,false,false));Is(Berths.Lay(m) is {Capacity:0} r&&r.all[0].issue==BerthIssue.UnknownDraft,"unknown draft is not safe");
        // The deep boat gives way to the shallow one, the places stay.
        m=Port(straight,small1,sail1);m.depth=q=>q.x<20?1.5f:5f;var mixedLaid=Berths.Lay(m);Sane(m,mixedLaid,"mixed depth");
        Is(mixedLaid.Capacity==mixedLaid.all.Count&&mixedLaid.all.TrueForAll(b=>b.fits.Contains(1)==(b.edge.x-1.75f>=20)),"only the shallow boat fits");
        // Decks, and the passage of a real flight.
        m=Port(straight,small1);m.decks=new List<List<Vector2>>{new(){new(-5,5),new(8,5),new(8,30),new(-5,30)}};
        var walled=Berths.Lay(m);Sane(m,walled,"deck");Is(walled.all[0].issue==BerthIssue.Deck&&walled.Capacity==12,"deck in the way "+walled.Capacity);
        var shore=new List<Vector2>{new(-20,-30),new(0,-30),new(0,30),new(-20,30)};var ponton=WalkPath.Outline(straight,2.5f);
        Contact.Find(shore,1,2,ponton,FindEdge(ponton),.4f,out var _);
        int FindEdge(List<Vector2> ring){for(int i=0;i<ring.Count;i++)if(Math.Abs(ring[i].x)<.01f&&Math.Abs(ring[(i+1)%ring.Count].x)<.01f)return i;return -1;}
        var way1=Flight.Create(shore,1,2,ponton,FindEdge(ponton),.4f,Way.Auto,2,out var why);
        Is(way1!=null&&way1.landing!=null,"flight to the pontoon "+why);
        m.decks=new List<List<Vector2>>{shore};m.zones=Passage.Zones(new List<Link>{new Link{partA=0,partB=1,flight=way1}});
        Sane(m,Berths.Lay(m),"flight");
        m.zones=new List<List<Vector2>>{new(){new(7,1),new(9,1),new(9,6),new(7,6)}};
        var keptLaid=Berths.Lay(m);Sane(m,keptLaid,"zone");Is(keptLaid.all.FindAll(b=>b.issue==BerthIssue.Passage).ConvertAll(b=>b.key) is {Count:1} z&&z[0]=="a/0/L/1","passage kept free");
    }
    // Two pontoons facing each other with room for one row between them. The order of the call does not matter.
    foreach(float apart1 in new[]{6f,12f,16f,19.8f,24f}){
        var m=Port(straight,small1);m.branches.Add(Arm("b",Line(40,apart1,0,apart1),small1));
        var r=Berths.Lay(m);Sane(m,r,"facing "+apart1);
        int inner=r.all.FindAll(b=>b.Open&&b.edge.y>0&&b.edge.y<apart1).Count;
        Is(inner==(apart1<11?0:apart1<19?7:14),"facing "+apart1+" "+inner);
        if(inner==7)Is(r.all.TrueForAll(b=>b.Open||b.key.StartsWith("b/")&&b.issue==BerthIssue.Boat),"the first branch keeps its boats");
        m.branches.Reverse();Is(Places(Berths.Lay(m))==Places(r),"order of branches");
    }
    try{var m=Port(straight,small1);m.branches.Add(m.branches[0]);Berths.Lay(m);Is(false,"branch id twice");}catch(ArgumentException){}
    // Two marinas far apart: each has its own settings, and nothing done to one shows in the other.
    {
        string Whole(Berths r,string id)=>string.Join(";",r.all.FindAll(b=>b.branch==id).ConvertAll(b=>b.key+b.origin+b.forward+b.type+b.filled+b.visible+b.issue))+r.Of(id).capacity+","+r.Of(id).filled+","+r.Of(id).visible;
        Marina Pair(float at){var m=new Marina{depth=_=>5f};m.branches.Add(Arm("a",Line(0,0,60,0),small1,sail1));m.branches.Add(Arm("b",Line(0,at,60,at),sail1,wide1));return m;}
        var two=Pair(500);two.branches[0].fill=0;two.branches[1].fill=1;var split=Berths.Lay(two);Sane(two,split,"two marinas");
        Is(split.Of("a") is {filled:0,visible:0,capacity:>0}&&split.Of("b") is {capacity:>0} full1&&full1.filled==full1.capacity&&split.Filled==full1.filled&&split.Of("c").capacity==0,"0 and 100 % side by side");
        var alone=new Marina{depth=_=>5f};alone.branches.Add(two.branches[1]);Is(Whole(Berths.Lay(alone),"b")==Whole(split,"b"),"a marina alone is laid the same");
        (string what,Action<Branch> set)[] turns={
            ("wide type",x=>x.types.Add(Sort1(Craft("huge",20,7,1)))),("fewer types",x=>x.types.RemoveAt(0)),("no types",x=>x.types.Clear()),("missing",x=>x.types[0]=Sort1(x.types[0].model,false)),
            ("alongside",x=>x.alongside=true),("interval",x=>x.interval=1),("filling",x=>x.fill=.4f),("no draw",x=>x.random=false),("seed",x=>x.seed=77),("side",x=>x.sides=MoorSide.Left),("width",x=>x.width=4),("axis",x=>x.axis.Add(new Vector2(70,x.axis[0].y+3)))};
        foreach(var (what1,set) in turns)for(int k=0;k<2;k++){
            // Facing marinas share the water: the first one still does not feel the second.
            foreach(float at in k==0?new[]{500f}:new[]{500f,14f}){
                var was=Berths.Lay(Pair(at));var m=Pair(at);set(m.branches[k]);var r=Berths.Lay(m);Sane(m,r,what1);
                string mine=k==0?"a":"b",others=k==0?"b":"a";
                Is(Whole(r,others)==Whole(was,others),what1+" of "+mine+" shows in "+others);
                Is(Whole(r,mine)!=Whole(was,mine),what1+" changes nothing in "+mine);
            }
        }
        // Facing marinas with different settings do not meet, with no interval set either.
        int met=0;
        foreach(float at in new[]{8f,14f,18f,22f,26f})foreach(bool first in new[]{false,true})foreach(float step1 in new[]{0f,2f}){
            var m=Pair(at);m.branches[0].alongside=first;m.branches[1].alongside=!first;m.branches[0].interval=step1;m.branches[1].interval=0;m.branches[1].random=false;m.branches[0].fill=.5f;
            var r=Berths.Lay(m);Sane(m,r,"facing with other settings "+at);met+=r.all.FindAll(b=>b.issue==BerthIssue.Boat).Count;
            var foes=r.all.FindAll(b=>b.Open&&b.branch=="b");
            foreach(var b in r.all)if(b.Open&&b.branch=="a")foreach(var o in foes){
                (float lo,float hi) Reach(Berth w,bool x){float lo=float.MaxValue,hi=float.MinValue;foreach(var q in w.hull){float v0=x?q.x:q.y;lo=Math.Min(lo,v0);hi=Math.Max(hi,v0);}return(lo,hi);}
                var bx=Reach(b,true);var ox=Reach(o,true);bool level=bx.lo<ox.hi&&ox.lo<bx.hi;float y0=Reach(o,false).lo,y1=Reach(b,false).hi;
                if(level&&b.outward.y>0&&o.outward.y<0)Is(y0-y1>Berths.Fender-.011f,"a fender between two marinas "+(y0-y1));
            }
        }
        Is(met>20,"facing marinas compete "+met);
        // 0.1 m would be left between the ends, then 0.4 m. A fender is 0.3 m, whatever the interval.
        foreach(var (at,room) in new[]{(19.2f,false),(19.5f,true)}){
            var m=new Marina{depth=_=>5f};
            foreach(var id in new[]{"a","b"}){var arm=Arm(id,Line(0,id=="a"?0:at,60,id=="a"?0:at),small1);arm.interval=0;m.branches.Add(arm);}
            var r=Berths.Lay(m);Is(r.Of("a").capacity==40&&r.Of("b").capacity==(room?40:20),"fender between marinas "+at+" "+r.Of("b").capacity);
        }
        // A type of unknown draft leaves the grid and the turns alone.
        foreach(bool random in new[]{true,false}){
            var m=Pair(500);m.branches[0].random=random;var was=Berths.Lay(m);
            m.branches[0].types.Add(Sort1(Craft("riddle",30,12,1,false,false)));
            var r=Berths.Lay(m);Is(Whole(r,"a")==Whole(was,"a"),"unknown draft widens the grid");Sane(m,r,"unknown draft");
        }
    }
    // Bent and turned pontoons over an uneven bed, checked from the outside.
    var dice1=new System.Random(3);int laid=0,tight=0;float D(float a,float b)=>a+(float)dice1.NextDouble()*(b-a);
    for(int turn=0;turn<150;turn++){
        var m=new Marina();
        for(int k=0;k<2;k++){
            var axis=new List<Vector2>{new(D(-30,30),D(-30,30))};float head=D(0,6.28f);
            for(int i=0;i<3;i++){head+=D(-1.6f,1.6f);axis.Add(axis[^1]+new Vector2(MathF.Cos(head),MathF.Sin(head))*D(6,35));}
            var arm=Arm("p"+k,axis,k==0?new[]{small1,sail1,wide1}:new[]{wide1,small1});
            arm.width=D(1.5f,4);arm.sides=(MoorSide)(1+dice1.Next(3));arm.alongside=dice1.Next(2)==0;arm.interval=D(0,4);arm.seed=dice1.Next(99);arm.fill=D(0,1);arm.random=dice1.Next(3)>0;
            m.branches.Add(arm);
        }
        m.depth=q=>{float d=3+2*MathF.Sin(q.x*.07f)+2*MathF.Cos(q.y*.05f);return d<.4f?-d:d;};
        // The finer check of the test looks between the samples: ask for water to spare there.
        m.underKeel=.3f;
        var r=Berths.Lay(m);Sane(m,r,"random "+turn);laid+=r.Capacity;tight+=r.all.Count-r.Capacity;
        Is(Places(Berths.Lay(m))==Places(r),"random twice");
    }
    Is(laid>500&&tight>200,"random layouts say something "+laid+" "+tight);
    Console.WriteLine($"PASS berths: {hulls1} hulls checked, 150 bent layouts ({laid} open, {tight} blocked), filling, missing model, reversed axis, depth, passages, facing branches, separate marinas");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Marina panel: "+what);}
    BoatSource Boat1(string name,float length,float width,float draft,bool floats=true)=>new BoatSource{id="StaticObjectPrefab:"+name,name=name,floating=floats,
        min=new Vector3(-width/2,-draft,-length/2),max=new Vector3(width/2,3,length/2)};
    // The measures are made up: the package is not installed, and only the names are known.
    var motor=Boat1("MotorBoat_LowTri",7,2.5f,.8f);var sail2=Boat1("Sailboat_LowTri",11,3.4f,1.8f);var large1=Boat1("PropBoat01",26.15f,7.44f,2.63f);
    BoatCatalog With(params BoatSource[] s)=>BoatCatalog.Build(s);
    var stock=With(motor,sail2,large1);
    MarinaScene Scene(){
        var s=new MarinaScene{depth=_=>5f};
        s.sections.Add(new MarinaSection{id="a",axis=new List<Vector2>{new(0,0),new(60,0)},width=2.5f});
        s.sections.Add(new MarinaSection{id="b",axis=new List<Vector2>{new(0,300),new(60,300)},width=2.5f});
        return s;
    }
    var options=new System.Text.Json.JsonSerializerOptions{IncludeFields=true,WriteIndented=true,Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping};
    string Text(MarinaState s)=>System.Text.Json.JsonSerializer.Serialize(s,options);
    string Said(MarinaState s)=>string.Join(",",Array.ConvertAll(s.notes,n=>n.id+n.count));
    var samples=new SortedDictionary<string,MarinaState>(StringComparer.Ordinal);
    // No pontoon: no panel, and no command does anything.
    var nobody=new MarinaPanel(new MarinaScene(),()=>stock);
    Is(nobody.State()==null&&nobody.Layout.all.Count==0,"no pontoon, no state");
    foreach(var c in new[]{"on","select:a","side:left","fill:5","type:","","x:y"})Is(!nobody.Command(c),"command without a pontoon "+c);

    var scene1=Scene();var panel=new MarinaPanel(scene1,()=>stock);
    MarinaState Now()=>panel.State();
    MarinaSettings A()=>scene1.sections[0].boats;MarinaSettings B()=>scene1.sections[1].boats;
    Is(Now().selected=="a"&&!Now().on&&Now().places==0&&Now().capacity==0&&Now().notes.Length==0&&Now().sections.Length==2,"an empty pontoon");samples["empty pontoon"]=Now();
    foreach(var c in new[]{"side:left","lie:along","interval:1","fill:5","random","size:small","type:"+motor.id})Is(!panel.Command(c),"an empty pontoon takes "+c);
    Is(panel.Command("on"),"switch on");
    Is(Now().on&&!Now().alongside&&Now().side=="both"&&Now().random&&Now().interval==3&&Now().fill==75,"defaults");
    Is(A().types.Count==2&&!A().types.Exists(m=>m.name=="PropBoat01")&&Now().capacity>0&&Now().filled==(int)Math.Floor(Now().capacity*.75f+.5f)&&Now().visible==Now().filled&&Now().notes.Length==0,"the large boat is not put in unasked");
    samples["marina"]=Now();
    Is(ReferenceEquals(Now(),Now())&&ReferenceEquals(panel.Layout,panel.Layout),"state and layout are kept");
    // One layout behind the counts.
    void Agree(string what){var count=panel.Layout.Of(Now().selected);Is(count.capacity==Now().capacity&&count.filled==Now().filled&&count.visible==Now().visible,what+" counts are those of the layout");}
    Agree("marina");
    string other=Text(Now());
    // The second pontoon has its own settings.
    Is(panel.Command("select:b")&&!panel.Command("select:b")&&!panel.Command("select:c")&&Now().selected=="b"&&!Now().on,"choose the second one");
    Is(panel.Command("on")&&panel.Command("side:left")&&panel.Command("lie:along")&&panel.Command("interval:1.2")&&panel.Command("fill:100")&&panel.Command("random")&&panel.Command("type:"+motor.id),"set the second one");
    Is(Now().side=="left"&&Now().alongside&&Now().interval==1&&Now().fill==100&&!Now().random&&B().types.Count==1&&Now().filled==Now().capacity&&Now().capacity==5,"second marina "+Now().capacity);Agree("second");
    samples["second marina"]=Now();
    panel.Command("select:a");
    var again=Now();again.sections[1].on=false;Is(Text(again)==other,"the first one has not felt it");panel.Touch();
    // Limits and nonsense.
    foreach(var (c,want) in new[]{("interval:-3",0f),("interval:99",MarinaPanel.MaxInterval),("interval:2.7",2.5f)})Is(panel.Command(c)&&Now().interval==want,c);
    foreach(var (c,want) in new[]{("fill:-5",0),("fill:500",100),("fill:33.4",33)})Is(panel.Command(c)&&Now().fill==want,c);
    string calm=Text(Now());
    foreach(var c in new[]{"interval:","interval:NaN","interval:1e99","interval:1,5","fill:x","fill:Infinity","side:up","side:","side:both","lie:","lie:end","size:huge","type:nobody","type:","select:","remove","","interval:2.5","fill:33"})
        Is(!panel.Command(c)&&Text(Now())==calm,"nonsense "+c);
    // Pontoon and marina there and back: the choice stays, and nothing is picked a second time.
    panel.Command("size:small");panel.Command("fill:75");panel.Command("interval:3");var held=Text(Now());int kinds=A().types.Count;
    Is(panel.Command("on")&&!Now().on&&Now().capacity==0&&A().types.Count==kinds,"back to a pontoon");
    Is(panel.Command("on")&&Text(Now())==held,"the same marina again");
    Is(scene1.sections[0].axis.Count==2&&scene1.sections[0].width==2.5f,"the axis stays");
    // Cancel takes both back, apply keeps both.
    panel.Cancel();Is(!A().on&&!B().on&&A().types.Count==0&&!Now().on,"cancel both");
    panel.Command("on");panel.Command("fill:40");panel.Apply();panel.Command("fill:90");panel.Command("size:small");panel.Command("select:b");panel.Command("on");
    scene1.sections.Add(new MarinaSection{id="c",axis=new List<Vector2>{new(0,600),new(60,600)},width=2.5f});panel.Touch();panel.Command("select:c");panel.Command("on");
    panel.Cancel();Is(A().on&&Math.Abs(A().fill-.4f)<.001f&&A().types.Count==2&&!B().on&&!scene1.sections[2].boats.on,"cancel after apply");
    A().types.Clear();panel.Cancel();Is(A().types.Count==2,"the remembered settings are a copy");
    // The chosen pontoon is removed.
    scene1.sections.RemoveAt(2);panel.Touch();Is(Now().selected=="a","the chosen pontoon is gone");
    // Sizes switch whole groups.
    Is(panel.Command("size:large")&&A().types.Count==3&&Now().sizes[2].picked==1,"large boats on request");samples["large boats"]=Now();
    Is(panel.Command("size:large")&&panel.Command("size:small")&&panel.Command("size:medium")&&A().types.Count==0&&Said(Now())=="noTypes1","nothing picked");samples["no types"]=Now();

    // The catalog changes under an open panel.
    var scene2=Scene();var live=stock;var second=new MarinaPanel(scene2,()=>live);
    second.Command("on");second.Command("fill:100");var full2=second.State();string berths1=string.Join(";",second.Layout.all.ConvertAll(b=>b.key+b.type+b.filled+b.origin));
    live=With(motor,large1);var part=second.State();
    Is(part.capacity==full2.capacity&&part.filled==full2.filled&&part.visible<full2.visible&&part.visible>0&&Said(part)=="missing1","a model is gone "+Said(part));
    Is(string.Join("",Array.ConvertAll(part.boats,b=>b.key))==string.Join("",Array.ConvertAll(full2.boats,b=>b.key))&&string.Join(";",second.Layout.all.ConvertAll(b=>b.key+b.type+b.filled+b.origin))==berths1,"cards and places stand");
    samples["model gone"]=part;
    live=With();var none2=second.State();Is(none2.visible==0&&none2.filled==full2.filled&&Said(none2)=="missing2","all models gone");samples["all gone"]=none2;
    live=stock;Is(Text(second.State())==Text(full2),"all models back");
    var longer=sail2;longer.max.z+=2;live=With(motor,longer,large1);
    Is(Said(second.State())=="changed1"&&second.State().visible<full2.visible,"a model has changed");samples["model changed"]=second.State();
    Is(second.Command("type:"+sail2.id)&&second.State().notes.Length==0&&second.State().visible==second.State().filled&&scene2.sections[0].boats.types.Count==2,"taken anew with its present measures");
    // A model that is gone can be dropped, and then it cannot be picked.
    live=With(motor);Is(second.Command("type:"+sail2.id)&&second.State().boats.Length==1&&!second.Command("type:"+sail2.id),"drop a missing model");

    // Empty states.
    MarinaState First(BoatCatalog c,Action<MarinaScene> set=null){var s=Scene();s.sections.RemoveAt(1);set?.Invoke(s);var p=new MarinaPanel(s,()=>c);p.Command("on");return p.State();}
    samples["no models"]=First(With());Is(Said(samples["no models"])=="noModels1"&&samples["no models"].capacity==0&&samples["no models"].boats.Length==0,"no models");
    Is(Said(First(null))=="noModels1","no catalog");
    samples["only large"]=First(With(large1));Is(Said(samples["only large"])=="onlyLarge1"&&samples["only large"].capacity==0&&!samples["only large"].boats[0].picked,"only large boats: none is put in");
    samples["depth unknown"]=First(stock,s=>s.depth=null);
    Is(Said(samples["depth unknown"])=="unknownDepth1"&&samples["depth unknown"].capacity==0&&samples["depth unknown"].blocked.Length==1&&samples["depth unknown"].blocked[0].count==samples["depth unknown"].places,"depth unknown");
    samples["depth partly known"]=First(stock,s=>s.depth=q=>q.x>40?null:q.x<10?.5f:5f);
    Is(Said(samples["depth partly known"])=="unknownDepth1"&&samples["depth partly known"].capacity>0&&samples["depth partly known"].blocked.Length==2,"depth partly known");
    samples["on land"]=First(stock,s=>s.depth=_=>-1f);Is(Said(samples["on land"])=="allBlocked1"&&samples["on land"].blocked[0].id=="land","on land");
    samples["too short"]=First(stock,s=>s.sections[0].axis=new List<Vector2>{new(0,0),new(2,0)});Is(Said(samples["too short"])=="noRoom1","too short");
    var strange=motor;strange.floating=false;samples["draft unknown"]=First(With(strange));
    Is(Said(samples["draft unknown"])=="unknownDraft1,allBlocked1"&&samples["draft unknown"].boats[0].draft==-1,"draft unknown "+Said(samples["draft unknown"]));
    // Thumbnails come from outside and may be absent.
    {
        var s=Scene();var p=new MarinaPanel(s,()=>stock,m=>m.name=="PropBoat01"?"coui://thumb":null);
        Is(Array.ConvertAll(p.State().boats,b=>b.icon) is var icons&&string.Join("|",icons)=="coui://thumb||","thumbnails");
    }
    // The samples are what the panel test reads. PIERBUILDER_SAMPLES=1 writes them anew.
    string fixture=System.IO.Path.Combine(AppContext.BaseDirectory,"../../../marina-states.json");
    string fresh=System.Text.Json.JsonSerializer.Serialize(samples,options).Replace("\r\n","\n")+"\n";
    if(Environment.GetEnvironmentVariable("PIERBUILDER_SAMPLES")=="1")System.IO.File.WriteAllText(fixture,fresh);
    Is(System.IO.File.Exists(fixture)&&System.IO.File.ReadAllText(fixture).Replace("\r\n","\n")==fresh,"Tests/marina-states.json is out of date, run the tests with PIERBUILDER_SAMPLES=1");
    Console.WriteLine($"PASS marina panel: two pontoons, commands, cancel and apply, catalog changes, {samples.Count} states shared with the panel test");
}
// A pier on the shore, two pontoons joined to it by real flights, and a shoal between them. For the preview and for the whole chain.
var covePier=new List<Vector2>{new(-12,-6),new(0,-6),new(0,58),new(-12,58)};
var coveArms=new[]{new List<Vector2>{new(0,0),new(40,0),new(66,-9)},new List<Vector2>{new(0,46),new(62,46)}};
float? CoveBed(Vector2 q,float shoal)=>q.x<-1?-1:q.x>80?null:(q-new Vector2(30,20)).magnitude<9+shoal?.6f:4;
MarinaScene Cove(Func<Vector2,float?> bed){
    var s=new MarinaScene{depth=bed,decks=new List<List<Vector2>>{covePier}};var links=new List<Link>();
    for(int i=0;i<coveArms.Length;i++){
        s.sections.Add(new MarinaSection{id=i==0?"a":"b",axis=new List<Vector2>(coveArms[i]),width=2.5f,level=.4f});
        var ring=WalkPath.Outline(coveArms[i],2.5f);int touch=-1;
        for(int k=0;k<ring.Count;k++)if(Math.Abs(ring[k].x)<.01f&&Math.Abs(ring[(k+1)%ring.Count].x)<.01f)touch=k;
        var flight=Flight.Create(covePier,1,2,ring,touch,.4f,Way.Auto,2,out var why);if(flight?.cut==null)throw new Exception("Cove: flight "+why);
        links.Add(new Link{partA=0,partB=i+1,flight=flight});
    }
    s.zones=Passage.Zones(links);return s;
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Marina preview: "+what);}
    BoatSource Boat2(string name,float length,float width,float draft)=>new BoatSource{id="StaticObjectPrefab:"+name,name=name,floating=true,
        min=new Vector3(-width/2,-draft,-length/2),max=new Vector3(width/2,3,length/2)};
    var stock1=BoatCatalog.Build(new[]{Boat2("MotorBoat_LowTri",7,2.5f,.8f),Boat2("Sailboat_LowTri",11,3.4f,1.8f)});
    var poor1=BoatCatalog.Build(new[]{Boat2("MotorBoat_LowTri",7,2.5f,.8f)});
    var pier1=covePier;var arms=coveArms;float shoal=0;
    float? Bed(Vector2 q)=>CoveBed(q,shoal);
    MarinaScene Harbour()=>Cove(Bed);
    var harbour=Harbour();var now1=stock1;var view=new MarinaPanel(harbour,()=>now1);
    string Drawn(MarinaPanel p)=>string.Join("|",p.Marks.ConvertAll(m=>m.kind+m.section.id+m.berth?.key+string.Join(",",m.points)));
    int Count1(MarkKind kind,string id)=>view.Marks.FindAll(m=>m.kind==kind&&m.section.id==id).Count;
    // Every mark against the layout and the counts of the panel.
    void Match(string what){
        var berths=view.Layout;var marks=view.Marks;
        foreach(var id in new[]{"a","b"}){
            var c=berths.Of(id);
            Is(Count1(MarkKind.Boat,id)==c.visible&&Count1(MarkKind.Missing,id)==c.filled-c.visible&&Count1(MarkKind.Free,id)==c.capacity-c.filled,what+" counts "+id);
            Is(Count1(MarkKind.Axis,id)==1&&Count1(MarkKind.Arrow,id)==harbour.sections[id=="a"?0:1].axis.Count-1,what+" direction "+id);
        }
        var drawn=marks.FindAll(m=>m.berth!=null);
        Is(drawn.TrueForAll(m=>m.closed&&ReferenceEquals(m.points,m.berth.hull)&&berths.all.Contains(m.berth)&&m.berth.branch==m.section.id),what+" outlines of the layout");
        Is(new HashSet<Berth>(drawn.ConvertAll(m=>m.berth)).Count==drawn.Count,what+" drawn once");
        var s=view.State();Is(berths.Of(s.selected).capacity==s.capacity&&berths.Of(s.selected).filled==s.filled&&berths.Of(s.selected).visible==s.visible,what+" panel");
        Is(ReferenceEquals(view.Marks,marks),what+" marks are kept between frames");
    }
    Match("empty pontoons");Is(view.Marks.TrueForAll(m=>m.berth==null),"empty pontoons show only the direction");
    // The arrows point the way of the axis, on the axis, and the nodes stay as they were.
    foreach(var m in view.Marks)if(m.kind==MarkKind.Arrow){
        var heads=view.Marks.FindAll(o=>o.kind==MarkKind.Arrow&&o.section==m.section);int seg=heads.FindIndex(o=>ReferenceEquals(o.points,m.points));
        Vector2 p0=m.section.axis[seg],p1=m.section.axis[seg+1],along1=(p1-p0).normalized,aim=m.points[1]-(m.points[0]+m.points[2])*.5f;
        Is(Vector2.Dot(aim.normalized,along1)>.999f&&Math.Abs((m.points[1]-p0).x*along1.y-(m.points[1]-p0).y*along1.x)<.001f&&Vector2.Dot(m.points[1]-p0,along1)<(p1-p0).magnitude,"arrow on its segment");
    }
    for(int i=0;i<2;i++){Is(harbour.sections[i].axis.Count==arms[i].Count,"nodes");for(int k=0;k<arms[i].Count;k++)Is(harbour.sections[i].axis[k]==arms[i][k],"nodes stand");}
    // The axis walked the other way: the arrow turns, and what was left becomes right.
    {
        var s=new MarinaScene{depth=_=>4};foreach(bool flipped in new[]{false,true}){var line=new List<Vector2>{new(0,0),new(40,0)};if(flipped)line.Reverse();s.sections.Add(new MarinaSection{id=flipped?"t":"s",axis=line,width=2.5f});if(flipped)foreach(int at1 in new[]{0,1})line[at1]+=new Vector2(0,200);}
        var p=new MarinaPanel(s,()=>stock1);foreach(var id in new[]{"s","t"}){p.Command("select:"+id);p.Command("on");p.Command("side:left");}
        Is(p.Marks.FindAll(m=>m.berth!=null).TrueForAll(m=>m.berth.outward.y>0==(m.section.id=="s"))&&p.Marks.Exists(m=>m.section.id=="t"&&m.berth!=null),"left goes by the arrow");
        Is(p.Marks.FindAll(m=>m.kind==MarkKind.Arrow).TrueForAll(m=>(m.points[1].x>m.points[0].x)==(m.section.id=="s")),"arrow turns with the axis");
    }
    {
        var s=new MarinaScene();foreach(var line in new[]{null,new List<Vector2>(),new List<Vector2>{new(1,1)},new List<Vector2>{new(1,1),new(1,1)}})s.sections.Add(new MarinaSection{id="n"+s.sections.Count,axis=line,width=2});
        Is(new MarinaPanel(s,()=>null).Marks.TrueForAll(m=>m.kind==MarkKind.Axis),"a pontoon not drawn yet has no arrow");
    }
    // Set up, then cancel: the preview is what it was, also after an apply.
    string bare1=Drawn(view);
    view.Command("on");view.Command("fill:60");Match("first marina");
    view.Command("select:b");view.Command("on");view.Command("lie:along");view.Command("fill:80");view.Command("interval:1.5");Match("second marina");
    foreach(var id in new[]{"a","b"})Is(Count1(MarkKind.Boat,id)>0&&Count1(MarkKind.Free,id)>0,"both kinds on "+id);
    string set1=Drawn(view);Is(set1!=bare1,"settings show");
    view.Command("select:a");Is(Drawn(view)==set1,"choosing another pontoon moves nothing");
    view.Cancel();Is(Drawn(view)==bare1,"cancel takes the preview back");Match("cancel");
    foreach(var c in new[]{"select:a","on","fill:60","select:b","on","lie:along","fill:80","interval:1.5"})view.Command(c);
    Is(Drawn(view)==set1,"the same settings, the same preview");view.Apply();
    foreach(var c in new[]{"side:left","fill:0","random","type:StaticObjectPrefab:MotorBoat_LowTri","on"}){Is(view.Command(c)&&Drawn(view)!=set1,"preview follows "+c);Match(c);}
    view.Cancel();Is(Drawn(view)==set1,"cancel goes back to what was applied");
    // The depth and the catalog change by themselves, without a command.
    int before1=view.Layout.Of("a").capacity;shoal=6;Is(Drawn(view)==set1,"not measured anew yet");
    harbour.depthVersion++;Match("shoal");Is(view.Layout.Of("a").capacity<before1&&view.State().capacity+0<=before1,"the shoal takes places");
    foreach(var m in view.Marks)if(m.berth!=null)foreach(var spot in m.points)Is(Bed(spot)>.6f,"no boat over the shoal");
    shoal=0;harbour.depthVersion++;Is(Drawn(view)==set1,"the shoal is gone");
    now1=poor1;Match("model gone");Is(Count1(MarkKind.Missing,"a")>0&&Drawn(view).Replace("Missing","Boat")==set1,"a missing model changes the kind of line only");
    now1=BoatCatalog.Build(null);Match("all gone");Is(Count1(MarkKind.Boat,"a")+Count1(MarkKind.Boat,"b")==0,"no models");
    now1=stock1;Is(Drawn(view)==set1,"models back");
    // Two views of one plan and the same input agree.
    {
        var twin1=new MarinaPanel(Harbour(),()=>stock1);foreach(var c in new[]{"on","fill:60","select:b","on","lie:along","fill:80","interval:1.5"})twin1.Command(c);
        Is(Drawn(twin1)==set1,"the preview is repeatable");
    }
    if(Environment.GetEnvironmentVariable("PIERBUILDER_SAMPLES")=="1"){
        now1=poor1;var svg=new System.Text.StringBuilder();var inv=System.Globalization.CultureInfo.InvariantCulture;
        string P(IEnumerable<Vector2> l){var parts=new List<string>();foreach(var q in l)parts.Add(q.x.ToString("0.###",inv)+","+(-q.y).ToString("0.###",inv));return string.Join(" ",parts);}
        svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-15 -64 100 86\" width=\"1200\" height=\"1032\" font-family=\"sans-serif\" font-size=\"1.7\" fill=\"#e6edf3\"><rect x=\"-15\" y=\"-64\" width=\"100\" height=\"86\" fill=\"#2f5a74\"/><rect x=\"-15\" y=\"-64\" width=\"14\" height=\"86\" fill=\"#6f8b62\"/><circle cx=\"30\" cy=\"-20\" r=\"9\" fill=\"#b9a26b\"/>\n");
        svg.Append("<polygon points=\""+P(pier1)+"\" fill=\"#8a5f3c\"/>\n");
        foreach(var s in harbour.sections)svg.Append("<polygon points=\""+P(WalkPath.Outline(s.axis,s.width))+"\" fill=\"#b98958\"/>\n");
        foreach(var z in harbour.zones)svg.Append("<polygon points=\""+P(z)+"\" fill=\"#50c4ef\" fill-opacity=\".35\"/>\n");
        foreach(var m in view.Marks){
            string ink=m.kind==MarkKind.Boat?"#ffffff":m.kind==MarkKind.Missing?"#ffbd40":m.kind==MarkKind.Free?"#48eb61":"#b0dbff";
            svg.Append((m.closed?"<polygon":"<polyline")+" points=\""+P(m.points)+"\" fill=\""+(m.kind==MarkKind.Boat?"#ffffff":"none")+"\" fill-opacity=\".18\" stroke=\""+ink+"\" stroke-width=\".25\""+(m.kind==MarkKind.Free||m.kind==MarkKind.Missing?" stroke-dasharray=\"1 .7\"":"")+"/>\n");
        }
        string[] legend={"#ffffff","судно","#ffbd40","место занято, модели нет в игре","#48eb61","свободное место","#b0dbff","ось и её направление"};
        for(int i=0;i<4;i++)svg.Append($"<rect x=\"{-13+new[]{0,12,43,64}[i]}\" y=\"19\" width=\"2\" height=\"1\" fill=\"{legend[i*2]}\"/><text x=\"{-10+new[]{0,12,43,64}[i]}\" y=\"20\">{legend[i*2+1]}</text>\n");
        svg.Append("<text x=\"25.5\" y=\"-19.4\" fill=\"#40351c\">мель 0,6 м</text></svg>\n");
        System.IO.File.WriteAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"../../../../docs/marina/C/03-scene.svg"),svg.ToString());now1=stock1;
    }
    Console.WriteLine($"PASS marina preview: {view.Marks.Count} lines from the layout, direction, cancel, depth and catalog changes");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Boat plan: "+what);}
    BoatSource Boat3(string name,float length,float width,float draft,float lift=0)=>new BoatSource{id="StaticObjectPrefab:"+name,name=name,floating=true,lift=lift,
        min=new Vector3(-width/2,-draft,-length/2),max=new Vector3(width/2,3,length/2-.6f)};
    var m0=Boat3("MotorBoat_LowTri",7,2.5f,.8f);var m1=Boat3("Sailboat_LowTri",11,3.4f,1.8f,.25f);
    var both1=BoatCatalog.Build(new[]{m0,m1});var some=BoatCatalog.Build(new[]{m0});
    // A pretended game: the records and the objects of two piers, with a boat of the game itself.
    var world=new Dictionary<long,HeldBoat>();var book=new List<HeldBoat>();long last1=100;
    var outside=new HeldBoat{id=7,owner="other",branch="a",berth="a/0/L/0",model=m0.id,alive=true,origin=new(3,3),forward=new(1,0)};
    void Reset(){world.Clear();book.Clear();world[7]=outside;book.Add(outside);}
    void Do(BoatPlan plan){
        foreach(var s in plan.steps){
            if(s.act==BoatAct.Forget){book.RemoveAt(book.FindIndex(h=>h.id==s.id&&h.owner=="me"));continue;}
            if(s.act==BoatAct.Remove||s.act==BoatAct.Replace){Is(world[s.id].owner=="me","touches a foreign boat");world.Remove(s.id);book.RemoveAll(h=>h.id==s.id);}
            if(s.act==BoatAct.Remove||s.act==BoatAct.Keep)continue;
            long id=s.act==BoatAct.Move?s.id:++last1;
            var made=new HeldBoat{id=id,owner="me",branch=s.branch,berth=s.berth,model=s.model.key,alive=true,origin=s.origin,forward=s.forward,height=s.height};
            if(s.act==BoatAct.Move){Is(world[id].model==s.model.key,"a move changes the model");book.RemoveAll(h=>h.id==id);}
            world[id]=made;book.Add(made);
        }
        Is(world.ContainsKey(7)&&world[7].Equals(outside)&&book.Contains(outside),"the foreign boat stands");
    }
    var bed3=new Func<Vector2,float?>(_=>5f);MarinaScene scene3=null;MarinaPanel panel3=null;var cat3=both1;
    void Open(){
        scene3=new MarinaScene{depth=q=>bed3(q)};bed3=_=>5f;cat3=both1;
        foreach(var (id,y) in new[]{("a",0f),("b",300f)})scene3.sections.Add(new MarinaSection{id=id,axis=new List<Vector2>{new(0,y),new(60,y)},width=2.5f,water=10});
        panel3=new MarinaPanel(scene3,()=>cat3);
        foreach(var c in new[]{"on","fill:60","select:b","on","fill:50","lie:along","select:a"})panel3.Command(c);
        Reset();
    }
    BoatPlan Plan1()=>BoatPlan.Make(BoatIntent.Apply,"me",book,scene3,panel3.Layout);
    string Tally(BoatPlan p){var n=new int[6];foreach(var s in p.steps)n[(int)s.act]++;return string.Join("/",n);}
    List<HeldBoat> Mine()=>book.FindAll(h=>h.owner=="me");
    // Built as laid out: every visible boat once, at its place, and a second apply has nothing to do.
    void Settle(string what){
        Do(Plan1());var again1=Plan1();Is(again1.Changes==0,what+" twice "+Tally(again1));
        var ids=again1.steps.ConvertAll(s=>s.id);
        Do(again1);Is(Tally(Plan1())==Tally(again1),what+" kept");
        foreach(var b in panel3.Layout.all)if(b.visible){
            var there=Mine().FindAll(h=>h.berth==b.key);var model=scene3.sections.Find(s=>s.id==b.branch).boats.types[b.type];
            Is(there.Count==1&&there[0].model==model.key&&(there[0].origin-b.origin).magnitude<.003f&&Math.Abs(there[0].height-10-model.lift)<.051f,what+" boat at "+b.key);
        }
    }
    void Exact(string what){Settle(what);Is(Mine().Count==panel3.Layout.Visible&&world.Count==Mine().Count+1,what+" nothing left over");}
    Open();var first1=Plan1();
    Is(first1.steps.TrueForAll(s=>s.act==BoatAct.Create&&s.id==0)&&first1.steps.Count==panel3.Layout.Visible&&first1.waiting.Count==0,"first apply creates");
    Exact("first");string built=string.Join(",",Mine().ConvertAll(h=>h.id));
    // Preview, cancel and a plan that is not there touch nothing.
    panel3.Command("fill:10");
    foreach(var intent in new[]{BoatIntent.Preview,BoatIntent.Cancel})Is(BoatPlan.Make(intent,"me",book,scene3,panel3.Layout).steps.Count==0,"no steps on "+intent);
    Is(BoatPlan.Make(BoatIntent.Apply,"me",book).steps.Count==0&&BoatPlan.Make(BoatIntent.Apply,"me",book,scene3).steps.Count==0,"no plan, no verdict");
    panel3.Command("fill:60");Is(Plan1().Changes==0&&string.Join(",",Mine().ConvertAll(h=>h.id))==built,"back to the old settings: nothing to do");
    // Filling, one branch at a time.
    string OfB()=>string.Join(",",Mine().FindAll(h=>h.branch=="b").ConvertAll(h=>h.id));string bIds=OfB();
    panel3.Command("fill:90");var more1=Plan1();Is(more1.steps.TrueForAll(s=>s.act==BoatAct.Keep||s.act==BoatAct.Create)&&more1.Changes>0,"more boats: the old ones stay");Exact("more");
    panel3.Command("fill:30");var less=Plan1();Is(less.steps.TrueForAll(s=>s.act==BoatAct.Keep||s.act==BoatAct.Remove)&&less.Changes>0,"fewer boats: only removals");Exact("fewer");
    Is(OfB()==bIds,"the other branch is not touched");
    // The water and the axis move the boats, they are not built anew.
    foreach(var s in scene3.sections)s.water=10.03f;Is(Plan1().Changes==0,"ripples");
    foreach(var s in scene3.sections)s.water=11;var rise1=Plan1();Is(rise1.steps.TrueForAll(s=>s.act==BoatAct.Move),"the water rises "+Tally(rise1));Do(rise1);Is(Plan1().Changes==0,"risen");foreach(var s in scene3.sections)s.water=10;Exact("water back");
    for(int i=0;i<2;i++)scene3.sections[0].axis[i]+=new Vector2(0,2);panel3.Touch();
    var shift=Plan1();Is(shift.steps.TrueForAll(s=>s.act==(s.branch=="a"?BoatAct.Move:BoatAct.Keep)),"a moved branch "+Tally(shift));Exact("moved");
    // A model dropped or taken anew.
    panel3.Command("fill:100");Exact("full");
    panel3.Command("type:"+m1.id);var swap=Plan1();Is(swap.steps.Exists(s=>s.act==BoatAct.Replace||s.act==BoatAct.Create)&&swap.steps.TrueForAll(s=>s.act==BoatAct.Remove||s.model.key==m0.id||s.branch=="b"),"a model is dropped");Exact("dropped model");
    panel3.Command("type:"+m1.id);Exact("model picked again");
    // The draw off: some boats change their model in place.
    panel3.Command("random");var redraw=Plan1();Is(redraw.steps.Exists(s=>s.act==BoatAct.Replace)&&redraw.steps.TrueForAll(s=>s.act==BoatAct.Replace||s.act==BoatAct.Keep),"changed models are replaced in place "+Tally(redraw));Exact("redraw");
    // The package goes: objects and choice stay. The game loses the objects: they wait, and come back with the package.
    string full3=string.Join(",",Mine().ConvertAll(h=>h.id));
    cat3=some;var lost1=Plan1();Is(lost1.Changes==0&&lost1.steps.Exists(s=>s.wait==BoatWait.Model)&&lost1.waiting.Count==0,"package gone");
    Is(scene3.sections.TrueForAll(s=>s.boats.types.Exists(t=>t.key==m1.id)),"the choice stays");
    cat3=both1;Is(Plan1().Changes==0&&string.Join(",",Mine().ConvertAll(h=>h.id))==full3,"package back");
    cat3=some;for(int i=0;i<book.Count;i++)if(book[i].owner=="me"&&book[i].model==m1.id){var h=book[i];h.alive=false;book[i]=h;world.Remove(h.id);}
    int goneN=Mine().FindAll(h=>!h.alive).Count;var bare3=Plan1();
    Is(goneN>0&&bare3.steps.FindAll(s=>s.act==BoatAct.Forget).Count==goneN&&bare3.Changes==goneN&&bare3.waiting.Count==goneN&&bare3.waiting.TrueForAll(s=>s.wait==BoatWait.Model&&s.model.key==m1.id&&s.id==0),"lost objects wait for the package");
    Do(bare3);Is(Plan1().Changes==0,"waiting is not a change");
    cat3=both1;var home3=Plan1();Is(home3.steps.FindAll(s=>s.act==BoatAct.Create).Count==goneN&&home3.Changes==goneN,"the package brings back what was lost");Exact("restored");
    // The depth is not known for a while: nothing is removed, replaced or created, on any place.
    foreach(var unknown in new Func<Vector2,float?>[]{_=>null,q=>q.x<30?null:5f,q=>q.x>50?null:5f}){
        Open();Exact("before the depth goes");string was3=string.Join(",",Mine().ConvertAll(h=>h.id));
        bed3=unknown;scene3.depthReady=false;scene3.depthVersion++;
        var blind=Plan1();Is(blind.Changes==0&&blind.steps.Count==Mine().Count&&blind.steps.Exists(s=>s.wait==BoatWait.Depth),"depth unknown for a while "+Tally(blind));
        panel3.Command("fill:80");Is(Plan1().Changes==0,"more boats wait for the depth");
        panel3.Command("fill:60");bed3=_=>5f;scene3.depthReady=true;scene3.depthVersion++;
        Is(Plan1().Changes==0&&string.Join(",",Mine().ConvertAll(h=>h.id))==was3,"the depth is back");
    }
    // What the player takes away goes, known depth or not.
    foreach(var (c,remain) in new[]{("on",0),("fill:0",0),("size:small",-1),("side:left",-1)}){
        Open();Settle("before "+c);int total1=Mine().FindAll(h=>h.branch=="a").Count;bed3=_=>null;scene3.depthReady=false;scene3.depthVersion++;
        panel3.Command(c);var cut1=Plan1();Is(cut1.steps.TrueForAll(s=>s.act==BoatAct.Keep||s.act==BoatAct.Remove&&s.branch=="a")&&cut1.Changes>0,"taken away without a depth "+c);Do(cut1);
        var rest1=Mine().FindAll(h=>h.branch=="a");Is(remain==0?rest1.Count==0:rest1.Count<total1&&rest1.TrueForAll(h=>c=="size:small"?h.model==m1.id:h.berth.Contains("/L/")),"left after "+c+" "+rest1.Count);
    }
    // Measured, and part of it stays unknown, as at the edge of a map: boats there stay, the rest follows the settings.
    Open();panel3.Command("fill:100");Exact("before the edge");bed3=q=>q.x>40&&q.y<100?null:5f;scene3.depthVersion++;
    var edge1=Plan1();Is(edge1.steps.Exists(s=>s.wait==BoatWait.Depth)&&edge1.Changes==0,"boats at the edge stay "+Tally(edge1));
    panel3.Command("fill:20");Is(Plan1().steps.Exists(s=>s.act==BoatAct.Remove)&&Plan1().steps.TrueForAll(s=>s.act!=BoatAct.Remove||world[s.id].origin.x<43),"known places follow the settings");
    // A shoal that has been measured is a verdict.
    Open();panel3.Command("fill:100");Exact("before the shoal");bed3=q=>q.x<20?.2f:5f;scene3.depthVersion++;Is(Plan1().steps.FindAll(s=>s.act==BoatAct.Remove).Count>0,"a shoal takes boats");Exact("shoal");
    // Only the held type lacks the depth, a shorter one would fit: no exchange on half the knowledge.
    Open();foreach(var c in new[]{"fill:100","size:small"})panel3.Command(c);Exact("long boats");panel3.Command("size:small");
    bed3=q=>q.y>9?null:5f;scene3.depthVersion++;
    var half3=Plan1();Is(panel3.Layout.all.Exists(b=>b.branch=="a"&&b.Open&&b.unsure.Count>0&&Mine().Exists(h=>h.berth==b.key))&&!half3.steps.Exists(s=>s.act==BoatAct.Replace&&s.berth.StartsWith("a/0/L")),"no exchange for want of depth");
    // No water level: boats stay at their height, new ones wait.
    Open();foreach(var s in scene3.sections)s.water=null;var dry3=Plan1();Is(dry3.steps.Count==0&&dry3.waiting.Count==panel3.Layout.Visible&&dry3.waiting.TrueForAll(s=>s.wait==BoatWait.Water),"no water, no boats yet");
    foreach(var s in scene3.sections)s.water=10;Exact("water known");foreach(var s in scene3.sections)s.water=null;Is(Plan1().Changes==0,"the water level is lost");
    // The axis moves while the water or the package is away: nothing follows it onto a stale height, and nothing is put onto what stays.
    void Slide(float by){for(int i=0;i<2;i++)scene3.sections[0].axis[i]+=new Vector2(by,0);panel3.Touch();}
    foreach(float? sea1 in new float?[]{null,float.NaN,float.PositiveInfinity,float.NegativeInfinity}){
        Open();panel3.Command("fill:100");Exact("before the water goes");string ids3=string.Join(",",Mine().ConvertAll(h=>h.id+":"+h.origin+h.height));
        foreach(var s in scene3.sections)s.water=sea1;Slide(2.5f);var p=Plan1();
        Is(p.Changes==0&&p.steps.TrueForAll(s=>s.wait==BoatWait.Water&&Math.Abs(s.height)<100)&&p.waiting.Count==0,"no water, no move "+sea1+" "+Tally(p));
        // Exchanges wait as well, and what the player takes away still goes.
        panel3.Command("random");p=Plan1();Is(p.Changes==0&&p.steps.TrueForAll(s=>s.wait==BoatWait.Water),"no water, no exchange "+Tally(p));panel3.Command("random");
        Do(Plan1());Is(string.Join(",",Mine().ConvertAll(h=>h.id+":"+h.origin+h.height))==ids3,"nothing has changed without water");
        panel3.Command("type:"+m1.id);p=Plan1();Is(p.steps.TrueForAll(s=>s.act==BoatAct.Remove?world[s.id].model==m1.id&&s.branch=="a":s.act==BoatAct.Keep)&&p.Changes>0,"a dropped type goes without water");panel3.Command("type:"+m1.id);
        panel3.Command("side:left");p=Plan1();Is(p.steps.TrueForAll(s=>(s.act==BoatAct.Remove)==(s.branch=="a"&&s.berth.Contains("/R/")))&&p.Changes>0,"a dropped side goes without water");panel3.Command("side:both");
        foreach(var s in scene3.sections)s.water=10;p=Plan1();Is(p.steps.TrueForAll(s=>s.act==(s.branch=="a"?BoatAct.Move:BoatAct.Keep)),"the water is back, the boats follow "+Tally(p));Exact("water back after a move");
    }
    {
        Open();panel3.Command("fill:100");Exact("before the package goes");cat3=some;Slide(4);var p=Plan1();
        Is(p.steps.TrueForAll(s=>s.act==BoatAct.Keep||world[s.id].model==m0.id&&s.act==BoatAct.Move)&&p.steps.Exists(s=>s.wait==BoatWait.Model&&s.branch=="a"),"a boat without a model stays where it is "+Tally(p));
        Is(p.steps.Exists(s=>s.wait==BoatWait.Room),"the others give way to it");Do(p);Is(Plan1().Changes==0,"settled without the package");
        cat3=both1;Is(Plan1().steps.Exists(s=>s.act==BoatAct.Move),"the package is back, the boats follow");Exact("package back after a move");
        // The draw asks for a model that is gone: the boat that is there stays until it can be exchanged.
        cat3=some;panel3.Command("random");p=Plan1();Is(p.steps.Exists(s=>s.wait==BoatWait.Model&&s.model.key==m0.id)&&!p.steps.Exists(s=>s.act==BoatAct.Remove),"no exchange for a missing model");Do(p);Is(Plan1().Changes==0,"the exchange waits");
        cat3=both1;Exact("exchanged");
        var bad=Mine()[0];int at4=book.IndexOf(bad);bad.height=float.NaN;book[at4]=bad;world[bad.id]=bad;Is(Plan1().Changes==1&&Plan1().steps.Exists(s=>s.act==BoatAct.Move&&s.id==bad.id&&s.height<100),"a broken height is mended");Exact("mended");
    }
    foreach(bool sounded in new[]{true,false}){
        // One branch has lost its water and stays, the other one is laid where the boats of the first still are.
        Open();panel3.Command("fill:100");Exact("before one branch goes dry");
        void Shift(int k,float by){for(int i=0;i<2;i++)scene3.sections[k].axis[i]+=new Vector2(0,by);panel3.Touch();}
        scene3.sections[0].water=null;scene3.depthReady=sounded;Shift(0,600);Shift(1,-300);var p=Plan1();
        Is(p.steps.TrueForAll(s=>s.branch!="a"||s.act==BoatAct.Keep&&s.wait!=BoatWait.None)&&p.steps.Exists(s=>s.branch=="b"&&s.wait==BoatWait.Room),"the wet branch gives way to the dry one "+Tally(p));Do(p);Is(Plan1().Changes==0,"one dry branch settled");
        // Boats that are there follow the axis while the depth is still being measured.
        scene3.sections[0].water=10;p=Plan1();Is(p.steps.TrueForAll(s=>s.act==BoatAct.Move||s.branch=="b"&&s.act==BoatAct.Keep&&s.wait==BoatWait.None)&&p.steps.Exists(s=>s.act==BoatAct.Move&&s.branch=="a"),"the dry branch is wet again "+Tally(p));
        scene3.depthReady=true;Exact("both branches wet");
    }
    // Twins, one object under two records, dead objects, a record of a foreign object, no object at all.
    Open();Exact("before the twins");var model3=Mine()[0];int clean=Mine().Count;
    var twin3=model3;twin3.id=9001;twin3.origin+=new Vector2(1,0);world[9001]=twin3;book.Insert(0,twin3);
    var odd3=model3;odd3.id=9002;odd3.model=odd3.model==m0.id?m1.id:m0.id;world[9002]=odd3;book.Insert(0,odd3);
    var tw=Plan1();Is(tw.Changes==2&&tw.steps.FindAll(s=>s.act==BoatAct.Remove).ConvertAll(s=>s.id) is {Count:2} drop3&&drop3.Contains(9001)&&drop3.Contains(9002),"of twins the right one stays "+Tally(tw));Exact("twins");
    book.Add(model3);var dup3=Plan1();Is(dup3.Changes==1&&dup3.steps.Exists(s=>s.act==BoatAct.Forget&&s.id==model3.id)&&dup3.steps.Exists(s=>s.act==BoatAct.Keep&&s.id==model3.id)&&!dup3.steps.Exists(s=>s.act==BoatAct.Remove),"one object, two records");Do(dup3);Exact("records");
    var stolen=model3;stolen.id=7;book.Add(stolen);var st=Plan1();Is(st.steps.FindAll(s=>s.id==7).TrueForAll(s=>s.act==BoatAct.Forget)&&st.Changes==1,"a foreign object under our record");Do(st);
    var nil=model3;nil.id=0;book.Add(nil);nil.berth=null;book.Add(nil);Is(Tally(Plan1())==clean+"/2/0/0/0/0","records without an object");Do(Plan1());Exact("clean");
    {var dead=Mine()[0];book.Remove(dead);world.Remove(dead.id);dead.alive=false;book.Add(dead);var p=Plan1();Is(p.Changes==2&&p.steps.Exists(s=>s.act==BoatAct.Create&&s.berth==dead.berth),"a demolished boat is built again");Exact("demolished");}
    Is(book.Count==clean+1&&BoatPlan.Make(BoatIntent.Apply,"me",null,scene3,panel3.Layout).steps.Count==panel3.Layout.Visible,"no records yet");
    {
        // Turned on the spot, and a record that names another branch than its place does.
        int at3=book.FindIndex(h=>h.owner=="me");var h3=book[at3];h3.forward=-h3.forward;book[at3]=h3;world[h3.id]=h3;var p=Plan1();Is(p.Changes==1&&p.steps.Exists(s=>s.act==BoatAct.Move&&s.id==h3.id),"turned on the spot");Exact("turned");
        h3=book.Find(h=>h.owner=="me");book.Remove(h3);h3.branch=h3.branch=="a"?"b":"a";book.Add(h3);world[h3.id]=h3;p=Plan1();Is(p.steps.Exists(s=>s.act==BoatAct.Remove&&s.id==h3.id),"a record at odds with itself");Exact("at odds");
    }
    // A branch is removed, then the whole pier.
    scene3.sections.RemoveAt(1);panel3.Touch();var axe=Plan1();Is(axe.steps.TrueForAll(s=>s.act==(s.branch=="b"?BoatAct.Remove:BoatAct.Keep))&&axe.Changes>0,"a removed branch");Exact("branch");
    var off=BoatPlan.Make(BoatIntent.RemoveOwner,"me",book);Is(off.steps.Count==Mine().Count&&off.steps.TrueForAll(s=>s.act==BoatAct.Remove),"the pier is removed");Do(off);Is(world.Count==1&&book.Count==1,"only the foreign boat is left");
    // Restored from records in any order: the same steps.
    Open();Settle("before the shuffle");var order3=new System.Random(4);panel3.Command("fill:35");panel3.Command("random");string Steps(BoatPlan p)=>string.Join(";",p.steps.ConvertAll(s=>s.act+s.berth+s.id));string plan3=Steps(Plan1());
    for(int turn=0;turn<30;turn++){for(int i=book.Count-1;i>0;i--){int j=order3.Next(i+1);(book[i],book[j])=(book[j],book[i]);}Is(Steps(Plan1())==plan3,"order of records");}
    Is(Plan1().steps is var sorted&&sorted.FindLastIndex(s=>s.act==BoatAct.Remove)<sorted.FindIndex(s=>s.act>=BoatAct.Move),"removals first");
    // Nothing is put onto a boat that only stays for want of data. A long play of changes, facing branches included.
    int acts=0,held3=0,rooms=0,parched=0;
    List<Vector2> Shape(HeldBoat h){
        var s=h.model==m0.id?m0:m1;var r=new Vector2(h.forward.y,-h.forward.x);Vector2 W(float x,float z)=>h.origin+r*x+h.forward*z;
        return new List<Vector2>{W(s.min.x,s.min.z),W(s.max.x,s.min.z),W(s.max.x,s.max.z),W(s.min.x,s.max.z)};
    }
    for(int game=0;game<25;game++){
        Open();var roll=new System.Random(game);foreach(int k in new[]{0,1})scene3.sections[1].axis[k]=new Vector2(k*60,16+game%9);panel3.Touch();
        for(int move=0;move<16;move++){
            string[] cs={"fill:"+roll.Next(101),"side:left","side:both","side:right","lie:along","lie:end","random","size:small","size:medium","interval:"+roll.Next(5),"on","select:a","select:b"};
            panel3.Command(cs[roll.Next(cs.Length)]);
            int sea=roll.Next(4);float cut3=roll.Next(60);
            bed3=sea==0?_=>5f:sea==1?q=>q.x>cut3?null:5f:sea==2?q=>q.x<cut3?1.5f:5f:_=>null;scene3.depthReady=roll.Next(3)>0;scene3.depthVersion++;cat3=roll.Next(4)==0?some:both1;
            foreach(var s in scene3.sections)s.water=new float?[]{10,10,10.5f,null,float.NaN}[roll.Next(5)];
            if(roll.Next(3)==0){foreach(int k in new[]{0,1})scene3.sections[0].axis[k]=new Vector2(k*60+roll.Next(7),0);panel3.Touch();}
            var p=Plan1();acts+=p.Changes;parched+=p.steps.FindAll(s=>s.wait==BoatWait.Water).Count;held3+=p.steps.FindAll(s=>s.wait==BoatWait.Depth).Count;rooms+=p.steps.FindAll(s=>s.wait==BoatWait.Room).Count+p.waiting.FindAll(s=>s.wait==BoatWait.Room).Count;
            Do(p);Is(Plan1().Changes==0,"game "+game+" move "+move+" settles "+Tally(Plan1()));
            var shapes3=Mine().ConvertAll(Shape);
            for(int i=0;i<shapes3.Count;i++)for(int j=0;j<i;j++)Is(!Join.InteriorsOverlap(shapes3[i],shapes3[j]),"game "+game+" move "+move+" boats collide");
            Is(new HashSet<string>(Mine().ConvertAll(h=>h.berth)).Count==Mine().Count,"one boat a place");
        }
        bed3=_=>5f;scene3.depthReady=true;scene3.depthVersion++;cat3=both1;foreach(var s in scene3.sections)s.water=10;Exact("game "+game+" ends");
    }
    Is(acts>500&&held3>200&&rooms>0&&parched>200,"the games say something "+acts+" "+held3+" "+rooms);
    Console.WriteLine($"PASS boat plan: 25 games of 16 moves, {acts} changes, {held3} boats held for want of depth, {parched} for water, {rooms} for room, foreign boat untouched");

    // The whole chain: catalog, two branches on the panel, preview, plan, pretended world. Then the package goes,
    // the pier is opened again from what was kept in memory, and the package comes back.
    int matched=0,reopened=0,passages5=0;
    var game5=Boat3("PropBoat01",26,7.4f,2.6f);var catalogs=new Dictionary<string,BoatCatalog>{
        ["all"]=BoatCatalog.Build(new[]{m0,m1,game5}),["part"]=BoatCatalog.Build(new[]{m0,game5}),["none"]=BoatCatalog.Build(new[]{game5})};
    BoatSource stray5=m1,grown5=m1;stray5.id="OtherPrefab:"+m1.name;grown5.max.z+=1;
    catalogs["namesake"]=BoatCatalog.Build(new[]{m0,stray5,game5});catalogs["grown"]=BoatCatalog.Build(new[]{m0,grown5,game5});
    // Compared as numbers, for the objects may be a rounding away from the drawing.
    bool Near5(Vector2 a,Vector2 c)=>(a-c).magnitude<.003f;
    string Places()=>string.Join(";",panel3.Layout.all.ConvertAll(b=>b.key+(b.type<0?"-":scene3.sections.Find(s=>s.id==b.branch).boats.types[b.type].key)+b.filled+b.origin+b.forward));
    string Objects(){var all=Mine();all.Sort((x,y)=>x.id.CompareTo(y.id));return string.Join(";",all.ConvertAll(h=>h.id+h.berth+h.model+h.origin+h.forward+h.height));}
    // Every outline of the preview against the object at that place, and every object against the outlines.
    // kept: objects of a model that is gone are still there under the outlines of the missing boats.
    void Same(string what,bool kept){
        var mine=Mine();int drawn5=0;
        Is(new HashSet<string>(mine.ConvertAll(h=>h.berth)).Count==mine.Count&&new HashSet<long>(mine.ConvertAll(h=>h.id)).Count==mine.Count&&world.Count==mine.Count+1,what+": one object and one record a place");
        foreach(var m in panel3.Marks){
            if(m.berth==null)continue;
            var there=mine.FindAll(h=>h.berth==m.berth.key);
            if(m.kind==MarkKind.Free||m.kind==MarkKind.Missing&&!kept){Is(there.Count==0,what+": an object at an empty place "+m.berth.key);continue;}
            Is(there.Count==1&&there[0].branch==m.section.id,what+": no object at "+m.berth.key);var h=there[0];
            var type=m.section.boats.types[m.berth.type];
            Is(h.model==type.key&&world[h.id].Equals(h)&&Near5(h.origin,m.berth.origin)&&Near5(h.forward,m.berth.forward)&&Math.Abs(h.height-m.section.water.Value-type.lift)<.051f,what+": not as drawn "+m.berth.key);
            var body=Shape(h);Is(body.TrueForAll(q=>m.points.Exists(c=>Near5(c,q)))&&m.points.TrueForAll(q=>body.Exists(c=>Near5(c,q))),what+": the hull is not the outline "+m.berth.key);
            drawn5++;
        }
        Is(drawn5==mine.Count,what+": objects without an outline");matched+=drawn5;
        var bodies=mine.ConvertAll(Shape);
        for(int i=0;i<bodies.Count;i++){
            for(int j=0;j<i;j++)Is(!Join.InteriorsOverlap(bodies[i],bodies[j]),what+": boats collide");
            foreach(var zone in scene3.zones)Is(!Join.InteriorsOverlap(bodies[i],zone),what+": a boat in a passage");
            Is(!Join.InteriorsOverlap(bodies[i],covePier)&&bodies[i].TrueForAll(q=>q.x>-1),what+": a boat in the pier");
            foreach(var c in bodies[i])Is(CoveBed(c,0)>1,what+": a boat aground");
        }
    }
    // The flights of the harbour close no place, so another passage leaves the first branch half way.
    MarinaScene Pier5(){var s=Cove(q=>CoveBed(q,0));s.zones.Add(new List<Vector2>{new(18,1.25f),new(20,1.25f),new(20,8),new(18,8)});return s;}
    // The parameters as plain values, nothing of the old scene or catalog among them. Not a save format, that is M1.
    Func<MarinaScene> Keep5(){
        var rows=scene3.sections.ConvertAll(s=>(s.id,s.boats.on,s.boats.started,s.boats.sides,s.boats.alongside,s.boats.random,s.boats.interval,s.boats.fill,s.boats.seed,
            types:s.boats.types.ConvertAll(m=>new BoatSource{id=m.key,name=m.name,order=m.order,min=m.min,max=m.max,floating=m.floating,lift=m.lift})));
        return ()=>{
            var s=Pier5();s.sections.Reverse();
            foreach(var r in rows){var part=s.sections.Find(o=>o.id==r.id);part.water=10;
                part.boats=new MarinaSettings{on=r.on,started=r.started,sides=r.sides,alongside=r.alongside,random=r.random,interval=r.interval,fill=r.fill,seed=r.seed,types=r.types.ConvertAll(BoatCatalog.Restore)};}
            return s;
        };
    }
    foreach(var setting in new[]{"","lie:along","random","side:left","fill:100","interval:0"})foreach(var without in new[]{"part","none"})foreach(bool lose in new[]{false,true}){
        string at5=$"chain '{setting}' {without} {(lose?"lost":"kept")}";
        // Two branches with settings of their own, through the panel alone.
        Reset();cat3=catalogs["all"];scene3=Pier5();foreach(var s in scene3.sections)s.water=10;panel3=new MarinaPanel(scene3,()=>cat3);
        foreach(var c in new[]{"on","fill:80","select:b","on","lie:along","side:left","fill:60","select:a",setting})if(c!="")panel3.Command(c);
        Is(BoatPlan.Make(BoatIntent.Preview,"me",book,scene3,panel3.Layout).steps.Count==0&&world.Count==1,at5+": the preview builds nothing");
        string places5=Places();passages5+=panel3.Layout.all.FindAll(b=>b.issue==BerthIssue.Passage).Count;Do(Plan1());panel3.Apply();
        Same(at5,false);Is(Mine().Exists(h=>h.branch=="a")&&Mine().Exists(h=>h.branch=="b")&&Mine().Exists(h=>h.model==m0.id)&&Mine().Exists(h=>h.model==m1.id)&&!Mine().Exists(h=>h.model==game5.id),at5+": both branches, both models, no large boats");
        Is(Plan1().Changes==0,at5+": a second apply");string built5=Objects();var reopen=Keep5();
        void Again(string cat,bool sounded=true,bool wet=true){
            cat3=catalogs[cat];scene3=reopen();panel3=new MarinaPanel(scene3,()=>cat3);
            if(!sounded){scene3.depthReady=false;scene3.depth=_=>null;}if(!wet)foreach(var s in scene3.sections)s.water=null;
            reopened++;
        }
        // The package goes while the panel is open, and the pier is opened again without it.
        cat3=catalogs[without];Is(Plan1().Changes==0&&Places()==places5,at5+": the package goes");Same(at5+" gone",true);
        Again(without);Is(Places()==places5,at5+": opened without the package, other places");
        panel3.Command("select:a");Is(Array.FindAll(panel3.State().boats,b=>b.picked&&b.state=="missing").Length==(without=="part"?1:2),at5+": the panel shows the picked models as missing");
        // Off and on again without the package: the choice is the kept one, nothing is picked anew.
        panel3.Command("on");panel3.Command("on");Is(Places()==places5,at5+": off and on");panel3.Command("fill:5");panel3.Cancel();Is(Places()==places5,at5+": cancel");
        if(lose){
            for(int i=0;i<book.Count;i++)if(book[i].owner=="me"&&cat3.Find(book[i].model)==null){var h=book[i];h.alive=false;book[i]=h;world.Remove(h.id);}
            int gone5=Mine().FindAll(h=>!h.alive).Count;var p=Plan1();Is(gone5>0&&p.Changes==gone5&&p.waiting.Count==gone5&&p.steps.TrueForAll(s=>s.act==BoatAct.Forget||s.act==BoatAct.Keep),at5+": lost objects are only forgotten "+Tally(p));Do(p);
        }
        Is(Plan1().Changes==0,at5+": nothing to do without the package");Same(at5+" reopened",!lose);
        string bare5=Objects();
        // A namesake and a model of other measures are not the boat that was picked.
        foreach(var wrong in new[]{"namesake","grown"})if(without=="part"){
            Again(wrong);var p=Plan1();Is(p.Changes==0&&Places()==places5&&Objects()==bare5,at5+": "+wrong+" stands in "+Tally(p));Same(at5+" "+wrong,!lose);
        }
        // Back with the package. First nothing is measured yet, as right after loading.
        foreach(var (sounded,wet) in new[]{(false,false),(false,true),(true,false)}){
            Again("all",sounded,wet);var early=Plan1();Is(early.Changes==0&&(!lose||early.waiting.Count>0||!sounded),at5+$": opened with depth {sounded} and water {wet} "+Tally(early));
        }
        Again("all");Is(Places()==places5,at5+": the package is back, other places");var back5=Plan1();
        Is(lose?back5.Changes>0&&back5.steps.TrueForAll(s=>s.act==BoatAct.Create||s.act==BoatAct.Keep):back5.Changes==0,at5+": the package is back "+Tally(back5));
        Do(back5);Same(at5+" back",false);Is(lose||Objects()==built5,at5+": the same objects");Is(Plan1().Changes==0,at5+": settled");
        Again("all");Is(Plan1().Changes==0,at5+": opened once more");
        Do(BoatPlan.Make(BoatIntent.RemoveOwner,"me",book));Is(world.Count==1&&book.Count==1,at5+": removed with the pier");
    }
    Is(passages5>0,"the chain has a passage in the way");
    Console.WriteLine($"PASS marina chain: 24 runs with two branches, {matched} boats as drawn, {reopened} openings from memory, {passages5} places left to passages, package gone and back, objects kept or lost");
}

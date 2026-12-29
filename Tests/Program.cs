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

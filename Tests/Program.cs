using System;
using System.Collections.Generic;
using UnityEngine;
using PierBuilder;
// `dotnet run --project Tests -- pontoon` runs only the newest part, all of them run without it.
if(args.Length>0&&args[0]=="boat-waterline"){BoatWaterlineCheck.Run();return;}
if(args.Length>0&&args[0]=="pontoon"){PontoonRest.Run();return;}
if(args.Length>0&&args[0]=="boards"){TurnBoardsCheck.Run();return;}
if(args.Length>0&&args[0]=="lengths"){BoardRunCheck.Run();return;}
if(args.Length>0&&args[0]=="parts"){PartSeatCheck.Run();return;}
if(args.Length>0&&args[0]=="wood"){PlankCutCheck.Run();return;}
if(args.Length>0&&args[0]=="words"){WordsCheck.Run();return;}
if(args.Length>0&&args[0]=="rails"){SideRailCheck.Run();return;}
if(args.Length>0&&args[0]=="bend"){PathBendCheck.Run();return;}
WordsCheck.Run();
BoatWaterlineCheck.Run();
PathBendCheck.Run();
PartSeatCheck.Run();
PlankCutCheck.Run();
BoardRunCheck.Run();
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
{
    // A point on an edge keeps its angle: straight, slanted and curved edges, a new point and a moved one.
    void Holds(bool ok,string what){if(!ok)throw new Exception("Angle on an edge: "+what);}
    Snap.Nearest Straight(Vector2 a,Vector2 way)=>(Vector2 q,out Vector2 at,out Vector2 axis)=>{axis=way.normalized;at=a+axis*Vector2.Dot(q-a,axis);return true;};
    Snap.Nearest Round(Vector2 o,float r)=>(Vector2 q,out Vector2 at,out Vector2 axis)=>{var d=(q-o).normalized;at=o+d*r;axis=new Vector2(-d.y,d.x);return true;};
    var drawn=new List<Vector2>{new(20,20),new(0,20),new(0,0)};
    foreach(var (edge,name) in new[]{(Straight(new(20,0),new(0,1)),"straight"),(Straight(new(20,0),new(.4f,1)),"slanted"),(Round(new(60,5),40),"curved")})
    foreach(float off in new[]{-2.5f,-1,-.2f,.3f,1.2f,2.5f}){
        edge(new Vector2(20,off),out var near,out _);var raw=near+new Vector2(.4f,0);edge(raw,out near,out var way);
        var angles=Snap.Angles(drawn,3,raw,true,true);Holds(angles.Exists(o=>o.corner==2),name+" sees the angle "+off);
        var (from,dir)=angles.Find(o=>o.corner==2);
        Holds(Snap.Meet(drawn[from],dir,raw,near,way,edge,out var hit)&&Math.Abs(hit.y)<.001f,name+" keeps the angle "+off+" "+hit);
        edge(hit,out var on,out _);Holds((on-hit).magnitude<.05f,name+" stays on the edge "+off);
    }
    Holds(Snap.Angles(drawn,3,new(17,8),true,true).Count==0,"free between the angles");
    Holds(Snap.Angles(drawn,3,new(20,0),false,false).Count==0,"nothing when both are off");
    Holds(Snap.Angles(drawn,3,new(20.5f,9),true,false).Exists(o=>o.corner==0),"the first point holds its angle too");
    var ringed=new List<Vector2>{new(20,20),new(0,20),new(0,0),new(20,3)};
    Holds(Snap.Angles(ringed,3,new(20,1),true,true).Exists(o=>o.corner==2&&Math.Abs(o.dir.y)<.001f),"a moved point");
    // The edge ends before the angle, or runs along it: the point stays where the edge holds it.
    Snap.Nearest shortEdge=(Vector2 q,out Vector2 at,out Vector2 axis)=>{axis=new(0,1);at=new(20,Math.Max(1,q.y));return true;};
    Holds(!Snap.Meet(new(0,0),new(1,0),new(20,1.4f),new(20,1.4f),new(0,1),shortEdge,out _),"past the end of the edge");
    Holds(!Snap.Meet(new(0,0),new(1,0),new(20,.5f),new(20,.5f),new(1,0),Straight(new(0,.5f),new(1,0)),out _),"along the edge");
}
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
{
    // Two decks side by side: the second one starts where the first one ends.
    var rings13=new List<List<Vector2>>{new(){new(0,0),new(10,0),new(10,10),new(0,10)},new(){new(10,0),new(30,0),new(30,10),new(10,10)}};
    var screen13=new Vector3[EdgePick.Limit];
    int Over13(float x,float y,int first,out int r,out int s,out Vector2 q)=>
        EdgePick.Over(rings13.Count,k=>rings13[k],(k,p)=>new Vector3(p.x*20,p.y*20,10),screen13,first,new(x*20,y*20),false,out r,out s,out q);
    foreach(int first in new[]{0,1}){
        if(Over13(10,5,first,out int r13,out int s13,out var q13)>=0||r13!=first||s13!=(first==0?2:4)||(q13-new Vector2(10,5)).magnitude>.001f)throw new Exception("shared edge goes to the chosen contour");
        if(Over13(10,0,first,out r13,out s13,out _)!=(first==0?1:0)||r13!=first||s13!=-1)throw new Exception("shared corner goes to the chosen contour");
    }
    if(Over13(20,0,0,out int far13,out int slot13,out _)!=-1||far13!=1||slot13!=1)throw new Exception("edge of the other contour");
    if(Over13(30,10,0,out far13,out _,out _)!=2||far13!=1)throw new Exception("corner of the other contour");
    if(Over13(20,5,0,out far13,out slot13,out _)!=-1||far13!=-1||slot13!=-1)throw new Exception("inside a deck there is no point");
    if(Over13(20,0,5,out far13,out _,out _)!=-1||far13!=1)throw new Exception("no contour chosen");
    foreach(bool path13 in new[]{false,true})foreach(bool on13 in new[]{false,true})foreach(int ready13 in new[]{0,1,3})foreach(int open13 in new[]{0,1,4})foreach(bool add13 in new[]{false,true}){
        var step13=ContourSteps.Of(on13,path13,ready13,open13,add13);
        var want13=!on13||path13?ContourStep.Off:ready13>0&&open13==0&&!add13?ContourStep.Points:ContourStep.Draw;
        if(step13!=want13)throw new Exception("contour step "+step13);
    }
    Console.WriteLine("PASS points of ready contours and a new contour are told apart, the chosen one owns a shared border");
}
{
    // Every entrance has its own way and width. Without them it takes those of the contour, as in older saves.
    var deck13=new Style{rim=0,rail=true,entryWidth=4,climb=2,entries=new List<Opening>{new Opening{edge=0,t=.2f},new Opening{edge=0,t=.7f,width=2,way=2},new Opening{edge=2,t=.5f}}};
    var doors13=deck13.entries;
    if(deck13.DoorWay(doors13[0])!=Way.Ramp||deck13.DoorWay(doors13[1])!=Way.Steps||deck13.DoorWidth(doors13[0])!=4||deck13.DoorWidth(doors13[1])!=2)throw new Exception("own and common settings");
    var gaps13=RailPath.Intervals(deck13,0,20);
    if(gaps13.Count!=3||Math.Abs(gaps13[0].y-2)>.001f||Math.Abs(gaps13[1].x-6)>.001f||Math.Abs(gaps13[1].y-13)>.001f||Math.Abs(gaps13[2].x-15)>.001f)throw new Exception("rails leave each entrance its own width");
    if(deck13.Hit(0,.7f,20)!=1||deck13.Hit(0,.76f,20)!=-1||deck13.Hit(0,.28f,20)!=0)throw new Exception("hit by own width");
    if(deck13.Overlaps(0,20)||!deck13.Overlaps(0,5))throw new Exception("overlap by own widths");
    deck13.Settle();deck13.climb=1;deck13.entryWidth=8;
    if(deck13.DoorWay(doors13[0])!=Way.Ramp||deck13.DoorWidth(doors13[0])!=4||deck13.DoorWay(doors13[1])!=Way.Steps)throw new Exception("values for new entrances leave the old ones alone");
    var fresh13=deck13.NewDoor(1,.5f);
    if(deck13.DoorWay(fresh13)!=Way.Steps||deck13.DoorWidth(fresh13)!=8)throw new Exception("a new entrance takes the values of the tool panel");
    var copy13=deck13.Copy();
    if(copy13.entries[1].width!=2||copy13.entries[1].way!=2)throw new Exception("copy of an entrance");
    deck13.SplitEdge(1,.5f);
    if(deck13.entries.Count!=3||deck13.entries[1].width!=2||deck13.entries[1].way!=2)throw new Exception("a point in the edge keeps the settings");
    // Two sides of one deck over flat land, each with its own way down.
    var plan13=new Plan{height=3,parts=new List<Part>{new Part{points=new List<Vector2>{new(0,0),new(20,0),new(20,20),new(0,20)},
        style=new Style{rim=0,entries=new List<Opening>{new Opening{edge=0,t=.5f,way=2,width=2},new Opening{edge=2,t=.5f,way=3,width=3},new Opening{edge=1,t=.5f,way=1}}}}}};
    var land13=new Site{ground=_=>1f,dry=_=>true};
    var links13=Stairs.Of(plan13,land13,out var aims13);
    if(links13.Count!=3||Stairs.Kind(aims13[0])!="stairs"||Stairs.Kind(aims13[1])!="ramp"||Stairs.Kind(aims13[2])!="ramp"||aims13[0].width!=2||aims13[1].width!=3||aims13[2].width!=4)throw new Exception("ways of one contour "+links13.Count+string.Concat(aims13.ConvertAll(q=>" "+Stairs.Kind(q)+" "+q.width+" "+q.reason)));
    // A ramp from 2.4 m would be longer than 12 m: the mod itself takes steps, a ramp that was asked for goes on.
    Stairs.Of(plan13,new Site{ground=_=>.6f,dry=_=>true},out aims13);
    if(Stairs.Kind(aims13[1])!="ramp"||Stairs.Kind(aims13[2])!="stairs")throw new Exception("too long a ramp");
    if(Stairs.Kind(null)!="none"||Stairs.Kind(new Aim{kind=AimKind.Ground,reason="x"})!="none")throw new Exception("no way");
    Console.WriteLine("PASS every entrance keeps its own way and width, new ones take those of the tool panel");
}
{
    var pick13=new DoorPick();
    string Picked13(){string s="";for(int i=0;i<6;i++)if(pick13.Has(i))s+=i;return s;}
    void Want13(string want){if(Picked13()!=want)throw new Exception("chosen entrances "+Picked13()+" instead of "+want);}
    pick13.Click(1);Want13("1");pick13.Click(3);Want13("3");pick13.Click(3);Want13("");
    if(pick13.Many)throw new Exception("one at a time until the tick is set");
    pick13.Click(1);pick13.Switch();pick13.Click(3);pick13.Click(4);Want13("134");
    if(pick13.Targets(3).Count!=3||pick13.Targets(0).Count!=1||pick13.Targets(0)[0]!=0)throw new Exception("targets of a setting");
    pick13.Click(3);Want13("14");pick13.Drop(1);Want13("3");pick13.Click(5);pick13.Drop(0);Want13("24");
    pick13.Trim(4);Want13("2");pick13.Click(0);pick13.Switch();Want13("2");pick13.Click(0);Want13("0");
    Console.WriteLine("PASS several entrances are chosen at once and keep their numbers when one is removed");
}
{
    // A ladder is the last resort of an exit: never next to a way down, never higher than 2.5 m, never into something.
    Plan Deck13(float height,params Opening[] entries)=>new Plan{height=height,parts=new List<Part>{new Part{points=new List<Vector2>{new(0,0),new(20,0),new(20,20),new(0,20)},
        style=new Style{rim=0,entries=new List<Opening>(entries)}}}};
    var gate13=new Opening{edge=1,t=.5f,way=1};
    Site Sea13(float bed,float level=0)=>new Site{ground=_=>bed,dry=_=>false,water=_=>level};
    foreach(var (height,bed,stands,bottom) in new[]{(.15f,-5f,false,0f),(.16f,-5f,true,-.6f),(1f,-5f,true,-.6f),(2.5f,-5f,true,-.6f),(2.52f,-5f,false,0f),(1f,-.2f,true,-.3f)}){
        var links=Stairs.Of(Deck13(height,gate13),Sea13(bed),out var aims);var ladder=aims[0].ladder;
        if(links.Count!=0||ladder!=null!=stands||(Stairs.Kind(aims[0])=="ladder")!=stands||Ways.Of(links).Count!=(stands?1:0))throw new Exception("ladder over water at "+height+" "+aims[0].reason);
        if(!stands)continue;
        if(Math.Abs(ladder.bottom-bottom)>.001f||Math.Abs(ladder.drop-height)>.001f||aims[0].reason==null||aims[0].kind!=AimKind.None||aims[0].flight!=null)throw new Exception("foot of the ladder "+ladder.bottom);
        float lowest=9,highest=-9;int blocks=0;
        ladder.Build(item=>{
            blocks++;float twice=0;
            for(int i=0;i<item.top.Length;i++){
                var q=item.top[i];var r=item.top[(i+1)%item.top.Length];twice+=q.x*r.z-r.x*q.z;
                highest=Math.Max(highest,q.y);lowest=Math.Min(lowest,q.y-item.depth);
                if(q.x<20||q.x>20+Ladder.Deep||Math.Abs(q.z-10)>Ladder.Wide*.5f+.001f)throw new Exception("ladder leaves its place "+q);
            }
            if(twice>=0||item.depth<=0||item.kind!=Timber.Beam)throw new Exception("face of the ladder");
        });
        if(blocks<3||Math.Abs(lowest-ladder.bottom)>.001f||highest<height)throw new Exception("height of the ladder");
    }
    // Land: stairs where they fit. Where a wall stands three metres off they do not, and a wall at the edge leaves nothing.
    foreach(var (gap,kind) in new[]{(9f,"stairs"),(1.2f,"ladder"),(.3f,"none")}){
        var land=new Site{ground=_=>.5f,dry=_=>true,obstacles=new List<List<Vector2>>{new(){new(20+gap,-5),new(21+gap,-5),new(21+gap,25),new(20+gap,25)}}};
        Stairs.Of(Deck13(2,new Opening{edge=1,t=.5f,way=2}),land,out var aims);
        if(Stairs.Kind(aims[0])!=kind)throw new Exception("wall at "+gap+": "+Stairs.Kind(aims[0])+" "+aims[0].reason);
        if(kind=="ladder"&&Math.Abs(aims[0].ladder.bottom-.4f)>.001f)throw new Exception("ladder into the ground");
    }
    var walked=Sea13(-5);walked.lanes=new List<Lane>{new Lane{from=new(20.5f,-1,-5),to=new(20.5f,-1,25),width=1,id=7}};
    Stairs.Of(Deck13(9,gate13),walked,out var high13);
    if(high13[0].ladder!=null)throw new Exception("too high for a ladder");
    var road13=Sea13(-5);road13.roads=new List<List<Vector2>>{new(){new(20.2f,-5),new(24,-5),new(24,25),new(20.2f,25)}};
    Stairs.Of(Deck13(2,gate13),road13,out var beside13);
    if(beside13[0].ladder!=null)throw new Exception("ladder on a road");
    // The water is not known yet: wait, and tell the look with a ladder from the one without.
    var early=Stairs.Of(Deck13(2,gate13),new Site{ground=_=>-5,dry=_=>null},out var wait13);
    if(wait13[0].ladder!=null||!wait13[0].waiting)throw new Exception("water unknown");
    var late=Stairs.Of(Deck13(2,gate13),Sea13(-5),out var there13);
    if(Stairs.Text(early)==Stairs.Text(late)||Stairs.Text(late)!=Stairs.Text(Stairs.Of(Deck13(2,gate13),Sea13(-5,.02f)))||Stairs.Paths(there13)!="")throw new Exception("ladder is a part of the look and not of the paths");
    if(Stairs.Of(Deck13(2),Sea13(-5)) is Ways none13&&none13.ladders.Count!=0)throw new Exception("no exit, no ladder");
    // Next to another deck: its own water side gets one, the shared side never does.
    var two13=Deck13(2,gate13,new Opening{edge=3,t=.5f});
    two13.parts.Add(new Part{points=new List<Vector2>{new(20,0),new(21,0),new(21,20),new(20,20)},style=new Style{rim=0,level=-1.5f}});
    Stairs.Of(two13,Sea13(-5),out var both13);
    if(both13[0].ladder!=null||both13[1].ladder==null)throw new Exception("ladder beside a deck");
    // Asked for, it stands on land with room for stairs too. Where it cannot, the exit gets what the mod would choose.
    var ask13=new Opening{edge=1,t=.5f,way=4};
    foreach(var (height,kind) in new[]{(.6f,"flat"),(1.5f,"ladder"),(3f,"ladder"),(3.1f,"ladder"),(9f,"ladder")}){
        var links=Stairs.Of(Deck13(height,ask13),new Site{ground=_=>.5f,dry=_=>true},out var aims);
        if(Stairs.Kind(aims[0])!=kind||Ways.Of(links).Count!=(kind=="ladder"?1:0)||kind=="ladder"&&(links.Count!=0||aims[0].flight!=null))throw new Exception("asked for a ladder at "+height+": "+Stairs.Kind(aims[0])+" "+aims[0].reason);
        // Too high above the land it hangs: its top at the deck, its lower end in the air, and the panel says how far.
        if(aims[0].ladder is Ladder hung13){
            string told=height>8?"До земли не достаёт 6 м, жители по ней не ходят":height>3.05f?"До земли не достаёт 0,1 м, жители по ней не ходят":"Жители по ней не ходят";
            float low13=9,end13=height>3.05f?height-2.5f:.4f;hung13.Build(item=>{foreach(var q in item.top)low13=Math.Min(low13,q.y-item.depth);});
            if(hung13.Note()!=told||hung13.deck!=height||Math.Abs(hung13.bottom-end13)>.001f||Math.Abs(low13-end13)>.001f)throw new Exception("hanging ladder at "+height+": "+hung13.Note()+" "+low13);
        }
    }
    Stairs.Of(Deck13(2,ask13),Sea13(-5),out var sea13);if(Stairs.Kind(sea13[0])!="ladder")throw new Exception("asked for a ladder over water");
    Stairs.Of(Deck13(4,ask13),Sea13(-5),out var over13);if(over13[0].ladder?.Note()!="До воды не достаёт 1,5 м, жители по ней не ходят"||Math.Abs(over13[0].ladder.bottom-1.5f)>.001f)throw new Exception("ladder hanging over water");
    // The player sets the length of each ladder: a shorter one hangs, a longer one reaches, also where the mod chose the ladder.
    foreach(var (way,length,height,stands,bottom) in new[]{(4,1f,2f,true,1f),(4,5f,4f,true,-.6f),(4,3f,4f,true,1f),(1,0f,4f,false,0f),(1,5f,4f,true,-.6f),(1,1f,2f,true,1f)}){
        var set13=new Opening{edge=1,t=.5f,way=way,ladder=length};
        Stairs.Of(Deck13(height,set13.Copy()),Sea13(-5),out var aims);var ladder=aims[0].ladder;
        if(ladder!=null!=stands||stands&&Math.Abs(ladder.bottom-bottom)>.001f)throw new Exception("ladder of "+length+" m at "+height+": "+ladder?.bottom);
    }
    if(Ladder.Length(new Opening())!=2.5f||Ladder.Fit(0)!=1||Ladder.Fit(99)!=10||Ladder.Fit(3.3f)!=3.5f)throw new Exception("limits of the ladder");
    var tight13=new Site{ground=_=>.5f,dry=_=>true,obstacles=new List<List<Vector2>>{new(){new(20.3f,-5),new(21,-5),new(21,25),new(20.3f,25)}}};
    Stairs.Of(Deck13(2,ask13),tight13,out var shut13);if(Stairs.Kind(shut13[0])!="none"||Ladder.Missing(shut13[0])!="Место под лестницу занято")throw new Exception("ladder into a wall");
    Stairs.Of(Deck13(2,ask13),new Site{ground=_=>-5,dry=_=>null},out var dim13);if(!dim13[0].waiting||dim13[0].flight!=null)throw new Exception("asked for a ladder, water unknown");
    // To another deck people walk, so a ladder is no answer there, whichever side asks.
    foreach(bool own13 in new[]{false,true}){
        var pair13=Deck13(2,new Opening{edge=1,t=.5f,way=own13?4:1});
        pair13.parts.Add(new Part{points=new List<Vector2>{new(20,0),new(40,0),new(40,20),new(20,20)},style=new Style{rim=0,level=-1.5f,entries=new List<Opening>{new Opening{edge=3,t=.5f,way=own13?1:4}}}});
        var between=Stairs.Of(pair13,Sea13(-5),out var pairs13);
        if(between.Count!=1||Ways.Of(between).Count!=0||Stairs.Kind(pairs13[0])!="stairs"||Ladder.Missing(pairs13[0])!="К контуру лестница не ставится")throw new Exception("ladder between decks "+Stairs.Kind(pairs13[0])+" "+pairs13[0].reason);
    }
    // Several at once keep their places in the list, and a new entrance takes the choice of the tool panel.
    Stairs.Of(Deck13(2,ask13,new Opening{edge=0,t=.5f,way=2}),new Site{ground=_=>.5f,dry=_=>true},out var mix13);
    if(mix13.Count!=2||Stairs.Kind(mix13[0])!="ladder"||Stairs.Kind(mix13[1])!="stairs")throw new Exception("order of the entrances");
    if(new Style{climb=3}.NewDoor(0,.5f).way!=4||new Style().DoorWay(ask13)!=Way.Ladder)throw new Exception("ladder in the settings");
    // An exit with a ladder changes nothing for walkers.
    string Zone13(Plan plan,List<Link> links){var zone=ZoneLayout.Create(plan,false,links);var text=new System.Text.StringBuilder();foreach(var item in zone.walks)foreach(var q in item)text.Append(q);foreach(var item in zone.boundaries)foreach(var q in item)text.Append(q);if(text.Length==0)throw new Exception("no zone");return text.ToString();}
    if(Zone13(Deck13(2,gate13),late)!=Zone13(Deck13(2,gate13),new List<Link>()))throw new Exception("walkers led to a ladder");
    Console.WriteLine("PASS a ladder stands where it is asked for or nothing else fits, up to 2.5 m, into the water or the ground, and leads nobody");
}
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
{
    void Sits(bool ok13,string what13){if(!ok13)throw new Exception("Seating: "+what13);}
    // Seats by side of the line, and none of them on the walk.
    (int left13,int right13,ZoneLayout zone13) Seat13(Plan plan13,List<Vector2> axis13,string name13){
        plan13.Ensure();var links13=new List<Link>();int left13=0,right13=0;
        var zone13=ZoneLayout.Create(plan13,false,links13);Sits(zone13!=null&&zone13.walks.Count>0,name13+" has no walk");
        for(int i=0;i<plan13.parts.Count;i++){
            var part13=plan13.parts[i];var border13=part13.style.Border(part13.points);bool mine13=i==plan13.parts.Count-1;
            Furnish.Layout(border13,part13.style,(c,u,w,d,b,h)=>{
                if(b!=.43f)return;
                var x13=u*(w*.5f);var y13=new Vector2(-u.y,u.x)*(d*.5f);var box13=new List<Vector2>{c-x13-y13,c+x13-y13,c+x13+y13,c-x13+y13};
                foreach(var walk13 in zone13.walks)Sits(!Join.InteriorsOverlap(box13,walk13),name13+" seat on the walk at "+c);
            },null,shared:Passage.Openings(plan13.Rings(i),i,border13,links13));
            if(mine13)Furnish.Layout(border13,part13.style,(c,u,w,d,b,h)=>{},null,(model13,c,v)=>{
                float near13=float.MaxValue,side13=0;
                for(int k=1;k<axis13.Count;k++){
                    var span13=axis13[k]-axis13[k-1];float t=Mathf.Clamp01(Vector2.Dot(c-axis13[k-1],span13)/span13.sqrMagnitude);
                    var off13=c-axis13[k-1]-span13*t;if(off13.magnitude<near13){near13=off13.magnitude;side13=span13.x*off13.y-span13.y*off13.x;}
                }
                if(side13>0)left13++;else right13++;return true;
            },shared:Passage.Openings(plan13.Rings(i),i,border13,links13));
        }
        return (left13,right13,zone13);
    }
    var lines13=new List<List<Vector2>>{
        new(){new(0,0),new(40,0)},new(){new(0,0),new(0,-40)},new(){new(3,2),new(30,25)},
        new(){new(0,0),new(25,0),new(25,25)},new(){new(0,0),new(25,0),new(40,-14),new(60,-14)},new(){new(0,0),new(20,0),new(20,20),new(45,20),new(45,-10)}};
    int runs13=0;
    foreach(var axis13 in lines13)foreach(float wide13 in new[]{2.4f,3f,4f,4.17f,4.2f,4.4f,4.59f,4.61f,5f,8f})foreach(int mask13 in new[]{1,15})foreach(bool back13 in new[]{false,true}){
        var line13=new List<Vector2>(axis13);if(back13)line13.Reverse();
        var band13=WalkPath.Outline(line13,wide13);string name13=$"{lines13.IndexOf(axis13)} {wide13} {mask13} {back13}";
        Style Look13()=>new Style{rim=0,seating=mask13,seatSpacing=4,openEntry=false,entries=new List<Opening>()};
        var (left13,right13,zone13)=Seat13(new Plan{height=2,parts=new List<Part>{new Part{points=band13,style=Look13(),axis=line13,pathWidth=wide13}}},line13,name13);
        if(wide13<4.18f)Sits(left13+right13==0,name13+" too narrow "+left13+" "+right13);
        else if(wide13<4.6f)Sits(left13>3&&right13==0||right13>3&&left13==0,name13+" one side "+left13+" "+right13);
        else Sits(left13>2&&right13>2,name13+" both sides "+left13+" "+right13);
        Sits(zone13.walks.Count==1,name13+" the walk falls apart "+zone13.walks.Count);
        foreach(var q13 in line13)if(q13!=line13[0]&&q13!=line13[line13.Count-1])Sits(zone13.walks[0].Count>0&&Picking.Contains(zone13.walks[0],q13),name13+" the axis leaves the walk at "+q13);
        runs13++;
    }
    // Swapped, the seats stand on the other side, as many of them. Where both sides have room nothing changes.
    foreach(var line13 in lines13)foreach(float wide13 in new[]{4.2f,4.5f,5f}){
        (int left13,int right13,ZoneLayout zone13) Side13(bool swap13)=>Seat13(new Plan{height=2,parts=new List<Part>{new Part{points=WalkPath.Outline(line13,wide13),axis=line13,pathWidth=wide13,
            style=new Style{rim=0,seating=1,seatSpacing=4,openEntry=false,entries=new List<Opening>(),seatSwap=swap13}}}},line13,"swap "+wide13+" "+swap13);
        var usual13=Side13(false);var other13=Side13(true);
        if(wide13<4.6f)Sits((usual13.left13==0)!=(other13.left13==0)&&(other13.left13>3&&other13.right13==0||other13.right13>3&&other13.left13==0),"swapped "+usual13+" "+other13);
        else Sits(usual13.left13==other13.left13&&usual13.right13==other13.right13,"a wide one stays");
        Sits(other13.zone13.walks.Count==1,"the walk of a swapped one falls apart");
    }
    // An exit on the side with furniture moves it to the other one.
    var straight13=new List<Vector2>{new(0,0),new(40,0)};var ring13=WalkPath.Outline(straight13,4.4f);
    foreach(int edge13 in new[]{0,1,2,3}){
        if((ring13[(edge13+1)%4]-ring13[edge13]).magnitude<5)continue;
        var look13=new Style{rim=0,seating=1,seatSpacing=4,openEntry=true,entries=new List<Opening>{new Opening{edge=edge13,t=.5f}}};
        var (left13,right13,_)=Seat13(new Plan{height=2,parts=new List<Part>{new Part{points=ring13,style=look13,axis=straight13,pathWidth=4.4f}}},straight13,"exit "+edge13);
        Sits(left13+right13>3&&(left13==0||right13==0),"exit "+edge13+" "+left13+" "+right13);
        bool up13=ring13[edge13].y>0;Sits(up13?left13==0:right13==0,"the seats stay beside the exit");
    }
    // A walkway from a wide13 contour at the same height: still one walk13, the contour keeps all its benches.
    foreach(float wide13 in new[]{3f,4.4f,6f}){
        var yard13=new List<Vector2>{new(-20,-15),new(0,-15),new(0,15),new(-20,15)};
        var look13=new Style{rim=0,seating=1,seatSpacing=4,openEntry=false,entries=new List<Opening>()};
        Sits(Seating.Stretches(yard13,look13)==null,"a wide contour is as before");
        var (left13,right13,zone13)=Seat13(new Plan{height=2,parts=new List<Part>{new Part{points=yard13,style=look13.Copy()},new Part{points=WalkPath.Outline(straight13,wide13),style=look13.Copy(),axis=straight13,pathWidth=wide13}}},straight13,"joined "+wide13);
        Sits(zone13.walks.Count==1,"joined "+wide13+" walks "+zone13.walks.Count);
        Sits(wide13<4.18f?left13+right13==0:wide13<4.6f?left13==0!=(right13==0):left13>0&&right13>0,"joined "+wide13+" "+left13+" "+right13);
    }
    Console.WriteLine("PASS furniture on narrow decks: "+runs13+" walkways, none, one side or both, never on the walk");
}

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
    // Two cards and a ready wood that look the same.
    WoodPair Card(string id,int color,int color2)=>new WoodPair{id=id,color=color,color2=color2,color3=color2,twoBoards=color!=color2};
    var cards=new List<WoodPair>{Card("a",1,1),Card("b",1,1),Card("c",1,3),Card("",1,3)};
    if(!CardPick.Number(cards)||cards[3].id.Length==0||cards[0].id!="a"||CardPick.Number(cards))throw new Exception("Card numbers");
    (int,int) Of(string card,int color,int color2){
        var look=new Style{card=card,color=color,color2=color2,twoBoards=color!=color2};
        CardPick.Find(cards,look,out int at,out int ready);return (at,ready);
    }
    for(int i=0;i<cards.Count;i++)if(Of(cards[i].id,1,1)!=(i,-1)||CardPick.Name(cards,i,-1)!=cards[i].id)throw new Exception("Own card "+i);
    if(Of("wood:2",5,1)!=(-1,2)||CardPick.Name(cards,-1,2)!="wood:2")throw new Exception("Ready card");
    if(Of("",1,1)!=(-1,-1)||Of("",1,3)!=(-1,-1)||Of("",4,4)!=(-1,4))throw new Exception("Lookalike cards");
    if(Of(CardPick.None,4,4)!=(-1,-1)||Of("wood:99",1,1)!=(-1,-1))throw new Exception("No card");
    cards.RemoveAt(0);
    if(Of("b",1,1)!=(0,-1)||Of("a",1,1)!=(-1,-1))throw new Exception("Deleted card");
    if(new Style{card="b"}.Copy().card!="b")throw new Exception("Card is not copied with the contour");
    Console.WriteLine("PASS template cards: contours keep their own among lookalikes, deleted and older ones");
}
{
    // Two decks side by side, the second one and a half metres up.
    var steps=new Plan{height=4,parts=new List<Part>{
        new Part{points=new List<Vector2>{new(0,0),new(10,0),new(10,10),new(0,10)}},
        new Part{points=new List<Vector2>{new(10,0),new(20,0),new(20,10),new(10,10)}}}};
    foreach(var part in steps.parts){part.style=new Style{rim=0};part.style.Ensure(4);}
    int flatWalks=ZoneLayout.Create(steps,false).walks.Count;
    if(steps.Rings(0)[1].Count!=4)throw new Exception("Flush decks keep the open side");
    steps.parts[1].style.level=1.5f;
    var stepPier=new Pier(2,steps.Copy(),null);
    float DeckAt(float x){
        if(!Picking.Hit(new[]{stepPier},new Vector3(x,20,5),new Vector3(0,-1,0),out _,out var at,out _))throw new Exception("Missed level "+x);
        if(!stepPier.Over(new Vector2(x,5),out float over)||Math.Abs(over-at.y)>.001f)throw new Exception("Deck over "+x);
        return at.y;
    }
    if(Math.Abs(DeckAt(5)-4)>.001f||Math.Abs(DeckAt(15)-5.5f)>.001f)throw new Exception("Contour levels");
    if(steps.Rings(0)[1].Count!=0||steps.Rings(1)[0].Count!=0||steps.Rings(1)[1].Count!=4)throw new Exception("A step keeps its rail");
    var stepZones=ZoneLayout.Create(steps,true);
    if(stepZones.walkLevels.Count!=stepZones.walks.Count||stepZones.parkLevels.Count!=stepZones.parks.Count||stepZones.boundaryLevels.Count!=stepZones.boundaries.Count)throw new Exception("Zone levels");
    if(stepZones.walks.Count<=flatWalks||Math.Abs(stepZones.walkLevels[0][0]-4)>.001f)throw new Exception("Zones are not split by level");
    for(int i=0;i<stepZones.walks.Count;i++)for(int stepAt=0;stepAt<stepZones.walks[i].Count;stepAt++)
        if(Math.Abs(stepZones.walkLevels[i][stepAt]-(stepZones.walks[i][stepAt].x<10?4:5.5f))>.001f)throw new Exception("Zone on the wrong deck");
    steps.parts[1].style.level=99;steps.parts[1].style.Ensure(4);
    if(steps.parts[1].style.level!=Style.MostLevel||Style.FitLevel(float.NaN)!=0||Math.Abs(Style.FitLevel(-.654f)+.65f)>1e-5f)throw new Exception("Level limits");
    Console.WriteLine("PASS contour levels: ray, props, zones and rails between two decks");
}
{
    // Where an exit leads: contours, paths, sidewalks and land around a deck of ten by ten, three metres over the ground.
    void Is(bool ok,string what){if(!ok)throw new Exception("Exits: "+what);}
    bool Near(float x,float y)=>Math.Abs(x-y)<=.02f;
    List<Vector2> Square(float x,float y,float right,float top)=>new List<Vector2>{new(x,y),new(right,y),new(right,top),new(x,top)};
    Part Deck10(List<Vector2> ring10,float up,params (int edge,float t)[] exits){
        var part=new Part{points=ring10,style=new Style{rim=0,level=up,entryWidth=2,openEntry=exits.Length>0,entries=new List<Opening>()}};
        foreach(var (edge,t) in exits)part.style.entries.Add(new Opening{edge=edge,t=t});
        part.style.Ensure(ring10.Count);return part;
    }
    Plan Of10(params Part[] parts)=>new Plan{height=3,parts=new List<Part>(parts)};
    Lane Way10(float x0,float z0,float x1,float z1,float level,bool sidewalk=false,float width=2)=>
        new Lane{from=new Vector3(x0,level,z0),to=new Vector3(x1,level,z1),width=width,sidewalk=sidewalk};
    Site Land(float level=1,Func<Vector2,bool?> dry=null)=>new Site{ground=_=>level,dry=dry??(_=>true)};
    Aim Only(Plan plan,Site site,out List<Link> made){made=Stairs.Of(plan,site,out var aims);Is(aims.Count==1,"one aim, not "+aims.Count);return aims[0];}
    var home=Square(0,0,10,10);

    // No exit, no stairs, whatever is around.
    var rich=Land();rich.lanes=new List<Lane>{Way10(14,-5,14,15,1)};
    Is(Stairs.Of(Of10(Deck10(home,0),Deck10(Square(10,0,20,10),1.5f)),rich,out var none10).Count==0&&none10.Count==0,"no exit");

    // A contour beside: up and down, an exit on either side or on both, and the exit is not moved.
    foreach(float up in new[]{1.5f,-1.5f})foreach(int who in new[]{0,1,2}){
        var pair=Of10(who==1?Deck10(home,0):Deck10(home,0,(1,.3f)),who==0?Deck10(Square(10,0,20,10),up):Deck10(Square(10,0,20,10),up,(3,.7f)));
        var made=Stairs.Of(pair,rich,out var aims);
        Is(made.Count==1&&aims.Count==(who==2?2:1)&&made[0].partB>=0,"one flight between two decks "+up+" "+who);
        foreach(var aim in aims)Is(aim.kind==AimKind.Deck&&aim.flight==made[0].flight&&aim.reason==null&&Near(aim.delta,aim.part==0?up:-up),"deck aim "+aim.reason);
        made[0].flight.Opening(out var from,out var to);
        Is(Near((from.y+to.y)*.5f,3)&&Near(from.x,10)&&Near(made[0].flight.width,2),"stairs away from the exit");
        Is(Near(made[0].flight.low,3+Math.Min(0,up))&&Near(made[0].flight.high,3+Math.Max(0,up)),"heights");
    }
    // Two exits: one to the contour, one to the land.
    var both=Stairs.Of(Of10(Deck10(home,0,(1,.5f),(3,.5f)),Deck10(Square(10,0,20,10),1.5f)),Land(),out var aims2);
    Is(both.Count==2&&aims2[0].kind==AimKind.Deck&&aims2[1].kind==AimKind.Ground&&both[1].partB==-1&&Near(aims2[1].delta,-2)&&both[1].flight.foot.x<-2,"two exits");
    // Decks at one height need nothing.
    var flat=Stairs.Of(Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,20,10),0)),rich,out var flatAim);
    Is(flat.Count==0&&flatAim[0].kind==AimKind.Deck&&flatAim[0].reason==null,"flush decks");
    // A narrow upper deck: the stairs stand on the lower one.
    var slim=Stairs.Of(Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,11.5f,10),1.5f)),rich);
    Is(slim.Count==1&&slim[0].flight.outside&&slim[0].flight.foot.x<8,"stairs on the lower deck");
    // The climb moved over the border by the player: every share of it, up and down, from either contour, steps, small steps and ramps.
    int moved18=0;
    foreach(float up in new[]{.5f,1.5f,-1.5f,2.6f,-2.6f})foreach(int who in new[]{0,1,2})foreach(int way18 in new[]{0,2,3})for(int tenth=0;tenth<=10;tenth++){
        float share18=tenth/10f;string name=$"moved {up} {who} {way18} {share18} ";
        // A side 40 m deep on either hand, the border at x=40.
        var pair=Of10(who==1?Deck10(Square(0,0,40,10),0):Deck10(Square(0,0,40,10),0,(1,.5f)),who==0?Deck10(Square(40,0,80,10),up):Deck10(Square(40,0,80,10),up,(3,.5f)));
        foreach(var part in pair.parts)foreach(var entry in part.style.entries){entry.way=way18;entry.shift=1+(who==2&&part==pair.parts[1]?1-share18:share18);}
        var made=Stairs.Of(pair,null,out var aims);
        Is(made.Count==1&&aims.TrueForAll(a=>a.flight==made[0].flight&&a.reason==null&&a.movable&&!a.displaced),name+"one flight "+aims[0].reason);
        Is(Near(aims[0].shift,share18)&&(who!=2||Near(aims[1].shift,1-share18)),name+"told");
        var f=made[0].flight;moved18++;
        // Metres of the climb past the border, on the contour the entrance does not belong to.
        float lowX=Math.Min(f.At(0,0).x,f.At(0,f.run).x),highX=lowX+f.run,past=who==1?40-lowX:highX-40;
        Is(Math.Abs(Math.Max(0,past)-share18*f.run)<=Flight.Bite+.001f&&past>-.001f&&past<f.run+.001f,name+"place "+past+" of "+f.run);
        // Only what lies in the upper deck is cut out of it, and the lower one stays whole.
        int upper18=up>0?1:0;var holes=Passage.Holes(made,upper18);
        Is(Passage.Holes(made,1-upper18).Count==0&&holes.Count==(f.outside?0:1),name+"holes");
        // Under the steps the lower deck is open, up to the border and not in front of them.
        var low18=pair.parts[1-upper18].points;var under18=Passage.Under(made,1-upper18,low18);
        Is(Passage.Under(made,upper18,pair.parts[upper18].points).Count==0&&under18.Count==(f.Lower*f.run<Flight.Bite?0:1),name+"cut below");
        for(float d18=-.5f;d18<f.Lower*f.run-.03f;d18+=.1f)foreach(float s18 in new[]{0,-.45f,.45f,-.6f,.6f})
            Is(under18.Exists(h=>Picking.Contains(h,f.At(s18*f.width,d18)))==(d18>=.001f&&Math.Abs(s18)<.5f&&under18.Count>0)||Math.Abs(d18)<.01f,name+"cut below at "+d18+" "+s18);
        // One net, one height at every step, no jump on the way over.
        var zones=ZoneLayout.Create(pair,false,made);Is(zones!=null&&zones.walks.Count==1,name+"walk "+zones?.walks.Count);
        var spots18=new List<Vector3>();for(int k=0;k<zones.walks[0].Count;k++)spots18.Add(new Vector3(zones.walks[0][k].x,zones.walkLevels[0][k],zones.walks[0][k].y));
        var cut18=GameArea.Triangles(spots18);Is(cut18.Count==spots18.Count-2,name+"area");
        for(float x=lowX-.8f;x<highX+.8f;x+=.1f)Is(Picking.Contains(zones.walks[0],new Vector2(x,5.03f)),name+"walk broken at "+x);
        // Beside the climb both decks are closed to the walk, so nobody steps through its side.
        for(float x=lowX+.1f;x<highX-.1f;x+=.1f)foreach(float side in new[]{-1f,1f})
            Is(!Picking.Contains(zones.walks[0],new Vector2(x,5+side*(f.width*.5f+.02f))),name+"side open at "+x);
        // Boards all the way, and every post clear of the lower deck's edge and off the hole.
        var look18=new Style{rail=true,railBar=true,rim=0};look18.Ensure(4);var blocks=new List<Block>();
        FlightShape.Build(f,look18,blocks.Add,_=>true);
        for(float x=lowX+.03f;x<highX-.03f;x+=.07f){
            bool floor18=blocks.Exists(b=>{if(b.kind!=Timber.Board)return false;float left=float.MaxValue,right=float.MinValue;foreach(var v18 in b.top){left=Math.Min(left,v18.x);right=Math.Max(right,v18.x);}return x>left-.06f&&x<right+.06f;});
            Is(floor18,name+"no board at "+x);
        }
        if(f.over>0)FlightShape.Support(f,look18,pair.parts[upper18].points,holes,new List<Vector2>(),(at,top)=>{
            float depth=Vector2.Dot(at-f.foot,f.inward);
            Is(Math.Abs(depth-f.over)>look18.diameter*.5f&&top<f.high,name+"post in the edge "+depth+" "+f.over);
            Is(depth<f.over||Picking.Contains(pair.parts[upper18].points,at),name+"post off the deck");
        },_=>{});
        // Turned over by height, the climb stays on the same contour.
        if(who!=0||tenth!=10&&tenth!=0)continue;
        pair.parts[1].style.level=-up;var over18=Stairs.Of(pair)[0].flight;
        Is((over18.At(0,over18.run*.5f).x>40)==(tenth==10),name+"stays on its contour");
    }
    {
        // Not touched, everything is as it was. Too narrow for the wish: the nearest place that fits, and the player is told.
        var pair=Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,20,10),1.5f));string auto=Stairs.Text(Stairs.Of(pair));
        pair.parts[0].style.entries[0].shift=1.5f;Is(Stairs.Text(Stairs.Of(pair))!=auto,"moved");
        Is(pair.parts[0].style.Copy().entries[0].shift==1.5f,"kept in a copy");
        pair.parts[0].style.entries[0].shift=0;Is(Stairs.Text(Stairs.Of(pair))==auto,"back to the choice of the mod");
        var tight18=Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,12.4f,10),1.5f));tight18.parts[0].style.entries[0].shift=2;
        var made=Stairs.Of(tight18,null,out var aims);
        Is(made.Count==1&&aims[0].displaced&&aims[0].shift<.9f&&aims[0].shift>.2f&&tight18.parts[0].style.entries[0].shift==2,"displaced "+aims[0].shift);
        // The other contour's entrance says where, when this one leaves it to the mod.
        var two=Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,20,10),1.5f,(3,.5f)));two.parts[1].style.entries[0].shift=2;
        Is(Stairs.Of(two)[0].flight.outside,"the entrance opposite is heard");
        // Neither a level joint nor a way to the land can be moved.
        Stairs.Of(Of10(Deck10(home,0,(1,.5f),(3,.5f)),Deck10(Square(10,0,20,10),0)),Land(),out var still);
        Is(still.TrueForAll(a=>!a.movable),"nothing to move");
    }
    Console.WriteLine($"PASS climb moved over the border of two contours: {moved18} places");
    // No room on either, or too high: no way around through the neighbour, not even to a path or the land behind it.
    foreach(var shut in new[]{Of10(Deck10(Square(8.5f,0,10,10),0,(1,.5f)),Deck10(Square(10,0,11.5f,10),1.5f)),
        Of10(Deck10(home,-2.5f,(1,.5f)),Deck10(Square(10,0,20,10),3))}){
        var aim=Only(shut,rich,out var made);
        Is(made.Count==0&&aim.kind==AimKind.Deck&&!string.IsNullOrEmpty(aim.reason),"shut neighbour");
    }

    // Paths: the nearest one ahead, lower and higher than the deck. The heights of both are measured, not guessed.
    foreach(float level in new[]{1f,3f,4.5f}){
        var site=Land();site.lanes=new List<Lane>{Way10(21,-5,21,15,2),Way10(16,-5,16,15,level),Way10(-4,-5,-4,15,3)};
        var aim=Only(Of10(Deck10(home,0,(1,.5f))),site,out var made);
        Is(aim.kind==AimKind.Path&&Near(aim.free,5)&&Near(aim.delta,level-3)&&Near(aim.target.x,15)&&Near(aim.target.y,5)&&made.Count==1,"path at "+level);
        if(level==3)continue;
        // Both ends are at the heights they lead to, the steps keep their length and the floor covers the rest of the way.
        var way=made[0].flight;float edge10=level<3?way.run:0,end10=level<3?0:way.run;
        Is((way.At(0,edge10)-new Vector2(10,5)).magnitude<.02f&&Near(way.At(0,end10).x,10+way.run)&&Near(way.run,5)&&way.Steps<4&&way.approach>1&&way.wedge==null,"ends at "+level);
        Is(Near(way.low,Math.Min(3,level))&&Near(way.high,3+Math.Max(0,level-3))&&way.kind==FlightKind.Stairs&&made[0].partB==-1&&made[0].Owner==0,"heights at "+level);
    }
    // A path that climbs is measured where the exit meets it, a slanted one where its corner comes closest.
    var slope=Land();slope.lanes=new List<Lane>{new Lane{from=new Vector3(16,0,0),to=new Vector3(16,4,10),width=2}};
    Is(Near(Only(Of10(Deck10(home,0,(1,.25f))),slope,out _).delta,1-3),"height at the approach");
    var slant10=Land();slant10.lanes=new List<Lane>{Way10(12,0,17,10,2,width:.5f)};
    var slantAim=Only(Of10(Deck10(home,0,(1,.5f))),slant10,out _);
    Is(slantAim.free<slantAim.target.x-10-.4f&&slantAim.free>3,"slanted path "+slantAim.free);
    // Behind the exit, aside from its axis or too far, a path does not count.
    foreach(var lane in new[]{Way10(-4,-5,-4,15,2),Way10(14,8,14,20,2),Way10(24,-5,24,15,2)}){
        var site=Land();site.lanes=new List<Lane>{lane};
        Is(Only(Of10(Deck10(home,0,(1,.5f))),site,out _).kind==AimKind.Ground,"path out of reach");
    }
    // Sidewalks: the near one is fine, the one over the road is not, nor is a crossing on the road itself.
    var road=Square(15,-20,21,30);
    foreach(bool nearSide in new[]{true,false}){
        var site=Land();site.roads=new List<List<Vector2>>{road};
        site.lanes=new List<Lane>{Way10(21.9f,-20,21.9f,30,1,true),Way10(18,0,18,10,1)};
        if(nearSide)site.lanes.Add(Way10(14,-20,14,30,1.5f,true));
        var aim=Only(Of10(Deck10(home,0,(1,.5f))),site,out var made);
        Is(nearSide?aim.kind==AimKind.Sidewalk&&Near(aim.free,3)&&made.Count==1:aim.kind==AimKind.Ground&&made.Count==1&&made[0].flight.foot.x<15,"sidewalk "+nearSide+" "+aim.kind);
    }
    // The road starts right at the land: no path, no stairs.
    var tight=Land();tight.roads=new List<List<Vector2>>{Square(11,-20,21,30)};tight.lanes=new List<Lane>{Way10(21.9f,-20,21.9f,30,1,true)};
    var tightAim=Only(Of10(Deck10(home,0,(1,.5f))),tight,out var tightMade);
    Is(tightMade.Count==0&&tightAim.kind==AimKind.None&&tightAim.reason.Contains("дорог"),"stairs on the road");
    // Something in the way, a building or a third contour that does not touch: the path behind is not reached.
    var wall=Land();wall.lanes=new List<Lane>{Way10(18,-5,18,15,2)};wall.obstacles=new List<List<Vector2>>{Square(15,4,16,6)};
    Is(Only(Of10(Deck10(home,0,(1,.5f))),wall,out _).kind==AimKind.Ground,"path behind a wall");
    wall.obstacles=null;
    var apart=Stairs.Of(Of10(Deck10(home,0,(1,.5f)),Deck10(Square(11,0,16,10),-1)),wall,out var apartAim);
    Is(apart.Count==1&&apartAim[0].kind==AimKind.Deck&&apartAim[0].neighbour==1,"a path behind a contour that stands apart "+apartAim[0].reason);
    // A bridge over a gap to another contour.
    {
        int spans15=0,backs15=0,refused15=0;
        foreach(float lean in new[]{0f,.25f,.9f,-.6f})foreach(float up in new[]{0f,.1f,-.1f,.4f,-.4f,1.2f,-1.2f,2.4f,-2.4f,4.9f,-4.9f})foreach(float gap15 in new[]{.09f,.3f,1f,2.3f,6f,11f})
        foreach(float door in new[]{1f,2.6f})foreach(int shape15 in new[]{0,1,2}){
            string name=$"bridge {lean} {up} {gap15} {door} {shape15} ";
            // Two fields, a narrow pier before a field, and a walkway to a walkway.
            var near15=shape15==1?Square(7.5f,-15,10,25):shape15==2?Square(-30,3,10,7):Square(-30,-15,10,25);
            // The far edge passes the axis of the exit at the gap and leans around that place.
            var far15=shape15==2?new List<Vector2>{new(10+gap15-2*lean,3),new(50,3),new(50,7),new(10+gap15+2*lean,7)}:
                new List<Vector2>{new(10+gap15-3*lean,2),new(50,2),new(50,8),new(10+gap15+3*lean,8)};
            var pier15=Of10(Deck10(near15,0,(1,.5f)),Deck10(far15,up));
            foreach(var part in pier15.parts){part.style.entryWidth=door;part.style.Ensure(4);}
            if(shape15==2){
                pier15.parts[0].axis=new List<Vector2>{new(-30,5),new(10,5)};pier15.parts[0].pathWidth=4;
                pier15.parts[1].axis=new List<Vector2>{new(10+gap15,5),new(50,5)};pier15.parts[1].pathWidth=4;
            }
            if(Join.InteriorsOverlap(near15,far15))continue;
            var made=Stairs.Of(pier15,null,out var aims);
            if(made.Count==0){
                Is(!string.IsNullOrEmpty(aims[0].reason)&&aims[0].kind==AimKind.None&&Near(aims[0].width,door),name+"refusal "+aims[0].reason);
                // Between parallel sides there is room for steps on one contour or the other.
                Is(lean!=0,name+"refused "+aims[0].reason);refused15++;continue;
            }
            Is(made.Count==1&&aims[0].kind==AimKind.Deck&&aims[0].neighbour==1&&aims[0].reason==null&&Near(aims[0].delta,up),name+"aim");
            var f=made[0].flight;spans15++;if(f.back)backs15++;
            Is(made[0].partA==(f.back?1:0)&&made[0].partB==(f.back?0:1)&&made[0].Owner==made[0].partA&&Near(f.low,3+Math.Min(0,up))&&Near(f.high,3+Math.Max(0,up)),name+"link");
            Is(up!=0||Stairs.Kind(aims[0])=="flat",name+"named "+Stairs.Kind(aims[0]));
            // The rails open on both sides, as wide15 as the bridge.
            float edge15=new Vector2(far15[0].x-far15[3].x,far15[0].y-far15[3].y).magnitude,along15=f.width*edge15/(far15[3].y-far15[0].y);
            for(int part=0;part<2;part++){
                var cuts15=Passage.Cuts(pier15.Rings(part),part,pier15.parts[part].points,made);int side=part==0?1:3;
                for(int k=0;k<4;k++)Is(k==side||f.within&&cuts15[k].Count<2||cuts15[k].Count==0,name+"another side open");
                float wide15=part==0?f.width:along15;
                Is(cuts15[side].Count==1&&cuts15[side][0].y-cuts15[side][0].x>Math.Min(edge15,wide15)-.02f&&cuts15[side][0].y-cuts15[side][0].x<wide15+.2f,name+"rail "+part+" "+cuts15[side].Count);
            }
            // Something to walk on all the way over, and no jump.
            var blocks=new List<Block>();var look=new Style{rail=true,railBar=true,rim=0};look.Ensure(4);
            var holes=new[]{Passage.Holes(made,0),Passage.Holes(made,1)};
            FlightShape.Build(f,look,blocks.Add);
            FlightShape.Support(f,look,pier15.parts[made[0].Owner].points,holes[made[0].Owner],new List<Vector2>(),(at,top)=>Is(f.within||!Picking.Contains(near15,at-new Vector2(.02f,0))&&!Picking.Contains(far15,at),name+"post in a deck "+at),blocks.Add);
            foreach(float beside in new[]{0f,-.35f,.35f}){
                float last=float.NaN,z=5+f.width*beside;
                for(float x=9;x<10+gap15+Math.Abs(lean)*2+1;x+=.05f){
                    var feet=new Vector2(x,z);float top=float.MinValue;
                    for(int part=0;part<2;part++)if(Picking.Contains(pier15.parts[part].points,feet)&&!holes[part].Exists(h=>Picking.Contains(h,feet)))top=Math.Max(top,pier15.Level(part));
                    foreach(var item in blocks){
                        if(item.kind!=Timber.Board)continue;
                        var ring15=new List<Vector2>();foreach(var q15 in item.top)ring15.Add(new Vector2(q15.x,q15.z));
                        if(!Picking.Contains(ring15,feet))continue;
                        var one=item.top[0];var two=item.top[0];foreach(var q15 in item.top){if(q15.x<one.x)one=q15;if(q15.x>two.x)two=q15;}
                        top=Math.Max(top,Mathf.Lerp(one.y,two.y,(x-one.x)/Math.Max(.001f,two.x-one.x)));
                    }
                    // Boards have gaps, and the last seven centimetres count as touching.
                    if(top==float.MinValue)continue;
                    Is(float.IsNaN(last)||Math.Abs(top-last)<.24f||f.outside&&f.within,name+"jump at "+x+" "+last+" "+top);last=top;
                }
                Is(Near(last,3+up)||f.within,name+"ends at "+last);
            }
            // One walking area over both decks, which the game can divide.
            foreach(bool park in new[]{false,true}){
                var zones=ZoneLayout.Create(pier15,park,made);Is(zones!=null&&zones.walks.Count==1,name+"areas "+zones?.walks.Count);
                var spots=new List<Vector3>();bool here=false,there=false;
                for(int k=0;k<zones.walks[0].Count;k++){
                    var q15=zones.walks[0][k];float y=zones.walkLevels[0][k];spots.Add(new Vector3(q15.x,y,q15.y));
                    here|=q15.x<9&&Near(y,3);there|=q15.x>45&&Near(y,3+up);
                    if(q15.x>45)Is(Near(y,3+up),name+"height there");
                }
                Is(here&&there,name+"walk does not reach both");
                var cut=GameArea.Triangles(spots);Is(cut.Count==spots.Count-2,name+"triangles "+cut.Count+" of "+spots.Count);
                GameArea.Lanes(spots,cut,out int groups);Is(groups==1,name+"falls into "+groups);
                foreach(var cell in zones.parks)Is(!Join.InteriorsOverlap(cell,f.zone),name+"park in the way");
            }
            if(shape15!=2)continue;
            var net=WalkNet.Create(pier15,made,aims,null);
            Is(net.Groups()==1&&net.gaps.Count==0&&net.spots.Exists(s=>s.at.x<-25&&Near(s.at.y,3))&&net.spots.Exists(s=>s.at.x>45&&Near(s.at.y,3+up)),name+"line "+net.Groups()+" "+string.Join(",",net.gaps));
        }
        Is(spans15>400&&backs15>10,"few bridges "+spans15+" "+backs15);
        Plan Two15(float gap,float up,params Part[] more){
            var parts=new List<Part>{Deck10(home,0,(1,.5f)),Deck10(Square(10+gap,0,30+gap,10),up)};parts.AddRange(more);return Of10(parts.ToArray());
        }
        // Not further than twelve metres and not higher than five.
        Is(Only(Two15(11.9f,0),null,out var far12).kind==AimKind.Deck&&far12.Count==1&&Only(Two15(12.1f,0),null,out far12).kind==AimKind.None&&far12.Count==0,"reach of a bridge");
        var tall15=Two15(5,3);tall15.parts[0].style.level=-2.1f;Is(Only(tall15,null,out _).reason?.Contains("5 м")==true,"height of a bridge");
        // A road, a house and a third contour in the way are named, and the rail there stays shut.
        foreach(int what in new[]{0,1,2}){
            var bar=Square(12,-5,13,15);var site=new Site();if(what==0)site.roads=new List<List<Vector2>>{bar};if(what==1)site.obstacles=new List<List<Vector2>>{bar};
            var plan=what==2?Two15(6,0,Deck10(Square(12,5.2f,13,15),0)):Two15(6,0);
            var aim=Only(plan,site,out var made);
            Is(made.Count==0&&aim.reason==(what==0?"Путь идёт через дорогу":"Путь перекрыт"),"bridge through "+what+" "+aim.reason);
            Is(Passage.Cuts(plan.Rings(1),1,plan.parts[1].points,made)[3].Count==0,"open rail without a bridge");
        }
        // The nearest one wins, whether contour or path.
        foreach(bool path15 in new[]{false,true}){
            var site=new Site{lanes=new List<Lane>{Way10(path15?13:20,-5,path15?13:20,15,2)}};
            Is(Only(Two15(5,0),site,out var made).kind==(path15?AimKind.Path:AimKind.Deck)&&made.Count==1,"nearest "+path15);
        }
        Is(Only(Two15(8,0,Deck10(Square(12,-5,14,15),0)),null,out _).neighbour==2,"the nearest contour");
        // Entrances on both sides share one bridge, a ladder that was asked for stays a ladder.
        foreach(float up in new[]{0f,1.5f,-1.5f})foreach(float gap in new[]{.5f,6}){
            var plan=Two15(gap,up);plan.parts[1].style.entries.Add(new Opening{edge=3,t=.45f});plan.parts[1].style.openEntry=true;
            var made=Stairs.Of(plan,null,out var aims);
            Is(made.Count==1&&aims.Count==2&&aims[0].flight==aims[1].flight&&aims[1].neighbour==0&&aims[1].reason==null&&Near(aims[1].delta,-up),"two entrances, one bridge "+up+" "+gap);
            Is(Stairs.Text(made)==Stairs.Text(Stairs.Of(plan.Copy(),null))&&Stairs.Text(made)!=Stairs.Text(Stairs.Of(Two15(gap+.1f,up),null)),"look of a bridge");
        }
        var asked15=Two15(5,0);asked15.parts[0].style.entries[0].way=(int)Way.Ladder+1;
        Is(Only(asked15,Land(1),out var none15).ladder!=null&&none15.Count==0,"a ladder instead of a bridge");
        // Rails on the way: as the contour has them until the entrance says otherwise.
        foreach(bool rails15 in new[]{false,true})foreach(int say in new[]{0,1,2})foreach(int where15 in new[]{0,1,2}){
            var plan=where15==0?Two15(5,1):where15==1?Two15(0,1):Of10(Deck10(home,0,(1,.5f)));
            foreach(var part in plan.parts){part.style.rail=rails15;part.style.railBar=false;part.style.railHeight=1.3f;part.style.Ensure(4);}
            string before=Stairs.Text(Stairs.Of(plan,Land()));
            plan.parts[0].style.entries[0].rail=say;plan=plan.Copy();
            var aim=Only(plan,Land(),out var made);bool want=say==0?rails15:say==1;int count=0;float top=0;var look=plan.parts[made[0].Owner].style;
            Is(aim.railable&&aim.railed==want&&(say==0)==(Stairs.Text(made)==before),"rails told "+rails15+" "+say+" "+where15);
            FlightShape.Build(made[0].flight,look,b=>{if(b.kind==Timber.Rail){count++;foreach(var q in b.top)top=Math.Max(top,q.y-made[0].flight.high);}},_=>true);
            Is(count>0==want&&look.rail==rails15,"rails built "+rails15+" "+say+" "+where15);
            Is(!want||(rails15?top>1.3f:top>1.05f&&top<1.25f),"height of the rails "+top);
        }
        var both15=Two15(5,1);both15.parts[1].style.entries.Add(new Opening{edge=3,t=.5f,rail=1});both15.parts[1].style.openEntry=true;
        Is(Stairs.Of(both15,null,out var shared15).Count==1&&shared15.TrueForAll(a=>a.railed),"rails asked for from the other side");
        Is(!Only(Two15(0,0),null,out _).railable,"no rails over a level joint");
        // Steps or a ramp, as the entrance says.
        foreach(var way in new[]{Way.Steps,Way.Ramp}){
            var plan=Two15(11,1.5f);plan.parts[0].style.entries[0].way=(int)way+1;Only(plan,null,out var made);
            Is(made[0].flight.kind==(way==Way.Ramp?FlightKind.Ramp:FlightKind.Stairs)&&!made[0].flight.within,"bridge by choice "+way);
        }
        Console.WriteLine($"PASS bridges between contours: {spans15} built, {backs15} with the climb in the far contour, {refused15} refused with a reason");
    }

    // Land: wet, wet at one corner of the floor in front, unknown water, a bank too low or too high.
    (string what,Site site)[] bad={("wet",Land(1,_=>false)),("wet corner",Land(1,q=>!(q.x>13&&q.y>5.9f))),("unknown",Land(1,_=>null)),
        ("deep",Land(-2.5f)),("bank above",Land(4)),("no data",null),("bank rises",new Site{ground=q=>q.x<11?1:3,dry=_=>true})};
    foreach(var (what,site) in bad){
        var aim=Only(Of10(Deck10(home,0,(1,.5f))),site,out var made);
        Is(made.Count==0&&aim.kind==AimKind.None&&!string.IsNullOrEmpty(aim.reason)&&aim.waiting==(what=="unknown"),"land "+what);
    }
    // A path is taken while the water is not known, the land has to wait.
    var early=Land(1,_=>null);early.lanes=new List<Lane>{Way10(14,-5,14,15,2)};
    Is(Only(Of10(Deck10(home,0,(1,.5f))),early,out _).kind==AimKind.Path,"path before the water");
    foreach(float level in new[]{-2f,0,1,2.5f,2.8f}){
        var aim=Only(Of10(Deck10(home,0,(1,.5f))),Land(level),out var made);
        Is(aim.kind==AimKind.Ground&&made.Count==1&&Near(made[0].flight.low,level)&&Near(made[0].flight.high,3)&&Near(aim.free,made[0].flight.run),"down to "+level);
    }
    Is(Only(Of10(Deck10(home,0,(1,.5f))),Land(2.95f),out var stepless).kind==AimKind.Ground&&stepless.Count==1&&stepless[0].flight.bare,"land level with the deck");

    // Shapes at their limits, down and up: level, one step, small steps, steps, a ramp of one to five, and steps again where it is too long.
    foreach(bool up in new[]{false,true})foreach(var (rise,free,kind,parts) in new[]{(.15f,8f,FlightKind.Flat,0),(.16f,8f,FlightKind.SmallSteps,1),(.18f,8f,FlightKind.SmallSteps,1),(.19f,8f,FlightKind.SmallSteps,1),(.3f,8f,FlightKind.SmallSteps,1),(.31f,8f,FlightKind.SmallSteps,2),
        (.6f,8f,FlightKind.SmallSteps,3),(.62f,8f,FlightKind.Stairs,3),(1.8f,11f,FlightKind.Stairs,9),(1.84f,11f,FlightKind.Ramp,3),(1.84f,9f,FlightKind.Stairs,10),(5f,11.5f,FlightKind.Stairs,27)}){
        var site=Land();float level=up?3+rise:3-rise;site.lanes=new List<Lane>{Way10(11+free,-5,11+free,15,level)};
        var aim=Only(Of10(Deck10(home,0,(1,.5f))),site,out var made);string name=(up?"up ":"down ")+rise+" in "+free+" ";
        Is(aim.kind==AimKind.Path&&aim.reason==null&&made.Count==1,name+"aim "+aim.reason);
        var f=made[0].flight;
        // A level way out is a floor of one piece from the deck to the path.
        if(kind==FlightKind.Flat){Is(f.pieces.Count==1&&f.slope==0&&Near(f.run,free)&&f.approach==0&&Near(f.high-f.low,rise),name+"floor");continue;}
        Is(f.kind==kind&&f.pieces.Count==parts+(f.approach>0?1:0)&&(kind!=FlightKind.Ramp||f.slope==5&&Near(f.Steps,rise*5+Flight.Pad)),name+f.kind+" "+f.pieces.Count);
        Is(f.Steps<=free+.01f&&Near(f.run,free)&&Near(f.high-f.low,rise),name+"length");
    }
    // Steps for .9 metres need 1.2 of them, and the landing has to fit on the path or before it.
    foreach(var (free,wide10,ok) in new[]{(1.3f,2f,true),(1.1f,2f,false),(1.3f,.5f,false),(1.7f,.5f,true)}){
        // On a deck of ten metres the steps go inside instead, on one of two there is no room for that.
        var site=new Site{lanes=new List<Lane>{Way10(10+free+wide10*.5f,-5,10+free+wide10*.5f,15,2.1f,width:wide10)}};
        Only(Of10(Deck10(home,0,(1,.5f))),site,out var deep10);Is(deep10.Count==1&&deep10[0].flight.within!=ok,"inside "+free+" "+wide10);
        var aim=Only(Of10(Deck10(Square(8,0,10,10),0,(1,.5f))),site,out var made);
        Is(made.Count==(ok?1:0)&&(ok?aim.kind==AimKind.Path:aim.kind==AimKind.None&&aim.reason.Contains("нужно")),"room "+free+" "+wide10+" "+aim.reason);
    }
    // Too high, and no floor inside the exit.
    foreach(float level in new[]{8.05f,-2.05f}){
        var site=new Site{lanes=new List<Lane>{Way10(20,-5,20,15,level)}};
        Is(Only(Of10(Deck10(home,0,(1,.5f))),site,out _).reason.Contains("5 м"),"height limit "+level);
    }
    Is(Only(Of10(Deck10(Square(9.3f,0,10,10),0,(1,.5f))),new Site{lanes=new List<Lane>{Way10(16,-5,16,15,2)}},out _).reason.Contains("площадки"),"floor inside the exit");
    // A slanted path: a post or a road between its nearest corner and the axis closes the way as well.
    foreach(int what in new[]{0,1,2}){
        var site=new Site{lanes=new List<Lane>{Way10(13,0,20,10,2.1f,width:.5f)}};
        var post=new List<List<Vector2>>{Square(15.7f,5.3f,15.9f,5.6f)};
        if(what==1)site.obstacles=post;else if(what==2)site.roads=post;
        var aim=Only(Of10(Deck10(home,0,(1,.5f))),site,out var made);
        Is(aim.free<15.7f-10,"the post stands after the nearest corner "+aim.free);
        Is(what==0?made.Count==1&&aim.target.x>15.9f:made.Count==0&&aim.reason!=null,"slanted way "+what+" "+aim.target);
    }
    // The nearest path does not fit, the next one does.
    var second=new Site{lanes=new List<Lane>{Way10(12,-5,12,15,1.5f),Way10(17,-5,17,15,2)}};
    Is(Near(Only(Of10(Deck10(home,0,(1,.5f))),second,out var nearest10).free,1)&&nearest10[0].flight.within,"the nearest path from inside");
    // The steps to the path behind would lie on the one in front.
    Is(Only(Of10(Deck10(Square(8,0,10,10),0,(1,.5f))),second,out var over10).kind==AimKind.None&&over10.Count==0,"steps over a path");
    // A sidewalk right at the edge: the climb lies inside the deck, down and up, and nothing but a level floor goes out.
    {
        int inner10=0;var field10=Square(-30,-20,10,30);
        foreach(bool aslant in new[]{false,true})foreach(float level in new[]{-1.9f,.5f,1,1.5f,2.2f,2.7f,3.3f,3.9f,4.6f,5.5f,7.9f})foreach(float gapTo in new[]{0,.05f,.5f})foreach(float wideness in new[]{1f,2.6f,4f})foreach(bool walk in new[]{false,true}){
            float slip=aslant?2:0;string name=$"inside {aslant} {level} {gapTo} {wideness} {walk} ";
            // The nearest corner of a slanted sidewalk just reaches the edge.
            var strip10=new Lane{from=new Vector3(12.0f+gapTo+(aslant?1:0)-slip,level,-5),to=new Vector3(12.0f+gapTo+(aslant?1:0)+slip,level,15),width=4,sidewalk=true};
            var pier10=Of10(Deck10(walk?Square(-30,3,10,7):field10,0,(1,.5f)));var part10=pier10.parts[0];
            part10.style.entryWidth=wideness;part10.style.Ensure(4);
            if(walk){part10.axis=new List<Vector2>{new(-30,5),new(10,5)};part10.pathWidth=4;}
            var site=Land(level-.1f);site.lanes=new List<Lane>{strip10};
            var made=Stairs.Of(pier10,site,out var aims);
            Is(made.Count==1&&aims[0].kind==AimKind.Sidewalk&&aims[0].reason==null,name+"refused "+aims[0].reason);
            var f=made[0].flight;var lane10=strip10.Outline();
            // One small step may fit before the sidewalk.
            if(!f.within){Is((aslant||gapTo>.4f)&&f.Steps<=aims[0].free+.001f&&!Join.InteriorsOverlap(aims[0].Box(0,f.Steps),lane10),name+"steps on the sidewalk");continue;}
            Is(f.within&&f.outside==(level>3)&&Near(f.low,Math.Min(3,level))&&Near(f.high,Math.Max(3,level))&&f.Beyond<=aims[0].free+.001f,name+"shape");
            Is(f.kind==(Math.Abs(level-3)>1.8f?FlightKind.Ramp:Math.Abs(level-3)>.6f?FlightKind.Stairs:FlightKind.SmallSteps),name+f.kind);
            inner10++;
            var holes10=Passage.Holes(made,0);Is(holes10.Count==(level<3?1:0),name+"hole in the deck");
            var blocks=new List<Block>();var look=new Style{rail=true,railBar=true,rim=0};look.Ensure(4);
            FlightShape.Build(f,look,blocks.Add,area=>Join.Covers(part10.points,area));
            var posts10=new List<Vector2>();
            FlightShape.Support(f,look,part10.points,holes10,new List<Vector2>(),(at,_)=>posts10.Add(at),blocks.Add);
            foreach(var item in blocks)foreach(var tip in item.top){
                Is(!float.IsNaN(tip.y)&&(tip.x<10+f.Beyond+.04f||f.wedge!=null&&f.wedge.Exists(q=>q.x>tip.x-.01f)),name+"out over the sidewalk "+tip+" "+item.kind);
                Is(!Picking.Contains(lane10,new Vector2(tip.x-.05f,tip.z)),name+"on the sidewalk "+tip);
            }
            foreach(var at in posts10)Is(!Picking.Contains(lane10,at),name+"post on the sidewalk "+at);
            // From the deck to the sidewalk there is always a board, and never a jump.
            float last=3,ahead=aims[0].target.x;
            for(float x=10-f.Steps-1;x<10+f.Beyond;x+=.04f){
                var feet=new Vector2(x,5);float top=float.MinValue;bool stepped10=false;
                bool open=holes10.Exists(h=>Picking.Contains(h,feet));if(!open&&x<10)top=3;
                foreach(var item in blocks){
                    if(item.kind!=Timber.Board)continue;
                    var ring10=new List<Vector2>();foreach(var q10 in item.top)ring10.Add(new Vector2(q10.x,q10.z));
                    if(!Picking.Contains(ring10,feet))continue;
                    // The height right underfoot, a board of a ramp is sloped.
                    var one=item.top[0];var two=item.top[0];foreach(var q10 in item.top){if(q10.x<one.x)one=q10;if(q10.x>two.x)two=q10;}
                    top=Math.Max(top,Mathf.Lerp(one.y,two.y,(x-one.x)/Math.Max(.001f,two.x-one.x)));stepped10=true;
                }
                // Between two boards of a climb that stands on the deck the deck shows through, nobody steps there.
                if(!stepped10&&f.outside&&x>10-f.Steps&&x<10)continue;
                if(top==float.MinValue)continue;
                Is(Math.Abs(top-last)<.24f,name+"jump at "+x+" "+last+" "+top);last=top;
            }
            Is(Math.Abs(last-level)<.2f,name+"ends at "+last);
            // The rail opens at the exit only, and the walk is one area from the deck to the sidewalk.
            var gaps10=Passage.Cuts(pier10.Rings(0),0,part10.style.Border(part10.points),made);
            Is(gaps10[1].Count==1&&gaps10[1][0].y-gaps10[1][0].x>=f.width-.01f&&gaps10[1][0].y-gaps10[1][0].x<f.width+.2f,name+"rail gap");
            foreach(bool park in new[]{false,true}){
                var zones=ZoneLayout.Create(pier10,park,made);Is(zones!=null&&zones.walks.Count==1,name+"areas "+zones?.walks.Count);
                var ring10=zones.walks[0];var spots=new List<Vector3>();float far10=float.MinValue,high10=0;
                for(int k=0;k<ring10.Count;k++){spots.Add(new Vector3(ring10[k].x,zones.walkLevels[0][k],ring10[k].y));if(ring10[k].x>far10){far10=ring10[k].x;high10=zones.walkLevels[0][k];}}
                Is(far10>10.15f&&Near(high10,level),name+"walk ends at "+far10+" "+high10);
                var cut10=GameArea.Triangles(spots);Is(cut10.Count==ring10.Count-2,name+"triangles");
                GameArea.Lanes(spots,cut10,out int groups);Is(groups==1,name+"falls into "+groups);
            }
            if(!walk)continue;
            var net=WalkNet.Create(pier10,made,aims,site.ground);
            Is(net.Groups()==1&&net.gaps.Count==0&&net.spots.Exists(s=>Near(s.at.y,level)&&s.at.x>9.9f)&&net.spots.Exists(s=>Near(s.at.y,3)&&s.at.x<-25),name+"line "+net.Groups()+" "+string.Join(",",net.gaps));
        }
        // No room inside: nothing is built and the reason is told, not even stairs to the land under the sidewalk.
        var shallow10=Land();shallow10.lanes=new List<Lane>{Way10(12,-5,12,15,1,true,4)};
        var told10=Only(Of10(Deck10(Square(8,0,10,10),0,(1,.5f))),shallow10,out var none12);
        Is(none12.Count==0&&told10.reason.Contains("внутри пирса"),"a narrow pier "+told10.reason);
        Console.WriteLine("PASS stairs at a sidewalk: "+inner10+" climbs inside the pier, none on the sidewalk");
    }
    // The player chooses steps or a ramp: to a path, to a sidewalk at the edge, to the land and between contours.
    foreach(int wish12 in new[]{0,1,2}){
        string name=$"climb {wish12} ";
        void Kind12(Plan pier,Site site,bool ramp,string where){
            foreach(var item in pier.parts)item.style.climb=wish12;
            var made=Stairs.Of(pier,site,out var aims);
            Is(made.Count==1&&aims[0].reason==null&&(made[0].flight.kind==FlightKind.Ramp)==ramp,name+where+" "+(made.Count>0?made[0].flight.kind.ToString():aims[0].reason));
        }
        var wide12=Square(-30,-20,10,30);
        foreach(float level in new[]{.8f,2f,4f,5.2f}){
            float rise12=Math.Abs(level-3);bool ramp12=wish12==2||wish12==0&&rise12>1.8f;
            Kind12(Of10(Deck10(wide12,0,(1,.5f))),new Site{lanes=new List<Lane>{Way10(12,-5,12,15,level,true,4)}},ramp12,"sidewalk "+level);
            Kind12(Of10(Deck10(wide12,0,(1,.5f)),Deck10(Square(10,-20,50,30),level-3)),new Site(),ramp12,"deck "+level);
        }
        // Eight metres to the path are enough for a ramp of a metre.
        Kind12(Of10(Deck10(wide12,0,(1,.5f))),new Site{lanes=new List<Lane>{Way10(19,-5,19,15,2)}},wish12==2,"path");
        Kind12(Of10(Deck10(wide12,0,(1,.5f))),Land(1),wish12!=1,"land");
        Kind12(Of10(Deck10(wide12,0,(1,.5f))),Land(2),wish12==2,"low land");
        // No room even for the steepest ramp: steps, not a refusal. Where only a steep one fits, it is built.
        foreach(float side12x in new[]{5,6.3f})
            Kind12(Of10(Deck10(Square(side12x,0,10,10),0,(1,.5f))),new Site{lanes=new List<Lane>{Way10(12,-5,12,15,1.5f,true,4)}},wish12==2&&side12x==5,"narrow "+side12x);
        var look12=new Style{climb=wish12,entries=new List<Opening>{new Opening{edge=1,t=.5f}}};
        Is(look12.Copy().climb==wish12,name+"copy");
    }
    // Land: a ramp where the beach is long, steps where it is short.
    foreach(bool shore in new[]{true,false}){
        Only(Of10(Deck10(home,0,(1,.5f))),Land(1,q=>shore||q.x<15),out var made);
        Is(made.Count==1&&made[0].flight.kind==(shore?FlightKind.Ramp:FlightKind.Stairs)&&Near(made[0].flight.low,1),"ramp on the beach "+shore);
    }
    // The mouse on an entrance: the strip at the edge, the whole way from it, and nothing beside.
    {
        var plan=Of10(Deck10(home,0,(1,.5f),(3,.5f)),Deck10(Square(20,0,30,10),1,(3,.5f)));
        Stairs.Of(plan,Land(1),out var aims);
        Func<Vector3,Vector2?> above=p=>new Vector2(p.x,p.z);
        string At(float x,float y,int chosen,Func<Vector3,Vector2?> eye=null){var a=DoorFace.Under(aims,chosen,i=>plan.Level(i),eye??above,new Vector2(x,y));return a==null?"":a.part+"."+a.entry;}
        Is(At(9.6f,5,0)=="0.0"&&At(.4f,5,0)=="0.1","strip at the edge");
        Is(At(5,5,0)==""&&At(9.6f,9,0)==""&&At(-2,9,0)=="","not beside the entrance");
        Is(aims[1].flight!=null&&At(-aims[1].flight.run*.5f,5,0)=="0.1","on the stairs");
        Is(aims[0].flight!=null&&aims[0].flight==aims[2].flight,"one bridge for two entrances");
        Is(At(15,5,0)=="0.0"&&At(15,5,1)=="1.0","a shared bridge belongs to the chosen contour");
        Is(At(9.6f,5,0,p=>p.x>10?(Vector2?)null:new Vector2(p.x,p.z))=="","behind the camera");
        foreach(var a in aims){
            var face=DoorFace.Way(a.flight);float under=float.MaxValue,over=float.MinValue;foreach(var p in face){under=Math.Min(under,p.y);over=Math.Max(over,p.y);}
            Is(face.Count>=4&&face.Count%2==0&&Near(over-under,a.flight.high-a.flight.low),"outline follows the climb");
        }
        Is(DoorFace.Way(null)==null&&DoorFace.Under(null,0,i=>0,above,default)==null,"nothing there");
        Console.WriteLine("PASS entrances under the mouse");
    }
    // The angle of a ramp: the one asked for, steeper where it does not fit, steps where even the steepest is too long.
    {
        Is(Incline.Slope(Incline.Of(new Opening()))==5&&Incline.Fit(1)==5&&Incline.Fit(90)==25&&Incline.Angle(5)==11&&new Opening{angle=14}.Copy().angle==14,"limits of the angle");
        foreach(int angle in new[]{5,11,14,25})Is(Incline.Angle(Incline.Slope(angle))==angle&&Near(Incline.Tries(angle)[^1],Incline.Slope(25)),"angle there and back "+angle);
        Flight Ramp10(float up,int angle,Site site,int way,out Opening entry,Part next=null){
            var plan=Of10(Deck10(home,up,(1,.5f)));if(next!=null)plan.parts.Add(next);
            entry=plan.parts[0].style.entries[0];entry.angle=angle;entry.way=way;
            var made=Stairs.Of(plan,site,out var aims);Is(aims[0].reason==null&&made.Count==1,"ramp "+up+" "+angle+" "+aims[0].reason);return made[0].flight;
        }
        // On a long beach the angle is kept, up to thirty metres.
        foreach(int angle in new[]{0,8,14,25}){
            var f=Ramp10(0,angle,Land(1),3,out var entry);
            Is(f.kind==FlightKind.Ramp&&Incline.Angle(f.slope)==(angle==0?11:angle)&&f.run<=30&&Incline.Steeper(entry,f)==0,"angle on the beach "+angle);
        }
        var high=Ramp10(2,0,Land(.2f),3,out _);Is(high.kind==FlightKind.Ramp&&high.slope==5&&high.run>12,"a long ramp when asked for");
        Is(Ramp10(2,0,Land(.2f),1,out _).kind==FlightKind.Stairs,"the mod itself makes no long ramp");
        // Steeper: too long for the limit, or water after a few metres.
        var flatter=Ramp10(2,5,Land(.2f),3,out var five);Is(flatter.kind==FlightKind.Ramp&&flatter.run<=30&&Incline.Steeper(five,flatter)>5,"five degrees are too long");
        var shore=Ramp10(0,0,Land(1,q=>q.x<17.5f),3,out var brief);Is(shore.kind==FlightKind.Ramp&&Incline.Steeper(brief,shore)>11&&shore.run<7,"steeper on a short beach");
        Is(Ramp10(0,0,Land(1,q=>q.x<14.5f),3,out _).kind==FlightKind.Stairs,"steps where the beach is too short");
        // To a contour: inside a short upper deck the ramp gets steeper.
        foreach(int angle in new[]{0,20}){
            var f=Ramp10(0,angle,null,3,out var entry,Deck10(Square(10,0,40,10),2));
            Is(f.kind==FlightKind.Ramp&&Incline.Angle(f.slope)==(angle==0?11:angle),"angle between contours "+angle);
        }
        var squeezed=Ramp10(0,5,null,3,out var slow,Deck10(Square(10,0,20,10),2));Is(squeezed.kind==FlightKind.Ramp&&Incline.Steeper(slow,squeezed)>5,"steeper between contours");
        // To a path and over a gap.
        foreach(int angle in new[]{0,20})Is(Incline.Angle(Ramp10(0,angle,new Site{lanes=new List<Lane>{Way10(21,-5,21,15,2)}},3,out _).slope)==(angle==0?11:angle),"angle to a path "+angle);
        Is(Incline.Angle(Ramp10(0,20,null,3,out _,Deck10(Square(18,0,38,10),1)).slope)==20,"angle of a bridge");
        // The whole search when nothing fits.
        var watch10=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<20;i++){
            Ramp10(0,5,null,3,out _,Deck10(Square(10,0,13,10),1.5f));
            Ramp10(0,5,Land(1,q=>q.x<14.5f),3,out _);
        }
        Console.WriteLine("PASS ramp angle, ms per search "+watch10.ElapsedMilliseconds/40f);
    }
    // The walk goes over the steps up to the path, with the deck at one end and the path at the other.
    foreach(float level in new[]{2f,4f}){
        var pier10=Of10(Deck10(home,0,(1,.5f)));var made=Stairs.Of(pier10,new Site{lanes=new List<Lane>{Way10(16,-5,16,15,level)}});
        var zone10=ZoneLayout.Create(pier10,false,made);Is(zone10.walks.Count==1,"one walk to the path");
        float end=float.MinValue,at=0,edge10=float.MinValue;
        for(int k=0;k<zone10.walks[0].Count;k++){
            var q10=zone10.walks[0][k];if(q10.x>end){end=q10.x;at=zone10.walkLevels[0][k];}
            if(q10.x<9.6f)edge10=zone10.walkLevels[0][k];
        }
        Is(end>15.98f&&end<16.02f&&Near(at,level)&&Near(edge10,3),"walk to the path "+end+" "+at);
    }

    // What is built on the way to a path: a floor without gaps from the deck to the path, down, up and level, nothing over the path itself.
    int built10=0;
    foreach(bool aslant in new[]{false,true})foreach(float level in new[]{-1.5f,1,1.1f,2,2.85f,3,3.1f,4,4.9f,6})foreach(float gapTo in new[]{.4f,1.6f,5.2f,11})foreach(float wideness in new[]{1f,2.6f}){
        float slip=aslant?3:0;
        var strip10=new Lane{from=new Vector3(11+gapTo-slip,level,-5),to=new Vector3(11+gapTo+slip,level,15),width=2};
        var pier10=Of10(Deck10(home,0,(1,.5f)));pier10.parts[0].style.entryWidth=wideness;pier10.parts[0].style.Ensure(4);
        var made=Stairs.Of(pier10,new Site{lanes=new List<Lane>{strip10}},out var aims);
        if(made.Count==0){Is(aims[0].reason!=null||aims[0].free<.01f,"refusal without a reason");continue;}
        built10++;string name=$"built {aslant} {level} {gapTo} {wideness} ";
        var f=made[0].flight;var lane10=strip10.Outline();
        // Climbs inside the pier have checks of their own above.
        if(f.bare||f.within)continue;
        var blocks=new List<Block>();var look=new Style{rail=true,railBar=true,rim=0};look.Ensure(4);
        FlightShape.Build(f,look,blocks.Add);
        var posts10=new List<(Vector2 at,float top)>();
        FlightShape.Support(f,look,home,new List<List<Vector2>>(),new List<Vector2>(),(at,top)=>posts10.Add((at,top)),blocks.Add);
        foreach(var item in blocks)foreach(var tip in item.top){
            Is(!float.IsNaN(tip.y)&&tip.y<f.high+look.railHeight+.1f,name+"corner");
            Is(tip.x>9.9f&&Math.Abs(tip.z-5)<f.width*.5f+.1f,name+"beside the way "+tip+" "+item.kind+" "+item.depth+" run "+f.run+" "+f.kind);
            Is(f.run<.11f||!Picking.Contains(lane10,new Vector2(tip.x-.12f,tip.z)),name+"over the path "+tip);
        }
        foreach(var (at,top) in posts10)Is(at.x>10&&at.x<10+f.run+.01f&&top<f.high&&!Picking.Contains(lane10,new Vector2(at.x-.02f,at.y)),name+"post "+at);
        Is(posts10.Count>1||f.run<FlightShape.Sliver,name+"no posts");
        // Both sides are held along the whole way, a pad right under its middle.
        if(f.run>=FlightShape.Sliver)foreach(int side17 in new[]{-1,1}){
            var line17=posts10.FindAll(p=>(p.at.y-5)*side17>0&&Math.Abs(p.at.y-5)>f.width*.5f-look.diameter).ConvertAll(p=>Vector2.Dot(p.at-f.foot,f.inward));line17.Sort();
            if(f.width<1.3f&&line17.Count==0)continue;
            Is(line17.Count>0&&line17[0]<1.3f&&line17[^1]>f.run-1.3f,name+"ends held");
            for(int i=1;i<line17.Count;i++)Is(line17[i]-line17[i-1]<FlightShape.Bay+.01f,name+"long span "+(line17[i]-line17[i-1]));
            for(int i=1;i+1<f.pieces.Count;i++)if(f.pieces[i].pad)Is(line17.Exists(d=>Math.Abs(d-(f.pieces[i].near+f.pieces[i].far)*.5f)<.01f),name+"pad without a post");
        }
        // Someone walking along the middle always has a board under the feet, and no step is higher than a riser.
        float last=3;
        for(float d=.02f;d<aims[0].target.x-10-.02f;d+=.05f){
            var feet=new Vector2(10+d,5);float top=float.MinValue;
            foreach(var item in blocks){
                if(item.kind!=Timber.Board)continue;
                var ring10=new List<Vector2>();foreach(var q10 in item.top)ring10.Add(new Vector2(q10.x,q10.z));
                if(!Picking.Contains(ring10,feet))continue;
                // Upright boards are thin, the tread behind them is the floor.
                float y=0;foreach(var q10 in item.top)y+=q10.y/item.top.Length;
                top=Math.Max(top,y);
            }
            if(top==float.MinValue)continue;
            Is(Math.Abs(top-last)<.24f,name+"jump at "+d+" "+last+" "+top);last=top;
        }
        Is(Math.Abs(last-level)<.2f,name+"last board "+last);
        int holes10=0;for(float d=.05f;d<f.run-.05f;d+=.05f){
            bool over=false;
            foreach(var item in blocks)if(item.kind==Timber.Board){
                var ring10=new List<Vector2>();foreach(var q10 in item.top)ring10.Add(new Vector2(q10.x,q10.z));
                over|=Picking.Contains(ring10,new Vector2(10+d,5));
            }
            if(!over)holes10++;
        }
        Is(holes10<=f.run/.05f*.12f,name+"holes in the floor "+holes10);
        if(aslant&&f.wedge!=null){
            foreach(var q10 in f.wedge)Is(!Picking.Contains(lane10,new Vector2(q10.x-(f.run<.11f?.15f:.01f),q10.y)),name+"corner over the path");
            Is(f.tip!=null,name+"way beyond the floor");
        }
        // The walk: no two points in one place, and the slope only where the steps are.
        var zone10=ZoneLayout.Create(pier10,false,made);Is(zone10.walks.Count==1,name+"walk");
        var walk10=zone10.walks[0];float lowest=float.MaxValue,highest=float.MinValue;
        for(int k=0;k<walk10.Count;k++){
            Is((walk10[k]-walk10[(k+1)%walk10.Count]).magnitude>.004f,name+"double point");
            lowest=Math.Min(lowest,zone10.walkLevels[0][k]);highest=Math.Max(highest,zone10.walkLevels[0][k]);
        }
        Is(Near(lowest,Math.Min(3,level))&&Near(highest,Math.Max(3,level)),name+"walk heights "+lowest+" "+highest);
    }
    Is(built10>60,"few ways built "+built10);
    // The path touches the deck by a corner: the gap beside it is floored, and the walk reaches the middle of the exit.
    {
        var pier10=Of10(Deck10(home,0,(1,.5f)));
        foreach(float slip in new[]{-3f,3f}){
            var strip10=new Lane{from=new Vector3(11.6f-slip*2,3,-5),to=new Vector3(11.6f+slip*2,3,15),width=2};
            var made=Stairs.Of(pier10,new Site{lanes=new List<Lane>{strip10}},out var aims);
            Is(made.Count==1&&aims[0].free<.05f&&made[0].flight.wedge!=null&&made[0].flight.run<.11f&&aims[0].target.x>10.2f,"corner touch "+slip+" "+aims[0].free+" "+aims[0].reason);
            var zone10=ZoneLayout.Create(pier10,false,made);
            Is(zone10.walks.Count==1&&Picking.Contains(zone10.walks[0],aims[0].target),"walk at a corner");
        }
        // A corner beside the axis of the exit is no way anywhere.
        var aside=new Site{lanes=new List<Lane>{Way10(11,5.3f,11,20,3)}};
        Is(Stairs.Of(pier10,aside,out var none).Count==0&&none[0].kind==AimKind.None,"path beside the axis");
        var flushed=Stairs.Of(pier10,new Site{lanes=new List<Lane>{Way10(11,-5,11,15,3)}},out var level10);
        Is(flushed.Count==1&&flushed[0].flight.bare&&level10[0].kind==AimKind.Path&&level10[0].reason==null,"path along the deck");
        int drawn=0;FlightShape.Build(flushed[0].flight,new Style{rail=true},_=>drawn++);
        FlightShape.Support(flushed[0].flight,new Style{posts=true},home,new List<List<Vector2>>(),new List<Vector2>(),(_,_)=>drawn++,_=>drawn++);
        Is(drawn==0,"something is built over a path that touches the deck");
    }
    // The time to look again: often while the water is not known, once when it is, and always at an end.
    foreach(int known10 in new[]{0,100,1185,int.MaxValue}){
        var check=new Recheck();Is(!check.Due(),"looks before the start");check.Start();
        int frames=0,looks=0,last=0;bool final=false;
        while(check.Active&&frames<5000){
            frames++;if(!check.Due())continue;
            Is(looks==0?frames==Recheck.First:frames-last<=Recheck.Period,"a gap of "+(frames-last));
            looks++;last=frames;final=check.Last;check.Done(frames<known10);
        }
        Is(frames==(known10==0?60:known10==100?120:Recheck.Term)&&final==(known10>1000)&&looks<=40,"stopped at "+frames+" after "+looks);
        Is(!check.Due(),"looks after the end");check.Start();Is(check.Active&&!check.Due(),"second start");
    }
    // A path that shows up late or goes away changes the ways, once it is seen twice. The water does not.
    {
        var pier10=Of10(Deck10(home,0,(1,.5f)));var lanes10=new List<Lane>{Way10(16,-5,16,15,2)};
        string Seen(Site site){Stairs.Of(pier10,site,out var aims);return Stairs.Paths(aims);}
        string none=Seen(Land()),wet=Seen(Land(1,_=>false)),found10=Seen(new Site{lanes=lanes10});
        Is(none==wet&&none!=found10&&found10==Seen(new Site{lanes=lanes10}),"paths told apart");
        var watch=new Watch();
        Is(!watch.Change(1,found10)&&!watch.Change(2,none)&&!watch.Change(1,none)&&!watch.Change(1,found10)&&watch.Change(1,found10)&&!watch.Change(1,found10),"seen twice");
        // The lane and the place on it are carried along.
        var curved=Lane.Pieces(at=>new Vector3(16,2,-5+20*at),2,false,77);
        Stairs.Of(pier10,new Site{lanes=curved},out var marked);
        Is(marked[0].lane==77&&Near(marked[0].curve,.5f)&&Near(marked[0].target.x,15),"place on the lane "+marked[0].curve);
    }
    // The areas cannot follow for a while, the park area is not there yet. Nothing is joined to the old ones until they do,
    // though the paths are the same as at loading. The tries are few, and the one that works draws the pier.
    foreach(int fault in new[]{0,1,2}){
        var renewal=new Renewal();renewal.Need(1);
        string zone10="old",view="old";int syncs=0,shows=0,ties=0,reports=0;float healed=75,first=-1,last=-99;
        for(float now=0;now<150;now++){
            // One second of the upkeep, the way KeepExits goes about it.
            if(renewal.Waits(1)){
                Is(ties==0,"joined while waiting");
                if(!renewal.Due(1,now))continue;
                Is(syncs==0||now-last>=Renewal.Shortest,"tries too often");last=now;
                bool done=renewal.Run(1,now,false,()=>{
                    syncs++;
                    if(now<healed&&fault==0)return ZoneSync.Refused;
                    if(now<healed&&fault==1){if(now>30)zone10="new";throw new Exception("areas, some of them done");}
                    if(zone10=="new")return ZoneSync.Same;
                    zone10="new";return ZoneSync.Changed;
                },()=>{
                    if(now<healed&&fault==2)throw new Exception("rails");
                    shows++;view="new";
                },_=>reports++);
                Is(done==now>=healed&&done!=renewal.Waits(1),"outcome at "+now);
                if(!done)Is(view=="old","the look changed without the areas");
                continue;
            }
            if(first<0)first=now;
            Is(zone10=="new"&&view=="new","joined to old areas");ties++;
        }
        Is(shows==1&&first>=healed&&first<=healed+Renewal.Longest+1&&syncs<=8&&ties>40,"recovery "+fault+": "+syncs+" tries, "+shows+" drawn, first "+first);
        Is(fault!=0||reports==1,"the refusal is told once, not "+reports);
        // Nothing to do is a success too, and it does not draw anything.
        renewal.Need(2);Is(renewal.Run(2,0,false,()=>ZoneSync.Same,()=>shows++,_=>reports++)&&!renewal.Waits(2)&&shows==1,"same areas");
        Is(renewal.Run(2,0,true,()=>ZoneSync.Same,()=>shows++,_=>reports++)&&shows==2,"same areas, other stairs");
        renewal.Need(3);renewal.Forget(3);Is(!renewal.Waits(3)&&!renewal.Due(3,99),"a pier that is gone");
    }
    // The walkers' line of a walkway: on the axis at the height of its deck, down the stairs by their profile, and only through marked exits.
    {
        int nets=0,ends10=0;float steepest=0;
        Part Walk10(List<Vector2> axis,float wide,float up,params (int edge,float t)[] exits){
            var part=Deck10(WalkPath.Outline(axis,wide),up,exits);part.axis=new List<Vector2>(axis);part.pathWidth=wide;return part;
        }
        // A walkway of n points has the outline left 0..n-1, right n-1..0: edge n-1 is the far end, 2n-1 the near one.
        WalkNet Net(Plan plan,Site site,out List<Aim> aims,out List<Link> made,float longest=32){
            made=Stairs.Of(plan,site,out aims);var net=WalkNet.Create(plan,made,aims,site?.ground,longest);nets++;
            Is(net.Text()==WalkNet.Create(plan.Copy(),Stairs.Of(plan.Copy(),site,out var again),again,site?.ground,longest).Text(),"line counted twice");
            foreach(var span in net.spans){
                var a=net.spots[span.from].at;var b=net.spots[span.to].at;float run=new Vector2(b.x-a.x,b.z-a.z).magnitude;
                Is(run>.05f&&run<=longest+.01f,"length of a span "+run);
                steepest=Math.Max(steepest,Math.Abs(b.y-a.y)/run);
                // Heights in between, not only at the nodes.
                for(int k=0;k<=8;k++){
                    var p=Vector3.Lerp(a,b,k/8f);float want=net.Height(new Vector2(p.x,p.z),out _);
                    Is(Math.Abs(want-p.y)<.12f,"line off the floor by "+(want-p.y)+" at "+p);
                    if(site?.ground!=null){float over=p.y-site.ground(new Vector2(p.x,p.z));Is(over>span.low-.6f&&over<span.high+.6f,"height over the land");}
                }
            }
            foreach(var spot in net.spots)Is(!float.IsNaN(spot.at.x+spot.at.y+spot.at.z)&&net.spans.Exists(s=>net.spots[s.from].Equals(spot)||net.spots[s.to].Equals(spot)),"node without a span");
            return net;
        }
        // Loose ends lie inside the walking area, where the game joins them by itself.
        void Ends(WalkNet net,Plan plan,List<Link> made,string what){
            var zones=ZoneLayout.Create(plan,false,made);
            for(int n=0;n<net.spots.Count;n++){
                if(net.spans.FindAll(s=>s.from==n||s.to==n).Count!=1)continue;
                var p=net.spots[n].at;var q10=new Vector2(p.x,p.z);
                Is(zones.walks.Exists(zone=>Picking.Contains(zone,q10)),what+" end outside the walking area "+p);ends10++;
            }
        }
        var straight=new List<Vector2>{new(0,0),new(30,0)};var bent10=new List<Vector2>{new(0,0),new(20,0),new(20,15),new(40,25)};
        // Hills, a river and a slope below change nothing but the height over the land.
        var lands=new List<Func<Vector2,float>>{_=>1,q=>1+(float)Math.Sin(q.x*.4f)*1.5f,q=>q.x>10&&q.x<25?-8:2.5f,q=>q.x*.1f-2};
        string line0=null;
        foreach(var land in lands)foreach(float up in new[]{0f,-2.5f,4f}){
            var pier10=Of10(Walk10(bent10,4,up));
            var net=Net(pier10,new Site{ground=land,dry=_=>true},out _,out var made);
            Is(net.Groups()==1&&net.spans.Count==3&&net.gaps.Count==0&&made.Count==0,"plain walkway "+net.spans.Count);
            foreach(var spot in net.spots)Is(Near(spot.at.y,3+up)&&spot.part==0,"height of the axis "+spot.at.y);
            Ends(net,pier10,made,"plain");
            if(up==0){line0=line0??net.Text();Is(line0==net.Text(),"the land moved the line");}
            if(land==lands[2]){float deepest=float.MinValue;foreach(var s in net.spans)deepest=Math.Max(deepest,s.high);Is(Near(deepest,11+up),"over the river "+deepest);}
        }
        Is(Net(Of10(Walk10(bent10,4,0)),Land(),out _,out _,8).spans.TrueForAll(s=>s.Axis),"cut spans");
        // A contour without an axis has no line, whatever its exits.
        Is(Net(Of10(Deck10(home,0,(1,.5f))),rich,out _,out _).spans.Count==0,"line on a plain contour");
        // One marked end: the line goes down there, the other end stays inside. Nothing leaves through an unmarked side.
        foreach(int side in new[]{0,1,2,3}){
            var pier10=Of10(Walk10(straight,4,0,(side,.5f)));
            var net=Net(pier10,Land(),out var aims,out var made);
            Is(made.Count==1&&aims[0].kind==AimKind.Ground&&net.Groups()==1,"exit on side "+side+" "+net.Groups()+" "+string.Join(",",net.gaps));
            float lowest=99;int beyond=0;
            foreach(var spot in net.spots){
                lowest=Math.Min(lowest,spot.at.y);var q10=new Vector2(spot.at.x,spot.at.z);
                if(Picking.Contains(pier10.parts[0].points,q10))continue;
                beyond++;Is(Math.Abs(Vector2.Dot(q10-aims[0].center,aims[0].Along))<.05f&&Vector2.Dot(q10-aims[0].center,aims[0].outward)>-.05f,"left the pier beside the exit "+spot.at);
            }
            Is(beyond>0&&Near(lowest,1)&&net.spans.Exists(s=>!s.Axis),"foot of the stairs "+lowest);
            Ends(net,pier10,made,"side "+side);
        }
        // To a path and to a sidewalk: the line ends where the join of the exit starts, at the height of the path.
        foreach(float level in new[]{1f,3,4.5f})foreach(bool aslant in new[]{false,true}){
            var pier10=Of10(Walk10(straight,4,0,(1,.5f)));float slip=aslant?3:0;
            var net=Net(pier10,new Site{lanes=new List<Lane>{new Lane{from=new Vector3(36-slip,level,-10),to=new Vector3(36+slip,level,10),width=2}}},out var aims,out var made);
            Is(aims[0].kind==AimKind.Path&&net.Groups()==1&&net.spots.Exists(s=>(s.at-new Vector3(aims[0].target.x,level,aims[0].target.y)).magnitude<.03f),"line to the path "+level+" "+aslant);
            Ends(net,pier10,made,"path");
        }
        // Two walkways end to end, at every height and with the exit on either: one line that climbs.
        foreach(float up in new[]{0f,.1f,.5f,1.5f,-1.5f,3.2f,-4.8f})foreach(bool later10 in new[]{false,true}){
            var pier10=Of10(later10?Walk10(straight,4,0):Walk10(straight,4,0,(1,.5f)),
                later10?Walk10(new List<Vector2>{new(30,0),new(60,0)},4,up,(3,.5f)):Walk10(new List<Vector2>{new(30,0),new(60,0)},4,up));
            var net=Net(pier10,Land(-20),out var aims,out var made);
            Is(aims[0].kind==AimKind.Deck&&aims[0].reason==null,"walkways meet "+aims[0].reason);
            Is(net.Groups()==1&&net.gaps.Count==0,"one line over "+up+": "+net.Groups()+" "+string.Join(",",net.gaps));
            Is(net.spots.Exists(s=>s.at.x<1&&Near(s.at.y,3))&&net.spots.Exists(s=>s.at.x>59&&Near(s.at.y,3+up)),"both ends at their decks");
            Ends(net,pier10,made,"two walkways "+up);
        }
        // Without an exit they stay apart, even at one height.
        Is(Net(Of10(Walk10(straight,4,0),Walk10(new List<Vector2>{new(30,0),new(60,0)},4,0)),Land(),out _,out _).Groups()==2,"joined without an exit");
        // Off a wide deck: the line starts on the deck and goes along the walkway. The stairs may be cut into either.
        foreach(float up in new[]{1.5f,-1.5f}){
            var pier10=Of10(Deck10(home,0,(1,.5f)),Walk10(new List<Vector2>{new(10,5),new(40,5)},4,up));
            var net=Net(pier10,Land(-20),out _,out var made);
            Is(net.Groups()==1&&net.spots.Exists(s=>s.part==0&&Near(s.at.y,3))&&net.spots.Exists(s=>s.at.x>39),"from a deck to a walkway "+up);
            Ends(net,pier10,made,"deck and walkway");
        }
        // Stairs cut into the walkway from its side leave a hole across the axis. The line stops there and says so.
        {
            var pier10=Of10(Walk10(straight,5,1.5f,(0,.5f)),Deck10(Square(10,2.5f,20,12),0));
            var net=Net(pier10,Land(-20),out var aims,out var made);
            Is(made.Count==1&&!made[0].flight.outside&&net.gaps.Count>0,"hole across the axis "+made.Count+" "+net.gaps.Count);
            foreach(var span in net.spans)if(span.Axis){
                var p=(net.spots[span.from].at+net.spots[span.to].at)*.5f;
                Is(!Picking.Contains(made[0].flight.cut,new Vector2(p.x,p.z)),"line over the hole");
            }
        }
        // An exit beside a long ramp cannot be reached straight from the axis: two pieces, and it is said.
        {
            var pier10=Of10(Walk10(bent10,4,0,(0,.3f)),Walk10(new List<Vector2>{new(-20,0),new(0,0)},4,-2.2f,(1,.5f)));
            var net=Net(pier10,Land(),out _,out _);Is(net.Groups()==2&&net.gaps.Count==1,"exit beside a ramp "+net.Groups()+" "+net.gaps.Count);
        }
        // Too high for stairs: the exit is marked but refused, so nothing goes out there. An exit taken away leaves the plain line.
        {
            var high10=Of10(Walk10(straight,4,-4,(1,.5f)),Walk10(new List<Vector2>{new(30,0),new(60,0)},4,4));
            var net=Net(high10,Land(-20),out var aims,out _);
            Is(aims[0].reason!=null&&net.Groups()==2&&net.spans.TrueForAll(s=>s.Axis),"line through a refused exit "+aims[0].reason+" "+net.Groups());
            var pier10=Of10(Walk10(straight,4,0,(0,.4f)));string with=Net(pier10,Land(),out _,out _).Text();
            pier10.parts[0].style.entries.Clear();
            string without=Net(pier10,Land(),out _,out _).Text();
            Is(with!=without&&without==Net(Of10(Walk10(straight,4,0)),Land(),out _,out _).Text(),"exit taken away");
        }
        // A turned pier gives the same line turned.
        for(int n=0;n<60;n++){
            float angle=n*.37f,cos=(float)Math.Cos(angle),sin=(float)Math.Sin(angle);
            Vector2 Spin(Vector2 p)=>new Vector2(700+p.x*cos-p.y*sin,-900+p.x*sin+p.y*cos);
            float up=(n%5-2)*1.1f;
            var flat10=Of10(Walk10(bent10,4,0,(3,.5f),(0,.8f)),Walk10(new List<Vector2>{new(-20,0),new(0,0)},4,up,(1,.5f)));
            var round=Of10(Walk10(bent10.ConvertAll(Spin),4,0,(3,.5f),(0,.8f)),Walk10(new List<Vector2>{Spin(new(-20,0)),Spin(new(0,0))},4,up,(1,.5f)));
            var a=Net(flat10,Land(),out _,out _);var b=Net(round,Land(),out _,out var made);
            Is(a.spots.Count==b.spots.Count&&a.spans.Count==b.spans.Count&&a.Groups()==1,"turned line "+n+" "+a.spots.Count+" "+b.spots.Count+" "+a.Groups()+" "+string.Join(",",a.gaps)+" | "+string.Join(" ",a.spots.ConvertAll(s=>s.at.ToString()))+" | "+string.Join(" ",a.spans.ConvertAll(s=>s.from+"-"+s.to+(s.Axis?"":"e"))));
            for(int k=0;k<a.spots.Count;k++){
                var p=Spin(new Vector2(a.spots[k].at.x,a.spots[k].at.z));var q10=b.spots[k].at;
                Is((p-new Vector2(q10.x,q10.z)).magnitude<.05f&&Math.Abs(q10.y-a.spots[k].at.y)<.05f,"turned node "+n);
            }
            Ends(b,round,made,"turned");
        }
        // On a walkway wide enough for a field in the middle the axis leaves the walking area, its ends do not.
        {
            var pier10=Of10(Walk10(straight,14,0));var net=Net(pier10,Land(),out _,out var made);Ends(net,pier10,made,"wide");
            Is(!ZoneLayout.Create(pier10,false,made).walks.Exists(zone=>Picking.Contains(zone,new Vector2(15,0))),"the middle of a wide walkway is walked now");
        }
        // With a park the lawn may take the middle, but the ends of the axis stay in the walking area around it.
        foreach(float broad10 in new[]{2f,4,8,14,20,30}){
            var pier10=Of10(Walk10(straight,broad10,0));var net=Net(pier10,Land(),out _,out var made);var zones=ZoneLayout.Create(pier10,true,made);
            Is(zones!=null&&net.spots.TrueForAll(s=>zones.walks.Exists(z=>Picking.Contains(z,new Vector2(s.at.x,s.at.z)))),"end on the lawn, width "+broad10);
            Is(broad10<14||zones.parks.Count>0,"no lawn at width "+broad10);
        }
        Is(steepest<.75f,"steep line "+steepest);
        Console.WriteLine($"PASS walkers' line: {nets} lines, {ends10} loose ends inside walking areas, steepest {steepest:F2}");
    }
    // The net along the axes: what there is becomes what there should be, and whatever the player has joined to it stays.
    {
        // Everything a pier has, the way the game would hold it. Paths of the player are only marked at the nodes.
        var spots10=new List<AxisMatch.Node>();var laid10=new List<AxisPlan.Edge>();int changes=0;
        AxisMatch Step10(AxisPlan plan){
            var match=AxisMatch.Of(plan,spots10,laid10);changes++;
            var next=new List<AxisMatch.Node>();var edges=new List<AxisPlan.Edge>();
            for(int i=0;i<plan.nodes.Count;i++){
                int from=match.nodes[i];var old=from<0?default:spots10[from];
                next.Add(new AxisMatch.Node{at=from>=0&&old.foreign?old.at:plan.nodes[i],shared=old.shared,foreign=old.foreign});
            }
            foreach(var edge in plan.edges)edges.Add(edge);
            foreach(int i in match.freeNodes)next.Add(new AxisMatch.Node{at=spots10[i].at,shared=true,loose=true});
            for(int i=0;i<spots10.Count;i++){
                bool used=match.nodes.Contains(i),dropped=match.dropNodes.Contains(i),freed=match.freeNodes.Contains(i);
                Is((used?1:0)+(dropped?1:0)+(freed?1:0)<=1,"node used twice");
                Is(!dropped||!spots10[i].shared,"somebody's node taken away");
                if(!used&&!dropped&&!freed){Is(spots10[i].loose||spots10[i].foreign,"forgotten node");if(spots10[i].loose)next.Add(spots10[i]);}
            }
            for(int e=0;e<laid10.Count;e++)Is(match.edges.Contains(e)!=match.dropEdges.Contains(e),"edge neither kept nor dropped");
            spots10=next;laid10=edges;
            Is(AxisMatch.Of(plan,spots10,laid10).Same,"not at rest after a change");
            return match;
        }
        Part Way20(List<Vector2> axis,float up,params (int edge,float t)[] exits){
            var part=Deck10(WalkPath.Outline(axis,4),up,exits);part.axis=new List<Vector2>(axis);part.pathWidth=4;return part;
        }
        AxisPlan Axis10(Plan plan,Site site,Func<Vector2,float> land=null){
            var made=Stairs.Of(plan,site,out var aims);var axis=AxisPlan.Of(plan,made,aims,land??site?.ground);
            var zones=ZoneLayout.Create(plan,false,made);
            for(int n=0;n<axis.nodes.Count;n++){
                var p=axis.nodes[n];var q10=new Vector2(p.x,p.z);
                // Ends lie in the area, there the game joins the two.
                if(axis.edges.FindAll(e=>e.from==n||e.to==n).Count==1)Is(zones.walks.Exists(z=>Picking.Contains(z,q10)),"end of the net outside the area "+p);
                float off10=99;foreach(var part in plan.parts)for(int k=1;k<part.axis.Count;k++){var s=part.axis[k]-part.axis[k-1];off10=Math.Min(off10,(part.axis[k-1]+s*Mathf.Clamp01(Vector2.Dot(q10-part.axis[k-1],s)/s.sqrMagnitude)-q10).magnitude);}
                Is(off10<.05f,"net off the axis "+p);
            }
            foreach(var e in axis.edges)Is((axis.nodes[e.from]-axis.nodes[e.to]).magnitude<8.1f,"long edge");
            return axis;
        }
        var line=new List<Vector2>{new(0,0),new(40,0),new(40,30)};
        foreach(float up in new[]{-2.5f,0,4}){
            foreach(var land in new Func<Vector2,float>[]{_=>1,q=>q.x>10&&q.x<30?-6:2.4f,q=>q.x*.2f-4}){
                spots10.Clear();laid10.Clear();
                var axis=Axis10(Of10(Way20(line,up)),new Site{ground=land,dry=_=>true});
                Is(axis.nodes.TrueForAll(p=>Near(p.y,3+up)),"net leaves the deck");
                foreach(var e in axis.edges){var a=axis.nodes[e.from];var b=axis.nodes[e.to];Is(Near(e.over,3+up-land(new Vector2((a.x+b.x)*.5f,(a.z+b.z)*.5f))),"height over the land "+e.over);}
                var first=Step10(axis);Is(first.nodes.TrueForAll(i=>i<0)&&first.edges.Count>=9&&!first.Same,"first net");
                Is(Step10(Axis10(Of10(Way20(line,up)),new Site{ground=land,dry=_=>true})).Same,"counted again after loading");
            }
        }
        // An exit in the side adds a node of its own and nothing outside. Taken away, the net is the old one.
        {
            spots10.Clear();laid10.Clear();
            var bare10=Axis10(Of10(Way20(line,0)),Land());Step10(bare10);
            var exit=Axis10(Of10(Way20(line,0,(0,.33f))),Land());
            Is(exit.nodes.TrueForAll(p=>Near(p.y,3)),"net goes out through the exit");
            var match=Step10(exit);Is(!match.Same&&match.edges.FindAll(i=>i>=0).Count>=3,"most of the net stays "+match.edges.FindAll(i=>i>=0).Count);
            match=Step10(bare10);Is(spots10.Count==bare10.nodes.Count&&laid10.Count==bare10.edges.Count,"exit taken away");
            // The land is dug away under the deck: the same edges at another height.
            var dug=Axis10(Of10(Way20(line,0)),Land(-3));match=AxisMatch.Of(dug,spots10,laid10);
            Is(match.raise.Count==dug.edges.Count&&match.dropEdges.Count==0&&!match.edges.Contains(-1),"land changed");
        }
        // A path of the player at a node: it stays when the pier goes, and the next pier in the same place takes it again.
        {
            spots10.Clear();laid10.Clear();
            var bare10=Axis10(Of10(Way20(line,0)),Land());Step10(bare10);
            int at10=bare10.nodes.FindIndex(p=>p.x>10&&p.x<20);var node=spots10[at10];node.shared=true;spots10[at10]=node;
            var gone=Step10(new AxisPlan());
            Is(gone.freeNodes.Count==1&&gone.dropNodes.Count==bare10.nodes.Count-1&&gone.dropEdges.Count==bare10.edges.Count&&spots10.Count==1&&spots10[0].loose,"pier taken away");
            Is(Step10(new AxisPlan()).Same&&spots10.Count==1,"a node of nobody is left alone");
            var back=Step10(bare10);Is(back.nodes[at10]==0&&!back.Same&&spots10.Count==bare10.nodes.Count&&spots10[at10].shared&&!spots10[at10].loose,"node taken again");
            // Another pier elsewhere does not touch it.
            node=spots10[at10];spots10.Clear();laid10.Clear();node.loose=true;spots10.Add(node);
            Step10(Axis10(Of10(Way20(line.ConvertAll(p=>p+new Vector2(0,100)),0)),Land()));Is(spots10.Exists(s=>s.loose&&s.at==node.at),"somebody else's node taken");
            // The game has merged a node with the player's one: nothing to do, and it is not ours to take away.
            spots10.Clear();laid10.Clear();Step10(bare10);node=spots10[at10];node.foreign=node.shared=true;spots10[at10]=node;
            Is(Step10(bare10).Same,"merged node laid again and again");
            var last=AxisMatch.Of(new AxisPlan(),spots10,laid10);Is(!last.dropNodes.Contains(at10)&&!last.freeNodes.Contains(at10)&&last.dropEdges.Count==bare10.edges.Count,"merged node taken away");
        }
        // No axis, no net. Two walkways joined by an exit: both have theirs, the stairs between them belong to the area.
        Is(AxisPlan.Of(Of10(Deck10(home,0,(1,.5f))),new List<Link>(),new List<Aim>(),_=>1).edges.Count==0,"net on a plain contour");
        {
            spots10.Clear();laid10.Clear();
            var two=Axis10(Of10(Way20(new List<Vector2>{new(0,0),new(30,0)},0,(1,.5f)),Way20(new List<Vector2>{new(30,0),new(60,0)},1.5f)),Land(-20));
            Step10(two);Is(two.nodes.Exists(p=>Near(p.y,3))&&two.nodes.Exists(p=>Near(p.y,4.5f)),"two walkways");
        }
        Console.WriteLine($"PASS net along the axes: {changes} changes");
    }
    // Areas are used again in order, of the same kind only, and none is left over or used twice.
    {
        var use=ZoneMatch.Reuse(new List<bool>{false,true,false,false},new List<bool>{false,false,true,true},out var spare);
        Is(string.Join(",",use)=="0,2,1,-1"&&string.Join(",",spare)=="3","areas "+string.Join(",",use));
        use=ZoneMatch.Reuse(new List<bool>{false},new List<bool>{false,false},out spare);
        Is(use[0]==0&&use[1]==-1&&spare.Count==0,"new area");
        var spots10=new List<Vector3>{new(0,1,0),new(1,1,0),new(1,2,1)};var line=new List<Vector2>{new(0,0),new(1,0),new(1,1)};
        Is(ZoneMatch.Same(spots10,line,k=>k<2?1:2)&&!ZoneMatch.Same(spots10,line,_=>1)&&!ZoneMatch.Same(spots10,line.GetRange(0,2),_=>1),"same area");
    }
    // The game's own division of an area into triangles and the lanes it lays through them. The walk over the stairs has to survive it,
    // hang together from the deck to the far end, and be joined to the path without leaving the floor.
    {
        int areas=0,joins=0,most10=0;
        void Whole(Plan plan,Site site,string what){
            var made=Stairs.Of(plan,site,out var aims);
            foreach(bool park in new[]{false,true}){
                var zones=ZoneLayout.Create(plan,park,made);
                var graphs=new List<List<Func<float,Vector3>>>();
                for(int z=0;z<zones.walks.Count;z++){
                    var ring=zones.walks[z];var spots=new List<Vector3>();
                    for(int k=0;k<ring.Count;k++)spots.Add(new Vector3(ring[k].x,zones.walkLevels[z][k],ring[k].y));
                    most10=Math.Max(most10,ring.Count);
                    var cut=GameArea.Triangles(spots);
                    Is(cut.Count==ring.Count-2,what+" zone "+z+" of "+ring.Count+" points gives "+cut.Count+" triangles "+string.Join(" ",spots));
                    var lanes=GameArea.Lanes(spots,cut,out int groups);
                    Is(groups==1,what+" zone falls into "+groups);
                    graphs.Add(lanes);areas++;
                }
                foreach(var aim in aims){
                    if(aim.kind!=AimKind.Path&&aim.kind!=AimKind.Sidewalk)continue;
                    float deck=plan.Level(aim.part);bool joined=false;
                    for(int z=0;z<zones.walks.Count&&!joined;z++){
                        if(!Tie.Find(aim,deck,zones.walks[z],graphs[z],out var tie))continue;
                        joined=true;
                        Is(Near(tie.a.x,aim.target.x)&&Near(tie.a.z,aim.target.y)&&Near(tie.a.y,deck+aim.delta),what+" join starts off the path");
                        Is((tie.d-graphs[z][tie.lane](tie.at)).magnitude<.001f,what+" join ends off the area");
                        // The rails stand on the edge of the deck. The way crosses that edge only inside the exit.
                        for(int k=0;k<=200;k++){
                            var spot=tie.Point(k/200f);var flat10=new Vector2(spot.x,spot.z)-aim.center;
                            float side=Math.Abs(Vector2.Dot(flat10,aim.Along)),depth=Vector2.Dot(flat10,aim.outward);
                            Is(Picking.Contains(zones.walks[z],new Vector2(spot.x,spot.z))||side<aim.width*.5f&&depth>-.31f,what+" join leaves the walk at "+spot);
                        }
                        Is((tie.d-tie.a).magnitude<14,what+" long join "+(tie.d-tie.a).magnitude);
                    }
                    Is(joined,what+" is not joined, park "+park+" to "+aim.target+": "+string.Join(" ",zones.walks.ConvertAll(ring=>string.Join(",",ring)+" |")));joins++;
                }
                foreach(var link in made)if(link.partB>=0){
                    // One area holds both decks and nothing in it is steeper than the stairs.
                    int over=zones.walkLevels.FindIndex(levels=>levels.Exists(y=>Near(y,link.flight.low))&&levels.Exists(y=>Near(y,link.flight.high)));
                    Is(over>=0,what+" no area over the stairs");
                }
            }
        }
        // The nearest lane lies behind a rail: the way goes to a farther one that is reached through the exit.
        {
            var bent=new List<Vector2>{new(0,0),new(12,0),new(12,2),new(2,2),new(2,4),new(12,4),new(12,6),new(0,6)};
            var exit=new Aim{kind=AimKind.Path,center=new Vector2(10,1),target=new Vector2(11.5f,1.8f),outward=new Vector2(1,0),width=2};
            var paths10=new List<Func<float,Vector3>>{t=>new Vector3(11-t,0,4.2f),t=>new Vector3(6-t*3,0,1)};
            Is(Tie.Find(exit,0,bent,paths10,out var round)&&round.lane==1&&round.at==0,"join through a rail "+round.lane);
            Is(!Tie.Find(exit,0,bent,paths10.GetRange(0,1),out _),"join where there is no way");
        }
        foreach(float up in new[]{1.5f,-1.5f,.3f,3f,-4.9f})foreach(float t in new[]{.2f,.5f,.83f})
            Whole(Of10(Deck10(home,0,(1,t)),Deck10(Square(10,0,20,10),up)),Land(),"decks "+up+" "+t);
        Whole(Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,11.5f,10),1.5f)),Land(),"narrow deck");
        Whole(Of10(Deck10(home,0,(1,.5f),(3,.5f),(0,.4f)),Deck10(Square(10,0,20,10),1.5f,(1,.5f)),Deck10(Square(20,0,30,10),-.5f)),Land(),"three decks");
        foreach(bool aslant in new[]{false,true})foreach(float level in new[]{1f,2,3,4.5f})foreach(float gapTo in new[]{0f,.1f,.4f,3.1f,5.2f,11})foreach(float wide10 in new[]{1f,2.6f,5}){
            float slip=aslant?3:0;var pier10=Of10(Deck10(home,0,(1,.5f)));pier10.parts[0].style.entryWidth=wide10;pier10.parts[0].style.Ensure(4);
            Whole(pier10,new Site{lanes=new List<Lane>{new Lane{from=new Vector3(11+gapTo-slip,level,-5),to=new Vector3(11+gapTo+slip,level,15),width=2}}},$"path {aslant} {level} {gapTo} {wide10}");
        }
        // Benches along the edges push the walk away from them, the exit still has to be reached.
        foreach(float gapTo in new[]{0f,4f}){
            var pier10=Of10(Deck10(home,0,(1,.5f)));pier10.parts[0].style.seating=1;pier10.parts[0].style.Ensure(4);
            Whole(pier10,new Site{lanes=new List<Lane>{Way10(11+gapTo,-5,11+gapTo,15,3)}},"benches "+gapTo);
        }
        // Turned piers, so that no side runs along an axis.
        var spin=new System.Random(11);
        for(int n=0;n<60;n++){
            float angle=(float)(spin.NextDouble()*6.28),cos=(float)Math.Cos(angle),sin=(float)Math.Sin(angle);
            Vector2 Spin(Vector2 p)=>new Vector2(700+p.x*cos-p.y*sin,-900+p.x*sin+p.y*cos);
            var a=Spin(new Vector2(15,-5));var b=Spin(new Vector2(15+(float)spin.NextDouble()*4,15));
            var shape10=n%2==0?home:new List<Vector2>{new(0,0),new(10,0),new(10,10),new(4,14),new(-3,7)};
            Whole(Of10(Deck10(shape10.ConvertAll(Spin),0,(1,.5f),(n%2==0?3:4,.5f)),Deck10(Square(-14,-20,14,0).ConvertAll(Spin),1.2f,(2,.5f))),
                new Site{ground=_=>1,dry=_=>true,lanes=new List<Lane>{new Lane{from=new Vector3(a.x,2,a.y),to=new Vector3(b.x,2,b.y),width=2}}},"turned "+n);
        }
        Is(joins>150,"few joins "+joins);
        Console.WriteLine($"PASS walk network: {areas} areas cut the way the game does, up to {most10} points, {joins} joins to paths");
    }
    // The walk goes on for a metre past an exit, but not over the far side of a sidewalk. An area that only touches a sidewalk leads nobody anywhere, as was seen in the game.
    {
        int laps=0;float least=99,widest=0;
        // The finished area against the path itself. Every sidewalk has its road right behind it.
        void Lap(Plan plan,Site site,string what,bool free10=true){
            var made=Stairs.Of(plan,site,out var aims);var zones=ZoneLayout.Create(plan,false,made);
            foreach(var aim in aims){
                if(aim.kind!=AimKind.Path&&aim.kind!=AimKind.Sidewalk){Is(false,what+" leads to no path: "+aim.reason);continue;}
                var spot=aim.At(0,Vector2.Dot(aim.target-aim.center,aim.outward));var lane=site.lanes.Find(l=>Picking.Contains(l.Outline(),spot+aim.outward*.01f));
                // Along the axis: from the near side of the path to the end of the area.
                float over=0;
                for(float d=.005f;d<3;d+=.005f){if(!zones.walks.Exists(z=>Picking.Contains(z,spot+aim.outward*d)))break;over=d;}
                for(int z=0;z<zones.walks.Count;z++){
                    var spots=new List<Vector3>();for(int k=0;k<zones.walks[z].Count;k++)spots.Add(new Vector3(zones.walks[z][k].x,zones.walkLevels[z][k],zones.walks[z][k].y));
                    var cut=GameArea.Triangles(spots);Is(cut.Count==spots.Count-2,what+" cannot be divided: "+string.Join(" ",spots));
                    var inner=GameArea.Lanes(spots,cut,out int groups);Is(groups==1&&Tie.Find(aim,plan.Level(aim.part),zones.walks[z],inner,out _),what+" is not joined");
                }
                least=Math.Min(least,over);widest=Math.Max(widest,over);
                Is(over>(free10?Math.Min(.18f,lane.width*.45f):.01f)&&over<1.02f,what+" lies on the path by "+over+" at "+aim.center+" to "+aim.target+" run "+aim.flight.run+" tip "+string.Join(" ",aim.flight.tip));
                // Nothing beside the exit, nothing past a metre from the floor or a hand's breadth from the near side, nothing on the road.
                foreach(var zone in zones.walks){
                    var beyond10=zone.FindAll(p=>p.x>9.99f);if(site.roads!=null)foreach(var road10 in site.roads)Is(!Join.InteriorsOverlap(beyond10,road10),what+" walks on the road");
                    foreach(var p in zone){
                        float depth=Vector2.Dot(p-aim.center,aim.outward),side=Math.Abs(Vector2.Dot(p-aim.center,aim.Along));
                        if(depth<.05f)continue;
                        Is(side<aim.width*.5f-.09f,what+" beside the exit "+p);
                        Is(depth<Math.Max(aim.flight.bare?0:aim.flight.run,Vector2.Dot(aim.target-aim.center,aim.outward)+side*3)+1.02f,what+" too far out "+p);
                    }
                }
                laps++;
            }
            // The boards and the rails do not follow the area.
            foreach(var link in made)if(!link.flight.bare&&site.lanes[0].id==0)FlightShape.Build(link.flight,new Style{rail=true,railBar=true,rim=0},item=>{
                foreach(var tip in item.top)foreach(var l in site.lanes)
                    Is(link.flight.run<.11f||!Join.InteriorsOverlap(l.Outline(),new List<Vector2>{new(tip.x-.11f,tip.z-.01f),new(tip.x-.09f,tip.z-.01f),new(tip.x-.09f,tip.z+.01f),new(tip.x-.11f,tip.z+.01f)}),what+" built over the path "+tip);
            });
        }
        foreach(float gapTo in new[]{0f,.02f,.1f,.6f,4f})foreach(float level in new[]{1.8f,2.4f,2.9f,3,3.1f,3.6f,4.2f})foreach(float slip in new[]{0f,1.5f,-3,5})
            foreach(float broad10 in new[]{.5f,1,2,4})foreach(float door in new[]{1f,2.6f,5}){
            var pier10=Of10(Deck10(home,0,(1,.5f)));pier10.parts[0].style.entryWidth=door;pier10.parts[0].style.Ensure(4);
            // The near side of the sidewalk stands gapTo off the deck where it comes closest to the exit.
            var u=new Vector2(slip,10).normalized;var n=new Vector2(u.y,-u.x);
            float reach=Math.Abs(u.x/u.y)*door*.5f;var near=new Vector2(10+gapTo+reach,5);
            var axis10=near+n*(broad10*.5f);var back=near+n*(broad10+.001f);
            Lane walk10=new Lane{from=new Vector3(axis10.x-u.x*12,level,axis10.y-u.y*12),to=new Vector3(axis10.x+u.x*12,level,axis10.y+u.y*12),width=broad10,sidewalk=true};
            var site=new Site{lanes=new List<Lane>{walk10},roads=new List<List<Vector2>>{new(){back-u*12,back-u*12+n*7,back+u*12+n*7,back+u*12}}};
            string what=$"sidewalk {gapTo} {level} {slip} {broad10} {door}";
            if(Stairs.Of(pier10,site,out var tried).Count==0){Is(tried[0].reason!=null&&Math.Abs(level-3)>.15f,what+" refused: "+tried[0].reason);continue;}
            Lap(pier10,site,what);
        }
        Is(laps>800,"few overlaps "+laps);
        // Around a corner: a bend cut into pieces, the exit looks at it anywhere.
        foreach(float at10 in new[]{.15f,.3f,.5f,.7f,.85f})foreach(float turn10 in new[]{2.5f,4,8}){
            var bend=Lane.Pieces(t=>{double g=t*Math.PI/2;return new Vector3(13+turn10-turn10*(float)Math.Cos(g),2.4f,3+turn10*(float)Math.Sin(g));},1.5f,true,7);
            var pier10=Of10(Deck10(home,0,(1,.35f+at10*.4f)));
            if(Stairs.Of(pier10,new Site{lanes=bend},out _).Count==0)continue;
            Lap(pier10,new Site{lanes=bend},$"bend {at10} {turn10}");
        }
        // A path that ends at the exit: the game joins its end by itself, so the end has to lie in the area.
        foreach(float broad10 in new[]{1f,2,4})foreach(float level in new[]{2.2f,3,3.7f}){
            var pier10=Of10(Deck10(home,0,(1,.5f)));var site=new Site{lanes=new List<Lane>{Way10(13,5,25,5,level,width:broad10)}};
            Lap(pier10,site,"path head on "+broad10+" "+level);
            var zones=ZoneLayout.Create(pier10,false,Stairs.Of(pier10,site,out var aims));
            Is(zones.walks.Exists(z=>Picking.Contains(z,new Vector2(13.01f,5)))&&Tie.Stock(aims[0],site.lanes[0].from)&&!Tie.Stock(aims[0],site.lanes[0].to),"end of the path outside the area");
        }
        // A road that covers most of a sidewalk leaves less of it, one that covers all of it closes the way.
        foreach(var (kerb,ok) in new[]{(.3f,true),(.12f,true),(.06f,true),(-.1f,false)}){
            var pier10=Of10(Deck10(home,0,(1,.5f)));
            var site=new Site{lanes=new List<Lane>{Way10(14,-5,14,15,2.4f,true)},roads=new List<List<Vector2>>{Square(13+kerb,-5,20,15)}};
            if(ok)Lap(pier10,site,"kerb "+kerb,false);else Is(Stairs.Of(pier10,site,out var aims).Count==0&&aims[0].reason!=null,"way onto the road");
        }
        // The land: a metre of the walk past the stairs, and past the edge itself where the land is as high as the deck.
        float Out10(Plan plan,Site site,out Aim aim){
            var made=Stairs.Of(plan,site,out var aims);aim=aims[0];float far10=0;
            foreach(var zone in ZoneLayout.Create(plan,false,made).walks)foreach(var p in zone)far10=Math.Max(far10,Vector2.Dot(p-aim.center,aim.outward));
            return far10;
        }
        foreach(float land in new[]{1f,2,2.95f,3}){
            var pier10=Of10(Deck10(home,0,(1,.5f)));
            float out10=Out10(pier10,Land(land),out var aim);float end10=aim.flight.bare?0:aim.flight.run;
            Is(aim.kind==AimKind.Ground&&Near(out10,end10+1),"walk on the land "+land+" "+out10);
            // Water or a drop beyond the free floor cuts it short.
            float edge10=10+aim.flight.run+.95f;
            Is(Out10(pier10,Land(land,q=>q.x<edge10),out aim) is float wet&&(aim.flight.bare||wet>end10+.4f)&&wet<end10+(aim.flight.bare?1.02f:.95f),"walk into the water "+wet);
            float bank=10+aim.flight.run+.4f;
            float fall10=Out10(pier10,new Site{ground=q=>q.x<bank?land:land-3,dry=_=>true},out aim);
            Is(fall10>=end10-.01f&&fall10<end10+.41f,"walk over a drop "+fall10);
            pier10.parts[0].style.entries.Clear();Is(ZoneLayout.Create(pier10,false,Stairs.Of(pier10,Land(land))).walks.TrueForAll(w=>w.TrueForAll(p=>p.x<9.6f)),"walk without an exit");
        }
        foreach(var site in new[]{Land(1,_=>false),Land(1,_=>null),Land(8),new Site()})Is(Out10(Of10(Deck10(home,0,(1,.5f))),site,out var aim)<.01f&&aim.kind==AimKind.None,"walk out to nothing");
        Console.WriteLine($"PASS overlap: {laps} walks lie on their paths by {least*100:F0} to {widest*100:F0} cm");
    }
    // Every park cell is an island to the game: each needs a way of its own from the walk, one that stays on the deck.
    {
        int cells10=0,laid10=0;float longest10=0;
        foreach(float tile10 in new[]{4f,8,17,50})foreach(float turn10 in new[]{0,.4f,1.1f})foreach(var size10 in new[]{new Vector2(22,18),new Vector2(60,40),new Vector2(90,24)})foreach(bool notch10 in new[]{false,true}){
            Vector2 Turn10(Vector2 p)=>new Vector2(300+p.x*MathF.Cos(turn10)-p.y*MathF.Sin(turn10),-500+p.x*MathF.Sin(turn10)+p.y*MathF.Cos(turn10));
            var ring10=notch10?new List<Vector2>{new(0,0),new(size10.x,0),new(size10.x,size10.y),new(size10.x*.45f,size10.y),new(size10.x*.45f,size10.y*.6f),new(0,size10.y*.6f)}:Square(0,0,size10.x,size10.y);
            var part10=Deck10(ring10.ConvertAll(Turn10),0,(1,.5f));part10.style.park=true;part10.style.tileSize=tile10;
            var zones=ZoneLayout.Create(Of10(part10),true);string what=$"park {size10} tile {tile10} turned {turn10} notch {notch10}";
            Is(zones!=null,what);
            (List<Func<float,Vector3>> lanes,List<Vector3> spots) Graph10(List<Vector2> ring,Func<int,float> level){
                var spots=new List<Vector3>();for(int k=0;k<ring.Count;k++)spots.Add(new Vector3(ring[k].x,level(k),ring[k].y));
                return (GameArea.Lanes(spots,GameArea.Triangles(spots),out _),spots);
            }
            var walks10=new List<List<Func<float,Vector3>>>();for(int z=0;z<zones.walks.Count;z++){int own10=z;walks10.Add(Graph10(zones.walks[z],k=>zones.walkLevels[own10][k]).lanes);}
            for(int n=0;n<zones.parks.Count;n++){
                float high10=zones.parkLevels[n];var inner=Graph10(zones.parks[n],_=>high10).lanes;bool joined10=false;cells10++;
                for(int z=0;z<zones.walks.Count&&!joined10;z++){
                    if(!ParkJoin.Find(zones.walks[z],zones.parks[n],walks10[z],inner,out var way))continue;
                    joined10=true;laid10++;longest10=Math.Max(longest10,(way.d-way.a).magnitude);
                    Is((way.a-walks10[z][way.walk](way.from)).magnitude<.001f&&(way.d-inner[way.park](way.to)).magnitude<.001f,what+" ends off its lanes");
                    for(int s=0;s<=40;s++){
                        var on10=Vector3.Lerp(way.a,way.d,s/40f);var flat10=new Vector2(on10.x,on10.z);
                        Is(Picking.Contains(part10.points,flat10)&&!zones.parks.Exists(o=>o!=zones.parks[n]&&Picking.Contains(o,flat10)),what+" cell "+n+" is entered from outside or through another "+flat10);
                    }
                    Is(!ParkJoin.Find(zones.walks[z],zones.parks[n],walks10[z].ConvertAll<Func<float,Vector3>>(l=>t=>l(t)+Vector3.up),inner,out _),what+" joined to a floor a metre higher");
                }
                Is(joined10,what+" cell "+n+" has no way in");
            }
            Is(zones.parks.Count<2||!ParkJoin.Find(zones.parks[0],zones.parks[1],Graph10(zones.parks[0],_=>zones.parkLevels[0]).lanes,Graph10(zones.parks[1],_=>zones.parkLevels[1]).lanes,out _),what+": a way over the gap between two cells");
        }
        Is(cells10>200&&laid10==cells10,"few cells "+cells10);
        Console.WriteLine($"PASS parks of a pier: {cells10} cells, each joined to the walk, ways up to {longest10:0.0} m");
    }
    // One area for all that hangs together, with stairs or without, around holes and parks. The number of areas and what hangs together are two things.
    {
        int most10=0,seen10=0;
        void One(string what,int walks,Plan plan,Site site=null){
            var made=Stairs.Of(plan,site,out _);
            foreach(bool park in new[]{false,true}){
                var zones=ZoneLayout.Create(plan,park,made);seen10++;
                Is(zones.walks.Count==walks,what+" walks "+zones.walks.Count+", park "+park);
                for(int z=0;z<walks;z++){
                    var ring=zones.walks[z];var spots=new List<Vector3>();
                    for(int k=0;k<ring.Count;k++)spots.Add(new Vector3(ring[k].x,zones.walkLevels[z][k],ring[k].y));
                    var cut=GameArea.Triangles(spots);most10=Math.Max(most10,ring.Count);
                    Is(cut.Count==ring.Count-2,what+" "+ring.Count+" points give "+cut.Count+" triangles, park "+park);
                    GameArea.Lanes(spots,cut,out int groups);Is(groups==1,what+" falls into "+groups);
                }
            }
        }
        One("one deck",1,Of10(Deck10(home,0)));
        One("deck with a hole",1,Of10(Deck10(Square(0,0,40,40),0)));
        var fields=Of10(Deck10(Square(0,0,100,80),0));fields.parts[0].style.tileSize=12;fields.parts[0].style.walkWidth=2;One("many fields",1,fields);
        // Side by side at one height, no stairs, no exits. A gap no wider than the rails allow is no gap.
        foreach(float slit10 in new[]{0f,.03f,.07f})foreach(float up in new[]{0f,.03f})One("flush "+slit10+" "+up,1,Of10(Deck10(home,0),Deck10(Square(10+slit10,2,30,8),up),Deck10(Square(30+slit10,0,60,30),0)));
        One("apart",2,Of10(Deck10(home,0),Deck10(Square(10.2f,0,20,10),0)));
        One("by a corner",2,Of10(Deck10(home,0),Deck10(Square(10,10,20,20),0)));
        One("another height without stairs",2,Of10(Deck10(home,0),Deck10(Square(10,0,20,10),1)));
        One("another height with stairs",1,Of10(Deck10(home,0,(1,.5f)),Deck10(Square(10,0,20,10),1)));
        // Flush, up, flush again and down, a ring of decks around a yard, and one that stands far away.
        One("chain",2,Of10(Deck10(Square(0,0,30,30),0),Deck10(Square(30,0,60,30),0,(1,.5f)),Deck10(Square(60,0,90,30),1.5f),Deck10(Square(90,0,120,30),1.5f,(1,.5f)),Deck10(Square(120,0,150,30),-1),Deck10(Square(200,0,230,30),0)));
        One("ring around a yard",1,Of10(Deck10(Square(0,0,40,6),0),Deck10(Square(34,6,40,34),0),Deck10(Square(0,34,40,40),0),Deck10(Square(0,6,6,34),0)));
        One("with an exit to the land",1,Of10(Deck10(Square(0,0,30,30),0,(1,.5f)),Deck10(Square(-30,0,0,30),0,(3,.5f))),Land());
        Console.WriteLine($"PASS one walk: {seen10} layouts, up to {most10} points in one area");
    }
    // The same exits give the same stairs again, without the exit there are none.
    {
        var pier10=Of10(Deck10(home,0,(1,.5f)));var site=Land();
        string first10=Stairs.Text(Stairs.Of(pier10,site));Is(first10!=""&&first10==Stairs.Text(Stairs.Of(pier10.Copy(),site))&&Stairs.Exits(pier10).Count==1,"counted twice");
        pier10.parts[0].style.level=.5f;Is(Stairs.Text(Stairs.Of(pier10,site))!=first10,"height changed");
        pier10.parts[0].style.entries.Clear();pier10.parts[0].style.openEntry=false;pier10.parts[0].style.Ensure(4);
        Is(Stairs.Of(pier10,site).Count==0&&Stairs.Exits(pier10).Count==0,"exit removed");
    }
    // A curved path is cut into straight pieces that follow it.
    var arc=Lane.Pieces(at=>new Vector3(20*(float)Math.Cos(at*1.5f),at*3,20*(float)Math.Sin(at*1.5f)),2,true);
    Is(arc.Count>=4&&arc.Count<=64&&arc.TrueForAll(piece=>piece.sidewalk&&piece.width==2),"pieces "+arc.Count);
    for(int k=0;k<arc.Count;k++){
        var half=(arc[k].from+arc[k].to)*.5f;
        Is(Math.Abs(new Vector2(half.x,half.z).magnitude-20)<.06f&&(k==0||(arc[k].from-arc[k-1].to).magnitude<.001f),"piece "+k);
    }

    // Two exits in the bay of a corner: their ways would cross, the second one is refused.
    var bay10=new List<Vector2>{new(0,0),new(20,0),new(20,10),new(10,10),new(10,20),new(0,20)};
    var crossed=Stairs.Of(Of10(Deck10(bay10,0,(2,.8f),(3,.2f))),Land(),out var crossedAim);
    Is(crossed.Count==1&&crossedAim[1].reason!=null&&crossedAim[1].flight==null,"crossing ways");

    // The same choice for a turned pier with its outline either way round.
    var random=new System.Random(5);int turned10=0;
    for(int n=0;n<200;n++){
        float angle=(float)(random.NextDouble()*6.28),cos=(float)Math.Cos(angle),sin=(float)Math.Sin(angle);
        Vector2 Turn(Vector2 p)=>new Vector2(700+p.x*cos-p.y*sin,-900+p.x*sin+p.y*cos);
        Vector3 Turn3(Vector3 p){var q=Turn(new Vector2(p.x,p.z));return new Vector3(q.x,p.y,q.y);}
        bool back=n%2==1;var ring10=Square(0,0,10,10).ConvertAll(Turn);int edge=1;
        if(back){ring10.Reverse();edge=1;}
        var lane=Way10(14,-5,14,15,2);lane.from=Turn3(lane.from);lane.to=Turn3(lane.to);
        var site=Land();site.lanes=new List<Lane>{lane};
        var aim=Only(Of10(Deck10(ring10,0,(edge,.5f))),site,out _);
        Is(aim.kind==AimKind.Path&&Near(aim.free,3)&&(aim.target-Turn(new Vector2(13,5))).magnitude<.02f,"turned "+n+" "+aim.kind+" "+aim.reason);
        turned10++;
    }

    // A plan with a pair joined by stairs and a third contour on its own. The pair becomes one walk that climbs, the third keeps its own two.
    var mixed10=Of10(Deck10(Square(0,0,30,30),0,(1,.5f)),Deck10(Square(30,0,60,30),1.5f),Deck10(Square(100,0,130,30),-1));
    foreach(bool park in new[]{false,true}){
        var links=Stairs.Of(mixed10);Is(links.Count==1,"mixed links");
        var apart10=ZoneLayout.Create(mixed10,park);var joined=ZoneLayout.Create(mixed10,park,links);
        string Alone(ZoneLayout z)=>string.Join("|",z.walks.FindAll(w=>w[0].x>90).ConvertAll(w=>string.Join(";",w)));
        Is(Alone(apart10)==Alone(joined)&&Alone(joined).Split('|').Length==1,"third contour changed");
        Is(apart10.walks.Count==3&&joined.walks.Count==2,"walks "+apart10.walks.Count+" "+joined.walks.Count);
        int climbing=0;
        for(int i=0;i<joined.walks.Count;i++){
            var ring10=joined.walks[i];var levels=joined.walkLevels[i];
            Is(ring10.Count==levels.Count,"a height for every point");
            float low=float.MaxValue,high=float.MinValue;
            for(int k=0;k<ring10.Count;k++){
                low=Math.Min(low,levels[k]);high=Math.Max(high,levels[k]);
                float x=ring10[k].x;
                // Off the stairs every point lies on its own deck.
                if(x>90)Is(Near(levels[k],2),"third contour height");
                else if(x<29.6f)Is(Near(levels[k],3),"lower deck height");
                else if(x>30+links[0].flight.run+.2f||Math.Abs(ring10[k].y-15)>1.1f)Is(Near(levels[k],4.5f),"upper deck height "+ring10[k]);
            }
            if(high-low>1){climbing++;Is(Near(low,3)&&Near(high,4.5f),"ends of the climb");}
        }
        Is(climbing==1,"one walk climbs");
        foreach(var cell in joined.parks)Is(!Picking.Contains(cell,new Vector2(30+links[0].flight.run,15)),"park on the stairs");
    }
    Console.WriteLine($"PASS exits: contours, paths, sidewalks, land, refusals, {built10} built ways, {turned10} turned piers, a joined pair beside a contour of its own");
}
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
                // A walk around a hole is one area and nothing is cut out of it.
                foreach(var links in new[]{null,new List<Link>()})if(ZoneLayout.Create(shape,park,links).walks.Count!=1)throw new Exception("Divided walk");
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
if(!keptTextureColor.textureColor||!keptTextureColor.postTextureColor)throw new Exception("Texture color cannot be left off");
Console.WriteLine("PASS the board color always tints the pier, old switched-off styles included");
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Wood map: "+what);}
    const int texels=64;
    foreach(bool turned7 in new[]{false,true})foreach(var (grain7,knots7,wave7) in new[]{(1,0,5),(4,5,3),(3,4,6)}){
        int tu=turned7?WoodMap.Long:1,tv=turned7?1:WoodMap.Long,wide7=texels*tu;
        WoodMap.Build(texels,tu,tv,grain7,knots7,3,3,wave7,3,out var tone,out var relief);
        float T(int x,int y)=>tone[y*wide7+x];
        // The map goes on from its last tile into the first: a whole map away the wood is the same.
        var endless=new WoodMap.Wood(tu,tv,grain7,knots7,3,3,wave7,3);
        for(int n=0;n<4000;n++){
            float u7=(n*.0137f)%tu,v7=(n*.0291f)%tv;endless.At(u7,v7,out float here7,out _);
            foreach(var (du,dv) in new[]{(tu,0),(-tu,0),(0,tv),(0,-tv)}){endless.At(u7+du,v7+dv,out float there7,out _);Is(Math.Abs(here7-there7)<.02f,$"a seam at {u7} {v7} {here7} {there7}");}
        }
        // No tile of the map repeats another one: they differ about as much as unrelated wood.
        for(int one=0;one<WoodMap.Long;one++)for(int two=0;two<one;two++){
            float apart=0;
            for(int y=0;y<texels;y++)for(int x=0;x<texels;x++)
                apart+=Math.Abs(turned7?T(one*texels+x,y)-T(two*texels+x,y):T(x,one*texels+y)-T(x,two*texels+y));
            Is(apart/texels/texels>.02f,"tiles "+two+" and "+one+" are alike");
        }
    }
    // Every board has a place of its own, and a cut board is still one board.
    foreach(bool turned7 in new[]{false,true}){
        var grain8=new Grain{turn=turned7,scale=1,tiles=turned7?new Vector2(WoodMap.Long,1):new Vector2(1,WoodMap.Long)};
        var root8=new Vector3(5,0,7);var way=new Vector2(.6f,.8f);var places=new HashSet<string>();
        for(int row=0;row<200;row++){
            int seed=BoardGrain.Seed(0,row);
            var at=BoardGrain.On(root8,root8,way,seed,grain8);places.Add(at.x.ToString("F2")+at.y.ToString("F2"));
            // A metre along a board is a metre of the map whatever its place, turned end for end or not.
            var on=BoardGrain.On(root8+new Vector3(.6f,0,.8f),root8,way,seed,grain8)-at;
            Is(Math.Abs(Math.Abs(turned7?on.x*8/.72f:on.y*8)-1)<.001f&&Math.Abs(turned7?on.y:on.x)<.001f,"the grain keeps its size");
        }
        Is(places.Count>190,"boards share a place "+places.Count);
        Is(BoardGrain.Seed(0,3)!=BoardGrain.Seed(1,3)&&BoardGrain.Seed(new Vector3(1,2,3))==BoardGrain.Seed(new Vector3(1.001f,2,3)),"seeds");
    }
    Vector3 G(float x,float z)=>new Vector3(x,0,z);
    Is((BoardGrain.Length(new[]{G(0,0),G(.4f,1),G(6,1),G(9,0)})-new Vector2(1,0)).magnitude<1e-5f,"a slanted end does not turn the grain");
    Is((BoardGrain.Length(new[]{G(3,0),G(0,1),G(6,1),G(3,0)})-new Vector2(1,0)).magnitude<1e-5f,"nor does a pointed one");
    // The same numbers stand in Tests/UI.mjs: the panel shows the wood of the pier.
    KnotGrain.Warp(.31f,.97f,5,3,1,WoodMap.Long,out _,out float shared7);
    Is(Math.Abs(shared7-1.00617f)<1e-4f&&Math.Abs(KnotGrain.Knot(.31f,1.02f,5,6,1,WoodMap.Long)-0.47554f)<1e-4f,"knots of the panel "+shared7+" "+KnotGrain.Knot(.31f,1.02f,5,6,1,WoodMap.Long));
    Console.WriteLine("PASS wood map: eight different tiles without a seam, a place of its own for every board, cut boards whole");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Preview: "+what);}
    // The tables of a whole map give the numbers of the plain formulas, up to rounding.
    foreach(var (tu14,tv14) in new[]{(1,WoodMap.Long),(WoodMap.Long,1),(1,1)})foreach(int knots14 in new[]{0,1,5})foreach(int size14 in new[]{1,3,6}){
        var field14=new KnotGrain.Field(knots14,size14,tu14,tv14);
        for(int n=0;n<3000;n++){
            float u14=n*.0137f%tu14,v14=n*.0291f%tv14;field14.At(u14,v14,out float wv14,out float dark14);
            KnotGrain.Warp(u14,v14,knots14,size14,tu14,tv14,out _,out float plain14);
            Is(Math.Abs(wv14-plain14)<2e-6f&&dark14==KnotGrain.Knot(u14,v14,knots14,size14,tu14,tv14),"knots by tables at "+u14+" "+v14);
        }
    }
    // Smaller copies down to a single pixel, each the mean of four.
    var spots14=new Color32[8*2];for(int i=0;i<spots14.Length;i++)spots14[i]=new Color32((byte)(i*10),7,(byte)(i%2*200),255);
    var levels14=MipChain.Of(spots14,8,2);
    Is(levels14.Length==4&&levels14[0]==spots14&&levels14[1].Length==4&&levels14[2].Length==2&&levels14[3].Length==1,"sizes of the smaller copies");
    Is(levels14[1][0].r==(0+10+80+90+2)/4&&levels14[1][0].g==7&&levels14[1][0].b==100&&levels14[3][0].a==255,"mean of four");
    // Every face looks away from its solid, and the normals and tangents are those of the triangles.
    foreach(bool turned14 in new[]{false,true}){
        var pen14=new MeshPen(8);var grain14=new Grain{turn=turned14,scale=1,tiles=turned14?new Vector2(8,1):new Vector2(1,8)};
        var top14=new[]{new Vector3(0,3,0),new Vector3(0,3,.8f),new Vector3(5,3.4f,.8f),new Vector3(5,3.4f,0)};
        pen14.Solid(top14,top14[0],BoardGrain.Length(top14),12,grain14,.2f,2,4);
        pen14.Cylinder(new Vector3(9,3,9),.2f,4,10,6,5,grain14);
        int all14=pen14.vertices.Count,faces14=0;
        Is(all14==24+22&&pen14.normals.Count==all14&&pen14.tangents.Count==all14&&pen14.uv.Count==all14,"one normal, tangent and place for every corner");
        Is(pen14.faces[2].Count==6&&pen14.faces[4].Count==30&&pen14.faces[6].Count==60,"colors of the faces");
        foreach(var list in pen14.faces)for(int i=0;i<list.Count;i+=3){
            faces14++;
            Vector3 a=pen14.vertices[list[i]],b=pen14.vertices[list[i+1]],d=pen14.vertices[list[i+2]];
            var face=Vector3.Cross(b-a,d-a).normalized;var middle=(a+b+d)/3;
            bool round=middle.x>7;
            Is(Vector3.Dot(face,middle-(round?new Vector3(9,middle.y,9):new Vector3(2.5f,3.1f,.4f)))>0,"a face looks into its solid");
            for(int k=0;k<3;k++){
                int at=list[i+k];var normal=pen14.normals[at];var tangent=pen14.tangents[at];var along14=new Vector3(tangent.x,tangent.y,tangent.z);
                Is(Vector3.Dot(normal,face)>(round?.94f:.9999f)&&Math.Abs(normal.magnitude-1)<1e-4f,"normal of a face");
                Is(Math.Abs(along14.magnitude-1)<1e-4f&&Math.Abs(Vector3.Dot(along14,normal))<1e-3f&&Math.Abs(tangent.w)==1,"tangent of a face");
            }
            // Along the tangent u grows and v stays.
            var ua=pen14.uv[list[i]];var ub=pen14.uv[list[i+1]];var ud=pen14.uv[list[i+2]];
            var way14=pen14.tangents[list[i]];var on=new Vector3(way14.x,way14.y,way14.z);
            if(round||Math.Abs((ub.x-ua.x)*(ud.y-ua.y)-(ud.x-ua.x)*(ub.y-ua.y))<1e-9f)continue;
            var e1=b-a;var e2=d-a;float g11=Vector3.Dot(e1,e1),g12=Vector3.Dot(e1,e2),g22=Vector3.Dot(e2,e2),r1=Vector3.Dot(on,e1),r2=Vector3.Dot(on,e2),g=g11*g22-g12*g12;
            float s1=(r1*g22-r2*g12)/g,s2=(r2*g11-r1*g12)/g;
            Is(s1*(ub.x-ua.x)+s2*(ud.x-ua.x)>0&&Math.Abs(s1*(ub.y-ua.y)+s2*(ud.y-ua.y))<1e-3f,"tangent follows the texture");
        }
        Is(faces14==12+20,"number of triangles");
        pen14.Clear();Is(pen14.vertices.Count==0&&pen14.tangents.Count==0&&pen14.faces[4].Count==0,"clean for the next drawing");
    }
    // The same mirrored sign as the engine gives its own quad: normal towards the viewer, u to the right, v up.
    var quad14=MeshPen.Tangent(new Vector3(0,0,0),new Vector3(0,1,0),new Vector3(1,1,0),new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector3(0,0,-1));
    Is(quad14==new Vector4(1,0,0,-1),"tangent of a plain quad "+quad14);
    // A quick drawing may follow at once, a slow one leaves the game time, never more than a fifth of a second.
    var pace14=new Pace();Is(pace14.Due(0),"the first drawing");
    pace14.Took(10,.02f);Is(!pace14.Due(10.05f)&&pace14.Due(10.061f),"a pause by the cost");
    pace14.Took(10,2);Is(!pace14.Due(10.19f)&&pace14.Due(10.21f),"the longest pause");
    pace14.Took(10,0,.1f);Is(!pace14.Due(10.09f)&&pace14.Due(10.11f),"the least pause");
    Console.WriteLine("PASS preview: textures by tables, faces with their own normals, a pause after a slow drawing");
}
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
    int tried12=0;
    foreach(float spin12 in new[]{0f,17f,45f,133f})foreach(float lean12 in new[]{-45f,-20f,0f,30f,45f})foreach(bool back12 in new[]{false,true}){
        float a12=spin12*Mathf.PI/180;
        Vector2 T12(float x,float y)=>new Vector2(x*Mathf.Cos(a12)-y*Mathf.Sin(a12)+500,x*Mathf.Sin(a12)+y*Mathf.Cos(a12)-300);
        var ring12=new List<Vector2>{T12(0,0),T12(20,0),T12(20,12),T12(0,12)};
        var rings12=new List<List<Vector2>>{ring12};
        float w12=lean12*Mathf.PI/180;
        var axis12=new List<Vector2>{T12(10,0),T12(10+12*Mathf.Sin(w12),-12*Mathf.Cos(w12))};
        if(back12)axis12.Reverse();
        var band12=WalkPath.Outline(axis12,2.4f,rings12);
        string at12=" spin "+spin12+" lean "+lean12+" back "+back12;
        if(Join.InteriorsOverlap(ring12,band12))throw new Exception("Path end lies in the contour"+at12);
        float touch12=0;for(int i=0;i<band12.Count;i++)foreach(var s in Join.Shared(band12,i,rings12))touch12+=s.y-s.x;
        if(Math.Abs(touch12-2.4f/Mathf.Cos(w12))>.03f)throw new Exception("Path end touches by "+touch12+at12);
        var look12=new Style();look12.FitRim(band12);
        if(look12.Error(band12)!=null)throw new Exception("Path end "+look12.Error(band12)+at12);
        var layout12=ZoneLayout.Create(new Plan{height=3,parts=new List<Part>{new Part{points=ring12,style=new Style()},new Part{points=band12,style=look12,axis=axis12,pathWidth=2.4f}}},false);
        if(layout12==null||layout12.walks.Count!=1)throw new Exception("Path is not joined to the contour"+at12);
        // The exit on the shared side leads to the contour by stairs, straight or slanted, up or down.
        int side12=-1;float long12=0;
        for(int i=0;i<band12.Count;i++)foreach(var s in Join.Shared(band12,i,rings12))if(s.y-s.x>long12){long12=s.y-s.x;side12=i;}
        foreach(float up12 in new[]{.3f,1f,1.7f,-.3f,-1f,-1.7f})foreach(bool own12 in new[]{true,false}){
            var deck12=new Style{openEntry=!own12,entries=new List<Opening>()};var walk12=look12.Copy();
            walk12.level=up12;walk12.openEntry=own12;walk12.entries=new List<Opening>();
            (own12?walk12:deck12).entries.Add(own12?new Opening{edge=side12,t=.5f}:new Opening{edge=0,t=.5f});
            var both12=new Plan{height=3,parts=new List<Part>{new Part{points=ring12,style=deck12},new Part{points=band12,style=walk12,axis=axis12,pathWidth=2.4f}}};
            var steps12=Stairs.Of(both12,null,out var aims12);
            if(steps12.Count!=1||aims12[0].kind!=AimKind.Deck)throw new Exception("No stairs between path and contour"+at12+" up "+up12+" own "+own12+": "+aims12[0].reason);
            var zone12=ZoneLayout.Create(both12,false,steps12);
            if(zone12==null||zone12.walks.Count!=1)throw new Exception("Stairs do not join the path"+at12+" up "+up12+" own "+own12);
        }
        tried12++;
    }
    var quay12=new List<List<Vector2>>{quayRing};var edge12=new Vector2(16,0);var from12=new Vector2(8,0);
    var q12=PathAim.Turn(from12,edge12,default,new Vector2(8.6f,-9),true,false,true,1,out bool caught12);
    if(!caught12||Math.Abs(q12.x-8)>.001f||q12.y>-8.9f)throw new Exception("Path 90");
    q12=PathAim.Turn(from12,edge12,default,new Vector2(14.3f,-6),true,false,true,1,out caught12);
    if(!caught12||Math.Abs((q12.x-8)+q12.y)>.001f)throw new Exception("Path 45");
    q12=PathAim.Turn(from12,edge12,default,new Vector2(12,-9),true,false,true,1,out caught12);
    if(caught12||(q12-new Vector2(12,-9)).sqrMagnitude>.0001f)throw new Exception("Path free turn");
    q12=PathAim.Turn(from12,edge12,default,new Vector2(8.3f,-8.7f),true,true,true,4,out caught12);
    if(!caught12||(q12-new Vector2(8,-8)).sqrMagnitude>.0001f)throw new Exception("Path step");
    q12=PathAim.Turn(from12,edge12,default,new Vector2(8.6f,-9),false,false,false,1,out caught12);
    if(caught12||(q12-new Vector2(8.6f,-9)).sqrMagnitude>.0001f)throw new Exception("Path with snaps off");
    if(!PathAim.Meet(quay12,new Vector2(8,-9),new Vector2(0,1),new Vector2(8.5f,-.7f),PathAim.Reach,out var meet12)||(meet12-from12).sqrMagnitude>.0001f)throw new Exception("Path meets the edge");
    if(!PathAim.Edge(quay12,new Vector2(5,-1),PathAim.Reach,out var near12,out _)||(near12-new Vector2(5,0)).sqrMagnitude>.0001f)throw new Exception("Path start on the edge");
    if(!PathAim.Edge(quay12,new Vector2(.3f,-.2f),PathAim.Reach,out near12,out _)||near12.sqrMagnitude>.0001f)throw new Exception("Path start on the corner");
    if(PathAim.Edge(quay12,new Vector2(5,-1.3f),PathAim.Reach,out _,out _))throw new Exception("Path far from the edge");
    var marks12=new List<Vector2>();
    q12=PathAim.Guide(quay12,new Vector2(25,-.4f),new Vector2(25,-9),new Vector2(0,1),marks12);
    if((q12-new Vector2(25,0)).sqrMagnitude>.0001f||marks12.Count==0)throw new Exception("Path in line with a corner");
    Console.WriteLine("PASS path snaps: "+tried12+" ends cut along the contour, angles, step, edge, corner and guides");
}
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
    Is(Free(railed.Center(10,railed.entries[0]))&&Free(5)&&!Free(3.5f)&&!Free(8)&&railed.entries.Count==2,"entrance beside the flight");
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
    var lane=new List<Vector2>{new(10,4),new(40,4),new(40,8.4f),new(10,8.4f)};
    var laneFlight=Flight.Create(home,1,1,lane,3,1.6f,Way.Auto,4.4f,out _);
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
    var dry=Hull("PropBoat01");dry.floating=false;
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
    var odd=BoatCatalog.Build(new[]{Hull("Floating Dock Pontoon 3x12"),Hull("PropBoat01 Mesh"),Hull("BoatwayBuoy01"),Hull("Floating Boathouse"),Ashore(Hull("Boat 1")),new BoatSource{name="PropBoat01"},default});
    Is(odd.Models.Count==0&&odd.Rejected.Count==0&&odd.Missing.Count==BoatCatalog.Names.Length,"foreign names");
    BoatSource Ashore(BoatSource s){s.floating=false;return s;}
    // Any boat that floats is found, whatever its package calls it. Those of the game come first.
    var packed=new[]{"Boat 1 (Floating)","Coast Guard Boat (Floating)","Pontoon Boat (Floating)","PropBoat01","PropBoat02","Sailboat (Floating)","Small Sailboat"};
    var stocked=BoatCatalog.Build(Array.ConvertAll(packed,n=>Hull(n)));
    Is(string.Join("|",new List<BoatModel>(stocked.Models).ConvertAll(m=>m.name))=="PropBoat01|PropBoat02|Boat 1 (Floating)|Coast Guard Boat (Floating)|Pontoon Boat (Floating)|Sailboat (Floating)|Small Sailboat","boats of a package");
    // Order does not depend on the order of the scan.
    var fleet=new List<BoatSource>();foreach(var name in packed){fleet.Add(Hull(name,"",fleet.Count));fleet.Add(Hull(name," (b)",fleet.Count));}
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
    foreach(var change in new Func<BoatSource,BoatSource>[]{s=>{s.min.x-=.5f;return s;},s=>{s.max.z+=.5f;return s;},s=>{s.min.y-=.00001f;return s;},s=>{s.lift=.2f;return s;}}){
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

    // C03.3. What the panel sends names its contour, and a late command goes nowhere.
    {
        var s=Scene();var p=new MarinaPanel(s,()=>stock);MarinaSettings Of(int k)=>s.sections[k].boats;
        string Both()=>string.Join("|",s.sections.ConvertAll(x=>x.id+x.boats.on+x.boats.fill+x.boats.interval+x.boats.sides+x.boats.alongside+x.boats.random+string.Join(",",x.boats.types.ConvertAll(t=>t.key))));
        p.Follow("a");Is(p.Receive("@a:on")&&p.Receive("@a:fill:50")&&Of(0).fill==.5f&&!Of(1).on,"named command");
        // A is being dragged when B is chosen.
        p.Follow("b");p.Receive("@b:on");string still=Both();
        foreach(var c in new[]{"@a:fill:80","@a:fill:90","@a:on","@a:random","@a:side:left","@a:lie:along","@a:interval:1","@a:size:small","@a:type:"+motor.id,"@a:select:a","@b:select:a","select:a"})
            Is(!p.Receive(c)&&Both()==still&&p.State().selected=="b","late "+c);
        Is(p.Receive("@b:fill:20")&&Of(1).fill==.2f&&Of(0).fill==.5f,"the new contour listens");
        // Back again: the same contour, the same settings.
        p.Follow("a");Is(p.State().selected=="a"&&p.State().fill==50&&!p.Receive("@b:fill:30")&&p.Receive("@a:fill:60")&&Of(1).fill==.2f,"there and back");
        // No name, no such name, no command.
        still=Both();foreach(var c in new[]{null,"","on","fill:10","@","@:on","@a","@a:","@c:on","@A:on","@a :on","a:on","@%:on","@%61b:on"})Is(!p.Receive(c)&&Both()==still,"unnamed "+c);
        // The chosen one is removed: the next in the list does not take its commands.
        p.Follow("a");s.sections.RemoveAt(0);p.Touch();still=Both();
        Is(p.Chosen==null&&p.State()==null&&!p.Receive("@a:fill:10")&&!p.Receive("@b:fill:10")&&Both()==still,"a removed contour");
        p.Follow("nobody");Is(p.State()==null&&!p.Receive("@nobody:on")&&!p.Receive("@b:on")&&Both()==still,"a contour without a section");
        p.Follow(null);Is(p.State()==null&&!p.Receive("@b:on"),"nothing chosen");
        p.Follow("b");Is(p.State().selected=="b"&&p.Receive("@b:on"),"chosen again");
        // The same line as in Tests/UI.mjs.
        s.sections[0].id="порт:1 %/@";p.Follow(s.sections[0].id);p.Touch();Is(p.Receive("@%D0%BF%D0%BE%D1%80%D1%82%3A1%20%25%2F%40:on")&&Of(0).on,"any id");
    }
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
    samples["contour"]=First(stock,s=>{s.sections[0].axis=null;s.sections[0].ring=new List<Vector2>{new(0,0),new(40,0),new(40,20),new(0,20)};s.depth=q=>q.x<8?-1:5;});
    Is(samples["contour"].around&&samples["contour"].capacity>0&&samples["contour"].blocked[0].id=="land","contour");
    var strange=motor;strange.name="PropBoat01";strange.floating=false;samples["draft unknown"]=First(With(strange));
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
{
    // C02.1. A contour takes boats along its outer edges, however it was drawn.
    void Is(bool ok,string what){if(!ok)throw new Exception("Contour berths: "+what);}
    BoatModel Hull1(string key,float length,float width,float draft)=>BoatCatalog.Restore(new BoatSource{id=key,name=key,floating=true,
        min=new Vector3(-width/2,-draft,-length/2),max=new Vector3(width/2,3,length/2)});
    var dinghy=Hull1("dinghy",6,2.5f,.6f);var yacht=Hull1("yacht",11,3.5f,1.8f);
    Branch Shape(string id,List<Vector2> ring,params BoatModel[] models){
        var b=new Branch{id=id,ring=ring,seed=5};foreach(var x in models)b.types.Add(new BoatType{model=x,here=true});return b;
    }
    Marina Water(params Branch[] all1){var m=new Marina{depth=_=>5f};m.branches.AddRange(all1);return m;}
    List<Vector2> Rect(float x0,float y0,float x1,float y1)=>new List<Vector2>{new(x0,y0),new(x1,y0),new(x1,y1),new(x0,y1)};
    string Show(Berths r)=>string.Join(";",r.all.ConvertAll(b=>b.key+b.issue+b.origin.x.ToString("R")+"|"+b.origin.y.ToString("R")+b.forward.x.ToString("R")+b.forward.y.ToString("R")+b.type+b.filled+b.visible));
    int hulls2=0;
    // From the outside: nothing overlaps, the depth is there, and the counts are those of the places.
    void Sound(Marina m,Berths r,string what){
        var seen=new List<Berth>();
        foreach(var b in r.all)if(b.Open){
            hulls2++;
            foreach(var area in m.branches)if(area.ring!=null)Is(!Join.InteriorsOverlap(b.hull,area.ring),what+" boat in a contour "+b.key);
                else Is(!Join.InteriorsOverlap(b.hull,WalkPath.Outline(area.axis,area.width)),what+" boat in a walkway "+b.key);
            foreach(var areas in new[]{m.decks,m.zones})if(areas!=null)foreach(var a in areas)Is(!Join.InteriorsOverlap(b.hull,a),what+" boat in an area "+b.key);
            foreach(var o in seen)Is(!Join.InteriorsOverlap(b.hull,o.hull),what+" boats meet "+b.key+" "+o.key);
            seen.Add(b);
            var type=m.branches.Find(x=>x.id==b.branch).types[b.type].model;type.TryDraft(out float draft);
            for(int i=0;i<=10;i++)for(int k=0;k<=10;k++){
                var q=b.hull[0]+(b.hull[1]-b.hull[0])*(i/10f)+(b.hull[3]-b.hull[0])*(k/10f);
                Is(m.depth(q) is float d&&d>=draft,what+" depth "+b.key);
            }
        }
        Is(seen.Count==r.Capacity&&r.all.FindAll(b=>b.filled).Count==r.Filled&&r.all.FindAll(b=>b.visible).Count==r.Visible,what+" counts");
    }
    // Every start and both ways round: not one place, model or filling differs, to the last bit.
    void Same(Func<List<Vector2>,Marina> make,List<Vector2> ring,string what){
        var want=Show(Berths.Lay(make(ring)));
        foreach(bool flip in new[]{false,true})for(int start=0;start<ring.Count;start++){
            var turned=new List<Vector2>();for(int i=0;i<ring.Count;i++)turned.Add(ring[(start+i)%ring.Count]);
            if(flip)turned.Reverse();
            Is(Show(Berths.Lay(make(turned)))==want,what+" from corner "+start+(flip?" backwards":""));
        }
    }
    int On(Berths r,Vector2 outward,string id="a")=>r.all.FindAll(b=>b.branch==id&&b.Open&&(b.outward-outward).magnitude<.001f).Count;
    Vector2 east=new(1,0),north=new(0,1),west=new(-1,0),south=new(0,-1);

    // Boats 2.5 m wide and 3 m between: 40 m take seven, 20 m take four.
    var box=Rect(0,0,40,20);var boxed=Berths.Lay(Water(Shape("a",box,dinghy)));Sound(Water(Shape("a",box,dinghy)),boxed,"box");
    Is(On(boxed,south)==7&&On(boxed,north)==7&&On(boxed,east)==4&&On(boxed,west)==4&&boxed.Capacity==22&&boxed.all.Count==22,"box "+boxed.Capacity);
    Same(r=>{var m=Water(Shape("a",r,dinghy,yacht));m.branches[0].fill=.6f;return m;},box,"box");
    // A point in the middle of an edge is not a corner.
    var dotted=new List<Vector2>{new(0,0),new(13,0),new(29,0),new(40,0),new(40,20),new(0,20),new(0,7)};
    Is(Show(Berths.Lay(Water(Shape("a",dotted,dinghy))))==Show(boxed),"points on an edge");Same(r=>Water(Shape("a",r,dinghy)),dotted,"points on an edge");
    // A slow curve stays a curve: many tiny turns are not taken for a straight edge.
    {
        var arc=new List<Vector2>{new(0,-30)};for(int i=0;i<=120;i++)arc.Add(new Vector2(60*MathF.Cos((i-60)*.01f)-60+40,60*MathF.Sin((i-60)*.01f)));arc.Add(new Vector2(0,30));
        var m=Water(Shape("a",arc,dinghy));Sound(m,Berths.Lay(m),"curve");Same(r=>Water(Shape("a",r,dinghy)),arc,"curve");
        // Even with a point every 12 cm, where each turn alone is next to nothing.
        var fine=new List<Vector2>{new(0,-30)};for(int i=0;i<=500;i++)fine.Add(new Vector2(60*MathF.Cos((i-250)*.002f)-20,60*MathF.Sin((i-250)*.002f)));fine.Add(new Vector2(0,30));
        m=Water(Shape("a",fine,dinghy));var bent=Berths.Lay(m);Sound(m,bent,"fine curve");Is(bent.all.Count>0&&bent.all.TrueForAll(b=>b.outward.x<.6f),"a curve taken for a straight edge");
    }
    // Nothing to go by.
    foreach(var bad in new[]{new List<Vector2>(),new List<Vector2>{new(0,0),new(9,0)},new List<Vector2>{new(0,0),new(20,0),new(40,0)},new List<Vector2>{new(1,1),new(1,1),new(1,1)},new List<Vector2>{new(0,0),new(float.NaN,0),new(9,9)}})
        Is(Berths.Lay(Water(Shape("a",bad,dinghy))).all.Count==0,"no contour");
    Is(Berths.Lay(Water(Shape("a",Rect(0,0,2.4f,2.4f),dinghy))).all.Count==0,"contour too small");

    // Concave: a bay 8 m wide has no room for boats from both of its sides, a wide one does.
    foreach(float gulf in new[]{5f,8,16,30}){
        var u1=new List<Vector2>{new(0,0),new(20+gulf,0),new(20+gulf,30),new(10+gulf,30),new(10+gulf,10),new(10,10),new(10,30),new(0,30)};
        var m=Water(Shape("a",u1,dinghy,yacht));var r=Berths.Lay(m);Sound(m,r,"bay "+gulf);Same(x=>Water(Shape("a",x,dinghy,yacht)),u1,"bay "+gulf);
        int inside=r.all.FindAll(b=>b.Open&&b.edge.x>9&&b.edge.x<11+gulf&&b.edge.y>10&&b.edge.y<30&&Math.Abs(b.outward.x)>.5f).Count;
        Is(gulf<6?inside==0:inside>0,"boats in a bay of "+gulf+": "+inside);
    }
    // The shore: land under the west half, boats only where there is water.
    {
        var m=Water(Shape("a",box,dinghy));m.depth=q=>q.x<15?-1:4;var r=Berths.Lay(m);Sound(m,r,"shore");
        Is(On(r,west)==0&&On(r,east)==4&&On(r,south)>0&&r.all.TrueForAll(b=>b.Open||b.issue==BerthIssue.Land),"shore");
        Same(x=>{var y=Water(Shape("a",x,dinghy));y.depth=m.depth;return y;},box,"shore");
        m.depth=null;Is(Berths.Lay(m) is {Capacity:0} dark&&dark.all.TrueForAll(b=>b.issue==BerthIssue.UnknownDepth),"unknown depth");
    }
    // A shared edge: the neighbour covers 12 of 40 m. The rest keeps a grid of its own, no place is spoilt.
    foreach(bool flat1 in new[]{true,false}){
        var next=Rect(28,20,40,44);
        var m=flat1?Water(Shape("a",box,dinghy),Shape("b",next,dinghy)):Water(Shape("a",box,dinghy));if(!flat1)m.decks=new List<List<Vector2>>{next};
        var r=Berths.Lay(m);Sound(m,r,"shared edge");
        // 27.7 m are left beside the fender: five boats.
        Is(On(r,north)==5,"shared edge "+On(r,north));
        Is(r.all.TrueForAll(b=>b.issue!=BerthIssue.Deck),"places behind the neighbour");
        Same(x=>{var y=Water(Shape("a",x,dinghy));if(flat1)y.branches.Add(Shape("b",next,dinghy));else y.decks=m.decks;return y;},box,"shared edge");
        if(flat1){
            Is(On(r,south,"b")==0,"the shared edge of the neighbour");
            m.branches.Reverse();Is(Show(Berths.Lay(m))==Show(r),"order of contours");
        }
    }
    // A neighbour in the middle leaves two rests, a whole one leaves none, and a passage works like a neighbour without the fender.
    {
        var m=Water(Shape("a",box,dinghy));
        m.decks=new List<List<Vector2>>{Rect(15,20,25,50)};var r=Berths.Lay(m);Sound(m,r,"middle");Is(On(r,north)==6,"two rests "+On(r,north));
        m.decks=new List<List<Vector2>>{Rect(0,20,40,50)};r=Berths.Lay(m);Is(On(r,north)==0&&r.Capacity==15,"whole edge shared "+r.Capacity);
        m.decks=null;m.zones=new List<List<Vector2>>{Rect(15,18,25,24)};r=Berths.Lay(m);Sound(m,r,"passage");Is(On(r,north)==6&&r.all.TrueForAll(b=>b.issue==BerthIssue.None),"passage "+On(r,north));
        // Further out than the boats reach it takes nothing.
        m.zones=null;m.decks=new List<List<Vector2>>{Rect(15,27,25,50)};Is(On(Berths.Lay(m),north)==7,"a far deck");
        // A U-shaped neighbour takes the water at its legs alone.
        m.decks=new List<List<Vector2>>{new List<Vector2>{new(0,20),new(2,20),new(2,40),new(38,40),new(38,20),new(40,20),new(40,50),new(0,50)}};
        r=Berths.Lay(m);Sound(m,r,"legs");Is(On(r,north)==6,"between two legs "+On(r,north));
    }
    // A contour and a walkway side by side: one check of collisions, and the walkway is laid as ever.
    {
        var arm=new Branch{id="w",axis=new List<Vector2>{new(0,-12),new(40,-12)},seed=3};arm.types.Add(new BoatType{model=dinghy,here=true});
        var m=Water(Shape("a",box,dinghy),arm);var r=Berths.Lay(m);Sound(m,r,"walkway");
        Is(r.Of("w").capacity>0&&r.all.Exists(b=>b.issue==BerthIssue.Boat),"a walkway next to a contour");
        Is(r.all.FindAll(b=>b.branch=="w").TrueForAll(b=>b.key.Contains("/L/")||b.key.Contains("/R/"))&&r.all.FindAll(b=>b.branch=="a").TrueForAll(b=>b.key.Contains("/E/")),"keys");
        arm.id="0";r=Berths.Lay(m);var single=Berths.Lay(Water(arm));Sound(m,r,"walkway first");
        Is(r.Of("0").capacity==14&&Show(single)==string.Join(";",Show(r).Split(';')[..single.all.Count])&&On(r,south)==0,"a walkway that comes first is laid as if alone");
    }
    // Random stars, two at a time, over an uneven bed. Slanted neighbours and passages included.
    var luck=new System.Random(8);float L(float a,float b)=>a+(float)luck.NextDouble()*(b-a);int found=0,closed1=0;
    for(int turn=0;turn<60;turn++){
        List<Vector2> Star(float x,float y){int n=luck.Next(4,9);var ring=new List<Vector2>();for(int i=0;i<n;i++){float a=(i+L(0,.6f))*2*MathF.PI/n,d=L(8,32);ring.Add(new Vector2(x+d*MathF.Cos(a),y+d*MathF.Sin(a)));}return ring;}
        var one=Star(L(-900,900),L(-900,900));var mid=one[0];var two=Star(mid.x+L(20,45),mid.y+L(-20,20));
        var zone1=Star(mid.x,mid.y);zone1=zone1.ConvertAll(q=>mid+(q-mid)*.2f);
        float gap=L(0,4),share=L(0,1);bool along1=luck.Next(2)==0,draw=luck.Next(2)==0;float px=L(0,6),py=L(0,6);
        Marina Make(List<Vector2> ring){
            var m=Water(Shape("a",ring,dinghy,yacht),Shape("b",two,yacht,dinghy));m.zones=new List<List<Vector2>>{zone1};
            m.depth=q=>3+2.5f*MathF.Sin(q.x*.05f+px)+MathF.Cos(q.y*.04f+py);
            foreach(var b in m.branches){b.interval=gap;b.fill=share;b.alongside=along1;b.random=draw;}
            return m;
        }
        var laid1=Berths.Lay(Make(one));Sound(Make(one),laid1,"star "+turn);Same(Make,one,"star "+turn);
        found+=laid1.Capacity;closed1+=laid1.all.Count-laid1.Capacity;
    }
    Is(found>300&&closed1>50,"stars say something "+found+" "+closed1);

    // Counts, preview and the plan of changes come from the one layout.
    {
        var stock4=BoatCatalog.Build(new[]{new BoatSource{id="StaticObjectPrefab:MotorBoat_LowTri",name="MotorBoat_LowTri",floating=true,min=new Vector3(-1.25f,-.8f,-3.5f),max=new Vector3(1.25f,3,3.5f)}});
        var s=new MarinaScene{depth=q=>q.x<15?-1:4};s.sections.Add(new MarinaSection{id="a",ring=box,water=10});
        var p=new MarinaPanel(s,()=>stock4);p.Command("on");p.Command("fill:60");
        var state=p.State();var drawn=p.Marks;
        Is(state.around&&!p.Command("side:left")&&state.capacity==p.Layout.Capacity&&state.filled==p.Layout.Filled,"panel of a contour");
        Is(drawn.Count==state.capacity&&drawn.FindAll(x=>x.kind==MarkKind.Boat).Count==state.visible&&drawn.TrueForAll(x=>x.points==x.berth.hull),"preview of a contour");
        var plan4=BoatPlan.Make(BoatIntent.Apply,"pier",null,s,p.Layout);
        Is(plan4.steps.FindAll(x=>x.act==BoatAct.Create).Count==state.visible&&state.visible>0,"plan of a contour "+plan4.steps.Count);
    }
    Console.WriteLine($"PASS contour berths: {hulls2} hulls, every corner and both ways round, bays, shore, shared edges, passages, 60 pairs of stars ({found} open, {closed1} blocked)");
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
    // Places closed by a click: the others stand, a second click brings the same picture back.
    {
        Is(Drawn(view)==set1,"as applied");
        foreach(var id in new[]{"a","b"})foreach(var kind in new[]{MarkKind.Boat,MarkKind.Free}){
            var mark=view.Marks.Find(m=>m.section.id==id&&m.kind==kind);var middle17=(mark.points[0]+mark.points[2])*.5f;string key17=mark.berth.key;
            view.Command("select:"+(id=="a"?"b":"a"));Is(view.Shown.Count>0&&view.Shown.TrueForAll(m=>m.section.id!=id)&&view.Under(_=>middle17)==null,"only the chosen contour has places to see and click");
            view.Command("select:"+id);
            var count17=view.Layout.Of(id);
            Is(view.Under(_=>middle17)==mark.berth&&view.Under(_=>null)==null&&view.Under(_=>new Vector2(-500,0))==null,"the place under the cursor");
            Is(view.Toggle(mark.berth),"closed");string cross=Drawn(view);
            Is(cross==set1.Replace(kind+id+key17+string.Join(",",mark.points),"Barred"+id+key17+string.Join(",",mark.points))&&cross!=set1,"only this place changes "+key17);
            var less=view.Layout.Of(id);bool boat=kind==MarkKind.Boat;
            Is(less.capacity==count17.capacity-1&&less.filled==count17.filled-(boat?1:0)&&less.visible==count17.visible-(boat?1:0),"counts without the closed place");
            // Other boats number the places anew; the spot on the water stays closed.
            foreach(var c in new[]{"select:"+id,"interval:0","fill:100"})view.Command(c);
            foreach(var m in view.Marks)if(m.section.id==id&&m.berth!=null)Is(m.kind==MarkKind.Barred==Berths.Barred(m.section.boats.bars,m.points),"closed by the spot");
            view.Cancel();Is(Drawn(view)==set1,"cancel opens it");
            view.Toggle(view.Layout.all.Find(b=>b.key==key17));view.Toggle(view.Under(_=>middle17));Is(Drawn(view)==set1,"the second click opens it");
        }
        foreach(var b in view.Layout.all.FindAll(b=>b.Open&&b.branch=="a"))view.Toggle(b);
        view.Command("select:a");Is(view.State().capacity==0&&!Array.Exists(view.State().notes,n=>n.id=="allBlocked"),"all closed by hand is no warning");
        view.Cancel();
    }
    // A closed place gives its water to the smaller boats of the contour beside it, and to them only.
    {
        MarinaPanel Corner(string pier,string arm){
            var s=new MarinaScene{depth=_=>5,zones=new List<List<Vector2>>()};
            s.sections.Add(new MarinaSection{id=pier,ring=new List<Vector2>{new(-6,-40),new(0,-40),new(0,40),new(-6,40)},level=.4f});
            s.sections.Add(new MarinaSection{id=arm,ring=new List<Vector2>{new(0,-1.5f),new(40,-1.5f),new(40,1.5f),new(0,1.5f)},level=.4f});
            s.decks=s.sections.ConvertAll(o=>o.ring);
            var p=new MarinaPanel(s,()=>stock1);
            foreach(var id in new[]{pier,arm}){p.Command("select:"+id);p.Command("on");p.Command("fill:100");}
            return p;
        }
        var view18=Corner("a","b");
        List<Berth> Boats(string id)=>view18.Layout.all.FindAll(b=>b.branch==id&&b.visible);
        string Look(string id)=>string.Join("|",Boats(id).ConvertAll(b=>b.key+b.type+b.origin));
        // The place of the pier nearest to the joint.
        var nearest18=Boats("a").FindAll(b=>b.edge.x>-.1f&&b.edge.y>0);nearest18.Sort((x,y)=>x.edge.y.CompareTo(y.edge.y));
        int arm18=Boats("b").Count;string pier18=Look("a"),arms18=Look("b");
        view18.Toggle(nearest18[0]);
        Is(Boats("b").Count>arm18,"the neighbour takes the water "+arm18+" "+Boats("b").Count);
        Is(Boats("a").Count==pier18.Split('|').Length-1&&Boats("a").TrueForAll(b=>pier18.Contains(b.key+b.type+b.origin)),"its own boats stay");
        Is(Boats("b").Exists(b=>Join.InteriorsOverlap(b.hull,nearest18[0].hull)),"a boat lies on the closed place");
        foreach(var one in Boats("a"))foreach(var two in Boats("b"))Is(!Join.InteriorsOverlap(one.hull,two.hull),"boats overlap");
        view18.Toggle(view18.Layout.all.Find(b=>b.key==nearest18[0].key));
        Is(Look("a")==pier18&&Look("b")==arms18,"opened again as before");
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
    // A closed place loses its boat, even while the depth is unknown, and nothing else changes.
    foreach(bool blind in new[]{false,true}){
        Open();Settle("before closing");var spot17=panel3.Layout.all.Find(b=>b.visible);panel3.Toggle(spot17);
        if(blind){bed3=_=>null;scene3.depthReady=false;scene3.depthVersion++;}
        var gone17=Plan1();Is(gone17.Changes==1&&gone17.steps.Exists(s=>s.act==BoatAct.Remove&&s.berth==spot17.key),"closed place "+blind+" "+Tally(gone17));
        if(blind)continue;
        Do(gone17);panel3.Toggle(panel3.Layout.all.Find(b=>b.key==spot17.key));Is(Plan1().steps.FindAll(s=>s.act==BoatAct.Create).Count==1,"opened again");Exact("opened again");
    }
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
    // C05.1a. The pier itself takes boats along its edges, next to two walkways. The editor's choice goes through Follow,
    // every setting through Receive. The ring comes before the walkways or after them, by its id.
    int matched6=matched,turned6=0,late6=0;
    MarinaScene Mixed(string id,List<Vector2> ring){
        var s=Pier5();s.decks=null;s.sections.Add(new MarinaSection{id=id,ring=new List<Vector2>(ring),level=2});
        foreach(var x in s.sections)x.water=10;return s;
    }
    foreach(var ringId in new[]{"r","0"})foreach(var setting in new[]{"","lie:along","random","fill:100","interval:0"}){
        string at6=$"mixed '{setting}' {ringId}";
        Reset();cat3=catalogs["all"];scene3=Mixed(ringId,covePier);panel3=new MarinaPanel(scene3,()=>cat3);
        void Tell(string id,params string[] commands){panel3.Follow(id);foreach(var c in commands)if(c!="")Is(panel3.Receive("@"+id+":"+c),at6+": refused "+id+" "+c);}
        MarinaSettings Of6(string id)=>scene3.sections.Find(s=>s.id==id).boats;
        Tell("a","on","fill:80");Tell("b","on","lie:along","side:left","fill:60");Tell(ringId,"on","fill:70",setting);
        Is(!panel3.Receive("@"+ringId+":side:left")&&panel3.State().around&&panel3.State().selected==ringId,at6+": a ring has no sides");
        Is(BoatPlan.Make(BoatIntent.Preview,"me",book,scene3,panel3.Layout).steps.Count==0&&world.Count==1,at6+": the preview builds nothing");
        string places6=Places();Do(Plan1());panel3.Apply();Same(at6,false);string built6=Objects();
        foreach(var id in new[]{"a","b",ringId})Is(Mine().FindAll(h=>h.branch==id).Count==panel3.Layout.Of(id).visible&&panel3.Layout.Of(id).visible>0,at6+": boats of "+id);
        Is(Plan1().Changes==0,at6+": a second apply");

        // The choice moves on, and what was sent for the last contour comes late. Neither draws nor builds anything.
        foreach(var (from,to) in new[]{(ringId,"a"),("a",ringId),(ringId,"b"),("b","a")}){
            panel3.Follow(from);panel3.Follow(to);var lines6=panel3.Marks;
            foreach(var c in new[]{"fill:5","on","random","lie:along","lie:end","interval:7","size:small","side:right"}){Is(!panel3.Receive("@"+from+":"+c),at6+": late "+c);late6++;}
            Is(panel3.State().selected==to&&panel3.Marks==lines6&&Places()==places6&&Plan1().Changes==0,at6+": a late command from "+from+" to "+to);
        }
        // Settings of one contour change its own boats alone, and only once applied. Cancel brings all of it back.
        foreach(var id in new[]{ringId,"a","b"}){
            Tell(id,"fill:10");var p=Plan1();
            Is(p.Changes>0&&p.steps.TrueForAll(s=>s.branch==id||s.act==BoatAct.Keep),at6+": fewer boats at "+id+" "+Tally(p));
            Is(panel3.Marks.FindAll(m=>m.kind==MarkKind.Boat).Count==panel3.Layout.Visible&&p.steps.FindAll(s=>s.act!=BoatAct.Remove).Count==panel3.Layout.Visible,at6+": preview and plan differ at "+id);
            Tell(id,"on");Is(BoatPlan.Make(BoatIntent.Cancel,"me",book,scene3,panel3.Layout).steps.Count==0,at6+": cancel builds nothing");
            panel3.Cancel();Is(Places()==places6&&Plan1().Changes==0&&Objects()==built6&&Of6(id).on,at6+": cancel at "+id);Same(at6+" cancelled",false);
        }
        // Changed, applied and changed back: the same places again.
        Tell(ringId,"fill:0");Do(Plan1());Same(at6+" emptied",false);Is(!Mine().Exists(h=>h.branch==ringId),at6+": emptied");
        panel3.Cancel();Do(Plan1());Same(at6+" filled again",false);Is(Places()==places6,at6+": filled again");built6=Objects();

        // Opened again from plain values: contours in another order, the ring from every corner and both ways round.
        var rows6=scene3.sections.ConvertAll(s=>(s.id,s.boats.on,s.boats.started,s.boats.sides,s.boats.alongside,s.boats.random,s.boats.interval,s.boats.fill,s.boats.seed,
            types:s.boats.types.ConvertAll(m=>new BoatSource{id=m.key,name=m.name,order=m.order,min=m.min,max=m.max,floating=m.floating,lift=m.lift})));
        foreach(bool backwards in new[]{false,true})for(int turn6=0;turn6<covePier.Count;turn6++){
            var loop6=new List<Vector2>();for(int k=0;k<covePier.Count;k++)loop6.Add(covePier[(turn6+k)%covePier.Count]);
            if(backwards)loop6.Reverse();
            string way=at6+$": opened from corner {turn6}{(backwards?" backwards":"")}";
            void Reopen(string cat){
                cat3=catalogs[cat];scene3=Mixed(ringId,loop6);scene3.sections.Reverse();
                foreach(var r in rows6)Of6x(r.id).boats=new MarinaSettings{on=r.on,started=r.started,sides=r.sides,alongside=r.alongside,random=r.random,interval=r.interval,fill=r.fill,seed=r.seed,types=r.types.ConvertAll(BoatCatalog.Restore)};
                panel3=new MarinaPanel(scene3,()=>cat3);panel3.Follow(ringId);turned6++;
            }
            MarinaSection Of6x(string id)=>scene3.sections.Find(s=>s.id==id);
            // First without the package, then with it.
            Reopen("none");Is(Plan1().Changes==0&&Places()==places6&&panel3.State().visible==0,way+" without the package");Same(way+" without the package",true);
            Reopen("all");Is(Plan1().Changes==0&&Places()==places6&&Objects()==built6,way+" "+Tally(Plan1()));Same(way,false);
            // The same ring turned round in an open editor.
            Of6x(ringId).ring.Reverse();panel3.Touch();Is(Plan1().Changes==0&&Places()==places6,way+", then turned round");
        }
        // The chosen ring is removed: its boats go, the walkways stay, and nobody takes its commands.
        var others6=Mine().FindAll(h=>h.branch!=ringId).ConvertAll(h=>h.id);
        panel3.Follow(ringId);scene3.sections.RemoveAll(s=>s.id==ringId);scene3.decks=new List<List<Vector2>>{covePier};panel3.Touch();
        Is(panel3.State()==null&&!panel3.Receive("@"+ringId+":fill:5")&&!panel3.Receive("@a:fill:5"),at6+": commands of a removed ring");
        // A ring that came first leaves water to the walkways, and they may take it. One that came last leaves them as they were.
        var gone6=Plan1();Is(ringId=="0"||gone6.steps.FindAll(s=>s.act==BoatAct.Remove).TrueForAll(s=>s.branch==ringId)&&others6.TrueForAll(id=>!gone6.steps.Exists(s=>s.id==id&&s.act!=BoatAct.Keep)),at6+": a removed ring "+Tally(gone6));
        Do(gone6);Same(at6+" without the ring",false);Is(!Mine().Exists(h=>h.branch==ringId),at6+": boats of a removed ring");
        Do(BoatPlan.Make(BoatIntent.RemoveOwner,"me",book));Is(world.Count==1&&book.Count==1,at6+": removed with the pier");
    }
    Console.WriteLine($"PASS mixed marina: 10 runs of a ring and two walkways, {matched-matched6} boats as drawn, {turned6} openings, {late6} late commands dropped");
}
{
    void Is(bool ok,string what){if(!ok)throw new Exception("Marina site: "+what);}
    // What is saved comes back the same, through text and all.
    var fields14=new System.Text.Json.JsonSerializerOptions{IncludeFields=true};
    BoatSource Boat14(string name,float length,float width,float draft,float lift)=>new BoatSource{id="StaticObjectPrefab:"+name,name=name,floating=true,lift=lift,
        min=new Vector3(-width/2,-draft-lift,-length/2),max=new Vector3(width/2,3,length/2-.6f)};
    var stock14=BoatCatalog.Build(new[]{Boat14("Boat 1 (Floating)",10.2f,3.1f,1.2f,-1.3f),Boat14("Sailboat (Floating)",12.8f,3.8f,2,-2)});
    var kept14=new MarinaSettings{on=true,started=true,alongside=true,random=false,sides=MoorSide.Left,interval=1.5f,fill=.35f,seed=-77,types=new List<BoatModel>(stock14.Models)};
    MarinaSettings Through(MarinaSettings s)=>System.Text.Json.JsonSerializer.Deserialize<SavedMarina>(System.Text.Json.JsonSerializer.Serialize(SavedMarina.Of(s),fields14),fields14).Read();
    var back14=Through(kept14);
    Rocking.BoatAt(1,5,1,25,100,out float high,out float turnX,out float turnZ);
    Rocking.BoatAt(1,5,1,25,50,out float low,out float lowX,out float lowZ);
    Is(Math.Abs(high*.5f-low)<.00001f&&Math.Abs(turnX*.5f-lowX)<.00001f&&Math.Abs(turnZ*.5f-lowZ)<.00001f,"rocking amplitude scales");
    Rocking.BoatAt(1,5,1,0,100,out low,out lowX,out lowZ);
    Is(low==0&&lowX==0&&lowZ==0,"zero speed stops rocking");
    Rocking.BoatAt(1,5,1,25,0,out low,out lowX,out lowZ);
    Is(low==0&&lowX==0&&lowZ==0,"zero amplitude stops rocking");
    Is(back14.on&&back14.started&&back14.alongside&&!back14.random&&back14.sides==MoorSide.Left&&back14.interval==1.5f&&back14.fill==.35f&&back14.seed==-77&&back14.types.Count==2&&back14.types.TrueForAll(stock14.Holds),"saved and read");
    Is(SavedMarina.Of(new MarinaSettings())==null&&SavedMarina.Of(null)==null,"a contour without a marina saves nothing");
    kept14.on=false;Is(!Through(kept14).on&&Through(kept14).types.Count==2,"switched off, the choice stays");
    var bad14=new SavedMarina{on=true,sides=9,interval=float.NaN,fill=7,types=new[]{null,new SavedBoat(),new SavedBoat{key="x",box=new float[6]},new SavedBoat{key="y",box=new float[2]}}}.Read();
    kept14.bars.AddRange(new[]{new Vector2(3.25f,-7.5f),new Vector2(-1,2)});var shut14=Through(kept14).bars;
    Is(shut14.Count==2&&shut14[0]==kept14.bars[0]&&shut14[1]==kept14.bars[1]&&back14.bars.Count==0,"closed places are saved");
    Is(new SavedMarina{bars=new[]{1,float.NaN,2,3,4}}.Read().bars.Count==1,"broken closed places");
    Is(bad14.types.Count==0&&bad14.sides==MoorSide.Both&&bad14.interval==3&&bad14.fill==1,"a broken save");
    // A copy of a contour is the same contour with settings of its own.
    var one14=new Part{points=new List<Vector2>{new(0,0),new(40,0),new(40,12),new(0,12)}};one14.boats.on=one14.boats.started=true;one14.boats.types.AddRange(stock14.Models);
    var two14=one14.Copy();two14.boats.fill=0;two14.boats.types.Clear();
    Is(two14.id==one14.id&&one14.boats.fill==.75f&&one14.boats.types.Count==2&&new Part().id!=new Part().id,"copies of a contour");
    // Contours and a walkway become sections, what is not closed yet does not.
    var walk14=new Part{axis=new List<Vector2>{new(40,6),new(80,6)},pathWidth=3};walk14.points=WalkPath.Outline(walk14.axis,3);
    var parts14=new List<Part>{one14,walk14,new Part()};var site14=new MarinaScene{depth=_=>5f};
    void Fill14(List<Link> links=null,List<List<Vector2>> decks=null)=>MarinaSite.Fill(site14,parts14,_=>2,links,decks,ring=>MarinaSite.Water(ring,q=>q.x<20?null:7f));
    Fill14();
    Is(site14.sections.Count==2&&site14.sections[0].ring==one14.points&&site14.sections[0].boats==one14.boats&&site14.sections[0].water==7&&site14.sections[1].axis==walk14.axis&&site14.sections[1].ring==null&&site14.sections[1].width==3&&site14.sections[1].water==null,"sections");
    var panel14=new MarinaPanel(site14,()=>stock14);panel14.Follow(one14.id);
    Is(panel14.Receive("@"+one14.id+":fill:100")&&one14.boats.fill==1,"the panel changes the contour itself");
    int all14=panel14.Layout.Visible;Is(all14>8,"boats at the contour "+all14);
    // The key changes with the shape and nothing else.
    string key14=MarinaSite.Key(site14);one14.boats.fill=.5f;Fill14();Is(MarinaSite.Key(site14)==key14,"the same shape");
    one14.points[1]=new Vector2(41,0);Is(MarinaSite.Key(site14)!=key14,"a moved point");one14.points[1]=new Vector2(40,0);one14.boats.fill=1;
    // Water in front of a ladder is kept free.
    var ways14=new Ways();ways14.ladders.Add(new Ladder{center=new Vector2(20,0),along=new Vector2(1,0),outward=new Vector2(0,-1)});
    Fill14(ways14);panel14.Touch();var laid14=panel14.Layout;
    Is(site14.zones.Count==1&&laid14.Visible>0&&laid14.all.TrueForAll(b=>!b.Open||!Join.InteriorsOverlap(b.hull,site14.zones[0]))&&laid14.Visible<=all14,"a boat before the ladder");
    Is(MarinaSite.Water(one14.points,_=>null)==null&&MarinaSite.Water(one14.points,q=>float.NaN)==null,"no water");
    Is(MarinaSite.Close(new List<Vector2>{new(0,0),new(1,1)},new List<Vector2>{new(5,0),new(6,1)},4.1f)&&!MarinaSite.Close(new List<Vector2>{new(0,0),new(1,1)},new List<Vector2>{new(5,0),new(6,1)},3.9f),"near and far");
    // After loading: only what is lost is put back, never more, and nothing is moved or removed.
    Fill14();panel14.Touch();var full14=panel14.Layout;var held14=new List<HeldBoat>();long next14=1;
    foreach(var s in BoatPlan.Make(BoatIntent.Apply,"pier",held14,site14,full14).steps)held14.Add(new HeldBoat{id=next14++,owner="pier",branch=s.branch,berth=s.berth,model=s.model.key,alive=true,origin=s.origin,forward=s.forward,height=s.height});
    {
        // While the pier is edited only the boats of the chosen contour are hidden, and those that are about to change.
        var still14=BoatPlan.Make(BoatIntent.Apply,"pier",held14,site14,full14);
        foreach(string pick14 in new[]{"",held14[0].branch}){
            var seen14=still14.Seen(pick14);
            foreach(var h in held14)Is(seen14.Contains(h.id)==(h.branch!=pick14),"boats seen beside "+pick14);
        }
        var gone14=new List<HeldBoat>(held14);var odd14=gone14[0];odd14.origin+=new Vector2(1,0);gone14[0]=odd14;
        Is(!BoatPlan.Make(BoatIntent.Apply,"pier",gone14,site14,full14).Seen("").Contains(odd14.id),"a boat that is to be moved is hidden");
    }
    Is(held14.Count==full14.Visible&&MarinaSite.Missing(BoatPlan.Make(BoatIntent.Apply,"pier",held14,site14,full14),held14.Count,full14.Visible).Count==0,"nothing is lost");
    held14.RemoveRange(0,3);Is(MarinaSite.Missing(BoatPlan.Make(BoatIntent.Apply,"pier",held14,site14,full14),held14.Count,full14.Visible) is {Count:3} lost14&&lost14.TrueForAll(s=>s.act==BoatAct.Create),"three are lost");
    // A big pier with many models has to be laid out while the player waits for nothing.
    var many14=new List<BoatSource>();for(int i=0;i<9;i++)many14.Add(Boat14("Boat "+i,7+i,2+i*.25f,1,-1));
    var fleet14=BoatCatalog.Build(many14);var big14=new Part{points=new List<Vector2>()};
    for(int i=0;i<60;i++){double turn=i*Math.PI/30;big14.points.Add(new Vector2((float)Math.Cos(turn)*90,(float)Math.Sin(turn)*50));}
    big14.boats.on=true;big14.boats.interval=0;big14.boats.types.AddRange(fleet14.Models);
    parts14=new List<Part>{big14};Fill14();var wide14=new MarinaPanel(site14,()=>fleet14);_=wide14.Layout;
    var clock14=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<5;i++){wide14.Touch();_=wide14.Layout;}
    Console.WriteLine($"PASS marina site: saved and read, contours and a walkway, ladder, lost boats, {wide14.Layout.Capacity} places laid out in {clock14.Elapsed.TotalMilliseconds/5:0.0} ms");
}
{
    // The height of a deck counts from the land or the water under its edges.
    var deck=new Plan{height=530,parts=new List<Part>{new Part{points=new List<Vector2>{new(0,0),new(20,0),new(20,10),new(0,10)}}}};
    if(!Clearance.Of(deck,q=>528-q.x*.05f,out float low,out float high)||Math.Abs(low-2)>.01f||Math.Abs(high-3)>.01f)throw new Exception("deck over a slope "+low+" "+high);
    deck.parts.Add(new Part{points=new List<Vector2>{new(30,0),new(40,0),new(40,10)},style=new Style{level=1.5f}});
    if(!Clearance.Of(deck,_=>529,out low,out high)||Math.Abs(low-1)>.01f||Math.Abs(high-2.5f)>.01f)throw new Exception("two decks "+low+" "+high);
    // A hump in the middle of a long edge counts too, and a deck inside a slope is at zero.
    if(!Clearance.Of(deck,q=>q.x>9&&q.x<13&&q.y<1?531:528,out low,out _)||low!=0)throw new Exception("hump under an edge "+low);
    if(Clearance.Of(new Plan{height=530},_=>528,out _,out _))throw new Exception("height without a contour");
    Console.WriteLine("PASS deck height over the land and the water");
}
{
    // Pontoons: the deck counts from the water, floats hang under it, and the ordinary stairs lead down to it.
    void Is(bool ok,string what){if(!ok)throw new Exception("Pontoon: "+what);}
    bool Near(float a,float b)=>Math.Abs(a-b)<.001f;
    Part Raft(params Vector2[] ringQ)=>new Part{points=new List<Vector2>(ringQ),floats=true,water=500,style=new Style{rim=0,openEntry=false,entries=new List<Opening>()}};
    var pier=new Part{points=new List<Vector2>{new(0,0),new(20,0),new(20,20),new(0,20)},style=new Style{rim=0,entries=new List<Opening>{new Opening{edge=1,t=.5f,width=3}}}};
    var raft=Raft(new(20,0),new(40,0),new(40,20),new(20,20));
    var plan=new Plan{height=502,parts=new List<Part>{pier,raft}};
    Is(Near(plan.Level(0),502)&&Near(plan.Level(1),500.35f),"height over the water");
    plan.height=504;raft.style.level=3;Is(Near(plan.Level(0),504)&&Near(plan.Level(1),500.35f),"the pier rises alone");plan.height=502;raft.style.level=0;
    raft.style.overWater=.6f;Is(Near(plan.Level(1),500.6f),"set by the player");raft.style.overWater=Afloat.Over;
    var twin=plan.Copy();twin.parts[1].water=490;
    Is(twin.parts[1].floats&&!twin.parts[0].floats&&raft.water==500,"a copy of its own");
    Is(new Pier(1,plan,pier.style).Over(new Vector2(30,10),out float over)&&Near(over,500.35f),"picked at its real height");
    Is(Near(Afloat.Fit(float.NaN),Afloat.Over)&&Near(Afloat.Fit(0),Afloat.Over)&&Near(Afloat.Fit(9),1)&&Near(Afloat.Fit(.01f),.15f)&&Near(Afloat.Fit(.42f),.4f),"limits");
    var old=new Style{overWater=0};old.Ensure();Is(Near(old.overWater,Afloat.Over),"an older save");
    // The water: small waves, a real change, none at all, and the first look.
    Is(Afloat.Settle(500,500.09f,Afloat.Calm)==500&&Afloat.Settle(500,500.2f,Afloat.Calm)==500.2f&&Afloat.Settle(500,499,Afloat.Tide)==499,"waves and tides");
    Is(Afloat.Settle(500,null,.1f)==500&&Afloat.Settle(500,float.NaN,.1f)==500&&Afloat.Settle(float.NaN,500,.1f)==500,"no water");
    // Where it may lie. A shoal in the middle is found although every edge is over deep water.
    Is(Afloat.Refuse(raft.points,_=>3)==null,"deep water");
    Is(Afloat.Refuse(raft.points,q=>q.x<22?0:3)==Afloat.Ashore,"a shore");
    Is(Afloat.Refuse(raft.points,q=>.2f)==Afloat.Shoal,"a shoal");
    Is(Afloat.Refuse(raft.points,q=>(q-new Vector2(30,10)).magnitude<3?0:3)==Afloat.Ashore,"an island inside");
    Is(Afloat.Refuse(raft.points,_=>null)==Afloat.Unknown&&Afloat.Refuse(raft.points,q=>q.x>100?0:3)==null,"not known, and land elsewhere");
    // Floats lie wholly under the deck and apart, on straight, bent and narrow pontoons wound either way.
    var bent=new List<Vector2>{new(0,0),new(20,0),new(34,14),new(34,40)};
    int floats=0,rubber=0,metal=0;double slowest=0;
    foreach(var shape in new[]{raft.points,WalkPath.Outline(bent,2.4f),WalkPath.Outline(bent,1.2f),WalkPath.Outline(bent,6),new List<Vector2>{new(0,0),new(30,0),new(30,10),new(10,10),new(10,30),new(0,30)}})
    foreach(bool back in new[]{false,true}){
        var ringQ=new List<Vector2>(shape);if(back)ringQ.Reverse();
        var style=new Style{rim=0,moorPosts=false};var clock=System.Diagnostics.Stopwatch.StartNew();
        var made=Afloat.Floats(ringQ,style,null);slowest=Math.Max(slowest,clock.Elapsed.TotalMilliseconds);
        Is(made.Count>5,"floats under every shape "+made.Count);floats+=made.Count;
        for(int i=0;i<made.Count;i++){
            Is(Join.Covers(ringQ,made[i].Area()),"a float beyond the deck");
            Is(Near(made[i].top,-style.thickness)&&made[i].top-made[i].depth<-style.overWater-.1f,"a float in the air");
            for(int k=0;k<i;k++)Is(!Join.InteriorsOverlap(made[i].Area(),made[k].Area()),"floats in each other");
        }
        Afloat.Edges(ringQ,style,null,null,box=>{rubber++;Is(!Picking.Contains(ringQ,(box.a+box.b)*.5f),"rubber inside");},
            box=>{metal++;foreach(var q in box.Area())Is(Picking.Contains(ringQ,q),"a cleat beyond the deck");});
    }
    Is(rubber>0&&metal>0,"rubber and cleats");
    var hole=new List<Vector2>{new(20,5),new(26,5),new(26,15),new(20,15)};
    Is(Afloat.Floats(raft.points,raft.style,new List<List<Vector2>>{hole}).TrueForAll(b=>!Join.InteriorsOverlap(b.Area(),hole)),"a float in a cut");
    // No rubber where the pier stands beside it, and no cleat in the way of an entrance.
    raft.style.entries.Add(new Opening{edge=1,t=.5f,width=12});raft.style.openEntry=true;raft.style.moorPosts=false;
    Afloat.Edges(raft.points,raft.style,new List<List<Vector2>>{pier.points},null,box=>Is(box.a.x>20.01f,"rubber against the pier"),box=>Is(box.a.x<39||Math.Abs(box.a.y-10)>5.5f,"a cleat in an entrance"));
    raft.style.entries.Clear();raft.style.openEntry=false;
    // The entrance of the pier leads down to the pontoon, and follows the water. At the height of the pier it is one floor.
    var downQ=Stairs.Of(plan)[0];
    Is(downQ.flight!=null&&downQ.partB==1&&Near(downQ.flight.high-downQ.flight.low,1.65f),"stairs to the pontoon");
    string before=Stairs.Text(Stairs.Of(plan));raft.water=499;
    var lowerQ=Stairs.Of(plan)[0];Is(Near(lowerQ.flight.high-lowerQ.flight.low,2.65f)&&Stairs.Text(Stairs.Of(plan))!=before,"stairs after the tide");
    Is(ZoneLayout.Create(plan,false,Stairs.Of(plan))!=null,"walkers");
    raft.water=501.65f;Is(plan.Flush(0,1),"level with the pier");raft.water=500;
    // Floats are paid for like piles, whether the hidden piles are on or off.
    var bare=raft.style.Copy();bare.posts=false;
    Is(ParkQuote.Calculate(raft.points,bare,true).price==ParkQuote.Calculate(raft.points,raft.style).price&&ParkQuote.Calculate(raft.points,bare).price<ParkQuote.Calculate(raft.points,raft.style).price,"price");
    // Its boats are picked once, and not before there are any.
    BoatSource Craft(string name,float length)=>new BoatSource{id="StaticObjectPrefab:"+name,name=name,floating=true,min=new Vector3(-1,-.5f,-length/2),max=new Vector3(1,2,length/2)};
    var fleet=BoatCatalog.Build(new[]{Craft("Boat 1",7),Craft("Boat 2",12),Craft("Ship",40)});var berths=new MarinaSettings{on=true};
    berths.Pick(BoatCatalog.Build(null));Is(!berths.started,"nothing to pick from yet");
    berths.Pick(fleet);berths.Pick(fleet);Is(berths.started&&berths.types.Count==2,"small and medium boats, once");
    var wideQ=new List<Vector2>();for(int i=0;i<40;i++){double turn=i*Math.PI/20;wideQ.Add(new Vector2((float)Math.Cos(turn)*100,(float)Math.Sin(turn)*60));}
    var watch=System.Diagnostics.Stopwatch.StartNew();int many=Afloat.Floats(wideQ,new Style{rim=0},null).Count;double big=watch.Elapsed.TotalMilliseconds;
    Console.WriteLine($"PASS pontoons: height, water, shore, {floats} floats, {rubber} fenders, {metal} pieces of cleats, stairs, price, boats, {many} floats under a big one in {big:0.0} ms");
}
{
    // What is not built waits for the tool: the new pier and every changed one apart, each comes back once.
    void Is(bool ok,string what){if(!ok)throw new Exception("kept drafts: "+what);}
    var drafts=new KeptDrafts();var first=new KeptDraft();var seven=new KeptDraft();var nine=new KeptDraft();
    Is(drafts.Take(KeptDrafts.New)==null,"empty");
    drafts.Put(KeptDrafts.New,first);drafts.Put(7,seven);drafts.Put(9,nine);
    Is(drafts.Last==9,"the last one");
    drafts.Drop(9);Is(drafts.Last==KeptDrafts.New&&!drafts.Has(9)&&drafts.Has(7),"a removed pier");
    Is(drafts.Take(7)==seven&&drafts.Take(7)==null,"once");
    Is(drafts.Take(KeptDrafts.New)==first,"the new pier waits through the others");
    drafts.Put(3,seven);drafts.Clear();Is(!drafts.Has(3)&&drafts.Last==KeptDrafts.New,"another city");
    Console.WriteLine("PASS kept drafts");
}
PontoonRest.Run();TurnBoardsCheck.Run();RightClickCheck.Run();WholeSideCheck.Run();PassageWidthCheck.Run();SideRailCheck.Run();

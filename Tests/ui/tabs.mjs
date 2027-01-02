// The tabs of the first and the second column and the preview of the rails.
import assert from "node:assert/strict";
import {game,slots,panelState,start,buttons,content,openMisc,openTab,openTabs,tabsOf} from "./rig.mjs";

game.state={ready:true,active:true,count:0,style:{rail:true,seating:1,railFence:"custom",railParts:true,railBaluster:true,railStep:.25,railPostStep:2.2}};
openMisc();
{
 const parts=()=>slots.Game().children[1].children[2].children.filter(Boolean),first=()=>JSON.stringify(parts()[0]);
 const third=()=>JSON.stringify(parts().at(-1));
 assert.ok(!first().includes("Preview")&&third().indexOf("pb-railmap")>third().indexOf("Preview")&&third().indexOf("Итог")>third().indexOf("pb-railmap"),"the detailed preview stands over the totals");
 assert.ok(!JSON.stringify(parts().slice(0,-1)).includes("pb-railmap"),"the detailed preview stands in the third column alone");
 {const find=n=>!n||typeof n!=="object"?null:String(n.props?.className||"").includes("pb-railmap")?n:(n.children||[]).map(find).find(Boolean);
  assert.ok(JSON.stringify(find(parts().at(-1))).includes("Перила"),"the preview picture says it shows the rails");}
 const names=i=>tabsOf(parts()[i]).map(b=>b.props.title),open=i=>openTabs(parts()[i]);
 const press=(i,title)=>tabsOf(parts()[i]).find(b=>b.props.title===title).props.onClick();
 const view=title=>buttons(slots.Game()).find(b=>b.props.title===title).props.onClick();
 assert.deepEqual([names(0),open(0)],[["Пресеты"],["Пресеты"]],"without contours the presets are the only tab");
 game.state.contours=[{name:"1",kind:"piles",on:true},{name:"2",kind:"pontoon",on:false}];
 game.state.doors=[{kind:"stairs",note:null,rise:1.2,width:4,way:0,on:false}];
 const main="Понтоны и контуры";
 for(const compactView of [false,true]){
  if(compactView)view("Компактно");
  const extra=compactView?["Preview"]:[];
  assert.deepEqual([names(0),open(0)],[[main,"Входы","Пресеты",...extra],[main]],"the contours are open at first, in each view");
  for(const title of ["Входы","Пресеты",...extra,main]){
   press(0,title);assert.deepEqual(open(0),[title],"only one tab is open");
   press(0,title);assert.deepEqual(open(0),[title],"a second click does not close it");
   for(const b of tabsOf(parts()[0]))assert.equal(content(b).trim(),b.props.title===title?title:"","only the open tab shows its name");
  }
 }
 view("Подробно");
 // The entrances leave together with the contour, and the tab comes back with them.
 press(0,"Входы");const doors=game.state.doors;delete game.state.doors;assert.deepEqual(open(0),[main]);
 game.state.doors=doors;assert.deepEqual(open(0),["Входы"]);press(0,"Пресеты");
 // A pontoon and a contour on piles have sections of their own.
 const style=game.state.style;game.state.style={...style,moorStep:5};game.state.pontoons=true;
 press(1,"Опоры и подкосы");assert.deepEqual(names(1),["Настил и контур","Длина досок","Опоры и подкосы","Перила и скамейки"]);
 game.state.contours.forEach(item=>{item.on=item.kind==="pontoon"});
 assert.deepEqual([names(1),open(1)],[["Настил и контур","Длина досок","Швартовка и мебель"],["Настил и контур"]],"a pontoon has no piles, so the first tab is open");
 game.state.contours.forEach(item=>{item.on=item.kind==="piles"});
 assert.deepEqual(open(1),["Опоры и подкосы"],"the tab comes back with the contour on piles");
 game.state.style=style;delete game.state.pontoons;delete game.state.contours;delete game.state.doors;
}
{
 const samplesColumn=()=>slots.Game().children[1].children[2].children.filter(Boolean)[0];
 const swap=title=>buttons(slots.Game()).find(b=>b.props.title===title).props.onClick();
 const templates=()=>tabsOf(samplesColumn()).find(b=>b.props.title==="Пресеты");
 const compactOpen=()=>openTabs(samplesColumn()),isOpen=()=>compactOpen()[0]==="Пресеты";
 assert.ok(isOpen()&&JSON.stringify(samplesColumn()).includes("pb-presetstrip"));
 swap("Компактно");templates().props.onClick();
 assert.ok(isOpen()&&JSON.stringify(samplesColumn()).includes("pb-presetstrip"));
 const oak=buttons(samplesColumn()).find(b=>b.props.title==="Дуб");
 assert.ok(JSON.stringify(oak).includes("pb-presetname"),"the name is on the card in the compact view too");
 {
  const old=game.state.styles,face=name=>JSON.stringify(buttons(samplesColumn()).find(b=>b.props.title===name));
  const many=text=>text.split('"pb-presettone"').length-1;
  assert.ok(face("Дуб").includes("/presetBlueprint.svg")&&!face("Новый пресет").includes("/presetBlueprint.svg"),"a preset is drawn on a blueprint, the plus is not");
  assert.ok(face("Дуб").includes("/wood.svg")&&many(face("Дуб"))===1,"a ready preset has the wood picture and one color");
  game.state.styles=[{name:"A",color:1,color2:2,color3:3,twoBoards:true,threeBoards:true,style:{loungers:1,seating:1}},{name:"B",color:1,style:{seating:1,rail:true}},{name:"C",color:1,style:{rail:true}},{name:"D",color:1,style:{posts:true}},{name:"E",color:1}];
  assert.equal(many(face("A")),3,"every board has its part of the strip");
  assert.deepEqual(["A","B","C","D","E"].map(name=>/\/(\w+)\.svg/.exec(face(name).replace("/presetBlueprint.svg",""))[1]),["lounger1","bench","rail","pile","pile"],"the picture tells what the preset sets");
  game.state.styles=old;
 }
 oak.props.onClick();assert.equal(game.events.at(-1),"wood:1");
 // A click on a part of the custom rails unfolds the preview by itself.
 templates().props.onClick();
 for(const part of ["Средняя перекладина","Балясины","V-образные","X-образные"]){
  templates().props.onClick();assert.deepEqual(compactOpen(),["Пресеты"]);
  swap(part);assert.deepEqual(compactOpen(),["Preview"],part+" unfolds the preview");
  swap(part);assert.deepEqual(compactOpen(),["Preview"],"a second click keeps it open");
 }
 assert.equal(game.events.at(-1),"railCross");
 // So does the switch of the rails, when it turns the custom ones on.
 const railSwitch=()=>buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-switchrow")&&JSON.stringify(b).includes("\"Перила\""));
 const fence=game.state.style.railFence;
 for(const [rail,type,shown] of [[false,"custom",["Preview"]],[true,"custom",["Пресеты"]],[false,"FenceCityParkHigh01",["Пресеты"]]]){
  Object.assign(game.state.style,{rail:true,railFence:"custom"});if(!isOpen())templates().props.onClick();
  Object.assign(game.state.style,{rail,railFence:type});railSwitch().props.onClick();assert.equal(game.events.at(-1),"rail");
  Object.assign(game.state.style,{rail:true,railFence:"custom"});
  assert.deepEqual(compactOpen(),shown,"the rail switch from "+rail+" with "+type);
 }
 // The list of prefab rails stays open when the view changes: its outline shows which button it belongs to.
 swap("Подробно");openMisc();
 const listed=()=>JSON.stringify(slots.Game()).includes("pb-railwin");
 swap("Перила из префабов");assert.ok(listed(),"the prefab list is open");
 swap("Компактно");assert.ok(listed(),"the compact view keeps the prefab list");
 const tabbed=()=>["pb-railtabedge","pb-railframe"].map(part=>JSON.stringify(slots.Game()).includes(part));
 assert.deepEqual(tabbed(),[true,true],"the open list and its button share one outline");
 const sent=game.events.length;
 swap("Перила из префабов");assert.deepEqual(tabbed(),[false,false],"a closed list leaves the button plain");assert.ok(!listed(),"a second click on the same button closes the list");
 assert.equal(game.events.length,sent,"and leaves the chosen rails alone");
 swap("Перила из префабов");swap("Закрыть");assert.ok(!listed());
 // Another tab closes the list, and it stays closed on the way back.
 swap("Подробно");openMisc();swap("Перила из префабов");assert.ok(listed());
 openTab("Длина досок");assert.ok(!listed(),"another tab closes the prefab list");openMisc();assert.ok(!listed(),"and it does not come back by itself");
 swap("Компактно");
 game.state.style.railFence=fence;
 swap("Подробно");
 assert.ok(isOpen(),"the detailed view keeps its own tab");
}
// A contour or an entrance picked on the pier opens its tab, whichever was open. Effects run here, only those of the picks.
{
 start();
 const {useEffect,useRef}=window.React,seen=new Map();
 window.React.useRef=value=>panelState(()=>({current:value}))[0];
 window.React.useEffect=(fn,deps)=>{
  const key=["contourPick","pickedDoors"].find(name=>String(fn).includes(name));
  if(!key||JSON.stringify(seen.get(key))===JSON.stringify(deps))return;
  seen.set(key,deps);fn();
 };
 const first=()=>openTabs(slots.Game().children[1].children[2].children.filter(Boolean)[0])[0],settle=()=>{slots.Game();return first()};
 const door={kind:"stairs",note:null,rise:1.2,width:4,way:0,on:false},main="Понтоны и контуры";
 game.state={ready:true,active:true,count:0,style:{},contourPick:7,contours:[{name:"1",kind:"piles",on:true},{name:"2",kind:"piles",on:false}],doors:[door]};
 settle();openTab("Пресеты");assert.equal(settle(),"Пресеты","the first count opens nothing");
 game.state.contourPick=8;assert.equal(settle(),main,"a pick on the pier shows the contours");
 openTab("Пресеты");assert.equal(settle(),"Пресеты","the player may leave them");
 game.state.contourPick=9;assert.equal(settle(),main,"the contour chosen already is shown too");
 game.state.doors=[{...door,on:true}];assert.equal(settle(),"Входы","an entrance shows the entrances");
 game.state.doors=[door];assert.equal(settle(),"Входы","closing it in the panel keeps its tab");
 game.state.contourPick=10;assert.equal(settle(),main,"from an entrance back to the contour");
 Object.assign(window.React,{useEffect,useRef});
}
console.log("PASS tabs of the columns, presets, preview of the rails");

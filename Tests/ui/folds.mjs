// The accordions of the first column and the preview of the rails.
import assert from "node:assert/strict";
import {game,slots,buttons,openMisc,find} from "./rig.mjs";

game.state={ready:true,active:true,count:0,style:{rail:true,seating:1,railFence:"custom",railParts:true,railBaluster:true,railStep:.25,railPostStep:2.2}};
openMisc();
{
 const parts=()=>slots.Game().children[1].children[2].children.filter(Boolean),first=()=>JSON.stringify(parts()[0]);
 const third=()=>JSON.stringify(parts().at(-1));
 assert.ok(!first().includes("Preview")&&third().indexOf("pb-railmap")>third().indexOf("Preview")&&third().indexOf("Итог")>third().indexOf("pb-railmap"),"the detailed preview stands over the totals");
 assert.ok(!JSON.stringify(parts().slice(0,-1)).includes("pb-railmap"),"the detailed preview stands in the third column alone");
 {const find=n=>!n||typeof n!=="object"?null:String(n.props?.className||"").includes("pb-railmap")?n:(n.children||[]).map(find).find(Boolean);
  assert.ok(JSON.stringify(find(parts().at(-1))).includes("Перила"),"the preview picture says it shows the rails");}
 const press=title=>buttons(parts()[0]).find(b=>b.props.title===title).props.onClick();
 const open=()=>buttons(parts()[0]).filter(b=>String(b.props.className).includes("pb-foldopen")).map(b=>b.props.title);
 const all=open();
 assert.deepEqual(all.slice(-1),["Пресеты"],"the first column starts open");
 all.forEach(press);assert.deepEqual(open(),[],"every section of the first column can be closed");
 assert.ok(!first().includes("pb-stylewrap")&&third().includes("pb-railmap"),"closed sections leave the preview in sight");
 press("Пресеты");assert.deepEqual(open(),["Пресеты"],"a section opens on its own");
 all.filter(title=>title!=="Пресеты").forEach(press);assert.deepEqual(open(),all,"and all of them can be open together");
 // Of the entrances and the templates only one is open at a time, in both views.
 const before=game.state.doors;game.state.doors=[{kind:"stairs",note:null,rise:1.2,width:4,way:0,on:false}];
 const pair=()=>open().filter(title=>["Входы","Пресеты"].includes(title));
 const view=title=>buttons(slots.Game()).find(b=>b.props.title===title).props.onClick();
 press("Входы");assert.deepEqual(pair(),["Входы"],"opening the entrances folds the templates");
 press("Входы");assert.deepEqual(pair(),[],"closing the entrances opens nothing");
 for(const compactView of [false,true]){
  if(compactView)view("Компактно");
  press("Пресеты");assert.deepEqual(pair(),["Пресеты"],"opening the templates folds the entrances");
  press("Входы");assert.deepEqual(pair(),["Входы"],"opening the entrances folds the templates");
 }
 view("Подробно");press("Пресеты");
 {
  // The entrances are a part of the contours: folded and shown together with them.
  const old=game.state.contours;game.state.contours=[{name:"1",kind:"piles",on:true}];
  const heads=()=>buttons(parts()[0]).filter(b=>String(b.props.className).includes("pb-fold")).map(b=>b.props.title);
  const main="Понтоны и контуры";
  for(const compactView of [false,true]){
   if(compactView)view("Компактно");
   if(!open().includes(main))press(main);if(!open().includes("Входы"))press("Входы");
   press(main);assert.ok(!heads().includes("Входы")&&!open().length,"folding the contours hides the entrances and opens nothing");
   press("Пресеты");assert.deepEqual(open(),["Пресеты"],"the templates open on their own");press("Пресеты");
   press(main);assert.ok(heads().includes("Входы")&&open().includes(main),"and they come back with the contours");
   press("Входы");assert.deepEqual(open(),[main,"Входы"]);press(main);press(main);assert.deepEqual(open(),[main,"Входы"],"as they were");
  }
  view("Подробно");press("Пресеты");
  if(old===undefined)delete game.state.contours;else game.state.contours=old;
 }
 if(before===undefined)delete game.state.doors;else game.state.doors=before;
}
{
 // The compact view starts with its templates closed, and its cards are pictures of half the size.
 const samplesColumn=()=>slots.Game().children[1].children[2].children.filter(Boolean)[0];
 const swap=title=>buttons(slots.Game()).find(b=>b.props.title===title).props.onClick();
 const templates=()=>buttons(samplesColumn()).find(b=>b.props.title==="Пресеты");
 const isOpen=()=>String(templates().props.className).includes("pb-foldopen");
 assert.ok(isOpen()&&JSON.stringify(samplesColumn()).includes("pb-presetstrip"));
 swap("Компактно");
 assert.ok(!isOpen()&&!JSON.stringify(samplesColumn()).includes("pb-stylewrap"),"the compact templates start closed");
 templates().props.onClick();
 assert.ok(isOpen()&&JSON.stringify(samplesColumn()).includes("pb-presetstrip"),"and open on a click");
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
 // The preview and the other sections are never open together, whichever is opened.
 const compactOpen=()=>buttons(samplesColumn()).filter(b=>String(b.props.className).includes("pb-foldopen")).map(b=>b.props.title);
 const preview=()=>buttons(samplesColumn()).find(b=>b.props.title==="Preview");
 assert.ok(!compactOpen().includes("Preview")&&!JSON.stringify(samplesColumn()).includes("pb-railmap"),"the compact preview starts closed");
 preview().props.onClick();
 assert.deepEqual(compactOpen(),["Preview"],"opening the compact preview folds the rest");
 assert.ok(JSON.stringify(samplesColumn()).includes("pb-railmap"));
 templates().props.onClick();assert.deepEqual(compactOpen(),["Пресеты"],"opening another section folds the preview");
 preview().props.onClick();preview().props.onClick();assert.deepEqual(compactOpen(),[],"closing the preview opens nothing");templates().props.onClick();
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
 game.state.style.railFence=fence;
 if(isOpen())templates().props.onClick();
 swap("Подробно");
 assert.ok(isOpen(),"the detailed view keeps its own fold");
}
console.log("PASS first column: sections, presets, preview of the rails");

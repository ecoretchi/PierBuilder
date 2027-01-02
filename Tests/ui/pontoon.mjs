// Pontoons: height over the water, mooring posts, loungers.
import assert from "node:assert/strict";
import {existsSync,readFileSync} from "node:fs";
import {game,slots,buttons,openTab,find} from "./rig.mjs";
import {samples,pier,flat,seek,show,press} from "./marinakit.mjs";

// The marina is of the chosen contour, on piles or afloat.
const before=pier.contours;
pier.contours=[{name:"1",kind:"piles",on:true},{name:"2",kind:"pontoon",on:false}];
const ashore=show(samples["marina"],true);
assert.ok(flat(ashore).includes("Марина")&&!flat(ashore).includes("Места у пирса")&&buttons(ashore).some(b=>b.props.title==="Поднять контур"));
assert.deepEqual(press(ashore,"Понтон 2"),["contour:1"]);
assert.deepEqual(press(ashore,"Новый контур на сваях"),["addContour:piles"]);
assert.deepEqual(press(ashore,"Новый понтон"),["addContour:pontoon"],"each kind has a plus of its own");
const pluses=tree=>buttons(tree).filter(b=>String(b.props.className).includes("pb-contouradd"));
assert.deepEqual(pluses(ashore).map(b=>["/pile.svg","/pontoon.svg"].map(file=>JSON.stringify(b).includes(file))),[[true,false],[false,true]],"the pictures tell the pluses apart");
for(const name of ["pile","pontoon"])assert.ok(existsSync(new URL("../../images/pierbuilder/"+name+".svg",import.meta.url)),"the plus has its picture: "+name);
pier.adding=true;pier.addingKind="pontoon";
assert.deepEqual(pluses(show(samples["marina"],true)).map(b=>b.props.className.includes("pb-contouradding")),[false,true],"only the plus of the kind being drawn is lit");
delete pier.adding;delete pier.addingKind;
pier.contours=[{name:"1",kind:"piles",on:false},{name:"2",kind:"pontoon",on:true}];
const afloat=show(samples["marina"],true);
assert.ok(flat(afloat).includes("Марина")&&!flat(afloat).includes("Места у пирса")&&flat(afloat).includes("вода")&&!buttons(afloat).some(b=>b.props.title==="Поднять контур"));
assert.equal(seek(afloat,n=>String(n.props?.src||"").endsWith("/contourPontoon.svg")).length,1,"a pontoon has its own picture");
assert.ok(!flat(afloat).includes("На сваях")&&!flat(ashore).includes("contourKind"),"no buttons change the kind of a ready contour");
const deckOf=()=>{show(samples["marina"],false);openTab("Настил и контур");return slots.Game();};
// Nothing under a pontoon to set, and its height counts from the water once the game sends it.
for(const compact of [false,true]){
 const words=flat(show(samples["marina"],compact));
 assert.ok(!words.includes("Подкосы")&&!words.includes("Опоры и подкосы")&&!words.includes("Шаг свай"),"no piles under a pontoon");
}
pier.style.overWater=.35;
const height=deckOf();
assert.ok(flat(height).includes("Над водой")&&!flat(height).includes("по уровню воды"));
assert.deepEqual(press(show(samples["marina"],true),"Поднять понтон"),["overWater:0.4"]);
assert.deepEqual(press(show(samples["marina"],true),"Опустить понтон"),["overWater:0.3"]);
pier.style.overWater=1;assert.deepEqual(press(show(samples["marina"],true),"Поднять понтон"),[],"the highest");
pier.style.overWater=.35;
pier.contours[1].note="Понтон лежит на суше";
const stranded=show(samples["marina"],false);
assert.ok(flat(stranded).includes("Понтон лежит на суше")&&buttons(stranded).find(b=>b.props.title==="Понтон 2").props.className.includes("pb-contourbad"),"why it cannot stand there");
pier.contours[0].on=true;pier.contours[1].on=false;
assert.ok(!flat(show(samples["marina"],false)).includes("Понтон лежит на суше")&&!flat(deckOf()).includes("Над водой"),"a contour on piles keeps its own settings");
pier.adding=true;pier.addingKind="pontoon";
assert.ok(flat(deckOf()).includes("Над водой"),"the settings are of the pontoon being drawn");
delete pier.adding;delete pier.addingKind;delete pier.style.overWater;
// Mooring posts take the place of the rails, and only at a pontoon.
{
 const old=pier.style,look=compact=>{const tree=show(samples["marina"],compact);if(compact)return tree;openTab("Швартовка и мебель");return slots.Game();};
 pier.style={...old,railFence:"custom",railParts:true,railBar:true};
 for(const c of pier.contours){c.on=c.kind==="pontoon";delete c.note;}
 assert.ok(buttons(show(samples["marina"],true)).some(b=>flat(b).trim()==="Перила"),"rails until the game sends the posts");
 Object.assign(pier.style,{moorPosts:true,moorStep:5,moorHeight:.6});
 for(const compact of [false,true]){
  const tree=look(compact),row=buttons(tree).find(b=>flat(b).includes("Швартовые стойки"));
  assert.ok(row&&!buttons(tree).some(b=>flat(b).trim()==="Перила"&&b.props.className.includes("pb-switchrow"))&&!flat(tree).includes("Preview"),"posts and no rails");
  const n=game.events.length;row.props.onClick();assert.deepEqual(game.events.slice(n),["moorPosts"]);
 }
 assert.ok(flat(look(false)).includes("Высота стоек"));
 for(const compact of [false,true]){const row=buttons(look(compact)).find(b=>flat(b).includes("Направляющие сваи")),n=game.events.length;row.props.onClick();assert.deepEqual(game.events.slice(n),["guidePiles"]);}
 // The piles have a height, the posts a step, unless the boats set it.
 const boats=samples["marina"].on;
 for(const compact of [false,true]){
  const has=title=>{const tree=look(compact);return flat(tree).includes(title)||buttons(tree).some(b=>String(b.props.title||"").startsWith(title));};
  assert.ok(!has("Высота свай"),"no pile height until the game sends it");
  pier.style.pileHeight=2;assert.ok(has("Высота свай"));
  pier.style.guidePiles=false;assert.ok(!has("Высота свай"),"no height without the piles");pier.style.guidePiles=true;
  samples["marina"].on=true;assert.ok(!has("Шаг стоек")&&has("Высота стоек"),"the boats set the step");
  assert.equal(flat(look(false)).includes("Стойки стоят между судами"),true);
  samples["marina"].on=false;assert.ok(has("Шаг стоек")&&!flat(look(false)).includes("Стойки стоят между судами"));
  samples["marina"].on=boats;delete pier.style.pileHeight;
 }
 pier.style.pileHeight=2;assert.deepEqual(press(look(true),"Высота свай"),["pileHeight:2.5"]);delete pier.style.pileHeight;
 // Colours of the posts, the piles and the gangway: a key in the row, and while it is open only the palette stands there.
 {
  const has=(tree,title)=>buttons(tree).some(b=>b.props.title===title);
  for(const compact of [false,true])assert.ok(!has(look(compact),"Перила трапа: цвет"),"no colours until the game sends them");
  Object.assign(pier.style,{moorColor:-1,pileColor:-1,gangColor:10});
  for(const compact of [false,true])for(const [key,title] of [["moorColor","Швартовые стойки"],["pileColor","Направляющие сваи"],["gangColor","Перила трапа"]]){
   assert.deepEqual(press(look(compact),title+": цвет"),[]);
   const tree=slots.Game();
   assert.ok(!has(tree,title+": цвет")&&!flat(tree).includes(title),"everything else of the row is away: "+title);
   assert.ok(flat(tree).includes(title==="Перила трапа"?"Швартовые стойки":"Перила трапа"),"the other rows stay");
   const row=find(tree,n=>n.props?.className==="pb-coatpick");
   assert.deepEqual(press(row,"Кедр"),[key+":6"]);assert.deepEqual(press(row,"Белый"),[key+":8"]);assert.deepEqual(press(row,"Обычный цвет"),[key+":-1"]);
   assert.deepEqual(press(row,"Готово"),[]);
   assert.ok(has(slots.Game(),title+": цвет")&&flat(slots.Game()).includes(title),"and back again");
  }
  const code=readFileSync(new URL("../../src/Style.cs",import.meta.url),"utf8"),own=readFileSync(new URL("../../UI/panel/coats.mjs",import.meta.url),"utf8");
  const listed=text=>[...text.matchAll(/0x([0-9A-F]{6})/g)].map(m=>m[1]);
  assert.deepEqual(listed(own.match(/paints=.*/)[0]),listed(code.match(/int\[\] Paints=.*/)[0]),"the same paints in the game");
  for(const key of ["moorColor","pileColor","gangColor"])delete pier.style[key];
 }
 // Whether the boards of a walkway turn with it: only at a walkway, and once the game sends it.
 {
  const deck=compact=>{const tree=show(samples["marina"],compact);if(compact)return tree;openTab("Настил и контур");return slots.Game();},title="Доски по поворотам";
  const key=compact=>buttons(deck(compact)).find(b=>b.props.title===title);
  const was=pier.walkway;pier.walkway=true;for(const compact of [false,true])assert.ok(!key(compact),"no setting until the game sends it");
  for(const on of [true,false])for(const compact of [false,true]){
   pier.turnBoards=on;const b=key(compact),n=game.events.length;assert.ok(b,"the setting of a walkway");assert.equal(b.props.className.includes("pb5-active"),on);
   b.props.onClick();assert.deepEqual(game.events.slice(n),["turnBoards"]);
   const all=JSON.stringify(deck(compact));assert.ok(all.indexOf(title)<all.indexOf("Развернуть доски на 90°")&&all.indexOf(title)<all.indexOf("Ширина доски"),"in the heading, before the turn of the boards");
  }
  pier.walkway=false;for(const compact of [false,true])assert.ok(!key(compact),"a contour has no turns");
  pier.walkway=was;delete pier.turnBoards;
 }
 // A pontoon has no overhang to set.
 const overhang=compact=>{const tree=show(samples["marina"],compact);if(!compact)openTab("Настил и контур");return buttons(compact?tree:slots.Game()).some(b=>String(b.props.title||"").startsWith("Вынос борта"))||flat(compact?tree:slots.Game()).includes("Вынос борта");};
 assert.ok(!overhang(true)&&!overhang(false),"no overhang at a pontoon");
 for(const c of pier.contours)c.on=c.kind==="piles";
 assert.ok(overhang(true),"a pier on piles keeps it");
 for(const c of pier.contours)c.on=c.kind==="pontoon";
 // Loungers instead of the benches, again only once the game knows them.
 assert.ok(buttons(look(false)).some(b=>b.props.title==="Табуреты"),"benches until the game sends the loungers");
 Object.assign(pier.style,{loungers:1,loungerLayout:2,loungerStep:2.5,loungerRows:12,loungerTurn:30,loungerNoise:3,parasols:true,parasolKinds:2});
 for(const compact of [false,true]){
  const tree=look(compact),named=t=>buttons(tree).find(b=>String(b.props.title).startsWith(t)),on=t=>named(t).props.className.includes("pb5-active");
  assert.ok(!named("Табуреты")&&!buttons(tree).some(b=>String(b.props.title).includes("GardenBench")),"no benches on a pontoon");
  assert.ok(on("С подлокотниками")&&!on("Складной")&&on("Шахматный порядок")&&!on("Линия")&&!named("Два ряда"));
  assert.deepEqual(press(tree,"С подушкой"),["loungers:4"]);
  assert.ok(on("Зонт 02")&&!on("Зонт 01")&&!on("Зонт 03"),"the kinds of umbrellas");assert.deepEqual([press(tree,"Зонт 01"),press(tree,"Зонт 03")],[["parasols:1"],["parasols:4"]]);
  // The window of the arrangement opens together with its tab in the third column, and by its key. In the compact view by the key alone.
  const win=()=>JSON.stringify(slots.Game()).includes("pb-loungewin");
  assert.equal(win(),!compact);if(compact)press(slots.Game(),"Настройки расстановки");assert.ok(win(),"the window");
  const edged=()=>JSON.stringify(slots.Game()).includes("pb-railtabedge");
  if(!compact){
   assert.ok(edged(),"one outline around the key and the window");press(slots.Game(),"Настройки расстановки");assert.ok(!win()&&!edged(),"the key closes it too");
   assert.deepEqual(press(slots.Game(),"Шахматный порядок"),[]);assert.ok(!win(),"an arrangement is only chosen");
   press(slots.Game(),"Настройки расстановки");assert.ok(win());
   openTab("Длина досок");assert.ok(!win()&&flat(slots.Game()).includes("Итог"),"another tab closes it");openTab("Швартовка и мебель");assert.ok(win(),"and its own opens it");
  }
  const text=flat(slots.Game());for(const word of ["Расстановка шезлонгов","Ряды","Плотность","Угол","Шум поворота","Шум смещения","Показано 4 из 12 рядов"])assert.ok(text.includes(word),word);
  assert.ok(!text.includes("Итог")||compact,"the totals give way");
  assert.ok(text.includes("Между рядами")&&JSON.stringify(slots.Game()).includes('"low":"авто"'),"the way between the rows");
  assert.deepEqual([press(slots.Game(),"От края"),press(slots.Game(),"От центра")],[["loungerEdge:1"],["loungerEdge:0"]]);
  const start=()=>JSON.stringify(slots.Game()).includes("pb-loungestart pb-muted");assert.ok(start(),"nothing to choose from edge to edge");
  const reopen=()=>{look(compact);if(compact)press(slots.Game(),"Настройки расстановки");assert.ok(win(),"open again");};
  pier.style.loungerGap=2;reopen();assert.ok(!start(),"the start of the rows");delete pier.style.loungerGap;reopen();assert.ok(start());
  assert.deepEqual([press(slots.Game(),"Повернуть на 1° по"),press(slots.Game(),"Повернуть на 1° против")],[["loungerTurn:31"],["loungerTurn:29"]]);
  assert.deepEqual(press(slots.Game(),"Сбросить расстановку"),["loungerReset"]);
  assert.deepEqual(press(slots.Game(),"Линия"),["loungerLayout:0"]);assert.ok(win(),"another arrangement keeps it");
  const cross=slots.Game();buttons(cross).filter(b=>b.props.title==="Закрыть").at(-1).props.onClick();assert.ok(!win(),"closed");
 }
 for(const c of pier.contours)c.on=c.kind==="piles";
 assert.ok(buttons(show(samples["marina"],true)).some(b=>b.props.title==="Табуреты"),"a contour on piles keeps its benches");
 assert.ok(!flat(show(samples["marina"],true)).includes("Швартовые стойки"),"a contour on piles keeps its rails");
 // The furniture of a pier: a section beside the benches, once the game can put it there.
 const named=(tree,title)=>buttons(tree).find(b=>String(b.props.title||"").startsWith(title));
 assert.ok(!named(show(samples["marina"],true),"Складной")&&!named(show(samples["marina"],false),"Мебель"),"no furniture until the game takes it");
 pier.pierFurniture=true;
 {const tree=show(samples["marina"],true);assert.ok(named(tree,"Табуреты")&&named(tree,"Складной")&&named(tree,"Зонт 01"),"benches and loungers together");}
 // The random choice of benches: a key in the compact view, a switch in the detailed one.
 {
  const tree=show(samples["marina"],true),seats=find(tree,n=>n.props?.className==="pb-seats"&&buttons(n).some(b=>b.props.title==="Табуреты"));
  assert.deepEqual(buttons(seats).slice(0,2).map(b=>b.props.title.slice(0,8)),["Случайны","Скамейки"],"it stands beside the other side");
  pier.style.seating=1;assert.deepEqual(press(show(samples["marina"],true),"Случайный спавн"),["randomSeats"]);
  assert.ok(!flat(show(samples["marina"],true)).includes("Случайный спавн"));
 }
 show(samples["marina"],false);openTab("Мебель");
 {const tree=slots.Game();assert.ok(named(tree,"Складной")&&!named(tree,"Табуреты"));assert.deepEqual(press(tree,"Складной"),["loungers:2"]);}
 // The furniture opens with its window, and the windows of other tabs close with theirs.
 pier.style.loungers=1;assert.ok(JSON.stringify(slots.Game()).includes("pb-loungewin"),"the window is there as soon as there are loungers");
 game.state.textureEdit=2;{const n=game.events.length;openTab("Настил и контур");assert.ok(game.events.slice(n).includes("closeTexture"),"another tab closes the texture window");}delete game.state.textureEdit;
 openTab("Перила и скамейки");assert.ok(named(slots.Game(),"Табуреты")&&!named(slots.Game(),"Складной"),"the benches stay with the rails");
 for(const c of pier.contours)c.on=c.kind==="pontoon";
 assert.ok(!named(show(samples["marina"],false),"Мебель"),"a pontoon has one section for both");
 delete pier.pierFurniture;
 pier.style=old;
}
// The very first contour.
pier.contours=[];assert.equal(pluses(show(samples["marina"],true)).length,0);
pier.pontoons=true;
assert.deepEqual(pluses(show(samples["marina"],true)).map(b=>b.props.className.includes("pb-contouradding")),[true,false],"piles unless told otherwise");
pier.addingKind="pontoon";
assert.deepEqual(pluses(show(samples["marina"],true)).map(b=>b.props.className.includes("pb-contouradding")),[false,true]);
delete pier.addingKind;delete pier.pontoons;
pier.contours=before;
const sheet=readFileSync(new URL("../../UI/PierBuilder.css",import.meta.url),"utf8");
assert.ok(sheet.includes(".pb-more { width:369rem; }")&&sheet.indexOf(".pb-more { width")>sheet.lastIndexOf(".pb-deck { width"),"the panel is as wide in the compact view");
// Its headings stand as close as the ones of the second column: no spacer before the marina.
assert.equal(seek(seek(ashore,n=>String(n.props?.className||"").includes("pb-more"))[0],n=>n.props?.className==="pb-gap").length,0,"no spacer in the third column");
assert.ok(sheet.includes(".pb-supports { margin:5rem 0 2rem; }"),"the third column spaces its headings like the second");
console.log("PASS pontoons: kinds of contours, height over the water, mooring posts, loungers");

import assert from "node:assert/strict";
let state={},page=0,events=[];
globalThis.window={React:{Component:class {},
 createElement:(tag,props,...children)=>({tag,props,children}),
 useState:()=>[page,n=>page=n],
 useRef:value=>({current:value}),
 useEffect:()=>{}
},"cs2/api":{bindValue:()=>1,useValue:()=>JSON.stringify(state),trigger:(group,key,val)=>events.push(val)},"cs2/ui":{FloatingButton:"floating"}};
const mod=await import("../UI/PierBuilder.mjs");
const slots={};
mod.default({append:(name,component)=>slots[name]=()=>component().children[0].tag()});
assert.equal(slots.GameTopLeft(),null);assert.equal(slots.Game(),null);
state={ready:true,active:true,count:0,style:{posts:true,tone:0,width:.3,rim:.3,gap:.01,thickness:.2,diameter:.3,spacing:5,color:1,rail:true,railHeight:1,openEntry:true,entryWidth:4,seating:1,seatSpacing:4}};
const buttons=n=>!n?.children?[]:[...(n.tag==="button"?[n]:[]),...n.children.flatMap(buttons)];
function click(label){const b=buttons(slots.Game()).find(x=>x.children.includes(label)||x.children.some(c=>c?.children?.includes(label)));assert.ok(b,label);b.props.onClick()}
slots.GameTopLeft().children[0].props.onSelect();
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Деревянная скамейка · GardenBench03"));
assert.equal(slots.Game().children[1].children[2].children.length,3);
click("Точки");state.drawing=false;click("Точки");buttons(slots.Game()).find(b=>b.props.title==="Табуреты").props.onClick();
Object.assign(state,{selected:2,area:40,height:4});click("Редактировать");
Object.assign(state,{selected:0,editing:true});click("Точки");state.editNodes=true;click("Точки");click("Применить");
assert.deepEqual(events,["toggle","nodes","nodes","seating:2","edit","nodes","nodes","finish"]);
console.log("PASS launcher, loading gate, single panel, walking area, seat, edit, apply");

for(const broken of [undefined,null,{}, {width:null, gap:"?",color:null}]){
 state={ready:true,active:true,style:broken};
 assert.ok(slots.Game());
 state.selected=1;assert.ok(slots.Game());
}
window["cs2/api"].useValue=()=>"{";
assert.equal(slots.Game(),null);
console.log("PASS missing style, null style, partial data and malformed JSON");
import {existsSync,readFileSync} from "node:fs";
window["cs2/api"].useValue=()=>JSON.stringify(state);
const sources=new Set();
function check(node){
 if(!node?.children)return;
 if(node.props?.src){
  const url=node.props.src;
  assert.ok(url.startsWith("coui://ui-mods/images/pierbuilder/"),url);
  assert.ok(existsSync(new URL("../"+url.slice("coui://ui-mods/".length),import.meta.url)),url);
  sources.add(url);
 }
 node.children.forEach(check)
}
state={ready:true,active:true,style:{rail:true,seating:1,railFence:"FenceCityParkHigh01"},count:0};
check(slots.GameTopLeft());
check(slots.Game());
assert.equal(buttons(slots.Game()).filter(b=>b.props.title==="Кастомные перила"||b.props.title==="Кастомные балясины"||b.props.title==="Перила из префабов").map(b=>b.props.title).join("|"),"Кастомные перила|Кастомные балясины|Перила из префабов");
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Парковые перила"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Развернуть доски на 90°"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Направляющие 45°"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Дуб"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Кедр"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Берёза"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Новый стиль"));
assert.ok(JSON.stringify(slots.Game()).includes("Пирсы"));
assert.ok(JSON.stringify(slots.Game()).includes("Дорожка"));
state.contours=[{name:"Контур 1",on:true}];
assert.ok(JSON.stringify(slots.Game()).includes("Контуры"));
state.contours=[];
assert.ok(!JSON.stringify(slots.Game()).includes("\"Древесина\""));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Доска 1"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Добавить цвет"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Убрать цвет"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Доска 2"));
buttons(slots.Game()).find(b=>b.props.title==="Добавить цвет").props.onClick();
assert.equal(events.at(-1),"addBoard");
buttons(slots.Game()).find(b=>b.props.title==="Сосна").props.onClick();
assert.equal(events.at(-1),"wood:0");
buttons(slots.Game()).find(b=>b.props.title==="Новый стиль").props.onClick();
assert.equal(events.at(-1),"newStyle");
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Переименовать Дуб"));
buttons(slots.Game()).find(b=>b.props.title==="Переименовать Дуб").props.onClick();
assert.equal(events.at(-1),"nameEdit:wood:1");
state.namingKind="wood";state.namingIndex=1;
assert.ok(JSON.stringify(slots.Game()).includes("Название стиля"));
state.namingKind="";state.namingIndex=-1;
state.makingStyle=true;state.style.twoBoards=true;
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Доска 2"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Добавить цвет"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Убрать цвет"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Доска 3"));
state.style.threeBoards=true;state.style.color3=2;
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Доска 3"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Добавить цвет"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Убрать цвет"));
buttons(slots.Game()).find(b=>b.props.title==="Убрать цвет").props.onClick();
assert.equal(events.at(-1),"dropBoard");
state.style.threeBoards=false;
state.styles=[{color:4,color2:0,twoBoards:true,name:"Причал"}];state.style.color=4;state.style.color2=0;state.makingStyle=false;state.styleSlot=0;
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Причал"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Переименовать Причал"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Удалить Причал"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Удалить Дуб"));
buttons(slots.Game()).find(b=>b.props.title==="Удалить Причал").props.onClick();
assert.equal(events.at(-1),"deleteStyle:0");
buttons(slots.Game()).find(b=>b.props.title==="Причал").props.onClick();
assert.equal(events.at(-1),"pickStyle:0");
state.styles=[{color:4,color2:0,twoBoards:true}];
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Ясень / Сосна"));
state.style.twoBoards=false;state.style.threeBoards=false;state.styles=[];state.styleSlot=-1;
buttons(slots.Game()).find(b=>b.props.title==="Развернуть доски на 90°").props.onClick();
assert.equal(events.at(-1),"boardTurn");
buttons(slots.Game()).find(b=>b.props.title==="Направляющие 45°").props.onClick();
assert.equal(events.at(-1),"angle45");
const customRailButton=buttons(slots.Game()).find(b=>b.props.title==="Кастомные перила");
assert.ok(customRailButton.children.some(child=>child?.props?.src?.includes("rail.svg")));
customRailButton.props.onClick();
assert.equal(events.at(-1),"railType:custom");
state.style.railFence="custom";
assert.ok(JSON.stringify(slots.Game()).includes("Высота перил"));
assert.ok(JSON.stringify(slots.Game()).includes("Шаг стоек"));
state.style.railFence="customBaluster";state.style.railStep=.16;
assert.ok(JSON.stringify(slots.Game()).includes("Шаг штакет"));
state.style.railFence="FenceCityParkHigh01";
buttons(slots.Game()).find(b=>b.props.title==="Кастомные балясины").props.onClick();
assert.equal(events.at(-1),"railType:customBaluster");
buttons(slots.Game()).find(b=>b.props.title==="Перила из префабов").props.onClick();
assert.equal(events.at(-1),"railType:FenceCityParkHigh01");
{
 const rails=[], refs=[];let rh=0;
 window.React.useState=init=>{const i=rh++;if(rails[i]===undefined)rails[i]=typeof init==="function"?init():init;return [rails[i],v=>{rails[i]=typeof v==="function"?v(rails[i]):v}];};
 window.React.useRef=init=>{const i=rh++;if(refs[i]===undefined)refs[i]={current:init};return refs[i];};
 window.React.useEffect=()=>{};
 const renderRails=()=>{rh=0;return slots.Game();};
 const findRail=(n,pred)=>!n?null:pred(n)?n:(n.children||[]).map(c=>findRail(c,pred)).find(Boolean);
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-railwin"),"rail window closed");
 buttons(renderRails()).find(b=>b.props.title==="Перила из префабов").props.onClick();
 assert.ok(findRail(renderRails(),n=>n.props?.className==="pb-railwin"),"rail window");
 assert.equal(typeof findRail(renderRails(),n=>n.props?.className==="pb-title"&&n.children?.includes("Перила")).props.onMouseDown,"function","rail window title drags");
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Закрыть"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 const filter=()=>findRail(renderRails(),n=>n.props?.className==="pb-filter");
 assert.ok(filter(),"rail filter");
 assert.ok(findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"rail scroll");
 filter().props.onChange({target:{value:"кастом"}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Кастомные перила"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Кастомные балясины"));
 assert.ok(!buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 filter().props.onChange({target:{value:"штак"}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Штакетник"));
 assert.ok(!buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Кастомные перила"));
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"short rail list");
 assert.equal(findRail(renderRails(),n=>n.props?.className==="pb-fences").props.style.height,"36rem");
 filter().props.onChange({target:{value:""}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 buttons(renderRails()).find(b=>b.props.title==="Штакетник").props.onClick();
 assert.equal(events.at(-1),"railType:FenceResidentialLow01");
 buttons(renderRails()).find(b=>b.props.title==="Закрыть").props.onClick();
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-railwin"),"rail window closed by cross");
 window.React.useState=()=>[page,n=>page=n];
 window.React.useRef=value=>({current:value});
 window.React.useEffect=()=>{};
}
state.selected=1;check(slots.Game());
assert.ok(sources.size>=30);
console.log("PASS "+sources.size+" distinct UI icon paths");
for(const [min,max,step] of [[.01,.10,.01],[.2,1.5,.01],[-50,50,1],[2,12,.5]]){
 assert.equal(mod.sliderValue(-30,20,300,min,max,step),min);
 assert.equal(mod.sliderValue(350,20,300,min,max,step),max);
}
assert.equal(mod.sliderValue(170,20,300,-50,50,1),0);
assert.equal(mod.sliderValue(120,20,300,.01,.1,.01),.04);
console.log("PASS slider limits, steps, neutral tone");
page=0;state={ready:true,active:true,style:{gap:.01}};
const findSlider=n=>n?.props?.field==="gap"?n:n?.children?.map(findSlider).find(Boolean);
const slider=findSlider(slots.Game());
const listeners={};
window.addEventListener=(key,fn)=>listeners[key]=fn;
window.removeEventListener=key=>delete listeners[key];
window.React.useRef=()=>({current:null});
window.React.useEffect=()=>{};
window.React.useState=initial=>[initial,()=>{}];
const track=slider.tag(slider.props).children[0];
track.props.onMouseDown({button:0,clientX:20,preventDefault(){},stopPropagation(){},currentTarget:{getBoundingClientRect:()=>({left:20,width:300})}});
listeners.mousemove({clientX:120});listeners.mouseup({clientX:330,type:"mouseup"});
assert.deepEqual(events.slice(-3),["gap:0.01","gap:0.04","gap:0.1"]);
assert.equal(Object.keys(listeners).length,0);
console.log("PASS click, drag, release and cleanup");
window.React.useState=x=>[x,()=>{}];
state={ready:true,active:true,selected:7,style:{walking:false}};
click("Добавить пешеходную зону");assert.equal(events.at(-1),"surface");
state.style.walking=true;
assert.ok(!buttons(slots.Game()).some(b=>b.children.includes("Добавить пешеходную зону")));
state.selected=0;
assert.ok(buttons(slots.Game()).some(b=>b.children.includes("Дорожка")));
click("Дорожка");assert.equal(events.at(-1),"path");
console.log("PASS attach existing surface once, path tool");

state={ready:true,active:true,count:4,price:7120,upkeep:450,attraction:2,attractionSuggested:1,attractionMin:1,attractionMax:2,leisure:3,leisureSuggested:1,leisureMin:1,leisureMax:4,wellbeing:8,wellbeingSuggested:8,wellbeingMin:8,wellbeingMax:10,coverage:950,coverageSuggested:950,coverageMin:700,coverageMax:1200,capacity:300,capacitySuggested:300,capacityMin:200,capacityMax:400,due:1320,style:{walking:true,park:true,attraction:2,leisure:3}};
const content=n=>typeof n==="number"?String(n):typeof n==="string"?n:n?.children?.map(content).join(" ")||"";
const find=(n,pred)=>!n?null:pred(n)?n:(n.children||[]).map(c=>find(c,pred)).find(Boolean);
assert.match(content(slots.Game()),/1 320/);
assert.match(content(slots.Game()),/Показатели пирса/);
assert.match(content(slots.Game()),/Туризм/);
assert.match(content(slots.Game()),/Отдых/);
assert.match(content(slots.Game()),/Благополучие/);
assert.match(content(slots.Game()),/Охват/);
assert.match(content(slots.Game()),/Вместимость/);
assert.match(content(slots.Game()),/Тропинка/);
assert.ok(!buttons(slots.Game()).some(b=>content(b).includes("Авто")));
assert.ok(!content(slots.Game()).includes("Показатели парка"));
const rating=find(slots.Game(),n=>String(n.props?.className||"").includes("pb-rating"));
const appeal=find(rating,n=>n.props?.field==="attraction");
assert.equal(appeal.props.value,2);
assert.equal(appeal.props.min,1);
assert.equal(appeal.props.max,2);
assert.equal(appeal.props.step,1);
assert.equal(appeal.props.mark,1);
assert.equal(find(slots.Game(),n=>n.props?.field==="leisure").props.locked,false);
assert.equal(find(slots.Game(),n=>n.props?.field==="leisure").props.value,3);
state.attractionMax=1;state.attraction=1;state.attractionSuggested=1;
assert.equal(find(slots.Game(),n=>n.props?.field==="attraction").props.max,1);
state.attractionMax=2;state.attraction=2;state.leisure=3;state.wellbeing=8;state.coverage=950;state.capacity=300;
const hooks=[];let hook=0;
window.React.useState=init=>{const i=hook++;if(hooks[i]===undefined)hooks[i]=init;return [hooks[i],v=>{hooks[i]=v}];};
const render=()=>{hook=0;return slots.Game();};
find(render(),n=>String(n.props?.className||"").includes("pb-rating")).props.onMouseEnter();
assert.match(content(render()),/Привлекает туристов/);
assert.match(content(render()),/Рекомендуется: 1/);
assert.match(content(slots.Game()),/Рекомендуется/);
find(render(),n=>n.props?.className==="pb-stat"&&content(n).includes("Отдых")).props.onMouseEnter();
assert.match(content(render()),/Сколько удовольствия/);
find(render(),n=>n.props?.className==="pb-stat"&&content(n).includes("Благополучие")).props.onMouseEnter();
assert.match(content(render()),/благополучие жильцов/);
find(render(),n=>n.props?.className==="pb-stat"&&content(n).includes("Охват")).props.onMouseEnter();
assert.match(content(render()),/идти на пирс/);
find(render(),n=>n.props?.className==="pb-stat"&&content(n).includes("Вместимость")).props.onMouseEnter();
assert.match(content(render()),/не станет тесно/);
window.React.useState=x=>[x,()=>{}];
buttons(slots.Game()).find(b=>content(b).includes("Показатели пирса")).props.onClick();
assert.equal(events.at(-1),"park");
state.style.park=false;
assert.ok(content(slots.Game()).includes("Тропинка"));
assert.ok(find(slots.Game(),n=>n.props?.className==="pb-muted"));
console.log("PASS park price and park toggle");
state.selected=4;state.status="Выбери начальную точку";
assert.ok(!content(slots.Game()).includes("Выбери начальную точку"));
assert.equal(slots.Game().props.className,"pb-window");
const title=slots.Game().children[0];
window.innerWidth=1920;window.innerHeight=1080;
const card={style:{},getBoundingClientRect:()=>({left:10,top:75,width:400,height:480,right:410,bottom:555})};
title.props.onMouseDown({button:0,currentTarget:{parentElement:card},clientX:30,clientY:80,preventDefault(){},stopPropagation(){}});
listeners.mousemove({clientX:3000,clientY:2000});
assert.equal(card.style.left,"1520rem");assert.equal(card.style.top,"600rem");
listeners.mouseup({clientX:1800,clientY:950});
assert.equal(Object.keys(listeners).length,0);
assert.equal(slots.Game().props.style.left,"1520rem");
console.log("PASS floating card, bounds, position and no drawing hint");


click("Удалить");assert.equal(events.at(-1),"remove");
state.confirming=true;click("Отмена");click("Удалить");
assert.deepEqual(events.slice(-2),["cancelRemove","confirm"]);
state={ready:true,active:true,count:4,placing:true,style:{seating:3}};
click("Входы");assert.equal(events.at(-1),"entrance");
for(const title of ["Деревянная скамейка · GardenBench03","Табуреты"])assert.ok(buttons(slots.Game()).find(b=>b.props.title===title).props.className.includes("pb5-active"));
assert.match(content(slots.Game()),/Случайный спавн/);
state.style.randomSeats=true;state.style.skipChance=40;
assert.match(content(slots.Game()),/Шанс пропуска/);
assert.ok(JSON.stringify(slots.Game()).includes("skipChance"));
assert.match(content(slots.Game()),/Высота подкосов/);
console.log("PASS deletion confirmation, entrances, both seat buttons, brace settings");

state.liftStep=25;state.liftCm=-75;
assert.match(content(slots.Game()),/-0,75 м/);
buttons(slots.Game()).find(b=>b.props.className.includes("pb-liftstep")).props.onClick();
assert.equal(events.at(-1),"liftStep");
console.log("PASS elevation offset and step button");

const columns=slots.Game().children[1].children[2].children;
assert.match(content(columns[1]),/Высота подкосов/);
assert.doesNotMatch(content(columns[2]),/Высота подкосов/);

for(const grid of [false,true]){
 state.grid=grid;
 const toggles=buttons(slots.Game()).filter(b=>b.children.includes("Шаг длины"));
 assert.equal(toggles.length,1);
 assert.equal(toggles[0].props.className.includes("pb5-active"),grid);
 assert.ok(content(toggles[0]).includes(grid?"Вкл":"Выкл"));
 toggles[0].props.onClick();assert.equal(events.at(-1),"grid");
}

state.style.seating=15;
const seats=buttons(slots.Game()).filter(b=>b.props.title?.includes("GardenBench"));
assert.equal(seats.length,3);
for(const b of seats){assert.ok(b.props.className.includes("pb5-active"));b.props.onClick()}
assert.deepEqual(events.slice(-3),["seating:1","seating:4","seating:8"]);
{
 const css=readFileSync(new URL("../UI/PierBuilder.css",import.meta.url),"utf8");
 assert.ok(!css.includes("height:520rem"),"panel blocks must size to content");
 assert.ok(css.includes(".pb-block { height:auto;"),"panel blocks must size to content");
 assert.ok(!css.includes(".pb-bottom { position:absolute;"),"park card footer must follow the stats");
 assert.ok(css.includes(".pb-railwin {"),"prefab rails open in a floating window");
 assert.ok(!css.includes("left:100%"),"rail window stays inside the panel");
 assert.ok(css.includes("position:fixed")&&css.includes("right:24rem"),"rail window opens at the upper right");
 console.log("PASS panel height follows content");
}

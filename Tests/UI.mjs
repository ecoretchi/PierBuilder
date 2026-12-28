import assert from "node:assert/strict";
let state={},page=0,events=[];
globalThis.window={React:{Component:class {},
 createElement:(tag,props,...children)=>({tag,props,children}),
 useState:()=>[page,n=>page=n]
},"cs2/api":{bindValue:()=>1,useValue:()=>JSON.stringify(state),trigger:(group,key,val)=>events.push(val)},"cs2/ui":{FloatingButton:"floating"}};
const mod=await import("../PierBuilder.mjs");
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
import {existsSync} from "node:fs";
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
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Парковые перила"));
buttons(slots.Game()).find(b=>b.props.title==="Штакетник").props.onClick();
assert.equal(events.at(-1),"railType:FenceResidentialLow01");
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
assert.ok(!buttons(slots.Game()).some(b=>b.children.includes("Дорожка")));
console.log("PASS attach existing surface once, no road tool");

state={ready:true,active:true,count:4,price:7120,upkeep:360,attraction:30,leisure:40,due:1320,style:{walking:true,park:true}};
const content=n=>typeof n==="number"?String(n):typeof n==="string"?n:n?.children?.map(content).join(" ")||"";
assert.match(content(slots.Game()),/1 320/);
assert.match(content(slots.Game()),/Привлекательность/);
const rating=slots.Game().children[1].children[3].children.find(n=>n?.props?.className==="pb-rating").children[1];
assert.equal(rating.props.value,30);
assert.equal(rating.props.step,10);
click("Авто ✓");assert.equal(events.at(-1),"attraction:0");
buttons(slots.Game()).find(b=>content(b).trim()==="Включить парк").props.onClick();
assert.equal(events.at(-1),"park");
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

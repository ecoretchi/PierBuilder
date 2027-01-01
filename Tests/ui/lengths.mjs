// The length of the boards: sliders of their own section, and keys beside the tone of the wood in the compact view.
import assert from "node:assert/strict";
import {buttons,find,game,listen,openFold,slots,still} from "./rig.mjs";
import {RangeSlider,rangePlace,rangeValue} from "../../UI/panel/slider.mjs";
const render=()=>slots.Game(),view=()=>buttons(render()).find(b=>b.props.className?.includes("pb-view"));
game.state={ready:true,active:true,editing:true,style:{boardLength:4,boardShortest:1,boardEnds:.005,boardShortFrom:.05,boardShortTo:.2,boardChance:30}};
const slider=field=>find(render(),n=>n.props?.field===field)?.props;
if(view().props.title!=="Компактно")view().props.onClick();
openFold("Длина досок");
for(const [field,value,min,max,step] of [["boardLength",4,2,12,.5],["boardShortest",1,.5,2,.1],["boardEnds",.005,0,.05,.005],["boardChance",30,0,100,5]]){
 const now=slider(field);assert.ok(now,"a slider for "+field);assert.deepEqual([now.value,now.min,now.max,now.step],[value,min,max,step],field);
}
game.state.style.boardLength=5.5;assert.equal(slider("boardShortest").max,2.7,"the shortest board is at most half of the longest");
game.state.style.boardLength=12;assert.equal(slider("boardShortest").max,3);
const mix=()=>buttons(render()).filter(b=>b.props.title==="Чередовать длину досок");
for(const name of ["detailed","compact"]){
 assert.equal(mix().length,1,"one key to alternate, "+name);assert.ok(!mix()[0].props.className.includes("pb5-active"));
 mix()[0].props.onClick();assert.equal(game.events.at(-1),"boardMix");
 game.state.style.boardMix=true;assert.ok(mix()[0].props.className.includes("pb5-active"));game.state.style.boardMix=false;
 if(name==="detailed")view().props.onClick();
}
const key=title=>buttons(render()).find(b=>String(b.props.title||"").startsWith(title)).props;
const press=(title,command)=>{key(title).onClick();assert.equal(game.events.at(-1),command);};
const look=game.state.style;
look.boardLength=4;press("Мин. и макс. длина доски","boardSizes:1.5:5");
look.boardShortest=3;look.boardLength=12;press("Мин. и макс. длина доски","boardSizes:1:3");
look.boardShortest=2;look.boardLength=4.5;press("Мин. и макс. длина доски","boardSizes:1.5:5");
press("Щель у торцов","boardEnds:0.01");look.boardEnds=.05;press("Щель у торцов","boardEnds:0");
press("Погрешность длины","boardShorts:0.1:0.5");look.boardShortFrom=.5;look.boardShortTo=2;press("Погрешность длины","boardShorts:0:0.1");
look.boardShortTo=10;press("Погрешность длины","boardShorts:0:0.1");
press("Шанс погрешности","boardChance:50");look.boardChance=100;press("Шанс погрешности","boardChance:0");
assert.ok(key("Шанс погрешности").title.includes("100 %"));
view().props.onClick();
// One slider with two knobs for the error.
for(const value of [0,.05,.2,.5,1,3.3,10])assert.equal(rangeValue(20+300*rangePlace(value,10),20,300,10,.05),value,"the place of "+value);
{
 const keep=window.React,own={...keep};
 const listeners=listen();still();
 const drag=(from,to,...xs)=>{
  const seen=game.events.length,track=RangeSlider({field:"boardShorts",from,to,rest:[.1,.5],max:10,step:.05,shown:()=>""}).children[0];
  const at=value=>20+300*rangePlace(value,10);
  track.props.onMouseDown({button:0,clientX:at(xs[0]),preventDefault(){},stopPropagation(){},currentTarget:{getBoundingClientRect:()=>({left:20,width:300})}});
  for(const x of xs.slice(1))listeners.mousemove({clientX:at(x)});
  listeners.mouseup({clientX:at(xs.at(-1)),type:"mouseup"});
  assert.equal(Object.keys(listeners).length,0,"the mouse is let go");
  return game.events.slice(seen);
 };
 assert.equal(drag(1,4,1,2).at(-1),"boardShorts:2:4","the left knob");
 assert.equal(drag(1,4,4,5).at(-1),"boardShorts:1:5","the right knob");
 assert.equal(drag(1,4,1,6).at(-1),"boardShorts:4:4","it stops at the other one");
 assert.equal(drag(1,4,4,.5).at(-1),"boardShorts:1:1");
 assert.equal(drag(2,2,2,1).at(-1),"boardShorts:1:2","two knobs in one place part to the left");
 assert.equal(drag(2,2,2,3).at(-1),"boardShorts:2:3","and to the right");
 assert.equal(drag(10,10,10,5).at(-1),"boardShorts:5:10","also at the very end");
 Object.assign(keep,own);
}

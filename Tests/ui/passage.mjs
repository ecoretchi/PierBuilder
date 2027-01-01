// The width of the passage, the park zone and the way at new entrances.
import assert from "node:assert/strict";
import {game,mod,slots,buttons,content,find,zoneControl} from "./rig.mjs";

game.state={ready:true,active:true,count:4,style:{park:true}};
assert.equal(zoneControl(slots.Game(),"walkWidth").props.value,5);
assert.equal(zoneControl(slots.Game(),"tileSize").props.value,50);
assert.deepEqual(zoneControl(slots.Game(),"tileSize").props.steps,mod.tileSteps);
assert.ok(JSON.stringify(slots.Game()).includes("Парковая зона"));
assert.ok(!JSON.stringify(slots.Game()).includes("Сторона плитки"));
const costs=find(slots.Game(),n=>n.props?.className==="pb-block pb-costs");
assert.ok(zoneControl(costs,"tileSize"),"park zone width sits with the pier indicators");
assert.ok(!zoneControl(find(slots.Game(),n=>n.props?.className==="pb-block pb-controls"),"tileSize"),"park zone width left the drawing controls");
game.state.style.park=false;
assert.ok(!zoneControl(slots.Game(),"tileSize"));
assert.ok(zoneControl(slots.Game(),"walkWidth"));
const drawControls=find(slots.Game(),n=>n.props?.className==="pb-block pb-controls");
assert.ok(zoneControl(drawControls,"entryWidth"),"entrance width sits beside the passage width");
assert.ok(JSON.stringify(drawControls).includes("/walk.svg")&&content(drawControls).includes("Ширина прохода"),"detailed passage width shows the compact walk icon");
assert.ok(JSON.stringify(drawControls).includes("/entryWidth.svg")&&content(drawControls).includes("Ширина входа"),"detailed entrance width shows the compact entry icon");
assert.ok(!zoneControl(find(slots.Game(),n=>n.props?.className==="pb-block pb-settings"),"entryWidth"),"entrance width left the settings column");
for(const [i,name] of ["Авто","Ступени","Пандус","Лестница"].entries()){
 const pick=()=>buttons(slots.Game()).find(b=>b.props.title==="Переход у новых входов: "+name.toLowerCase());
 game.state.style.climb=i;assert.ok(pick().props.className.includes("pb5-active"),name+" is shown as chosen");
 assert.ok(JSON.stringify(pick()).includes("/"+["auto","stairs","ramp","ladder"][i]),"new entrances are set by icons too");
 pick().props.onClick();assert.equal(game.events.at(-1),"climb:"+i);
}
delete game.state.style.climb;
assert.ok(!JSON.stringify(slots.Game()).includes("Соедините вход с тротуаром"));
assert.ok(!JSON.stringify(slots.Game()).includes("Для пирса нужна тропинка"));
assert.ok(!JSON.stringify(slots.Game()).includes("Для расчёта поставьте три точки"));
console.log("PASS walking width and park-only tile size");

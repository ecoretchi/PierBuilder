// The walkway and the walking area.
import assert from "node:assert/strict";
import {game,slots,still,buttons,click,zoneControl} from "./rig.mjs";

still();
game.state={ready:true,active:true,selected:7,style:{walking:false}};
click("Добавить пешеходную зону");assert.equal(game.events.at(-1),"surface");
game.state.style.walking=true;
assert.ok(!buttons(slots.Game()).some(b=>b.children.includes("Добавить пешеходную зону")));
game.state.selected=0;
assert.ok(buttons(slots.Game()).some(b=>b.children.includes("Дорожка")));
click("Дорожка");assert.equal(game.events.at(-1),"path");
game.state.pathMode=true;game.state.placing=false;game.state.pathWidth=3.9;
assert.match(JSON.stringify(slots.Game()),/Ширина/);
assert.ok(JSON.stringify(slots.Game()).includes("pb-pathwidth"));
const modeButtons=buttons(slots.Game()).filter(b=>["Точки","Дорожка","Входы"].includes(b.children.find(c=>typeof c==="string")));
assert.deepEqual(modeButtons.map(b=>b.children.find(c=>typeof c==="string")),["Точки","Дорожка","Входы"],"points, path and entrances stay in one switch group");
game.state.placing=true;
assert.ok(buttons(slots.Game()).find(b=>b.children.includes("Входы")).props.className.includes("pb5-active"));
assert.ok(!buttons(slots.Game()).find(b=>b.children.includes("Дорожка")).props.className.includes("pb5-active"),"entrances cancel the path button");
game.state.placing=false;game.state.pathMode=false;
const line=()=>buttons(slots.Game()).find(b=>b.props.title==="Сделать дорожку обычным контуром"||b.props.title==="Вернуть дорожку"),words=()=>JSON.stringify(slots.Game());
game.state.contours=[{name:"1",kind:"piles",on:true}];
assert.ok(!line()&&!words().includes("lineWidth"),"a contour without a line has no width");
game.state.lineWidth=3;assert.ok(line().props.className.includes("pb-ticked")&&words().includes('"field":"lineWidth"'),"a ready walkway has its width beside the contours");
line().props.onClick();assert.equal(game.events.at(-1),"lineTick");
game.state.lineWidth=0;game.state.lineLost=true;assert.ok(line()&&!line().props.className.includes("pb-ticked")&&!words().includes('"field":"lineWidth"'),"made a contour it can be a walkway again");
Object.assign(game.state,{lineWidth:3,lineLost:false,pathMode:true});assert.ok(!line(),"while another is drawn the row is away");
Object.assign(game.state,{lineWidth:0,pathMode:false});
{
 // The width of the walk belongs to the chosen contour. The left block holds that of the next one.
 const shows=(field,value)=>{const at=zoneControl(slots.Game(),field);return at?at.props.value===value:value===null};
 game.state.style.walkWidth=3.5;
 assert.ok(shows("passageWidth",null)&&shows("walkWidth",3.5),"an older game has one width for the whole pier");
 game.state.walkWidth=5;
 assert.ok(shows("passageWidth",3.5)&&shows("walkWidth",5),"the chosen contour and the next one");
 game.state.contours[0].kind="pontoon";assert.ok(shows("passageWidth",3.5),"a pontoon too");
 game.state.lineWidth=3;assert.ok(line()&&shows("passageWidth",3.5),"under the width of the walkway");game.state.lineWidth=0;
 game.state.contours[0].on=false;assert.ok(shows("passageWidth",null)&&shows("walkWidth",5),"nothing is chosen");game.state.contours[0].on=true;
 game.state.adding=true;assert.ok(shows("passageWidth",null),"while a new one is drawn");game.state.adding=false;
 delete game.state.walkWidth;
}
delete game.state.contours;
console.log("PASS attach existing surface once, path tool");

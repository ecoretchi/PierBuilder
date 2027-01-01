// Opening the panel, the main buttons and broken data of the game.
import assert from "node:assert/strict";
import {game,slots,buttons,openMisc,openDeck,click} from "./rig.mjs";

assert.equal(slots.GameTopLeft(),null);assert.equal(slots.Game(),null);
game.state={ready:true,active:true,count:0,style:{posts:true,tone:0,width:.3,rim:.3,gap:.01,thickness:.2,diameter:.3,spacing:5,color:1,rail:true,railHeight:1,openEntry:true,entryWidth:4,seating:1,seatSpacing:4}};
const pierButton=slots.GameTopLeft();
(pierButton.props.onClick||pierButton.props.onSelect||pierButton.children[0].props.onSelect)();
openMisc();
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Деревянная скамейка · GardenBench03"));
assert.equal(slots.Game().children[1].children[2].children.length,3);
assert.ok(JSON.stringify(slots.Game()).includes("Высота настила")&&JSON.stringify(slots.Game()).includes("Скамейки / табуреты"),"the third column shows the pier totals");
click("Точки");game.state.drawing=false;click("Точки");buttons(slots.Game()).find(b=>b.props.title==="Табуреты").props.onClick();
Object.assign(game.state,{selected:2,area:40,height:4});click("Редактировать");
Object.assign(game.state,{selected:0,editing:true});click("Точки");game.state.editNodes=true;click("Точки");click("Применить");
assert.deepEqual(game.events,["toggle","nodes","nodes","seating:2","edit","nodes","nodes","finish"]);
openDeck();
console.log("PASS launcher, loading gate, single panel, walking area, seat, edit, apply");

for(const broken of [undefined,null,{}, {width:null, gap:"?",color:null}]){
 game.state={ready:true,active:true,style:broken};
 assert.ok(slots.Game());
 game.state.selected=1;assert.ok(slots.Game());
}
window["cs2/api"].useValue=()=>"{";
assert.equal(slots.Game(),null);
console.log("PASS missing style, null style, partial data and malformed JSON");

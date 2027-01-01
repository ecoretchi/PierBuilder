// The walkway and the walking area.
import assert from "node:assert/strict";
import {game,slots,still,buttons,click} from "./rig.mjs";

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
console.log("PASS attach existing surface once, path tool");

// The price, the park and the line of hints.
import assert from "node:assert/strict";
import {readFileSync} from "node:fs";
import {game,slots,still,buttons,content,find} from "./rig.mjs";

still();
game.state={ready:true,active:true,count:4,price:7120,upkeep:450,attraction:2,attractionSuggested:1,attractionMin:1,attractionMax:2,leisure:3,leisureSuggested:1,leisureMin:1,leisureMax:4,wellbeing:8,wellbeingSuggested:8,wellbeingMin:8,wellbeingMax:10,coverage:950,coverageSuggested:950,coverageMin:700,coverageMax:1200,capacity:300,capacitySuggested:300,capacityMin:200,capacityMax:400,due:1320,style:{walking:true,park:true,attraction:2,leisure:3}};
assert.match(content(slots.Game()),/1 320/);
assert.match(content(slots.Game()),/Парк /);
assert.ok(!content(slots.Game()).includes("Показатели пирса"));
{
 const parkRow=()=>buttons(slots.Game()).find(b=>content(b).trim().startsWith("Парк")&&String(b.props.className).includes("pb-switchrow"));
 assert.ok(parkRow().props.onMouseEnter&&parkRow().props.onMouseLeave);
}
assert.match(content(slots.Game()),/Туризм/);
assert.match(content(slots.Game()),/Отдых/);
assert.match(content(slots.Game()),/Благополучие/);
assert.match(content(slots.Game()),/Охват/);
assert.match(content(slots.Game()),/Вместимость/);
assert.match(content(slots.Game()),/Тропинка/);
assert.ok(!buttons(slots.Game()).some(b=>content(b).includes("Авто")&&!String(b.props.title).startsWith("Переход у новых входов")));
assert.ok(!content(slots.Game()).includes("Показатели парка"));
const rating=find(slots.Game(),n=>String(n.props?.className||"").includes("pb-rating"));
const appeal=find(rating,n=>n.props?.field==="attraction");
assert.equal(appeal.props.value,2);
assert.equal(appeal.props.min,1);
assert.equal(appeal.props.max,2);
assert.equal(appeal.props.step,1);
assert.equal(appeal.props.mark,1);
assert.ok(!find(slots.Game(),n=>n.props?.field==="leisure").props.locked);
assert.ok(!content(slots.Game()).includes("можно подвести"),"no word about a road at the exit");
{
 const css=readFileSync(new URL("../../UI/PierBuilder.css",import.meta.url),"utf8");
 assert.match(css,/\.pb-settings \{ min-height:330rem; margin-top:30rem; \}/,"the CSS gives the panel its height, so it never grows and shrinks back");
 assert.match(css,/\.pb-samples,\.pb-folds \{ height:330rem; \}\s+\.pb-railwin \{ height:360rem; \}/);
 assert.match(css,/\.pb-foldcut \{[^}]*overflow:hidden/,"a tab is cut from the first frame");
 const views=[];const collect=n=>{if(!n||typeof n!=="object")return;if(n.tag?.name==="TabScroll")views.push(n);(n.children||[]).forEach(collect)};collect(slots.Game());
 assert.equal(views.length,2,"one scroll for each column of tabs");
}
assert.equal(find(slots.Game(),n=>n.props?.field==="leisure").props.value,3);
game.state.attractionMax=1;game.state.attraction=1;game.state.attractionSuggested=1;
assert.equal(find(slots.Game(),n=>n.props?.field==="attraction").props.max,1);
game.state.attractionMax=2;game.state.attraction=2;game.state.leisure=3;game.state.wellbeing=8;game.state.coverage=950;game.state.capacity=300;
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
buttons(slots.Game()).find(b=>content(b).trim().startsWith("Парк")&&String(b.props.className).includes("pb-switchrow")).props.onClick();
assert.equal(game.events.at(-1),"park");
game.state.style.park=false;
assert.ok(content(slots.Game()).includes("Тропинка"));
assert.ok(!content(slots.Game()).includes("Туризм"),"park off hides the pier indicators");
assert.ok(!content(slots.Game()).includes("Отдых"));
assert.ok(!content(slots.Game()).includes("Благополучие"));
assert.ok(!content(slots.Game()).includes("Охват"));
assert.ok(!content(slots.Game()).includes("Вместимость"));
assert.ok(!content(slots.Game()).includes("Парковая зона"));
console.log("PASS park price and park toggle");
{
 // The line over the panel: a warning is red, a hint is not, and neither is what a button says under the cursor.
 const line=node=>Array.isArray(node)?node.map(line).find(Boolean):!node?.props?undefined:String(node.props.className||"").includes("pb-hint")?node:line(node.children);
 game.state.status="Понтон заходит на сушу, ему нужна вода";game.state.alarm=true;
 assert.ok(line(slots.Game()).props.className.includes("pb-alarm"));assert.ok(content(line(slots.Game())).includes("Понтон заходит"));
 game.state.alarm=false;assert.ok(!line(slots.Game()).props.className.includes("pb-alarm"));
 delete game.state.alarm;assert.ok(!line(slots.Game()).props.className.includes("pb-alarm"));
 game.state.status="Перехода не будет: трап не помещается на понтоне";game.state.alarm=true;
 assert.ok(line(slots.Game()).props.className.includes("pb-caution"),"no way out stands on orange");
 game.state.status="Понтон заходит на сушу, ему нужна вода";assert.ok(!line(slots.Game()).props.className.includes("pb-caution"));delete game.state.alarm;
 // Nothing to say, no strip. A new contour still asks to be closed.
 const was=[game.state.status,game.state.editing];
 game.state.status="";game.state.editing=true;assert.ok(!line(slots.Game()),"no strip while all is well");
 game.state.editing=false;assert.ok(line(slots.Game()));[game.state.status,game.state.editing]=was;
 console.log("PASS warnings are red, hints are not");
}

// Seats, supports, the lift, the length step and the shades of the boards.
import assert from "node:assert/strict";
import {game,slots,resetPanel,still,buttons,openMisc,click,content,find} from "./rig.mjs";

game.state={ready:true,active:true,count:4,placing:true,style:{seating:3}};
openMisc();
click("Входы");assert.equal(game.events.at(-1),"entrance");
for(const title of ["Деревянная скамейка · GardenBench03","Табуреты"])assert.ok(buttons(slots.Game()).find(b=>b.props.title===title).props.className.includes("pb5-active"));
assert.match(content(slots.Game()),/Случайный спавн/);
{
 const swap=()=>buttons(slots.Game()).find(b=>b.props.title==="Скамейки на другую сторону, если помещаются только с одной");
 assert.ok(!swap().props.className.includes("pb5-active"));swap().props.onClick();assert.equal(game.events.at(-1),"seatSwap");
 game.state.style.seatSwap=true;assert.ok(swap().props.className.includes("pb5-active"));
 game.state.style.seating=0;const n=game.events.length;swap().props.onClick();assert.equal(game.events.length,n,"nothing to swap without seats");
 game.state.style.seating=3;delete game.state.style.seatSwap;
}
game.state.style.randomSeats=true;game.state.style.skipChance=40;
assert.match(content(slots.Game()),/Шанс пропуска/);
assert.equal(find(slots.Game(),n=>n.props?.field==="skipChance")?.props?.step,5,"skip chance moves by 5 percent");
assert.equal(find(slots.Game(),n=>n.props?.field==="skipChance")?.props?.value,40,"the skip chance slider shows the saved percent");
resetPanel();
buttons(slots.Game()).find(b=>b.props.title==="Опоры и подкосы").props.onClick();
assert.match(content(slots.Game()),/Высота подкосов/);
assert.ok(!JSON.stringify(slots.Game()).includes("Тон древесины"),"opening supports closes the deck section");
console.log("PASS deletion confirmation, style reset confirmation, entrances, both seat buttons, brace settings");

game.state.liftStep=25;game.state.liftCm=-75;
assert.match(content(slots.Game()),/-0,75 м/);
buttons(slots.Game()).find(b=>b.props.className.includes("pb-liftstep")).props.onClick();
assert.equal(game.events.at(-1),"liftStep");
console.log("PASS elevation offset and step button");

if(!content(slots.Game()).includes("Высота подкосов"))
 buttons(slots.Game()).find(b=>b.props.title==="Опоры и подкосы").props.onClick();
const columns=slots.Game().children[1].children[2].children.filter(Boolean);
assert.equal(columns.length,3,"the third column stays for the pier totals");
assert.ok(content(columns[2]).includes("Сваи")&&content(columns[2]).includes("Высота настила"),"the totals column lists height and piles");
assert.match(content(columns[1]),/Высота подкосов/);
assert.ok(buttons(columns[1]).some(b=>b.props.title==="Перила и скамейки"));
assert.ok(!buttons(columns[1]).some(b=>b.props.title==="Табуреты"),"closed Перила и скамейки hides the benches");
openMisc();
assert.match(content(slots.Game().children[1].children[2].children.filter(Boolean)[1]),/Случайный спавн/,"the benches are in the second column");

for(const grid of [false,true]){
 game.state.grid=grid;
 const toggles=buttons(slots.Game()).filter(b=>b.children.includes("Шаг длины"));
 assert.equal(toggles.length,1);
 assert.equal(toggles[0].props.className.includes("pb5-active"),grid);
 assert.ok(content(toggles[0]).includes("Шаг длины"));
 assert.doesNotMatch(content(toggles[0]),/Вкл|Выкл/);
 toggles[0].props.onClick();assert.equal(game.events.at(-1),"grid");
}
game.state.grid=true;game.state.lengthStep=1;
const lengthStepBtn=buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-lengthstep"));
assert.ok(lengthStepBtn);
assert.ok(content(lengthStepBtn).includes("1 м"));
assert.equal(lengthStepBtn.props.title,"Шаг длины 1 м · нажмите для смены");
lengthStepBtn.props.onClick();assert.equal(game.events.at(-1),"lengthStep:2");
game.state.lengthStep=6;
const lengthStepMax=buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-lengthstep"));
assert.ok(content(lengthStepMax).includes("6 м"));
lengthStepMax.props.onClick();assert.equal(game.events.at(-1),"lengthStep:1");

game.state.style.seating=15;
openMisc();
const seats=buttons(slots.Game()).filter(b=>b.props.title?.includes("GardenBench"));
assert.equal(seats.length,3);
for(const b of seats){assert.ok(b.props.className.includes("pb5-active"));b.props.onClick()}
assert.deepEqual(game.events.slice(-3),["seating:1","seating:4","seating:8"]);
console.log("PASS length step and seats together");
still();
game.state={ready:true,active:true,editing:true,style:{variation:true,randomShades:false}};
assert.match(content(slots.Game()),/Оттенки досок/);
assert.match(content(slots.Game()),/Случайный порядок/);
const shadeRow=find(slots.Game(),n=>n.props?.className==="pb-frame pb-shaderow");
assert.ok(shadeRow,"shade row");
assert.ok(content(shadeRow).includes("Оттенки досок")&&content(shadeRow).includes("Случайный порядок"));
assert.equal(shadeRow.children.filter(n=>n?.tag==="button"||n?.props?.className==="pb-enabled"||n?.props?.className==="pb-muted").length,2);
buttons(slots.Game()).find(b=>content(b).includes("Случайный порядок")).props.onClick();
assert.equal(game.events.at(-1),"randomShades");
game.state.style.variation=false;
assert.ok(find(slots.Game(),n=>n.props?.className==="pb-muted"&&content(n).includes("Случайный порядок")));
console.log("PASS random shade order sits beside the shade switch");

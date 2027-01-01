// Textures of the boards: cards, the library and the generator.
import assert from "node:assert/strict";
import {readFileSync} from "node:fs";
import {game,slots,buttons,openMisc,openDeck,textureCard} from "./rig.mjs";
import {knotCenter,warpKnotGrain,woodKnot} from "../../UI/PierBuilderKnotGrain.mjs";

game.state={ready:true,active:true,count:0,style:{rail:true,seating:1,railFence:"FenceCityParkHigh01"}};
buttons(slots.Game()).find(b=>b.props.title==="Развернуть доски на 90°").props.onClick();
assert.equal(game.events.at(-1),"boardTurn");
buttons(slots.Game()).find(b=>b.props.title==="Развернуть текстуру на 90°").props.onClick();
assert.equal(game.events.at(-1),"textureTurn");
assert.ok(textureCard(slots.Game(),"Мелкое"));
assert.ok(textureCard(slots.Game(),"Сосна"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Сбросить до дефолта"),"texture cards stay without a reset icon");
assert.ok(textureCard(slots.Game(),"Дуб"));
assert.ok(textureCard(slots.Game(),"Кедр"));
assert.ok(textureCard(slots.Game(),"Тик"));
assert.ok(readFileSync(new URL("../../UI/panel/woodmap.mjs",import.meta.url),"utf8").includes('{name:"Тик",preset:true,photo:0,grain:3,knots:1,knotSize:3,noise:5,wave:2,sharp:3,scale:1}'),"Teak default sharpness stays at 3 so the map is not white");
assert.ok(textureCard(slots.Game(),"Ясень"));
assert.deepEqual(buttons(slots.Game()).filter(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title&&!b.props.title.startsWith("Добавить")&&b.props.title!=="Убрать текстуру"&&b.props.title!=="Развернуть текстуру на 90°").slice(0,3).map(b=>b.props.title),["Мелкое","Дуб","Сосна"],"file textures come before the generator cards");
const texturePick=(function walk(n){return !n||typeof n!=="object"?null:String(n.props?.className||"").includes("pb-textureline")?n:(n.children||[]).map(walk).find(Boolean)})(slots.Game());
assert.equal(texturePick.children.at(-1).props.title,"Развернуть текстуру на 90°","texture turn sits at the right of the texture row");
assert.ok(!buttons(slots.Game()).some(b=>String(b.props.title||"").includes("Генератор")));
assert.ok(!JSON.stringify(slots.Game()).includes("Волокно"),"generator settings stay out of the deck section");
const hoverTexture=(name,left,width)=>{
 const card=textureCard(slots.Game(),name);
 const block={offsetWidth:320,getBoundingClientRect:()=>({left:0,width:320})};
 card.props.onMouseEnter({currentTarget:{offsetWidth:26,getBoundingClientRect:()=>({left,width}),closest:()=>block}});
};
{
 // The woods of the game are in the row only once the game has sent their pictures.
 const wharf=name=>buttons(slots.Game()).find(b=>b.props.title===name);
 assert.ok(!wharf("Причал 1")&&!wharf("Причал 2"),"no card without a picture");
 game.state.pictures={3:"data:image/png;base64,AAAA"};
 assert.ok(wharf("Причал 1")&&!wharf("Причал 2"),"one picture, one card");
 assert.ok(JSON.stringify(wharf("Причал 1")).includes("base64,AAAA"),"the card shows the picture of the game");
 wharf("Причал 1").props.onClick();
 assert.equal(game.events.at(-1),"pickTexture:deck:2");
 delete game.state.pictures;
 assert.ok(!wharf("Причал 1"));
 console.log("PASS the woods of the game");
}
hoverTexture("Мелкое",0,26);
assert.ok(JSON.stringify(slots.Game()).includes("pb-texturetip")&&JSON.stringify(slots.Game()).includes("woodFine.jpg"),"hovering a file texture shows the larger map");
assert.ok(!JSON.stringify(slots.Game()).includes("pb-texturetipgen"),"file texture hover keeps the full map size");
assert.ok(JSON.stringify(slots.Game()).includes("\"left\":\"-67rem\""),"the file hover map sits above the hovered button");
textureCard(slots.Game(),"Мелкое").props.onMouseLeave();
hoverTexture("Сосна",56,26);
assert.ok(!JSON.stringify(slots.Game()).includes("texPine.jpg"),"generator cards show the real map instead of the gray line picture");
if(JSON.stringify(slots.Game()).includes("pb-texturetip"))assert.ok(JSON.stringify(slots.Game()).includes("\"left\":\"26rem\""),"the generator hover map sits above the hovered button");
textureCard(slots.Game(),"Сосна").props.onMouseLeave();
textureCard(slots.Game(),"Мелкое").props.onClick();
assert.equal(game.events.at(-1),"pickTexture:deck:0");
game.state.style.textureSlot=0;game.state.style.texturePhoto=1;
textureCard(slots.Game(),"Ясень").props.onClick();
assert.equal(game.events.at(-1),"editTexture:deck:8");
game.state.textureEdit=8;game.state.style.textureSlot=8;game.state.style.texturePhoto=0;
assert.ok(JSON.stringify(slots.Game()).includes("Волокно"),"clicking a generator texture opens the third-column settings");
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Сбросить до дефолта"),"the open generator preset can reset to its default");
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Удалить текстуру"),"a ready generator preset has no delete icon");
buttons(slots.Game()).find(b=>b.props.title==="Сбросить до дефолта").props.onClick();
assert.equal(game.events.at(-1),"resetTexture:deck:8");
buttons(slots.Game()).find(b=>b.props.title==="Закрыть").props.onClick();
assert.equal(game.events.at(-1),"closeTexture");
game.state.textureEdit=-1;
game.state.style.textureSlot=2;game.state.style.texturePhoto=0;
buttons(slots.Game()).find(b=>b.props.title==="Добавить текстуру").props.onClick();
assert.equal(game.events.at(-1),"addTexture:deck");
{
 const before=game.state.textures;
 const builtins=Array.from({length:7},(_,i)=>({name:"Preset "+i,preset:true,photo:1}));
 const extra=Array.from({length:6},(_,i)=>({name:"Текстура "+(i+1),preset:false,photo:0}));
 const plusCount=()=>buttons(slots.Game()).filter(b=>b.props.title==="Добавить текстуру").length;
 const visible=plusCount();assert.ok(visible>0);
 game.state.textures=[...builtins,...extra];
 assert.equal(plusCount(),0);
 game.state.textures.splice(9,1);
 assert.equal(plusCount(),visible);
 game.state.textures=before;
 console.log("PASS texture library limit and restoring visible add buttons");
}
game.state.textureEdit=7;game.state.textures=[{name:"Мелкое",preset:true,photo:1},{name:"Дуб",preset:true,photo:2},{name:"Сосна",preset:true,photo:0},{name:"Дуб",preset:true,photo:0},{name:"Кедр",preset:true,photo:0},{name:"Тик",preset:true,photo:0},{name:"Ясень",preset:true,photo:0},{name:"Текстура 1",preset:false,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1}];
game.state.style.textureSlot=7;
const textureSlider=(node,field)=>node?.props?.field===field?node:node?.children?.map(n=>textureSlider(n,field)).find(Boolean);
const grainSlider=field=>textureSlider(slots.Game(),field);
{
 const input=n=>n?.tag==="input"&&n.props.title==="Название текстуры"?n:n?.children?.map(input).find(Boolean);
 for(const key of ["Enter","Escape"]){
   buttons(slots.Game()).find(b=>b.props.title==="Переименовать текстуру").props.onClick();
   const field=input(slots.Game()).props;
   const event={key,target:{value:" Берег: дуб "},stopPropagation(){},preventDefault(){}};
   const count=game.events.length;
   field.onKeyDown(event);field.onBlur(event);
   assert.deepEqual(game.events.slice(count),key==="Enter"?["renameTexture:7:Берег: дуб"]:[]);
 }
}
assert.equal(grainSlider("textureGrain").props.value,4);
assert.equal(grainSlider("textureKnots").props.value,5);
assert.equal(grainSlider("textureKnotSize").props.value,3);
 assert.ok(JSON.stringify(slots.Game()).includes("Сучки кол-во")&&JSON.stringify(slots.Game()).includes("Размер сучков"),"knot sliders name quantity and size");
assert.equal(grainSlider("textureNoise").props.value,3);
assert.equal(grainSlider("textureNoise").props.max,10);
assert.equal(grainSlider("textureWave").props.value,3);
assert.equal(grainSlider("textureSharp").props.value,3);
assert.equal(grainSlider("textureScale").props.value,1);
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Сбросить до дефолта"),"a custom texture has no reset-to-default icon");
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Удалить текстуру"),"custom texture settings have a delete icon beside close");
buttons(slots.Game()).find(b=>b.props.title==="Удалить текстуру").props.onClick();
assert.equal(game.events.at(-1),"dropTexture:deck:7");
assert.ok(JSON.stringify(slots.Game()).includes("Волокно"));
assert.ok(textureSlider(slots.Game(),"textureGrain")&&JSON.stringify(slots.Game()).includes("pb-texturegrid"),"generator sliders sit in the texture window");
{
 const openColumns=slots.Game().children[1].children[2].children.filter(Boolean);
 assert.equal(openColumns.length,3,"open generator uses the third settings column");
 assert.match(String(openColumns[2].props.className),/pb-texturewin/,"generator window sits in the third column");
 assert.ok(!JSON.stringify(openColumns[2]).includes("Высота настила"),"opening the texture hides the pier totals");
 assert.ok(JSON.stringify(openColumns[2]).includes("pb-texturemap"),"the texture window shows the resulting map below the settings");
 // The row whose texture is being set is a tab of the window. The other row stays plain.
 const edges=()=>JSON.stringify(slots.Game()).split("pb-textureedge").length-1,side=game.state.textureSide,edited=game.state.textureEdit;
 game.state.textureSide="deck";
 assert.equal(edges(),1,"the board textures and their window share one outline");
 assert.ok(JSON.stringify(slots.Game()).includes("pb-railframe")&&JSON.stringify(slots.Game()).includes("Текстура настила"),"the window has the outline and names the boards");
 game.state.textureSide="post";
 assert.equal(edges(),0,"the board row stays plain while the textures of the posts are being set");
 assert.ok(JSON.stringify(slots.Game()).includes("Текстура опор"),"the window names the posts");
 game.state.textureSide="deck";game.state.textureEdit=-1;
 assert.equal(edges(),0,"a closed window leaves the row plain");
 game.state.textureSide=side;game.state.textureEdit=edited;
 assert.ok(JSON.stringify(openColumns[2]).includes("data-scale"),"the texture map follows the generator scale");
 assert.ok(!buttons(slots.Game()).some(b=>["Увеличить","Уменьшить"].includes(b.props.title)),"the texture map has one size");
 // The same numbers stand in Tests/Program.cs: the panel shows the wood of the pier.
 assert.ok(Math.abs(warpKnotGrain(.31,.97,5,3)[1]-1.00617)<1e-4&&Math.abs(woodKnot(.31,1.02,5,6)-0.47554)<1e-4,"knots of the pier");
 assert.deepEqual(warpKnotGrain(.2,.2,0,3),[.2,.2],"no knots leave the grain sample in place");
 const [knotU,knotV]=knotCenter(2);
 const near=warpKnotGrain(knotU,knotV+.03,5,3)[1], far=warpKnotGrain(knotU,knotV+.28,5,3)[1];
 assert.ok(near<knotV+.03-.004,"grain beside a knot samples closer to the knot");
 assert.ok(Math.abs(far-(knotV+.28))<Math.abs(near-(knotV+.03)),"grain far from a knot stays straighter");
 const seamV=(knotV+.5)%1;
 const seamA=warpKnotGrain(knotU,seamV-.001,5,6)[1], seamB=warpKnotGrain(knotU,(seamV+.001)%1,5,6)[1];
 assert.ok(Math.abs(seamB-seamA)<.01,"large knots keep the grain continuous across the tile seam");
 const cells=slots.Game().children[1].children[2].children.filter(Boolean)[2].children.find(c=>c?.props?.className==="pb-texturegrid").children.filter(Boolean);
 assert.equal(cells.length,8,"seven regulators and the map fill the grid");
 assert.ok(cells[7].props.className.includes("pb-texturemap"),"the map takes the cell after the last regulator");
 // The color button belongs to the map: it sends nothing, so the pier keeps its color.
 const mapTint=()=>buttons(slots.Game()).find(b=>String(b.props.className||"").includes("pb-texturemaptint"));
 const sent=game.events.length;
 assert.ok(mapTint().props.className.includes("pb5-active"),"the map starts in the board color");
 mapTint().props.onClick();
 assert.ok(!mapTint().props.className.includes("pb5-active"),"the map drops the color");
 mapTint().props.onClick();
 assert.ok(mapTint().props.className.includes("pb5-active"),"the map takes the color back");
 assert.equal(game.events.length,sent,"the color of the map is not sent to the pier");
 assert.match(JSON.stringify(openColumns[1]),/Перила и скамейки/,"detailed view puts rails and furniture under Перила и скамейки");
 openMisc();
 assert.match(JSON.stringify(slots.Game().children[1].children[2].children.filter(Boolean)[1]),/Перила/,"rails stay in the second column while the generator is open");
 openDeck();
}
assert.ok(!buttons(slots.Game()).some(b=>String(b.props.title||"").startsWith("Волокно ")));
buttons(slots.Game()).find(b=>b.props.title==="Закрыть").props.onClick();
assert.equal(game.events.at(-1),"closeTexture");
game.state.textureEdit=-1;
assert.ok(JSON.stringify(slots.Game()).includes("Высота настила"),"closing the texture shows the pier totals again");
game.state.textureEdit=-1;
game.state.style.textureSlot=2;
openDeck();
assert.ok(!JSON.stringify(slots.Game()).includes("Применить цвет"),"there is no apply-color switch");
assert.ok(!String(buttons(slots.Game()).find(b=>b.props.title==="Убрать текстуру").props.className).includes("pb-muted"),"minus stays available while a custom texture remains");
buttons(slots.Game()).find(b=>b.props.title==="Убрать текстуру").props.onClick();
assert.equal(game.events.at(-1),"dropTexture:deck");
game.state.textures=game.state.textures.slice(0,7);game.state.style.textureSlot=2;
const deckKids=slots.Game();
assert.ok(JSON.stringify(deckKids).indexOf("Настил")<JSON.stringify(deckKids).indexOf("Добавить текстуру"));
assert.ok(textureCard(slots.Game(),"Сосна"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Текстура"),"texture is no longer its own accordion");
buttons(slots.Game()).find(b=>b.props.title==="Направляющие 45°").props.onClick();
assert.equal(game.events.at(-1),"angle45");
console.log("PASS texture cards, generator settings, map and knots");

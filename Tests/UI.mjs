import assert from "node:assert/strict";
import {inflateSync} from "node:zlib";
let state={},page=0,events=[];
const panelHooks=[];let panelHook=0;
const resetPanel=()=>{panelHooks.length=0;panelHook=0;};
const panelState=init=>{const i=panelHook++;if(panelHooks[i]===undefined)panelHooks[i]=typeof init==="function"?init():init;return [panelHooks[i],v=>{panelHooks[i]=typeof v==="function"?v(panelHooks[i]):v}];};
globalThis.window={React:{Component:class {},
 createElement:(tag,props,...children)=>({tag,props,children}),
 useState:panelState,
 useRef:value=>({current:value}),
 useEffect:()=>{}
},"cs2/api":{bindValue:()=>1,useValue:()=>JSON.stringify(state),trigger:(group,key,val)=>events.push(val)},"cs2/ui":{FloatingButton:"floating"}};
const mod=await import("../UI/PierBuilder.mjs");
const {knotCenter,warpKnotGrain,woodKnot}=await import("../UI/PierBuilderKnotGrain.mjs");
const slots={};
mod.default({append:(name,component)=>slots[name]=()=>{panelHook=0;return component().children[0].tag()}});
assert.equal(slots.GameTopLeft(),null);assert.equal(slots.Game(),null);
state={ready:true,active:true,count:0,style:{posts:true,tone:0,width:.3,rim:.3,gap:.01,thickness:.2,diameter:.3,spacing:5,color:1,rail:true,railHeight:1,openEntry:true,entryWidth:4,seating:1,seatSpacing:4}};
const buttons=n=>!n?.children?[]:[...(n.tag==="button"?[n]:[]),...n.children.flatMap(buttons)];
const openFold=title=>{
 const fold=buttons(slots.Game()).find(b=>b.props.title===title);
 if(fold&&!String(fold.props.className||"").includes("pb-foldopen"))fold.props.onClick();
};
const openMisc=()=>openFold("Перила и мебель");
const openDeck=()=>openFold("Настил и контур");
function click(label){const b=buttons(slots.Game()).find(x=>x.children.includes(label)||x.children.some(c=>c?.children?.includes(label)));assert.ok(b,label);b.props.onClick()}
const pierButton=slots.GameTopLeft();
(pierButton.props.onClick||pierButton.props.onSelect||pierButton.children[0].props.onSelect)();
openMisc();
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Деревянная скамейка · GardenBench03"));
assert.equal(slots.Game().children[1].children[2].children.length,3);
assert.ok(JSON.stringify(slots.Game()).includes("Высота настила")&&JSON.stringify(slots.Game()).includes("Скамейки / табуреты"),"the third column shows the pier totals");
click("Точки");state.drawing=false;click("Точки");buttons(slots.Game()).find(b=>b.props.title==="Табуреты").props.onClick();
Object.assign(state,{selected:2,area:40,height:4});click("Редактировать");
Object.assign(state,{selected:0,editing:true});click("Точки");state.editNodes=true;click("Точки");click("Применить");
assert.deepEqual(events,["toggle","nodes","nodes","seating:2","edit","nodes","nodes","finish"]);
openDeck();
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
openMisc();
assert.equal(buttons(slots.Game()).filter(b=>b.props.title==="Средняя перекладина"||b.props.title==="Балясины"||b.props.title==="V-образные"||b.props.title==="X-образные"||b.props.title==="Перила из префабов").map(b=>b.props.title).join("|"),"Средняя перекладина|Балясины|V-образные|X-образные|Перила из префабов");
assert.ok(JSON.stringify(slots.Game()).includes("pb-railprefab"),"prefab rails sit apart from the custom rail switches");
assert.ok(JSON.stringify(slots.Game()).includes("pb-railhead"),"rails and the type buttons share one row");
assert.ok(!JSON.stringify(slots.Game()).includes("Тип перил"),"the separate rail type heading is gone");
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Парковые перила"));
openDeck();
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Развернуть доски на 90°"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Направляющие 45°"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Дуб"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Кедр"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Берёза"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Новый стиль"));
assert.ok(JSON.stringify(slots.Game()).includes("Шаблоны пирсов"));
assert.ok(!JSON.stringify(slots.Game()).includes("\"Пирсы\""));
state.styles=Array.from({length:8},(_,i)=>({name:"Стиль "+i,color:1,color2:1,twoBoards:false}));
assert.ok(JSON.stringify(slots.Game()).includes("Прокрутка шаблонов"));
state.styles=[];
assert.ok(!JSON.stringify(slots.Game()).includes("Прокрутка шаблонов"));
assert.ok(JSON.stringify(slots.Game()).includes("Дорожка"));
state.contours=[{name:"Контур 1",on:true}];
assert.ok(JSON.stringify(slots.Game()).includes("Понтоны и контуры"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="1"));
assert.ok(!JSON.stringify(slots.Game()).includes("Контур 1"));
state.contours=[{name:"1",on:false},{name:"2",on:true}];
const partsButtons=buttons(slots.Game());
const trashButtons=partsButtons.filter(b=>b.props.className==="pb-contourtrash");
assert.equal(trashButtons.length,2);
assert.ok(!JSON.stringify(slots.Game()).includes("contourKind")&&!JSON.stringify(slots.Game()).includes("На сваях"),"no kind to choose until a contour can float");
partsButtons.find(b=>b.props.className==="pb-contour pb-contouron").props.onClick();
trashButtons[0].props.onClick();
assert.deepEqual(events.slice(-2),["contour:1","removeContour:0"]);
state.confirming=true;state.deleteContour=1;
assert.match(JSON.stringify(slots.Game()),/Удалить контур № 1/);
click("Отмена");assert.equal(events.at(-1),"cancelRemove");
state.confirming=false;state.deleteContour=0;
state.contours=[];
assert.ok(!JSON.stringify(slots.Game()).includes("\"Древесина\""));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Доска 1"));
assert.ok(JSON.stringify(slots.Game()).includes("Тон древесины"));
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
assert.ok(JSON.stringify(slots.Game()).includes("autoFocus"),"rename focuses the style name field");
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
const textureCard=(node,name)=>buttons(node).find(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title===name);
buttons(slots.Game()).find(b=>b.props.title==="Развернуть текстуру на 90°").props.onClick();
assert.equal(events.at(-1),"textureTurn");
assert.ok(textureCard(slots.Game(),"Мелкое"));
assert.ok(textureCard(slots.Game(),"Сосна"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Сбросить до дефолта"),"texture cards stay without a reset icon");
assert.ok(textureCard(slots.Game(),"Дуб"));
assert.ok(textureCard(slots.Game(),"Кедр"));
assert.ok(textureCard(slots.Game(),"Тик"));
assert.ok((await import("node:fs")).readFileSync(new URL("../UI/PierBuilder.mjs",import.meta.url),"utf8").includes('{name:"Тик",preset:true,photo:0,grain:3,knots:1,knotSize:3,noise:5,wave:2,sharp:3,scale:1}'),"Teak default sharpness stays at 3 so the map is not white");
assert.ok(textureCard(slots.Game(),"Ясень"));
assert.deepEqual(buttons(slots.Game()).filter(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title&&!b.props.title.startsWith("Добавить")&&b.props.title!=="Убрать текстуру"&&b.props.title!=="Развернуть текстуру на 90°").slice(0,3).map(b=>b.props.title),["Мелкое","Дуб","Сосна"],"file textures come before the generator cards");
const texturePick=(function walk(n){return !n||typeof n!=="object"?null:String(n.props?.className||"").includes("pb-texturepick")?n:(n.children||[]).map(walk).find(Boolean)})(slots.Game());
assert.equal(texturePick.children.at(-1).props.title,"Развернуть текстуру на 90°","texture turn sits at the right of the texture row");
assert.ok(!buttons(slots.Game()).some(b=>String(b.props.title||"").includes("Генератор")));
assert.ok(!JSON.stringify(slots.Game()).includes("Волокно"),"generator settings stay out of the deck section");
const hoverTexture=(name,left,width)=>{
 const card=textureCard(slots.Game(),name);
 const block={offsetWidth:320,getBoundingClientRect:()=>({left:0,width:320})};
 card.props.onMouseEnter({currentTarget:{offsetWidth:26,getBoundingClientRect:()=>({left,width}),closest:()=>block}});
};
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
assert.equal(events.at(-1),"pickTexture:deck:0");
state.style.textureSlot=0;state.style.texturePhoto=1;
textureCard(slots.Game(),"Ясень").props.onClick();
assert.equal(events.at(-1),"editTexture:deck:6");
state.textureEdit=6;state.style.textureSlot=6;state.style.texturePhoto=0;
assert.ok(JSON.stringify(slots.Game()).includes("Волокно"),"clicking a generator texture opens the third-column settings");
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Сбросить до дефолта"),"the open generator preset can reset to its default");
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Удалить текстуру"),"a ready generator preset has no delete icon");
buttons(slots.Game()).find(b=>b.props.title==="Сбросить до дефолта").props.onClick();
assert.equal(events.at(-1),"resetTexture:deck:6");
buttons(slots.Game()).find(b=>b.props.title==="Закрыть").props.onClick();
assert.equal(events.at(-1),"closeTexture");
state.textureEdit=-1;
state.style.textureSlot=2;state.style.texturePhoto=0;
buttons(slots.Game()).find(b=>b.props.title==="Добавить текстуру").props.onClick();
assert.equal(events.at(-1),"addTexture:deck");
{
 const before=state.textures;
 const builtins=Array.from({length:7},(_,i)=>({name:"Preset "+i,preset:true,photo:1}));
 const extra=Array.from({length:6},(_,i)=>({name:"Текстура "+(i+1),preset:false,photo:0}));
 const plusCount=()=>buttons(slots.Game()).filter(b=>b.props.title==="Добавить текстуру").length;
 const visible=plusCount();assert.ok(visible>0);
 state.textures=[...builtins,...extra];
 assert.equal(plusCount(),0);
 state.textures.splice(9,1);
 assert.equal(plusCount(),visible);
 state.textures=before;
 console.log("PASS texture library limit and restoring visible add buttons");
}
state.textureEdit=7;state.textures=[{name:"Мелкое",preset:true,photo:1},{name:"Дуб",preset:true,photo:2},{name:"Сосна",preset:true,photo:0},{name:"Дуб",preset:true,photo:0},{name:"Кедр",preset:true,photo:0},{name:"Тик",preset:true,photo:0},{name:"Ясень",preset:true,photo:0},{name:"Текстура 1",preset:false,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1}];
state.style.textureSlot=7;
const textureSlider=(node,field)=>node?.props?.field===field?node:node?.children?.map(n=>textureSlider(n,field)).find(Boolean);
const grainSlider=field=>textureSlider(slots.Game(),field);
page=0;resetPanel();
{
 const input=n=>n?.tag==="input"&&n.props.title==="Название текстуры"?n:n?.children?.map(input).find(Boolean);
 for(const key of ["Enter","Escape"]){
   buttons(slots.Game()).find(b=>b.props.title==="Переименовать текстуру").props.onClick();
   const field=input(slots.Game()).props;
   const event={key,target:{value:" Берег: дуб "},stopPropagation(){},preventDefault(){}};
   const count=events.length;
   field.onKeyDown(event);field.onBlur(event);
   assert.deepEqual(events.slice(count),key==="Enter"?["renameTexture:7:Берег: дуб"]:[]);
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
assert.equal(events.at(-1),"dropTexture:deck:7");
assert.ok(JSON.stringify(slots.Game()).includes("Волокно"));
assert.ok(textureSlider(slots.Game(),"textureGrain")&&JSON.stringify(slots.Game()).includes("pb-texturegrid"),"generator sliders sit in the texture window");
{
 const openColumns=slots.Game().children[1].children[2].children.filter(Boolean);
 assert.equal(openColumns.length,3,"open generator uses the third settings column");
 assert.match(String(openColumns[2].props.className),/pb-texturewin/,"generator window sits in the third column");
 assert.ok(!JSON.stringify(openColumns[2]).includes("Высота настила"),"opening the texture hides the pier totals");
 assert.ok(JSON.stringify(openColumns[2]).includes("pb-texturemap"),"the texture window shows the resulting map below the settings");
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
 const sent=events.length;
 assert.ok(mapTint().props.className.includes("pb5-active"),"the map starts in the board color");
 mapTint().props.onClick();
 assert.ok(!mapTint().props.className.includes("pb5-active"),"the map drops the color");
 mapTint().props.onClick();
 assert.ok(mapTint().props.className.includes("pb5-active"),"the map takes the color back");
 assert.equal(events.length,sent,"the color of the map is not sent to the pier");
 assert.match(JSON.stringify(openColumns[1]),/Перила и мебель/,"detailed view puts rails and furniture under Перила и мебель");
 openMisc();
 assert.match(JSON.stringify(slots.Game().children[1].children[2].children.filter(Boolean)[1]),/Перила/,"rails stay in the second column while the generator is open");
 openDeck();
}
assert.ok(!buttons(slots.Game()).some(b=>String(b.props.title||"").startsWith("Волокно ")));
buttons(slots.Game()).find(b=>b.props.title==="Закрыть").props.onClick();
assert.equal(events.at(-1),"closeTexture");
state.textureEdit=-1;
assert.ok(JSON.stringify(slots.Game()).includes("Высота настила"),"closing the texture shows the pier totals again");
state.textureEdit=-1;
state.style.textureSlot=2;
openDeck();
assert.ok(!JSON.stringify(slots.Game()).includes("Применить цвет"),"there is no apply-color switch");
assert.ok(!String(buttons(slots.Game()).find(b=>b.props.title==="Убрать текстуру").props.className).includes("pb-muted"),"minus stays available while a custom texture remains");
buttons(slots.Game()).find(b=>b.props.title==="Убрать текстуру").props.onClick();
assert.equal(events.at(-1),"dropTexture:deck");
state.textures=state.textures.slice(0,7);state.style.textureSlot=2;
const deckKids=slots.Game();
assert.ok(JSON.stringify(deckKids).indexOf("Настил")<JSON.stringify(deckKids).indexOf("Добавить текстуру"));
assert.ok(textureCard(slots.Game(),"Сосна"));
assert.ok(!buttons(slots.Game()).some(b=>b.props.title==="Текстура"),"texture is no longer its own accordion");
buttons(slots.Game()).find(b=>b.props.title==="Направляющие 45°").props.onClick();
assert.equal(events.at(-1),"angle45");
openMisc();
const customRailButton=buttons(slots.Game()).find(b=>b.props.title==="Средняя перекладина");
assert.ok(customRailButton.children.some(child=>child?.props?.src?.includes("railMid.svg")));
customRailButton.props.onClick();
assert.equal(events.at(-1),"railBar");
state.style.railFence="custom";state.style.railParts=true;state.style.railBar=true;state.style.railBaluster=false;state.style.railV=false;state.style.railCross=false;
assert.ok(JSON.stringify(slots.Game()).includes("Высота перил"));
assert.ok(JSON.stringify(slots.Game()).includes("Шаг стоек"));
const postStepSlider=(()=>{const walk=n=>!n?null:n.props?.field==="railStep"?n:(n.children||[]).map(walk).find(Boolean);return walk(slots.Game());})();
assert.equal(postStepSlider?.props?.min,.8,"post step starts at 0.8 m");
assert.equal(postStepSlider?.props?.max,3,"post step ends at 3 m");
assert.equal(postStepSlider?.props?.step,.1,"post step moves by 0.1 m");
assert.ok(!JSON.stringify(slots.Game()).includes("Парковые перила"),"custom rails do not show a prefab name");
state.style.railFence="custom";state.style.railParts=true;state.style.railBar=false;state.style.railBaluster=true;state.style.railV=false;state.style.railCross=false;state.style.railStep=.25;state.style.railPostStep=2.2;
assert.ok(JSON.stringify(slots.Game()).includes("Шаг штакет"));
assert.ok(JSON.stringify(slots.Game()).includes("Шаг стоек"),"balusters also show the post step");
const balusterPostSlider=(()=>{const walk=n=>!n?null:n.props?.field==="railPostStep"?n:(n.children||[]).map(walk).find(Boolean);return walk(slots.Game());})();
assert.equal(balusterPostSlider?.props?.min,.8,"baluster post step starts at 0.8 m");
assert.equal(balusterPostSlider?.props?.max,3,"baluster post step ends at 3 m");
const railStepSlider=(()=>{const walk=n=>!n?null:n.props?.field==="railStep"?n:(n.children||[]).map(walk).find(Boolean);return walk(slots.Game());})();
assert.equal(railStepSlider?.props?.min,.20,"baluster step starts at 20 cm");
assert.equal(railStepSlider?.props?.max,.50,"baluster step ends at 50 cm");
assert.equal(railStepSlider?.props?.step,.05,"baluster step moves by 5 cm");
assert.ok(JSON.stringify(slots.Game()).includes("Высота перил"));
state.style.railFence="FenceCityParkHigh01";
assert.ok(!JSON.stringify(slots.Game()).includes("pb-railmap"),"prefab rails hide the custom rail preview");
assert.ok(!JSON.stringify(slots.Game()).includes("Парковые перила"),"prefab rails leave the selected name off the panel");
assert.ok(!JSON.stringify(slots.Game()).includes("\"pb-railname\""),"the prefab name row is gone");
assert.ok(!JSON.stringify(slots.Game()).includes("Высота перил"),"prefab rails hide the custom height");
assert.ok(!JSON.stringify(slots.Game()).includes("Шаг стоек"),"prefab rails hide the custom step");
assert.ok(JSON.stringify(slots.Game()).includes("Цвет перил"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Как в игре"&&b.children.some(c=>c?.props?.src?.endsWith("/crosshair.svg"))&&!b.children.includes("Как в игре")));
buttons(slots.Game()).find(b=>b.props.title==="Цвет перил: Кедр").props.onClick();
assert.equal(events.at(-1),"railColor:6");
buttons(slots.Game()).find(b=>b.props.title==="Как в игре").props.onClick();
assert.equal(events.at(-1),"railColor:-1");
state.style.railFence="FenceResidentialLow01";
assert.ok(!JSON.stringify(slots.Game()).includes("Цвет перил"));
state.style.railFence="custom";
assert.ok(JSON.stringify(slots.Game()).includes("pb-railmap"),"custom rails draw a side preview in the totals column");
state.style.railColor=6;state.style.railColorSet=true;
assert.ok(JSON.stringify(slots.Game()).includes("\"data-color\":\"#c56a3c\""),"the rail preview uses the selected rail color");
state.style.railColorSet=false;
assert.ok(!JSON.stringify(slots.Game()).includes("Цвет перил"));
state.style.railFence="custom";state.style.railParts=true;state.style.railBaluster=true;
assert.ok(JSON.stringify(slots.Game()).includes("pb-railmap"),"custom balusters draw the same rail preview");
state.style.railFence="custom";state.style.railParts=true;state.style.railBar=true;state.style.railBaluster=false;state.style.railV=true;state.style.railCross=false;state.style.railStep=2;
assert.ok(JSON.stringify(slots.Game()).includes("pb-railmap"),"custom diagonals draw the same rail preview");
assert.ok(JSON.stringify(slots.Game()).includes("Шаг стоек"),"custom diagonals keep the post step");
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="V-образные"&&String(b.props.className).includes("pb5-active")),"V can stay on with the middle rail");
buttons(slots.Game()).find(b=>b.props.title==="X-образные").props.onClick();
assert.equal(events.at(-1),"railCross");
state.style.railCross=true;
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="X-образные"&&String(b.props.className).includes("pb5-active")),"X can turn on beside V");
buttons(slots.Game()).find(b=>b.props.title==="Балясины").props.onClick();
assert.equal(events.at(-1),"railBaluster");
state.style.rail=false;
assert.ok(!JSON.stringify(slots.Game()).includes("pb-railmap"),"rails off hide the custom rail preview");
state.style.rail=true;
state.style.railFence="FenceCityParkHigh01";
buttons(slots.Game()).find(b=>b.props.title==="Балясины").props.onClick();
assert.equal(events.at(-1),"railBaluster");
buttons(slots.Game()).find(b=>b.props.title==="Перила из префабов").props.onClick();
assert.equal(events.at(-1),"railType:FenceCityParkHigh01");
{
 const rails=[], refs=[];let rh=0;
 window.React.useState=init=>{const i=rh++;if(rails[i]===undefined)rails[i]=typeof init==="function"?init():init;return [rails[i],v=>{rails[i]=typeof v==="function"?v(rails[i]):v}];};
 window.React.useRef=init=>{const i=rh++;if(refs[i]===undefined)refs[i]={current:init};return refs[i];};
 window.React.useEffect=()=>{};
 const renderRails=()=>{rh=0;return slots.Game();};
 const findRail=(n,pred)=>!n?null:pred(n)?n:(n.children||[]).map(c=>findRail(c,pred)).find(Boolean);
 buttons(renderRails()).find(b=>b.props.title==="Перила и мебель").props.onClick();
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-railwin"),"rail window closed");
 buttons(renderRails()).find(b=>b.props.title==="Перила из префабов").props.onClick();
 assert.ok(findRail(renderRails(),n=>String(n.props?.className||"").includes("pb-railwin")),"rail window");
 assert.ok(!JSON.stringify(renderRails()).includes("Высота настила"),"prefab rails hide the totals");
 assert.ok(JSON.stringify(renderRails()).includes("Перила"),"rail column keeps the heading");
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Закрыть"&&b.children.some(c=>c?.props?.src?.endsWith("/close.svg"))));
 assert.ok(!buttons(renderRails()).some(b=>b.children.includes("×")));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Закрыть панель"&&b.children.some(c=>c?.props?.src?.endsWith("/close.svg"))));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 const filter=()=>findRail(renderRails(),n=>n.props?.className==="pb-filter");
 assert.ok(filter(),"rail filter");
 assert.ok(findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"rail scroll");
 filter().props.onChange({target:{value:"кастом"}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Средняя перекладина"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Балясины"));
 assert.ok(!buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 filter().props.onChange({target:{value:"штак"}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Штакетник"));
 assert.ok(!buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Средняя перекладина"));
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"short rail list");
 assert.equal(findRail(renderRails(),n=>n.props?.className==="pb-fences").props.style.height,"36rem");
 filter().props.onChange({target:{value:""}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 buttons(renderRails()).find(b=>b.props.title==="Штакетник").props.onClick();
 assert.equal(events.at(-1),"railType:FenceResidentialLow01");
 buttons(renderRails()).find(b=>b.props.title==="Закрыть").props.onClick();
 assert.ok(!findRail(renderRails(),n=>String(n.props?.className||"").includes("pb-railwin")),"rail window closed by cross");
 assert.ok(JSON.stringify(renderRails()).includes("Высота настила"),"closing the rail column returns the totals");
 window.React.useState=panelState;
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
assert.deepEqual(mod.tileSteps,[0,1,2,4,5,10,15,20,25,50,100,125,150,175,200,250,300]);
assert.equal(mod.sliderStep(20,20,300,mod.tileSteps),0);
assert.equal(mod.sliderStep(320,20,300,mod.tileSteps),300);
assert.equal(mod.sliderStep(170,20,300,mod.tileSteps),25);
assert.equal(mod.nearestStep(mod.tileSteps,50),50);
assert.equal(mod.nearestStep(mod.tileSteps,30),25);
console.log("PASS slider limits, steps, neutral tone");
page=0;resetPanel();state={ready:true,active:true,style:{gap:.01}};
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
state.pathMode=true;state.placing=false;state.pathWidth=3.9;
assert.match(JSON.stringify(slots.Game()),/Ширина/);
assert.ok(JSON.stringify(slots.Game()).includes("pb-pathwidth"));
const modeButtons=buttons(slots.Game()).filter(b=>["Точки","Дорожка","Входы"].includes(b.children.find(c=>typeof c==="string")));
assert.deepEqual(modeButtons.map(b=>b.children.find(c=>typeof c==="string")),["Точки","Дорожка","Входы"],"points, path and entrances stay in one switch group");
state.placing=true;
assert.ok(buttons(slots.Game()).find(b=>b.children.includes("Входы")).props.className.includes("pb5-active"));
assert.ok(!buttons(slots.Game()).find(b=>b.children.includes("Дорожка")).props.className.includes("pb5-active"),"entrances cancel the path button");
state.placing=false;state.pathMode=false;
console.log("PASS attach existing surface once, path tool");

state={ready:true,active:true,count:4,price:7120,upkeep:450,attraction:2,attractionSuggested:1,attractionMin:1,attractionMax:2,leisure:3,leisureSuggested:1,leisureMin:1,leisureMax:4,wellbeing:8,wellbeingSuggested:8,wellbeingMin:8,wellbeingMax:10,coverage:950,coverageSuggested:950,coverageMin:700,coverageMax:1200,capacity:300,capacitySuggested:300,capacityMin:200,capacityMax:400,due:1320,style:{walking:true,park:true,attraction:2,leisure:3}};
const content=n=>typeof n==="number"?String(n):typeof n==="string"?n:n?.children?.map(content).join(" ")||"";
const find=(n,pred)=>!n?null:pred(n)?n:(n.children||[]).map(c=>find(c,pred)).find(Boolean);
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
buttons(slots.Game()).find(b=>content(b).trim().startsWith("Парк")&&String(b.props.className).includes("pb-switchrow")).props.onClick();
assert.equal(events.at(-1),"park");
state.style.park=false;
assert.ok(content(slots.Game()).includes("Тропинка"));
assert.ok(!content(slots.Game()).includes("Туризм"),"park off hides the pier indicators");
assert.ok(!content(slots.Game()).includes("Отдых"));
assert.ok(!content(slots.Game()).includes("Благополучие"));
assert.ok(!content(slots.Game()).includes("Охват"));
assert.ok(!content(slots.Game()).includes("Вместимость"));
assert.ok(!content(slots.Game()).includes("Парковая зона"));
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
state.confirming=false;state.selected=0;state.editing=true;
click("Сброс стиля");assert.equal(events.at(-1),"reset");
state.confirming=true;state.confirmReset=true;
assert.match(JSON.stringify(slots.Game()),/Сбросить стиль/);
assert.ok(!JSON.stringify(slots.Game()).includes("Удалить пирс"));
click("Отмена");click("Сбросить");
assert.deepEqual(events.slice(-2),["cancelRemove","confirm"]);
state.confirming=false;state.confirmReset=false;
state={ready:true,active:true,count:4,placing:true,style:{seating:3}};
window.React.useState=panelState;
resetPanel();
openMisc();
click("Входы");assert.equal(events.at(-1),"entrance");
for(const title of ["Деревянная скамейка · GardenBench03","Табуреты"])assert.ok(buttons(slots.Game()).find(b=>b.props.title===title).props.className.includes("pb5-active"));
assert.match(content(slots.Game()),/Случайный спавн/);
state.style.randomSeats=true;state.style.skipChance=40;
assert.match(content(slots.Game()),/Шанс пропуска/);
assert.equal(find(slots.Game(),n=>n.props?.field==="skipChance")?.props?.step,5,"skip chance moves by 5 percent");
assert.equal(find(slots.Game(),n=>n.props?.field==="skipChance")?.props?.value,40,"the skip chance slider shows the saved percent");
window.React.useState=panelState;
resetPanel();
buttons(slots.Game()).find(b=>b.props.title==="Опоры и подкосы").props.onClick();
assert.match(content(slots.Game()),/Высота подкосов/);
assert.ok(!JSON.stringify(slots.Game()).includes("Тон древесины"),"opening supports closes the deck section");
console.log("PASS deletion confirmation, style reset confirmation, entrances, both seat buttons, brace settings");

state.liftStep=25;state.liftCm=-75;
assert.match(content(slots.Game()),/-0,75 м/);
buttons(slots.Game()).find(b=>b.props.className.includes("pb-liftstep")).props.onClick();
assert.equal(events.at(-1),"liftStep");
console.log("PASS elevation offset and step button");

if(!content(slots.Game()).includes("Высота подкосов"))
 buttons(slots.Game()).find(b=>b.props.title==="Опоры и подкосы").props.onClick();
const columns=slots.Game().children[1].children[2].children.filter(Boolean);
assert.equal(columns.length,3,"the third column stays for the pier totals");
assert.ok(content(columns[2]).includes("Сваи")&&content(columns[2]).includes("Высота настила"),"the totals column lists height and piles");
assert.match(content(columns[1]),/Высота подкосов/);
assert.match(content(columns[1]),/Перила и мебель/);
assert.doesNotMatch(content(columns[1]),/Мебель/,"closed Перила и мебель hides furniture");
openMisc();
assert.match(content(slots.Game().children[1].children[2].children.filter(Boolean)[1]),/Мебель/,"furniture moved into the second column");

for(const grid of [false,true]){
 state.grid=grid;
 const toggles=buttons(slots.Game()).filter(b=>b.children.includes("Шаг длины"));
 assert.equal(toggles.length,1);
 assert.equal(toggles[0].props.className.includes("pb5-active"),grid);
 assert.ok(content(toggles[0]).includes("Шаг длины"));
 assert.doesNotMatch(content(toggles[0]),/Вкл|Выкл/);
 toggles[0].props.onClick();assert.equal(events.at(-1),"grid");
}
state.grid=true;state.lengthStep=1;
const lengthStepBtn=buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-lengthstep"));
assert.ok(lengthStepBtn);
assert.ok(content(lengthStepBtn).includes("1 м"));
assert.equal(lengthStepBtn.props.title,"Шаг длины 1 м · нажмите для смены");
lengthStepBtn.props.onClick();assert.equal(events.at(-1),"lengthStep:2");
state.lengthStep=6;
const lengthStepMax=buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-lengthstep"));
assert.ok(content(lengthStepMax).includes("6 м"));
lengthStepMax.props.onClick();assert.equal(events.at(-1),"lengthStep:1");

state.style.seating=15;
openMisc();
const seats=buttons(slots.Game()).filter(b=>b.props.title?.includes("GardenBench"));
assert.equal(seats.length,3);
for(const b of seats){assert.ok(b.props.className.includes("pb5-active"));b.props.onClick()}
assert.deepEqual(events.slice(-3),["seating:1","seating:4","seating:8"]);
{
 const css=readFileSync(new URL("../UI/PierBuilder.css",import.meta.url),"utf8");
 assert.ok(!css.includes("height:520rem"),"panel blocks must size to content");
 assert.ok(css.includes(".pb-block { height:auto;"),"panel blocks must size to content");
 assert.ok(!css.includes(".pb-bottom { position:absolute;"),"park card footer must follow the stats");
 assert.ok(css.includes(".pb-railwin {"),"prefab rails open in the third column");
 assert.ok(!css.includes("position:fixed"),"prefab rails no longer float over the panel");
 assert.ok(css.includes(".pb-summary,.pb-texturewin,.pb-railwin { width:354rem; }"),"the rail column keeps the third-column width");
 assert.ok(css.includes(".pb-contourwrap { position:relative; width:48rem; height:48rem;"),"contour thumbnails are half-size squares");
 assert.ok(css.includes(".pb-contouron .pb-styleshade,.pb-contouron:hover .pb-styleshade { top:2rem; right:2rem; bottom:2rem; left:2rem; height:auto;"),"selected contour blue fills the button inside the border");
 assert.ok(css.includes(".pb-texturescale { width:78rem; }"),"scale button keeps a fixed width");
 assert.ok(css.includes(".pb-texturegrid { display:flex; flex-direction:row; flex-wrap:wrap;"),"detailed generator sliders use two columns");
 assert.ok(css.includes(".pb-texturegrid > .pb-muted,.pb-texturegrid > .pb-enabled,.pb-texturegrid > .pb-setting { width:156rem;"),"each generator slider keeps half the texture column");
 assert.ok(!css.includes("display:grid"),"the game panel does not use CSS grid");
 assert.ok(css.includes(".pb-summary,.pb-texturewin,.pb-railwin { width:354rem; }"),"the third column keeps one width for totals, texture settings and prefab rails");
 assert.ok(css.includes(".pb-texturegrid .pb-setting { flex-direction:column; align-items:stretch; justify-content:center; height:42rem;"),"generator regulators are low");
 assert.ok(css.includes(".pb-texturemap { position:relative; width:156rem; height:42rem;")&&css.includes(".pb-texturemap > img { display:block; width:156rem; height:156rem; }"),"the map is as large as a regulator and is cut, not squeezed");
 assert.ok(css.includes(".pb-texturemaptint img { margin:0!important; }"),"the color button centers its icon");
 assert.ok(css.includes(".pb-texturemaptint { position:absolute; top:4rem; right:4rem; width:22rem; height:20rem;"),"the color button sits in the corner of the map");
 assert.ok(css.includes(".pb-texturetip { position:absolute; left:0; bottom:100%; margin-bottom:4rem;"),"the hover map sits above the texture row");
 assert.ok(!/\.pb-textureblock \{[^}]*gap:/.test(css),"the hover map adds no gap under the texture row");
 assert.ok(css.includes(".pb-texturetipgen img { width:74rem; height:74rem;"),"generator hover map is half the file texture map");
 assert.ok(!css.includes("width:11rem; height:11rem;"),"generator card maps fill the button");
 assert.ok(css.includes(".pb-texturepic img { width:22rem; height:22rem;"),"texture cards keep the full button picture");
 assert.ok(css.includes(".pb-railmap { margin-top:8rem; width:118rem;")&&css.includes(".pb-railmap img { display:block; width:118rem; height:74rem;"),"the rail preview is one third of the totals column");
 assert.ok(css.includes("linear-gradient(180deg,#9aafc0,#6a8296)"),"the rail preview background is a blue-gray gradient");
 assert.ok(css.includes(".pb-railtintbtn { width:26rem; height:26rem;"),"compact rail color is one icon beside the prefab name");
 assert.ok(!css.includes(".pb-railwin pb-texturewin"),"generator window is no longer a floating rail overlay");
 assert.ok(css.includes(".pb-foldhead { display:flex;")&&css.includes("width:100%; min-height:28rem; cursor:pointer;"),"accordion header is clickable across its full width");
 assert.ok(css.includes(".pb-foldhead:hover { background-color:#1a2530; }"),"accordion header darkens slightly on hover");
 assert.ok(css.includes(".pb-fold { display:flex;")&&css.includes("flex:1 1 auto;"),"accordion title fills the header beside the turn button");
 assert.ok(css.includes(".pb-texturerow .pb-boardturn { margin:0 0 0 auto; }"),"texture turn stays on the right of the texture row");
 assert.ok(css.includes(".pb-costs { width:312rem;"),"park card fits the zone hint and aligned sliders");
 assert.ok(css.includes(".pb-statrain { display:flex;")&&css.includes("flex-wrap:wrap;"),"compact park indicators wrap as a train");
 assert.ok(css.includes(".pb-statrain > .pb-stat { margin:0; position:static; }"),"train tips span the indicator row");
 assert.ok(!css.includes(".pb-zonestat > div:first-child"),"park zone label matches the other indicator labels");
 assert.ok(css.includes(".pb-statrow > div:first-child { width:96rem;"),"indicator labels share one column");
 console.log("PASS panel height follows content");
}

const zoneControl=(node,k)=>node?.props?.field===k?node:node?.children?.map(n=>zoneControl(n,k)).find(Boolean);
state={ready:true,active:true,count:4,style:{park:true}};
assert.equal(zoneControl(slots.Game(),"walkWidth").props.value,5);
assert.equal(zoneControl(slots.Game(),"tileSize").props.value,50);
assert.deepEqual(zoneControl(slots.Game(),"tileSize").props.steps,mod.tileSteps);
assert.ok(JSON.stringify(slots.Game()).includes("Парковая зона"));
assert.ok(!JSON.stringify(slots.Game()).includes("Сторона плитки"));
const costs=find(slots.Game(),n=>n.props?.className==="pb-block pb-costs");
assert.ok(zoneControl(costs,"tileSize"),"park zone width sits with the pier indicators");
assert.ok(!zoneControl(find(slots.Game(),n=>n.props?.className==="pb-block pb-controls"),"tileSize"),"park zone width left the drawing controls");
state.style.park=false;
assert.ok(!zoneControl(slots.Game(),"tileSize"));
assert.ok(zoneControl(slots.Game(),"walkWidth"));
const drawControls=find(slots.Game(),n=>n.props?.className==="pb-block pb-controls");
assert.ok(zoneControl(drawControls,"entryWidth"),"entrance width sits beside the passage width");
assert.ok(JSON.stringify(drawControls).includes("/walk.svg")&&content(drawControls).includes("Ширина прохода"),"detailed passage width shows the compact walk icon");
assert.ok(JSON.stringify(drawControls).includes("/entryWidth.svg")&&content(drawControls).includes("Ширина входа"),"detailed entrance width shows the compact entry icon");
assert.ok(!zoneControl(find(slots.Game(),n=>n.props?.className==="pb-block pb-settings"),"entryWidth"),"entrance width left the settings column");
assert.ok(!JSON.stringify(slots.Game()).includes("Соедините вход с тротуаром"));
assert.ok(!JSON.stringify(slots.Game()).includes("Для пирса нужна тропинка"));
assert.ok(!JSON.stringify(slots.Game()).includes("Для расчёта поставьте три точки"));
console.log("PASS walking width and park-only tile size");
state={ready:true,active:true,editing:true,style:{variation:true,randomShades:false}};
window.React.useState=x=>[x,()=>{}];
assert.match(content(slots.Game()),/Оттенки досок/);
assert.match(content(slots.Game()),/Случайный порядок/);
const shadeRow=find(slots.Game(),n=>n.props?.className==="pb-frame pb-shaderow");
assert.ok(shadeRow,"shade row");
assert.ok(content(shadeRow).includes("Оттенки досок")&&content(shadeRow).includes("Случайный порядок"));
assert.equal(shadeRow.children.filter(n=>n?.tag==="button"||n?.props?.className==="pb-enabled"||n?.props?.className==="pb-muted").length,2);
buttons(slots.Game()).find(b=>content(b).includes("Случайный порядок")).props.onClick();
assert.equal(events.at(-1),"randomShades");
state.style.variation=false;
assert.ok(find(slots.Game(),n=>n.props?.className==="pb-muted"&&content(n).includes("Случайный порядок")));
console.log("PASS random shade order sits beside the shade switch");
state={ready:true,active:true,editing:true,style:{park:true,rim:.8,width:.85,gap:.04,thickness:.18,tone:-30,walkWidth:5,tileSize:50,posts:true,braces:true,spacing:5,diameter:.34,braceHeight:2.4,rail:true,railFence:"custom",railHeight:1.05,railStep:2,openEntry:true,entryWidth:4,seating:1,randomSeats:true,seatSpacing:5,skipChance:25}};
{
 const hooks=[];let hook=0;
 window.React.useState=init=>{const i=hook++;if(hooks[i]===undefined)hooks[i]=typeof init==="function"?init():init;return [hooks[i],v=>{hooks[i]=typeof v==="function"?v(hooks[i]):v}];};
 window.React.useRef=init=>({current:init});
 window.React.useEffect=()=>{};
 const render=()=>{hook=0;return slots.Game();};
 const view=()=>buttons(render()).find(b=>b.props.className?.includes("pb-view"));
 assert.equal(view().props.title,"Компактно");
 assert.ok(view().children.some(c=>c?.props?.src?.endsWith("/viewDetail.svg")));
 assert.ok(!String(view().props.className).includes("pb5-active"),"detailed view keeps the gray view button");
 const toolbar=find(render(),n=>n.props?.className==="pb-toolbar");
 const toolLeft=toolbar.children.find(n=>n?.props?.className==="pb-toolleft");
 assert.equal(toolLeft?.children?.[0]?.children?.some(n=>n?.props?.className?.includes?.("pb-view")),false,"view button stays outside the title strip");
 assert.ok(toolLeft?.children?.some(n=>n?.props?.className==="pb-strip pb-viewstrip"&&n.children?.some?.(b=>b?.props?.className?.includes?.("pb-view"))),"view button sits after the lift controls");
 const toolRight=toolbar.children.find(n=>n?.props?.className==="pb-toolright");
 assert.equal(toolRight?.children?.some(n=>n?.props?.className?.includes?.("pb-view")),false,"view button left the reset strip");
 assert.ok(zoneControl(render(),"width"));
 assert.ok(zoneControl(render(),"walkWidth"));
 assert.ok(zoneControl(render(),"width"),"detailed view starts with the deck section open");
 const textureCard=name=>buttons(render()).find(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title===name);
 assert.ok(textureCard("Сосна"),"the deck section starts open with its texture cards");
 assert.ok(!zoneControl(render(),"spacing"),"the supports section starts closed");
 const folds=()=>buttons(render()).filter(b=>String(b.props?.className||"").includes("pb-fold"));
 assert.deepEqual(folds().map(b=>b.props.title),["Настил и контур","Опоры и подкосы","Перила и мебель"],"detailed view folds the deck sections");
 assert.ok(!buttons(render()).some(b=>b.props.title==="Средняя перекладина"),"Перила и мебель starts closed");
 folds().find(b=>b.props.title==="Перила и мебель").props.onClick();
 assert.ok(buttons(render()).some(b=>b.props.title==="Средняя перекладина"),"opening Перила и мебель shows the rails");
 assert.ok(!textureCard("Сосна"),"opening Перила и мебель closes the deck section");
 folds().find(b=>b.props.title==="Настил и контур").props.onClick();
 assert.ok(!zoneControl(render(),"textureGrain"),"generator sliders stay in the texture window");
 buttons(render()).find(b=>b.props.title==="Развернуть текстуру на 90°").props.onClick();
 assert.equal(events.at(-1),"textureTurn");
 assert.ok(textureCard("Сосна"),"the texture turn button leaves the deck section open");
 folds().find(b=>b.props.title==="Опоры и подкосы").props.onClick();
 assert.ok(zoneControl(render(),"spacing"),"opening supports shows the pile controls");
 assert.ok(textureCard("Сосна"),"opening supports shows the support texture cards");
 assert.ok(buttons(render()).some(b=>b.props.title==="Развернуть текстуру опор на 90°"),"supports have their own texture turn");
 assert.ok(!buttons(render()).some(b=>b.props.title==="Развернуть текстуру на 90°"),"opening supports closes the deck texture turn");
 assert.equal(buttons(render()).filter(b=>b.props.title==="Добавить текстуру").length,1,"supports keep one texture row");
 const supportPick=find(render(),n=>String(n.props?.className||"").includes("pb-texturepick"));
 assert.equal(supportPick.children.at(-1).props.title,"Развернуть текстуру опор на 90°","support texture turn sits at the right of the support row");
 textureCard("Ясень").props.onClick();
 assert.equal(events.at(-1),"editTexture:post:6");
 state.textureEdit=-1;
 buttons(render()).find(b=>b.props.title==="Развернуть текстуру опор на 90°").props.onClick();
 assert.equal(events.at(-1),"postTextureTurn");
 state.style.textureSlot=2;state.style.postTextureSlot=6;
 folds().find(b=>b.props.title==="Настил и контур").props.onClick();
 assert.ok(String(textureCard("Сосна").props.className).includes("pb5-active"),"choosing a support texture leaves the deck texture");
 assert.ok(!String(textureCard("Ясень").props.className).includes("pb5-active"),"the deck row keeps its own card");
 assert.ok(zoneControl(render(),"width"),"opening the deck closes the supports section");
 assert.ok(!zoneControl(render(),"spacing"));
 folds().find(b=>b.props.title==="Настил и контур").props.onClick();
 assert.ok(!zoneControl(render(),"width"),"clicking the open header closes that section");
 assert.ok(!textureCard("Сосна")&&!zoneControl(render(),"spacing"));
 folds().find(b=>b.props.title==="Настил и контур").props.onClick();
 assert.ok(zoneControl(render(),"width"),"the deck section opens again");
 const levelSlider=find(render(),n=>n.props?.field==="level");
 assert.deepEqual([levelSlider.props.value,levelSlider.props.min,levelSlider.props.max],[0,-5,5],"the contour height is set from the common height");
 view().props.onClick();
 buttons(render()).find(b=>String(b.props.title||"").startsWith("Высота контура")).props.onClick();
 assert.equal(events.at(-1),"level:0.5","the compact contour height steps up");
 view().props.onClick();
 view().props.onClick();
 state.active=false;
 assert.equal(render(),null);
 state.active=true;
 assert.equal(view().props.title,"Подробно","closing the pier menu keeps the compact view");
 assert.ok(!zoneControl(render(),"width"),"compact view replaces deck sliders");
 assert.ok(!zoneControl(render(),"walkWidth"),"compact view replaces the passage slider");
 assert.ok(!zoneControl(render(),"entryWidth"),"compact view replaces the entrance slider");
 assert.ok(buttons(render()).some(b=>String(b.props.title||"").startsWith("Ширина прохода")),"compact passage width stays in the drawing column");
 assert.ok(buttons(render()).some(b=>String(b.props.title||"").startsWith("Ширина входа")),"compact entrance width sits beside the passage width");
 assert.ok(zoneControl(render(),"tileSize"),"compact view keeps the park card sliders");
 const twin=()=>{const found=[];const walk=n=>{if(!n||typeof n!=="object")return;if(String(n.props?.className||"").startsWith("pb-column"))found.push(n);(n.children||[]).forEach(walk)};walk(render());return found};
 assert.ok(!content(render()).includes("Итог")&&!content(render()).includes("Высота настила"),"compact view has no totals");
 assert.equal(twin().length,2,"without a marina there is no third column");
 for(const part of ["Настил и контур","Опоры и подкосы","Перила","Мебель"])assert.ok(content(twin()[1]).includes(part),part+" stays in the second column");
 assert.ok(!find(render(),n=>String(n.props?.className||"").includes("pb-statrain")),"the archived compact park train stays off");
 assert.equal(zoneControl(render(),"tileSize").props.value,50);
 assert.ok(textureCard("Сосна"),"compact view keeps the deck texture cards");
 assert.ok(buttons(render()).some(b=>b.props.title==="Развернуть текстуру опор на 90°"),"compact view keeps the support texture row");
 state.textureEdit=2;state.textureSide="deck";state.textures=[{name:"Мелкое",preset:true,photo:1},{name:"Дуб",preset:true,photo:2},{name:"Сосна",preset:true,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1}];
 assert.ok(!JSON.stringify(render()).includes("Применить цвет"),"the compact view has no apply-color switch either");
 assert.ok(JSON.stringify(render()).includes("Волокно"),"compact generator settings stay open for that check");
 assert.ok(content(twin()[1]).includes("Настил и контур")&&content(twin()[2]).includes("Волокно"),"deck texture settings cover the third column");
 state.textureSide="post";
 assert.ok(content(twin()[1]).includes("Опоры и подкосы")&&content(twin()[2]).includes("Волокно"),"support texture settings leave the supports in sight");
 state.textureSide="deck";
 state.textureEdit=-1;
 state.pathMode=true;state.placing=false;state.pathWidth=2.4;
 const pathStep=buttons(render()).find(b=>String(b.props.title||"").startsWith("Ширина дорожки"));
 assert.ok(pathStep,"compact path width is a cycle button");
 pathStep.props.onClick();
 assert.equal(events.at(-1),"pathWidth:3");
 assert.ok(!JSON.stringify(render()).includes("Борт и проход"),"compact view drops the extra passage heading");
 assert.ok(JSON.stringify(render()).includes("Перила"),"compact view keeps rails in the second column");
 const skipStep=buttons(render()).find(b=>String(b.props.title||"").startsWith("Шанс пропуска"));
 assert.ok(skipStep,"compact skip chance stays a cycle button");
 const skipBars=skipStep.children.find(c=>c?.props?.className==="pb-bars");
 const skipHeights=(skipBars?.children||[]).map(c=>parseFloat(c?.props?.style?.height));
 assert.equal(skipHeights.length,6,"compact skip chance keeps the six listed chances");
 assert.ok(skipHeights.every(height=>height>0&&height<=22),"compact skip chance bars stay inside the button");
 assert.ok(skipHeights[skipHeights.length-1]>skipHeights[0],"compact skip chance bars still rise with the chance");
 skipStep.props.onClick();
 assert.equal(events.at(-1),"skipChance:50","compact skip chance moves from 25 to 50");
 state.style.skipChance=75;
 const skipTop=buttons(render()).find(b=>String(b.props.title||"").startsWith("Шанс пропуска"));
 skipTop.props.onClick();
 assert.equal(events.at(-1),"skipChance:99","compact skip chance ends at 99");
 state.style.skipChance=25;
 state.style.railFence="FenceCityParkHigh01";
 assert.ok(buttons(render()).some(b=>b.props.title==="Цвет перил"),"compact view shows one rail color icon");
assert.ok(!JSON.stringify(render()).includes("\"pb-railname\""),"compact view does not print the prefab name");
assert.ok(!JSON.stringify(render()).includes("Парковые перила"),"compact view leaves the selected prefab name off the panel");
 assert.ok(!buttons(render()).some(b=>b.props.title==="Цвет перил: Кедр"),"compact view hides the rail palette until the icon is pressed");
 buttons(render()).find(b=>b.props.title==="Цвет перил").props.onClick();
 assert.ok(buttons(render()).some(b=>b.props.title==="Цвет перил: Кедр"),"pressing the compact rail color icon shows the palette below");
 buttons(render()).find(b=>b.props.title==="Цвет перил").props.onClick();
 state.style.railFence="custom";
 assert.ok(!JSON.stringify(render()).includes("Перила и мебель"),"compact view does not use the detailed Перила и мебель heading");
 assert.ok(!zoneControl(render(),"textureGrain"),"compact view keeps generator sliders in the texture window");
 assert.equal(buttons(render()).filter(b=>String(b.props?.className||"").includes("pb-fold")).length,0,"compact view has no accordion");
 assert.ok(!JSON.stringify(render()).includes("\"pb-heading pb-texturehead\",\"Текстура\""),"compact view has no separate texture title");
 assert.equal(buttons(render()).filter(b=>b.props.title==="Добавить текстуру").length,2,"compact view keeps deck and support texture rows");
 textureCard("Мелкое").props.onClick();
 assert.equal(events.at(-1),"pickTexture:deck:0");
 const compactTextures=buttons(render()).filter(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title==="Мелкое");
 compactTextures[1].props.onClick();
 assert.equal(events.at(-1),"pickTexture:post:0");
 const rimStep=buttons(render()).find(b=>String(b.props.title||"").startsWith("Вынос борта"));
 assert.ok(rimStep,"compact deck control");
 assert.ok(rimStep.children.some(c=>c?.props?.src?.endsWith("/rim.svg")),"compact deck control keeps the icon");
 const rimFace=rimStep.children.find(c=>c?.props?.className==="pb-increment");
 assert.ok(rimFace&&!String(rimFace.children?.[0]??rimFace.children).includes("см"),"compact centimeter buttons drop the unit so the deck row stays on one line");
 assert.match(String(rimStep.props.title),/см/,"the button title still names centimeters");
 const rimBars=rimStep.children.find(c=>c?.props?.className==="pb-bars");
 assert.ok(rimBars&&rimBars.children.filter(c=>c?.tag==="div"&&c.props?.style?.width==="3rem").length>=4,"compact deck control shows the step bars");
 check(render());
 rimStep.props.onClick();
 assert.equal(events.at(-1),"rim:1");
 assert.equal(view().props.title,"Подробно");
 assert.ok(view().children.some(c=>c?.props?.src?.endsWith("/viewCompact.svg")));
 assert.ok(!String(view().props.className).includes("pb5-active"),"compact view keeps the gray view button");
 view().props.onClick();
 assert.ok(zoneControl(render(),"width"),"detailed view keeps the deck sliders");
 assert.ok(zoneControl(render(),"tileSize"));
 assert.ok(!find(render(),n=>String(n.props?.className||"").includes("pb-statrain")),"detailed view keeps the indicator sliders in one column");
 assert.ok(textureCard("Сосна"),"detailed view keeps the deck texture cards");
}
console.log("PASS compact and detailed panel views");

{
 const posts=[];
 globalThis.document={createElement(){
  const canvas={width:0,height:0,getContext(){
   return {createLinearGradient(){return {addColorStop(){}}},createImageData(w,h){return {data:new Uint8ClampedArray(w*h*4),width:w,height:h}},putImageData(){},
    fillRect(x,y,w){if(Math.abs(w-8)<.01)posts.push(x+w/2)},
    beginPath(){},rect(){},clip(){},save(){},restore(){},stroke(){},moveTo(){},lineTo(){},fillStyle:"",strokeStyle:"",lineWidth:0,lineCap:""};
  },toDataURL(){return "data:image/png;base64,rail"}};
  return canvas;
 }};
 state={ready:true,active:true,editing:true,style:{rail:true,railFence:"custom",railParts:true,railBar:true,railV:true,railHeight:1.05,railStep:2,railMid:.504}};
 resetPanel();
 const preview=JSON.stringify(slots.Game());
 assert.ok(preview.includes("pb-railmap"),"custom rails still draw the side preview");
 assert.ok(posts.length>=3,"the side preview draws the stepped posts");
 assert.ok(posts.every(x=>Math.abs(x-224)>.5),"the side preview does not plant a post on the right edge");
 const px=(224-16)/6.6;
 assert.ok(posts.some(x=>Math.abs(x-(16+6*px))<.6),"the side preview keeps the real post step");
 delete globalThis.document;
}
console.log("PASS rail preview clips the post that crosses the right edge");

{
 globalThis.document={createElement(){
  const canvas={width:0,height:0,getContext(){
   return {createLinearGradient(){return {addColorStop(){}}},
    fillRect(){},
    beginPath(){},rect(){},clip(){},save(){},restore(){},stroke(){},moveTo(){},lineTo(){},fillStyle:"",strokeStyle:"",lineWidth:0,lineCap:""};
  }};
  return canvas;
 }};
 state={ready:true,active:true,editing:true,style:{posts:true,tone:0,width:.3,rim:.3,gap:.01,thickness:.2,diameter:.3,spacing:5,color:1},textures:[{name:"Сосна",preset:true,photo:0,grain:1,knots:0,knotSize:1,noise:1,wave:1,sharp:1,scale:.1}]};
 resetPanel();
 openDeck();
 assert.ok(slots.Game(),"the panel stays up when the canvas has no createImageData or toDataURL");
 const pine=buttons(slots.Game()).find(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title==="Сосна");
 assert.ok(pine,"the generator card still draws without createImageData");
 const pinePic=(pine.children||[]).flatMap(c=>c?.tag==="img"?[c]:c?.children||[]).find(c=>c?.tag==="img");
 assert.ok(String(pinePic?.props?.src||"").startsWith("data:image/png;base64,"),"the wood map becomes a PNG when the canvas cannot export one");
 const png=Buffer.from(String(pinePic.props.src).slice("data:image/png;base64,".length),"base64");
 assert.equal(png.subarray(0,8).toString("hex"),"89504e470d0a1a0a","the fallback wood map is a PNG");
 const idat=png.indexOf(Buffer.from("IDAT"));
 const idatLen=png.readUInt32BE(idat-4);
 const raw=inflateSync(png.subarray(idat+4,idat+4+idatLen));
 assert.equal(raw.length,(160*4+1)*160,"the fallback wood map keeps every pixel row");
 delete globalThis.document;
}
console.log("PASS wood map draws without createImageData");

{
 globalThis.document={createElement(){
  const canvas={width:0,height:0,getContext(){
   return {createLinearGradient(){return {addColorStop(){}}},
    fillRect(){},
    beginPath(){},rect(){},clip(){},save(){},restore(){},stroke(){},moveTo(){},lineTo(){},fillStyle:"",strokeStyle:"",lineWidth:0,lineCap:""};
  }};
  return canvas;
 }};
 state={ready:true,active:true,editing:true,style:{rail:true,railFence:"custom",railParts:true,railBaluster:true,railHeight:1.05,railStep:.25,railPostStep:2.2}};
 resetPanel();
 const preview=JSON.stringify(slots.Game());
 assert.ok(preview.includes("pb-railmap"),"custom rails still draw the side preview without canvas export");
 const railPic=(()=>{const walk=n=>!n?null:String(n.props?.className||"").includes("pb-railmap")?n:(n.children||[]).map(walk).find(Boolean);return walk(slots.Game());})();
 const railImg=(railPic?.children||[]).find(c=>c?.tag==="img");
 assert.ok(String(railImg?.props?.src||"").startsWith("data:image/png;base64,"),"the rail preview becomes a PNG when the canvas cannot export one");
 const png=Buffer.from(String(railImg.props.src).slice("data:image/png;base64,".length),"base64");
 assert.equal(png.subarray(0,8).toString("hex"),"89504e470d0a1a0a","the fallback rail preview is a PNG");
 const idat=png.indexOf(Buffer.from("IDAT"));
 const idatLen=png.readUInt32BE(idat-4);
 const raw=inflateSync(png.subarray(idat+4,idat+4+idatLen));
 assert.equal(raw.length,(240*4+1)*150,"the fallback rail preview keeps every pixel row");
 delete globalThis.document;
}
console.log("PASS rail preview draws without createImageData");

{
 window.React.useState=panelState;window.React.useRef=value=>({current:value});
 const samples=JSON.parse(readFileSync(new URL("./marina-states.json",import.meta.url),"utf8"));
 const pier={ready:true,active:true,editing:true,count:4,style:{posts:true,rail:true}};
 const flat=node=>node==null||node===false?"":typeof node!=="object"?String(node):(node.children||[]).map(flat).join(" ");
 const seek=(node,want)=>!node||typeof node!=="object"?[]:[...(want(node)?[node]:[]),...(node.children||[]).flatMap(child=>seek(child,want))];
 const show=(marina,compact)=>{
  state={...pier,...(marina===undefined?{}:{marina})};resetPanel();
  if(compact)buttons(slots.Game()).find(b=>b.props.title==="Компактно").props.onClick();else openFold("Марина");
  return slots.Game();
 };
 const press=(tree,title)=>{const b=buttons(tree).find(x=>String(x.props.title||"").startsWith(title));assert.ok(b,title);const n=events.length;b.props.onClick();return events.slice(n)};
 // An ordinary pier knows nothing about marinas, whatever stands in the field.
 const bare=JSON.stringify(show(undefined,false)),bareCompact=JSON.stringify(show(undefined,true));
 for(const broken of [null,0,"x",[],{},{selected:null},{selected:1}]){
  assert.equal(JSON.stringify(show(broken,false)),bare,"no marina on an ordinary pier");
  assert.equal(JSON.stringify(show(broken,true)),bareCompact,"no marina in the compact view");
 }
 assert.ok(!bare.includes("Марина")&&!bareCompact.includes("marina"));
 // Half a state does not take the panel down.
 for(const half of [{selected:"a"},{selected:"a",on:true},{selected:"a",on:true,boats:[null,{},{key:"k"}],sizes:"?",notes:[{id:"new",count:1},null],blocked:[{id:"new",count:2}],interval:"3",fill:null,side:"up"}])
  for(const compact of [false,true])assert.ok(flat(show(half,compact)).includes("Суда у пирса"));
 let seen=0;
 for(const [name,m] of Object.entries(samples))for(const compact of [false,true]){
  const tree=show(m,compact),words=flat(tree),to="marina:@"+m.selected+":";check(tree);seen++;
  assert.ok(!/undefined|NaN|\[object/.test(words),name+" "+words);
  assert.deepEqual(press(tree,"Суда у пирса"),[to+"on"]);
  assert.ok(!buttons(tree).some(b=>/^Понтон \d/.test(b.props.title||"")),name+" the pontoon is chosen among the contours alone");
  if(!m.on){assert.ok(words.includes("Пирс без судов")&&!words.includes("Заполненность")&&!words.includes("мест")||compact&&words.includes("Пирс без судов"),name);continue}
  // The three counts stand apart.
  assert.deepEqual(seek(tree,n=>n.props?.className==="pb-berth").map(flat),[m.capacity+" мест",m.filled+" заполнено",m.visible+" видно"],name+" counts");
  // A contour takes boats along all of its edges, so it has no sides to choose from.
  const modes=m.around?[]:[["side:left","Слева"],["side:both","Обе"],["side:right","Справа"]];
  assert.equal(buttons(tree).some(b=>/^(Слева|Обе|Справа)/.test(b.props.title||"")),!m.around,name+" sides");
  for(const [command,title] of [...modes,["lie:end","Торцом"],["lie:along","Вдоль"],["random","Случайный выбор"]])
   assert.deepEqual(press(tree,title),[to+command]);
  const active=title=>buttons(tree).find(b=>String(b.props.title||"").startsWith(title)).props.className.includes("pb5-active");
  assert.deepEqual([active("Торцом"),active("Вдоль")],[!m.alongside,m.alongside]);
  if(!m.around)assert.deepEqual([active("Слева"),active("Обе"),active("Справа"),active("Торцом"),active("Вдоль")],[m.side==="left",m.side==="both",m.side==="right",!m.alongside,m.alongside],name+" modes");
  for(const [id,title] of [["small","Малые"],["medium","Средние"],["large","Крупные"]]){
   const size=m.sizes.find(x=>x.id===id);
   assert.deepEqual(press(tree,title),size.count?[to+"size:"+id]:[],name+" "+title);
  }
  const cards=buttons(tree).filter(b=>String(b.props.className).startsWith("pb-boat"));
  assert.equal(cards.length,m.boats.length,name+" cards");
  m.boats.forEach((boat,i)=>{
   assert.equal(cards[i].props.className.includes("pb-boaton"),boat.picked);
   assert.equal(flat(cards[i]).includes("нет в игре"),boat.state==="missing");
   assert.equal(flat(cards[i]).includes("размеры изменились"),boat.state==="changed");
   assert.equal(cards[i].props.title.includes("осадка неизвестна"),boat.draft<0);
   assert.ok(cards[i].props.title.includes("без миниатюры"),"no thumbnail is told");
   const n=events.length;cards[i].props.onClick();assert.deepEqual(events.slice(n),[to+"type:"+boat.key]);
  });
  // Every note of the model has its text here, and every closed place its reason.
  assert.equal(seek(tree,n=>String(n.props?.className||"")==="pb-note pb-warning").length,m.notes.length,name+" notes");
  const totals=seek(tree,n=>String(n.props?.className||"").includes(compact?"pb-more":"pb-summary"));
  assert.equal(seek(totals[0],n=>n.props?.className==="pb-berth").length,3,name+" counts stand with the totals");
  if(m.blocked.length)assert.ok(words.includes("Закрыто мест "+m.blocked.reduce((sum,b)=>sum+b.count,0)+" из "+m.places),name+" closed places");
  if(compact){
   assert.match(press(tree,"Заполненность")[0],/^marina:@[ab]:fill:\d+$/);assert.match(press(tree,"Интервал")[0],/^marina:@[ab]:interval:\d+$/);
  }else{
   const slider=field=>seek(tree,n=>n.props?.field===field)[0];
   assert.equal(slider(to+"fill").props.value,m.fill);assert.equal(slider(to+"interval").props.value,m.interval);
  }
 }
 const words=(name,compact=false)=>flat(show(samples[name],compact));
 assert.ok(words("no models").includes("Моделей судов не найдено"));
 assert.ok(words("only large").includes("Крупные сами не подставляются"));
 assert.ok(words("depth unknown").includes("Глубина под частью мест неизвестна")&&words("depth unknown").includes("глубина неизвестна —"));
 assert.ok(words("all gone",true).includes("Их места сохранены"));
 // The marina is of the chosen contour, on piles or afloat.
 const before=pier.contours;
 pier.contours=[{name:"1",kind:"piles",on:true},{name:"2",kind:"pontoon",on:false}];
 const ashore=show(samples["marina"],true);
 assert.ok(flat(ashore).includes("Марина")&&flat(ashore).includes("Места у пирса")&&buttons(ashore).some(b=>String(b.props.title).startsWith("Высота контура")));
 assert.deepEqual(press(ashore,"Понтон 2"),["contour:1"]);
 assert.deepEqual(press(ashore,"Выбранный контур: понтон"),["contourKind:pontoon"]);
 pier.contours=[{name:"1",kind:"piles",on:false},{name:"2",kind:"pontoon",on:true}];
 const afloat=show(samples["marina"],true);
 assert.ok(flat(afloat).includes("Марина")&&flat(afloat).includes("Места у пирса")&&flat(afloat).includes("по уровню воды"));
 assert.equal(seek(afloat,n=>String(n.props?.src||"").endsWith("/contourPontoon.svg")).length,1,"a pontoon has its own picture");
 assert.deepEqual(press(afloat,"Выбранный контур: на сваях"),["contourKind:piles"]);
 pier.contours=before;
 const sheet=readFileSync(new URL("../UI/PierBuilder.css",import.meta.url),"utf8");
 assert.ok(sheet.includes(".pb-more { width:354rem; }")&&sheet.indexOf(".pb-more {")>sheet.lastIndexOf(".pb-deck { width"),"the panel is as wide in the compact view");
 // A slider starts from the value of its own pontoon.
 const keys=["marina","second marina"].map(name=>seek(show(samples[name],false),n=>String(n.props?.field).endsWith(":fill"))[0].props.key);
 assert.notEqual(keys[0],keys[1],"a slider is not shared between pontoons");
 // A drag begun on one contour names that contour to its end, whatever has been chosen meanwhile.
 {
  const listeners={},was={add:window.addEventListener,remove:window.removeEventListener};
  window.addEventListener=(name,fn)=>{listeners[name]=fn};window.removeEventListener=name=>{delete listeners[name]};
  const fill=tree=>seek(tree,n=>String(n.props?.field).endsWith(":fill"))[0];
  const one=fill(show(samples["marina"],false));
  resetPanel();panelHook=0;
  const track=seek(one.tag(one.props),n=>n.props?.className==="pb5-slider")[0];
  let n=events.length;
  track.props.onMouseDown({button:0,clientX:50,preventDefault(){},stopPropagation(){},currentTarget:{getBoundingClientRect:()=>({left:0,width:100})}});
  assert.deepEqual(events.slice(n),["marina:@a:fill:50"]);
  const other=fill(show(samples["second marina"],false));
  assert.equal(other.props.field,"marina:@b:fill");assert.notEqual(other.props.key,one.props.key,"the slider of another contour is another slider");
  n=events.length;listeners.mousemove({clientX:80});listeners.mouseup({type:"mouseup",clientX:90});
  assert.deepEqual(events.slice(n),["marina:@a:fill:80","marina:@a:fill:90"],"a late drag does not name the new contour");
  Object.assign(window,{addEventListener:was.add,removeEventListener:was.remove});
  // A double click goes back to the usual value.
  resetPanel();panelHook=0;n=events.length;seek(other.tag(other.props),x=>x.props?.className==="pb5-slider")[0].props.onDoubleClick();
  assert.deepEqual(events.slice(n),["marina:@b:fill:75"]);
  // Any id gets through the colons of a command. Tests/Program.cs reads the same line.
  for(const compact of [false,true])assert.deepEqual(press(show({...samples["marina"],selected:"порт:1 %/@"},compact),"Суда у пирса"),["marina:@%D0%BF%D0%BE%D1%80%D1%82%3A1%20%25%2F%40:on"]);
 }
 // A thumbnail that does not load gives way to the glyph.
 const [card]=seek(show({...samples["marina"],boats:[{...samples["marina"].boats[0],icon:"coui://thumb"}]},false),n=>n.props?.src==="coui://thumb");
 resetPanel();panelHook=0;const pic=card.tag(card.props);assert.equal(pic.props.src,"coui://thumb");
 pic.props.onError();panelHook=0;assert.ok(card.tag(card.props).props.src.endsWith("/boat.svg"));
 // The compact view keeps the marina whole in the third column. The detailed one has its counts in the totals.
 const columnsOf=compact=>seek(show(samples["marina"],compact),n=>String(n.props?.className||"").startsWith("pb-column"));
 assert.match(flat(columnsOf(true)[2]),/Марина.*Случайный выбор судов.*Места у пирса/s);
 assert.ok(!flat(columnsOf(true)[1]).includes("Марина"));
 const bodies=columnsOf(false);
 assert.match(flat(bodies.find(n=>n.props.className.includes("pb-deck"))),/Марина.*Случайный выбор судов/s);
 const totalsOnly=flat(bodies.find(n=>n.props.className.includes("pb-summary")));
 assert.ok(totalsOnly.includes("Места у пирса")&&!totalsOnly.includes("Суда у пирса")&&!totalsOnly.includes("Случайный выбор судов"));
 // The accordion opens one part, the marina included.
 show(samples["marina"],false);openFold("Настил и контур");assert.ok(!flat(slots.Game()).includes("Торцом"));
 resetPanel();
 console.log("PASS marina settings: "+seen+" views of the shared states, both panels, empty states, ordinary piers untouched");
}

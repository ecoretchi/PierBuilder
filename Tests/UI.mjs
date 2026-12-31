import assert from "node:assert/strict";
import {inflateSync} from "node:zlib";
import {readFileSync} from "node:fs";
let state={},page=0,events=[];
const panelHooks=[];let panelHook=0;
const resetPanel=()=>{panelHooks.length=0;panelHook=0;};
const panelState=init=>{const i=panelHook++;if(panelHooks[i]===undefined)panelHooks[i]=typeof init==="function"?init():init;return [panelHooks[i],v=>{panelHooks[i]=typeof v==="function"?v(panelHooks[i]):v}];};
globalThis.window={React:{Component:class {},
 createElement:(tag,props,...children)=>({tag,props,children}),
 useState:panelState,
 useRef:value=>({current:value}),
 useEffect:()=>{}
},"cs2/api":{bindValue:(group,name)=>name,useValue:()=>JSON.stringify(state),trigger:(group,key,val)=>events.push(val)},"cs2/ui":{FloatingButton:"floating"}};
const mod=await import("../UI/PierBuilder.mjs");
const {knotCenter,warpKnotGrain,woodKnot}=await import("../UI/PierBuilderKnotGrain.mjs");
const slots={};
// Everything the tests show is shown in English as well, and nothing of it may stay Russian but the names given below.
const english=JSON.stringify({words:JSON.parse(readFileSync(new URL("../lang/en.json",import.meta.url),"utf8"))}),shownBefore=new Set(),untold=new Set();
const inEnglish=draw=>{
 const api=window["cs2/api"],own=api.useValue,key=JSON.stringify([state,panelHooks]);
 if(shownBefore.has(key))return;
 shownBefore.add(key);
 api.useValue=name=>name==="words"?english:own(name);
 const look=node=>{
  if(typeof node==="string"){if(/[А-Яа-яЁё]/.test(node))untold.add(node);return;}
  if(Array.isArray(node))return node.forEach(look);
  if(!node||typeof node!=="object")return;
  if(typeof node.tag==="string")for(const name of ["title","placeholder"])look(node.props?.[name]);
  look(node.children);
 };
 try{look(draw())}finally{api.useValue=own;mod.language.speak("{}")}
};
mod.default({append:(name,component)=>slots[name]=()=>{
 const draw=()=>{panelHook=0;return component().children[0].tag()},view=draw();
 if(name==="Game"&&view)inEnglish(draw);
 return view;
}});
assert.equal(slots.GameTopLeft(),null);assert.equal(slots.Game(),null);
state={ready:true,active:true,count:0,style:{posts:true,tone:0,width:.3,rim:.3,gap:.01,thickness:.2,diameter:.3,spacing:5,color:1,rail:true,railHeight:1,openEntry:true,entryWidth:4,seating:1,seatSpacing:4}};
const buttons=n=>!n?.children?[]:[...(n.tag==="button"?[n]:[]),...n.children.flatMap(buttons)];
const openFold=title=>{
 const fold=buttons(slots.Game()).find(b=>b.props.title===title);
 if(fold&&!String(fold.props.className||"").includes("pb-foldopen"))fold.props.onClick();
};
const openMisc=()=>openFold("Перила и скамейки");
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
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Новый пресет"));
assert.ok(JSON.stringify(slots.Game()).includes("Пресеты"));
assert.ok(!JSON.stringify(slots.Game()).includes("\"Пирсы\""));
state.styles=Array.from({length:8},(_,i)=>({name:"Стиль "+i,color:1,color2:1,twoBoards:false}));
assert.ok(!JSON.stringify(slots.Game()).includes("Прокрутка шаблонов"),"the templates have no scroll of their own");
state.styles=[];
assert.ok(JSON.stringify(slots.Game()).includes("Дорожка"));
state.contours=[{name:"Контур 1",on:true}];
assert.ok(JSON.stringify(slots.Game()).includes("Понтоны и контуры"));
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="1"));
assert.ok(!JSON.stringify(slots.Game()).includes("Контур 1"));
state.contours=[{name:"1",on:false},{name:"2",on:true}];
const partsButtons=buttons(slots.Game());
const trashButtons=partsButtons.filter(b=>b.props.className==="pb-contourtrash");
assert.equal(trashButtons.length,2);
assert.ok(!JSON.stringify(slots.Game()).includes("pb-contourkind"),"one plain plus until a contour can float");
partsButtons.find(b=>b.props.className==="pb-contour pb-contouron").props.onClick();
trashButtons[0].props.onClick();
assert.deepEqual(events.slice(-2),["contour:1","removeContour:0"]);
const addContour=()=>buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-contouradd"));
assert.equal(addContour().props.title,"Новый контур");
addContour().props.onClick();
assert.equal(events.at(-1),"addContour","only the plus starts one more contour");
state.adding=true;
assert.ok(addContour().props.className.includes("pb-contouradding")&&!buttons(slots.Game()).some(b=>String(b.props.className).includes("pb-contouron")),"while the new contour is drawn the plus is lit, not a ready one");
state.adding=false;
{
 const before=state.doors;
 const all=()=>buttons(slots.Game()),named=title=>all().find(b=>b.props.title===title),said=()=>JSON.stringify(slots.Game());
 const tell=title=>named(title).props.onMouseEnter(),hush=title=>named(title).props.onMouseLeave();
 assert.ok(!said().includes("pb-door"),"no entrances section until the game sends them");
 state.doors=[{kind:"stairs",note:null,rise:1.2,width:4,way:0,on:false},{kind:"ramp",note:null,rise:2.44,width:3,way:2,on:false},{kind:"none",note:"Под выходом вода",rise:0,width:4,way:0,on:false},{kind:"stairs",note:"Пандус не помещается",rise:3,width:2,way:2,on:false}];
 assert.ok(!said().includes("pb-doorset"),"settings stay closed until an entrance is picked");
 const fold=all().find(b=>b.props.title==="Входы"&&String(b.props.className).includes("pb-fold"));
 assert.ok(fold.props.className.includes("pb-foldopen")&&!said().includes("pb-stylewrap"),"the templates start folded once there are entrances");
 fold.props.onMouseEnter();assert.ok(said().includes("Входы выбранного контура. Клик — настройки"),"the heading explains the section");fold.props.onMouseLeave();
 named("Вход 2").props.onClick();assert.equal(events.at(-1),"door:1");
 state.doors[1].on=true;
 assert.ok(said().includes("Пандус · перепад 2,4 м")&&named("Вход 2: пандус").props.className.includes("pb5-active")&&!named("Вход 2: авто").props.className.includes("pb5-active"));
 for(const [title,name] of [["Вход 2: авто","auto"],["Вход 2: ступени","stairs"],["Вход 2: пандус","ramp"],["Вход 2: лестница","ladder"]])
  assert.ok(JSON.stringify(named(title)).includes("/"+name)&&existsSync(new URL("../images/pierbuilder/"+name+".svg",import.meta.url)),"an icon instead of the word: "+title);
 named("Вход 2: ступени").props.onClick();assert.equal(events.at(-1),"doorWay:1:1","the choice names its entrance");
 named("Вход 2: лестница").props.onClick();assert.equal(events.at(-1),"doorWay:1:3","a ladder can be asked for");
 Object.assign(state.doors[1],{way:3,missed:true,note:"Место под лестницу занято"});
 assert.ok(said().split("Место под лестницу занято").length===2,"why the ladder asked for is not there stands beside the number");
 Object.assign(state.doors[1],{way:2,note:null});delete state.doors[1].missed;
 assert.ok(!named("Вход 2: перила"),"nothing to put rails on, no tick");
 Object.assign(state.doors[1],{railable:true,railed:false});
 assert.ok(!named("Вход 2: перила").props.className.includes("pb-ticked"));named("Вход 2: перила").props.onClick();assert.equal(events.at(-1),"doorRail:1:1","rails for this entrance");
 state.doors[1].railed=true;assert.ok(named("Вход 2: перила").props.className.includes("pb-ticked"));named("Вход 2: перила").props.onClick();assert.equal(events.at(-1),"doorRail:1:0");
 Object.assign(state.doors[3],{on:true,railable:true,railed:false});assert.ok(!named("Входы 2, 4: перила").props.className.includes("pb-ticked"),"lit only when all have rails");
 state.doors[3].on=false;delete state.doors[1].railable;
 assert.ok(!said().includes("Смещение"),"a way to the land cannot be moved");
 Object.assign(state.doors[1],{movable:true,shifted:false,shift:0});assert.ok(said().includes("doorShift:1")&&said().includes("Смещение")&&named("Вход 2: место перехода выбирает мод").props.className.includes("pb5-active"),"moved between contours");
 Object.assign(state.doors[1],{shifted:true,shift:40});assert.ok(!named("Вход 2: место перехода выбирает мод").props.className.includes("pb5-active"));
 named("Вход 2: место перехода выбирает мод").props.onClick();assert.equal(events.at(-1),"doorShift:1:-1","back to the choice of the mod");for(const k of ["movable","shifted","shift"])delete state.doors[1][k];
 state.doors[1].length=2.5;assert.ok(!said().includes("doorLadder:1"),"no ladder, no length of it");
 state.doors[1].kind="ladder";assert.ok(said().includes("doorLadder:1")&&said().includes("Длина до"),"the length of the ladder of this entrance");
 state.doors[1].kind="ramp";delete state.doors[1].length;
 const tick=()=>named("Выбирать несколько входов");assert.ok(!tick().props.className.includes("pb-ticked"),"one entrance at a time by default");
 let stopped=false;tick().props.onClick({stopPropagation(){stopped=true}});assert.equal(events.at(-1),"doorsMany");assert.ok(stopped,"the tick does not fold the section");
 state.doorsMany=true;assert.ok(tick().props.className.includes("pb-ticked"));delete state.doorsMany;
 state.doors[3].on=true;
 assert.ok(said().includes("Входы 2, 4")&&named("Входы 2, 4: пандус").props.className.includes("pb5-active")&&said().includes("ширина разная"),"what the chosen entrances share is lit");
 named("Входы 2, 4: авто").props.onClick();assert.equal(events.at(-1),"doorWay:1:0");
 state.doors[3].way=0;assert.ok([0,1,2,3].every(k=>!named("Входы 2, 4: "+["авто","ступени","пандус","лестница"][k]).props.className.includes("pb5-active")),"different ways light nothing");
 state.doors[3].way=2;state.doors[3].on=false;
 named("Удалить вход 3").props.onClick();assert.equal(events.at(-1),"removeDoor:2");
 state.doors[1].on=false;state.doors[2].on=true;assert.ok(said().includes("Перехода нет")&&!said().includes("под выходом вода"),"the settings give no reasons");tell("Вход 3");assert.ok(said().includes("Перехода нет · под выходом вода"),"the hint over the panel says why nothing is built");hush("Вход 3");
 state.doors[2].on=false;state.doors[3].on=true;assert.ok(said().includes("Ступени · перепад 3 м")&&!said().includes("пандус не помещается"));tell("Вход 4");assert.ok(said().includes("Ступени · перепад 3 м · пандус не помещается"));hush("Вход 4");
 state.doors[3].on=false;state.doors[2]={kind:"ladder",note:"Жители по ней не ходят",rise:1.9,width:4,way:0,on:true};
 assert.ok(said().includes("Вертикальная лестница · перепад 1,9 м")&&!said().includes("жители по ней не ходят"));tell("Вход 3");assert.ok(said().includes("Вертикальная лестница · перепад 1,9 м · жители по ней не ходят"));hush("Вход 3");
 for(const name of ["doorStairs","doorRamp","doorLadder"])assert.ok(said().includes("/"+name+".svg"),"the picture shows what is built: "+name);
 for(const name of ["doorStairs","doorRamp","doorLadder","doorFlat","doorNone"])assert.match(readFileSync(new URL("../images/pierbuilder/"+name+".svg",import.meta.url),"utf8"),/viewBox="0 0 96 96"/,"square, the game stretches the rest");
 named("Новый вход").props.onClick();assert.equal(events.at(-1),"addDoor");
 assert.equal(all().filter(b=>b.props.className==="pb-contourtrash").length,2,"contours keep their own trash buttons");
 state.doors=[];assert.ok(named("Новый вход")&&!said().includes("pb-doorset"),"a contour without entrances still offers the plus");
 if(before===undefined)delete state.doors;else state.doors=before;
}
const readyContours=state.contours;state.contours=[];
assert.ok(!addContour(),"the first contour needs no plus");
state.contours=readyContours;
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
buttons(slots.Game()).find(b=>b.props.title==="Новый пресет").props.onClick();
assert.equal(events.at(-1),"newStyle");
assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Переименовать Дуб"));
buttons(slots.Game()).find(b=>b.props.title==="Переименовать Дуб").props.onClick();
assert.equal(events.at(-1),"nameEdit:wood:1");
state.namingKind="wood";state.namingIndex=1;
assert.ok(JSON.stringify(slots.Game()).includes("Название пресета"));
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
const texturePick=(function walk(n){return !n||typeof n!=="object"?null:String(n.props?.className||"").includes("pb-textureline")?n:(n.children||[]).map(walk).find(Boolean)})(slots.Game());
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
 // The row whose texture is being set is a tab of the window. The other row stays plain.
 const edges=()=>JSON.stringify(slots.Game()).split("pb-textureedge").length-1,side=state.textureSide,edited=state.textureEdit;
 state.textureSide="deck";
 assert.equal(edges(),1,"the board textures and their window share one outline");
 assert.ok(JSON.stringify(slots.Game()).includes("pb-railframe")&&JSON.stringify(slots.Game()).includes("Текстура настила"),"the window has the outline and names the boards");
 state.textureSide="post";
 assert.equal(edges(),0,"the board row stays plain while the textures of the posts are being set");
 assert.ok(JSON.stringify(slots.Game()).includes("Текстура опор"),"the window names the posts");
 state.textureSide="deck";state.textureEdit=-1;
 assert.equal(edges(),0,"a closed window leaves the row plain");
 state.textureSide=side;state.textureEdit=edited;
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
 assert.match(JSON.stringify(openColumns[1]),/Перила и скамейки/,"detailed view puts rails and furniture under Перила и скамейки");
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
assert.ok(JSON.stringify(slots.Game()).includes("pb-railmap"),"custom rails draw a side preview");
{
 const parts=()=>slots.Game().children[1].children[2].children.filter(Boolean),first=()=>JSON.stringify(parts()[0]);
 const third=()=>JSON.stringify(parts().at(-1));
 assert.ok(!first().includes("Preview")&&third().indexOf("pb-railmap")>third().indexOf("Preview")&&third().indexOf("Итог")>third().indexOf("pb-railmap"),"the detailed preview stands over the totals");
 assert.ok(!JSON.stringify(parts().slice(0,-1)).includes("pb-railmap"),"the detailed preview stands in the third column alone");
 {const find=n=>!n||typeof n!=="object"?null:String(n.props?.className||"").includes("pb-railmap")?n:(n.children||[]).map(find).find(Boolean);
  assert.ok(JSON.stringify(find(parts().at(-1))).includes("Перила"),"the preview picture says it shows the rails");}
 const press=title=>buttons(parts()[0]).find(b=>b.props.title===title).props.onClick();
 const open=()=>buttons(parts()[0]).filter(b=>String(b.props.className).includes("pb-foldopen")).map(b=>b.props.title);
 const all=open();
 assert.deepEqual(all.slice(-1),["Пресеты"],"the first column starts open");
 all.forEach(press);assert.deepEqual(open(),[],"every section of the first column can be closed");
 assert.ok(!first().includes("pb-stylewrap")&&third().includes("pb-railmap"),"closed sections leave the preview in sight");
 press("Пресеты");assert.deepEqual(open(),["Пресеты"],"a section opens on its own");
 all.filter(title=>title!=="Пресеты").forEach(press);assert.deepEqual(open(),all,"and all of them can be open together");
 // Of the entrances and the templates only one is open at a time, in both views.
 const before=state.doors;state.doors=[{kind:"stairs",note:null,rise:1.2,width:4,way:0,on:false}];
 const pair=()=>open().filter(title=>["Входы","Пресеты"].includes(title));
 const view=title=>buttons(slots.Game()).find(b=>b.props.title===title).props.onClick();
 press("Входы");assert.deepEqual(pair(),["Входы"],"opening the entrances folds the templates");
 press("Входы");assert.deepEqual(pair(),[],"closing the entrances opens nothing");
 for(const compactView of [false,true]){
  if(compactView)view("Компактно");
  press("Пресеты");assert.deepEqual(pair(),["Пресеты"],"opening the templates folds the entrances");
  press("Входы");assert.deepEqual(pair(),["Входы"],"opening the entrances folds the templates");
 }
 view("Подробно");press("Пресеты");
 if(before===undefined)delete state.doors;else state.doors=before;
}
{
 // The compact view starts with its templates closed, and its cards are pictures of half the size.
 const samplesColumn=()=>slots.Game().children[1].children[2].children.filter(Boolean)[0];
 const swap=title=>buttons(slots.Game()).find(b=>b.props.title===title).props.onClick();
 const templates=()=>buttons(samplesColumn()).find(b=>b.props.title==="Пресеты");
 const isOpen=()=>String(templates().props.className).includes("pb-foldopen");
 assert.ok(isOpen()&&JSON.stringify(samplesColumn()).includes("pb-presetstrip"));
 swap("Компактно");
 assert.ok(!isOpen()&&!JSON.stringify(samplesColumn()).includes("pb-stylewrap"),"the compact templates start closed");
 templates().props.onClick();
 assert.ok(isOpen()&&JSON.stringify(samplesColumn()).includes("pb-presetstrip"),"and open on a click");
 const oak=buttons(samplesColumn()).find(b=>b.props.title==="Дуб");
 assert.ok(JSON.stringify(oak).includes("pb-presetname"),"the name is on the card in the compact view too");
 {
  const old=state.styles,face=name=>JSON.stringify(buttons(samplesColumn()).find(b=>b.props.title===name));
  const many=text=>text.split('"pb-presettone"').length-1;
  assert.ok(face("Дуб").includes("/presetBlueprint.svg")&&!face("Новый пресет").includes("/presetBlueprint.svg"),"a preset is drawn on a blueprint, the plus is not");
  assert.ok(face("Дуб").includes("/wood.svg")&&many(face("Дуб"))===1,"a ready preset has the wood picture and one color");
  state.styles=[{name:"A",color:1,color2:2,color3:3,twoBoards:true,threeBoards:true,style:{loungers:1,seating:1}},{name:"B",color:1,style:{seating:1,rail:true}},{name:"C",color:1,style:{rail:true}},{name:"D",color:1,style:{posts:true}},{name:"E",color:1}];
  assert.equal(many(face("A")),3,"every board has its part of the strip");
  assert.deepEqual(["A","B","C","D","E"].map(name=>/\/(\w+)\.svg/.exec(face(name).replace("/presetBlueprint.svg",""))[1]),["lounger1","bench","rail","pile","pile"],"the picture tells what the preset sets");
  state.styles=old;
 }
 oak.props.onClick();assert.equal(events.at(-1),"wood:1");
 // The preview and the other sections are never open together, whichever is opened.
 const compactOpen=()=>buttons(samplesColumn()).filter(b=>String(b.props.className).includes("pb-foldopen")).map(b=>b.props.title);
 const preview=()=>buttons(samplesColumn()).find(b=>b.props.title==="Preview");
 assert.ok(!compactOpen().includes("Preview")&&!JSON.stringify(samplesColumn()).includes("pb-railmap"),"the compact preview starts closed");
 preview().props.onClick();
 assert.deepEqual(compactOpen(),["Preview"],"opening the compact preview folds the rest");
 assert.ok(JSON.stringify(samplesColumn()).includes("pb-railmap"));
 templates().props.onClick();assert.deepEqual(compactOpen(),["Пресеты"],"opening another section folds the preview");
 preview().props.onClick();preview().props.onClick();assert.deepEqual(compactOpen(),[],"closing the preview opens nothing");templates().props.onClick();
 // A click on a part of the custom rails unfolds the preview by itself.
 templates().props.onClick();
 for(const part of ["Средняя перекладина","Балясины","V-образные","X-образные"]){
  templates().props.onClick();assert.deepEqual(compactOpen(),["Пресеты"]);
  swap(part);assert.deepEqual(compactOpen(),["Preview"],part+" unfolds the preview");
  swap(part);assert.deepEqual(compactOpen(),["Preview"],"a second click keeps it open");
 }
 assert.equal(events.at(-1),"railCross");
 // So does the switch of the rails, when it turns the custom ones on.
 const railSwitch=()=>buttons(slots.Game()).find(b=>String(b.props.className).includes("pb-switchrow")&&JSON.stringify(b).includes("\"Перила\""));
 const fence=state.style.railFence;
 for(const [rail,type,shown] of [[false,"custom",["Preview"]],[true,"custom",["Пресеты"]],[false,"FenceCityParkHigh01",["Пресеты"]]]){
  Object.assign(state.style,{rail:true,railFence:"custom"});if(!isOpen())templates().props.onClick();
  Object.assign(state.style,{rail,railFence:type});railSwitch().props.onClick();assert.equal(events.at(-1),"rail");
  Object.assign(state.style,{rail:true,railFence:"custom"});
  assert.deepEqual(compactOpen(),shown,"the rail switch from "+rail+" with "+type);
 }
 // The list of prefab rails stays open when the view changes: its outline shows which button it belongs to.
 swap("Подробно");openMisc();
 const listed=()=>JSON.stringify(slots.Game()).includes("pb-railwin");
 swap("Перила из префабов");assert.ok(listed(),"the prefab list is open");
 swap("Компактно");assert.ok(listed(),"the compact view keeps the prefab list");
 const tabbed=()=>["pb-railtabedge","pb-railframe"].map(part=>JSON.stringify(slots.Game()).includes(part));
 assert.deepEqual(tabbed(),[true,true],"the open list and its button share one outline");
 const sent=events.length;
 swap("Перила из префабов");assert.deepEqual(tabbed(),[false,false],"a closed list leaves the button plain");assert.ok(!listed(),"a second click on the same button closes the list");
 assert.equal(events.length,sent,"and leaves the chosen rails alone");
 swap("Перила из префабов");swap("Закрыть");assert.ok(!listed());
 state.style.railFence=fence;
 if(isOpen())templates().props.onClick();
 swap("Подробно");
 assert.ok(isOpen(),"the detailed view keeps its own fold");
}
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
 buttons(renderRails()).find(b=>b.props.title==="Перила и скамейки").props.onClick();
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
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"a list that fits has no scroll");
 const railTypes=state.railTypes;
 state.railTypes=[{id:"FenceCityParkHigh01",label:"Парковые перила"},...Array.from({length:14},(_,i)=>({id:"FenceMore"+i,label:"Ограда "+i}))];
 assert.ok(findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"rail scroll");
 state.railTypes=railTypes;
 filter().props.onChange({target:{value:"кастом"}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Средняя перекладина"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Балясины"));
 assert.ok(!buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 filter().props.onChange({target:{value:"штак"}});
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Штакетник"));
 assert.ok(!buttons(renderRails()).some(b=>b.props.title==="Парковые перила"));
 assert.ok(buttons(renderRails()).some(b=>b.props.title==="Средняя перекладина"));
 assert.ok(!findRail(renderRails(),n=>n.props?.className==="pb-fencescroll"),"short rail list");
 assert.equal(findRail(renderRails(),n=>n.props?.className==="pb-fencerow").props.style.height,"36rem");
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
 const css=(await import("node:fs")).readFileSync(new URL("../UI/PierBuilder.css",import.meta.url),"utf8");
 assert.match(css,/\.pb-settings \{ min-height:360rem; \}/,"the CSS gives the panel its height, so it never grows and shrinks back");
 assert.match(css,/\.pb-samples,\.pb-folds,\.pb-railwin \{ height:360rem; \}/);
 assert.match(css,/\.pb-foldcut \{[^}]*overflow:hidden/,"an accordion is cut from the first frame");
 const views=[];const collect=n=>{if(!n||typeof n!=="object")return;if(n.tag?.name==="FoldScroll")views.push(n);(n.children||[]).forEach(collect)};collect(slots.Game());
 assert.equal(views.length,2,"one scroll for each accordion");
 assert.ok(views[1].children.filter(c=>String(c?.props?.className||"").includes("pb-foldhead")).length>=3,"the headings scroll together with the sections");
}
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
{
 // The line over the panel: a warning is red, a hint is not, and neither is what a button says under the cursor.
 const line=node=>Array.isArray(node)?node.map(line).find(Boolean):!node?.props?undefined:String(node.props.className||"").includes("pb-hint")?node:line(node.children);
 state.status="Понтон заходит на сушу, ему нужна вода";state.alarm=true;
 assert.ok(line(slots.Game()).props.className.includes("pb-alarm"));assert.ok(content(line(slots.Game())).includes("Понтон заходит"));
 state.alarm=false;assert.ok(!line(slots.Game()).props.className.includes("pb-alarm"));
 delete state.alarm;assert.ok(!line(slots.Game()).props.className.includes("pb-alarm"));
 console.log("PASS warnings are red, hints are not");
}
state.selected=4;state.status="Выбери начальную точку";
assert.ok(!content(slots.Game()).includes("Выбери начальную точку"));
assert.equal(slots.Game().props.className,"pb-window pb-info");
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
{
 const kept=state;
 const heads=()=>{const found=[];const walk=n=>{if(!n||typeof n!=="object")return;if(n.props?.className==="pb-facthead")found.push(content(n.children[0]).trim());(n.children||[]).flat().forEach(walk)};walk(slots.Game());return found};
 state={ready:true,active:true,selected:2,area:2901,height:1.23,heightTop:2.38,piles:177,benches:10,seats:10,price:94180,upkeep:3450,attraction:3,leisure:7,wellbeing:10,coverage:2400,capacity:850,efficiency:100,maintenance:64,visitors:12,visitorPlaces:80,style:{park:true,walking:true,color:1}};
 check(slots.Game());
 assert.deepEqual(heads(),["Содержание","Эффективность","Привлекательность для туристов","Обслуживание","Посетители"],"a park card lists the sections of the game's own park panel");
 assert.match(content(slots.Game()),/12 \/ 80/);
 assert.ok(content(slots.Game()).includes("1,2 – 2,4 м"),"the height counts from the land or the water");
 state.heightTop=1.24;assert.ok(content(slots.Game()).includes("1,2 м")&&!content(slots.Game()).includes(" – "),"an even height is one number");
 state.height=state.heightTop=-1;assert.ok(!content(slots.Game()).includes("-1"),"no closed contour, no height");
 Object.assign(state,{height:1.23,heightTop:2.38});
 assert.ok(!content(slots.Game()).includes("Стоимость строительства"),"a built pier is paid for, the price stays in the editor");
 assert.equal(find(slots.Game(),n=>n.props?.className==="pb-upkeepbar").children[0].props.style.width,"64%");
 assert.ok(JSON.stringify(slots.Game()).includes("pierLogo.png"),"the card carries the mod logo");
 buttons(slots.Game()).find(b=>b.props.title==="Показать на карте").props.onClick();
 assert.equal(events.at(-1),"focus","the marker button moves the camera to the pier");
 const ways=()=>buttons(slots.Game()).find(b=>b.props.title==="Маршруты к пирсу: пешком зелёные, машины голубые, велосипеды жёлтые");
 ways().props.onClick();assert.equal(events.at(-1),"routes","the button shows the ways to the pier");
 assert.ok(!ways().props.className.includes("pb-routeson"));state.routes=true;assert.ok(ways().props.className.includes("pb-routeson"),"it is lit while they are shown");state.routes=false;
 assert.match(content(slots.Game().children[0]),/Пирс № 2/,"a pier that cannot keep a name shows its number");
 state.nameable=true;
 const named=()=>find(slots.Game(),n=>typeof n.tag==="function"&&n.props?.id===2);
 assert.equal(named().props.name,"Пирс № 2");
 {
  const keep=window.React.useState;let draft=null;window.React.useState=()=>[draft,v=>{draft=v}];
  const field=()=>{const n=named();return n.tag(n.props).children[0]};
  field().props.onBlur();assert.notEqual(events.at(-1),"pierName:2:Пирс № 2","leaving the field untouched sends nothing");
  field().props.onChange({target:{value:" Старый: причал "}});field().props.onBlur();
  assert.equal(events.at(-1),"pierName:2:Старый: причал","the title is edited in place");
  window.React.useState=keep;
 }
 state.name="Старый причал";assert.equal(named().props.name,"Старый причал");
 state.confirming=true;assert.match(content(slots.Game()),/Удалить «Старый причал»/);state.confirming=false;
 Object.assign(state,{efficiency:-1,maintenance:-1,visitors:-1,visitorPlaces:-1});
 assert.equal(find(slots.Game(),n=>n.props?.className==="pb-upkeepbar").children[0].props.style.width,"0%");
 assert.ok(!content(slots.Game()).includes("-1"),"numbers the game does not give show a dash");
 state.style.park=false;check(slots.Game());assert.ok(!ways(),"without a park nobody is sent to the pier");
 assert.deepEqual(heads(),["Привлекательность для туристов"],"a pier without a park keeps the short card");
 assert.ok(!content(slots.Game()).includes("Стоимость строительства"));
 assert.ok(!content(slots.Game()).includes("Посетители")&&content(slots.Game()).includes("Содержание"));
 assert.ok(buttons(slots.Game()).some(b=>b.props.title==="Показать на карте"));
 state=kept;
}
console.log("PASS pier card, park sections, logo and focus button");


click("Удалить");assert.equal(events.at(-1),"remove");
state.confirming=true;click("Отмена");click("Удалить");
assert.deepEqual(events.slice(-2),["cancelRemove","confirm"]);
state.confirming=false;state.selected=0;state.editing=true;
click("Сброс настроек");assert.equal(events.at(-1),"reset");
state.confirming=true;state.confirmReset=true;
assert.match(JSON.stringify(slots.Game()),/Сбросить настройки/);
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
assert.match(content(columns[1]),/Перила и скамейки/);
assert.ok(!buttons(columns[1]).some(b=>b.props.title==="Табуреты"),"closed Перила и скамейки hides the benches");
openMisc();
assert.match(content(slots.Game().children[1].children[2].children.filter(Boolean)[1]),/Случайный спавн/,"the benches are in the second column");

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
assert.ok(!/\.pb-fences \{[^}]*max-height/.test(css),"the list of prefab rails is as tall as the panel lets it be");
 assert.ok(!css.includes("position:fixed"),"prefab rails no longer float over the panel");
 assert.ok(css.includes(".pb-summary,.pb-texturewin,.pb-railwin { width:369rem; }"),"the rail column keeps the third-column width");
 assert.ok(css.includes(".pb-contourwrap { position:relative; width:50rem; height:50rem;"),"contour thumbnails are small squares, six in a row");
 assert.ok(css.includes(".pb-contouron .pb-styleshade,.pb-contouron:hover .pb-styleshade { top:2rem; right:2rem; bottom:2rem; left:2rem; height:auto;"),"selected contour blue fills the button inside the border");
 assert.ok(css.includes(".pb-texturescale { width:78rem; }"),"scale button keeps a fixed width");
 assert.ok(css.includes(".pb-texturegrid { display:flex; flex-direction:row; flex-wrap:wrap;"),"detailed generator sliders use two columns");
 assert.ok(css.includes(".pb-texturegrid > .pb-muted,.pb-texturegrid > .pb-enabled,.pb-texturegrid > .pb-setting { width:163rem;"),"each generator slider keeps half the texture column");
 assert.ok(!css.includes("display:grid"),"the game panel does not use CSS grid");
 assert.ok(css.includes(".pb-summary,.pb-texturewin,.pb-railwin { width:369rem; }"),"the third column keeps one width for totals, texture settings and prefab rails");
 assert.ok(css.includes(".pb-texturegrid .pb-setting { flex-direction:column; align-items:stretch; justify-content:center; height:42rem;"),"generator regulators are low");
 assert.ok(css.includes(".pb-texturemap { position:relative; width:163rem; height:42rem;")&&css.includes(".pb-texturemap > img { display:block; width:163rem; height:163rem; }"),"the map is as large as a regulator and is cut, not squeezed");
 assert.ok(css.includes(".pb-texturemaptint img { margin:0!important; }"),"the color button centers its icon");
 assert.ok(css.includes(".pb-texturemaptint { position:absolute; top:4rem; right:4rem; width:22rem; height:20rem;"),"the color button sits in the corner of the map");
 assert.ok(css.includes(".pb-texturetip { position:absolute; left:0; bottom:100%; margin-bottom:4rem;"),"the hover map sits above the texture row");
 assert.ok(!/\.pb-textureblock \{[^}]*gap:/.test(css),"the hover map adds no gap under the texture row");
 assert.ok(css.includes(".pb-texturetipgen img { width:74rem; height:74rem;"),"generator hover map is half the file texture map");
 assert.ok(!css.includes("width:11rem; height:11rem;"),"generator card maps fill the button");
 assert.ok(css.includes(".pb-texturepic img { width:22rem; height:22rem;"),"texture cards keep the full button picture");
 assert.ok(css.includes(".pb-railmap { position:relative; width:118rem;")&&css.includes(".pb-railmap img { display:block; width:118rem; height:74rem;"),"the rail preview is one third of the totals column");
 assert.ok(css.includes("linear-gradient(180deg,#9aafc0,#6a8296)"),"the rail preview background is a blue-gray gradient");
 assert.ok(css.includes(".pb-railtintbtn { flex:0 0 auto; justify-content:center; width:28rem; height:28rem;")&&css.includes(".pb-woodquad > div { width:10rem; height:10rem; }"),"compact rail color is one icon as large as the rail buttons");
 assert.ok(!css.includes(".pb-railwin pb-texturewin"),"generator window is no longer a floating rail overlay");
 assert.ok(css.includes(".pb-foldhead { display:flex;")&&css.includes("width:100%; min-height:28rem; cursor:pointer;"),"accordion header is clickable across its full width");
 assert.ok(css.includes(".pb-foldhead:hover { background-color:#1a2530; }"),"accordion header darkens slightly on hover");
 assert.ok(css.includes(".pb-fold { display:flex;")&&css.includes("flex:1 1 auto;"),"accordion title fills the header beside the turn button");
 assert.ok(!css.includes(":not(")&&!/#[0-9a-f]+ [\d.]+(rem|%)? [\d.]+(rem|%)/.test(css),"the game knows neither :not() nor a gradient color with two positions");
 assert.ok(css.includes(".pb-textureline > .pb-boardturn { flex:0 0 auto;")&&/\.pb-texturerow \{[^}]*flex:1 1 0;/.test(css),"texture turn stays on the right of the texture row");
 assert.ok(css.includes(".pb-costs { width:312rem;"),"park card fits the zone hint and aligned sliders");
 assert.ok(css.includes(".pb-build .pb5-button { height:26rem;")&&css.includes(".pb-build .pb5-active { flex-grow:0;"),"the build buttons are as low as those of the pier card");
 assert.ok(css.lastIndexOf(".pb-statrow { min-height:18rem; }")>css.lastIndexOf("min-height:24rem; }")&&css.includes(".pb-stat .pb5-slider { height:18rem; }")&&css.includes(".pb-statrow strong { font-size:12rem!important; }"),"park card rows, sliders and their text are low");
 assert.ok(css.includes(".pb-statrain { display:flex;")&&css.includes("flex-wrap:wrap;"),"compact park indicators wrap as a train");
 assert.ok(css.includes(".pb-statrain > .pb-stat { margin:0; position:static; }"),"train tips span the indicator row");
 assert.ok(!css.includes(".pb-zonestat > div:first-child"),"park zone label matches the other indicator labels");
 assert.ok(css.includes(".pb-statrow > div:first-child { width:96rem;"),"indicator labels share one column");
 assert.ok(css.includes(".pb-body { align-items:stretch; }")&&/\.pb-snaps \{[^}]*align-self:flex-start/.test(css),"every block is as tall as the tallest one, the snap buttons keep their own height");
 // From the left edge to the icons of the game at 1880 of 1920.
 const wide=name=>Number([...css.matchAll(new RegExp("(?:^|\\n)\\."+name+" \\{ width:([\\d.]+)rem","g"))].at(-1)[1]);
 assert.ok(24+86+10+212+10+wide("pb-samples")+wide("pb-deck")+wide("pb-side")+10+wide("pb-costs")<=1860,"the panel stops before the icons of the game");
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
for(const [i,name] of ["Авто","Ступени","Пандус","Лестница"].entries()){
 const pick=()=>buttons(slots.Game()).find(b=>b.props.title==="Переход у новых входов: "+name.toLowerCase());
 state.style.climb=i;assert.ok(pick().props.className.includes("pb5-active"),name+" is shown as chosen");
 assert.ok(JSON.stringify(pick()).includes("/"+["auto","stairs","ramp","ladder"][i]),"new entrances are set by icons too");
 pick().props.onClick();assert.equal(events.at(-1),"climb:"+i);
}
delete state.style.climb;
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
 const folds=()=>buttons(render().children[1].children[2].children.filter(Boolean)[1]).filter(b=>String(b.props?.className||"").includes("pb-fold"));
 assert.deepEqual(folds().map(b=>b.props.title),["Настил и контур","Опоры и подкосы","Перила и скамейки"],"detailed view folds the deck sections");
 assert.ok(!buttons(render()).some(b=>b.props.title==="Средняя перекладина"),"Перила и скамейки starts closed");
 folds().find(b=>b.props.title==="Перила и скамейки").props.onClick();
 assert.ok(buttons(render()).some(b=>b.props.title==="Средняя перекладина"),"opening Перила и скамейки shows the rails");
 assert.ok(!textureCard("Сосна"),"opening Перила и скамейки closes the deck section");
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
 const supportPick=find(render(),n=>String(n.props?.className||"").includes("pb-textureline"));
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
 const arrow=title=>buttons(render()).find(b=>b.props.title===title).props;
 const levelRow=()=>find(render(),n=>n.props?.className==="pb-levelrow");
 state.liftStep=5;state.style.level=-.62;
 assert.ok(JSON.stringify(levelRow()).includes("-0,62 м")&&!find(render(),n=>n.props?.field==="level"),"the detailed height keeps hundredths and has no slider");
 arrow("Поднять контур").onClick();assert.equal(events.at(-1),"level:-0.57","up by the lift step");
 arrow("Опустить контур").onClick();assert.equal(events.at(-1),"level:-0.67","down by it");
 buttons(levelRow()).find(b=>String(b.props.className).includes("pb-liftstep")).props.onClick();
 assert.equal(events.at(-1),"liftStep","the step is changed beside the height too");
 delete state.liftStep;delete state.style.level;
 view().props.onClick();
 arrow("Поднять контур").onClick();
 assert.equal(events.at(-1),"level:0.5","the compact contour height goes up by the lift step");
 arrow("Опустить контур").onClick();
 assert.equal(events.at(-1),"level:-0.5","and down by it");
 state.liftStep=5;state.style.level=.3;arrow("Опустить контур").onClick();
 assert.equal(events.at(-1),"level:0.25","as fine as the lift step");
 state.style.level=5;const seen=events.length;arrow("Поднять контур").onClick();
 assert.equal(events.length,seen,"the highest contour goes no higher");
 delete state.liftStep;delete state.style.level;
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
 buttons(render()).find(b=>String(b.props.title||"").startsWith("Переход у новых входов: авто")).props.onClick();
 assert.equal(events.at(-1),"climb:1","the compact button steps through the ways");
 state.style.climb=3;buttons(render()).find(b=>String(b.props.title||"").startsWith("Переход у новых входов: лестница")).props.onClick();
 assert.equal(events.at(-1),"climb:0","after the ladder comes the automatic choice");delete state.style.climb;
 assert.ok(zoneControl(render(),"tileSize"),"compact view keeps the park card sliders");
 const twin=()=>{const found=[];const walk=n=>{if(!n||typeof n!=="object")return;if(String(n.props?.className||"").startsWith("pb-column"))found.push(n);(n.children||[]).forEach(walk)};walk(render());return found};
 assert.ok(!content(render()).includes("Итог")&&!content(render()).includes("Высота настила"),"compact view has no totals");
 assert.equal(twin().length,3,"the furniture has the third column, with or without a marina");
 for(const part of ["Настил и контур","Сваи","Подкосы","Перила"])assert.ok(content(twin()[1]).includes(part),part+" stays in the second column");
 assert.ok(!content(twin()[1]).includes("Опоры и подкосы"),"the compact supports need no heading: their switches name them");
 {const tone=buttons(twin()[1]).find(b=>String(b.props.title||"").startsWith("Тон древесины"));assert.ok(tone.props.title.includes("%")&&!content(tone).includes("%"),"the compact tone shows a bare number, the hint keeps the percent");}
 assert.ok(!content(twin()[1]).includes("Скамейки")&&content(twin()[2]).includes("Скамейки")&&content(twin()[2]).includes("Случайный спавн"),"the furniture moved to the third column");
 assert.ok(!find(render(),n=>String(n.props?.className||"").includes("pb-statrain")),"the archived compact park train stays off");
 assert.equal(zoneControl(render(),"tileSize").props.value,50);
 assert.ok(textureCard("Сосна"),"compact view keeps the deck texture cards");
 assert.ok(buttons(render()).some(b=>b.props.title==="Развернуть текстуру опор на 90°"),"compact view keeps the support texture row");
 state.textureEdit=2;state.textureSide="deck";state.textures=[{name:"Мелкое",preset:true,photo:1},{name:"Дуб",preset:true,photo:2},{name:"Сосна",preset:true,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1}];
 assert.ok(!JSON.stringify(render()).includes("Применить цвет"),"the compact view has no apply-color switch either");
 assert.ok(JSON.stringify(render()).includes("Волокно"),"compact generator settings stay open for that check");
 assert.ok(content(twin()[1]).includes("Настил и контур")&&content(twin()[2]).includes("Волокно"),"deck texture settings cover the third column");
 state.textureSide="post";
 assert.ok(content(twin()[1]).includes("Сваи")&&content(twin()[2]).includes("Волокно"),"support texture settings leave the supports in sight");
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
 {
  const head=find(render(),n=>n.props?.className==="pb-railhead"),row=head.children.filter(Boolean);
  assert.equal(row[1].props.title,"Цвет перил","the color stands right after the rail switch, in the same row");
  const quad=()=>find(render(),n=>n.props?.className==="pb-woodquad");
  const set=state.style.railColorSet,color=state.style.railColor;
  state.style.railColorSet=false;
  assert.deepEqual(quad().children.map(n=>n.props.style.backgroundColor),["#e3be8a","#c56a3c","#593728","#485055"],"four woods stand for the palette");
  Object.assign(state.style,{railColorSet:true,railColor:6});assert.ok(!quad(),"a chosen color shows itself");
  Object.assign(state.style,{railColorSet:set,railColor:color});
 }
assert.ok(!JSON.stringify(render()).includes("\"pb-railname\""),"compact view does not print the prefab name");
assert.ok(!JSON.stringify(render()).includes("Парковые перила"),"compact view leaves the selected prefab name off the panel");
 assert.ok(!buttons(render()).some(b=>b.props.title==="Цвет перил: Кедр"),"compact view hides the rail palette until the icon is pressed");
 buttons(render()).find(b=>b.props.title==="Цвет перил").props.onClick();
 assert.ok(buttons(render()).some(b=>b.props.title==="Цвет перил: Кедр"),"pressing the compact rail color icon shows the palette below");
 buttons(render()).find(b=>b.props.title==="Цвет перил").props.onClick();
 state.style.railFence="custom";
 assert.ok(!JSON.stringify(render()).includes("Перила и скамейки"),"compact view does not use the detailed Перила и скамейки heading");
 assert.ok(!zoneControl(render(),"textureGrain"),"compact view keeps generator sliders in the texture window");
 assert.equal(twin().slice(1).flatMap(buttons).filter(b=>String(b.props?.className||"").includes("pb-fold")).length,0,"the compact second and third columns have no accordion");
 assert.ok(content(twin()[0]).includes("Preview")&&buttons(twin()[0]).some(b=>b.props.title==="Preview"),"the first column folds in the compact view too");
 assert.ok(!JSON.stringify(twin().slice(1)).includes("pb-railmap"),"the compact rail preview left the second column");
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
  assert.deepEqual(seek(tree,n=>n.props?.className==="pb-berth").map(flat),compact?[]:[m.capacity+" мест",m.filled+" заполнено",m.visible+" видно"],name+" counts stand in the detailed view alone");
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
   assert.deepEqual(press(tree,title),[],name+" "+title+" only filters");
   const shown=()=>buttons(slots.Game()).filter(b=>/^pb-boat( |$)/.test(String(b.props.className))).length;
   assert.equal(shown(),size.count||m.boats.length,name+" "+title+" cards");
   if(size.count){press(slots.Game(),title);assert.equal(shown(),m.boats.length,name+" "+title+" a second click shows all")}
   const tick=buttons(tree).find(b=>/^(Выбрать все|Снять выбор) · /.test(b.props.title||"")&&b.props.title.includes(title)),before=events.length;
   tick.props.onClick();
   assert.deepEqual(events.slice(before),size.count?[to+"size:"+id]:[],name+" "+title+" the box picks the size");
   assert.equal(tick.props.title.startsWith("Снять"),size.count>0&&size.picked===size.count,name+" "+title+" box");
   const button=buttons(tree).find(b=>String(b.props.title||"").startsWith(title));
   assert.equal(flat(button).trim()==="",compact,name+" "+title+" is a picture in the compact view");
  }
  const random=buttons(tree).find(b=>b.props.title==="Случайный выбор судов");
  assert.equal(flat(random).trim()==="",compact,name+" the random choice is a picture and a switch in the compact view");
  assert.equal(seek(tree,n=>n.props?.className==="pb-compactrow pb-marinalevels"&&(n.children||[]).includes(random)).length,compact?1:0,name+" it shares the row with the fill and the interval");
  assert.equal(seek(tree,n=>String(n.props?.className||"").startsWith("pb-marinarow")).length,compact?1:2,name+" the compact view keeps sides, lie and sizes in one row");
  const cards=buttons(tree).filter(b=>String(b.props.className).startsWith("pb-boat"));
  assert.equal(cards.length,m.boats.length,name+" cards");
  [...m.boats].sort((a,b)=>a.length-b.length).forEach((boat,i)=>{
   assert.equal(cards[i].props.className.includes("pb-boaton"),boat.picked);
   // The compact card is a picture alone, so its state stands in the hint.
   const told=compact?cards[i].props.title:flat(cards[i]);
   assert.equal(told.includes("нет в игре"),boat.state==="missing");
   assert.equal(told.includes("размеры изменились"),boat.state==="changed");
   if(compact){
    assert.equal(flat(cards[i]).trim(),"",name+" compact card has no words");
    assert.equal(cards[i].props.className.includes("pb-boatchanged"),boat.state==="changed");
    assert.ok(cards[i].props.title.startsWith(boat.name));
   }
   assert.equal(cards[i].props.title.includes("осадка неизвестна"),boat.draft<0);
   assert.ok(cards[i].props.title.includes("без миниатюры"),"no thumbnail is told");
   const n=events.length;cards[i].props.onClick();assert.deepEqual(events.slice(n),[to+"type:"+boat.key]);
  });
  // Every note of the model has its text here, and every closed place its reason.
  assert.equal(seek(tree,n=>String(n.props?.className||"")==="pb-note pb-warning").length,m.notes.length,name+" notes");
  const totals=seek(tree,n=>String(n.props?.className||"").includes(compact?"pb-more":"pb-summary"));
  assert.equal(seek(totals[0],n=>n.props?.className==="pb-berth").length,compact?0:3,name+" counts stand with the totals");
  if(m.blocked.length)assert.equal(words.includes("Закрыто мест "+m.blocked.reduce((sum,b)=>sum+b.count,0)+" из "+m.places),!compact,name+" closed places");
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
 assert.ok(flat(ashore).includes("Марина")&&!flat(ashore).includes("Места у пирса")&&buttons(ashore).some(b=>b.props.title==="Поднять контур"));
 assert.deepEqual(press(ashore,"Понтон 2"),["contour:1"]);
 assert.deepEqual(press(ashore,"Новый контур на сваях"),["addContour:piles"]);
 assert.deepEqual(press(ashore,"Новый понтон"),["addContour:pontoon"],"each kind has a plus of its own");
 const pluses=tree=>buttons(tree).filter(b=>String(b.props.className).includes("pb-contouradd"));
 assert.deepEqual(pluses(ashore).map(b=>["/pile.svg","/pontoon.svg"].map(file=>JSON.stringify(b).includes(file))),[[true,false],[false,true]],"the pictures tell the pluses apart");
 for(const name of ["pile","pontoon"])assert.ok(existsSync(new URL("../images/pierbuilder/"+name+".svg",import.meta.url)),"the plus has its picture: "+name);
 pier.adding=true;pier.addingKind="pontoon";
 assert.deepEqual(pluses(show(samples["marina"],true)).map(b=>b.props.className.includes("pb-contouradding")),[false,true],"only the plus of the kind being drawn is lit");
 delete pier.adding;delete pier.addingKind;
 pier.contours=[{name:"1",kind:"piles",on:false},{name:"2",kind:"pontoon",on:true}];
 const afloat=show(samples["marina"],true);
 assert.ok(flat(afloat).includes("Марина")&&!flat(afloat).includes("Места у пирса")&&flat(afloat).includes("вода")&&!buttons(afloat).some(b=>b.props.title==="Поднять контур"));
 assert.equal(seek(afloat,n=>String(n.props?.src||"").endsWith("/contourPontoon.svg")).length,1,"a pontoon has its own picture");
 assert.ok(!flat(afloat).includes("На сваях")&&!flat(ashore).includes("contourKind"),"no buttons change the kind of a ready contour");
 const deckOf=()=>{show(samples["marina"],false);openFold("Настил и контур");return slots.Game();};
 // Nothing under a pontoon to set, and its height counts from the water once the game sends it.
 for(const compact of [false,true]){
  const words=flat(show(samples["marina"],compact));
  assert.ok(!words.includes("Подкосы")&&!words.includes("Опоры и подкосы")&&!words.includes("Шаг свай"),"no piles under a pontoon");
 }
 pier.style.overWater=.35;
 const height=deckOf();
 assert.ok(flat(height).includes("Над водой")&&!flat(height).includes("по уровню воды"));
 assert.deepEqual(press(show(samples["marina"],true),"Поднять понтон"),["overWater:0.4"]);
 assert.deepEqual(press(show(samples["marina"],true),"Опустить понтон"),["overWater:0.3"]);
 pier.style.overWater=1;assert.deepEqual(press(show(samples["marina"],true),"Поднять понтон"),[],"the highest");
 pier.style.overWater=.35;
 pier.contours[1].note="Понтон лежит на суше";
 const stranded=show(samples["marina"],false);
 assert.ok(flat(stranded).includes("Понтон лежит на суше")&&buttons(stranded).find(b=>b.props.title==="Понтон 2").props.className.includes("pb-contourbad"),"why it cannot stand there");
 pier.contours[0].on=true;pier.contours[1].on=false;
 assert.ok(!flat(show(samples["marina"],false)).includes("Понтон лежит на суше")&&!flat(deckOf()).includes("Над водой"),"a contour on piles keeps its own settings");
 pier.adding=true;pier.addingKind="pontoon";
 assert.ok(flat(deckOf()).includes("Над водой"),"the settings are of the pontoon being drawn");
 delete pier.adding;delete pier.addingKind;delete pier.style.overWater;
 // Mooring posts take the place of the rails, and only at a pontoon.
 {
  const old=pier.style,look=compact=>{const tree=show(samples["marina"],compact);if(compact)return tree;openFold("Швартовка и мебель");return slots.Game();};
  pier.style={...old,railFence:"custom",railParts:true,railBar:true};
  for(const c of pier.contours){c.on=c.kind==="pontoon";delete c.note;}
  assert.ok(buttons(show(samples["marina"],true)).some(b=>flat(b).trim()==="Перила"),"rails until the game sends the posts");
  Object.assign(pier.style,{moorPosts:true,moorStep:5,moorHeight:.6});
  for(const compact of [false,true]){
   const tree=look(compact),row=buttons(tree).find(b=>flat(b).includes("Швартовые стойки"));
   assert.ok(row&&!buttons(tree).some(b=>flat(b).trim()==="Перила"&&b.props.className.includes("pb-switchrow"))&&!flat(tree).includes("Preview"),"posts and no rails");
   const n=events.length;row.props.onClick();assert.deepEqual(events.slice(n),["moorPosts"]);
  }
  assert.ok(flat(look(false)).includes("Высота стоек"));
  for(const compact of [false,true]){const row=buttons(look(compact)).find(b=>flat(b).includes("Направляющие сваи")),n=events.length;row.props.onClick();assert.deepEqual(events.slice(n),["guidePiles"]);}
  // The piles have a height, the posts a step, unless the boats set it.
  const boats=samples["marina"].on;
  for(const compact of [false,true]){
   const has=title=>{const tree=look(compact);return flat(tree).includes(title)||buttons(tree).some(b=>String(b.props.title||"").startsWith(title));};
   assert.ok(!has("Высота свай"),"no pile height until the game sends it");
   pier.style.pileHeight=2;assert.ok(has("Высота свай"));
   pier.style.guidePiles=false;assert.ok(!has("Высота свай"),"no height without the piles");pier.style.guidePiles=true;
   samples["marina"].on=true;assert.ok(!has("Шаг стоек")&&has("Высота стоек"),"the boats set the step");
   assert.equal(flat(look(false)).includes("Стойки стоят между судами"),true);
   samples["marina"].on=false;assert.ok(has("Шаг стоек")&&!flat(look(false)).includes("Стойки стоят между судами"));
   samples["marina"].on=boats;delete pier.style.pileHeight;
  }
  pier.style.pileHeight=2;assert.deepEqual(press(look(true),"Высота свай"),["pileHeight:2.5"]);delete pier.style.pileHeight;
  // Whether the boards of a walkway turn with it: only at a walkway, and once the game sends it.
  {
   const deck=compact=>{const tree=show(samples["marina"],compact);if(compact)return tree;openFold("Настил и контур");return slots.Game();},title="Доски по поворотам";
   const key=compact=>buttons(deck(compact)).find(b=>b.props.title===title);
   const was=pier.walkway;pier.walkway=true;for(const compact of [false,true])assert.ok(!key(compact),"no setting until the game sends it");
   for(const on of [true,false])for(const compact of [false,true]){
    pier.turnBoards=on;const b=key(compact),n=events.length;assert.ok(b,"the setting of a walkway");assert.equal(b.props.className.includes("pb5-active"),on);
    b.props.onClick();assert.deepEqual(events.slice(n),["turnBoards"]);
    const all=JSON.stringify(deck(compact));assert.ok(all.indexOf(title)<all.indexOf("Развернуть доски на 90°")&&all.indexOf(title)<all.indexOf("Ширина доски"),"in the heading, before the turn of the boards");
   }
   pier.walkway=false;for(const compact of [false,true])assert.ok(!key(compact),"a contour has no turns");
   pier.walkway=was;delete pier.turnBoards;
  }
  // A pontoon has no overhang to set.
  const overhang=compact=>{const tree=show(samples["marina"],compact);if(!compact)openFold("Настил и контур");return buttons(compact?tree:slots.Game()).some(b=>String(b.props.title||"").startsWith("Вынос борта"))||flat(compact?tree:slots.Game()).includes("Вынос борта");};
  assert.ok(!overhang(true)&&!overhang(false),"no overhang at a pontoon");
  for(const c of pier.contours)c.on=c.kind==="piles";
  assert.ok(overhang(true),"a pier on piles keeps it");
  for(const c of pier.contours)c.on=c.kind==="pontoon";
  // Loungers instead of the benches, again only once the game knows them.
  assert.ok(buttons(look(false)).some(b=>b.props.title==="Табуреты"),"benches until the game sends the loungers");
  Object.assign(pier.style,{loungers:1,loungerLayout:2,loungerStep:2.5,loungerRows:12,loungerTurn:30,loungerNoise:3,parasols:true,parasolKinds:2});
  for(const compact of [false,true]){
   const tree=look(compact),named=t=>buttons(tree).find(b=>String(b.props.title).startsWith(t)),on=t=>named(t).props.className.includes("pb5-active");
   assert.ok(!named("Табуреты")&&!buttons(tree).some(b=>String(b.props.title).includes("GardenBench")),"no benches on a pontoon");
   assert.ok(on("С подлокотниками")&&!on("Складной")&&on("Шахматный порядок")&&!on("Линия")&&!named("Два ряда"));
   assert.deepEqual(press(tree,"С подушкой"),["loungers:4"]);
   assert.ok(on("Зонт 02")&&!on("Зонт 01")&&!on("Зонт 03"),"the kinds of umbrellas");assert.deepEqual([press(tree,"Зонт 01"),press(tree,"Зонт 03")],[["parasols:1"],["parasols:4"]]);
   // The window of the arrangement opens with a click on it, in the third column.
   const win=()=>JSON.stringify(slots.Game()).includes("pb-loungewin");
   assert.ok(!win());assert.deepEqual(press(slots.Game(),"Шахматный порядок"),[]);assert.ok(win(),"the window");
   const text=flat(slots.Game());for(const word of ["Расстановка шезлонгов","Ряды","Плотность","Угол","Шум поворота","Шум смещения","Показано 4 из 12 рядов"])assert.ok(text.includes(word),word);
   assert.ok(!text.includes("Итог")||compact,"the totals give way");
   assert.ok(text.includes("Между рядами")&&JSON.stringify(slots.Game()).includes('"low":"авто"'),"the way between the rows");
   assert.deepEqual([press(slots.Game(),"От края"),press(slots.Game(),"От центра")],[["loungerEdge:1"],["loungerEdge:0"]]);
   const start=()=>JSON.stringify(slots.Game()).includes("pb-loungestart pb-muted");assert.ok(start(),"nothing to choose from edge to edge");
   const reopen=()=>{look(compact);press(slots.Game(),"Шахматный порядок");assert.ok(win(),"open again");};
   pier.style.loungerGap=2;reopen();assert.ok(!start(),"the start of the rows");delete pier.style.loungerGap;reopen();assert.ok(start());
   assert.deepEqual([press(slots.Game(),"Повернуть на 1° по"),press(slots.Game(),"Повернуть на 1° против")],[["loungerTurn:31"],["loungerTurn:29"]]);
   assert.deepEqual(press(slots.Game(),"Сбросить расстановку"),["loungerReset"]);
   assert.deepEqual(press(slots.Game(),"Линия"),["loungerLayout:0"]);assert.ok(win(),"another arrangement keeps it");
   const cross=slots.Game();buttons(cross).filter(b=>b.props.title==="Закрыть").at(-1).props.onClick();assert.ok(!win(),"closed");
  }
  for(const c of pier.contours)c.on=c.kind==="piles";
  assert.ok(buttons(show(samples["marina"],true)).some(b=>b.props.title==="Табуреты"),"a contour on piles keeps its benches");
  assert.ok(!flat(show(samples["marina"],true)).includes("Швартовые стойки"),"a contour on piles keeps its rails");
  // The furniture of a pier: a section beside the benches, once the game can put it there.
  const named=(tree,title)=>buttons(tree).find(b=>String(b.props.title||"").startsWith(title));
  assert.ok(!named(show(samples["marina"],true),"Складной")&&!named(show(samples["marina"],false),"Мебель"),"no furniture until the game takes it");
  pier.pierFurniture=true;
  {const tree=show(samples["marina"],true);assert.ok(named(tree,"Табуреты")&&named(tree,"Складной")&&named(tree,"Зонт 01"),"benches and loungers together");}
  show(samples["marina"],false);openFold("Мебель");
  {const tree=slots.Game();assert.ok(named(tree,"Складной")&&!named(tree,"Табуреты"));assert.deepEqual(press(tree,"Складной"),["loungers:2"]);}
  openFold("Перила и скамейки");assert.ok(named(slots.Game(),"Табуреты")&&!named(slots.Game(),"Складной"),"the benches stay with the rails");
  for(const c of pier.contours)c.on=c.kind==="pontoon";
  assert.ok(!named(show(samples["marina"],false),"Мебель"),"a pontoon has one section for both");
  delete pier.pierFurniture;
  pier.style=old;
 }
 // The very first contour.
 pier.contours=[];assert.equal(pluses(show(samples["marina"],true)).length,0);
 pier.pontoons=true;
 assert.deepEqual(pluses(show(samples["marina"],true)).map(b=>b.props.className.includes("pb-contouradding")),[true,false],"piles unless told otherwise");
 pier.addingKind="pontoon";
 assert.deepEqual(pluses(show(samples["marina"],true)).map(b=>b.props.className.includes("pb-contouradding")),[false,true]);
 delete pier.addingKind;delete pier.pontoons;
 pier.contours=before;
 const sheet=readFileSync(new URL("../UI/PierBuilder.css",import.meta.url),"utf8");
 assert.ok(sheet.includes(".pb-more { width:369rem; }")&&sheet.indexOf(".pb-more {")>sheet.lastIndexOf(".pb-deck { width"),"the panel is as wide in the compact view");
 // Its headings stand as close as the ones of the second column: no spacer before the marina.
 assert.equal(seek(seek(ashore,n=>String(n.props?.className||"").includes("pb-more"))[0],n=>n.props?.className==="pb-gap").length,0,"no spacer in the third column");
 assert.ok(sheet.includes(".pb-supports { margin:5rem 0 2rem; }"),"the third column spaces its headings like the second");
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
 assert.match(flat(columnsOf(true)[2]),/Марина.*75 %.*3 м/s);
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
const givenNames=/Стиль \d|Причал|Старый причал|^Понтон лежит на суше$/;
assert.ok(shownBefore.size>200,"views in English "+shownBefore.size);
assert.deepEqual([...untold].filter(text=>!givenNames.test(text)),[],"Russian left in the English panel");
console.log("PASS "+shownBefore.size+" views of the panel in English");

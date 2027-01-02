// UI Live: the panel of the mod from its present code, used by hand in a window and put on the canvas as a picture that remembers its state.
import {W,H,state,card,item,setSelection} from "./state.js";
import {status} from "./dom.js";
import {picture} from "./items.js";
import {answerOf} from "./files.js";
import {draw} from "./view.js";

const presets=[
  {title:"Подробная панель",face:"panel-detailed",hooks:{}},
  {title:"Компактная панель",face:"panel-compact",hooks:{compact:true}},
  {title:"Входы",face:"entrances",hooks:{sampleTab:{detailed:"Входы",compact:""}},part:{css:".pb-column",n:0}},
  {title:"Текстура",face:"texture",hooks:{},edit:state=>{state.textureEdit=4;state.textureSide="deck"}},
  {title:"Парк",face:"park",hooks:{},part:{css:".pb-costs",n:0}},
  {title:"Марина",face:"marina",hooks:{deckFold:3},part:{css:".pb-settings",n:0}},
  {title:"Карточка парка",card:"park",hooks:{}},
  {title:"Карточка пирса",card:"pier",hooks:{}}
];
const box=document.getElementById("ui"),frame=document.getElementById("uiFrame"),put=document.getElementById("uiPut"),lang=document.getElementById("uiLang");
const list=document.getElementById("uiPresets");
let layer=null,title="",busy=false,stamp="";
list.innerHTML=presets.map((one,index)=>`<button data-preset="${index}" title="${one.title}">${one.face?`<span class="uiface" style="background-image:url('/docs/readme/${one.face}.png')"></span>`:'<span class="uiface"></span>'}<span>${one.title}</span></button>`).join("");
const mock=()=>frame.contentWindow.uiMock;
async function ready(){
  for(let i=0;i<150;i++){
    if(frame.contentDocument?.documentElement.dataset.ready&&frame.contentWindow.location.search===new URL(frame.src).search)return;
    await new Promise(done=>setTimeout(done,100));
  }
  throw new Error("Панель не открылась: проверьте UI/PierBuilder.mjs и UI/panel");
}
let visit=0;
async function show(language,kind,prepare){
  const own=++visit;
  lang.value=language;put.disabled=true;frame.style.visibility="hidden";
  frame.src=location.origin+`/tools/store-editor/panel.html?lang=${language}&visit=${own}`+(kind?"&card="+kind:"");
  try{
    await ready();
    if(own!==visit)return;
    await prepare(mock());
    if(own!==visit)return;
    mock().changed=tools;
    frame.style.visibility="";put.disabled=busy;tools();
  }catch(error){if(own===visit)say(error.message)}
}
const say=text=>{document.getElementById("uiNote").textContent=text};
function tools(){
  const live=mock(),mode=live.mode(),mark=live.mark();
  document.getElementById("uiPart").classList.toggle("primary",mode==="part");
  document.getElementById("uiMark").classList.toggle("primary",mode==="mark");
  document.getElementById("uiWhole").disabled=document.getElementById("uiWider").disabled=!live.part();
  document.getElementById("uiMarkSet").hidden=!mark;
  document.getElementById("uiRing").checked=!!mark?.ring;
  document.getElementById("uiCursor").checked=!!mark?.cursor;
  say(mode==="part"?"Щёлкните часть панели, которая нужна на картинке.":mode==="mark"?"Щёлкните кнопку или строку, на которую надо показать.":live.part()?"На картинку попадёт часть в пунктирной рамке.":"На картинку попадёт вся панель.");
}
export const uiBusy=()=>busy;
export const uiOpen=()=>!box.hidden;
export function closeUi(){visit++;box.hidden=true;frame.removeAttribute("src");layer=null}
function openPreset(one){
  layer=null;title=one.title;put.textContent="Вставить";box.hidden=false;fit();say("Открываю панель…");
  show("en",one.card,live=>{if(one.edit)live.change(one.edit);return live.apply({hooks:one.hooks,part:one.part})});
}
export function openLayer(entry){
  layer=entry;title=entry.ui.title;put.textContent="Обновить слой";box.hidden=false;fit();say("Открываю панель…");
  show(entry.ui.setup.lang,null,live=>live.apply(entry.ui.setup));
}
// The panel is wider than the window may be, so it is shown smaller, never larger.
function fit(){
  const room=document.getElementById("uiRoom"),scale=Math.min(1,room.clientWidth/1900,room.clientHeight/620);
  Object.assign(frame.style,{width:room.clientWidth/scale+"px",height:room.clientHeight/scale+"px",transform:`scale(${scale})`});
}
window.addEventListener("resize",()=>{if(uiOpen())fit()});
const shoot=setups=>answerOf(fetch("/api/ui",{method:"POST",headers:{"content-type":"application/json"},body:JSON.stringify({setups})}));
// The layer keeps its place and its scale, also when the picture has become larger or smaller.
function renew(entry,shot){
  const scale=entry.w/entry.ui.w;
  entry.src=shot.src;entry.w=Math.round(shot.w*scale);entry.h=Math.round(shot.h*entry.h/entry.ui.h);
  Object.assign(entry.ui,{w:shot.w,h:shot.h,stamp:shot.stamp});
  stamp=shot.stamp;
}
async function work(text,job){
  if(busy)return;
  busy=true;put.disabled=true;listUi();status(text);
  try{await job()}catch(error){status(error.message);if(uiOpen())say(error.message)}
  busy=false;put.disabled=false;listUi();
}
put.onclick=()=>work("Снимаю панель…",async()=>{
  const setup=mock().setup(),target=layer,home=card(),name=title;
  say("Снимаю панель…");
  const [shot]=await shoot([setup]);
  if(shot.error)throw new Error(shot.error);
  if(target){target.ui.setup=setup;renew(target,shot)}
  else{
    const scale=Math.min(1,W*.73/shot.w,H*.74/shot.h),w=Math.round(shot.w*scale),h=Math.round(shot.h*scale);
    const entry={...picture(shot.src,Math.round((W-w)/2),Math.round((H-h)/2),w,h),radius:0,stroke:0,shareStroke:false,ui:{title:name,setup,w:shot.w,h:shot.h,stamp:shot.stamp}};
    home.items.push(entry);stamp=shot.stamp;
    if(card()===home)setSelection([entry.id]);
  }
  closeUi();draw();status(target?"Слой обновлён":"Панель вставлена");
});
const layers=()=>[...state.cards,state.cover].flatMap(one=>one.items.filter(entry=>entry.ui));
export const uiStale=entry=>!!stamp&&entry.ui.stamp!==stamp;
export const retake=entries=>work("Переснимаю панели: "+entries.length+"…",async()=>{
  const shots=await shoot(entries.map(entry=>entry.ui.setup));
  let failed=0;
  shots.forEach((shot,i)=>{if(shot.error)failed++;else renew(entries[i],shot)});
  draw();
  status(failed?`Не удалось переснять: ${failed}. ${shots.find(shot=>shot.error).error}`:"Панели пересняты: "+entries.length);
});
const all=document.getElementById("uiAll");
all.onclick=()=>retake(layers());
export function listUi(){
  const own=layers(),old=own.filter(uiStale).length;
  document.getElementById("uiCount").textContent=own.length||"";
  all.hidden=!own.length;all.disabled=busy;
  all.textContent="Переснять все: "+own.length;
  document.getElementById("uiOld").textContent=old?"Интерфейс изменился после съёмки, устарело: "+old:"";
}
export async function learnStamp(){
  const answer=await answerOf(fetch("/api/ui"));
  stamp=answer.stamp;
  if(!answer.fonts)status("Шрифты игры не найдены, панель будет с обычным шрифтом");
  listUi();
}
// The code of the panel may have changed while the editor was in the background.
window.addEventListener("focus",()=>learnStamp().then(()=>{if(item()?.ui&&!uiOpen())draw()}).catch(()=>{}));
list.onclick=event=>{const button=event.target.closest("[data-preset]");if(button&&!busy)openPreset(presets[button.dataset.preset])};
document.getElementById("uiClose").onclick=closeUi;
lang.onchange=()=>{const setup=mock().setup();setup.lang=lang.value;show(lang.value,null,live=>live.apply(setup))};
const act=(id,job)=>{document.getElementById(id).onclick=()=>{job(mock());tools()}};
act("uiPart",live=>live.choose("part"));
act("uiMark",live=>live.choose("mark"));
act("uiWhole",live=>live.whole());
act("uiWider",live=>live.wider());
act("uiMarkDrop",live=>live.setMark(null));
for(const [id,key] of [["uiRing","ring"],["uiCursor","cursor"]])document.getElementById(id).onchange=event=>{const live=mock();live.setMark({...live.mark(),[key]:event.target.checked});tools()};

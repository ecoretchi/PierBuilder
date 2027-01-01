// Loading, saving and exporting through the server.
import {state,defaultStroke,coverOf,partLogos} from "./state.js";
import {status,safe} from "./dom.js";
import {draw} from "./view.js";
import {starter} from "./items.js";
import {paint} from "./render.js";
import {fitLogo} from "./logo.js";
import {lostIn} from "./images.js";

const layout=()=>JSON.stringify({stroke:state.stroke,cards:state.cards});
// The cover goes to the repository without the cards, so it keeps the shared edge it is drawn with.
const coverText=()=>JSON.stringify({stroke:state.stroke,items:state.cover.items},null,1);
let saved=null,savedLogo=null,savedCover=null,broken=false;
export async function answerOf(request){
  const answer=await request,result=await answer.json().catch(()=>null);
  if(!answer.ok)throw new Error(result?.error||"Сервер ответил "+answer.status);
  return result;
}
// Reads the layout. When the file exists but cannot be read, the editor stays shut, so nothing overwrites it.
export async function load(){
  try{
    const file=await answerOf(fetch("/api/cards"));
    state.library=await answerOf(fetch("/api/library"));
    if(Array.isArray(file)&&file.length)state.cards=file;
    else if(file&&Array.isArray(file.cards)&&file.cards.length){state.cards=file.cards;state.stroke={...defaultStroke(),...file.stroke}}
    else state.cards=starter();
    const one=await answerOf(fetch("/api/logo"));
    state.logo=fitLogo(one.logo);state.version=one.version;
    state.cover=coverOf(await answerOf(fetch("/api/cover")));
    saved=layout();savedLogo=JSON.stringify(state.logo);savedCover=coverText();
    // After the mark: layers that have just got a look of their own are there to be saved.
    partLogos();
    return true;
  }catch(error){
    broken=true;
    document.body.classList.add("broken");
    // All the rest is hidden then, the line has to stay.
    document.querySelector("header").append(document.getElementById("status"));
    status("Раскладка не открылась, файл не тронут. "+error.message);
    return false;
  }
}
const send=(path,body)=>answerOf(fetch(path,{method:"PUT",headers:{"content-type":"application/json"},body}));
// The logo and the cover.
export async function saveLogo(){
  const logo=JSON.stringify(state.logo),cover=coverText();
  if(logo!==savedLogo){await send("/api/logo",logo);savedLogo=logo}
  if(cover!==savedCover){await send("/api/cover",cover);savedCover=cover}
}
async function save(){
  await saveLogo();
  const body=layout();
  await send("/api/cards",body);
  saved=body;
  status("Раскладка сохранена");
}
const two=index=>String(index+1).padStart(2,"0");
function slug(name,index){
  const clean=name.toLowerCase().replace(/[^a-z0-9]+/g,"-").replace(/^-|-$/g,"")||"card";
  return two(index)+"-"+clean+".jpg";
}
const picked=()=>state.cards.filter((entry,index)=>document.querySelector(`#pickList [data-pick="${index}"]`).checked);
function showGone(ready){
  const keep=new Set(picked().map((entry,index)=>slug(entry.name,index)));
  const gone=ready.filter(name=>!keep.has(name));
  document.getElementById("pickGone").textContent=gone.length?"Будут удалены из docs/store: "+gone.join(", "):"";
}
async function askExport(){
  const ready=(await answerOf(fetch("/api/library"))).ready.map(file=>file.name);
  document.getElementById("pickList").innerHTML=state.cards.map((entry,index)=>`<label><input type="checkbox" data-pick="${index}" ${entry.publish===false?"":"checked"}> ${index+1}. ${safe(entry.name)}</label>`).join("");
  document.getElementById("pickList").onchange=()=>showGone(ready);
  showGone(ready);
  document.getElementById("pick").hidden=false;
}
async function exportCards(){
  const chosen=picked();
  if(!chosen.length){status("Отметьте хотя бы один холст");return}
  state.cards.forEach(entry=>{entry.publish=chosen.includes(entry)});
  document.getElementById("pick").hidden=true;
  const withGrid=document.getElementById("pickGrid").checked;
  // A canvas without one of its pictures is not painted: the JPG it was built into before stays.
  const ready=(await answerOf(fetch("/api/library"))).ready.map(file=>file.name),kept=new Map();
  for(const one of chosen){
    const gone=await lostIn(one);
    if(!gone.length)continue;
    const names=chosen.map((entry,index)=>slug(entry.name,index)),name=names[chosen.indexOf(one)];
    const old=ready.includes(name)?name:ready.find(file=>file.slice(3)===name.slice(3)&&!names.includes(file));
    if(!old){status(`Ничего не собрано. На холсте «${one.name}» нет файла картинки, и прежнего JPG тоже нет. Вставьте картинку заново или скройте этот слой`);return}
    kept.set(one,old);
  }
  // The version may have been raised since the page was opened.
  state.version=(await answerOf(fetch("/api/logo"))).version;
  draw(true);
  await save();
  const files=[];
  for(let i=0;i<chosen.length;i++)files.push({name:slug(chosen[i].name,i),card:chosen[i].id,logo:chosen[i].items.some(entry=>entry.kind==="logo"&&!entry.hidden),...kept.has(chosen[i])?{keep:kept.get(chosen[i])}:{data:await paint(chosen[i],withGrid)}});
  const result=await answerOf(fetch("/api/export",{method:"POST",headers:{"content-type":"application/json"},body:JSON.stringify({files})}));
  status("В docs/store: "+result.files.join(", ")+(kept.size?". Остались прежними, нет файла картинки: "+[...kept.keys()].map(one=>one.name).join(", "):""));
}
document.getElementById("save").onclick=()=>save().catch(error=>status(error.message));
document.getElementById("export").onclick=()=>askExport().catch(error=>status(error.message));
document.getElementById("pickCancel").onclick=()=>{document.getElementById("pick").hidden=true};
document.getElementById("pickGo").onclick=()=>exportCards().catch(error=>status(error.message));
document.getElementById("pick").onclick=event=>{if(event.target.id==="pick")document.getElementById("pick").hidden=true};
export const unsaved=()=>!broken&&saved!==null&&(layout()!==saved||JSON.stringify(state.logo)!==savedLogo||coverText()!==savedCover);
window.addEventListener("beforeunload",event=>{
  if(unsaved())event.preventDefault();
});

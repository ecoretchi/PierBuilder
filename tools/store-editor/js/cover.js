// The cover of the listing: a square canvas of its own above the cards, edited with the same tools.
// Its background and light are kept in logo.json, its layers in cover.json.
import {state,card,setSelection} from "./state.js";
import {status} from "./dom.js";
import {logo} from "./items.js";
import {paintCanvas} from "./render.js";
import {answerOf,saveLogo} from "./files.js";
import {draw} from "./view.js";

const row=document.getElementById("coverRow");
let painted="";
export function listCover(){
  if(!row.firstChild)row.innerHTML='<div class="card" title="Обложка мода, 1024×1024"><span class="layerface"></span><span class="name">Обложка</span></div>';
  row.firstChild.classList.toggle("on",!!card().cover);
  // Nothing on a card changes the cover, only a new version does.
  if(card().cover||state.version!==painted){painted=state.version;faces()}
}
export function openCover(){
  state.card=-1;state.edit=null;
  setSelection([]);draw();
}
row.onclick=openCover;
// The button of the toolbar leads to the logo itself.
document.getElementById("logoBtn").onclick=()=>{
  if(!card().cover)openCover();
  let one=state.cover.items.find(entry=>entry.kind==="logo");
  if(!one){one={...logo(),x:0,y:0,w:1024,h:1024,radius:0,plate:false};state.cover.items.push(one)}
  setSelection([one.id]);draw();
};
export const coverPart=()=>`<div class="note">Обложка 1024×1024 с версией ${state.version}. Так она выглядит в списке модов:</div>
  <div class="logosmall"><canvas class="coverface" width="192" height="192" style="width:96px;height:96px"></canvas><canvas class="coverface" width="96" height="96" style="width:48px;height:48px"></canvas></div>
  <button data-act="cover" style="margin-top:10px">Собрать обложку</button>`;
// The small faces follow the canvas a moment later, painted like the file.
let late=0;
function faces(){
  clearTimeout(late);
  late=setTimeout(async()=>{
    const whole=await paintCanvas(state.cover).catch(()=>null);
    if(!whole)return;
    const shrink=face=>{
      const ctx=face.getContext("2d");
      ctx.imageSmoothingQuality="high";
      ctx.drawImage(whole,0,0,face.width,face.height);
      return face;
    };
    document.querySelectorAll(".coverface").forEach(shrink);
    const small=document.createElement("canvas");
    small.width=small.height=72;
    row.querySelector(".layerface").style.backgroundImage=`url("${shrink(small).toDataURL()}")`;
  },150);
}
export async function buildCover(button){
  button.disabled=true;
  try{
    await saveLogo();
    status("Собираю обложку…");
    const {size}=await answerOf(fetch("/api/cover/build",{method:"POST"}));
    status(`Обложка собрана: images/PierBuilder-logo-version.png, ${Math.round(size/1024)} КБ`+(size>2*1024*1024?". Для публикации нужно не больше 2 МБ, уберите часть картинок":""));
  }catch(error){status(error.message)}
  button.disabled=false;
}

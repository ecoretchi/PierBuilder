// The layers of the canvas on the left, the top one first, and the three folding sections of that side.
import {state,card,setSelection} from "./state.js";
import {ico,safe} from "./dom.js";
import {srcOf,pictured} from "./look.js";
import {draw} from "./view.js";
import {reorder} from "./reorder.js";

const box=document.getElementById("layers");
const icons={text:"type",rect:"square",dots:"grip",logo:"anchor"};
function nameOf(entry){
  if(entry.light)return "Свечение";
  if(entry.kind==="text")return entry.text.trim().split("\n")[0]||"Пустой текст";
  if(entry.kind==="rect")return "Прямоугольник";
  if(entry.kind==="dots")return "Точки";
  if(entry.kind==="logo")return "Логотип";
  if(entry.ui)return "UI · "+entry.ui.title;
  return entry.src.startsWith("data:")?"Картинка":decodeURIComponent(entry.src.split("/").pop());
}
// Pasted pictures are long addresses, so a small face is made once and kept while its picture is the same.
const faces=new Map();
function faceOf(entry){
  const src=srcOf(entry),known=faces.get(entry.id);
  if(known?.src===src)return known.node;
  const node=document.createElement("span");
  node.className="layerface";
  node.style.backgroundImage=`url("${src}")`;
  faces.set(entry.id,{src,node});
  return node;
}
let shown="";
export function listLayers(){
  const items=card().items;
  document.getElementById("layerCount").textContent=items.length;
  box.innerHTML=items.map((entry,index)=>`<div class="cardrow${entry.hidden?" unseen":""}" data-layerorder="${index}"><div class="card${state.sels.includes(entry.id)?" on":""}" data-layer="${entry.id}" title="${safe(nameOf(entry))}">${pictured(entry)?"":ico(entry.light?"sun":icons[entry.kind])}<span class="name">${safe(nameOf(entry))}</span><button class="pencil eye" data-eye="${entry.id}" title="${entry.hidden?"Показать слой":"Скрыть слой"}" aria-label="${entry.hidden?"Показать слой":"Скрыть слой"}">${ico(entry.hidden?"eye-off":"eye")}</button></div><span class="grip" data-layerdrag="${index}" title="Перетащить">${ico("grip-vertical")}</span></div>`).reverse().join("")||'<div class="note">На холсте пока ничего нет.</div>';
  for(const entry of items)if(pictured(entry))box.querySelector(`[data-layer="${entry.id}"]`).prepend(faceOf(entry));
  // What was chosen on the canvas is brought into view, but only once.
  if(state.sel!==shown){shown=state.sel;box.querySelector(`[data-layer="${shown}"]`)?.scrollIntoView({block:"nearest"})}
}
// The list shows the top layer first, the card keeps it last.
reorder(box,"[data-layerorder]",(from,to)=>{
  const items=card().items,last=items.length-1,[one]=items.splice(last-from,1);
  items.splice(last-to,0,one);
  setSelection([one.id]);
  draw();
});
box.onclick=event=>{
  const eye=event.target.closest("[data-eye]")?.dataset.eye;
  if(eye){const one=card().items.find(entry=>entry.id===eye);one.hidden=!one.hidden;draw(true);return}
  const id=event.target.closest("[data-layer]")?.dataset.layer;
  if(!id)return;
  if(event.shiftKey||event.ctrlKey||event.metaKey)setSelection(state.sels.includes(id)?state.sels.filter(one=>one!==id):state.sels.concat(id));
  else setSelection([id]);
  draw();
};
// Which sections are open stays with this browser.
const FOLDS="store-editor-folds";
let folds={};
try{folds=JSON.parse(localStorage.getItem(FOLDS))||{}}catch{}
export function remember(fold){
  if(fold.id in folds)fold.open=!!folds[fold.id];
  fold.addEventListener("toggle",()=>{
    folds[fold.id]=fold.open;
    try{localStorage.setItem(FOLDS,JSON.stringify(folds))}catch{}
  });
}
document.querySelectorAll("details.fold").forEach(remember);

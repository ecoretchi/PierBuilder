// The layers of the canvas: square cards to the right of it, the top one first. Also the folding sections on the left.
import {state,card,setSelection,lost} from "./state.js";
import {ico,safe} from "./dom.js";
import {isPasted,srcOf,pictured,hex,hasFill} from "./look.js";
import {draw} from "./view.js";
import {reorder} from "./reorder.js";

const box=document.getElementById("layers");
const types={text:["type","Текст"],pair:["heading","Заголовок и строка"],rect:["square","Прямоугольник"],dots:["grip","Точки"],logo:["anchor","Логотип"],image:["image","Картинка"],light:["sun","Свечение"],ui:["app-window","UI Live"]};
// What a layer is: its icon and the word for it.
export const typeOf=entry=>types[entry.light?"light":entry.ui?"ui":entry.kind];
// The name given by hand, or else one made from what is in the layer.
export const nameOf=entry=>entry.name||ownName(entry);
export function ownName(entry){
  if(entry.light)return "Свечение";
  if(entry.kind==="text"||entry.kind==="pair")return entry.text.trim().split("\n")[0]||"Пустой текст";
  if(entry.kind==="rect")return "Прямоугольник";
  if(entry.kind==="dots")return "Точки";
  if(entry.kind==="logo")return "Логотип";
  if(entry.ui)return "UI · "+entry.ui.title;
  return entry.src.startsWith("data:")||isPasted(entry)?"Картинка":decodeURIComponent(entry.src.split("/").pop());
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
const gone=entry=>entry.kind==="image"&&lost.has(entry.src);
// A rectangle shows its colour, the rest only what they are.
function signOf(entry){
  const sign=ico(typeOf(entry)[0]);
  if(gone(entry))return `<span class="layerface lostface" title="Нет файла">${sign}</span>`;
  return entry.kind==="rect"&&!entry.light&&hasFill(entry)?`<span class="layerface" style="background-color:${hex(entry.color,entry.alpha??1)}">${sign}</span>`:sign;
}
// A locked layer is out of reach of the mouse on the canvas, it is chosen only here.
const lockOf=entry=>{
  const word=entry.locked?"Снять замок: слой снова выбирается на холсте":"Закрыть на замок: слой не выбирается на холсте";
  return `<button class="pencil eye lock${entry.locked?" shut":""}" data-lock="${entry.id}" title="${word}" aria-label="${word}">${ico(entry.locked?"lock":"lock-open")}</button>`;
};
let shown="";
export function listLayers(){
  const items=card().items;
  box.innerHTML=items.map((entry,index)=>`<div class="cardrow${entry.hidden?" unseen":""}" data-layerorder="${index}"><div class="card${state.sels.includes(entry.id)?" on":""}" data-layer="${entry.id}" title="${safe(nameOf(entry))}">${pictured(entry)&&!gone(entry)?"":signOf(entry)}</div><div class="layeracts"><button class="pencil eye" data-eye="${entry.id}" title="${entry.hidden?"Показать слой":"Скрыть слой"}" aria-label="${entry.hidden?"Показать слой":"Скрыть слой"}">${ico(entry.hidden?"eye-off":"eye")}</button>${lockOf(entry)}</div></div>`).reverse().join("");
  for(const entry of items)if(pictured(entry)&&!gone(entry))box.querySelector(`[data-layer="${entry.id}"]`).prepend(faceOf(entry));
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
  const lock=event.target.closest("[data-lock]")?.dataset.lock;
  if(lock){const one=card().items.find(entry=>entry.id===lock);if(one.locked)delete one.locked;else one.locked=true;draw(true);return}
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

// Undo and redo. After every finished action the whole work is kept: the canvases, the cover, the logo and the shared edge.
import {state,card,setSelection} from "./state.js";
import {status} from "./dom.js";
import {draw} from "./view.js";
import {uiBusy} from "./uilive.js";

const most=100,rest=250;
const back=document.getElementById("undo"),forth=document.getElementById("redo");
// Text is not copied, only pointed at, so pasted pictures take no room in every step.
const copy=one=>Array.isArray(one)?one.map(copy):one&&typeof one==="object"?Object.fromEntries(Object.entries(one).map(([key,value])=>[key,copy(value)])):one;
function same(a,b){
  if(a===b)return true;
  if(!a||!b||typeof a!=="object"||typeof b!=="object"||Array.isArray(a)!==Array.isArray(b))return false;
  const keys=Object.keys(a);
  // Which canvases go to the store is chosen while the files are made. That is no step of the work.
  return keys.length===Object.keys(b).length&&keys.every(key=>key in b&&(key==="publish"||same(a[key],b[key])));
}
const look=()=>copy({stroke:state.stroke,logo:state.logo,cover:state.cover.items,cards:state.cards});
let now=null,past=[],future=[],late=0,pressed=false;
export function startHistory(){now={work:look(),at:card().id};past=[];future=[];show()}
function show(){back.disabled=!past.length;forth.disabled=!future.length}
function keep(){
  clearTimeout(late);late=0;
  const work=look();
  if(same(work,now.work))return;
  past.push(now);
  if(past.length>most)past.shift();
  future=[];
  now={work,at:card().id};
  show();
}
// Called after every change. A step ends when the mouse is let go and nothing has changed for a moment.
export function touched(){
  if(!now)return;
  clearTimeout(late);
  late=setTimeout(()=>{if(pressed)touched();else keep()},rest);
}
// A new action closes the one before it, however soon it comes. Typing goes on as one.
export const typing=target=>!!target?.closest?.("textarea,select,[contenteditable],input:not([type=range],[type=checkbox],[type=radio])");
window.addEventListener("pointerdown",()=>{if(late)keep();pressed=true},true);
for(const type of ["pointerup","pointercancel"])window.addEventListener(type,()=>{pressed=false},true);
// The button was let go outside the window.
window.addEventListener("pointermove",event=>{if(!event.buttons)pressed=false},true);
window.addEventListener("keydown",event=>{if(late&&!pressed&&!event.target.closest?.("input,textarea,select"))keep()},true);

function step(from,to,name){
  if(!now||pressed)return;
  if(uiBusy()){status("Дождитесь, пока снимется панель");return}
  keep();
  if(!from().length){status(name==="Отменено"?"Отменять нечего":"Возвращать нечего");return}
  const next=from().pop(),publish=new Map(state.cards.map(one=>[one.id,one.publish])),open=card().id;
  to().push(now);
  // The canvas on which it happened is shown, if it is still there.
  const places=name==="Отменено"?[now.at,next.at,open]:[next.at,open];
  now=next;
  const work=copy(next.work);
  state.stroke=work.stroke;state.logo=work.logo;state.cover.items=work.cover;
  state.cards=work.cards;
  for(const one of state.cards)if(publish.get(one.id)!==undefined)one.publish=publish.get(one.id);
  const found=places.map(id=>id==="cover"?-1:state.cards.findIndex((one,index)=>one.id===id)).find((index,n)=>index>=0||places[n]==="cover");
  state.card=found??0;
  state.edit=null;state.sizeEdit=null;
  const ids=new Set(card().items.map(entry=>entry.id));
  setSelection(state.sels.filter(id=>ids.has(id)));
  draw();show();status(name);
}
export const undo=()=>step(()=>past,()=>future,"Отменено");
export const redo=()=>step(()=>future,()=>past,"Возвращено");
back.onclick=undo;
forth.onclick=redo;

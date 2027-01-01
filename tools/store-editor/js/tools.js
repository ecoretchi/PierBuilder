// A tool on the right: a box that switches it on and a row that folds its settings away.
import {ico} from "./dom.js";

const OPEN="store-editor-tools",box=document.getElementById("props");
// Which ones are unfolded is the same for every layer and stays with this browser.
let open={};
try{open=JSON.parse(localStorage.getItem(OPEN))||{}}catch{}
function keep(key,on){
  open[key]=on;
  try{localStorage.setItem(OPEN,JSON.stringify(open))}catch{}
}
const row=(key,shown,head,name,body,off,hint)=>`<div class="tool" data-tool="${key}"${hint?` title="${hint}"`:""}><div class="toolhead">${head}<button data-toolfold aria-expanded="${shown}">${name}</button></div><fieldset class="fx"${shown?"":" hidden"}${off?" disabled":""}>${body}</fieldset></div>`;
// attr is what the box is known by to the one who answers it. The box and the fold know nothing of each other:
// a tool that is off unfolds too, and its settings are seen but cannot be changed.
export const toolPart=({key,name,hint="",attr,on,body})=>row(key,!!open[key],`<input ${attr} type="checkbox" aria-label="${name}" ${on?"checked":""}>`,name,body,!on,hint);
// Plain settings fold the same way, only without a box. They are the first to be needed, so they begin unfolded.
export const groupPart=(key,name,body)=>row(key,open[key]??true,"",name,body);
// One button over all the rows that are shown. It has nothing to do once they are folded.
export const foldAllPart=()=>box.querySelector(".tool")?`<button id="foldAll" class="icon" title="Свернуть всё" aria-label="Свернуть всё">${ico("chevrons-down-up")}</button>`:"";
export function markFoldAll(){
  const button=document.getElementById("foldAll");
  if(button)button.disabled=!box.querySelector(".tool>.fx:not([hidden])");
}
function setFold(tool,shown){
  tool.querySelector(".fx").hidden=!shown;
  tool.querySelector("[data-toolfold]").setAttribute("aria-expanded",shown);
  keep(tool.dataset.tool,shown);
}
box.addEventListener("click",event=>{
  if(event.target.closest("#foldAll")){
    for(const tool of box.querySelectorAll(".tool"))setFold(tool,false);
    markFoldAll();
    return;
  }
  const fold=event.target.closest("[data-toolfold]"),tool=fold?.closest(".tool");
  if(!tool)return;
  setFold(tool,tool.querySelector(".fx").hidden);
  markFoldAll();
});

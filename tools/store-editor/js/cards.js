// The list of canvases on the left: choose, rename, reorder, add, delete.
import {state,card,setSelection} from "./state.js";
import {ico,safe} from "./dom.js";
import {blank} from "./items.js";
import {draw} from "./view.js";
import {reorder} from "./reorder.js";

// The open canvas stays with this browser, by its id: its place in the list may change.
const OPEN="store-editor-card";
let kept=null;
export function openLast(){
  try{kept=localStorage.getItem(OPEN)}catch{}
  if(kept==="cover"){state.card=-1;return}
  const index=state.cards.findIndex(entry=>entry.id===kept);
  if(index>=0)state.card=index;
}
function keepOpen(){
  const id=card()?.id;
  if(!id||id===kept)return;
  kept=id;
  try{localStorage.setItem(OPEN,id)}catch{}
}
export function listCards(){
  keepOpen();
  document.getElementById("cards").innerHTML=state.cards.map((entry,index)=>state.edit===index
    ?`<div class="cardrow"><input class="rename" data-rename="${index}" value="${safe(entry.name)}"></div>`
    :`<div class="cardrow" data-order="${index}"><div class="card${index===state.card?" on":""}" data-card="${index}"><span class="name">${index+1}. ${safe(entry.name)}</span><button class="pencil" data-edit="${index}" title="Переименовать" aria-label="Переименовать">${ico("pencil")}</button></div><button class="grip" data-drag="${index}" title="Перетащить" aria-label="Перетащить">${ico("grip-vertical")}</button></div>`).join("");
  document.getElementById("dropCard").disabled=!!card().cover||state.cards.length<2;
  const rename=document.querySelector("[data-rename]");
  if(rename){rename.focus();rename.select()}
}
function moveCard(from,to){
  if(from===to||from<0||to<0||from>=state.cards.length||to>=state.cards.length)return;
  const [one]=state.cards.splice(from,1);
  state.cards.splice(to,0,one);
  if(state.card===from)state.card=to;
  else if(from<state.card&&to>=state.card)state.card--;
  else if(from>state.card&&to<=state.card)state.card++;
  setSelection([]);state.edit=null;draw();
}
reorder(document.getElementById("cards"),"[data-order]",moveCard);
document.getElementById("cards").onclick=event=>{
  const edit=event.target.closest("[data-edit]");
  if(edit){state.card=Number(edit.dataset.edit);setSelection([]);state.edit=state.card;draw();return}
  const button=event.target.closest("[data-card]");
  if(!button)return;
  state.card=Number(button.dataset.card);setSelection([]);state.edit=null;draw();
};
function askDrop(){
  if(card().cover||state.cards.length<2)return;
  document.getElementById("askText").textContent="Удалить холст «"+card().name+"»?";
  document.getElementById("ask").hidden=false;
}
document.getElementById("dropCard").onclick=()=>askDrop();
document.getElementById("askNo").onclick=()=>{document.getElementById("ask").hidden=true};
document.getElementById("ask").onclick=event=>{if(event.target.id==="ask")document.getElementById("ask").hidden=true};
document.getElementById("askYes").onclick=()=>{
  document.getElementById("ask").hidden=true;
  if(card().cover||state.cards.length<2)return;
  state.cards.splice(state.card,1);
  state.card=Math.max(0,state.card-1);
  setSelection([]);
  draw();
};
function finishRename(save){
  const field=document.querySelector("[data-rename]");
  if(!field||state.edit===null)return;
  if(save)state.cards[state.edit].name=field.value.trim()||state.cards[state.edit].name;
  state.edit=null;draw();
}
document.getElementById("cards").onkeydown=event=>{
  if(!event.target.matches("[data-rename]"))return;
  if(event.key==="Enter"){event.preventDefault();finishRename(true)}
  if(event.key==="Escape"){event.preventDefault();event.stopPropagation();finishRename(false)}
};
// Leaving the field keeps the name. The list is redrawn after the click is over, otherwise the click would miss its button.
let pressed=false;
window.addEventListener("pointerdown",()=>{pressed=true},true);
window.addEventListener("pointerup",()=>{pressed=false},true);
document.getElementById("cards").addEventListener("focusout",event=>{
  if(!event.target.matches("[data-rename]")||state.edit===null)return;
  const one=state.cards[state.edit];
  one.name=event.target.value.trim()||one.name;
  state.edit=null;
  const redraw=()=>setTimeout(()=>draw(),0);
  if(pressed)window.addEventListener("pointerup",redraw,{once:true});
  else redraw();
});
document.getElementById("addCard").onclick=()=>{state.cards.push(blank("card"));state.card=state.cards.length-1;setSelection([]);draw()};

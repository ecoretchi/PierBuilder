// Full-screen preview.
import {card} from "./state.js";
import {status} from "./dom.js";
import {paintCanvas} from "./render.js";

async function showPreview(){
  const current=card();
  if(!current)return;
  const view=document.getElementById("preview");
  view.replaceChildren(await paintCanvas(current));
  view.hidden=false;
  try{await view.requestFullscreen()}catch{}
}
export function hidePreview(){
  const view=document.getElementById("preview");
  if(view.hidden)return;
  view.hidden=true;
  view.replaceChildren();
  if(document.fullscreenElement)document.exitFullscreen().catch(()=>{});
}
document.getElementById("previewBtn").onclick=()=>showPreview().catch(error=>status(error.message));
document.getElementById("preview").onclick=()=>hidePreview();
document.addEventListener("fullscreenchange",()=>{if(!document.fullscreenElement)hidePreview()});

// Copy and paste: elements between canvases, pictures from the clipboard.
import {state,card,setSelection,logoOf} from "./state.js";
import {status} from "./dom.js";
import {uid} from "./items.js";
import {draw} from "./view.js";
import {settingsOpen} from "./settings.js";
import {pastePicture} from "./images.js";

const CLIP="pierbuilder-items:";
let clip=null,clipShift=0,clipCard="";
function typing(target){
  return !!target?.closest?.("input,textarea,select,[contenteditable]");
}
function copySelection(){
  if(!state.sels.length)return false;
  clip={card:card().id,items:card().items.filter(entry=>state.sels.includes(entry.id)).map(entry=>structuredClone(entry.kind==="logo"?{...entry,logo:logoOf(entry)}:entry))};
  clipShift=0;
  clipCard="";
  status("Скопировано: "+clip.items.length);
  return true;
}
function pasteSelection(){
  if(!clip?.items.length)return false;
  const same=clip.card===card().id||clipCard===card().id;
  if(same)clipShift+=24;
  else clipShift=0;
  clipCard=card().id;
  const ids=[];
  for(const source of clip.items){
    const entry=structuredClone(source);
    entry.id=uid();
    // A copy has to be put in its place first.
    delete entry.locked;
    entry.x=Math.round(entry.x+clipShift);
    entry.y=Math.round(entry.y+clipShift);
    card().items.push(entry);
    ids.push(entry.id);
  }
  setSelection(ids);
  state.sizeEdit=null;
  draw();
  status("Вставлено: "+ids.length);
  return true;
}
window.addEventListener("copy",event=>{
  if(typing(event.target)||!copySelection())return;
  event.preventDefault();
  event.clipboardData.setData("text/plain",CLIP+JSON.stringify(clip));
});
window.addEventListener("paste",event=>{
  if(typing(event.target)||settingsOpen())return;
  const text=event.clipboardData.getData("text/plain")||"";
  if(text.startsWith(CLIP)){
    try{clip=JSON.parse(text.slice(CLIP.length))}catch{clip=null}
    if(pasteSelection()){event.preventDefault();return}
  }
  const file=[...event.clipboardData.items].find(entry=>entry.type.startsWith("image/"));
  if(!file)return;
  event.preventDefault();
  pastePicture(file.getAsFile()).catch(error=>status(error.message));
});

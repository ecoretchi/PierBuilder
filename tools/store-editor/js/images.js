// Pictures: the strip of files on the left and adding one to the canvas.
import {W,H,state,card,setSelection,pixels,lost} from "./state.js";
import {picture} from "./items.js";
import {draw} from "./view.js";
import {status} from "./dom.js";
import {answerOf} from "./files.js";
import {setting} from "./settings.js";

export function thumbs(){
  const all=[...state.library.pasted,...state.library.originals,...state.library.hold,...state.library.previous];
  document.getElementById("thumbCount").textContent=all.length;
  document.getElementById("thumbs").innerHTML=all.map(file=>`<button title="${file.name}" data-src="${file.url}" style="background-image:url('${file.url}')"></button>`).join("");
}
const waiting=new Map();
export function know(src,done){
  if(pixels.has(src)){done?.(pixels.get(src));return}
  if(lost.has(src))return;
  const asked=waiting.get(src);
  if(asked){if(done)asked.push(done);return}
  const all=done?[done]:[],image=new Image();
  waiting.set(src,all);
  image.onload=()=>{const size={w:image.naturalWidth,h:image.naturalHeight,image};waiting.delete(src);pixels.set(src,size);for(const one of all)one(size)};
  image.onerror=()=>{waiting.delete(src);lost.add(src);draw(true)};
  image.src=src;
}
// The file may have been put back while the editor was in the background.
window.addEventListener("focus",()=>{if(lost.size){lost.clear();draw(true)}});
// The layers of a canvas that cannot be painted, because their file has gone.
export async function lostIn(canvas){
  const gone=[];
  for(const entry of canvas.items)if(entry.kind==="image"&&!entry.hidden&&!pixels.has(entry.src)){
    const there=await new Promise(done=>{const image=new Image();image.onload=()=>done(true);image.onerror=()=>done(false);image.src=entry.src});
    if(!there)gone.push(entry);
  }
  return gone;
}
// The library of pasted pictures: files in docs/store/pasted. A layer points at its file instead of carrying the picture.
async function toLibrary(file){
  const {src}=await answerOf(fetch("/api/pasted",{method:"POST",body:file}));
  if(!state.library.pasted.some(one=>one.url===src)){state.library.pasted.push({name:src.split("/").pop(),url:src});thumbs()}
  lost.delete(src);
  return src;
}
// Pictures that are still in the layout: the settings keep them from the library until a button sends them there.
const saveAll=document.getElementById("insideSave");
const isInside=entry=>entry.kind==="image"&&entry.src.startsWith("data:");
const inside=()=>[state.cover,...state.cards].flatMap(one=>one.items.filter(isInside));
export function showInside(){
  const count=inside().length;
  saveAll.hidden=!count;
  saveAll.textContent=`Сохранить в библиотеку вставленные (${count})`;
}
let moving=false;
// One picture with all its copies, or every picture that is still in the layout.
export async function saveInside(only){
  if(moving)return;
  moving=true;saveAll.disabled=true;
  let count=0,trouble="";
  try{
    for(const src of only?[only]:new Set(inside().map(entry=>entry.src)))try{
      const url=await toLibrary(await (await fetch(src)).blob());
      // It is opened first, so that the canvas does not blink.
      await new Promise(done=>{const image=new Image();image.onload=image.onerror=done;image.src=url});
      for(const entry of inside())if(entry.src===src){entry.src=url;count++}
    }catch(error){trouble=error.message}
  }finally{moving=false;saveAll.disabled=false}
  draw();
  status((count?`В библиотеке, слоёв: ${count}. Сохраните раскладку`:"")+(trouble?(count?". ":"")+"Не всё сохранено: "+trouble:""));
}
saveAll.onclick=()=>saveInside();
export async function pastePicture(file){
  let src="",trouble="";
  if(setting("pasteToLibrary"))try{src=await toLibrary(file)}catch(error){trouble=error.message}
  src||=await new Promise((done,fail)=>{const reader=new FileReader();reader.onload=()=>done(reader.result);reader.onerror=()=>fail(reader.error);reader.readAsDataURL(file)});
  loadImage(src);
  status(trouble?"Картинка вставлена, но в библиотеку не записана: "+trouble:"Картинка вставлена");
}
function addImage(src,width,height){
  know(src);
  const scale=Math.min(1,W*.73/width,H*.74/height);
  const w=Math.round(width*scale),h=Math.round(height*scale);
  const entry=picture(src,Math.round((W-w)/2),Math.round((H-h)/2),w,h);
  card().items.push(entry);setSelection([entry.id]);draw();
}
export function loadImage(src){
  const image=new Image();
  image.onload=()=>addImage(src,image.naturalWidth,image.naturalHeight);
  image.onerror=()=>status("Картинка не открылась: "+src.slice(0,80));
  image.src=src;
}
document.getElementById("thumbs").onclick=event=>{
  const button=event.target.closest("[data-src]");
  if(button)loadImage(button.dataset.src);
};

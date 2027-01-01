// Pictures: the strip of files on the left and adding one to the canvas.
import {W,H,state,card,setSelection,pixels} from "./state.js";
import {picture} from "./items.js";
import {draw} from "./view.js";

export function thumbs(){
  const all=[...state.library.originals,...state.library.hold,...state.library.previous];
  document.getElementById("thumbCount").textContent=all.length;
  document.getElementById("thumbs").innerHTML=all.map(file=>`<button title="${file.name}" data-src="${file.url}" style="background-image:url('${file.url}')"></button>`).join("");
}
export function know(src,done){
  if(pixels.has(src)){done(pixels.get(src));return}
  const image=new Image();
  image.onload=()=>{const size={w:image.naturalWidth,h:image.naturalHeight};pixels.set(src,size);done(size)};
  image.src=src;
}
function addImage(src,width,height){
  pixels.set(src,{w:width,h:height});
  const scale=Math.min(1,W*.73/width,H*.74/height);
  const w=Math.round(width*scale),h=Math.round(height*scale);
  const entry=picture(src,Math.round((W-w)/2),Math.round((H-h)/2),w,h);
  card().items.push(entry);setSelection([entry.id]);draw();
}
export function loadImage(src){
  const image=new Image();
  image.onload=()=>addImage(src,image.naturalWidth,image.naturalHeight);
  image.src=src;
}
document.getElementById("thumbs").onclick=event=>{
  const button=event.target.closest("[data-src]");
  if(button)loadImage(button.dataset.src);
};

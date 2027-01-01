// Mouse on the canvas: select, move, resize, select with a frame.
import {W,H,state,view,card,item,setSelection} from "./state.js";
import {stage} from "./dom.js";
import {openLayer} from "./uilive.js";
import {draw} from "./view.js";
import {snapGrid,rememberSize,resizeEntry} from "./resize.js";

let drag=null,band=null;
function stagePoint(event){
  const box=stage.getBoundingClientRect();
  return {x:event.clientX-box.left,y:event.clientY-box.top};
}
function bandBox(band){
  return {l:Math.min(band.x,band.x2),t:Math.min(band.y,band.y2),r:Math.max(band.x,band.x2),b:Math.max(band.y,band.y2)};
}
function paintBand(){
  document.getElementById("band")?.remove();
  if(!band)return;
  const box=bandBox(band);
  const node=document.createElement("div");
  node.id="band";
  node.className="band";
  node.style.left=box.l+"px";
  node.style.top=box.t+"px";
  node.style.width=(box.r-box.l)+"px";
  node.style.height=(box.b-box.t)+"px";
  stage.append(node);
}
function hitsBand(box){
  return card().items.filter(entry=>{
    if(entry.hidden)return false;
    const left=entry.x*view.scale,top=entry.y*view.scale,right=left+entry.w*view.scale,bottom=top+entry.h*view.scale;
    return left<box.r&&right>box.l&&top<box.b&&bottom>box.t;
  }).map(entry=>entry.id);
}
stage.onpointerdown=event=>{
  if(event.button!==0)return;
  if(event.target.closest("[data-spot]")){
    const entry=item(),glow=(entry||card()).glow,box=entry||{w:W,h:H};
    drag={mode:"spot",glow,w:box.w,h:box.h,x:event.clientX,y:event.clientY,ox:glow.x,oy:glow.y};
    try{stage.setPointerCapture(event.pointerId)}catch{}
    return;
  }
  const node=event.target.closest("[data-id]");
  const add=event.shiftKey||event.ctrlKey||event.metaKey;
  if(!node){
    const point=stagePoint(event);
    band={x:point.x,y:point.y,x2:point.x,y2:point.y,moved:false,add,base:add?state.sels.slice():[]};
    try{stage.setPointerCapture(event.pointerId)}catch{}
    return;
  }
  const id=node.dataset.id;
  if(add){
    setSelection(state.sels.includes(id)?state.sels.filter(one=>one!==id):state.sels.concat(id));
    draw();
    return;
  }
  if(!state.sels.includes(id))setSelection([id]);
  const entry=card().items.find(one=>one.id===id);
  const grip=state.sels.length===1?(event.target.dataset.grip||""):"";
  if(grip)rememberSize(entry);
  drag={mode:grip?"resize":"move",grip,id,clickOnly:true,x:event.clientX,y:event.clientY,ox:entry.x,oy:entry.y,ow:entry.w,oh:entry.h,ocx:entry.cx||0,ocy:entry.cy||0,spots:card().items.filter(one=>state.sels.includes(one.id)).map(one=>({id:one.id,x:one.x,y:one.y}))};
  try{stage.setPointerCapture(event.pointerId)}catch{}
  draw();
};
// The canvas is drawn anew between two clicks, so the browser sees no double click on a layer. It is counted here.
let last={id:null,time:0};
stage.onpointermove=event=>{
  if(band){
    const point=stagePoint(event);
    band.x2=point.x;band.y2=point.y;
    if(Math.abs(band.x2-band.x)>3||Math.abs(band.y2-band.y)>3)band.moved=true;
    if(band.moved){
      const found=hitsBand(bandBox(band));
      setSelection(band.add?band.base.concat(found):found);
      draw(true);
      paintBand();
    }
    return;
  }
  if(!drag)return;
  const dx=(event.clientX-drag.x)/view.scale,dy=(event.clientY-drag.y)/view.scale;
  if(Math.abs(event.clientX-drag.x)>2||Math.abs(event.clientY-drag.y)>2)drag.clickOnly=false;
  if(drag.mode==="spot"){
    const percent=value=>Math.max(0,Math.min(100,Math.round(value)));
    drag.glow.x=percent(drag.ox+dx/drag.w*100);
    drag.glow.y=percent(drag.oy+dy/drag.h*100);
    draw();
    return;
  }
  if(drag.mode==="move"){
    for(const spot of drag.spots){
      const entry=card().items.find(one=>one.id===spot.id);
      if(!entry)continue;
      entry.x=snapGrid(spot.x+dx);
      entry.y=snapGrid(spot.y+dy);
    }
  }else{
    const entry=item();
    if(entry)resizeEntry(entry,drag,dx,dy);
  }
  draw();
};
stage.onpointerup=event=>{
  if(band){
    if(!band.moved&&!band.add)setSelection([]);
    band=null;
    draw();
    return;
  }
  if(!drag)return;
  const click=drag.clickOnly,id=drag.id,many=state.sels.length>1;
  drag=null;
  if(click&&many)setSelection([id]);
  draw();
  if(!click||!id){last={id:null,time:0};return}
  const again=last.id===id&&event.timeStamp-last.time<450;
  last=again?{id:null,time:0}:{id,time:event.timeStamp};
  if(again&&item()?.ui)openLayer(item());
};
// The empty room around the canvas lets the choice go too. Its buttons and its scrollbars do not.
const around=document.querySelector(".stagewrap");
around.addEventListener("pointerdown",event=>{
  if(event.button!==0||!state.sels.length||event.shiftKey||event.ctrlKey||event.metaKey)return;
  // The canvas has already been drawn anew by now, so its old nodes are known only by the path of the event.
  if(event.composedPath().includes(stage)||event.target.closest("button,input"))return;
  const box=around.getBoundingClientRect();
  if(event.clientX>=box.left+around.clientWidth||event.clientY>=box.top+around.clientHeight)return;
  setSelection([]);
  draw();
});

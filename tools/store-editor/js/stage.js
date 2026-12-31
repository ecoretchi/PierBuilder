// Mouse on the canvas: select, move, resize, select with a frame.
import {state,view,card,item,setSelection} from "./state.js";
import {stage} from "./dom.js";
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
    const left=entry.x*view.scale,top=entry.y*view.scale,right=left+entry.w*view.scale,bottom=top+entry.h*view.scale;
    return left<box.r&&right>box.l&&top<box.b&&bottom>box.t;
  }).map(entry=>entry.id);
}
stage.onpointerdown=event=>{
  if(event.button!==0)return;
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
stage.onpointerup=()=>{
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
};

// Draws the canvas on screen, its zoom and its grid.
import {W,H,state,view,card,pixels} from "./state.js";
import {stage} from "./dom.js";
import {hex,strokeLook,lineStep} from "./look.js";
import {know} from "./images.js";
import {listCards} from "./cards.js";
import {props} from "./props.js";

export function setZoom(value){
  view.zoom=Math.max(10,Math.min(500,Math.round(Number(value)||50)));
  view.scale=view.zoom/100;
  stage.style.width=(W*view.scale)+"px";
  stage.style.height=(H*view.scale)+"px";
  document.getElementById("zoom").value=view.zoom;
  document.getElementById("zoomValue").textContent=view.zoom+"%";
  const wrap=document.querySelector(".stagewrap"),col=document.querySelector(".canvascol");
  wrap.style.alignItems=col.offsetHeight+32>wrap.clientHeight?"flex-start":"center";
  wrap.style.justifyContent=col.offsetWidth+32>wrap.clientWidth?"flex-start":"center";
  if(card())draw(true);
  else paintGrid();
}
export function paintGrid(){
  const current=card();
  stage.style.backgroundColor=current?current.background:"#0b1824";
  if(!view.gridOn){
    stage.style.backgroundImage="none";
    return;
  }
  const step=Math.max(2,view.gridSize*view.scale);
  stage.style.backgroundImage="radial-gradient(circle, rgba(231,238,244,"+(view.gridAlpha/100)+") 1.1px, transparent 1.6px)";
  stage.style.backgroundSize=step+"px "+step+"px";
  stage.style.backgroundPosition="0 0";
  stage.style.backgroundRepeat="repeat";
}
export function draw(keepProps){
  const current=card();
  stage.style.width=(W*view.scale)+"px";
  stage.style.height=(H*view.scale)+"px";
  listCards();
  paintGrid();
  stage.innerHTML="";
  for(const entry of current.items){
    const node=document.createElement("div");
    node.dataset.id=entry.id;
    node.className=(entry.kind==="image"?"pic":entry.kind==="rect"?"box":"txt")+(state.sels.includes(entry.id)?" sel":"");
    node.style.left=entry.x*view.scale+"px";
    node.style.top=entry.y*view.scale+"px";
    node.style.width=entry.w*view.scale+"px";
    node.style.height=entry.h*view.scale+"px";
    if(entry.kind==="image"){
      const face=document.createElement("div");
      face.className="face";
      face.style.backgroundImage=`url("${entry.src}")`;
      face.style.opacity=entry.alpha??1;
      node.style.borderRadius=entry.radius*view.scale+"px";
      const edge=strokeLook(entry);
      if(edge.stroke>0)node.style.boxShadow=`0 0 0 ${Math.max(1,edge.stroke*view.scale)}px ${hex(edge.strokeColor,edge.strokeAlpha)}`;
      if(entry.actual){
        node.classList.add("actual");
        const size=pixels.get(entry.src);
        if(size){
          face.style.backgroundSize=(size.w*view.scale)+"px "+(size.h*view.scale)+"px";
          face.style.backgroundPosition=(-(entry.cx||0)*view.scale)+"px "+(-(entry.cy||0)*view.scale)+"px";
        }else know(entry.src,()=>draw(true));
      }
      node.append(face);
    }else if(entry.kind==="rect"){
      node.style.background=hex(entry.color,entry.alpha??1);
      node.style.borderRadius=entry.radius*view.scale+"px";
      const edge=strokeLook(entry);
      if(edge.stroke>0)node.style.boxShadow=`0 0 0 ${Math.max(1,edge.stroke*view.scale)}px ${hex(edge.strokeColor,edge.strokeAlpha)}`;
    }else{
      node.textContent=entry.text;
      node.style.font=`${entry.weight} ${entry.size*view.scale}px "${entry.font}",sans-serif`;
      node.style.color=entry.color;
      node.style.lineHeight=lineStep(entry)*view.scale+"px";
    }
    if(state.sels.length===1&&entry.id===state.sel){
      for(const grip of ["n","e","s","w","ne","se","sw","nw"]){
        const handle=document.createElement("div");
        handle.className="handle "+grip;
        handle.dataset.grip=grip;
        node.append(handle);
      }
    }
    stage.append(node);
  }
  if(!keepProps)props();
}

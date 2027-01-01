// Draws the canvas on screen, its zoom and its grid.
import {W,H,state,view,card,pixels,fitCanvas} from "./state.js";
import {stage} from "./dom.js";
import {hex,strokeLook,lineStep,pictured,srcOf,leanOf} from "./look.js";
import {glowCss} from "./glow.js";
import {dotsCss,ringOf} from "./dots.js";
import {plateShadows,aroundCss,insideCss} from "./effects.js";
import {textBox,linesOf} from "./render.js";
import {listCover} from "./cover.js";
import {know} from "./images.js";
import {listCards} from "./cards.js";
import {listLayers} from "./layers.js";
import {listUi} from "./uilive.js";
import {props} from "./props.js";
import {syncTools} from "./toolbar.js";

export function setZoom(value){
  view.zoom=Math.max(10,Math.min(500,Math.round(Number(value)||50)));
  view.scale=view.zoom/100;
  stage.style.width=(W*view.scale)+"px";
  stage.style.height=(H*view.scale)+"px";
  document.getElementById("zoom").value=view.zoom;
  document.getElementById("zoomValue").textContent=view.zoom+"%";
  centre();
  if(card())draw(true);
  else paintGrid();
}
function centre(){
  const wrap=document.querySelector(".stagewrap"),col=document.querySelector(".canvascol");
  wrap.style.alignItems=col.offsetHeight+32>wrap.clientHeight?"flex-start":"center";
  wrap.style.justifyContent=col.offsetWidth+32>wrap.clientWidth?"flex-start":"center";
}
export function paintGrid(){
  const current=card();
  stage.style.backgroundColor=current?current.background:"#0b1824";
  const glow=current?.glow?.on?glowCss(current.glow,W*view.scale,H*view.scale):"none";
  if(!view.gridOn){
    stage.style.backgroundImage=glow;
    stage.style.backgroundSize="auto";
    return;
  }
  const step=Math.max(2,view.gridSize*view.scale);
  stage.style.backgroundImage="radial-gradient(circle, rgba(231,238,244,"+(view.gridAlpha/100)+") 1.1px, transparent 1.6px),"+glow;
  stage.style.backgroundSize=step+"px "+step+"px,auto";
  stage.style.backgroundPosition="0 0";
  stage.style.backgroundRepeat="repeat";
}
// The centre of a glow, to be dragged. Kept off the very edge, where the size handles are.
function spotNode(glow,w,h,edge){
  const node=document.createElement("div"),inside=(value,side)=>Math.max(Math.min(edge,side/2),Math.min(side-Math.min(edge,side/2),value*side/100));
  node.className="spot";
  node.dataset.spot="1";
  node.title="Центр свечения";
  node.style.left=inside(glow.x,w)+"px";
  node.style.top=inside(glow.y,h)+"px";
  return node;
}
const part=name=>{const node=document.createElement("div");node.className=name;return node};
function edgeCss(entry){
  const edge=strokeLook(entry);
  return edge.stroke>0?`0 0 0 ${Math.max(1,edge.stroke*view.scale)}px ${hex(edge.strokeColor,edge.strokeAlpha)}`:"";
}
export function draw(keepProps){
  const current=card(),other=fitCanvas(),defs=[];
  stage.style.width=(W*view.scale)+"px";
  stage.style.height=(H*view.scale)+"px";
  if(other)centre();
  listCover();
  listCards();
  listLayers();
  listUi();
  paintGrid();
  stage.innerHTML="";
  for(const entry of current.items){
    if(entry.hidden)continue;
    const node=document.createElement("div");
    node.dataset.id=entry.id;
    node.className=(pictured(entry)?"pic":entry.kind==="rect"||entry.kind==="dots"?"box":"txt")+(state.sels.includes(entry.id)?" sel":"");
    node.style.left=entry.x*view.scale+"px";
    node.style.top=entry.y*view.scale+"px";
    node.style.width=entry.w*view.scale+"px";
    node.style.height=entry.h*view.scale+"px";
    const box={w:Math.max(1,entry.w*view.scale),h:Math.max(1,entry.h*view.scale)};
    if(pictured(entry)){
      const face=part("face"),body=part("body");
      face.style.backgroundImage=`url("${srcOf(entry)}")`;
      face.style.opacity=entry.alpha??1;
      face.style.filter=insideCss(entry,view.scale,box,defs);
      node.style.borderRadius=entry.radius*view.scale+"px";
      body.style.boxShadow=edgeCss(entry);
      body.style.filter=aroundCss(entry,view.scale,box,defs);
      if(entry.actual){
        node.classList.add("actual");
        const size=pixels.get(entry.src);
        if(size){
          face.style.backgroundSize=(size.w*view.scale)+"px "+(size.h*view.scale)+"px";
          face.style.backgroundPosition=(-(entry.cx||0)*view.scale)+"px "+(-(entry.cy||0)*view.scale)+"px";
        }else know(entry.src,()=>draw(true));
      }
      body.append(face);
      node.append(body);
    }else if(entry.kind==="dots"){
      const field=part("dots"),body=part("body");
      Object.assign(field.style,dotsCss(entry,entry.color,view.scale));
      // The filter is measured by the node it hangs on, so the dots get a holder of the whole frame.
      const face=part("face");
      face.style.opacity=entry.alpha??1;
      face.style.filter=insideCss(entry,view.scale,box,defs);
      body.style.filter=aroundCss(entry,view.scale,box,defs);
      const edge=strokeLook(entry);
      if(edge.stroke>0){
        const rings=part("dots"),far=-edge.stroke*view.scale+"px";
        Object.assign(rings.style,dotsCss(ringOf(entry,edge.stroke),hex(edge.strokeColor,edge.strokeAlpha),view.scale),{left:far,top:far});
        face.append(rings);
      }
      face.append(field);body.append(face);node.append(body);
    }else if(entry.kind==="rect"){
      node.style.backgroundColor=hex(entry.color,entry.alpha??1);
      if(entry.blur>0)node.style.backdropFilter=`blur(${entry.blur*view.scale}px)`;
      if(entry.glow?.on)node.style.backgroundImage=glowCss(entry.glow,entry.w*view.scale,entry.h*view.scale);
      node.style.borderRadius=entry.radius*view.scale+"px";
      node.style.boxShadow=[edgeCss(entry),...plateShadows(entry,view.scale)].filter(Boolean).join(",");
    }else{
      const words=part("words"),body=part("words"),{w,h}=textBox(entry),room={w:Math.ceil(w*view.scale),h:Math.ceil(h*view.scale)};
      const edge=strokeLook(entry);
      if(edge.stroke>0){
        // The line lies under the letters and goes outwards only, so half of it is hidden.
        // SVG, because the line of CSS has spikes on sharp corners.
        const svg=document.createElementNS("http://www.w3.org/2000/svg","svg"),letters=part("letters"),from=textBox(entry);
        svg.setAttribute("class","outline");
        svg.style.cssText=`opacity:${edge.strokeAlpha};stroke:${edge.strokeColor};stroke-width:${edge.stroke*2*view.scale}px`;
        for(const {line,x,y} of linesOf(entry)){
          const row=document.createElementNS(svg.namespaceURI,"text");
          row.setAttribute("x",(x-from.x)*view.scale);row.setAttribute("y",(y-from.y)*view.scale);
          row.textContent=line;
          svg.append(row);
        }
        letters.textContent=entry.text;
        words.append(svg,letters);
      }else words.textContent=entry.text;
      for(const one of [words,body]){one.style.width=room.w+"px";one.style.height=room.h+"px"}
      body.style.marginLeft=(entry.w*view.scale-room.w)*leanOf(entry)+"px";
      words.style.textAlign=entry.align||"left";
      words.style.filter=insideCss(entry,view.scale,room,defs);
      body.style.filter=aroundCss(entry,view.scale,room,defs);
      body.append(words);node.append(body);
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
      if(entry.glow?.on)node.append(spotNode(entry.glow,entry.w*view.scale,entry.h*view.scale,26));
    }
    stage.append(node);
  }
  document.getElementById("effects").innerHTML=defs.join("");
  if(!state.sels.length&&current.glow?.on)stage.append(spotNode(current.glow,W*view.scale,H*view.scale,14));
  syncTools();
  if(!keepProps)props();
}

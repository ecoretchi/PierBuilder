// Draws the canvas on screen, its zoom and its grid.
import {W,H,state,view,card,item,pixels,lost,fitCanvas} from "./state.js";
import {stage} from "./dom.js";
import {hex,radiusOf,hasFill,hasBlur,strokeLook,lineStep,pictured,srcOf,leanOf} from "./look.js";
import {glowCss} from "./glow.js";
import {dotsCss,ringOf} from "./dots.js";
import {fades,fadeSteps,maskCss} from "./blur.js";
import {plateShadows,aroundCss,insideCss} from "./effects.js";
import {textBox,linesOf,facesOf} from "./render.js";
import {turnOf,pivotOf,cursorOf} from "./turn.js";
import {listCover} from "./cover.js";
import {know,showInside} from "./images.js";
import {listCards} from "./cards.js";
import {listLayers} from "./layers.js";
import {listUi} from "./uilive.js";
import {props} from "./props.js";
import {syncTools} from "./toolbar.js";
import {touched} from "./history.js";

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
// The wheel: the point of the canvas under the mouse stays under it. Near an edge the scroll may not reach that far yet,
// so the same point is kept for the next turns, until the mouse, the scroll or the zoom changes by other means.
let hold=null;
export function zoomAt(value,x,y){
  const wrap=document.querySelector(".stagewrap");
  if(!hold||hold.x!==x||hold.y!==y||hold.zoom!==view.zoom||hold.left!==wrap.scrollLeft||hold.top!==wrap.scrollTop){
    const box=stage.getBoundingClientRect();
    hold={x,y,across:(x-box.left)/box.width,down:(y-box.top)/box.height};
  }
  setZoom(value);
  const box=stage.getBoundingClientRect();
  wrap.scrollLeft+=box.left+hold.across*box.width-x;
  wrap.scrollTop+=box.top+hold.down*box.height-y;
  Object.assign(hold,{zoom:view.zoom,left:wrap.scrollLeft,top:wrap.scrollTop});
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
// The centre of a glow, to be dragged. It may be outside its frame and outside the canvas, so it lies over the canvas, not in it.
// It is always shown where it is: on a corner enough of the size handle stays free beside it.
function showSpot(glow,box){
  const w=box.w*view.scale,h=box.h*view.scale,node=document.createElement("div");
  node.className="spot";
  node.dataset.spot="1";
  node.title="Центр свечения";
  node.style.left=(box.x||0)*view.scale+glow.x/100*w+"px";
  node.style.top=(box.y||0)*view.scale+glow.y/100*h+"px";
  stage.parentElement.append(node);
}
const part=name=>{const node=document.createElement("div");node.className=name;return node};
function edgeCss(entry){
  const edge=strokeLook(entry);
  return edge.stroke>0?`${edge.inside?"inset ":""}0 0 0 ${Math.max(1,edge.stroke*view.scale)}px ${hex(edge.strokeColor,edge.strokeAlpha)}`:"";
}
export function draw(keepProps){
  const current=card(),other=fitCanvas(),defs=[];
  stage.style.width=(W*view.scale)+"px";
  stage.style.height=(H*view.scale)+"px";
  if(other)centre();
  listCover();
  listCards();
  listLayers();
  showInside();
  listUi();
  paintGrid();
  stage.innerHTML="";
  for(const entry of current.items){
    if(entry.hidden)continue;
    const node=document.createElement("div");
    node.dataset.id=entry.id;
    node.className=(pictured(entry)?"pic":entry.kind==="rect"||entry.kind==="dots"?"box":"txt")+(state.sels.includes(entry.id)?" sel":"")+(entry.locked?" locked":"");
    node.style.left=entry.x*view.scale+"px";
    node.style.top=entry.y*view.scale+"px";
    node.style.width=entry.w*view.scale+"px";
    node.style.height=entry.h*view.scale+"px";
    const turn=turnOf(entry);
    if(turn){
      const middle=pivotOf(entry);
      node.style.transformOrigin=(middle.x-entry.x)*view.scale+"px "+(middle.y-entry.y)*view.scale+"px";
      node.style.transform=`rotate(${turn}deg)`;
    }
    const box={w:Math.max(1,entry.w*view.scale),h:Math.max(1,entry.h*view.scale)};
    if(pictured(entry)){
      const face=part("face"),body=part("body");
      face.style.backgroundImage=`url("${srcOf(entry)}")`;
      face.style.opacity=entry.alpha??1;
      face.style.filter=insideCss(entry,view.scale,box,defs);
      node.style.borderRadius=radiusOf(entry)*view.scale+"px";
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
      if(strokeLook(entry).inside){
        // Over the picture, which would hide it.
        const line=part("face");
        line.style.boxShadow=edgeCss(entry);
        body.style.boxShadow="";
        body.append(line);
      }
      node.append(body);
      if(entry.kind==="image"){
        know(entry.src);
        if(lost.has(entry.src)){const mark=part("lostmark");mark.textContent="Нет файла";node.append(mark)}
      }
    }else if(entry.kind==="dots"){
      const field=part("dots"),body=part("body");
      Object.assign(field.style,dotsCss(entry,entry.color,view.scale));
      // The filter is measured by the node it hangs on, so the dots get a holder of the whole frame.
      const face=part("face");
      face.style.opacity=entry.alpha??1;
      face.style.filter=insideCss(entry,view.scale,box,defs);
      body.style.filter=aroundCss(entry,view.scale,box,defs);
      const edge=strokeLook(entry);
      face.append(field);
      if(edge.stroke>0){
        const rings=part("dots"),line=hex(edge.strokeColor,edge.strokeAlpha),far=-edge.stroke*view.scale+"px";
        if(edge.inside)Object.assign(rings.style,dotsCss(entry,line,view.scale,entry.size/2-edge.stroke));
        else Object.assign(rings.style,dotsCss(ringOf(entry,edge.stroke),line,view.scale),{left:far,top:far});
        face[edge.inside?"append":"prepend"](rings);
      }
      body.append(face);node.append(body);
    }else if(entry.kind==="rect"){
      let plate=node;
      if(hasBlur(entry)&&fades(entry)){
        // The steps of the blur lie under the colour, so the colour gets a sheet of its own on top of them.
        for(const {blur,sides} of fadeSteps(entry)){
          const frost=part("sheet");
          frost.style.backdropFilter=`blur(${blur*view.scale}px)`;
          frost.style.maskImage=maskCss(sides);
          node.append(frost);
        }
        plate=part("sheet");
        node.append(plate);
      }else if(hasBlur(entry))node.style.backdropFilter=`blur(${entry.blur*view.scale}px)`;
      node.style.borderRadius=radiusOf(entry)*view.scale+"px";
      if(hasFill(entry))plate.style.backgroundColor=hex(entry.color,entry.alpha??1);
      if(entry.glow?.on)plate.style.backgroundImage=glowCss(entry.glow,entry.w*view.scale,entry.h*view.scale);
      plate.style.boxShadow=[edgeCss(entry),...plateShadows(entry,view.scale)].filter(Boolean).join(",");
    }else{
      const edge=strokeLook(entry);
      for(const [at,face] of facesOf(entry).entries()){
        const words=part("words"),body=part("words"),{w,h}=textBox(face),room={w:Math.ceil(w*view.scale),h:Math.ceil(h*view.scale)};
        if(edge.stroke>0){
          // The line goes both ways. Under the letters only its outer half is seen, over them it is cut to the inner one.
          // SVG, because the line of CSS has spikes on sharp corners.
          const svg=document.createElementNS("http://www.w3.org/2000/svg","svg"),letters=part("letters"),from=textBox(face);
          svg.setAttribute("class","outline");
          svg.style.cssText=`opacity:${edge.strokeAlpha};stroke:${edge.strokeColor};stroke-width:${edge.stroke*2*view.scale}px;font:${face.weight} ${face.size*view.scale}px "${face.font}",sans-serif`;
          for(const {line,x,y} of linesOf(face)){
            const row=document.createElementNS(svg.namespaceURI,"text");
            row.setAttribute("x",(x-from.x)*view.scale);row.setAttribute("y",(y-from.y)*view.scale);
            row.textContent=line;
            svg.append(row);
          }
          letters.textContent=face.text;
          if(edge.inside){
            const cut=document.createElementNS(svg.namespaceURI,"clipPath"),lines=document.createElementNS(svg.namespaceURI,"g");
            cut.id="cut-"+entry.id+"-"+at;
            lines.setAttribute("clip-path",`url(#${cut.id})`);
            for(const row of [...svg.children]){cut.append(row.cloneNode(true));lines.append(row)}
            svg.append(cut,lines);
            words.append(letters,svg);
          }else words.append(svg,letters);
        }else words.textContent=face.text;
        for(const one of [words,body]){one.style.width=room.w+"px";one.style.height=room.h+"px"}
        body.style.position="absolute";
        body.style.left=(entry.w*view.scale-room.w)*leanOf(entry)+"px";
        body.style.top=(face.y-entry.y)*view.scale+"px";
        words.style.textAlign=entry.align||"left";
        words.style.font=`${face.weight} ${face.size*view.scale}px "${face.font}",sans-serif`;
        words.style.color=face.color;
        words.style.opacity=entry.alpha??1;
        words.style.lineHeight=lineStep(face)*view.scale+"px";
        words.style.filter=insideCss(entry,view.scale,room,defs);
        body.style.filter=aroundCss(entry,view.scale,room,defs);
        body.append(words);node.append(body);
      }
    }
    if(state.sels.length===1&&entry.id===state.sel&&!entry.locked){
      for(const grip of ["n","e","s","w","ne","se","sw","nw"]){
        const handle=document.createElement("div");
        handle.className="handle "+grip;
        handle.dataset.grip=grip;
        if(turn)handle.style.cursor=cursorOf(grip,turn);
        node.append(handle);
      }
    }
    stage.append(node);
  }
  document.getElementById("effects").innerHTML=defs.join("");
  stage.parentElement.querySelector("[data-spot]")?.remove();
  const lit=state.sels.length===1?item():null;
  if(lit?.glow?.on&&!lit.hidden&&!lit.locked)showSpot(lit.glow,lit);
  else if(!state.sels.length&&current.glow?.on)showSpot(current.glow,{w:W,h:H});
  syncTools();
  if(!keepProps)props();
  syncPropsHead();
  touched();
}
function syncPropsHead(){
  const zoom=document.querySelector(".zoombar"),head=document.querySelector(".propshead");
  if(zoom&&head)head.style.height=zoom.offsetHeight+"px";
}
new ResizeObserver(syncPropsHead).observe(document.querySelector(".zoombar"));

// Moving an edge or a corner: grid, proportions, cropping in real pixels, undo of a size.
import {state,view,card,pixels} from "./state.js";
import {draw} from "./view.js";
import {keepsRatio} from "./look.js";
import {turnOf,spin,seenAt} from "./turn.js";

export function snapGrid(value){
  return view.gridOn?Math.round(value/view.gridSize)*view.gridSize:Math.round(value);
}
function snapResizeBox(grip,box,ox,oy,ow,oh){
  if(!view.gridOn)return box;
  let {x,y,w,h}=box;
  const right=ox+ow,bottom=oy+oh;
  if(grip.includes("w")){
    x=snapGrid(x);
    w=right-x;
  }else if(grip.includes("e"))w=snapGrid(x+w)-x;
  if(grip.includes("n")){
    y=snapGrid(y);
    h=bottom-y;
  }else if(grip.includes("s"))h=snapGrid(y+h)-y;
  return {x,y,w,h};
}
function holdResizeRatio(drag,grip,box){
  const ratio=drag.ow/drag.oh;
  let {x,y,w,h}=box;
  if(grip.length===2){
    if(Math.abs(w-drag.ow)/drag.ow>=Math.abs(h-drag.oh)/drag.oh)h=w/ratio;
    else w=h*ratio;
  }else if(grip==="e"||grip==="w")h=w/ratio;
  else w=h*ratio;
  if(grip.includes("w"))x=drag.ox+drag.ow-w;
  if(grip.includes("n"))y=drag.oy+drag.oh-h;
  return {x,y,w,h};
}
export function fitActual(entry){
  const size=pixels.get(entry.src);
  if(!size)return;
  entry.cx=Math.max(0,Math.min(entry.cx||0,size.w-1));
  entry.cy=Math.max(0,Math.min(entry.cy||0,size.h-1));
  entry.w=Math.max(1,Math.min(entry.w,size.w-entry.cx));
  entry.h=Math.max(1,Math.min(entry.h,size.h-entry.cy));
}
export function rememberSize(entry){
  if(!entry||entry.kind!=="image")return;
  if(state.sizeEdit&&state.sizeEdit.id===entry.id)return;
  state.sizeEdit={id:entry.id,x:entry.x,y:entry.y,w:entry.w,h:entry.h,cx:entry.cx||0,cy:entry.cy||0,actual:!!entry.actual};
}
export function cancelSize(){
  if(!state.sizeEdit)return;
  const entry=card()?.items.find(item=>item.id===state.sizeEdit.id);
  if(entry){
    entry.x=state.sizeEdit.x;entry.y=state.sizeEdit.y;
    entry.w=state.sizeEdit.w;entry.h=state.sizeEdit.h;
    entry.cx=state.sizeEdit.cx;entry.cy=state.sizeEdit.cy;
    entry.actual=state.sizeEdit.actual;
  }
  state.sizeEdit=null;
  draw();
}
export function resizeEntry(entry,drag,dx,dy){
  const turn=turnOf(entry);
  if(!turn)return resizeStraight(entry,drag,dx,dy);
  // The mouse moves along the canvas, the edges along the turned frame. The side across from the mouse stays where it is seen,
  // although the middle of the turn moves with the letters.
  const {grip,ox,oy,ow,oh}=drag,x=grip.includes("w")?ox+ow:ox,y=grip.includes("n")?oy+oh:oy;
  const before=seenAt({...entry,x:ox,y:oy,w:ow,h:oh},x,y),way=spin(dx,dy,-turn);
  resizeStraight(entry,drag,way.x,way.y);
  const after=seenAt(entry,grip.includes("w")?entry.x+entry.w:entry.x,grip.includes("n")?entry.y+entry.h:entry.y);
  entry.x=Math.round(entry.x+before.x-after.x);
  entry.y=Math.round(entry.y+before.y-after.y);
}
function resizeStraight(entry,drag,dx,dy){
  const grip=drag.grip;
  let x=drag.ox,y=drag.oy,w=drag.ow,h=drag.oh;
  let cx=drag.ocx||0,cy=drag.ocy||0;
  if(grip.includes("e"))w=drag.ow+dx;
  if(grip.includes("w")){w=drag.ow-dx;x=drag.ox+dx}
  if(grip.includes("s"))h=drag.oh+dy;
  if(grip.includes("n")){h=drag.oh-dy;y=drag.oy+dy}
  if(keepsRatio(entry)&&drag.ow>0&&drag.oh>0)({x,y,w,h}=holdResizeRatio(drag,grip,{x,y,w,h}));
  ({x,y,w,h}=snapResizeBox(grip,{x,y,w,h},drag.ox,drag.oy,drag.ow,drag.oh));
  if(keepsRatio(entry)&&drag.ow>0&&drag.oh>0)({x,y,w,h}=holdResizeRatio(drag,grip,{x,y,w,h}));
  if(w<40){if(grip.includes("w"))x=drag.ox+drag.ow-40;w=40}
  if(h<24){if(grip.includes("n"))y=drag.oy+drag.oh-24;h=24}
  if(keepsRatio(entry)&&drag.ow>0&&drag.oh>0){
    const ratio=drag.ow/drag.oh;
    if(w<40||h<24){
      if(40/ratio>=24){w=40;h=40/ratio}
      else{h=24;w=24*ratio}
      if(grip.includes("w"))x=drag.ox+drag.ow-w;
      if(grip.includes("n"))y=drag.oy+drag.oh-h;
    }
  }
  if(entry.kind==="image"&&entry.actual){
    const size=pixels.get(entry.src);
    if(grip.includes("w"))cx=(drag.ocx||0)+(x-drag.ox);
    if(grip.includes("n"))cy=(drag.ocy||0)+(y-drag.oy);
    if(size){
      if(cx<0){const cut=-cx;if(grip.includes("w")){x+=cut;w-=cut}cx=0}
      if(cy<0){const cut=-cy;if(grip.includes("n")){y+=cut;h-=cut}cy=0}
      if(cx+w>size.w){const over=cx+w-size.w;w-=over;if(grip.includes("w"))x+=over}
      if(cy+h>size.h){const over=cy+h-size.h;h-=over;if(grip.includes("n"))y+=over}
    }
    entry.cx=Math.round(cx);
    entry.cy=Math.round(cy);
  }
  entry.x=Math.round(x);
  entry.y=Math.round(y);
  entry.w=Math.round(w);
  entry.h=Math.round(h);
}

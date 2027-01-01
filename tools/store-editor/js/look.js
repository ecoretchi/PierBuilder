// How an element looks. The canvas on screen and the exported file both ask here.
import {state,logoOf} from "./state.js";
import {logoSvg} from "./logo.js";
export function hex(color,alpha){
  const n=color.replace("#","");
  const r=parseInt(n.slice(0,2),16),g=parseInt(n.slice(2,4),16),b=parseInt(n.slice(4,6),16);
  return `rgba(${r},${g},${b},${alpha})`;
}
// The contour is switched by edgeOn. A layer from before that switch has a contour when it can be seen.
export const hasEdge=entry=>entry.edgeOn??!!(entry.shareStroke||entry.stroke>0&&(entry.strokeAlpha??1)>0);
const firstEdge=entry=>({text:"#0b1824",pair:"#0b1824",dots:"#0b1824",rect:entry.color})[entry.kind]||"#bad6e8";
export function strokeLook(entry){
  const look=entry.shareStroke?state.stroke:{stroke:entry.stroke??0,strokeColor:entry.strokeColor||firstEdge(entry),strokeAlpha:entry.strokeAlpha??1,edgeIn:entry.edgeIn};
  // The rings of two dots meet, but never overlap.
  // A line that goes inwards has no more room than half of what it lies in.
  const inside=!!look.edgeIn,room=entry.kind==="text"||entry.kind==="pair"?Infinity:entry.kind==="dots"?(inside?entry.size:entry.gap)/2:inside?Math.min(entry.w,entry.h)/2:Infinity;
  return {...look,stroke:Math.min(look.stroke,hasEdge(entry)?room:0),inside};
}
// How much larger the contour makes the layer.
export function edgeOut(entry){
  const edge=strokeLook(entry);
  return edge.inside?0:edge.stroke;
}
export function switchEdge(entry,on){
  entry.edgeOn=on;
  // A contour of no width or no colour would look like a box that does nothing.
  if(on&&!entry.shareStroke&&!(entry.stroke>0&&(entry.strokeAlpha??1)>0))Object.assign(entry,{stroke:entry.stroke||4,strokeColor:entry.strokeColor||firstEdge(entry),strokeAlpha:1});
}
// The colour and the blur of a rectangle have switches of their own. A layer from before them has what can be seen.
export const hasFill=entry=>entry.fillOn??(entry.alpha??1)>0;
export const hasBlur=entry=>entry.blurOn??entry.blur>0;
// Corners are rounded only while their box is on, so the radius is asked for here.
export const hasRound=entry=>entry.roundOn??entry.radius>0;
export const radiusOf=entry=>hasRound(entry)?entry.radius:0;
export function switchRound(entry,on){
  entry.roundOn=on;
  if(on&&!(entry.radius>0))entry.radius=22;
}
export function switchFill(entry,on){
  entry.fillOn=on;
  if(on&&!((entry.alpha??1)>0))entry.alpha=.35;
}
export function switchBlur(entry,on){
  entry.blurOn=on;
  if(on&&!(entry.blur>0))entry.blur=20;
}
// A logo is a picture too, only drawn from the settings and the version of the project.
export const isPasted=entry=>!!entry.src?.startsWith("/docs/store/pasted/");
export const pictured=entry=>entry.kind==="image"||entry.kind==="logo";
export const keepsRatio=entry=>entry.kind==="logo"||entry.kind==="image"&&state.keepRatio;
const logoFaces=new WeakMap();
function logoSrc(entry){
  const look=logoOf(entry),plate=entry.plate!==false,key=state.version+plate+JSON.stringify(look);
  let face=logoFaces.get(entry);
  if(face?.key!==key)logoFaces.set(entry,face={key,src:"data:image/svg+xml,"+encodeURIComponent(logoSvg(look,state.version,plate))});
  return face.src;
}
export const srcOf=entry=>entry.kind==="logo"?logoSrc(entry):entry.src;
// Where the free room of a line goes: 0 the text stands at the left, 1 at the right.
export const leanOf=entry=>({center:.5,right:1})[entry.align]||0;
export const lineStep=entry=>entry.size+4;
// A pair is a title and a line under it. The gap is the space between those two blocks.
export const pairGap=entry=>Math.max(0,Number(entry.gap)||0);
export function textHeight(entry){
  if(entry.kind==="pair"){
    const head=entry.text.split("\n").length*lineStep(entry);
    const tail=(entry.line||"").split("\n").length*lineStep({size:entry.lineSize??24});
    return head+pairGap(entry)+tail+12;
  }
  return entry.text.split("\n").length*lineStep(entry)+12;
}

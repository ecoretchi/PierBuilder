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
const firstEdge=entry=>({text:"#0b1824",dots:"#0b1824",rect:entry.color})[entry.kind]||"#bad6e8";
export function strokeLook(entry){
  const look=entry.shareStroke?state.stroke:{stroke:entry.stroke??0,strokeColor:entry.strokeColor||firstEdge(entry),strokeAlpha:entry.strokeAlpha??1};
  // The rings of two dots meet, but never overlap.
  const most=!hasEdge(entry)?0:entry.kind==="dots"?entry.gap/2:Infinity;
  return look.stroke>most?{...look,stroke:most}:look;
}
export function switchEdge(entry,on){
  entry.edgeOn=on;
  // A contour of no width or no colour would look like a box that does nothing.
  if(on&&!entry.shareStroke&&!(entry.stroke>0&&(entry.strokeAlpha??1)>0))Object.assign(entry,{stroke:entry.stroke||4,strokeColor:entry.strokeColor||firstEdge(entry),strokeAlpha:1});
}
// A logo is a picture too, only drawn from the settings and the version of the project.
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
export const textHeight=entry=>entry.text.split("\n").length*lineStep(entry)+12;

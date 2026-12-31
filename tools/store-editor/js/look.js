// How an element looks. The canvas on screen and the exported file both ask here.
import {state} from "./state.js";
export function hex(color,alpha){
  const n=color.replace("#","");
  const r=parseInt(n.slice(0,2),16),g=parseInt(n.slice(2,4),16),b=parseInt(n.slice(4,6),16);
  return `rgba(${r},${g},${b},${alpha})`;
}
export function strokeLook(entry){
  if(entry.shareStroke)return state.stroke;
  if(entry.kind==="rect")return {stroke:entry.stroke??0,strokeColor:entry.strokeColor||entry.color,strokeAlpha:entry.strokeAlpha??1};
  return {stroke:entry.stroke??0,strokeColor:entry.strokeColor||"#bad6e8",strokeAlpha:entry.strokeAlpha??1};
}
export const lineStep=entry=>entry.size+4;
export const textHeight=entry=>entry.text.split("\n").length*lineStep(entry)+12;

// The turn of a text, in degrees clockwise. It goes round the middle of the letters, not of the frame, which is often much wider.
import {textBox} from "./render.js";

export const canTurn=entry=>entry.kind==="text"||entry.kind==="pair";
export const turnOf=entry=>canTurn(entry)&&Number(entry.turn)||0;
// Any number of degrees as −180…180, with tenths.
export function wrapTurn(value){
  const turn=Math.round((Number(value)||0)*10)/10;
  return Math.abs(turn)<=180?turn:Math.round((((turn+180)%360+360)%360-180)*10)/10;
}
export function spin(x,y,degrees){
  const a=degrees*Math.PI/180,cos=Math.cos(a),sin=Math.sin(a);
  return {x:x*cos-y*sin,y:x*sin+y*cos};
}
export function pivotOf(entry){
  const box=textBox(entry);
  return {x:box.x+box.w/2,y:box.y+box.h/2};
}
// Where a point of the straight layer is seen on the canvas.
export function seenAt(entry,x,y){
  const middle=pivotOf(entry),far=spin(x-middle.x,y-middle.y,turnOf(entry));
  return {x:middle.x+far.x,y:middle.y+far.y};
}
// The upright box around a layer as it is seen.
export function boundsOf(entry){
  const {x,y,w,h}=entry;
  if(!turnOf(entry))return {l:x,t:y,r:x+w,b:y+h};
  const spots=[[x,y],[x+w,y],[x,y+h],[x+w,y+h]].map(([px,py])=>seenAt(entry,px,py)),xs=spots.map(one=>one.x),ys=spots.map(one=>one.y);
  return {l:Math.min(...xs),t:Math.min(...ys),r:Math.max(...xs),b:Math.max(...ys)};
}
const arrows=["ns","nesw","ew","nwse"],grips=["n","ne","e","se","s","sw","w","nw"];
export const cursorOf=(grip,degrees)=>arrows[((grips.indexOf(grip)+Math.round(degrees/45))%4+4)%4]+"-resize";

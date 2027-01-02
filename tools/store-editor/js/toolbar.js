// Buttons above the canvas: panel, zoom, grid, align, layers, help and new elements.
import {W,H,state,view,card,setSelection,dropSelection} from "./state.js";
import {text,pair,rect,dots,light,logo} from "./items.js";
import {setZoom,zoomAt,paintGrid,draw} from "./view.js";

function chosen(){
  return card().items.filter(entry=>state.sels.includes(entry.id));
}
function canShift(up){
  const items=card().items,ids=new Set(state.sels);
  return items.some((entry,index)=>ids.has(entry.id)&&(up?index<items.length-1&&!ids.has(items[index+1].id):index>0&&!ids.has(items[index-1].id)));
}
function shiftLayer(up){
  const items=card().items,ids=new Set(state.sels);
  if(up){
    for(let index=items.length-2;index>=0;index--){
      if(ids.has(items[index].id)&&!ids.has(items[index+1].id))[items[index],items[index+1]]=[items[index+1],items[index]];
    }
  }else{
    for(let index=1;index<items.length;index++){
      if(ids.has(items[index].id)&&!ids.has(items[index-1].id))[items[index],items[index-1]]=[items[index-1],items[index]];
    }
  }
}
function alignCenter(horizontal){
  const items=chosen();
  if(!items.length)return;
  const left=Math.min(...items.map(entry=>entry.x)),top=Math.min(...items.map(entry=>entry.y));
  const right=Math.max(...items.map(entry=>entry.x+entry.w)),bottom=Math.max(...items.map(entry=>entry.y+entry.h));
  const shift=horizontal?Math.round((W-(right-left))/2-left):Math.round((H-(bottom-top))/2-top);
  for(const entry of items){
    if(horizontal)entry.x=Math.round(entry.x+shift);
    else entry.y=Math.round(entry.y+shift);
  }
  draw();
}
export function syncTools(){
  const on=state.sels.length>0;
  document.getElementById("alignH").disabled=!on;
  document.getElementById("alignV").disabled=!on;
  document.getElementById("layerUp").disabled=!canShift(true);
  document.getElementById("layerDown").disabled=!canShift(false);
  document.getElementById("dropLayer").disabled=!on;
}
document.getElementById("alignH").onclick=()=>alignCenter(true);
document.getElementById("alignV").onclick=()=>alignCenter(false);
document.getElementById("layerUp").onclick=()=>{if(canShift(true)){shiftLayer(true);draw()}};
document.getElementById("layerDown").onclick=()=>{if(canShift(false)){shiftLayer(false);draw()}};
document.getElementById("dropLayer").onclick=()=>{
  if(!state.sels.length)return;
  dropSelection();
  draw();
};

document.getElementById("toggleLeft").onclick=()=>{
  const left=document.getElementById("left");
  const hide=!left.hidden;
  left.hidden=hide;
  const button=document.getElementById("toggleLeft");
  button.classList.toggle("off",hide);
  button.title=hide?"Показать левую панель":"Скрыть левую панель";
  button.setAttribute("aria-label",button.title);
  setZoom(view.zoom);
};
document.getElementById("zoomOut").onclick=()=>setZoom(view.zoom-5);
document.getElementById("zoomIn").onclick=()=>setZoom(view.zoom+5);
export const helpBox=document.getElementById("help");
function showHelp(){helpBox.hidden=false}
export function hideHelp(){helpBox.hidden=true}
document.getElementById("helpBtn").onclick=showHelp;
document.getElementById("helpClose").onclick=hideHelp;
helpBox.onclick=event=>{if(event.target===helpBox)hideHelp()};
document.getElementById("zoom").oninput=event=>setZoom(event.target.value);
function showGridSlider(){
  const on=view.gridOn;
  document.getElementById("gridSize").hidden=!on;
  document.getElementById("gridAlpha").hidden=!on;
  document.getElementById("gridAlphaValue").hidden=!on;
}
document.getElementById("gridBtn").onclick=()=>{
  view.gridOn=!view.gridOn;
  const button=document.getElementById("gridBtn");
  button.classList.toggle("on",view.gridOn);
  button.setAttribute("aria-pressed",view.gridOn?"true":"false");
  showGridSlider();
  paintGrid();
};
showGridSlider();
document.getElementById("gridSize").onchange=event=>{
  view.gridSize=Math.max(4,Math.min(200,Math.round(Number(event.target.value)||20)));
  event.target.value=view.gridSize;
  paintGrid();
};
document.getElementById("gridSize").oninput=event=>{
  const next=Math.round(Number(event.target.value));
  if(!Number.isFinite(next)||next<4)return;
  view.gridSize=Math.min(200,next);
  paintGrid();
};
document.getElementById("gridAlpha").oninput=event=>{
  view.gridAlpha=Math.max(0,Math.min(100,Math.round(Number(event.target.value)||0)));
  document.getElementById("gridAlphaValue").textContent=view.gridAlpha+"%";
  paintGrid();
};
document.querySelector(".stagewrap").addEventListener("wheel",event=>{
  if(!event.ctrlKey)return;
  event.preventDefault();
  // The wheel goes no further than the slider, only the button does.
  zoomAt(event.deltaY<0?Math.max(view.zoom,Math.min(200,view.zoom+10)):view.zoom-10,event.clientX,event.clientY);
},{passive:false});
// New elements are laid out for a card. On another canvas they go to its middle.
function middle(entry){
  if(!card().cover)return;
  if(entry.kind==="text"||entry.kind==="pair"){entry.w=Math.min(entry.w,W-entry.x*2);return}
  entry.x=Math.round((W-entry.w)/2);entry.y=Math.round((H-entry.h)/2);
}
const makers={addText:()=>text("New text",200,36,700),addPair:()=>pair("Heading","Line under the heading.",200),addRect:rect,addDots:dots,addGlow:light,addLogo:logo};
for(const [button,make] of Object.entries(makers))document.getElementById(button).onclick=()=>{const entry=make();middle(entry);card().items.push(entry);setSelection([entry.id]);draw()};
// The same page the listing of the mod links to.
document.getElementById("donateBtn").onclick=()=>window.open("https://ko-fi.com/mcgeenerman","_blank","noopener");

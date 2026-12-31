// Buttons above the canvas: panel, zoom, grid, help, new elements.
import {view,card,setSelection} from "./state.js";
import {text,rect} from "./items.js";
import {setZoom,paintGrid,draw} from "./view.js";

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
document.getElementById("zoomOut").onclick=()=>setZoom(view.zoom-10);
document.getElementById("zoomIn").onclick=()=>setZoom(view.zoom+10);
export const helpBox=document.getElementById("help");
function showHelp(){helpBox.hidden=false}
export function hideHelp(){helpBox.hidden=true}
document.getElementById("helpBtn").onclick=showHelp;
document.getElementById("helpClose").onclick=hideHelp;
helpBox.onclick=event=>{if(event.target===helpBox)hideHelp()};
document.getElementById("zoom").oninput=event=>setZoom(event.target.value);
document.getElementById("gridBtn").onclick=()=>{
  view.gridOn=!view.gridOn;
  const button=document.getElementById("gridBtn");
  button.classList.toggle("on",view.gridOn);
  button.setAttribute("aria-pressed",view.gridOn?"true":"false");
  paintGrid();
};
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
  setZoom(view.zoom+(event.deltaY<0?10:-10));
},{passive:false});
document.getElementById("addText").onclick=()=>{const entry=text("New text",200,36,700);card().items.push(entry);setSelection([entry.id]);draw()};
document.getElementById("addRect").onclick=()=>{const entry=rect();card().items.push(entry);setSelection([entry.id]);draw()};

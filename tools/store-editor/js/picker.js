// Colours: the background swatches and the Coloris palette.
import {state,card,item,backgrounds} from "./state.js";
import {draw,paintGrid} from "./view.js";
import {touched} from "./history.js";

function markBackground(){
  const current=card().background;
  document.querySelectorAll("[data-bg]").forEach(button=>button.classList.toggle("on",button.dataset.bg===current));
  const picker=document.querySelector('#props [data-pick="background"]');
  if(picker)picker.style.background=current;
}
export function setBackground(color){
  if(!/^#[0-9a-fA-F]{6}$/.test(color))return;
  card().background=color.toLowerCase();
  paintGrid();
  markBackground();
  touched();
}
// The element the palette was opened for. A click elsewhere changes the selection before the palette closes.
let pickerEntry=null;
let pickerSet=null;
let pickerKind=null,pickerBefore="#000000";
function solidHex(value){
  const text=String(value||"").trim();
  if(/^#[0-9a-fA-F]{6}$/.test(text))return text.toLowerCase();
  const probe=document.createElement("canvas").getContext("2d");
  probe.fillStyle="#000000";
  probe.fillStyle=text;
  const parsed=String(probe.fillStyle||"");
  if(/^#[0-9a-f]{6}$/i.test(parsed))return parsed.toLowerCase();
  const rgb=/^rgba?\((\d+),\s*(\d+),\s*(\d+)/i.exec(parsed);
  if(!rgb)return "";
  return "#"+[rgb[1],rgb[2],rgb[3]].map(part=>Number(part).toString(16).padStart(2,"0")).join("");
}
function applyPicker(color){
  const hex=solidHex(color);
  if(!hex||!pickerKind)return;
  if(pickerKind==="custom"){pickerSet(hex);return}
  if(pickerKind==="background"){setBackground(hex);return}
  if(pickerKind==="sharedStroke"){
    state.stroke.strokeColor=hex;
    const button=document.querySelector('#props [data-pick="sharedStroke"]');
    if(button)button.style.background=hex;
    draw(true);
    return;
  }
  const entry=pickerEntry;
  if(!entry)return;
  entry[pickerKind]=hex;
  const button=document.querySelector('#props [data-pick="'+pickerKind+'"]');
  if(button&&entry===item())button.style.background=hex;
  draw(true);
}
const shade=document.getElementById("colorisField");
Coloris({
  el:shade,
  wrap:false,
  themeMode:"auto",
  alpha:false,
  format:"hex",
  swatches:backgrounds.concat(["#ffffff","#f0a04a","#4cc3f0","#d5ecf7","#bad6e8"]),
  a11y:{open:"Открыть палитру",close:"Закрыть палитру",clear:"Сбросить цвет",marker:"Насыщенность: {s}. Яркость: {v}.",hueSlider:"Оттенок",alphaSlider:"Прозрачность",input:"Цвет",format:"Формат цвета",swatch:"Образец цвета",instruction:"Выбор насыщенности и яркости. Стрелки меняют цвет."},
  onChange:color=>{if(pickerKind)applyPicker(color)}
});
shade.addEventListener("close",()=>{
  if(pickerKind)applyPicker(shade.value||pickerBefore);
  pickerKind=null;
  shade.blur();
});
// For a colour that is not a plain field of the element.
export function openColor(button,color,set){
  pickerSet=value=>{button.style.background=value;set(value)};
  openPicker("custom",button,color);
}
export function openPicker(kind,button,color){
  const entry=item();
  pickerKind=kind;
  pickerEntry=entry;
  Coloris({themeMode:"auto"});
  pickerBefore=solidHex(color||(kind==="background"?card().background:kind==="sharedStroke"?state.stroke.strokeColor:entry&&entry[kind])||"#000000")||"#000000";
  const box=button.getBoundingClientRect();
  shade.style.left=box.left+"px";
  shade.style.top=box.top+"px";
  shade.value=pickerBefore;
  shade.dispatchEvent(new Event("input",{bubbles:true}));
  setTimeout(()=>shade.click(),0);
}

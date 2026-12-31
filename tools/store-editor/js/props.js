// The panel on the right: settings of what is selected.
import {state,view,card,item,dropSelection,backgrounds} from "./state.js";
import {ico,safe} from "./dom.js";
import {strokeLook,textHeight} from "./look.js";
import {draw} from "./view.js";
import {know} from "./images.js";
import {snapGrid,fitActual,rememberSize,cancelSize} from "./resize.js";
import {openPicker,setBackground} from "./picker.js";

const fonts=["Segoe UI","Calibri","Arial","Tahoma","Verdana","Trebuchet MS","Georgia","Times New Roman","Cambria","Consolas","Impact"];
function canShift(up){
  const items=card().items,chosen=new Set(state.sels);
  return items.some((entry,index)=>chosen.has(entry.id)&&(up?index<items.length-1&&!chosen.has(items[index+1].id):index>0&&!chosen.has(items[index-1].id)));
}
function shiftLayer(up){
  const items=card().items,chosen=new Set(state.sels);
  if(up){
    for(let index=items.length-2;index>=0;index--){
      if(chosen.has(items[index].id)&&!chosen.has(items[index+1].id))[items[index],items[index+1]]=[items[index+1],items[index]];
    }
  }else{
    for(let index=1;index<items.length;index++){
      if(chosen.has(items[index].id)&&!chosen.has(items[index-1].id))[items[index],items[index-1]]=[items[index-1],items[index]];
    }
  }
}
function layerTools(){
  return `<div class="layerbar">
    <button data-act="layerUp" class="icon" title="Слой выше" aria-label="Слой выше" ${canShift(true)?"":"disabled"}>${ico("chevron-up")}</button>
    <button data-act="layerDown" class="icon" title="Слой ниже" aria-label="Слой ниже" ${canShift(false)?"":"disabled"}>${ico("chevron-down")}</button>
    <button data-act="remove" class="icon" title="Удалить" aria-label="Удалить">${ico("trash-2")}</button>
  </div>`;
}
function strokeFields(look,shared){
  const prefix=shared?"data-stroke":"data-item";
  return `<label data-caption="stroke">Толщина контура ${look.stroke}</label><input ${prefix}="stroke" type="range" min="0" max="24" value="${look.stroke}">
    <label>Цвет контура</label><button class="palette" data-pick="${shared?"sharedStroke":"strokeColor"}" title="Палитра" style="background:${look.strokeColor}"></button>
    <label data-caption="strokeAlpha">Прозрачность контура ${Math.round(look.strokeAlpha*100)}%</label><input ${prefix}="strokeAlpha" type="range" min="0" max="100" value="${Math.round(look.strokeAlpha*100)}">`;
}
export function props(){
  // A field that goes away with a typed number still reports a change. It must not bring the old size back.
  typed=null;
  const box=document.getElementById("props"),current=card(),entry=item();
  if(state.sels.length>1){
    const edged=state.sels.map(id=>card().items.find(one=>one.id===id)).filter(one=>one&&(one.kind==="image"||one.kind==="rect"));
    const shared=edged.length>0&&edged.every(one=>one.shareStroke);
    box.innerHTML=`<div class="note">Выбрано ${state.sels.length}. Перетащите любой выбранный элемент, чтобы сдвинуть все вместе.</div>
      ${edged.length?`<label class="check"><input data-many="shareStroke" type="checkbox" ${shared?"checked":""}> Общий контур</label>`:""}
      ${layerTools()}`;
    const manyShare=box.querySelector('[data-many="shareStroke"]');
    if(manyShare)manyShare.indeterminate=edged.some(one=>one.shareStroke)&&edged.some(one=>!one.shareStroke);
    return;
  }
  if(!entry){
    box.innerHTML=`<label>Фон</label><div class="swatches">${backgrounds.map(color=>`<button data-bg="${color}" title="${color}" class="${color===current.background?"on":""}" style="background:${color}"></button>`).join("")}<button class="palette" data-pick="background" title="Палитра" style="background:${current.background}"></button></div>
      <label>Общий контур</label>
      <div class="note">Его берут картинки и прямоугольники с галочкой «Общий контур».</div>
      ${strokeFields(state.stroke,true)}
      <div class="note">Выберите картинку, текст или прямоугольник на холсте.</div>`;
    return;
  }
  if(entry.kind==="text"){
    box.innerHTML=`<label>Текст</label><textarea data-item="text" rows="3">${safe(entry.text)}</textarea>
      <label>Шрифт</label><select data-item="font">${fonts.map(font=>`<option ${font===entry.font?"selected":""}>${font}</option>`).join("")}</select>
      <div class="row"><div><label>Размер</label><input data-item="size" type="number" min="10" max="160" value="${entry.size}"></div>
      <div><label>Насыщенность</label><input data-item="weight" type="number" min="400" max="900" step="100" value="${entry.weight}"></div></div>
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      ${place(entry)}
      ${layerTools()}`;
    return;
  }
  if(entry.kind==="rect"){
    box.innerHTML=`<label>Прямоугольник</label>
      ${place(entry)}
      <label data-caption="radius">Скругление ${entry.radius}</label><input data-item="radius" type="range" min="0" max="120" value="${entry.radius}">
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">
      <label class="check"><input data-item="shareStroke" type="checkbox" ${entry.shareStroke?"checked":""}> Общий контур</label>
      ${entry.shareStroke?"":strokeFields(strokeLook(entry),false)}
      ${layerTools()}`;
    return;
  }
  box.innerHTML=`<label>Картинка</label><div class="note">${entry.src.startsWith("data:")?"Вставлена из буфера":safe(entry.src)}</div>
    ${place(entry)}
    <label class="check" title="Аспект ратио"><input data-ratio="1" type="checkbox" ${state.keepRatio?"checked":""} aria-label="Аспект ратио">${ico("ratio")}</label>
    <label class="check"><input data-item="actual" type="checkbox" ${entry.actual?"checked":""}> Actual pix</label>
    <div class="note">${entry.actual?"Картинка в настоящих пикселях. Меньшая рамка обрезает края.":"Рамка растягивает картинку. Actual pix показывает её в настоящих пикселях и режет края."}</div>
    ${state.sizeEdit&&state.sizeEdit.id===entry.id?`<button data-act="cancelSize" class="icon" title="Отменить размер" aria-label="Отменить размер" style="margin-top:8px">${ico("undo-2")}</button>`:""}
    <label data-caption="radius">Скругление ${entry.radius}</label><input data-item="radius" type="range" min="0" max="80" value="${entry.radius}">
    <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">
    <label class="check"><input data-item="shareStroke" type="checkbox" ${entry.shareStroke?"checked":""}> Общий контур</label>
    ${entry.shareStroke?"":strokeFields(strokeLook(entry),false)}
    ${layerTools()}`;
}
function place(entry){
  return `<div class="row"><div><label>X</label><input data-item="x" type="number" value="${Math.round(entry.x)}"></div><div><label>Y</label><input data-item="y" type="number" value="${Math.round(entry.y)}"></div></div>
    <div class="row"><div><label>Ширина</label><input data-item="w" type="number" value="${Math.round(entry.w)}"></div><div><label>Высота</label><input data-item="h" type="number" value="${Math.round(entry.h)}"></div></div>`;
}
// Width and height typed by hand. Proportions come from the moment the field was entered, not from each digit.
const least={w:1,h:1};
let typed=null;
function typeSize(field){
  const {entry,ratio}=typed,key=field.dataset.item,value=Number(field.value);
  if(value<least[key])return;
  rememberSize(entry);
  entry[key]=value;
  if(state.keepRatio&&ratio){
    if(key==="w")entry.h=Math.max(least.h,Math.round(entry.w/ratio));
    else entry.w=Math.max(least.w,Math.round(entry.h*ratio));
  }
  if(entry.kind==="image"&&entry.actual)fitActual(entry);
  const other=key==="w"?"h":"w",box=document.querySelector('#props [data-item="'+other+'"]');
  if(box)box.value=Math.round(entry[other]);
  draw(true);
}
// The grid and the smallest size apply when the number is finished.
document.getElementById("props").onchange=event=>{
  const field=event.target,key=field.dataset.item;
  if(!typed||!least[key]||typed.entry!==item())return;
  const start=key==="w"?typed.entry.x:typed.entry.y;
  let value=Number(field.value)||typed.entry[key];
  if(view.gridOn)value=snapGrid(start+value)-start;
  field.value=Math.max(least[key],Math.round(value));
  typeSize(field);
  field.value=Math.round(typed.entry[key]);
};
function applyShareStroke(on){
  const look=state.stroke;
  for(const id of state.sels){
    const entry=card().items.find(one=>one.id===id);
    if(!entry||(entry.kind!=="image"&&entry.kind!=="rect"))continue;
    entry.shareStroke=on;
    if(!on){
      entry.stroke=look.stroke;
      entry.strokeColor=look.strokeColor;
      entry.strokeAlpha=look.strokeAlpha;
    }
  }
}
document.getElementById("props").oninput=event=>{
  const field=event.target;
  if(field.dataset.many==="shareStroke"){
    applyShareStroke(field.checked);
    draw();
    return;
  }
  if(field.dataset.ratio==="1"){
    state.keepRatio=field.checked;
    return;
  }
  if(field.dataset.stroke){
    const key=field.dataset.stroke;
    state.stroke[key]=key==="strokeAlpha"?Number(field.value)/100:Number(field.value);
    const label=document.querySelector(`#props [data-caption="${key}"]`);
    if(label)label.textContent=key==="strokeAlpha"?"Прозрачность контура "+Math.round(state.stroke.strokeAlpha*100)+"%":"Толщина контура "+state.stroke.stroke;
    draw(true);
    return;
  }
  const entry=item();
  if(!entry||!field.dataset.item)return;
  const key=field.dataset.item;
  if(key==="shareStroke"){
    applyShareStroke(field.checked);
    draw();
    return;
  }
  if(key==="actual"){
    rememberSize(entry);
    entry.actual=field.checked;
    if(entry.actual)know(entry.src,size=>{entry.w=size.w;entry.h=size.h;entry.cx=0;entry.cy=0;draw()});
    else draw();
    return;
  }
  if(least[key]){if(typed?.entry===entry)typeSize(field);return}
  entry[key]=field.type==="range"&&(key==="strokeAlpha"||key==="alpha")?Number(field.value)/100:field.type==="number"||field.type==="range"?Number(field.value):field.value;
  if(entry.kind==="text"&&(key==="size"||key==="text"))entry.h=Math.max(entry.h,textHeight(entry));
  sliderCaption(entry);
  draw(true);
};
function sliderCaption(entry){
  const box=document.getElementById("props");
  const set=(key,text)=>{const label=box.querySelector(`[data-caption="${key}"]`);if(label)label.textContent=text};
  if(entry.kind==="rect"){
    set("radius","Скругление "+entry.radius);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
  }else if(entry.kind==="image"){
    set("radius","Скругление "+entry.radius);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
  }else return;
  const look=strokeLook(entry);
  set("stroke","Толщина контура "+look.stroke);
  set("strokeAlpha","Прозрачность контура "+Math.round((look.strokeAlpha??1)*100)+"%");
}
document.getElementById("props").addEventListener("focusin",event=>{
  if(!least[event.target.dataset.item])return;
  const entry=item();
  typed={entry,ratio:entry.kind==="image"&&entry.h?entry.w/entry.h:0};
});
document.getElementById("props").onclick=event=>{
  const swatch=event.target.closest("[data-bg]");
  if(swatch){setBackground(swatch.dataset.bg);return}
  const pick=event.target.closest("[data-pick]");
  if(pick){openPicker(pick.dataset.pick,pick);return}
  const act=event.target.closest("[data-act]")?.dataset.act;
  if(!act)return;
  if(act==="cancelSize"){cancelSize();return}
  if(act==="layerUp"){shiftLayer(true);draw();return}
  if(act==="layerDown"){shiftLayer(false);draw();return}
  if(act==="remove")dropSelection();
  draw();
};

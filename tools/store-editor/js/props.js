// The panel on the right: settings of what is selected.
import {state,view,card,item,dropSelection,backgrounds} from "./state.js";
import {ico,safe} from "./dom.js";
import {strokeLook,hasEdge,switchEdge,textHeight,pictured,keepsRatio} from "./look.js";
import {glowOf} from "./glow.js";
import {glowFields,bindGlow} from "./glowpanel.js";
import {dotLimits} from "./dots.js";
import {blurMost} from "./blur.js";
import {effectPart,bindEffects} from "./effectpanel.js";
import {openLayer,retake,uiStale} from "./uilive.js";
import {logoFields,bindLogo} from "./logopanel.js";
import {coverPart,buildCover} from "./cover.js";
import {draw} from "./view.js";
import {know} from "./images.js";
import {snapGrid,fitActual,rememberSize,cancelSize} from "./resize.js";
import {openPicker,setBackground} from "./picker.js";

const fonts=["Segoe UI","Calibri","Arial","Tahoma","Verdana","Trebuchet MS","Georgia","Times New Roman","Cambria","Consolas","Impact"];
function removeTool(){
  return `<button data-act="remove" class="icon" title="Удалить" aria-label="Удалить" style="margin-top:10px">${ico("trash-2")}</button>`;
}
const glowPart=(owner,name)=>`<label class="check"><input data-glowon type="checkbox" ${owner.glow?.on?"checked":""}> ${name}</label>${owner.glow?.on?glowFields(owner.glow):""}`;
const sides={left:"По левому краю",center:"По центру",right:"По правому краю"};
const chosenTexts=()=>state.sels.map(id=>card().items.find(one=>one.id===id)).filter(one=>one?.kind==="text");
function alignPart(texts){
  return `<label>Выравнивание текста</label><div class="aligns">${Object.entries(sides).map(([side,name])=>`<button data-align="${side}" class="icon${texts.every(one=>(one.align||"left")===side)?" on":""}" title="${name}" aria-label="${name}">${ico("text-align-"+side)}</button>`).join("")}</div>`;
}
// One text moves inside its frame. Several also line up with each other, by the outer edges of all of them.
function alignTexts(side){
  const texts=chosenTexts(),left=Math.min(...texts.map(one=>one.x)),right=Math.max(...texts.map(one=>one.x+one.w));
  for(const one of texts){
    one.align=side;
    if(texts.length>1)one.x=Math.round(side==="left"?left:side==="right"?right-one.w:(left+right-one.w)/2);
  }
  draw();
}
const edgy=entry=>!entry.light;
function strokeFields(look,shared){
  const prefix=shared?"data-stroke":"data-item";
  return `<label data-caption="stroke">Толщина контура ${look.stroke}</label><input ${prefix}="stroke" type="range" min="${shared?0:1}" max="24" value="${look.stroke}">
    <label>Цвет контура</label><button class="palette" data-pick="${shared?"sharedStroke":"strokeColor"}" title="Палитра" style="background:${look.strokeColor}"></button>
    <label data-caption="strokeAlpha">Прозрачность контура ${Math.round(look.strokeAlpha*100)}%</label><input ${prefix}="strokeAlpha" type="range" min="0" max="100" value="${Math.round(look.strokeAlpha*100)}">`;
}
function edgePart(entry){
  const on=hasEdge(entry);
  return `<label class="check" title="Линия вокруг слоя"><input data-edge type="checkbox" ${on?"checked":""}> Контур</label>`+(on?`<div class="fx">
      <label class="check" title="Один на все слои, настраивается, когда ничего не выбрано"><input data-item="shareStroke" type="checkbox" ${entry.shareStroke?"checked":""}> Общий контур</label>
      ${entry.shareStroke?"":strokeFields(strokeLook(entry),false)}</div>`:"");
}
export function props(){
  // A field that goes away with a typed number still reports a change. It must not bring the old size back.
  typed=null;
  const box=document.getElementById("props"),current=card(),entry=item();
  if(state.sels.length>1){
    const edged=state.sels.map(id=>card().items.find(one=>one.id===id)).filter(one=>one&&edgy(one));
    const lined=edged.filter(hasEdge);
    box.innerHTML=`<div class="note">Выбрано ${state.sels.length}. Перетащите любой выбранный элемент, чтобы сдвинуть все вместе.</div>
      ${chosenTexts().length?alignPart(chosenTexts()):""}
      ${edged.length?`<label class="check"><input data-many="edge" type="checkbox" ${lined.length===edged.length?"checked":""}> Контур</label>`:""}
      ${lined.length?`<div class="fx"><label class="check"><input data-many="shareStroke" type="checkbox" ${lined.every(one=>one.shareStroke)?"checked":""}> Общий контур</label></div>`:""}
      ${removeTool()}`;
    const some=(key,list,has)=>{const field=box.querySelector(`[data-many="${key}"]`);if(field)field.indeterminate=list.some(has)&&!list.every(has)};
    some("edge",edged,hasEdge);some("shareStroke",lined,one=>one.shareStroke);
    return;
  }
  if(!entry){
    box.innerHTML=`${current.cover?coverPart():""}<label>Фон</label><div class="swatches">${backgrounds.map(color=>`<button data-bg="${color}" title="${color}" class="${color===current.background?"on":""}" style="background:${color}"></button>`).join("")}<button class="palette" data-pick="background" title="Палитра" style="background:${current.background}"></button></div>
      ${glowPart(current,"Свечение фона")}
      <label>Общий контур</label>
      <div class="note">Его берут слои с галочкой «Общий контур».</div>
      ${strokeFields(state.stroke,true)}
      <div class="note">Выберите картинку, текст или прямоугольник на холсте.</div>`;
    return;
  }
  if(entry.kind==="text"){
    box.innerHTML=`<label>Текст</label><textarea data-item="text" rows="3">${safe(entry.text)}</textarea>
      <label>Шрифт</label><select data-item="font">${fonts.map(font=>`<option ${font===entry.font?"selected":""}>${font}</option>`).join("")}</select>
      <div class="row"><div><label>Размер</label><input data-item="size" type="number" min="10" max="160" value="${entry.size}"></div>
      <div><label>Насыщенность</label><input data-item="weight" type="number" min="400" max="900" step="100" value="${entry.weight}"></div></div>
      ${alignPart([entry])}
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      ${place(entry)}
      ${edgePart(entry)}
      ${effectPart(entry)}
      ${removeTool()}`;
    return;
  }
  if(entry.light){
    box.innerHTML=`<label>Свечение</label>
      ${place(entry)}
      <label data-caption="radius">Скругление ${entry.radius}</label><input data-item="radius" type="range" min="0" max="120" value="${entry.radius}">
      ${glowPart(entry,"Включено")}
      <div class="note">Центр можно вести мышью: кружок внутри рамки.</div>
      ${removeTool()}`;
    return;
  }
  if(entry.kind==="dots"){
    box.innerHTML=`<label>Точки</label>
      ${place(entry)}
      <label data-caption="size">Размер точек ${entry.size}</label><input data-item="size" type="range" min="${dotLimits.size[0]}" max="${dotLimits.size[1]}" value="${entry.size}">
      <label data-caption="gap">Расстояние между точками ${entry.gap}</label><input data-item="gap" type="range" min="${dotLimits.gap[0]}" max="${dotLimits.gap[1]}" value="${entry.gap}">
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">
      ${edgePart(entry)}
      ${effectPart(entry)}
      ${removeTool()}`;
    return;
  }
  if(entry.kind==="rect"){
    box.innerHTML=`<label>Прямоугольник</label>
      ${place(entry)}
      <label data-caption="radius">Скругление ${entry.radius}</label><input data-item="radius" type="range" min="0" max="120" value="${entry.radius}">
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">
      <label data-caption="blur">Размытие под прямоугольником ${entry.blur||0}</label><input data-item="blur" type="range" min="0" max="${blurMost}" value="${entry.blur||0}">
      <div class="note">Размывает всё, что лежит ниже этого слоя. Видно, пока прозрачность цвета меньше 100%.</div>
      ${glowPart(entry,"Световое пятно внутри")}
      ${edgePart(entry)}
      ${effectPart(entry)}
      ${removeTool()}`;
    return;
  }
  if(entry.kind==="logo"){
    box.innerHTML=`<label>Логотип ${entry.logo.version?state.version:""}</label>
      ${place(entry)}
      <label class="check"><input data-item="plate" type="checkbox" ${entry.plate!==false?"checked":""}> С фоном</label>
      ${logoFields(entry)}
      <label data-caption="radius">Скругление ${entry.radius}</label><input data-item="radius" type="range" min="0" max="120" value="${entry.radius}">
      <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">
      ${edgePart(entry)}
      ${effectPart(entry)}
      ${removeTool()}`;
    return;
  }
  const live=entry.ui?`<label>UI Live · ${safe(entry.ui.title)}</label>
    <div class="note">${uiStale(entry)?"Интерфейс изменился после съёмки.":"Снято с панели из нынешнего кода."} Двойной клик по слою открывает панель.</div>
    <div class="row" style="margin-top:8px"><button data-act="uiOpen">Открыть</button><button data-act="uiRetake">Переснять</button></div>`:"";
  box.innerHTML=`${live||"<label>Картинка</label>"}<div class="note" ${live?"hidden":""}>${entry.src.startsWith("data:")?"Вставлена из буфера":safe(entry.src)}</div>
    ${place(entry)}
    <label class="check" title="Аспект ратио"><input data-ratio="1" type="checkbox" ${state.keepRatio?"checked":""} aria-label="Аспект ратио">${ico("ratio")}</label>
    <label class="check"><input data-item="actual" type="checkbox" ${entry.actual?"checked":""}> Actual pix</label>
    <div class="note">${entry.actual?"Картинка в настоящих пикселях. Меньшая рамка обрезает края.":"Рамка растягивает картинку. Actual pix показывает её в настоящих пикселях и режет края."}</div>
    ${state.sizeEdit&&state.sizeEdit.id===entry.id?`<button data-act="cancelSize" class="icon" title="Отменить размер" aria-label="Отменить размер" style="margin-top:8px">${ico("undo-2")}</button>`:""}
    <label data-caption="radius">Скругление ${entry.radius}</label><input data-item="radius" type="range" min="0" max="80" value="${entry.radius}">
    <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">
    ${edgePart(entry)}
      ${effectPart(entry)}
      ${removeTool()}`;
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
  if(keepsRatio(entry)&&ratio){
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
const chosen=()=>state.sels.map(id=>card().items.find(one=>one.id===id)).filter(one=>one&&edgy(one));
function applyShareStroke(on){
  const look=state.stroke;
  for(const entry of chosen().filter(hasEdge)){
    entry.shareStroke=on;
    entry.edgeOn=true;
    if(!on){
      entry.stroke=look.stroke||4;
      entry.strokeColor=look.strokeColor;
      entry.strokeAlpha=look.strokeAlpha;
    }
  }
}
const glowOwner=()=>state.sels.length>1?null:item()?.kind==="logo"?item().logo:item()||card();
bindLogo(document.getElementById("props"),all=>draw(!all));
bindGlow(document.getElementById("props"),()=>glowOwner()?.glow,()=>draw(true));
bindEffects(document.getElementById("props"),()=>state.sels.length>1?null:item(),all=>draw(!all));
document.getElementById("props").oninput=event=>{
  const field=event.target;
  if("glowon" in field.dataset){
    const owner=glowOwner();
    owner.glow={...(owner.glow||glowOf()),on:field.checked};
    draw();
    return;
  }
  if("edge" in field.dataset||field.dataset.many==="edge"){
    for(const one of chosen())switchEdge(one,field.checked);
    draw();
    return;
  }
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
  if(key==="plate"){entry.plate=field.checked;draw();return}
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
  if(!entry.shareStroke){
    const look=strokeLook(entry);
    set("stroke","Толщина контура "+look.stroke);
    set("strokeAlpha","Прозрачность контура "+Math.round(look.strokeAlpha*100)+"%");
  }
  if(entry.kind==="dots"){
    set("size","Размер точек "+entry.size);
    set("gap","Расстояние между точками "+entry.gap);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
    return;
  }
  if(entry.kind==="rect"){
    set("blur","Размытие под прямоугольником "+(entry.blur||0));
    set("radius","Скругление "+entry.radius);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
  }else if(pictured(entry)){
    set("radius","Скругление "+entry.radius);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
  }
}
document.getElementById("props").addEventListener("focusin",event=>{
  if(!least[event.target.dataset.item])return;
  const entry=item();
  typed={entry,ratio:pictured(entry)&&entry.h?entry.w/entry.h:0};
});
document.getElementById("props").onclick=event=>{
  const swatch=event.target.closest("[data-bg]");
  if(swatch){setBackground(swatch.dataset.bg);return}
  const pick=event.target.closest("[data-pick]");
  if(pick){openPicker(pick.dataset.pick,pick);return}
  const side=event.target.closest("[data-align]")?.dataset.align;
  if(side){alignTexts(side);return}
  const act=event.target.closest("[data-act]")?.dataset.act;
  if(!act)return;
  if(act==="uiOpen"){openLayer(item());return}
  if(act==="uiRetake"){retake([item()]);return}
  if(act==="cover"){buildCover(event.target.closest("[data-act]"));return}
  if(act==="cancelSize"){cancelSize();return}
  if(act==="remove")dropSelection();
  draw();
};

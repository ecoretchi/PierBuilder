// The panel on the right: settings of what is selected.
import {state,view,card,item,backgrounds,lost} from "./state.js";
import {ico,safe} from "./dom.js";
import {strokeLook,hasEdge,switchEdge,isPasted,hasFill,switchFill,hasRound,switchRound,hasBlur,switchBlur,textHeight,pictured,keepsRatio} from "./look.js";
import {glowOf} from "./glow.js";
import {glowFields,bindGlow} from "./glowpanel.js";
import {dotLimits} from "./dots.js";
import {blurMost,fadeSides,fadeOf,fades} from "./blur.js";
import {toolPart,groupPart,foldAllPart,markFoldAll} from "./tools.js";
import {effectPart,tintPart,bindEffects} from "./effectpanel.js";
import {openLayer,retake,uiStale} from "./uilive.js";
import {logoFields,bindLogo} from "./logopanel.js";
import {coverPart,buildCover} from "./cover.js";
import {draw} from "./view.js";
import {nameOf,ownName,typeOf} from "./layers.js";
import {know,saveInside} from "./images.js";
import {snapGrid,fitActual,rememberSize,cancelSize} from "./resize.js";
import {openPicker,setBackground} from "./picker.js";
import {canTurn,turnOf,wrapTurn} from "./turn.js";

const fonts=["Segoe UI","Calibri","Arial","Tahoma","Verdana","Trebuchet MS","Georgia","Times New Roman","Cambria","Consolas","Impact"];
// The settings of a tool that is off are shown as they will be once it is on.
const asOn=(entry,has,flip)=>{
  if(has(entry))return entry;
  const copy={...entry};
  flip(copy,true);
  return copy;
};
const glowPart=(owner,name)=>toolPart({key:"glow",name,attr:"data-glowon",on:!!owner.glow?.on,body:glowFields(owner.glow||glowOf())});
const sides={left:"По левому краю",center:"По центру",right:"По правому краю"};
const chosenTexts=()=>state.sels.map(id=>card().items.find(one=>one.id===id)).filter(one=>one?.kind==="text"||one?.kind==="pair");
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
const fadeName=(side,entry)=>`${fadeSides[side]} ${entry.fade[side]}%`;
const fadePart=entry=>`<label class="check" title="Размытие полное у краёв и сходит на нет к центру"><input data-fadeon type="checkbox" ${fades(entry)?"checked":""}> Затухание к центру</label>`+(fades(entry)?`<div class="fx">${Object.keys(fadeSides).map(side=>`<label data-caption="fade-${side}">${fadeName(side,entry)}</label><input data-fade="${side}" type="range" min="0" max="100" value="${entry.fade[side]}">`).join("")}
      <div class="note">Как далеко от края тянется размытие: 0% — с этой стороны его нет, 50% — до середины, 100% — до другого края.</div></div>`:"");
// The sliders do not go down to zero: nothing at all is what the boxes are for.
const roundPart=(entry,most=120)=>{
  const {radius}=asOn(entry,hasRound,switchRound);
  return toolPart({key:"round",name:"Скругление",hint:"Скруглённые углы",attr:"data-round",on:hasRound(entry),body:`
      <label data-caption="radius">Радиус ${radius}</label><input data-item="radius" type="range" min="1" max="${most}" value="${radius}">`});
};
const fillPart=entry=>{
  const alpha=Math.round((asOn(entry,hasFill,switchFill).alpha??1)*100);
  return toolPart({key:"fill",name:"Цвет",hint:"Заливка прямоугольника",attr:"data-fill",on:hasFill(entry),body:`
      <button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      <label data-caption="alpha">Прозрачность ${alpha}%</label><input data-item="alpha" type="range" min="1" max="100" value="${alpha}">`});
};
const blurPart=entry=>{
  const {blur}=asOn(entry,hasBlur,switchBlur);
  return toolPart({key:"blur",name:"Размытие",hint:"Размывает всё, что лежит ниже этого слоя",attr:"data-bluron",on:hasBlur(entry),body:`
      <label data-caption="blur">Сила размытия ${blur}</label><input data-item="blur" type="range" min="1" max="${blurMost}" value="${blur}">
      ${hasFill(entry)?'<div class="note">Видно, пока прозрачность цвета меньше 100%.</div>':""}
      ${fadePart(entry)}`});
};
const alphaName=entry=>`Прозрачность ${Math.round((entry.alpha??1)*100)}%`;
const alphaField=entry=>`<label data-caption="alpha">${alphaName(entry)}</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">`;
const edgy=entry=>!entry.light;
function strokeFields(look,shared){
  const prefix=shared?"data-stroke":"data-item";
  return `<label data-caption="stroke">Толщина контура ${look.stroke}</label><input ${prefix}="stroke" type="range" min="${shared?0:1}" max="24" value="${look.stroke}">
    <label>Цвет контура</label><button class="palette" data-pick="${shared?"sharedStroke":"strokeColor"}" title="Палитра" style="background:${look.strokeColor}"></button>
    <label data-caption="strokeAlpha">Прозрачность контура ${Math.round(look.strokeAlpha*100)}%</label><input ${prefix}="strokeAlpha" type="range" min="0" max="100" value="${Math.round(look.strokeAlpha*100)}">
    <label class="check" title="Линия ложится внутрь слоя и не увеличивает его"><input ${prefix}="edgeIn" type="checkbox" ${look.edgeIn?"checked":""}> Контур внутрь</label>`;
}
function edgePart(entry){
  return toolPart({key:"edge",name:"Контур",hint:"Линия вокруг слоя",attr:"data-edge",on:hasEdge(entry),body:edgeFields(asOn(entry,hasEdge,switchEdge))});
}
function edgeFields(entry){
  return `
      <label class="check" title="Один на все слои, настраивается, когда ничего не выбрано"><input data-item="shareStroke" type="checkbox" ${entry.shareStroke?"checked":""}> Общий контур</label>
      ${entry.shareStroke?"":strokeFields(strokeLook(entry),false)}`;
}
export function props(){
  fillProps();
  // First what is chosen: its type, its name and the button that folds the rows.
  const one=state.sels.length===1?item():null,fold=foldAllPart();
  const title=one?`<span class="kind" title="${typeOf(one)[1]}">${ico(typeOf(one)[0])}</span><input data-layername type="text" maxlength="80" value="${safe(nameOf(one))}" title="Название слоя" aria-label="Название слоя">`:`<span class="many">Выбрано: ${state.sels.length}</span>`;
  const top=state.sels.length?`<div class="proptop">${title}${fold}</div>`:"";
  // The name and the fold stay put. Only the tools under them scroll.
  const box=document.getElementById("props"),body=box.innerHTML;
  box.innerHTML=`<div class="propshead">${top}${!top&&fold?`<div class="foldrow">${fold}</div>`:""}</div><div class="propsbody">${body}</div>`;
  markFoldAll();
}
function fillProps(){
  // A field that goes away with a typed number still reports a change. It must not bring the old size back.
  typed=null;
  const box=document.getElementById("props"),current=card(),entry=item();
  if(state.sels.length>1){
    const edged=state.sels.map(id=>card().items.find(one=>one.id===id)).filter(one=>one&&edgy(one));
    const lined=edged.filter(hasEdge),ownLine=lined.filter(one=>!one.shareStroke);
    box.innerHTML=`<div class="note">Перетащите любой выбранный элемент, чтобы сдвинуть все вместе.</div>
      ${chosenTexts().length?alignPart(chosenTexts()):""}
      ${edged.length?`<label class="check"><input data-many="edge" type="checkbox" ${lined.length===edged.length?"checked":""}> Контур</label>`:""}
      ${lined.length?`<div class="fx"><label class="check"><input data-many="shareStroke" type="checkbox" ${lined.every(one=>one.shareStroke)?"checked":""}> Общий контур</label>${ownLine.length?`<label class="check"><input data-many="edgeIn" type="checkbox" ${ownLine.every(one=>one.edgeIn)?"checked":""}> Контур внутрь</label>`:""}</div>`:""}`;
    const some=(key,list,has)=>{const field=box.querySelector(`[data-many="${key}"]`);if(field)field.indeterminate=list.some(has)&&!list.every(has)};
    some("edge",edged,hasEdge);some("shareStroke",lined,one=>one.shareStroke);some("edgeIn",ownLine,one=>one.edgeIn);
    return;
  }
  if(!entry){
    box.innerHTML=`${current.cover?coverPart():""}${groupPart("ground","Фон",`<div class="swatches">${backgrounds.map(color=>`<button data-bg="${color}" title="${color}" class="${color===current.background?"on":""}" style="background:${color}"></button>`).join("")}<button class="palette" data-pick="background" title="Палитра" style="background:${current.background}"></button></div>`)}
      ${glowPart(current,"Свечение фона")}
      ${groupPart("shared","Общий контур",`<div class="note">Его берут слои с галочкой «Общий контур».</div>
      ${strokeFields(state.stroke,true)}`)}
      <div class="note">Выберите картинку, текст или прямоугольник на холсте.</div>`;
    return;
  }
  if(entry.kind==="text"){
    box.innerHTML=`${groupPart("text","Текст и шрифт",`<textarea data-item="text" rows="3" aria-label="Текст">${safe(entry.text)}</textarea>
      <label>Шрифт</label><select data-item="font">${fonts.map(font=>`<option ${font===entry.font?"selected":""}>${font}</option>`).join("")}</select>
      <div class="row"><div><label>Размер</label><input data-item="size" type="number" min="10" max="160" value="${entry.size}"></div>
      <div><label>Насыщенность</label><input data-item="weight" type="number" min="400" max="900" step="100" value="${entry.weight}"></div></div>
      ${alignPart([entry])}
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      ${alphaField(entry)}`)}
      ${place(entry)}
      ${edgePart(entry)}
      ${effectPart(entry)}`;
    return;
  }
  if(entry.kind==="pair"){
    box.innerHTML=`${groupPart("pair","Заголовок и строка",`<label>Заголовок</label><textarea data-item="text" rows="2" aria-label="Заголовок">${safe(entry.text)}</textarea>
      <label>Строка</label><textarea data-item="line" rows="2" aria-label="Строка">${safe(entry.line||"")}</textarea>
      <label>Шрифт</label><select data-item="font">${fonts.map(font=>`<option ${font===entry.font?"selected":""}>${font}</option>`).join("")}</select>
      <div class="row"><div><label>Размер</label><input data-item="size" type="number" min="10" max="160" value="${entry.size}"></div>
      <div><label>Строка</label><input data-item="lineSize" type="number" min="10" max="160" value="${entry.lineSize??24}"></div></div>
      <div class="row"><div><label>Насыщенность</label><input data-item="weight" type="number" min="400" max="900" step="100" value="${entry.weight}"></div>
      <div><label>Строка</label><input data-item="lineWeight" type="number" min="400" max="900" step="100" value="${entry.lineWeight??600}"></div></div>
      <label data-caption="gap">Между ${entry.gap??8}</label><input data-item="gap" type="range" min="0" max="48" value="${entry.gap??8}">
      ${alignPart([entry])}
      <div class="row"><div><label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button></div>
      <div><label>Строка</label><button class="palette" data-pick="lineColor" title="Палитра" style="background:${entry.lineColor||"#d5ecf7"}"></button></div></div>
      ${alphaField(entry)}`)}
      ${place(entry)}
      ${edgePart(entry)}
      ${effectPart(entry)}`;
    return;
  }
  if(entry.light){
    box.innerHTML=`
      ${place(entry)}
      ${roundPart(entry)}
      ${glowPart(entry,"Световое пятно")}
      <div class="note">Центр ведут мышью за кружок, можно и за край рамки.</div>`;
    return;
  }
  if(entry.kind==="dots"){
    box.innerHTML=`
      ${place(entry)}
      ${groupPart("dots","Вид точек",`<label data-caption="size">Размер точек ${entry.size}</label><input data-item="size" type="range" min="${dotLimits.size[0]}" max="${dotLimits.size[1]}" value="${entry.size}">
      <label data-caption="gap">Расстояние между точками ${entry.gap}</label><input data-item="gap" type="range" min="${dotLimits.gap[0]}" max="${dotLimits.gap[1]}" value="${entry.gap}">
      <label>Цвет</label><button class="palette" data-pick="color" title="Палитра" style="background:${entry.color}"></button>
      <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">`)}
      ${edgePart(entry)}
      ${effectPart(entry)}`;
    return;
  }
  if(entry.kind==="rect"){
    box.innerHTML=`
      ${place(entry)}
      ${roundPart(entry)}
      ${fillPart(entry)}
      ${blurPart(entry)}
      ${glowPart(entry,"Световое пятно внутри")}
      ${edgePart(entry)}
      ${effectPart(entry)}`;
    return;
  }
  if(entry.kind==="logo"){
    box.innerHTML=`
      ${place(entry)}
      ${groupPart("logo","Вид логотипа",`<label class="check"><input data-item="plate" type="checkbox" ${entry.plate!==false?"checked":""}> С фоном</label>
      ${logoFields(entry)}
      <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">`)}
      ${roundPart(entry)}
      ${edgePart(entry)}
      ${effectPart(entry)}`;
    return;
  }
  const live=entry.ui?`<div class="note">${uiStale(entry)?"Интерфейс изменился после съёмки.":"Снято с панели из нынешнего кода."} Двойной клик по слою открывает панель.</div>
    <div class="row" style="margin-top:8px"><button data-act="uiOpen">Открыть</button><button data-act="uiRetake">Переснять</button></div>`:"";
  box.innerHTML=`${live}<div class="note" ${live?"hidden":""}>${entry.src.startsWith("data:")?"Вставлена из буфера":(isPasted(entry)?"Вставлена из буфера: ":"")+safe(entry.src)}</div>${lost.has(entry.src)?`<div class="note lostnote">Файла нет на диске. Верните его на место или вставьте картинку заново.</div>`:""}${entry.src.startsWith("data:")?`<button data-tolibrary>Сохранить в библиотеку</button>`:""}
    ${place(entry)}
    ${groupPart("picture","Вид картинки",`<label class="check" title="Аспект ратио"><input data-ratio="1" type="checkbox" ${state.keepRatio?"checked":""} aria-label="Аспект ратио">${ico("ratio")}</label>
    <label class="check"><input data-item="actual" type="checkbox" ${entry.actual?"checked":""}> Actual pix</label>
    <div class="note">${entry.actual?"Картинка в настоящих пикселях. Меньшая рамка обрезает края.":"Рамка растягивает картинку. Actual pix показывает её в настоящих пикселях и режет края."}</div>
    ${state.sizeEdit&&state.sizeEdit.id===entry.id?`<button data-act="cancelSize" class="icon" title="Отменить размер" aria-label="Отменить размер" style="margin-top:8px">${ico("undo-2")}</button>`:""}
    <label data-caption="alpha">Прозрачность ${Math.round((entry.alpha??1)*100)}%</label><input data-item="alpha" type="range" min="0" max="100" value="${Math.round((entry.alpha??1)*100)}">`)}
    ${tintPart(entry)}
    ${roundPart(entry,80)}
    ${edgePart(entry)}
      ${effectPart(entry)}`;
}
// The slider for the eye, the number for an exact angle. Both hold the same.
const turnFields=entry=>`<label title="По часовой стрелке, вокруг середины текста">Поворот, °</label>
    <div class="row turnrow"><input data-item="turn" type="range" min="-180" max="180" value="${turnOf(entry)}" aria-label="Поворот"><input data-item="turn" type="number" step="1" value="${turnOf(entry)}" aria-label="Поворот в градусах"></div>`;
function place(entry){
  return groupPart("place","Положение и размер",`<div class="row"><div><label>X</label><input data-item="x" type="number" value="${Math.round(entry.x)}"></div><div><label>Y</label><input data-item="y" type="number" value="${Math.round(entry.y)}"></div></div>
    <div class="row"><div><label>Ширина</label><input data-item="w" type="number" value="${Math.round(entry.w)}"></div><div><label>Высота</label><input data-item="h" type="number" value="${Math.round(entry.h)}"></div></div>${canTurn(entry)?turnFields(entry):""}`);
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
document.getElementById("props").addEventListener("keydown",event=>{
  if(event.key==="Enter"&&"layername" in event.target.dataset)event.target.blur();
});
document.getElementById("props").onchange=event=>{
  if("layername" in event.target.dataset&&item()){event.target.value=nameOf(item());return}
  const field=event.target,key=field.dataset.item;
  if(key==="turn"&&item()){field.value=turnOf(item());return}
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
      entry.edgeIn=!!look.edgeIn;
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
  if(field.dataset.many==="edgeIn"||field.dataset.item==="edgeIn"){
    for(const one of chosen().filter(one=>hasEdge(one)&&!one.shareStroke))one.edgeIn=field.checked;
    draw();
    return;
  }
  if(field.dataset.ratio==="1"){
    state.keepRatio=field.checked;
    return;
  }
  if(field.dataset.stroke){
    const key=field.dataset.stroke;
    if(key==="edgeIn"){state.stroke.edgeIn=field.checked;draw(true);return}
    state.stroke[key]=key==="strokeAlpha"?Number(field.value)/100:Number(field.value);
    const label=document.querySelector(`#props [data-caption="${key}"]`);
    if(label)label.textContent=key==="strokeAlpha"?"Прозрачность контура "+Math.round(state.stroke.strokeAlpha*100)+"%":"Толщина контура "+state.stroke.stroke;
    draw(true);
    return;
  }
  const entry=item();
  if(entry&&"layername" in field.dataset){
    // An empty name or the one it has anyway: the layer goes on naming itself.
    const name=field.value.trim();
    if(name&&name!==ownName(entry))entry.name=name;else delete entry.name;
    draw(true);
    return;
  }
  const flip="fill" in field.dataset?switchFill:"bluron" in field.dataset?switchBlur:"round" in field.dataset?switchRound:null;
  if(entry&&flip){
    flip(entry,field.checked);
    draw();
    return;
  }
  if(entry&&"fadeon" in field.dataset){
    entry.fade={...(entry.fade||fadeOf()),on:field.checked};
    draw();
    return;
  }
  if(entry&&field.dataset.fade){
    const side=field.dataset.fade;
    entry.fade[side]=Number(field.value);
    document.querySelector(`#props [data-caption="fade-${side}"]`).textContent=fadeName(side,entry);
    draw(true);
    return;
  }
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
  if(key==="turn"){
    entry.turn=wrapTurn(field.value);
    for(const one of document.querySelectorAll('#props [data-item="turn"]'))if(one!==field)one.value=entry.turn;
    draw(true);
    return;
  }
  entry[key]=field.type==="range"&&(key==="strokeAlpha"||key==="alpha")?Number(field.value)/100:field.type==="number"||field.type==="range"?Number(field.value):field.value;
  if((entry.kind==="text"||entry.kind==="pair")&&(key==="size"||key==="text"||key==="line"||key==="lineSize"||key==="gap"))entry.h=Math.max(entry.h,textHeight(entry));
  if(key==="text")document.querySelector("#props [data-layername]").value=nameOf(entry);
  if(key==="gap"){const label=document.querySelector('#props [data-caption="gap"]');if(label)label.textContent="Между "+entry.gap}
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
  if(entry.kind==="text"||entry.kind==="pair")set("alpha",alphaName(entry));
  if(entry.kind==="dots"){
    set("size","Размер точек "+entry.size);
    set("gap","Расстояние между точками "+entry.gap);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
    return;
  }
  if(entry.kind==="rect"){
    set("blur","Сила размытия "+entry.blur);
    set("radius","Радиус "+entry.radius);
    set("alpha","Прозрачность "+Math.round((entry.alpha??1)*100)+"%");
  }else if(pictured(entry)){
    set("radius","Радиус "+entry.radius);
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
  if(event.target.closest("[data-tolibrary]")){saveInside(item().src);return}
  const side=event.target.closest("[data-align]")?.dataset.align;
  if(side){alignTexts(side);return}
  const act=event.target.closest("[data-act]")?.dataset.act;
  if(!act)return;
  if(act==="uiOpen"){openLayer(item());return}
  if(act==="uiRetake"){retake([item()]);return}
  if(act==="cover"){buildCover(event.target.closest("[data-act]"));return}
  if(act==="cancelSize"){cancelSize();return}
  draw();
};

// The logo on the right: the colours and the version of the chosen layer. Every logo has its own.
import {state,card,item,logoOf} from "./state.js";
import {defaultLogo} from "./logo.js";
import {glowOf} from "./glow.js";
import {glowFields} from "./glowpanel.js";
import {openColor} from "./picker.js";

export function logoFields(entry){
  // plate: with its own background, so that is set here too.
  const logo=entry.logo,plate=entry.plate!==false;
  const color=(key,name)=>`<label>${name}</label><button class="palette" data-logocolor="${key}" title="Палитра" style="background:${logo[key]}"></button>`;
  return `${!plate&&card().cover?'<div class="note">Фон и свечение обложки — клик по пустому месту.</div>':""}
    ${color("ink","Пирс и название")}
    <label class="check"><input data-logo="version" type="checkbox" ${logo.version?"checked":""}> Версия ${state.version}</label>
    ${logo.version?`<label class="check"><input data-logo="number" type="checkbox" ${logo.number?"":"checked"}> Цвет версии как у свечения</label>
    ${logo.number?color("number","Цвет версии"):""}`:""}
    ${plate?`${color("sea","Фон логотипа")}
    <label class="check"><input data-logo="glow" type="checkbox" ${logo.glow.on?"checked":""}> Свечение фона логотипа</label>
    ${logo.glow.on?glowFields(logo.glow,false):""}`:""}
    <button data-logoreset style="margin-top:8px">Вернуть цвета логотипа</button>`;
}
export function bindLogo(box,changed){
  const own=()=>item()?.kind==="logo"?item().logo:null;
  box.addEventListener("input",event=>{
    const key=event.target.dataset.logo,logo=own();
    if(!key||!logo)return;
    if(key==="glow")logo.glow={...glowOf(),...logo.glow,on:event.target.checked};
    else if(key==="number")logo.number=event.target.checked?null:logoOf(item()).glow.color;
    else logo[key]=event.target.checked;
    changed(true);
  });
  box.addEventListener("click",event=>{
    const pick=event.target.closest("[data-logocolor]"),logo=own();
    if(!logo)return;
    if(pick)openColor(pick,logo[pick.dataset.logocolor],color=>{logo[pick.dataset.logocolor]=color;changed()});
    if(event.target.closest("[data-logoreset]")){item().logo=defaultLogo();changed(true)}
  });
}

// The fields of a glow, the same for an element, the background and the logo.
import {openColor} from "./picker.js";

const captions={power:"Сила",size:"Размер",soft:"Мягкость"};
const slider=(glow,key,low,high)=>`<label data-glowcaption="${key}">${captions[key]} ${glow[key]}%</label><input data-glow="${key}" type="range" min="${low}" max="${high}" value="${glow[key]}">`;
const spots=[0,50,100];
export function glowFields(glow,shape=true){
  return `<label>Цвет свечения</label><button class="palette" data-glowcolor title="Палитра" style="background:${glow.color}"></button>
    ${slider(glow,"power",0,100)}${slider(glow,"size",5,150)}${slider(glow,"soft",1,100)}
    ${shape?`<label class="check"><input data-glow="round" type="checkbox" ${glow.round?"checked":""}> Круглое</label>`:""}
    <label>Центр</label><div class="spots">${spots.map(y=>spots.map(x=>`<button data-spotat="${x},${y}" title="${x}%, ${y}%" class="${glow.x===x&&glow.y===y?"on":""}"></button>`).join("")).join("")}</div>`;
}
export function bindGlow(box,find,changed){
  const markSpot=glow=>box.querySelectorAll("[data-spotat]").forEach(one=>one.classList.toggle("on",one.dataset.spotat===glow.x+","+glow.y));
  box.addEventListener("input",event=>{
    const key=event.target.dataset.glow,glow=find();
    if(!key||!glow)return;
    glow[key]=key==="round"?event.target.checked:Number(event.target.value);
    const label=box.querySelector(`[data-glowcaption="${key}"]`);
    if(label)label.textContent=captions[key]+" "+glow[key]+"%";
    changed();
  });
  box.addEventListener("click",event=>{
    const glow=find();
    if(!glow)return;
    const spot=event.target.closest("[data-spotat]");
    if(spot){[glow.x,glow.y]=spot.dataset.spotat.split(",").map(Number);markSpot(glow);changed();return}
    const pick=event.target.closest("[data-glowcolor]");
    if(pick)openColor(pick,glow.color,color=>{glow.color=color;changed()});
  });
}

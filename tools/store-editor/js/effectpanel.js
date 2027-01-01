// The effects of a layer on the right: a box to switch each one on and its sliders.
import {openColor} from "./picker.js";
import {fxLimits,fxOf} from "./effects.js";
import {toolPart} from "./tools.js";

const parts={
  tint:{name:"Наложить цвет",hint:"Цвет поверх картинки, прозрачные места остаются прозрачными",keys:{alpha:"Прозрачность цвета"}},
  shadow:{name:"Тень",hint:"Тень под слоем",keys:{alpha:"Прозрачность тени",blur:"Мягкость тени",x:"Сдвиг вправо",y:"Сдвиг вниз"}},
  outer:{name:"Outer Glow",hint:"Свечение наружу от краёв",keys:{alpha:"Сила",size:"Размер",dense:"Плотность"}},
  inner:{name:"Inner Glow",hint:"Свечение от краёв внутрь",keys:{alpha:"Сила",size:"Размер",dense:"Плотность"}}
};
const shown=(fx,key)=>key==="alpha"?Math.round(fx.alpha*100):fx[key];
const caption=(part,key,fx)=>parts[part].keys[key]+" "+shown(fx,key)+(key==="alpha"||key==="dense"?"%":"");
export const effectPart=entry=>["shadow","outer","inner"].map(part=>onePart(entry,part)).join("");
export const tintPart=entry=>onePart(entry,"tint");
function onePart(entry,part){
  const {name,hint,keys}=parts[part];
  const on=!!entry[part]?.on,fx=entry[part]||fxOf[part]();
  return toolPart({key:part,name,hint,attr:`data-fxon="${part}"`,on,body:`<label>Цвет</label><button class="palette" data-fxcolor="${part}" title="Палитра" style="background:${fx.color}"></button>`
    +Object.keys(keys).map(key=>`<label data-fxcaption="${part}:${key}">${caption(part,key,fx)}</label><input data-fx="${part}:${key}" type="range" min="${fxLimits[key][0]}" max="${fxLimits[key][1]}" value="${shown(fx,key)}">`).join("")});
}
export function bindEffects(box,find,changed){
  box.addEventListener("input",event=>{
    const entry=find(),field=event.target,on=field.dataset.fxon;
    if(!entry)return;
    if(on){entry[on]={...(entry[on]||fxOf[on]()),on:field.checked};changed(true);return}
    if(!field.dataset.fx)return;
    const [part,key]=field.dataset.fx.split(":");
    entry[part][key]=key==="alpha"?Number(field.value)/100:Number(field.value);
    box.querySelector(`[data-fxcaption="${part}:${key}"]`).textContent=caption(part,key,entry[part]);
    changed();
  });
  box.addEventListener("click",event=>{
    const pick=event.target.closest("[data-fxcolor]"),fx=pick&&find()?.[pick.dataset.fxcolor];
    if(fx)openColor(pick,fx.color,color=>{fx.color=color;changed()});
  });
}

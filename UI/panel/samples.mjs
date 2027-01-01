// The first column: contours, entrances, presets.
import {div,text} from "./parts.mjs";
import {h} from "./words.mjs";
import {FoldScroll} from "./scroll.mjs";
export function samplesPart(p){
 const {compact,sampleShut,t,setSampleShut,foldHead,openSample,contours,line,chosen,doors,doorsMany,saved,savedLabel,boards,boardLabel,s,woodLabel,styleCards,
  railView}=p;
 const openSamples=[];
 // The entrances are a part of the contours: with these folded they are out of sight, heading and all.
 const inside=doors&&!(contours&&sampleShut.includes((compact?"compact:":"")+"Понтоны и контуры"));
 const sampleFold=(title,aside,...body)=>{
   const view=compact?"compact:":"",shown=name=>!sampleShut.includes(view+name);
   // Both start open, and the templates give way as soon as the contour has the entrances section.
   const open=shown(title)&&!(title==="Пресеты"&&inside&&shown("Входы"));
   // Closing the entrances, or the contours with them, leaves the templates closed.
   const close=()=>setSampleShut(shut=>[...new Set([...shut,view+title,...(title==="Входы"||title==="Понтоны и контуры"&&doors&&shown("Входы")?[view+"Пресеты"]:[])])]);
   if(open)openSamples.push(title);
   return [foldHead(title,open,open?close:()=>openSample(title),"",aside),open?div("pb-foldbody",...body):null];
 };
 const samples=[
   ...(contours?sampleFold("Понтоны и контуры",null,contours,line,chosen?.note&&!t.adding&&div("pb-note pb-warning",chosen.note)):[]),
   ...(inside?sampleFold("Входы",doorsMany,...doors):[]),
   ...sampleFold("Пресеты",h("div",{className:"pb-samplename"},text(t.styleSlot>=0&&saved[t.styleSlot]?savedLabel(saved[t.styleSlot]):(boards>1?boardLabel(s):woodLabel(s.color)),"#5ad5fc")),
   div("pb-stylerow",div("pb-styles",div("pb-styleitems",...styleCards)))),
   // The detailed view has the preview over its totals. The compact one has no totals and keeps it here.
   ...(compact&&railView?sampleFold("Preview",null,railView):[])];
 const wood=div("pb-column pb-samples",h(FoldScroll,{key:compact?"compact":"detailed",open:openSamples.join("|")},...samples));
 return {wood};
}

// The first column: contours, entrances, presets.
import {div,text} from "./parts.mjs";
import {h} from "./words.mjs";
import {TabScroll} from "./scroll.mjs";
export function samplesPart(p){
 const {compact,sampleTab,t,tabbed,openSample,contours,line,chosen,doors,doorsMany,saved,savedLabel,boards,boardLabel,s,woodLabel,styleCards,
  railView}=p;
 const tab=(title,glyph,aside,...body)=>({id:title,title,glyph,aside,body});
 const view=compact?"compact":"detailed";
 const {open,strip}=tabbed([
   contours&&tab("Понтоны и контуры","pier",null,contours,line,chosen?.note&&!t.adding&&div("pb-note pb-warning",chosen.note)),
   doors&&tab("Входы","openEntry",doorsMany,...doors),
   tab("Пресеты","presets",h("div",{className:"pb-samplename"},text(t.styleSlot>=0&&saved[t.styleSlot]?savedLabel(saved[t.styleSlot]):(boards>1?boardLabel(s):woodLabel(s.color)),"#5ad5fc")),
     div("pb-stylerow",div("pb-styles",div("pb-styleitems",...styleCards)))),
   // The detailed view has the preview over its totals. The compact one has no totals and keeps it here.
   compact&&railView&&tab("Preview","railMid",null,railView)],sampleTab[view],openSample);
 const wood=div("pb-column pb-samples",strip,h(TabScroll,{key:view+open.id},...open.body.flat()));
 return {wood};
}

// Helpers that depend on the view of the panel: compact or detailed.
import {div,send,caption,icon,setting,line} from "./parts.mjs";
import {h,say,dec} from "./words.mjs";
import {railLook} from "./railmap.mjs";
import {tileSteps,PierSlider} from "./slider.mjs";
export function kitPart(p){
 const {s,setHint,compact,t,deckFold,setDeckFold}=p;
 const mute=(off,...items)=>div(off?"pb-muted":"pb-enabled",...items);
 const flag=(key,title,before)=>h("button",{className:"pb-setting pb-switchrow",onClick:()=>{before?.();send(key)}},
     caption(key==="park"?"tree":key==="twoBoards"?"wood":key,title),div("pb-switch"+(s[key]?" pb-on":""),div("pb-ball")));
 const shownOf=(value,scale,unit)=>+(Number(value||0)*scale).toFixed(2)+(unit?" "+unit:"");
 const nextOf=(steps,value)=>{
   const list=steps.slice().sort((a,b)=>a-b);
   for(const step of list)if(step>Number(value)+1e-4)return step;
   return list[0];
 };
 const compactSteps={
   rim:[0,.25,.5,.8,1,1.25,1.5],
   width:[.2,.4,.6,.85,1,1.2,1.5],
   gap:[.01,.02,.03,.04,.06,.08,.1],
   boardLength:[3,4,5,6,8,12],boardEnds:[0,.005,.01,.02,.03,.05],
   boardChance:[0,15,30,50,75,100],
   thickness:[.04,.08,.12,.18,.24,.32,.4],
   tone:[-70,-50,-30,-10,0,20,50],
   shade:[0,50,100,150,200],
   spacing:[2,3,4,5,6,8,10,12],
   diameter:[.15,.22,.34,.46,.6,.8],
   braceHeight:[.5,1,1.5,2.4,3,4,4.5],
   railHeight:[.5,.8,1.05,1.3,1.6],
   railMid:[.25,.35,.45,.50,.60,.75,.90,1.05],
   moorStep:[2,3,4,5,6,8,10],
   moorHeight:[.3,.45,.6,.8,1,1.2],
   pileHeight:[.5,1,1.5,2,2.5,3,4],
   railStep:railLook(s).baluster?[.20,.25,.30,.35,.40,.45,.50]:[.8,1.2,1.6,2,2.4,3],
   railPostStep:[.8,1.2,1.6,2,2.2,2.4,3],
   entryWidth:[1,2,3,4,6,8,12],
   seatSpacing:[2.5,4,5,7,10,15],
   skipChance:[5,15,25,50,75,99],
   walkWidth:[1,2,3,5,7,10],
   pathWidth:[1,2,2.4,3,4,6,8,10,12,14],
   tileSize:tileSteps
 };
 const cycle=(key,title,glyph,value,steps,scale=1,unit="м",shown)=>{
   const list=steps.slice().sort((a,b)=>a-b);
   const label=shown??shownOf(value,scale,unit);
   const face=shown??shownOf(value,scale,unit==="см"||glyph==="tone"||glyph==="boardChance"?"":unit);
   let level=list[0];
   for(const step of list)if(step<=Number(value)+1e-4)level=step;
   return h("button",{className:"pb5-button pb-liftstep pb-compactstep",title:say(title)+" "+say(label)+" · нажмите для смены",
     onClick:()=>send(key+":"+nextOf(steps,value)),
     onMouseEnter:()=>setHint(title+" · нажмите для смены"),onMouseLeave:()=>setHint("")},
     glyph&&icon(glyph,16),h("div",{className:"pb-bars"},...stepBars(level,list)),div("pb-increment",face));
 };
 const number=(key,title,min,max,step,scale=1,unit="м")=>compact
   ? cycle(key,title,key,s[key],compactSteps[key]||[min,max],scale,unit)
   : setting(caption(key,title),h(PierSlider,{key,field:key,value:s[key],min,max,step,scale,unit}));
 const money=n=>String(n||0).replace(/\B(?=(\d{3})+(?!\d))/g," ")+" ₡";
 const detail=(key,value)=>div("pb-detail",h("span",null,key),h("strong",null,value));
 const meters=cm=>dec(cm/100)+" м";
 const liftStep=t.liftStep||50;
 const liftTitle="Шаг подъёма "+meters(liftStep)+" · нажмите для смены";
 const stepBars=(step,levels)=>{
  const top=4+Math.max(0,levels.length-1)*3;
  const scale=top>22?22/top:1;
  return levels.map((v,i)=>h("div",{key:v,style:{width:"3rem",height:((4+i*3)*scale)+"rem",marginRight:"1rem",backgroundColor:v<=step?"#4dc9fa":"#516371"}}));
 };
 const liftStepKey=()=>h("button",{className:"pb5-button pb-liftstep",title:liftTitle,onClick:()=>send("liftStep"),
   onMouseEnter:()=>setHint("Шаг подъёма · нажмите для смены"),onMouseLeave:()=>setHint("")},
   ...stepBars(liftStep,[5,10,25,50,100,200]),div("pb-increment",meters(liftStep)));
 const foldTips={"Входы":"Входы выбранного контура. Клик — настройки входа, «+» — новый вход"};
 const foldHead=(title,open,toggle,headClass,aside)=>h("div",{className:"pb-foldhead"+(headClass?" "+headClass:""),onClick:toggle},
   h("button",{className:"pb-fold"+(open?" pb-foldopen":""),title:title,
     onMouseEnter:()=>setHint(foldTips[title]||title),onMouseLeave:()=>setHint(""),
     onClick:e=>{e?.stopPropagation?.();toggle()}},
     h("span",{className:"pb-foldmark"}),title),
   aside);
 const fold=(index,title,aside,headClass,...body)=>{
   const heading=div("pb-heading"+(headClass?" "+headClass:""),title);
   if(compact)return [title&&(aside?line(heading,aside):heading),...body];
   const open=deckFold===index;
   const toggle=()=>setDeckFold(open?-1:index);
   return [foldHead(title,open,toggle,headClass,aside?h("div",{className:"pb-foldaside",onClick:e=>e?.stopPropagation?.()},aside):null),
     open?div("pb-foldbody",...body):null];
 };
 return {mute,flag,shownOf,compactSteps,cycle,number,money,detail,meters,liftStep,stepBars,liftStepKey,foldHead,fold};
}

// The slider and the steps it moves by.
import {R} from "./game.mjs";
import {send,row} from "./parts.mjs";
import {h} from "./words.mjs";
export function sliderValue(x,left,width,min,max,step){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return Math.min(max,Math.max(min,Number((min+Math.round(fraction*(max-min)/step)*step).toFixed(4))));
}
export const tileSteps=[0,1,2,4,5,10,15,20,25,50,100,125,150,175,200,250,300];
export function nearestStep(steps,value){
 let best=steps[0];
 for(const step of steps)if(Math.abs(step-value)<Math.abs(best-value)-1e-6)best=step;
 return best;
}
export function sliderStep(x,left,width,steps){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return steps[Math.round(fraction*(steps.length-1))];
}
// low: what is written when the slider is at its beginning.
export function PierSlider({field,rest,low,value,min,max,step,scale,unit,locked,mark,steps}){
 const [live,setLive]=R.useState(null);
 const cleanup=R.useRef(null);
 R.useEffect(()=>()=>{if(cleanup.current)cleanup.current()},[]);
 const shown=live===null?value:live;
 const ladder=steps&&steps.length>1?steps:null;
 const slot=ladder?ladder.indexOf(shown):-1;
 const pos=(ladder&&slot>=0?100*slot/(ladder.length-1):max<=min?100:100*Math.max(0,Math.min(1,(shown-min)/(max-min))))+"%";
 const markPos=mark==null?null:(max<=min?100:100*Math.max(0,Math.min(1,(mark-min)/(max-min))))+"%";
 function start(e){
   if(locked||e.button!==0)return;
   e.preventDefault();e.stopPropagation();
   if(cleanup.current)cleanup.current();
   const rect=e.currentTarget.getBoundingClientRect();
   if(!rect.width)return;
   let last=null;
   function move(ev){
     const next=ladder?sliderStep(ev.clientX,rect.left,rect.width,ladder):sliderValue(ev.clientX,rect.left,rect.width,min,max,step);
     if(next===last)return;
     last=next;setLive(next);send(field+":"+next);
   }
   function clear(){
     window.removeEventListener("mousemove",move);
     window.removeEventListener("mouseup",end);
     window.removeEventListener("blur",end);
     cleanup.current=null;
   }
   function end(ev){
     if(ev.type==="mouseup")move(ev);
     clear();setLive(null);
   }
   cleanup.current=clear;
   window.addEventListener("mousemove",move);
   window.addEventListener("mouseup",end);
   window.addEventListener("blur",end);
   move(e);
 }
 return h("div",{className:"pb5-sliderow",style:row},
   h("div",{className:"pb5-slider",onMouseDown:start,onDoubleClick:()=>{if(!locked)send(field+":"+(rest!==undefined?rest:field==="tone"?-20:field==="shade"||field==="shade2"||field==="shade3"?100:field==="tileSize"?50:field==="pathWidth"?2.4:0))}},
     h("div",{className:"pb5-track"},
       h("div",{className:"pb5-fill",style:{width:pos}}),
       markPos&&h("div",{className:"pb5-mark",style:{left:markPos}}),
       h("div",{className:"pb5-knob",style:{left:pos}}))),
   h("div",{className:"pb5-readout"},low&&shown<=min?low:+(shown*scale).toFixed(2)+(unit==="°"?"":" ")+unit))
}
// A range with two knobs on one track, sent as one command: field:from:to. The knob nearest to the mouse is taken, and it stops at the other one.
// The scale is stretched at its beginning, where the values that are used most lie.
export const rangePlace=(value,max)=>Math.sqrt(Math.max(0,Math.min(1,value/max)));
export const rangeValue=(x,left,width,max,step)=>{
 const part=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return Number((Math.round(part*part*max/step)*step).toFixed(4));
};
export function RangeSlider({field,from,to,rest,max,step,shown}){
 const [live,setLive]=R.useState(null);
 const cleanup=R.useRef(null);
 R.useEffect(()=>()=>{if(cleanup.current)cleanup.current()},[]);
 const now=live||[from,to];
 const place=value=>100*rangePlace(value,max)+"%";
 function start(e){
   if(e.button!==0)return;
   e.preventDefault();e.stopPropagation();
   if(cleanup.current)cleanup.current();
   const rect=e.currentTarget.getBoundingClientRect();
   if(!rect.width)return;
   let pair=[from,to],knob=-1,last="";
   const part=(e.clientX-rect.left)/rect.width,low=Math.abs(part-rangePlace(from,max)),high=Math.abs(part-rangePlace(to,max));
   // Two knobs in one place: the way the mouse goes tells which of them is meant.
   if(from!==to)knob=low<high?0:1;
   function move(ev){
     const next=rangeValue(ev.clientX,rect.left,rect.width,max,step);
     if(knob<0){if(next===from)return;knob=next<from?0:1;}
     pair=knob===0?[Math.min(next,pair[1]),pair[1]]:[pair[0],Math.max(next,pair[0])];
     const command=field+":"+pair[0]+":"+pair[1];
     if(command===last)return;
     last=command;setLive(pair);send(command);
   }
   function clear(){
     window.removeEventListener("mousemove",move);
     window.removeEventListener("mouseup",end);
     window.removeEventListener("blur",end);
     cleanup.current=null;
   }
   function end(ev){
     if(ev.type==="mouseup")move(ev);
     clear();setLive(null);
   }
   cleanup.current=clear;
   window.addEventListener("mousemove",move);
   window.addEventListener("mouseup",end);
   window.addEventListener("blur",end);
   move(e);
 }
 return h("div",{className:"pb5-sliderow pb-range",style:row},
   h("div",{className:"pb5-slider",onMouseDown:start,onDoubleClick:()=>send(field+":"+rest[0]+":"+rest[1])},
     h("div",{className:"pb5-track"},
       h("div",{className:"pb5-fill",style:{left:place(now[0]),width:100*(rangePlace(now[1],max)-rangePlace(now[0],max))+"%"}}),
       h("div",{className:"pb5-knob",style:{left:place(now[0])}}),
       h("div",{className:"pb5-knob",style:{left:place(now[1])}}))),
   h("div",{className:"pb5-readout pb-rangeout"},shown(now[0],now[1])));
}

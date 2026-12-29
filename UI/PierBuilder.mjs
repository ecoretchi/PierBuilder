/*!
 * Cities: Skylines II UI Module
 * Id: PierBuilder
 * Author: PierBuilder
 * Version: 0.9.4
 * Dependencies:
 */
const R=window.React, h=R.createElement, api=window["cs2/api"], ui=window["cs2/ui"];
const binding=api.bindValue("PierBuilder","state","{}");
const defaults={walkWidth:5,tileSize:50,attraction:0,park:false,walking:true,width:.85,gap:.04,rim:.80,thickness:.18,spacing:5,diameter:.34,color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,seating:0,randomSeats:false,tone:-30,shade:100,shade2:100,shade3:100,rail:false,openEntry:true,railHeight:1.05,railStep:2.2,seatSpacing:5,entryWidth:4,posts:true,braceHeight:2.4,braces:true,variation:true,randomShades:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,railFence:"FenceCityParkHigh01",railColor:1,railColorSet:false};
const toneValue=shade=>{
  shade=shade??-20;
  if(shade<=-20)return -50+50*(shade+70)/50;
  return 50*(shade+20)/70;
};
const boardToneValue=(style,slot)=>{
  const look=style?.style||style||{};
  const shade=slot===2?look.shade3:slot===1?look.shade2:look.shade;
  return toneValue(look.tone??-30)+(shade??100)-100;
};
const toned=(src,value,pic)=>{
  const amount=Math.min(1,Math.abs(value)/100);
  return h("span",{className:"pb-tonepic "+pic},
    h("img",{src,className:"pb-toneimg"}),
    h("span",{className:"pb-tonewash",style:{background:value<0?"#000":"#fff",opacity:amount}}));
};
const fallbackRails=[
 {id:"custom",label:"Кастомные перила",icon:"rail"},
 {id:"customBaluster",label:"Кастомные балясины",icon:"customBaluster"},
 {id:"FenceCityParkHigh01",label:"Парковые перила",icon:"cityParkHigh",channels:true},
 {id:"FenceCityParkLow01",label:"Низкие парковые перила",icon:"cityParkLow",channels:true},
 {id:"FenceResidentialLow01",label:"Штакетник",icon:"picketLow"},
 {id:"FenceResidentialLow02",label:"Низкая металлическая ограда",icon:"metalLow"},
 {id:"FenceResidentialHigh01",label:"Высокий деревянный забор",icon:"woodHigh"},
 {id:"FenceResidentialHigh02",label:"Высокая металлическая ограда",icon:"metalHigh"}
];
function useState(){
 const raw=api.useValue(binding);
 try {
   const state=typeof raw==="string"?JSON.parse(raw):raw;
   if(!state || !state.ready)return {};
   const style={...defaults};
   for(const k of Object.keys(style)){
      const v=state.style && state.style[k];
   if(typeof v===typeof style[k] && (typeof v!=="number"||Number.isFinite(v)))style[k]=v;
    }
   const railTypes=Array.isArray(state.railTypes)&&state.railTypes.length>1?state.railTypes:fallbackRails;
   const styles=Array.isArray(state.styles)?state.styles.filter(item=>item&&Number.isFinite(item.color)):[];
   const woodNames=names.map((name,i)=>state.woodNames&&typeof state.woodNames[i]==="string"&&state.woodNames[i]?state.woodNames[i]:name);
   const namingKind=state.namingKind==="wood"||state.namingKind==="style"?state.namingKind:"";
   return {...state,style,railTypes,styles,woodNames,namingKind,namingIndex:Number.isFinite(state.namingIndex)?state.namingIndex:-1,makingStyle:!!state.makingStyle,styleSlot:Number.isFinite(state.styleSlot)?state.styleSlot:-1,readyWood:Number.isFinite(state.readyWood)?state.readyWood:(!style.twoBoards?style.color:-1),area:Number(state.area)||0,height:Number(state.height)||0,count:Number(state.count)||0,status:typeof state.status==="string"?state.status:""};
 }catch{return {}}
}
class Guard extends R.Component{
 constructor(props){super(props);this.state={failed:false}}
 static getDerivedStateFromError(){return {failed:true}}
 componentDidCatch(error){console.error("[PierBuilder] Panel disabled",error);try{send("out")}catch{}}
 render(){return this.state.failed?null:this.props.children}
}
const protectedView=View=>function PierBoundary(){return h(Guard,null,h(View,null))};
function send(key){api.trigger("PierBuilder","action",key)}
const hover={onMouseEnter:()=>send("over"),onMouseLeave:()=>send("out")};
const asset=id=>"coui://ui-mods/images/pierbuilder/"+id+".svg";
function icon(id,size=16){return h("img",{src:asset(id),style:{width:size+"rem",height:size+"rem",marginRight:"6rem",flexShrink:0}})}
function closeMark(){return h("img",{src:asset("close"),style:{width:"14rem",height:"14rem",margin:0,flexShrink:0}})}
function caption(id,label){return h("div",{style:row},icon(id,16),text(label))}
const row={display:"flex",flexDirection:"row",alignItems:"center"};
const split={...row,justifyContent:"space-between"};
const line=(...items)=>h("div",{style:{...split,minHeight:"28rem"}},...items);
const text=(str,color="#d4e5ee")=>h("div",{style:{fontSize:"14rem",color}},str);
function btn(label,action,selected=false,id,count){
 return h("button",{className:"pb5-button"+(selected?" pb5-active":""),onClick:()=>typeof action==="function"?action():send(action)},id?icon(id):null,label,count!=null&&div("pb-entrycount",String(count)))
}
function Launcher(){
 const t=useState();if(!t.ready)return null;
 const Button=ui.FloatingButton||ui.Button;
 return h("div",{...hover,style:row},Button?h(Button,{variant:"floating",src:asset("pier"),selected:t.active,onSelect:()=>send("toggle"),tooltipLabel:"Пирс  ·  Ctrl + Alt + P"}):btn("Пирс","toggle",t.active,"pier"))
}


const names=["Сосна","Дуб","Тик","Орех","Ясень","Графит","Кедр","Берёза"];
export function sliderValue(x,left,width,min,max,step){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return Math.min(max,Math.max(min,Number((min+Math.round(fraction*(max-min)/step)*step).toFixed(4))));
}
export const tileSteps=[10,16,26,42,50,68,100];
export function nearestStep(steps,value){
 let best=steps[0];
 for(const step of steps)if(Math.abs(step-value)<Math.abs(best-value)-1e-6)best=step;
 return best;
}
export function sliderStep(x,left,width,steps){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return steps[Math.round(fraction*(steps.length-1))];
}
const railRow=32,railView=128;
function railQuery(value){return typeof value==="string"?value.trim().toLowerCase():""}
function railMatches(item,query){
 const q=railQuery(query);
 if(!q)return true;
 return String(item.label||"").toLowerCase().includes(q)||String(item.id||"").toLowerCase().includes(q);
}
function customRail(id){return id==="custom"||id==="customBaluster"}
function railPicker(types,selected,setHint,query,setQuery,offset,setOffset,drag,open,setOpen){
 const prefabs=(types||[]).filter(item=>!customRail(item.id));
 const prefabOn=!customRail(selected);
 const items=prefabs.filter(item=>railMatches(item,query));
 const view=Math.min(railView,Math.max(railRow,items.length*railRow+4));
 const max=Math.max(0,items.length*railRow+4-view);
 const top=Math.min(max,Math.max(0,typeof offset==="number"?offset:0));
 const thumb=max<=0?100:Math.max(18,100*view/Math.max(view,items.length*railRow+4));
 const thumbTop=max<=0?0:(100-thumb)*top/max;
 function setTop(value){setOffset(Math.max(0,Math.min(max,value)))}
 function type(e){setQuery(e&&e.target?e.target.value:"");setOffset(0)}
 function wheel(e){
   if(max<=0)return;
   if(e.preventDefault)e.preventDefault();
   if(e.stopPropagation)e.stopPropagation();
   setTop(top+(e.deltaY||0));
 }
 function start(e){
   if(e.button!==0||max<=0)return;
   e.preventDefault();e.stopPropagation();
   if(drag.current)drag.current();
   const rect=e.currentTarget.getBoundingClientRect();
   const height=rect.height||view;
   function move(ev){
     const y=Math.max(0,Math.min(1,(ev.clientY-rect.top)/Math.max(1,height)));
     setTop(y*max);
   }
   function clear(){
     window.removeEventListener("mousemove",move);
     window.removeEventListener("mouseup",clear);
     window.removeEventListener("blur",clear);
     drag.current=null;
   }
   drag.current=clear;
   window.addEventListener("mousemove",move);
   window.addEventListener("mouseup",clear);
   window.addEventListener("blur",clear);
   move(e);
 }
 const current=prefabOn?selected:((prefabs[0]&&prefabs[0].id)||"FenceCityParkHigh01");
 const toggle=(id,label,glyph)=>h("button",{key:id,title:label,className:"pb5-button"+(selected===id?" pb5-active":""),
   onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),
   onClick:()=>{setOpen(false);send("railType:"+id)}},icon(glyph,16));
 const buttons=div("pb-railpick",
   div("pb-rails",
     toggle("custom","Кастомные перила","rail"),
     toggle("customBaluster","Кастомные балясины","customBaluster"),
     h("button",{title:"Перила из префабов",className:"pb5-button"+(prefabOn?" pb5-active":""),
       onMouseEnter:()=>setHint("Перила из префабов"),onMouseLeave:()=>setHint(""),
       onClick:()=>{setOpen(true);send("railType:"+current)}},icon("railPrefab",16))));
 const picker=!open?null:h("div",{className:"pb-railwin",style:railPlace?{left:railPlace.x+"rem",top:railPlace.y+"rem",right:"auto"}:null,...hover},
   h("div",{className:"pb-title",onMouseDown:moveRailWin},"Перила"),
   h("button",{className:"pb-close",title:"Закрыть",onClick:()=>setOpen(false)},closeMark()),
   div("pb-railbody",
     h("input",{className:"pb-filter",type:"text",value:typeof query==="string"?query:"",placeholder:"Фильтр",
       onChange:type,onInput:type,
       onMouseDown:e=>{if(e.stopPropagation)e.stopPropagation()},
       onKeyDown:e=>{if(e.stopPropagation)e.stopPropagation()}}),
     div("pb-fencerow",
       h("div",{className:"pb-fences",style:{height:view+"rem"},onWheel:wheel},
         items.length?h("div",{className:"pb-fenceitems",style:{top:(-top)+"rem"}},
           ...items.map(item=>h("button",{key:item.id,title:item.label,className:"pb5-button"+(selected===item.id?" pb5-active":""),
             onMouseEnter:()=>setHint(item.label),onMouseLeave:()=>setHint(""),
             onClick:()=>send("railType:"+item.id)},icon(item.icon||"rail",22),item.label)))
         :div("pb-fenceempty","Ничего не найдено")),
       max>0&&h("div",{className:"pb-fencescroll",title:"Прокрутка",onMouseDown:start},
         h("div",{className:"pb-fencethumb",style:{height:thumb+"%",top:thumbTop+"%"}})))));
 return [buttons,picker];
}
function PierSlider({field,value,min,max,step,scale,unit,locked,mark,steps}){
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
   h("div",{className:"pb5-slider",onMouseDown:start,onDoubleClick:()=>{if(!locked)send(field+":"+(field==="tone"?-20:field==="shade"||field==="shade2"||field==="shade3"?100:field==="tileSize"?50:field==="pathWidth"?2.4:0))}},
     h("div",{className:"pb5-track"},
       h("div",{className:"pb5-fill",style:{width:pos}}),
       markPos&&h("div",{className:"pb5-mark",style:{left:markPos}}),
       h("div",{className:"pb5-knob",style:{left:pos}}))),
   h("div",{className:"pb5-readout"},+(shown*scale).toFixed(2)+" "+unit))
}

const div=(className,...children)=>h("div",{className},...children.flat());
const group=(title,...children)=>div("pb-block",div("pb-heading",title),...children);
const setting=(...items)=>div("pb-setting",...items);
const snaps=[["edge","Границы областей и пирсов"],["objectSide","Стороны объектов"],["road","Края дорог"],["zone","Сетка зонирования"],["right","Прямое направление и углы 90°"],["guides","Направляющие"],["angle45","Направляющие 45°"],["magnet","Первый узел"]];
let locationRem={x:10,y:75};
let railPlace=null;
let dragging=false;
function moveRailWin(e){
 if(e.button!==0||dragging)return;
 const panel=e.currentTarget.parentElement;
 const dock=panel.parentElement;
 const bounds=panel.getBoundingClientRect();
   const scale=bounds.width/300||1;
   const dx=e.clientX-bounds.left,dy=e.clientY-bounds.top;
   function move(ev){
     const left=Math.max(0,Math.min(window.innerWidth-bounds.width,ev.clientX-dx));
     const top=Math.max(0,Math.min(window.innerHeight-bounds.height,ev.clientY-dy));
     railPlace={x:left/scale,y:top/scale};
     panel.style.left=railPlace.x+"rem";panel.style.top=railPlace.y+"rem";panel.style.right="auto";
   }
 function end(ev){
   dragging=false;
   window.removeEventListener("mousemove",move);
   window.removeEventListener("mouseup",end);
   window.removeEventListener("blur",end);
   const r=panel.getBoundingClientRect();
   if(ev.type==="blur"||ev.clientX<r.left||ev.clientX>r.right||ev.clientY<r.top||ev.clientY>r.bottom)send("out");
 }
 e.preventDefault();e.stopPropagation();dragging=true;send("over");
 window.addEventListener("mousemove",move);
 window.addEventListener("mouseup",end);
 window.addEventListener("blur",end);
}
function moveWindow(e){
 if(e.button!==0||dragging)return;
 const panel=e.currentTarget.parentElement;
 const bounds=panel.getBoundingClientRect();
 const scale=bounds.width/400||1;
 const dx=e.clientX-bounds.left,dy=e.clientY-bounds.top;
 function move(ev){
   const x=Math.max(0,Math.min(window.innerWidth-bounds.width,ev.clientX-dx));
   const y=Math.max(0,Math.min(window.innerHeight-bounds.height,ev.clientY-dy));
   locationRem={x:x/scale,y:y/scale};
   panel.style.left=locationRem.x+"rem";panel.style.top=locationRem.y+"rem";
 }
 function end(ev){
   dragging=false;
   window.removeEventListener("mousemove",move);
   window.removeEventListener("mouseup",end);
   window.removeEventListener("blur",end);
   const r=panel.getBoundingClientRect();
   if(ev.type==="blur"||ev.clientX<r.left||ev.clientX>r.right||ev.clientY<r.top||ev.clientY>r.bottom)send("out");
 }
 e.preventDefault();e.stopPropagation();dragging=true;send("over");
 window.addEventListener("mousemove",move);
 window.addEventListener("mouseup",end);
 window.addEventListener("blur",end);
}
function Panel(){
 const t=useState();
 const [hint,setHint]=R.useState("");
 const [tip,setTip]=R.useState("");
 const [boardPick,setBoardPick]=R.useState(-1);
 const [nameDraft,setNameDraft]=R.useState(null);
 const [railFilter,setRailFilter]=R.useState("");
 const [railScroll,setRailScroll]=R.useState(0);
 const [railOpen,setRailOpen]=R.useState(false);
 const railDrag=R.useRef(null);
 const [styleScroll,setStyleScroll]=R.useState(0);
 const [styleRoom,setStyleRoom]=R.useState(234);
 const [compact,setCompact]=R.useState(false);
 const [deckShut,setDeckShut]=R.useState(false);
 const [textureShut,setTextureShut]=R.useState(false);
 const [postsShut,setPostsShut]=R.useState(false);
 const styleView=R.useRef(null);
 const styleDrag=R.useRef(null);
 R.useEffect(()=>()=>{if(railDrag.current)railDrag.current();if(styleDrag.current)styleDrag.current()},[]);
 R.useEffect(()=>{
   const node=styleView.current;
   if(!node||!node.getBoundingClientRect)return;
   const fit=()=>{
     const rect=node.getBoundingClientRect();
     const scale=rect.width>0?rect.width/Math.max(1,node.offsetWidth||300):1;
     let bottom=(window.innerHeight||0)-12;
     const panel=node.closest&&node.closest(".pb-settings");
     if(panel&&panel.querySelector){
       const edges=[".pb-deck",".pb-side"].map(sel=>{
         const col=panel.querySelector(sel);
         const kids=col&&col.children;
         const last=kids&&kids.length?kids[kids.length-1]:col;
         return last&&last.getBoundingClientRect?last.getBoundingClientRect().bottom:0;
       }).filter(value=>value>0);
       if(edges.length)bottom=Math.min(bottom,Math.max(...edges));
     }
     const room=Math.floor((bottom-rect.top)/Math.max(.2,scale));
     const next=Math.max(156,room);
     if(next!==styleRoom)setStyleRoom(next);
   };
   fit();
   window.addEventListener("resize",fit);
   return ()=>window.removeEventListener("resize",fit);
 });
 if(!t.ready||!t.active)return null;
 const s=t.style;
 const [closed,edit]=[!!t.selected,t.editing];
 const wrap=(...children)=>h("div",{className:"pb-dock",...hover},...children);
 const mute=(off,...items)=>div(off?"pb-muted":"pb-enabled",...items);
 const flag=(key,title)=>h("button",{className:"pb-setting pb-switchrow",onClick:()=>send(key)},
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
   thickness:[.04,.08,.12,.18,.24,.32,.4],
   tone:[-70,-50,-30,-10,0,20,50],
   shade:[0,50,100,150,200],
   spacing:[2,3,4,5,6,8,10,12],
   diameter:[.15,.22,.34,.46,.6,.8],
   braceHeight:[.5,1,1.5,2.4,3,4,4.5],
   railHeight:[.5,.8,1.05,1.3,1.6],
   railStep:s.railFence==="customBaluster"?[.08,.12,.16,.24,.32,.4]:[.8,1.2,1.6,2.2,3,4],
   entryWidth:[1,2,3,4,6,8,12],
   seatSpacing:[2.5,4,5,7,10,15],
   skipChance:[0,10,25,50,75,100],
   walkWidth:[1,2,3,5,7,10],
   pathWidth:[1,2,2.4,3,4,6,8],
   tileSize:tileSteps
 };
 const cycle=(key,title,glyph,value,steps,scale=1,unit="м",shown)=>{
   const list=steps.slice().sort((a,b)=>a-b);
   const label=shown??shownOf(value,scale,unit);
   const face=shown??shownOf(value,scale,unit==="см"?"":unit);
   let level=list[0];
   for(const step of list)if(step<=Number(value)+1e-4)level=step;
   return h("button",{className:"pb5-button pb-liftstep pb-compactstep",title:title+" "+label+" · нажмите для смены",
     onClick:()=>send(key+":"+nextOf(steps,value)),
     onMouseEnter:()=>setHint(title+" · нажмите для смены"),onMouseLeave:()=>setHint("")},
     glyph&&icon(glyph,16),h("div",{className:"pb-bars"},...stepBars(level,list)),div("pb-increment",face));
 };
 const number=(key,title,min,max,step,scale=1,unit="м")=>compact
   ? cycle(key,title,key,s[key],compactSteps[key]||[min,max],scale,unit)
   : setting(caption(key,title),h(PierSlider,{key,field:key,value:s[key],min,max,step,scale,unit}));
 const label=closed?"Пирс № "+t.selected:edit?"Редактирование пирса":"Новый пирс";
 const money=n=>String(n||0).replace(/\B(?=(\d{3})+(?!\d))/g," ")+" ₡";
 const detail=(key,value)=>div("pb-detail",h("span",null,key),h("strong",null,value));
 const total=s.park&&t.price?money(t.unlimited?0:t.due):money(0);
 const monthly=s.park?t.upkeep:0;
 const pointsOn=edit?t.editNodes:t.drawing!==false;
 if(t.confirming)return t.confirmReset?h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title","Сбросить стиль?"),
   div("pb-description","Настил, опоры, перила и мебель вернутся к исходным параметрам. Парк, ширина прохода, парковая зона и входы сохранятся."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Сбросить","confirm",false,"reset"))):h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title",t.deleteContour?"Удалить контур № "+t.deleteContour+"?":closed||edit?"Удалить пирс"+(closed?" № "+t.selected:"")+"?":"Очистить контур?"),
   div("pb-description",t.deleteContour?(edit&&t.contours?.length===1?"Это последний контур. Нарисуйте новый или отмените редактирование.":edit?"Изменение вступит в силу после нажатия «Применить».":"Будет удалён только выбранный контур."):closed||edit?"Настил, опоры, пешеходная зона и вход будут удалены.":"Все точки нового пирса будут удалены."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Удалить","confirm",false,"trash")));
 const meters=cm=>String(cm/100).replace(".",",")+" м";
 const liftStep=t.liftStep||50;
 const liftTitle="Шаг подъёма "+meters(liftStep)+" · нажмите для смены";
 const lengthStep=Math.max(1,Math.min(6,t.lengthStep||1));
 const lengthTitle="Шаг длины "+lengthStep+" м · нажмите для смены";
 const stepBars=(step,levels)=>levels.map((v,i)=>h("div",{key:v,style:{width:"3rem",height:(4+i*3)+"rem",marginRight:"1rem",backgroundColor:v<=step?"#4dc9fa":"#516371"}}));
 const heading=div("pb-toolbar",div("pb-toolleft",
      div("pb-strip",icon("pier",18),label,
      div("pb-count","Узлов: "+t.count),
      div("pb-lift",btn("","down",false,"down"),div("pb-level",(t.liftCm>0?"+":"")+meters(t.liftCm||0)),btn("","up",false,"up")),
      h("button",{className:"pb5-button pb-liftstep",title:liftTitle,onClick:()=>send("liftStep"),
        onMouseEnter:()=>setHint("Шаг подъёма · нажмите для смены"),onMouseLeave:()=>setHint("")},
        ...stepBars(liftStep,[5,10,25,50,100,200]),
        div("pb-increment",meters(liftStep)))),
      div("pb-strip pb-viewstrip",h("button",{className:"pb5-button pb-view"+(compact?" pb5-active":""),title:compact?"Подробно":"Компактно",
        onClick:()=>{const next=!compact;setCompact(next);setHint(next?"Подробный вид":"Компактный вид");},
        onMouseEnter:()=>setHint(compact?"Подробный вид":"Компактный вид"),onMouseLeave:()=>setHint("")},
        icon(compact?"viewCompact":"viewDetail",18)))),
    div("pb-strip pb-hint",hint||t.status||(!pointsOn&&!edit&&!t.placing?"Контур закреплён. Включите точки для продолжения.":"Замкните контур или нажмите Enter")) ,
    div("pb-toolright",
      div("pb-strip",btn("Сброс стиля","reset",false,"reset"),h("button",{className:"pb5-button pb-shut",title:"Закрыть панель",onClick:()=>send("toggle")},closeMark()))));
 if(closed)return h("div",{className:"pb-window",style:{left:locationRem.x+"rem",top:locationRem.y+"rem"},
    onMouseEnter:hover.onMouseEnter,onMouseLeave:()=>{if(!dragging)send("out")}},
   h("div",{className:"pb-title",onMouseDown:moveWindow},icon("pier",19),label),
   h("button",{className:"pb-close",title:"Закрыть",onClick:()=>send("toggle")},closeMark()),
   div("pb-description",
     div("pb-appeal",detail("Туризм",s.park?t.attraction:0)),
     div("pb-identity",toned(asset("sample"+s.color),boardToneValue(s,0),"pb-identitypic"),div("pb-kind",text(s.park?"ПАРК":"ДЕРЕВЯННЫЙ ПИРС","#aabbc7"),((s.threeBoards?[s.color,s.color2,s.color3]:s.twoBoards?[s.color,s.color2]:[s.color]).map(i=>names[i]).join(" / "))+"   ·   "+t.area.toFixed(1)+" м²")),
     detail("Высота настила",t.height.toFixed(2)+" м"),
     detail("Сваи",t.piles||0),detail("Скамейки / табуреты",(t.benches||0)+" / "+((t.seats||0)-(t.benches||0))),
     detail("Перила",s.rail?(t.railTypes.find(x=>x.id===s.railFence)?.label||"Есть"):"Нет"),
     detail("Доски / зазор",Math.round(100*s.width)+" см / "+Math.round(s.gap*100)+" см"),
     s.park&&detail("Отдых",t.leisure),
     s.park&&detail("Благополучие",t.wellbeing||0),
     s.park&&detail("Охват",(t.coverage||0)>=1000?((t.coverage||0)/1000).toFixed(1).replace(".",",")+" км":Math.round(t.coverage||0)+" м"),
     s.park&&detail("Вместимость",t.capacity||0),
     detail("Стоимость строительства",money(s.park?t.price:0)),
     detail("Содержание",money(monthly)+"/мес."),
     s.walking?caption("walk",(t.surface||"Пешеходная зона").replace("Walking Area","Пешеходная зона")):btn("Добавить пешеходную зону","surface",false,"walk"),
     s.park&&caption("tree",t.service||"Проверка входа"),
     t.status&&/не удалось|слишком узко|недоступна/i.test(t.status)&&div("pb-warning",t.status)),
   div("pb-footer",btn("Редактировать","edit",true,"edit"),btn("Новый пирс","new",false,"plus"),btn("Удалить","remove",false,"trash")));
 const reach=m=>(m||0)>=1000?((m||0)/1000).toFixed(1).replace(".",",")+" км":Math.round(m||0)+" м";
 const num=v=>String(v??0).replace(".",",");
 const span=(min,max,value,fallbackMin,fallbackMax)=>[Math.min(fallbackMin,min||fallbackMin,value||fallbackMin),Math.max(fallbackMax,max||fallbackMax,value||fallbackMax)];
 const tourism=span(t.attractionMin,t.attractionMax,t.attraction,1,Math.max(1,t.attractionSuggested||t.attraction||1));
 const leisure=span(t.leisureMin,t.leisureMax,t.leisure,1,Math.max(1,t.leisureSuggested||t.leisure||1));
 const wellbeing=span(t.wellbeingMin,t.wellbeingMax,t.wellbeing,1,Math.max(1,t.wellbeingSuggested||t.wellbeing||1));
 const coverage=span(t.coverageMin,t.coverageMax,t.coverage,250,Math.max(250,t.coverageSuggested||t.coverage||250));
 const capacity=span(t.capacityMin,t.capacityMax,t.capacity,100,Math.max(100,t.capacitySuggested||t.capacity||100));
 const pathOnly=!!(t.warning&&/тропинки|тропинк/i.test(t.warning));
 const tips={
   tourism:{title:"Туризм "+(t.attraction||1),body:"Привлекает туристов: повышает туристическую привлекательность города. Рекомендуется: "+(t.attractionSuggested||t.attraction||1)+"."},
   leisure:{title:"Отдых "+(t.leisure||0),body:"Сколько удовольствия получает от одного посещения горожанин, который ищет, чем заняться. Рекомендуется: "+(t.leisureSuggested||t.leisure||0)+"."},
   wellbeing:{title:"Благополучие "+num(t.wellbeing||0),body:"Повышает благополучие жильцов в пределах охвата. Рекомендуется: "+num(t.wellbeingSuggested||t.wellbeing||0)+"."},
   coverage:{title:"Охват "+reach(t.coverage),body:"Как далеко жильцы готовы идти на пирс (стоимость пути, примерно в метрах). Рекомендуется: "+reach(t.coverageSuggested||t.coverage)+"."},
   capacity:{title:"Вместимость "+(t.capacity||0),body:"Сколько соседних улиц пирс может обслужить, пока не станет тесно. Рекомендуется: "+(t.capacitySuggested||t.capacity||0)+"."}
 };
 const statSteps=(min,max,step,mark)=>{
   const lo=Math.min(min,max),hi=Math.max(min,max),mid=mark>lo&&mark<hi?mark:(lo+hi)/2;
   const snap=v=>Math.max(lo,Math.min(hi,Number((Math.round(v/step)*step).toFixed(4))));
   return [...new Set([lo,lo+(mid-lo)/2,mid,mid+(hi-mid)/2,hi].map(snap))].sort((a,b)=>a-b);
 };
 const stat=(key,label,value,shown,field,min,max,step,mark,locked)=>h("div",{className:"pb-stat"+(key==="tourism"?" pb-rating":"")+(pathOnly&&key!=="tourism"?" pb-muted":""),
   onMouseEnter:()=>s.park&&setTip(key),onMouseLeave:()=>setTip("")},
   tip===key&&s.park&&h("div",{className:"pb-tip"},h("strong",null,tips[key].title),h("div",null,tips[key].body)),
   h("div",{className:"pb-statrow"},
     ...(compact&&!locked?[cycle(field,label,field,value,statSteps(min,max,step,mark),1,"",shown)]:[text(label),h(PierSlider,{field,value,min,max,step,scale:1,unit:"",locked,mark}),
     h("strong",{className:s[field]>0?"pb-own":""},shown)])));
 const costs=div("pb-block pb-costs",
   h("div",{className:"pb-parkhead"},
     h("button",{className:"pb-setting pb-switchrow",onClick:()=>send("park")},
       text("Показатели пирса"),div("pb-switch"+(s.park?" pb-on":""),div("pb-ball"))),
     s.park&&h("div",{className:"pb-rec",onMouseEnter:()=>setTip("hint"),onMouseLeave:()=>setTip("")},
       tip==="hint"&&h("div",{className:"pb-tip"},h("strong",null,"Рекомендуется"),h("div",null,"Рекомендуется по ванильным паркам. Потяните, чтобы изменить.")),
       h("div",{className:"pb-recmark"}),text("Рекомендуется"))),
   s.park&&div("pb-note pb-parkhint","Парковая зона "+s.tileSize+" м · Проход "+s.walkWidth+" м · Шаг "+(s.tileSize+s.walkWidth)+" м"),
   s.park&&h("div",{className:"pb-stat"},
     h("div",{className:"pb-statrow pb-zonestat"},
       ...(compact?[cycle("tileSize","Парковая зона","zone",s.tileSize,compactSteps.tileSize,1,"м")]:[text("Парковая зона"),h(PierSlider,{field:"tileSize",value:s.tileSize,min:10,max:100,step:1,scale:1,unit:"м",steps:tileSteps}),
       h("strong",null,s.tileSize+" м")]))),
   mute(!s.park,
     stat("tourism","Туризм",t.attraction||1,String(t.attraction||1),"attraction",tourism[0],tourism[1],1,t.attractionSuggested||t.attraction||1,false),
     stat("leisure","Отдых",t.leisure||0,String(t.leisure||0),"leisure",leisure[0],leisure[1],1,t.leisureSuggested||t.leisure||0,pathOnly),
     stat("wellbeing","Благополучие",t.wellbeing||0,num(t.wellbeing||0),"wellbeing",wellbeing[0],wellbeing[1],.5,t.wellbeingSuggested||t.wellbeing||0,pathOnly),
     stat("coverage","Охват",t.coverage||0,reach(t.coverage),"coverage",coverage[0],coverage[1],50,t.coverageSuggested||t.coverage||0,pathOnly),
     stat("capacity","Вместимость",t.capacity||0,String(t.capacity||0),"capacity",capacity[0],capacity[1],50,t.capacitySuggested||t.capacity||0,pathOnly)),
   div("pb-path",detail("Тропинка",s.walking?"Есть":"Нет")),
   s.park&&t.price>0&&div("pb-budget",
     div("pb-meter",...["deckCost","railCost","furnitureCost"].map((k,i)=>h("div",{key:k,style:{width:100*(t[k]||0)/t.price+"%",backgroundColor:["#ffc748","#60bde7","#8cdcab"][i]}}))),
     detail("Настил и опоры",money(t.deckCost)),t.railCost>0&&detail("Перила",money(t.railCost)),t.furnitureCost>0&&detail("Мебель",money(t.furnitureCost))),
   div("pb-bottom",div("pb-total",edit?"Доплата  "+total:total,text("+"+money(monthly)+"/мес.","#92e7bf")),
     s.park&&t.warning?div("pb-note pb-warning",t.warning):(!s.park||t.unlimited||t.price)?div("pb-note",!s.park?"Без парка строительство бесплатно.":t.unlimited?"Неограниченный бюджет.":"Вход соединяется с тропинкой."):null,
     div("pb-build",btn(edit?"Отмена":"Назад","back",false,"back"),btn(edit?"Применить":"Построить","finish",true,"check"))));
 const snapItems=snaps.filter(([k])=>!edit||k!=="magnet").map(([key,name])=>h("button",{
   key,title:name,onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint(""),className:"pb5-button"+(t[key]?" pb5-active":""),onClick:()=>send(key)},icon(key,19)));
 const snapButtons=div("pb-snaps",...[0,2,4,6].filter(i=>i<snapItems.length).map(i=>h("div",{key:i,className:"pb-snaprow"},...snapItems.slice(i,i+2))));
 const styleCard=(title,name,selected,onClick,...pic)=>h("button",{title,className:"pb-style"+(selected?" pb-styleon":""),onClick,
   onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint("")},...pic,div("pb-styleshade"),div("pb-stylename",name));
 const boardCount=style=>style?.threeBoards?3:style?.twoBoards?2:1;
 const boardTones=style=>{
   const count=boardCount(style),tones=[style?.color??1];
   if(count>1)tones.push(style.color2??tones[0]);
   if(count>2)tones.push(style.color3??tones[1]);
   return tones;
 };
 const boardLabel=style=>boardTones(style).map(i=>names[i]||"").join(" / ");
 const saved=t.styles.slice();
 const woodLabel=i=>t.woodNames[i]||names[i];
 const savedLabel=item=>item.name||boardLabel(item);
 const stop=e=>{if(e&&e.stopPropagation)e.stopPropagation()};
 const commitName=(kind,index,label)=>{
   const value=typeof nameDraft==="string"?nameDraft:label;
   send((kind==="wood"?"woodName:":"styleName:")+index+":"+value);
   setNameDraft(null);
 };
 const namedCard=(kind,index,label,selected,onClick,...pic)=>{
   const editing=t.namingKind===kind&&t.namingIndex===index;
   return h("div",{className:"pb-stylewrap"},
     styleCard(label,editing?"":label,selected,()=>{setNameDraft(null);onClick()},...pic),
     !editing&&kind==="style"&&h("button",{title:"Удалить "+label,className:"pb-styledel",
       onMouseDown:stop,onClick:e=>{stop(e);setNameDraft(null);send("deleteStyle:"+index)},
       onMouseEnter:()=>setHint("Удалить "+label),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("trash"),className:"pb-styleeditpic"})),
     !editing&&h("button",{title:"Переименовать "+label,className:"pb-styleedit",
       onMouseDown:stop,onClick:e=>{stop(e);setNameDraft(label);send("nameEdit:"+kind+":"+index)},
       onMouseEnter:()=>setHint("Переименовать "+label),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("edit"),className:"pb-styleeditpic"})),
     editing&&h("input",{className:"pb-stylenameinput",value:typeof nameDraft==="string"?nameDraft:label,title:"Название стиля",
       onMouseDown:stop,onClick:stop,
       onChange:e=>setNameDraft(e&&e.target?e.target.value:""),
       onInput:e=>setNameDraft(e&&e.target?e.target.value:""),
       onKeyDown:e=>{stop(e);if(e.key==="Enter")commitName(kind,index,label);if(e.key==="Escape"){send("nameCancel");setNameDraft(null)}},
       onBlur:()=>commitName(kind,index,label)}));
 };
 const boards=boardCount(s);
 const boardTitle=slot=>"Доска "+(slot+1);
 const boardCube=(slot,color,on)=>h("button",{title:boardTitle(slot),className:"pb-boardcube"+(on?" pb-boardon":""),
   onClick:()=>setBoardPick(boardPick===slot?-1:slot),
   onMouseEnter:()=>setHint(boardTitle(slot)),onMouseLeave:()=>setHint("")},
   toned(asset("sample"+color),boardToneValue(s,slot),"pb-boardpic"));
 const picked=boardPick>=0&&boardPick<boards?boardPick:-1;
 const pickedColor=picked===2?s.color3:picked===1?s.color2:s.color;
 const pickedKey=picked===2?"color3:":picked===1?"color2:":"color:";
 const palette=picked<0?null:div("pb-colorpick",
   text("Выбор цвета:","#c4d5dd"),
   div("pb-boardpal",
    ...names.map((name,i)=>h("button",{key:name,title:boardTitle(picked)+": "+name,
      className:"pb-swatch"+(pickedColor===i?" pb-swatchon":""),
      onClick:()=>send(pickedKey+i),
      onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint("")},toned(asset("sample"+i),boardToneValue(s,picked),"pb-swatchpic"))),
    h("button",{title:"Готово",className:"pb5-button pb-boardok",onClick:()=>setBoardPick(-1)},icon("check",12))));
 const contours=(t.contours||[]).length?div("pb-contours",
   ...(t.contours||[]).map((item,i)=>h("div",{key:i,className:"pb-contourwrap"},
     h("button",{className:"pb-contour"+(item.on?" pb-contouron":""),title:String(i+1),onClick:()=>send("contour:"+i)},
       h("img",{src:asset("contourBlueprint")}),div("pb-styleshade"),div("pb-stylename",String(i+1))),
     h("button",{className:"pb-contourtrash",title:"Удалить контур № "+(i+1),
       onMouseEnter:()=>setHint("Удалить контур № "+(i+1)),onMouseLeave:()=>setHint(""),
       onClick:()=>{setHint("");send("removeContour:"+i)}},icon("trash",14))))):null;
 const styleCards=[
   ...names.map((name,i)=>namedCard("wood",i,woodLabel(i),t.styleSlot<0&&t.readyWood===i,()=>{send("wood:"+i);setBoardPick(-1)},
     toned(asset("sample"+i),t.styleSlot<0&&t.readyWood===i?boardToneValue(s,0):toneValue(-30),"pb-stylepic"))),
   ...saved.map((item,i)=>{
     const label=savedLabel(item),tones=boardTones(item),split=tones.length>2?"pb-stylethird":tones.length>1?"pb-stylehalf":"pb-stylepic";
     const look=t.styleSlot===i?s:item;
     return namedCard("style",i,label,t.styleSlot===i,()=>{send("pickStyle:"+i);setBoardPick(-1)},
       ...tones.map((color,slot)=>h("span",{key:slot,className:"pb-toneslot"},toned(asset("sample"+color),boardToneValue(look,slot),split))));
   }),
   h("div",{className:"pb-stylewrap"},styleCard("Новый стиль","Новый стиль",!!t.makingStyle,()=>{send("newStyle");setBoardPick(-1);setNameDraft(null)},
     div("pb-styleplus","+")))
 ];
 const styleRows=Math.ceil(styleCards.length/3);
 const styleContent=styleRows*78;
 const styleCap=typeof styleRoom==="number"&&styleRoom>=156?styleRoom:234;
 const styleViewH=Math.min(styleContent,styleCap);
 const styleMax=Math.max(0,styleContent-styleViewH);
 const styleTop=Math.min(styleMax,Math.max(0,typeof styleScroll==="number"?styleScroll:0));
 const styleThumb=styleMax<=0?100:Math.max(18,100*styleViewH/Math.max(styleViewH,styleContent));
 const styleThumbTop=styleMax<=0?0:(100-styleThumb)*styleTop/styleMax;
 const setStyleTop=value=>setStyleScroll(Math.max(0,Math.min(styleMax,value)));
 const styleWheel=e=>{
   if(styleMax<=0)return;
   if(e.preventDefault)e.preventDefault();
   if(e.stopPropagation)e.stopPropagation();
   setStyleTop(styleTop+(e.deltaY||0));
 };
 const styleDragStart=e=>{
   if(e.button!==0||styleMax<=0)return;
   e.preventDefault();e.stopPropagation();
   if(styleDrag.current)styleDrag.current();
   const rect=e.currentTarget.getBoundingClientRect();
   const height=rect.height||styleViewH;
   function move(ev){
     const y=Math.max(0,Math.min(1,(ev.clientY-rect.top)/Math.max(1,height)));
     setStyleTop(y*styleMax);
   }
   function clear(){
     window.removeEventListener("mousemove",move);
     window.removeEventListener("mouseup",clear);
     window.removeEventListener("blur",clear);
     styleDrag.current=null;
   }
   styleDrag.current=clear;
   window.addEventListener("mousemove",move);
   window.addEventListener("mouseup",clear);
   window.addEventListener("blur",clear);
   move(e);
 };
 const wood=div("pb-column pb-samples",
   contours&&div("pb-heading","Контуры"),contours,
   line(div("pb-heading","Шаблоны пирсов"),text(t.styleSlot>=0&&saved[t.styleSlot]?savedLabel(saved[t.styleSlot]):(boards>1?boardLabel(s):woodLabel(s.color)),"#5ad5fc")),
   h("div",{className:"pb-stylerow",style:{height:styleViewH+"rem"}},
     h("div",{className:"pb-styles",ref:styleView,style:{height:styleViewH+"rem"},onWheel:styleWheel},
       h("div",{className:"pb-styleitems",style:{top:(-styleTop)+"rem"}},...styleCards)),
     styleMax>0&&h("div",{className:"pb-stylescroll",title:"Прокрутка шаблонов",onMouseDown:styleDragStart},
       h("div",{className:"pb-stylethumb",style:{height:styleThumb+"%",top:styleThumbTop+"%"}}))));
 const grain=Math.max(1,Math.min(4,s.textureGrain||4));
 const knots=Math.max(0,Math.min(5,s.textureKnots??5));
 const noise=Math.max(1,Math.min(6,s.textureNoise||3));
 const wave=Math.max(1,Math.min(6,s.textureWave||3));
 const sharp=Math.max(1,Math.min(6,s.textureSharp||3));
 const photo=Math.max(0,Math.min(2,s.texturePhoto||0));
 const scales=[.1,.2,.25,.5,.75,1];
 const textureScale=scales.reduce((best,step)=>Math.abs(step-(s.textureScale||1))<Math.abs(best-(s.textureScale||1))?step:best,1);
 const scaleText=String(textureScale).replace(".",",");
 const scaleLabel=scaleText+"×";
 const nextScale=scales[(scales.indexOf(textureScale)+1)%scales.length];
 const boardTurn=h("button",{title:"Развернуть доски на 90°",className:"pb5-button pb-boardturn"+(s.boardTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть доски на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("boardTurn")},icon("boardTurn",18));
 const textureTurn=h("button",{title:"Развернуть текстуру на 90°",className:"pb5-button pb-boardturn"+(s.textureTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть текстуру на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("textureTurn")},icon("textureTurn",18));
 const fold=(title,shut,setShut,aside,headClass,...body)=>{
   const heading=div("pb-heading"+(headClass?" "+headClass:""),title);
   if(compact)return [aside?line(heading,aside):heading,...body];
   const open=!shut;
   return [h("div",{className:"pb-foldhead"+(headClass?" "+headClass:"")},
     h("button",{className:"pb-fold"+(open?" pb-foldopen":""),title:title,
       onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint(""),
       onClick:()=>setShut(v=>!v)},
       h("span",{className:"pb-foldmark"}),title),
     aside||null),
     open?div("pb-foldbody",...body):null];
 };
 const deck=div("pb-column pb-deck",
   fold("Настил",deckShut,setDeckShut,boardTurn,"",
     compact?div("pb-compactrow",
       number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
       number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см"),
       cycle("tone","Тон древесины","tone",s.tone,compactSteps.tone,1,"%")):
     [number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
     number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см"),
     setting(caption("tone","Тон древесины"),
       h(PierSlider,{key:"tone",field:"tone",value:s.tone,min:-70,max:50,step:1,scale:1,unit:"%"}))],
     div("pb-boardrow",
       boardCube(0,s.color,picked===0),
       boards>1&&boardCube(1,s.color2,picked===1),
       boards>2&&boardCube(2,s.color3,picked===2),
       boards<3&&h("button",{title:"Добавить цвет",className:"pb-boardcube pb-boardadd",onClick:()=>{send("addBoard");setBoardPick(boards)},
         onMouseEnter:()=>setHint("Добавить цвет"),onMouseLeave:()=>setHint("")},"+"),
       boards>1&&h("button",{title:"Убрать цвет",className:"pb-boardcube pb-boardadd",onClick:()=>{send("dropBoard");setBoardPick(-1)},
         onMouseEnter:()=>setHint("Убрать цвет"),onMouseLeave:()=>setHint("")},"−"),
       palette),
     picked<0?null:compact?div("pb-compactrow",cycle(picked===2?"shade3":picked===1?"shade2":"shade","Тон доски "+(picked+1),"tone",picked===2?s.shade3:picked===1?s.shade2:s.shade,compactSteps.shade,1,"%")):setting(caption("tone","Тон доски "+(picked+1)),
       h(PierSlider,{key:picked===2?"shade3":picked===1?"shade2":"shade",field:picked===2?"shade3":picked===1?"shade2":"shade",value:picked===2?s.shade3:picked===1?s.shade2:s.shade,min:0,max:200,step:1,scale:1,unit:"%"})),
     div("pb-frame pb-shaderow",flag("variation","Оттенки досок"),mute(!s.variation,flag("randomShades","Случайный порядок")))),
   fold("Текстура",textureShut,setTextureShut,compact?null:textureTurn,"pb-texturehead",
     h("div",{className:"pb-textureblock"},
       ...(compact?[h("div",{className:"pb-texturerow"},
         textureTurn,
         mute(photo>0,h("button",{className:"pb5-button pb-liftstep pb-texturestep",title:"Волокно "+grain+" · нажмите для смены",
           onClick:()=>send("textureGrain:"+(grain>=4?1:grain+1)),
           onMouseEnter:()=>setHint("Волокно · нажмите для смены"),onMouseLeave:()=>setHint("")},
           icon("textureGrain",16),h("div",{className:"pb-bars"},...stepBars(grain,[1,2,3,4])),div("pb-increment",String(grain)))),
         mute(photo>0,h("button",{className:"pb5-button pb-liftstep pb-texturestep",title:"Сучки "+knots+" · нажмите для смены",
           onClick:()=>send("textureKnots:"+(knots>=5?0:knots+1)),
           onMouseEnter:()=>setHint("Сучки · нажмите для смены"),onMouseLeave:()=>setHint("")},
           icon("textureKnots",16),h("div",{className:"pb-bars"},...stepBars(knots,[0,1,2,3,4,5])),div("pb-increment",String(knots)))),
         mute(photo>0,h("button",{className:"pb5-button pb-liftstep pb-texturestep",title:"Шум "+noise+" · нажмите для смены",
           onClick:()=>send("textureNoise:"+(noise>=6?1:noise+1)),
           onMouseEnter:()=>setHint("Шум · больше или меньше изгиба"),onMouseLeave:()=>setHint("")},
           icon("textureNoise",16),h("div",{className:"pb-bars"},...stepBars(noise,[1,2,3,4,5,6])),div("pb-increment",String(noise)))),
         mute(photo>0,h("button",{className:"pb5-button pb-liftstep pb-texturestep",title:"Волна "+wave+" · нажмите для смены",
           onClick:()=>send("textureWave:"+(wave>=6?1:wave+1)),
           onMouseEnter:()=>setHint("Волна · форма синуса"),onMouseLeave:()=>setHint("")},
           icon("textureWave",16),h("div",{className:"pb-bars"},...stepBars(wave,[1,2,3,4,5,6])),div("pb-increment",String(wave)))),
         h("button",{className:"pb5-button pb-liftstep pb-texturestep",title:"Четкость "+sharp+" · нажмите для смены",
           onClick:()=>send("textureSharp:"+(sharp>=6?1:sharp+1)),
           onMouseEnter:()=>setHint("Четкость · нажмите для смены"),onMouseLeave:()=>setHint("")},
           icon("textureSharp",16),h("div",{className:"pb-bars"},...stepBars(sharp,[1,2,3,4,5,6])),div("pb-increment",String(sharp))),
         h("button",{className:"pb5-button pb-liftstep pb-texturestep pb-texturescale",title:"Масштаб "+scaleLabel+" · нажмите для смены",
           onClick:()=>send("textureScale:"+nextScale),
           onMouseEnter:()=>setHint("Масштаб · нажмите для смены"),onMouseLeave:()=>setHint("")},
           h("div",{className:"pb-bars"},...stepBars(scales.indexOf(textureScale)+1,[1,2,3,4,5,6])),div("pb-increment",scaleText)))]:[
         h("div",{className:"pb-texturegrid"},
           mute(photo>0,setting(caption("textureGrain","Волокно"),h(PierSlider,{field:"textureGrain",value:grain,min:1,max:4,step:1,scale:1,unit:""}))),
           mute(photo>0,setting(caption("textureKnots","Сучки"),h(PierSlider,{field:"textureKnots",value:knots,min:0,max:5,step:1,scale:1,unit:""}))),
           mute(photo>0,setting(caption("textureNoise","Шум"),h(PierSlider,{field:"textureNoise",value:noise,min:1,max:6,step:1,scale:1,unit:""}))),
           mute(photo>0,setting(caption("textureWave","Волна"),h(PierSlider,{field:"textureWave",value:wave,min:1,max:6,step:1,scale:1,unit:""}))),
           setting(caption("textureSharp","Четкость"),h(PierSlider,{field:"textureSharp",value:sharp,min:1,max:6,step:1,scale:1,unit:""})),
           setting(caption("textureScale","Масштаб"),h(PierSlider,{field:"textureScale",value:textureScale,min:.1,max:1,step:.05,scale:1,unit:"×"})))]),
       h("div",{className:"pb-texturerow"},
         ...[["woodFine","Мелкое",1],["woodOak","Дуб",2]].map(([file,label,id])=>h("button",{key:file,title:photo===id?label+" · нажмите, чтобы выключить":label+" · готовая текстура",
           className:"pb5-button pb-texturepic"+(photo===id?" pb5-active":""),
           onClick:()=>send("texturePhoto:"+(photo===id?0:id)),
           onMouseEnter:()=>setHint(photo===id?label+" · выключить готовую текстуру":label+" · готовая текстура"),onMouseLeave:()=>setHint("")},
           h("img",{src:"coui://ui-mods/images/pierbuilder/"+file+".jpg",alt:""})))))),
   fold("Опоры и подкосы",postsShut,setPostsShut,null,"pb-supports",
     div("pb-frame",flag("posts","Сваи"),mute(!s.posts,flag("braces","Подкосы"))),
     mute(!s.posts,compact?div("pb-compactrow",number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см"),s.braces&&number("braceHeight","Высота подкосов",.5,4.5,.1)):[number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см")]),
     !compact&&mute(!s.posts||!s.braces,number("braceHeight","Высота подкосов",.5,4.5,.1))));
 const rails=railPicker(t.railTypes,s.railFence,setHint,railFilter,setRailFilter,railScroll,setRailScroll,railDrag,railOpen,setRailOpen);
 const railChoice=(t.railTypes||[]).find(item=>item.id===s.railFence);
 const railTint=!!(s.rail&&!customRail(s.railFence)&&railChoice&&railChoice.channels);
 const side=div("pb-column pb-side",div("pb-heading","Борт и проход"),
   flag("rail","Перила"),
   mute(!s.rail,line(div("pb-heading","Тип перил"),rails[0])),
   mute(!s.rail||!customRail(s.railFence),compact?div("pb-compactrow",number("railHeight","Высота перил",.5,1.6,.05),s.railFence==="customBaluster"?number("railStep","Шаг штакет",.08,.4,.01,100,"см"):number("railStep","Шаг стоек",.8,4,.1)):[number("railHeight","Высота перил",.5,1.6,.05),s.railFence==="customBaluster"?number("railStep","Шаг штакет",.08,.4,.01,100,"см"):number("railStep","Шаг стоек",.8,4,.1)]),
   railTint&&div("pb-railtint",
     div("pb-heading","Цвет перил"),
     h("button",{title:"Как в игре",className:"pb5-button pb-railkeep"+(!s.railColorSet?" pb5-active":""),
       onClick:()=>send("railColor:-1"),onMouseEnter:()=>setHint("Как в игре"),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("crosshair"),style:{width:"14rem",height:"14rem",margin:0}})),
     ...names.map((name,i)=>h("button",{key:"rail"+name,title:"Цвет перил: "+name,
       className:"pb-swatch"+(s.railColorSet&&s.railColor===i?" pb-swatchon":""),
       onClick:()=>send("railColor:"+i),onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint("")},h("img",{src:asset("sample"+i),className:"pb-swatchpic"})))),
   
   mute(!(s.entries?.length||s.openEntry),number("entryWidth","Ширина входа",1,12,.5)),
   div("pb-gap"),line(div("pb-heading","Мебель"),div("pb-seats",...[[1,"garden03","Деревянная скамейка · GardenBench03"],[4,"garden04","Лавка без спинки · GardenBench04"],[8,"garden01","Скамейка с подлокотниками · GardenBench01"],[2,"stool","Табуреты"]].map(([bit,id,label])=>{
     return h("button",{key:bit,title:label,className:"pb5-button"+((s.seating&bit)?" pb5-active":""),
       onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),onClick:()=>send("seating:"+bit)},icon(id,bit===2?16:20))
   }))),mute(!s.seating,flag("randomSeats","Случайный спавн")),
   mute(!s.seating,compact?div("pb-compactrow",number("seatSpacing","Шаг сидений",2.5,15,.5),s.randomSeats&&cycle("skipChance","Шанс пропуска","skipChance",s.skipChance??25,compactSteps.skipChance,1,"%")):number("seatSpacing","Шаг сидений",2.5,15,.5)),
   !compact&&mute(!s.seating||!s.randomSeats,setting(caption("skipChance","Шанс пропуска"),
     h(PierSlider,{key:"skipChance",field:"skipChance",value:s.skipChance??25,min:0,max:100,step:1,scale:1,unit:"%"}))));
 const controls=div("pb-block pb-controls",
    line(div("pb-heading",t.area.toFixed(1)+" м²"),h("button",{className:"pb5-button pb-trash",title:edit?"Удалить пирс":"Очистить контур",onClick:()=>send("remove")},icon("trash",17))),
    btn("Точки","nodes",pointsOn&&!t.placing&&!t.pathMode,"nodes"),
    btn("Дорожка","path",!!t.pathMode&&!t.placing,"walkway"),
    t.pathMode&&(compact?div("pb-compactrow",cycle("pathWidth","Ширина дорожки","walkway",t.pathWidth||2.4,compactSteps.pathWidth,1,"м")):div("pb-pathwidth",text("Ширина"),h(PierSlider,{field:"pathWidth",value:t.pathWidth||2.4,min:1,max:8,step:.1,scale:1,unit:"м"}))),
    div("pb-step"+(t.grid?"":" pb-step-off"),
       h("button",{className:"pb5-button pb-step-toggle"+(t.grid?" pb5-active":""),title:"Привязка к шагу длины",
          onClick:()=>send("grid"),onMouseEnter:()=>setHint("Нажмите, чтобы "+(t.grid?"отключить":"включить")+" привязку к шагу длины"),onMouseLeave:()=>setHint("")},
          icon("length",19),"Шаг длины"),
       h("button",{className:"pb5-button pb-liftstep pb-lengthstep",title:lengthTitle,onClick:()=>send("lengthStep:"+(lengthStep>=6?1:lengthStep+1)),
          onMouseEnter:()=>setHint("Шаг длины · нажмите для смены"),onMouseLeave:()=>setHint("")},
          ...stepBars(lengthStep,[1,2,3,4,5,6]),
          div("pb-increment",lengthStep+" м"))),
    div("pb-gap"),
    btn("Входы","entrance",t.placing,"openEntry",(s.entries?.length|| (s.openEntry?1:0))&&t.count>=3?(s.entries?.length||1):0),
    h("div",{className:"pb-zones",onMouseEnter:()=>setHint("Зелёная линия показывает проход и парковую зону. По краю проход остаётся всегда."),onMouseLeave:()=>setHint("")},
      ...(compact?[cycle("walkWidth","Ширина прохода","walk",s.walkWidth,compactSteps.walkWidth,1,"м")]:[text("Ширина прохода"),h(PierSlider,{field:"walkWidth",value:s.walkWidth,min:1,max:10,step:.5,scale:1,unit:"м"})])),
    t.placing&&div("pb-note","ЛКМ по краю — добавить вход. Повторный клик по входу — убрать его."));
 return wrap(heading,div("pb-body",snapButtons,controls,
   h("div",{className:"pb-block pb-settings",onMouseDown:e=>{
     if(boardPick<0)return;
     const node=e.target;
     if(node&&node.closest&&node.closest(".pb-boardrow"))return;
     setBoardPick(-1);
   }},wood,deck,side),costs),s.rail&&rails[1])
}
export const hasCSS=true;
export default function register(registry){
 registry.append("GameTopLeft",protectedView(Launcher));
 registry.append("Game",protectedView(Panel));
}







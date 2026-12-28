/*!
 * Cities: Skylines II UI Module
 * Id: PierBuilder
 * Author: PierBuilder
 * Version: 0.9.2
 * Dependencies:
 */
const R=window.React, h=R.createElement, api=window["cs2/api"], ui=window["cs2/ui"];
const binding=api.bindValue("PierBuilder","state","{}");
const defaults={attraction:0,park:false,walking:true,width:.32,gap:.01,rim:.28,thickness:.18,spacing:5,diameter:.34,color:1,seating:0,randomSeats:false,tone:0,rail:false,openEntry:true,railHeight:1.05,seatSpacing:5,entryWidth:4,posts:true,braceHeight:2.4,braces:true,variation:true,railFence:"FenceCityParkHigh01"};
const fallbackRails=[
 {id:"FenceCityParkHigh01",label:"Парковые перила",icon:"cityParkHigh"},
 {id:"FenceCityParkLow01",label:"Низкие парковые перила",icon:"cityParkLow"},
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
   const railTypes=Array.isArray(state.railTypes)&&state.railTypes.length?state.railTypes:fallbackRails;
   return {...state,style,railTypes,area:Number(state.area)||0,height:Number(state.height)||0,count:Number(state.count)||0,status:typeof state.status==="string"?state.status:""};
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


const names=["Сосна","Дуб","Тик","Орех","Ясень","Графит"];
export function sliderValue(x,left,width,min,max,step){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return Math.min(max,Math.max(min,Number((min+Math.round(fraction*(max-min)/step)*step).toFixed(4))));
}
function PierSlider({field,value,min,max,step,scale,unit}){
 const [live,setLive]=R.useState(null);
 const cleanup=R.useRef(null);
 R.useEffect(()=>()=>{if(cleanup.current)cleanup.current()},[]);
 const shown=live===null?value:live;
 const pos=100*Math.max(0,Math.min(1,(shown-min)/(max-min)))+"%";
 function start(e){
   if(e.button!==0)return;
   e.preventDefault();e.stopPropagation();
   if(cleanup.current)cleanup.current();
   const rect=e.currentTarget.getBoundingClientRect();
   if(!rect.width)return;
   let last=null;
   function move(ev){
     const next=sliderValue(ev.clientX,rect.left,rect.width,min,max,step);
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
 return h("div",{style:row},
   h("div",{className:"pb5-slider",onMouseDown:start},
     h("div",{className:"pb5-track"},
       h("div",{className:"pb5-fill",style:{width:pos}}),
       h("div",{className:"pb5-knob",style:{left:pos}}))),
   h("div",{className:"pb5-readout"},+(shown*scale).toFixed(2)+" "+unit))
}

const div=(className,...children)=>h("div",{className},...children);
const group=(title,...children)=>div("pb-block",div("pb-heading",title),...children);
const setting=(...items)=>div("pb-setting",...items);
const snaps=[["edge","Границы областей и пирсов"],["objectSide","Стороны объектов"],["road","Края дорог"],["zone","Сетка зонирования"],["right","Прямое направление и углы 90°"],["guides","Направляющие"],["magnet","Первый узел"]];
let locationRem={x:10,y:75};
let dragging=false;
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
 if(!t.ready||!t.active)return null;
 const s=t.style;
 const [closed,edit]=[!!t.selected,t.editing];
 const wrap=(...children)=>h("div",{className:"pb-dock",...hover},...children);
 const mute=(off,...items)=>div(off?"pb-muted":"pb-enabled",...items);
 const flag=(key,title)=>h("button",{className:"pb-setting pb-switchrow",onClick:()=>send(key)},
     caption(key==="park"?"tree":key,title),div("pb-switch"+(s[key]?" pb-on":""),div("pb-ball")));
 const number=(key,title,min,max,step,scale=1,unit="м")=>setting(caption(key,title),
   h(PierSlider,{key,field:key,value:s[key],min,max,step,scale,unit}));
 const label=closed?"Пирс № "+t.selected:edit?"Редактирование пирса":"Новый пирс";
 const money=n=>String(n||0).replace(/\B(?=(\d{3})+(?!\d))/g," ")+" ₡";
 const detail=(key,value)=>div("pb-detail",h("span",null,key),h("strong",null,value));
 const total=s.park&&t.price?money(t.unlimited?0:t.due):money(0);
 const monthly=s.park?t.upkeep:0;
 const pointsOn=edit?t.editNodes:t.drawing!==false;
 if(t.confirming)return h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title",closed||edit?"Удалить пирс"+(closed?" № "+t.selected:"")+"?":"Очистить контур?"),
   div("pb-description",closed||edit?"Настил, опоры, пешеходная зона и вход будут удалены.":"Все точки нового пирса будут удалены."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Удалить","confirm",false,"trash")));
 const meters=cm=>String(cm/100).replace(".",",")+" м";
 const liftStep=t.liftStep||50;
 const liftTitle="Шаг подъёма "+meters(liftStep)+" · нажмите для смены";
 const heading=div("pb-toolbar",div("pb-strip",icon("pier",18),label,div("pb-count","Узлов: "+t.count),
      div("pb-lift",btn("","down",false,"down"),div("pb-level",(t.liftCm>0?"+":"")+meters(t.liftCm||0)),btn("","up",false,"up")),
      h("button",{className:"pb5-button pb-liftstep",title:liftTitle,onClick:()=>send("liftStep"),
        onMouseEnter:()=>setHint("Шаг подъёма · нажмите для смены"),onMouseLeave:()=>setHint("")},
        ...[5,10,25,50,100,200].map((v,i)=>h("div",{key:v,style:{width:"3rem",height:(4+i*3)+"rem",marginRight:"1rem",backgroundColor:v<=liftStep?"#4dc9fa":"#516371"}})),
        div("pb-increment",meters(liftStep)))),
    div("pb-strip pb-hint",hint||(!pointsOn&&!edit&&!t.placing?"Контур закреплён. Включите точки для продолжения.":t.status||"Замкните контур или нажмите Enter")) ,
    div("pb-strip",btn("Сброс стиля","reset",false,"reset"),btn("×","toggle")));
 if(closed)return h("div",{className:"pb-window",style:{left:locationRem.x+"rem",top:locationRem.y+"rem"},
    onMouseEnter:hover.onMouseEnter,onMouseLeave:()=>{if(!dragging)send("out")}},
   h("div",{className:"pb-title",onMouseDown:moveWindow},icon("pier",19),label),
   h("button",{className:"pb-close",onClick:()=>send("toggle")},"×"),
   div("pb-description",
     div("pb-appeal",detail("Привлекательность для туристов",s.park?t.attraction:0)),
     div("pb-identity",h("img",{src:asset("sample"+s.color)}),div("pb-kind",text(s.park?"ПАРК":"ДЕРЕВЯННЫЙ ПИРС","#aabbc7"),names[s.color]+"   ·   "+t.area.toFixed(1)+" м²")),
     detail("Высота настила",t.height.toFixed(2)+" м"),
     detail("Сваи",t.piles||0),detail("Скамейки / табуреты",(t.benches||0)+" / "+((t.seats||0)-(t.benches||0))),
     detail("Перила",s.rail?(t.railTypes.find(x=>x.id===s.railFence)?.label||"Есть"):"Нет"),
     detail("Доски / зазор",Math.round(100*s.width)+" см / "+Math.round(s.gap*100)+" см"),
     s.park&&detail("Досуг",t.leisure),
     detail("Стоимость строительства",money(s.park?t.price:0)),
     detail("Содержание",money(monthly)+"/мес."),
     s.walking?caption("walk",(t.surface||"Пешеходная зона").replace("Walking Area","Пешеходная зона")):btn("Добавить пешеходную зону","surface",false,"walk"),
     s.park&&caption("tree",t.service||"Проверка входа"),
     t.status&&/не удалось|слишком узко|недоступна/i.test(t.status)&&div("pb-warning",t.status)),
   div("pb-footer",btn("Редактировать","edit",true,"edit"),btn("Новый пирс","new",false,"plus"),btn("Удалить","remove",false,"trash")));
 const costs=div("pb-block pb-costs",
   flag("park","Включить парк"),


   s.park?div("pb-rating",
     line(text("Привлекательность"),btn(s.attraction?"Авто":"Авто ✓","attraction:0",!s.attraction)),
     h(PierSlider,{field:"attraction",value:s.attraction||t.attraction||10,min:10,max:40,step:10,scale:1,unit:""})):
     detail("Привлекательность",0),
   detail("Досуг",s.park?t.leisure||0:0),
   s.park&&t.price>0&&div("pb-budget",
     div("pb-meter",...["deckCost","railCost","furnitureCost"].map((k,i)=>h("div",{key:k,style:{width:100*(t[k]||0)/t.price+"%",backgroundColor:["#ffc748","#60bde7","#8cdcab"][i]}}))),
     detail("Настил и опоры",money(t.deckCost)),t.railCost>0&&detail("Перила",money(t.railCost)),t.furnitureCost>0&&detail("Мебель",money(t.furnitureCost))),
   div("pb-bottom",div("pb-total",edit?"Доплата  "+total:total,text("+"+money(monthly)+"/мес.","#92e7bf")),
     s.park&&t.warning?div("pb-note pb-warning",t.warning):div("pb-note",!s.park?"Без парка строительство бесплатно.":t.unlimited?"Неограниченный бюджет.":t.price?"Вход займёт одну клетку у дороги.":"Для расчёта поставьте три точки."),
     div("pb-build",btn(edit?"Отмена":"Назад","back",false,"back"),btn(edit?"Применить":"Построить","finish",true,"check"))));
 const snapItems=snaps.filter(([k])=>!edit||k!=="magnet").map(([key,name])=>h("button",{
   key,title:name,onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint(""),className:"pb5-button"+(t[key]?" pb5-active":""),onClick:()=>send(key)},icon(key,19)));
 const snapButtons=div("pb-snaps",...[0,2,4,6].filter(i=>i<snapItems.length).map(i=>h("div",{key:i,className:"pb-snaprow"},...snapItems.slice(i,i+2))));
 const wood=div("pb-column pb-samples",line(div("pb-heading","Древесина"),text(names[s.color],"#5ad5fc")),
   ...[0,2,4].map(start=>div("pb-samplerow",...names.slice(start,start+2).map((name,index)=>{
      const i=start+index;
      return h("button",{key:name,className:"pb-sample"+(s.color===i?" pb-chosen":""),onClick:()=>send("color:"+i)},
        h("img",{src:asset("sample"+i),className:"pb-timber"}),div("pb-name",s.color===i&&icon("check",15),name))
   }))),flag("variation","Оттенки досок"));
 const deck=div("pb-column pb-deck",div("pb-heading","Настил"),
   number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
   number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см"),
   number("tone","Тон древесины",-50,50,1,1,"%"),
   div("pb-heading pb-supports","Опоры и подкосы"),div("pb-frame",flag("posts","Сваи"),mute(!s.posts,flag("braces","Подкосы"))),mute(!s.posts,number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см")),
   mute(!s.posts||!s.braces,number("braceHeight","Высота подкосов",.5,4.5,.1)));
 const side=div("pb-column pb-side",div("pb-heading","Борт и проход"),
   flag("rail","Перила"),
   mute(!s.rail,div("pb-fences",...t.railTypes.map(item=>h("button",{key:item.id,title:item.label,className:"pb5-button"+(s.railFence===item.id?" pb5-active":""),
     onMouseEnter:()=>setHint(item.label),onMouseLeave:()=>setHint(""),onClick:()=>send("railType:"+item.id)},icon(item.icon||"rail",22))))),
   
   mute(!(s.entries?.length||s.openEntry),number("entryWidth","Ширина входа",1,12,.5)),
   div("pb-gap"),line(div("pb-heading","Мебель"),div("pb-seats",...[[1,"garden03","Деревянная скамейка · GardenBench03"],[4,"garden04","Лавка без спинки · GardenBench04"],[8,"garden01","Скамейка с подлокотниками · GardenBench01"],[2,"stool","Табуреты"]].map(([bit,id,label])=>{
     return h("button",{key:bit,title:label,className:"pb5-button"+((s.seating&bit)?" pb5-active":""),
       onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),onClick:()=>send("seating:"+bit)},icon(id,bit===2?22:27))
   }))),mute(!s.seating,flag("randomSeats","Случайный спавн")),
   mute(!s.seating,number("seatSpacing","Шаг сидений",2.5,15,.5)),
   s.randomSeats&&s.seating!==0&&div("pb-note","Шанс пропустить место — 25 %."));
 const controls=div("pb-block pb-controls",
    line(div("pb-heading",t.area.toFixed(1)+" м²"),h("button",{className:"pb5-button pb-trash",title:edit?"Удалить пирс":"Очистить контур",onClick:()=>send("remove")},icon("trash",17))),
    btn("Точки","nodes",pointsOn&&!t.placing,"nodes"),
    div("pb-step"+(t.grid?"":" pb-step-off"),
       h("button",{className:"pb5-button pb-step-toggle"+(t.grid?" pb5-active":""),title:"Привязка к шагу длины",
          onClick:()=>send("grid"),onMouseEnter:()=>setHint("Нажмите, чтобы "+(t.grid?"отключить":"включить")+" привязку к шагу длины"),onMouseLeave:()=>setHint("")},
          icon("length",19),"Шаг длины",div("pb-entrycount",t.grid?"Вкл":"Выкл")),
       h(PierSlider,{field:"lengthStep",value:t.lengthStep||1,min:1,max:8,step:1,scale:1,unit:"м"})),
    div("pb-gap"),
    btn("Входы","entrance",t.placing,"openEntry",(s.entries?.length|| (s.openEntry?1:0))&&t.count>=3?(s.entries?.length||1):0),
    t.placing&&div("pb-note","ЛКМ по краю — добавить вход. Повторный клик по входу — убрать его."),
    div("pb-space"),div("pb-note",s.park?"Для парка нужна свободная клетка у дороги в 12 м от каждого входа.":"Соедините вход с тротуаром."));
 return wrap(heading,div("pb-body",snapButtons,controls,
   div("pb-block pb-settings",wood,deck,side),costs))
}
export const hasCSS=true;
export default function register(registry){
 registry.append("GameTopLeft",protectedView(Launcher));
 registry.append("Game",protectedView(Panel));
}







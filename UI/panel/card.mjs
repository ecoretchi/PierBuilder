// The card of a built pier.
import {send,div,hover,asset,closeMark,caption,btn,icon} from "./parts.mjs";
import {R} from "./game.mjs";
import {say,h,dec} from "./words.mjs";
import {names} from "./state.mjs";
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
// The title field of the game's own info panel. Outside the game, or if an update moves it, a plain input takes its place.
let titleField;
function gameTitleField(){
 if(titleField!==undefined)return titleField;
 titleField=null;
 try{
  const find=window["cs2/modding"]?.getModule;
  const Field=find?.("game-ui/common/input/text/ellipsis-text-input/ellipsis-text-input.tsx","EllipsisTextInput");
  const theme=find?.("game-ui/game/components/selected-info-panel/shared-components/text-input/text-input.module.scss","classes");
  if(Field&&theme)titleField={Field,theme};
 }catch(error){console.warn("[PierBuilder] title field",error);}
 return titleField;
}
function PierTitle({id,name}){
 const [draft,setDraft]=R.useState(null);
 const own=gameTitleField();
 const props={value:draft??name,maxLength:64,title:say("Переименовать"),onChange:e=>setDraft(e.target.value),
   onBlur:()=>{if(draft!==null&&draft.trim()!==name)send("pierName:"+id+":"+draft.trim());setDraft(null)}};
 return h("div",{className:"pb-titlename",onMouseDown:e=>e.stopPropagation()},own
   ? h(own.Field,{...props,theme:own.theme,disableHint:true})
   : h("input",{...props,type:"text",className:"pb-titleinput",onKeyDown:e=>{e.stopPropagation();if(e.key==="Enter"||e.key==="Escape")e.currentTarget.blur()}}));
}
export function pierCard(p){
 const {s,t,label,money,monthly,deckHeight}=p;
 const comma=dec;
 const known=v=>Number.isFinite(v)&&v>=0;
 const percent=v=>known(v)?v+" %":"—";
 const fact=(name,value)=>div("pb-fact",h("div",null,name),h("div",null,value));
 const head=(name,value,...more)=>div("pb-factsection",div("pb-facthead",h("div",null,name),h("div",null,value)),...more);
 const boards=(s.threeBoards?[s.color,s.color2,s.color3]:s.twoBoards?[s.color,s.color2]:[s.color]).map(i=>names[i]).join(" / ");
 const range=(t.coverage||0)>=1000?comma((t.coverage/1000).toFixed(1))+" км":Math.round(t.coverage||0)+" м";
 const tourists=head("Привлекательность для туристов",s.park?t.attraction||0:0);
 return h("div",{className:"pb-window pb-info",style:{left:locationRem.x+"rem",top:locationRem.y+"rem"},
    onMouseEnter:hover.onMouseEnter,onMouseLeave:()=>{if(!dragging)send("out")}},
   h("div",{className:"pb-title",onMouseDown:moveWindow},s.park&&h("img",{className:"pb-titlepic",src:asset("tree-accent")}),t.nameable?h(PierTitle,{key:t.selected,id:t.selected,name:t.name||say(label)}):label),
   h("button",{className:"pb-close",title:"Закрыть",onClick:()=>send("toggle")},closeMark()),
   div("pb-infobody",
     s.park?[
       div("pb-factsection pb-about",
         h("div",null,"Деревянный настил со скамейками, со входами там, где край выходит к тропинкам."),
         div("pb-benefit",h("img",{src:asset("cardPark")}),"Отдых: "+comma(t.leisure||0)+" · Благополучие: "+comma(t.wellbeing||0)+" · Охват: "+range)),
       head("Содержание",money(monthly)+"/мес."),
       head("Эффективность",percent(t.efficiency)),
       tourists,
       head("Обслуживание",percent(t.maintenance),div("pb-upkeepbar",h("div",{style:{width:(known(t.maintenance)?Math.min(100,t.maintenance):0)+"%"}}))),
       head("Посетители",known(t.visitors)&&known(t.visitorPlaces)?t.visitors+" / "+t.visitorPlaces:"—")
     ]:tourists,
     div("pb-factsection pb-own-facts",
       div("pb-maker",h("img",{src:"coui://ui-mods/images/pierbuilder/pierLogo.png"}),
         h("div",null,div("pb-makerkind","Постройка PierBuilder"),div("pb-makername",boards+" · "+comma(t.area.toFixed(1))+" м²"))),
       fact("Высота настила",deckHeight),
       fact("Сваи",t.piles||0),
       fact("Скамейки / табуреты",(t.benches||0)+" / "+((t.seats||0)-(t.benches||0))),
       fact("Перила",s.rail?(t.railTypes.find(x=>x.id===s.railFence)?.label||"Есть"):"Нет"),
       fact("Доски / зазор",Math.round(100*s.width)+" см / "+Math.round(s.gap*100)+" см"),
       s.park&&fact("Вместимость",t.capacity||0),
       !s.park&&fact("Содержание",money(monthly)+"/мес."),
       s.walking?div("pb-factnote",caption("walk",(t.surface||"Пешеходная зона").replace("Walking Area","Пешеходная зона"))):btn("Добавить пешеходную зону","surface",false,"walk"),
       s.park&&t.service&&div("pb-factnote",caption("tree",t.service)),
       t.status&&/не удалось|слишком узко|недоступна/i.test(t.status)&&div("pb-warning",t.status),
       div("pb-infoacts",btn("Редактировать","edit",true,"editDark"),btn("Новый пирс","new",false,"plus"),
         h("button",{className:"pb5-button pb-infodrop",onClick:()=>send("remove")},icon("trash"),"Удалить")))),
   h("div",{className:"pb-infofoot",onMouseDown:moveWindow},h("button",{className:"pb-focus",title:"Показать на карте",onMouseDown:e=>e.stopPropagation(),onClick:()=>send("focus")},h("img",{src:asset("cardFocus")})),s.park&&h("button",{className:"pb-focus pb-routes"+(t.routes?" pb-routeson":""),title:"Маршруты к пирсу: пешком зелёные, машины голубые, велосипеды жёлтые",onMouseDown:e=>e.stopPropagation(),onClick:()=>send("routes")},h("img",{src:asset(t.routes?"routes-accent":"routes")}))));
}

// The rails, and the mooring posts that a pontoon has instead.
import {say,h} from "./words.mjs";
import {send,icon,div,closeMark,asset,setting,caption} from "./parts.mjs";
import {railLook,railPaint,railMap} from "./railmap.mjs";
import {names} from "./state.mjs";
import {PierSlider} from "./slider.mjs";
import {woodColors} from "./woodmap.mjs";
const railRow=32;
function railQuery(value){return typeof value==="string"?value.trim().toLowerCase():""}
function railMatches(item,query){
 const q=railQuery(query);
 if(!q)return true;
 return say(String(item.label||"")).toLowerCase().includes(q)||String(item.id||"").toLowerCase().includes(q);
}
function customRail(id){return id==="custom"||id==="customBaluster"||id==="customDiagonal"}
function railPicker(types,selected,style,setHint,query,setQuery,offset,setOffset,drag,open,setOpen,onCustom,box,room){
 const prefabs=(types||[]).filter(item=>!customRail(item.id));
 const prefabOn=!customRail(selected);
 const items=prefabs.filter(item=>railMatches(item,query));
 const full=Math.max(railRow,items.length*railRow+4),view=Math.min(room||full,full);
 const max=full-view>1?full-view:0;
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
 const look=railLook(style);
 const part=(key,label,glyph,on)=>h("button",{key,title:label,className:"pb5-button"+(!prefabOn&&on?" pb5-active":""),
   onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),
   onClick:()=>{setOpen(false);onCustom?.();send(key)}},icon(glyph,16));
 const buttons=div("pb-railpick",
   div("pb-rails",
     part("railBar","Средняя перекладина","railMid",look.bar),
     part("railBaluster","Балясины","customBaluster",look.baluster),
     part("railV","V-образные","customDiagonal",look.vee),
     part("railCross","X-образные","railCross",look.cross),
     // While its list is open, the button is a tab of that window: one outline goes around both.
    div("pb-railtab",open&&style&&style.rail&&div("pb-railtabedge",div("pb-edgegap")),h("button",{title:"Перила из префабов",className:"pb5-button pb-railprefab"+(prefabOn?" pb5-active":""),
       onMouseEnter:()=>setHint("Перила из префабов"),onMouseLeave:()=>setHint(""),
       onClick:()=>{if(open){setOpen(false);return}setOpen(true);send("closeTexture");send("railType:"+current)}},icon("railPrefab",16)))));
 const picker=!open?null:div("pb-column pb-side pb-railwin",div("pb-railframe"),
   h("div",{className:"pb-sidehead"},div("pb-heading","Перила"),
     h("button",{className:"pb-close",title:"Закрыть",onClick:()=>setOpen(false)},closeMark())),
   div("pb-railbody",
     h("input",{className:"pb-filter",type:"text",value:typeof query==="string"?query:"",placeholder:"Фильтр",
       onChange:type,onInput:type,
       onMouseDown:e=>{if(e.stopPropagation)e.stopPropagation()},
       onKeyDown:e=>{if(e.stopPropagation)e.stopPropagation()}}),
     h("div",{className:"pb-fencerow",style:{height:full+"rem"}},
       h("div",{className:"pb-fences",ref:box,onWheel:wheel},
         items.length?h("div",{className:"pb-fenceitems",style:{top:(-top)+"rem"}},
           ...items.map(item=>h("button",{key:item.id,title:item.label,className:"pb5-button"+(selected===item.id?" pb5-active":""),
             onMouseEnter:()=>setHint(item.label),onMouseLeave:()=>setHint(""),
             onClick:()=>send("railType:"+item.id)},icon(item.icon||"rail",22),item.label)))
         :div("pb-fenceempty","Ничего не найдено")),
       max>0&&h("div",{className:"pb-fencescroll",title:"Прокрутка",onMouseDown:start},
         h("div",{className:"pb-fencethumb",style:{height:thumb+"%",top:thumbTop+"%"}})))));
 return [buttons,picker];
}
export function railsPart(p){
 const {compact,openSample,t,s,moored,setHint,railFilter,setRailFilter,railScroll,setRailScroll,railDrag,railOpen,setRailOpen,setLoungeOpen,railBox,railRoom,
  number,flag,mute,railTintKey,railTintOpen,setRailTintOpen,railTintBox,coatRow}=p;
 // A click on a part of the custom rails brings their preview into sight: its tab in the compact view, out from under the texture settings in the detailed one.
 const showPreview=()=>{
   if(compact)openSample("Preview");
   else if(t.textureEdit>=2)send("closeTexture");
 };
 const railInk=railPaint(s),ownRails=!moored&&s.rail&&customRail(s.railFence);
 const railPic=ownRails?railMap(s,railInk):"";
 const railView=ownRails?h("div",{className:"pb-railmap","data-color":railInk},railPic&&h("img",{src:railPic,alt:""}),div("pb-styleshade"),div("pb-stylename","Перила")):null;
 const rails=railPicker(t.railTypes,s.railFence,s,setHint,railFilter,setRailFilter,railScroll,setRailScroll,railDrag,railOpen,on=>{setRailOpen(on);if(on)setLoungeOpen(false)},showPreview,railBox,railRoom);
 const railChoice=(t.railTypes||[]).find(item=>item.id===s.railFence);
 const railTint=!!(!moored&&s.rail&&!customRail(s.railFence)&&railChoice&&railChoice.channels);
 const railPalette=railTint&&div("pb-railtint",
   !compact&&div("pb-heading","Цвет перил"),
   h("button",{title:"Как в игре",className:"pb5-button pb-railkeep"+(!s.railColorSet?" pb5-active":""),
     onClick:()=>send("railColor:-1"),onMouseEnter:()=>setHint("Как в игре"),onMouseLeave:()=>setHint("")},
     h("img",{src:asset("crosshair"),style:{width:"14rem",height:"14rem",margin:0}})),
   ...names.map((name,i)=>h("button",{key:"rail"+name,title:"Цвет перил: "+name,
     className:"pb-swatch"+(s.railColorSet&&s.railColor===i?" pb-swatchon":""),
     onClick:()=>send("railColor:"+i),onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint("")},h("img",{src:asset("sample"+i),className:"pb-swatchpic"}))));
 const moorNumber=(key,title,rest,min,max,step)=>compact?number(key,title,min,max,step)
   :setting(caption(key,title),h(PierSlider,{key,field:key,rest,value:s[key],min,max,step,scale:1,unit:"м"}));
 const berthed=!!t.marina?.on;
 const postFlag=()=>h("div",{onMouseEnter:()=>setHint(berthed?"Стойки стоят между судами. Перил у понтона нет":"Столбики вдоль края, к ним привязывают суда. Перил у понтона нет"),onMouseLeave:()=>setHint("")},flag("moorPosts","Швартовые стойки"));
 const pileFlag=()=>h("div",{onMouseEnter:()=>setHint("Высокие сваи у края удерживают понтон на месте"),onMouseLeave:()=>setHint("")},flag("guidePiles","Направляющие сваи"));
 // The places of the boats set the step, so the player has none to choose.
 const postSizes=()=>[...(berthed?[]:[moorNumber("moorStep","Шаг стоек",5,2,10,.5)]),moorNumber("moorHeight","Высота стоек",.6,.3,1.2,.05)];
 const pileSizes=()=>s.guidePiles&&Number.isFinite(s.pileHeight)?[moorNumber("pileHeight","Высота свай",2,.5,4,.1)]:[];
 // The gangway belongs to an entrance, its colour to the pontoon.
 const gangRow=()=>coatRow("gangColor","Перила трапа","rail");
 // In the compact view the sizes stand in the line of their switch.
 const moorPart=()=>compact?[coatRow("moorColor","Швартовые стойки","moorPosts",postFlag(),mute(!s.moorPosts,...postSizes())),coatRow("pileColor","Направляющие сваи","guidePiles",pileFlag(),...pileSizes()),gangRow()]
   :[coatRow("moorColor","Швартовые стойки","moorPosts",postFlag()),mute(!s.moorPosts,...postSizes(),berthed&&div("pb-note","Стойки стоят между судами")),coatRow("pileColor","Направляющие сваи","guidePiles",pileFlag()),...pileSizes(),gangRow()];
 const railPart=moored?moorPart():[
   // Only custom rails have a preview, so the switch shows it when it turns those on.
   compact&&railTint&&railTintOpen?h("div",{ref:railTintBox,className:"pb-railhead pb-railtinting"},railPalette,
     h("button",{title:"Готово",className:"pb5-button pb-boardok",onClick:()=>setRailTintOpen(false)},icon("check",12)))
   :div("pb-railhead",flag("rail","Перила",()=>{if(!s.rail&&customRail(s.railFence))showPreview()}),
     compact&&railTint&&h("button",{ref:railTintKey,title:"Цвет перил",className:"pb5-button pb-railtintbtn",
       onClick:()=>setRailTintOpen(!railTintOpen),onMouseEnter:()=>setHint("Цвет перил"),onMouseLeave:()=>setHint("")},
       // Four woods stand for the palette until a color is chosen, then the button shows that color.
       s.railColorSet?h("img",{src:asset("sample"+Math.max(0,Math.min(names.length-1,s.railColor||0))),className:"pb-swatchpic"})
         :div("pb-woodquad",...[0,6,3,5].map(i=>h("div",{key:i,style:{backgroundColor:"#"+woodColors[i].toString(16).padStart(6,"0")}})))),
     mute(!s.rail,rails[0])),
   customRail(s.railFence)&&mute(!s.rail,compact?div("pb-compactrow pb-widerow",number("railHeight","Высота перил",.5,1.6,.05),railLook(s).baluster?number("railPostStep","Шаг стоек",.8,3,.1):number("railStep","Шаг стоек",.8,3,.1),railLook(s).baluster?number("railStep","Шаг штакет",.20,.50,.05,100,"см"):null):[number("railHeight","Высота перил",.5,1.6,.05),railLook(s).baluster?number("railPostStep","Шаг стоек",.8,3,.1):number("railStep","Шаг стоек",.8,3,.1),railLook(s).baluster?number("railStep","Шаг штакет",.20,.50,.05,100,"см"):null]),
   !compact&&railPalette];
 return {railView,rails,railPart};
}

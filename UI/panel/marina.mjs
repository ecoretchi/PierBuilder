// The boats at the pier.
import {R} from "./game.mjs";
import {h,say,dec} from "./words.mjs";
import {asset,div,send,icon,caption,setting} from "./parts.mjs";
import {marinaNotes,berthBlocks,moorSides,boatSizes} from "./marinadata.mjs";
import {PierSlider} from "./slider.mjs";
import {TabScroll} from "./scroll.mjs";
// A thumbnail that is absent or does not load gives way to the common boat glyph.
function BoatPic({src,glyph="boat"}){
 const [failed,setFailed]=R.useState(false);
 const real=!!src&&!failed;
 return h("img",{src:real?src:asset(glyph),alt:"",className:"pb-boatpic"+(real?"":" pb-boatglyph"),onError:()=>{if(real)setFailed(true)}});
}
export function marinaSection(p){
 const {marina,setHint,floats,compact,boatSize,setBoatSize,cycle,section}=p;
 // What the marina comes to stands with the totals, and under its own settings while the boats take their column.
 // The compact view has no totals and keeps only the warnings.
 const marinaWarnings=()=>marina&&marina.on?marina.notes.map(item=>h("div",{key:item.id,className:"pb-note pb-warning"},marinaNotes[item.id](item.count))):[];
 const berths=()=>{
   const m=marina;
   if(!m||!m.on)return [];
   const total=(title,name,value)=>h("div",{className:"pb-berth",title,onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},h("strong",null,String(value)),h("span",null,name));
   return [div("pb-heading pb-berthhead","Места у пирса"),
     div("pb-berths",total("Сколько судов помещается у пирса","мест",m.capacity),
       total("Сколько мест занято при этой заполненности","заполнено",m.filled),
       total("У скольких занятых мест модель судна доступна","видно",m.visible)),
     m.blocked.length>0&&div("pb-note","Закрыто мест "+m.blocked.reduce((sum,item)=>sum+item.count,0)+" из "+m.places+": "+m.blocked.map(item=>say(berthBlocks[item.id])+" — "+item.count).join(", ")+"."),
     ...marinaWarnings()];
 };
 // In the detailed view the cards go to the third column.
 let fleetCards=[],boatSwitch=null;
 const marinaBody=()=>{
   const m=marina;
   // Every command names the contour it was made for. The game drops it once another one is chosen.
   const to="marina:@"+encodeURIComponent(m.selected)+":";
   const pick=(command,title,on,label,glyph,off)=>h("button",{key:command,title,className:"pb5-button"+(on?" pb5-active":"")+(off?" pb-muted":""),
     onClick:()=>{if(!off)send(to+command)},onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},glyph&&icon(glyph,16),label);
   const turn=(command,title,on,glyph,mini)=>h("button",{className:"pb-setting pb-switchrow"+(mini?" pb-turnmini":""),title,onClick:()=>send(to+command),
    ...(mini?{onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")}:{})},
     mini?icon(glyph,16):caption(glyph,title),div("pb-switch"+(on?" pb-on":""),div("pb-ball")));
   const metres=v=>Number.isFinite(v)?dec(Math.round(v*10)/10)+" м":"?";
   // The compact view has the switch, name and all, in the line of the heading.
   const onSwitch=turn("on","Суда у пирса",m.on,"boat");
   if(compact)boatSwitch=div("pb-headswitch",onSwitch);
   const head=compact?[]:[onSwitch];
   if(!m.on)return [...head,div("pb-note",(floats?"Понтон":"Пирс")+" без судов. Выбор судов и настройки сохраняются.")];
   const sideHint="Лево и право — по ходу от начала пирса к концу";
   const sides=moorSides.map(([id,name,glyph])=>pick("side:"+id,name+" · "+sideHint,m.side===id,compact?null:id==="both"?"Обе":name,glyph));
   const lies=[["end","Торцом",false],["along","Вдоль",true]].map(([id,name,along])=>
     pick("lie:"+id,name+" к пирсу",m.alongside===along,compact?null:name,along?"lieAlong":"lieEnd"));
   // The name of a size only filters the cards, a second click shows them all. The box beside it picks the whole size.
   const sized=id=>m.sizes.find(item=>item.id===id)||{},shownSize=sized(boatSize).count?boatSize:"";
   const hinted=words=>({title:words,onMouseEnter:()=>setHint(words),onMouseLeave:()=>setHint("")});
   const sizes=boatSizes.map(([id,name,range,glyph])=>{
     const size=sized(id),all=size.count||0,on=size.picked||0,whole=all>0&&on===all,lit=shownSize===id;
     return div("pb-boatsize-key"+(lit?" pb-boatsize-on":"")+(all?"":" pb-muted"),
       h("button",{className:"pb-sizetick"+(whole?" pb-ticked":""),onClick:()=>{if(all)send(to+"size:"+id)},...hinted((whole?"Снять выбор":"Выбрать все")+" · "+name+" · "+range)},
         div("pb-tickbox",whole?icon("check",12):on>0&&div("pb-tickpart"))),
       h("button",{className:"pb-sizeshow",onClick:()=>{if(all)setBoatSize(lit?"":id)},...hinted(name+" · "+range+(all?" · выбрано "+on+" из "+all:" · таких моделей нет"))},
         icon(glyph,16),!compact&&say(name)+" "+on+"/"+all));
   });
   // The compact cards carry no words: the picture tells the size, the hint tells the rest.
  const cards=m.boats.filter(boat=>!shownSize||boat.size===shownSize).map(boat=>{
     const state=boat.state==="missing"?"нет в игре":boat.state==="changed"?"размеры изменились":"";
     const named=String(boat.name||"").replace(/\s*\(floating\)/i,"");
     const title=[named,metres(boat.length)+" × "+metres(boat.width),
       boat.draft>=0?"осадка "+metres(boat.draft):"осадка неизвестна",state,!boat.icon&&"без миниатюры"].filter(Boolean).join(" · ");
     return h("button",{key:boat.key,title,className:"pb-boat"+(boat.picked?" pb-boaton":"")+(boat.state==="missing"?" pb-boatgone":"")+(compact?" pb-boatmini"+(boat.state==="changed"?" pb-boatchanged":""):""),
       onClick:()=>send(to+"type:"+boat.key),onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},
       h(BoatPic,{key:boat.icon||"none",src:boat.icon,glyph:compact?boatSizes.find(([id])=>id===boat.size)?.[3]:undefined}),!compact&&div("pb-boatname",named),!compact&&div("pb-boatsize"+(state?" pb-boatstate":""),state||metres(boat.length)));
   });
   const level=(field,title,glyph,value,max,step,steps,unit)=>compact
     ?cycle(to+field,title,glyph,value,steps,1,unit)
     :setting(caption(glyph,title),h(PierSlider,{key:m.selected+field,field:to+field,rest:field==="fill"?75:3,value,min:0,max,step,scale:1,unit}));
   const levels=[level("fill","Заполненность","berthFill",m.fill,100,5,[0,25,50,75,100],"%"),
     level("interval","Интервал","berthGap",m.interval,10,.5,[0,1,2,3,5,8,10],"м")];
   fleetCards=cards;
   return [...head,
     div("pb-marinarow"+(compact?" pb-marinatight":""),...(m.around?[]:[...sides,h("div",{className:"pb-marinagap"})]),...lies,
     ...(compact?[h("div",{className:"pb-marinagap"}),...sizes]:[])),
   !compact&&div("pb-marinarow pb-boatsizes",...sizes),
     compact&&cards.length>0&&div("pb-boats pb-boatsmini",...cards),
     ...(compact?[div("pb-compactrow pb-marinalevels",...levels,turn("random","Случайный выбор судов",m.random,"randomShades",true))]:levels),
     !compact&&turn("random","Случайный выбор судов",m.random,"randomShades"),
     ...(!compact&&cards.length>0?berths():[])];
 };
 const marinaRows=marina?marinaBody():[];
 const marinaPart=marina?section(3,"Марина","boat",boatSwitch,compact?"":"pb-supports",...marinaRows,...(compact?marinaWarnings():[])):null;
 const fleet=compact||!fleetCards.length?null:div("pb-column pb-side pb-fleet",h(TabScroll,{key:marina.selected+boatSize},div("pb-boats",...fleetCards)));
 return {berths,marinaPart,fleet};
}

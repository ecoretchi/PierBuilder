// Benches, sun loungers and parasols.
import {h} from "./words.mjs";
import {icon,div,send,line,caption,asset,closeMark,setting} from "./parts.mjs";
import {PierSlider} from "./slider.mjs";
import {loungeMap} from "./loungemap.mjs";
export function furniturePart(p){
 const {floats,s,t,setHint,loungeOpen,setLoungeOpen,setRailOpen,setDeckFold,deckFold,compact,mute,flag,number,cycle,compactSteps}=p;
 // A pontoon has sun loungers along its middle in place of the benches at the edge, once the game sends them.
 // A pier has them beside its benches, in a section of their own, once the game says that it can put them there.
 const lounging=floats&&Number.isFinite(s.loungers);
 const pierLounging=!floats&&!!t.pierFurniture&&Number.isFinite(s.loungers);
 const loungeTile=(title,glyph,on,act)=>h("button",{key:title,title,className:"pb5-button"+(on?" pb5-active":""),
   onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint(""),onClick:act},icon(glyph,20));
 // The tab of the second column that has the loungers. The window belongs to it: it opens together with the tab and is never seen beside another one.
 // The compact view has no such tabs, and there the window covers the furniture, so it opens by its key alone.
 const view=compact?"compact":"detailed",loungeTab=lounging?2:pierLounging?4:-1;
 const loungeShown=(loungeOpen===true||loungeOpen===view)&&loungeTab>0&&(compact||deckFold===loungeTab)&&s.loungers>0;
 const openLounge=()=>{if(t.textureEdit>=2)send("closeTexture");setRailOpen(false);setLoungeOpen(view)};
 // Another tab closes the window of the one before it.
 const openSection=id=>{
   if(t.textureEdit>=2)send("closeTexture");
   setRailOpen(false);setLoungeOpen(id===loungeTab?view:false);setDeckFold(id);
 };
 const layoutTiles=()=>div("pb-seats",...[[0,"Линия","loungeRow"],[2,"Шахматный порядок","loungeCheck"]].map(([id,title,glyph])=>{
   const on=(s.loungerLayout===2?2:0)===id;
   return loungeTile(title,glyph,on,()=>{if(!on)send("loungerLayout:"+id)});
 }));
 // The key of the window. While the window is open, one outline goes around both, as with the list of prefab rails.
 const loungeKey=()=>div("pb-railtab",loungeShown&&!compact&&div("pb-railtabedge",div("pb-edgegap")),
   loungeTile("Настройки расстановки","gear",loungeShown,()=>loungeShown?setLoungeOpen(false):openLounge()));
 const parasolTiles=()=>div("pb-seats",...[1,2,4].map((bit,i)=>loungeTile("Зонт 0"+(i+1),"parasol"+(i+1),!!(s.parasolKinds&bit),()=>send("parasols:"+bit))));
 const loungePart=()=>{
   return [
     line(div("pb-heading","Шезлонги"),div("pb-seats",...[[1,"С подлокотниками · DeckChair01"],[2,"Складной · DeckChair02"],[4,"С подушкой · DeckChair03"]]
       .map(([bit,title],i)=>loungeTile(title,"lounger"+(i+1),!!(s.loungers&bit),()=>send("loungers:"+bit))))),
     mute(!s.loungers,...(compact?[div("pb-compactrow pb-loungerow",div("pb-loungekeys",layoutTiles(),loungeKey()),parasolTiles())]
       :[div("pb-loungetab",line(caption("loungeRow","Расстановка"),div("pb-loungekeys",layoutTiles(),loungeKey()))),
         line(caption("parasols","Зонты"),parasolTiles())]))];
 };
 const loungeSet=(key,glyph,title,tip,rest,min,max,step,unit,low,keys)=>h("div",{className:"pb-setting",onMouseEnter:()=>setHint(tip),onMouseLeave:()=>setHint("")},
   keys?div("pb-finehead",caption(glyph,title),keys):caption(glyph,title),h(PierSlider,{key,field:key,rest,low,value:Math.max(min,s[key]||0),min,max,step,scale:1,unit}));
 const loungeWindow=!loungeShown?null:div("pb-column pb-side pb-texturewin pb-loungewin",div("pb-railframe"),
   h("div",{className:"pb-sidehead"},div("pb-heading","Расстановка шезлонгов"),
     h("div",{className:"pb-sideacts"},compact&&layoutTiles(),
       h("button",{className:"pb-close",title:"Сбросить расстановку",onClick:()=>send("loungerReset")},h("img",{src:asset("reset"),alt:""})),
       h("button",{className:"pb-close",title:"Закрыть",onClick:()=>setLoungeOpen(false)},closeMark()))),
   div("pb-texturegrid",
     loungeSet("loungerRows","loungerRows","Ряды","Сколько рядов поставить. Лишние, которым не хватает места, не ставятся",1,1,20,1,""),
     loungeSet("loungerStep","loungerStep","Плотность","Расстояние между соседними шезлонгами: чем меньше, тем теснее",2.5,1.25,6,.25,"м"),
     loungeSet("loungerGap","loungerGap","Между рядами","Проход между рядами. Авто — ряды от края до края",0,0,8,.25,"м","авто"),
     loungeSet("loungerTurn","loungerTurn","Угол","Поворот рядов: куда смотрят шезлонги",0,0,355,5,"°",null,div("pb-finekeys",...[["−",-1,"Повернуть на 1° против часовой стрелки"],["+",1,"Повернуть на 1° по часовой стрелке"]].map(([label,way,title])=>
       h("button",{key:label,title,className:"pb5-button",onClick:()=>send("loungerTurn:"+((s.loungerTurn||0)+way+360)%360),onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("Поворот рядов: куда смотрят шезлонги")},label)))),
     loungeSet("loungerNoise","textureNoise","Шум поворота","Насколько неровно повёрнуты шезлонги",0,0,10,1,""),
     loungeSet("loungerShift","loungerShift","Шум смещения","Насколько шезлонги сдвинуты со своих мест",0,0,10,1,"")),
   // Rows from edge to edge begin at both of them, so there is nothing to choose.
   div("pb-loungestart"+(s.loungerRows>1&&!s.loungerGap?" pb-muted":""),...[[0,"От центра","Ряды стоят посередине настила"],[1,"От края","Ряды начинаются от края, на который смотрят шезлонги. Другой край выбирает «Угол»"]].map(([id,title,tip])=>
     h("button",{key:id,title,className:"pb5-button"+(!!s.loungerEdge===!!id?" pb5-active":""),onClick:()=>send("loungerEdge:"+id),onMouseEnter:()=>setHint(tip),onMouseLeave:()=>setHint("")},title))),
   loungeMap(s,!!t.walkway));
 // Like the turn of the boards: one icon, lit while the seats stand on the other side.
 const seatSwapName="Скамейки на другую сторону, если помещаются только с одной";
 const seatSwap=h("button",{key:"swap",title:seatSwapName,className:"pb5-button pb-seatswap"+(s.seatSwap?" pb5-active":"")+(s.seating?"":" pb-muted"),
   onMouseEnter:()=>setHint(seatSwapName),onMouseLeave:()=>setHint(""),onClick:()=>{if(s.seating)send("seatSwap")}},icon("seatSwap",18));
 // The compact view has the random choice as a key beside it, the detailed one as a switch with its name.
 const seatRandom=compact&&h("button",{key:"random",title:"Случайный спавн",className:"pb5-button"+(s.randomSeats?" pb5-active":"")+(s.seating?"":" pb-muted"),
   onMouseEnter:()=>setHint("Случайный спавн"),onMouseLeave:()=>setHint(""),onClick:()=>{if(s.seating)send("randomSeats")}},icon("randomSeats",18));
 const seatPart=lounging?loungePart():[
   line(div("pb-heading","Скамейки"),div("pb-seats",seatRandom,seatSwap,...[[1,"garden03","Деревянная скамейка · GardenBench03"],[4,"garden04","Лавка без спинки · GardenBench04"],[8,"garden01","Скамейка с подлокотниками · GardenBench01"],[2,"stool","Табуреты"]].map(([bit,id,label])=>{
     return h("button",{key:bit,title:label,className:"pb5-button"+((s.seating&bit)?" pb5-active":""),
       onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),onClick:()=>send("seating:"+bit)},icon(id,bit===2?16:20))
   }))),!compact&&mute(!s.seating,flag("randomSeats","Случайный спавн")),
   mute(!s.seating,compact?div("pb-compactrow pb-widerow",number("seatSpacing","Шаг сидений",2.5,15,.5),s.randomSeats&&cycle("skipChance","Шанс пропуска","skipChance",s.skipChance??25,compactSteps.skipChance,1,"%")):number("seatSpacing","Шаг сидений",2.5,15,.5)),
   !compact&&mute(!s.seating||!s.randomSeats,setting(caption("skipChance","Шанс пропуска"),
     h(PierSlider,{key:"skipChance",field:"skipChance",value:s.skipChance??25,min:0,max:100,step:5,scale:1,unit:"%"})))];
 return {openSection,pierLounging,loungePart,loungeWindow,seatPart};
}

// The entrances.
import {dec,h} from "./words.mjs";
import {div,send,icon,text,asset} from "./parts.mjs";
import {PierSlider} from "./slider.mjs";
export function doorsPart(p){
 const {setHint,t}=p;
 // The entrances of the chosen contour. Their settings open under the pictures and change this one entrance alone.
 const doorKinds={stairs:["Ступени","doorStairs"],ramp:["Пандус","doorRamp"],ladder:["Вертикальная лестница","doorLadder"],flat:["Ровный проход","doorFlat"],none:["Перехода нет","doorNone"]};
 const doorRise=v=>dec(Math.round(v*10)/10)+" м";
 const doorFact=item=>{
   const known=item.kind!=="none"&&doorKinds[item.kind];
   return (known||doorKinds.none)[0]+(known&&item.rise>.15?" · перепад "+doorRise(item.rise):"");
 };
 // The reason belongs to the hint over the panel. The settings show the fact alone, unless the ladder asked for is not there.
 const doorNote=item=>doorFact(item)+(item.note?" · "+item.note.charAt(0).toLowerCase()+item.note.slice(1):"");
 const doorWays=["Авто","Ступени","Пандус","Лестница"];
 const doorTip=words=>({onMouseEnter:()=>setHint(words),onMouseLeave:()=>setHint("")});
 const openDoors=(t.doors||[]).map((item,i)=>item.on?i:-1).filter(i=>i>=0);
 const doorSettings=()=>{
   const i=openDoors[0],item=t.doors[i],many=openDoors.length>1,own=openDoors.map(k=>t.doors[k]);
   const who=(many?"Входы ":"Вход ")+openDoors.map(k=>k+1).join(", "),where=many?" у выбранных входов":" у этого входа";
   const sameWay=own.every(d=>d.way===item.way),sameWidth=own.every(d=>d.width===item.width);
   const railed=own.filter(d=>d.railable).every(d=>d.railed);
   const movable=openDoors.find(k=>t.doors[k].movable)??-1;
   return div("pb-doorset",
     h("div",{className:"pb-doorline",...doorTip(many?who+" · настройка идёт на все выбранные":who+" · "+doorNote(item))},h("strong",null,who),div("pb-doornote",many?(sameWidth?"":"ширина разная"):item.missed?item.note:doorFact(item))),
     div("pb-doorline",...doorWays.map((name,way)=>h("button",{key:way,title:who+": "+name.toLowerCase(),className:"pb5-button pb-doorpick"+(sameWay&&item.way===way?" pb5-active":""),
       onClick:()=>send("doorWay:"+i+":"+way),...doorTip(way===0?"Авто"+where+": до 1,8 м ступени, выше пандус, к понтону трап":way===1?"Ступени"+where:way===2?"Пандус"+where+". Где он не помещается, станет круче, до 25°, а если и так тесно — ступени":"Вертикальная лестница"+where+", жители по ней не ходят")},icon(["auto","stairs","ramp","ladder"][way],25))),
       // Nothing to put rails on, no tick.
       own.some(d=>d.railable)&&div("pb-doorspace"),
       own.some(d=>d.railable)&&h("button",{className:"pb-tick"+(railed?" pb-ticked":""),title:who+": перила",onClick:()=>send("doorRail:"+i+":"+(railed?0:1)),
         ...doorTip(railed?"Убрать перила с перехода"+where:"Поставить перила на ступени, пандус или мостик"+where)},div("pb-tickbox",railed&&icon("check",12)),"Перила")),
     // Nothing leads out of it: the reason stands right here.
     item.kind==="none"&&item.note&&div("pb-doorline pb-caution",item.note),
     div("pb-doorline pb-doorwidth",text("Ширина"),h(PierSlider,{key:"doorWidth"+i,field:"doorWidth:"+i,rest:4,value:item.width,min:1,max:12,step:.5,scale:1,unit:"м"})),
     // Only between two contours, where the climb can lie on either of them.
     movable>=0&&h("div",{className:"pb-doorline pb-doorwidth pb-doorshift",...doorTip("0 % — переход на своём контуре, 100 % — на соседнем")},text("Смещение"),
       h(PierSlider,{key:"doorShift"+i,field:"doorShift:"+i,rest:0,value:t.doors[movable].shift,min:0,max:100,step:10,scale:1,unit:"%"}),
       h("button",{className:"pb5-button pb-shiftauto"+(own.some(d=>d.movable&&d.shifted)?"":" pb5-active"),title:who+": место перехода выбирает мод",onClick:()=>send("doorShift:"+i+":-1"),
         ...doorTip("Мод сам выбирает место: сначала верхний настил, потом нижний")},"Авто")),
     // A gangway to a pontoon has no angle of its own.
     own.some(d=>d.way===2&&d.angle>0)&&h("div",{className:"pb-doorline pb-doorwidth pb-doorangle",...doorTip("Угол пандуса"+where+". Если пандус не помещается, мод сделает его круче, но не больше 25°")},text("Угол пандуса"),h(PierSlider,{key:"doorAngle"+i,field:"doorAngle:"+i,rest:11,value:(own.find(d=>d.way===2&&d.angle>0)).angle,min:5,max:25,step:1,scale:1,unit:"°"})),
     // Only where a ladder stands or is asked for.
     item.length>0&&own.some(d=>d.way===3||d.kind==="ladder")&&h("div",{className:"pb-doorline pb-doorwidth pb-doorladder",...doorTip("Наибольшая длина лестницы"+where+". Если до низа дальше, она висит в воздухе")},text("Длина до"),h(PierSlider,{key:"doorLadder"+i,field:"doorLadder:"+i,rest:2.5,value:item.length,min:1,max:10,step:.5,scale:1,unit:"м"})));
 };
 const doorsMany=h("button",{className:"pb-tick"+(t.doorsMany?" pb-ticked":""),title:"Выбирать несколько входов",
   ...doorTip(t.doorsMany?"Клики добавляют входы к выбранным, настройка идёт на все":"Включите, чтобы выбрать несколько входов и настроить их вместе"),
   onClick:e=>{e?.stopPropagation?.();send("doorsMany")}},div("pb-tickbox",t.doorsMany&&icon("check",12)),"Несколько");
 const doors=t.doors&&[div("pb-contours pb-doors",
   ...t.doors.map((item,i)=>h("div",{key:i,className:"pb-contourwrap"},
     h("button",{className:"pb-contour pb-door"+(item.on?" pb-dooron":""),title:"Вход "+(i+1),onClick:()=>send("door:"+i),...doorTip("Вход "+(i+1)+" · "+doorNote(item))},
       h("img",{className:"pb-dooricon",src:asset((doorKinds[item.kind]||doorKinds.none)[1])}),div("pb-stylename",String(i+1))),
     h("button",{className:"pb-contourtrash pb-doortrash",title:"Удалить вход "+(i+1),...doorTip("Удалить вход "+(i+1)),
       onClick:()=>{setHint("");send("removeDoor:"+i)}},icon("trash",14)))),
   h("div",{key:"add",className:"pb-contourwrap"},h("button",{className:"pb-contour pb-contouradd"+(t.placing?" pb-contouradding":""),title:t.placing?"Закончить расстановку входов":"Новый вход",
     ...doorTip(t.placing?"Закончить расстановку входов":"Поставить вход: щёлкните по краю пирса"),onClick:()=>send("addDoor")},"+"))),
   openDoors.length>0&&doorSettings()];
 return {doorsMany,doors};
}

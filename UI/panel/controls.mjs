// The left block: snapping, the modes, the widths of walkways and entrances.
import {h} from "./words.mjs";
import {send,icon,div,line,btn,text,caption} from "./parts.mjs";
import {PierSlider} from "./slider.mjs";
const snaps=[["edge","Границы областей и пирсов"],["objectSide","Стороны объектов"],["road","Края дорог"],["zone","Сетка зонирования"],["right","Прямое направление и углы 90°"],["guides","Направляющие"],["angle45","Направляющие 45°"],["magnet","Первый узел"]];
export function controlsPart(p){
 const {t,edit,setHint,s,compact,pointsOn,cycle,compactSteps,stepBars}=p;
 const lengthStep=Math.max(1,Math.min(6,t.lengthStep||1));
 const lengthTitle="Шаг длины "+lengthStep+" м · нажмите для смены";
 const snapItems=snaps.filter(([k])=>!edit||k!=="magnet").map(([key,name])=>h("button",{
   key,title:name,onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint(""),className:"pb5-button"+(t[key]?" pb5-active":""),onClick:()=>send(key)},icon(key,19)));
 const snapButtons=div("pb-snaps",...[0,2,4,6].filter(i=>i<snapItems.length).map(i=>h("div",{key:i,className:"pb-snaprow"},...snapItems.slice(i,i+2))));
 // How the next entrance leads down or up. Those that stand are changed in the first column.
 const climbs=[["Авто","Для новых входов: мод выбирает сам, до 1,8 м ступени, выше пандус, к понтону трап","auto","Авто"],["Ступени","Для новых входов: ступени","stairs","Ступени"],["Пандус","Для новых входов: пандус, а где он не помещается — ступени","ramp","Пандус"],["Лестница","Для новых входов: вертикальная лестница, жители по ней не ходят","ladder","Лестница"]];
 const climb=climbs[s.climb]?s.climb:0;
 const climbHint=i=>({onMouseEnter:()=>setHint(climbs[i][1]),onMouseLeave:()=>setHint("")});
 const climbRow=compact
   ? h("button",{className:"pb5-button pb-liftstep pb-compactstep",title:"Переход у новых входов: "+climbs[climb][0].toLowerCase()+" · нажмите для смены",onClick:()=>send("climb:"+(climb+1)%climbs.length),...climbHint(climb)},
       icon(climbs[climb][2],16),div("pb-increment",climbs[climb][3]))
   : div("pb-kinds pb-climbs",...climbs.map(([name],i)=>
       h("button",{key:i,title:"Переход у новых входов: "+name.toLowerCase(),className:"pb5-button"+(climb===i?" pb5-active":""),onClick:()=>send("climb:"+i),...climbHint(i)},icon(climbs[i][2],25))));
 // For the next contour. Those that stand have their own, in the first column.
 const nextWalk=t.walkWidth>0?t.walkWidth:s.walkWidth;
 const controls=div("pb-block pb-controls",
    line(div("pb-heading",t.area.toFixed(1)+" м²"),h("button",{className:"pb5-button pb-trash",title:edit?"Удалить пирс":"Очистить контур",onClick:()=>send("remove")},icon("trash",17))),
    btn("Точки","nodes",pointsOn&&!t.placing&&!t.pathMode,"nodes"),
    btn("Дорожка","path",!!t.pathMode&&!t.placing,"walkway"),
    btn("Входы","entrance",t.placing,"openEntry",(s.entries?.length|| (s.openEntry?1:0))&&t.count>=3?(s.entries?.length||1):0),
    t.pathMode&&!t.placing&&(compact?div("pb-compactrow",cycle("pathWidth","Ширина дорожки","walkway",t.pathWidth||2.4,compactSteps.pathWidth,1,"м")):div("pb-pathwidth",text("Ширина"),h(PierSlider,{field:"pathWidth",value:t.pathWidth||2.4,min:1,max:14,step:.1,scale:1,unit:"м"}))),
    t.placing&&div("pb-note","Край — новый вход, вход — настройки, ПКМ — убрать."),
    div("pb-step"+(t.grid?"":" pb-step-off"),
       h("button",{className:"pb5-button pb-step-toggle"+(t.grid?" pb5-active":""),title:"Привязка к шагу длины",
          onClick:()=>send("grid"),onMouseEnter:()=>setHint("Нажмите, чтобы "+(t.grid?"отключить":"включить")+" привязку к шагу длины"),onMouseLeave:()=>setHint("")},
          icon("length",19),"Шаг длины"),
       h("button",{className:"pb5-button pb-liftstep pb-lengthstep",title:lengthTitle,onClick:()=>send("lengthStep:"+(lengthStep>=6?1:lengthStep+1)),
          onMouseEnter:()=>setHint("Шаг длины · нажмите для смены"),onMouseLeave:()=>setHint("")},
          ...stepBars(lengthStep,[1,2,3,4,5,6]),
          div("pb-increment",lengthStep+" м"))),
    h("div",{className:"pb-zones",onMouseEnter:()=>setHint("Зелёная линия показывает проход и парковую зону. По краю проход остаётся всегда."),onMouseLeave:()=>setHint("")},
      ...(compact?[div("pb-compactrow",
        cycle("walkWidth","Ширина прохода","walk",nextWalk,compactSteps.walkWidth,1,"м"),
        cycle("entryWidth","Ширина входа","entryWidth",s.entryWidth,compactSteps.entryWidth,1,"м")),
        div("pb-compactrow",climbRow)]:
      [h("div",{onMouseEnter:()=>setHint("Ширина прохода у новых контуров и дорожек. У готового она меняется в «Понтоны и контуры»"),onMouseLeave:()=>setHint("Зелёная линия показывает проход и парковую зону. По краю проход остаётся всегда.")},caption("walk","Ширина прохода"),h(PierSlider,{field:"walkWidth",value:nextWalk,min:1,max:10,step:.5,scale:1,unit:"м"})),
        h("div",{onMouseEnter:()=>setHint("Ширина новых входов. Готовые входы настраиваются в «Входы»"),onMouseLeave:()=>setHint("Зелёная линия показывает проход и парковую зону. По краю проход остаётся всегда.")},caption("entryWidth","Ширина входа"),h(PierSlider,{field:"entryWidth",value:s.entryWidth,min:1,max:12,step:.5,scale:1,unit:"м"})),climbRow])));
 return {snapButtons,controls};
}

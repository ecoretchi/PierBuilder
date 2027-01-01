// The right block: the park, its rating and the price.
import {dec,h} from "./words.mjs";
import {text,div,send,btn} from "./parts.mjs";
import {PierSlider,tileSteps} from "./slider.mjs";
export function parkPart(p){
 const {t,s,setTip,tip,cycle,compactSteps,detail,money,edit,total,monthly}=p;
 const reach=m=>(m||0)>=1000?dec(((m||0)/1000).toFixed(1))+" км":Math.round(m||0)+" м";
 const num=v=>dec(v??0);
 const span=(min,max,value,fallbackMin,fallbackMax)=>[Math.min(fallbackMin,min||fallbackMin,value||fallbackMin),Math.max(fallbackMax,max||fallbackMax,value||fallbackMax)];
 const tourism=span(t.attractionMin,t.attractionMax,t.attraction,1,Math.max(1,t.attractionSuggested||t.attraction||1));
 const leisure=span(t.leisureMin,t.leisureMax,t.leisure,1,Math.max(1,t.leisureSuggested||t.leisure||1));
 const wellbeing=span(t.wellbeingMin,t.wellbeingMax,t.wellbeing,1,Math.max(1,t.wellbeingSuggested||t.wellbeing||1));
 const coverage=span(t.coverageMin,t.coverageMax,t.coverage,250,Math.max(250,t.coverageSuggested||t.coverage||250));
 const capacity=span(t.capacityMin,t.capacityMax,t.capacity,100,Math.max(100,t.capacitySuggested||t.capacity||100));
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
 const parkCardCompact=false;
 const stat=(key,label,value,shown,field,min,max,step,mark,locked)=>h("div",{className:"pb-stat"+(key==="tourism"?" pb-rating":""),
   onMouseEnter:()=>s.park&&setTip(key),onMouseLeave:()=>setTip("")},
   tip===key&&s.park&&h("div",{className:"pb-tip"},h("strong",null,tips[key].title),h("div",null,tips[key].body)),
   h("div",{className:"pb-statrow"},
     ...(parkCardCompact&&!locked?[cycle(field,label,field,value,statSteps(min,max,step,mark),1,"",shown)]:[text(label),h(PierSlider,{field,value,min,max,step,scale:1,unit:"",locked,mark}),
     h("strong",{className:s[field]>0?"pb-own":""},shown)])));
 const costs=div("pb-block pb-costs",
   h("div",{className:"pb-parkhead"},
     tip==="park"&&h("div",{className:"pb-tip"},h("strong",null,"Парк"),h("div",null,"Создаёт парковый интерес к этому пирсу: жители и туристы приходят сюда отдыхать, как в парк.")),
     h("button",{className:"pb-setting pb-switchrow",onClick:()=>send("park"),onMouseEnter:()=>setTip("park"),onMouseLeave:()=>setTip("")},
       text("Парк"),div("pb-switch"+(s.park?" pb-on":""),div("pb-ball"))),
     s.park&&h("div",{className:"pb-rec",onMouseEnter:()=>setTip("hint"),onMouseLeave:()=>setTip("")},
       tip==="hint"&&h("div",{className:"pb-tip"},h("strong",null,"Рекомендуется"),h("div",null,"Рекомендуется по ванильным паркам. Потяните, чтобы изменить.")),
       h("div",{className:"pb-recmark"}),text("Рекомендуется"))),
   s.park&&div("pb-note pb-parkhint","Парковая зона "+s.tileSize+" м · Проход "+s.walkWidth+" м · Шаг "+(s.tileSize+s.walkWidth)+" м"),
   (()=>{
     const zone=s.park&&h("div",{className:"pb-stat"},
       h("div",{className:"pb-statrow pb-zonestat"},
         ...(parkCardCompact?[cycle("tileSize","Парковая зона","zone",s.tileSize,compactSteps.tileSize,1,"м")]:[text("Парковая зона"),h(PierSlider,{field:"tileSize",value:s.tileSize,min:0,max:300,step:1,scale:1,unit:"м",steps:tileSteps}),
         h("strong",null,s.tileSize+" м")])));
     const tourismStat=stat("tourism","Туризм",t.attraction||1,String(t.attraction||1),"attraction",tourism[0],tourism[1],1,t.attractionSuggested||t.attraction||1,false);
     const rest=[
       stat("leisure","Отдых",t.leisure||0,String(t.leisure||0),"leisure",leisure[0],leisure[1],1,t.leisureSuggested||t.leisure||0),
       stat("wellbeing","Благополучие",t.wellbeing||0,num(t.wellbeing||0),"wellbeing",wellbeing[0],wellbeing[1],.5,t.wellbeingSuggested||t.wellbeing||0),
       stat("coverage","Охват",t.coverage||0,reach(t.coverage),"coverage",coverage[0],coverage[1],50,t.coverageSuggested||t.coverage||0),
       stat("capacity","Вместимость",t.capacity||0,String(t.capacity||0),"capacity",capacity[0],capacity[1],50,t.capacitySuggested||t.capacity||0)];
     if(!s.park)return null;
     return parkCardCompact?[div("pb-statrain",zone,tourismStat,rest)]:[zone,tourismStat,...rest];
   })(),
   div("pb-path",detail("Тропинка",s.walking?"Есть":"Нет")),
   s.park&&t.price>0&&div("pb-budget",
     div("pb-meter",...["deckCost","railCost","furnitureCost"].map((k,i)=>h("div",{key:k,style:{width:100*(t[k]||0)/t.price+"%",backgroundColor:["#ffc748","#60bde7","#8cdcab"][i]}}))),
     detail("Настил и опоры",money(t.deckCost)),t.railCost>0&&detail("Перила",money(t.railCost)),t.furnitureCost>0&&detail("Мебель",money(t.furnitureCost))),
   div("pb-space"),
   div("pb-bottom",div("pb-total",edit?"Доплата  "+total:total,text("+"+money(monthly)+"/мес.","#92e7bf")),
     s.park&&t.warning?div("pb-note pb-warning",t.warning):(!s.park||t.unlimited)?div("pb-note",s.park?"Неограниченный бюджет.":"Без парка строительство бесплатно."):null,
     div("pb-build",btn(edit?"Отмена":"Назад","back",false,"back"),btn(edit?"Применить":"Построить","finish",true,"checkDark"))));
 return {costs};
}

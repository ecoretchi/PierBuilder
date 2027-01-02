// The strip over the panel: the name, the lift, the hints.
import {div,icon,btn,send,closeMark} from "./parts.mjs";
import {h} from "./words.mjs";
export function toolbarPart(p){
 const {label,t,meters,liftStepKey,compact,setCompact,setHint,hint,pointsOn,edit}=p;
 // While a pier is edited and all is well there is nothing to say, and the strip is not there.
 const line=hint||t.status||(edit?"":!pointsOn&&!t.placing?"Контур закреплён. Включите точки для продолжения.":"Замкните контур или нажмите Enter");
 const heading=div("pb-toolbar",div("pb-toolleft",
      div("pb-strip",icon("pier",18),label,
      div("pb-count","Узлов: "+t.count),
      div("pb-lift",btn("","down",false,"down"),div("pb-level",(t.liftCm>0?"+":"")+meters(t.liftCm||0)),btn("","up",false,"up")),
      liftStepKey()),
      div("pb-strip pb-viewstrip",h("button",{className:"pb5-button pb-view",title:compact?"Подробно":"Компактно",
        onClick:()=>{const next=!compact;setCompact(next);setHint(next?"Подробный вид":"Компактный вид");},
        onMouseEnter:()=>setHint(compact?"Подробный вид":"Компактный вид"),onMouseLeave:()=>setHint("")},
        icon(compact?"viewCompact":"viewDetail",18)))),
    line&&div("pb-strip pb-hint"+(hint||!t.alarm?"":t.status.startsWith("Перехода не будет")?" pb-alarm pb-caution":" pb-alarm"),line),
    div("pb-toolright",
      div("pb-strip",btn("Сброс настроек","reset",false,"reset"),h("button",{className:"pb5-button pb-shut",title:"Закрыть панель",onClick:()=>send("toggle")},closeMark()))));
 return {heading};
}

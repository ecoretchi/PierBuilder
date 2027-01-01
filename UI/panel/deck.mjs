// The boards and the height of the contour.
import {h} from "./words.mjs";
import {toned,boardToneValue} from "./woodmap.mjs";
import {asset,div,text,send,icon,setting,caption,line} from "./parts.mjs";
import {names} from "./state.mjs";
import {PierSlider} from "./slider.mjs";
// How far over the water a pontoon can stand, in metres.
const waterLow=.15,waterHigh=1;
export function boardsPart(p){
 const {boardCount,s,setBoardPick,boardPick,setHint}=p;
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
 return {boards,boardCube,picked,palette};
}
export function deckSection(p){
 const {s,liftStep,overWater,setHint,meters,liftStepKey,shownOf,floats,t,cycle,compactSteps,fold,boardTurn,compact,number,picked,boardCube,boards,setBoardPick,
  palette,flag,mute,textureBlock,textureTurn}=p;
 // The compact height is one box with an arrow up and an arrow down. They move by the lift step, but the height keeps only tenths.
 const levelNow=Math.round((s.level||0)*100)/100,levelStep=liftStep/100;
 const levelArrow=(face,title,way,look="pb-levelarrow")=>{
   const afloat=overWater!==null,step=afloat?.05:levelStep,now=afloat?overWater:levelNow;
   const next=afloat?Math.max(waterLow,Math.min(waterHigh,Math.round((now+way*step)*100)/100)):Math.max(-5,Math.min(5,Math.round((now+way*step)*100)/100)),off=next===now;
   return h("button",{className:look+(off?" pb-muted":""),title,onClick:()=>{if(!off)send((afloat?"overWater:":"level:")+next)},
     onMouseEnter:()=>setHint(title+" на "+meters(step*100)+" · только этот "+(afloat?"понтон":"контур")),onMouseLeave:()=>setHint("")},face);
 };
 // The detailed height has the control of the top bar, which moves the whole pier, and shares its step.
 const levelRow=()=>h("div",{className:"pb-levelrow",onMouseEnter:()=>setHint(levelHint),onMouseLeave:()=>setHint("")},
   setting(caption("level","Высота контура"),div("pb-levelkeys",
     div("pb-lift",levelArrow(icon("down"),"Опустить контур",-1,"pb5-button"),div("pb-level",(levelNow>0?"+":"")+meters(Math.round(levelNow*100))),levelArrow(icon("up"),"Поднять контур",1,"pb5-button")),
     liftStepKey())));
 const levelTitle=overWater!==null?"Над водой "+shownOf(overWater,100,"см"):floats?"Высота контура: по уровню воды":"Высота контура "+shownOf(levelNow,1,"м");
 const levelHint="Высота только этого контура, от общей высоты пирса";
 const waterHint="Высота настила над водой. Понтон держится на уровне воды";
 const levelBox=()=>div("pb-levelbox",
   h("div",{className:"pb-levelface",title:levelTitle,
     onMouseEnter:()=>setHint(overWater!==null?waterHint:floats?"Понтон держится на уровне воды":levelHint),onMouseLeave:()=>setHint("")},
     icon("level",16),div("pb-increment",overWater!==null?shownOf(overWater,100,"см"):floats?"вода":shownOf(levelNow,1,"м"))),
   (!floats||overWater!==null)&&div("pb-levelarrows",levelArrow(icon("chevronUp",12),floats?"Поднять понтон":"Поднять контур",1),levelArrow(icon("chevronDown",12),floats?"Опустить понтон":"Опустить контур",-1)),
   // The step of the whole pier is the step of these arrows too. A pontoon has a step of its own.
   !floats&&liftStepKey());
 // Only a walkway has boards that turn with it.
 const turnTitle="Доски по поворотам",turnTip={onMouseEnter:()=>setHint("Доски поворачивают вместе с дорожкой. Выключено — все лежат в одну сторону"),onMouseLeave:()=>setHint("")};
 const turnPart=t.walkway&&typeof t.turnBoards==="boolean"&&h("button",{className:"pb5-button pb-boardturn"+(t.turnBoards?" pb5-active":""),title:turnTitle,onClick:()=>send("turnBoards"),...turnTip},icon("turnBoards",18));
 // The tone of the wood stands to the right of the boards. An open palette needs that room, so the tone moves to the row below it.
 const woodTone=()=>cycle("tone","Тон древесины","tone",s.tone,compactSteps.tone,1,"%");
 const deckPart=fold(0,"Настил и контур",div("pb-boardturns",turnPart,boardTurn),"",
     !compact&&(overWater!==null?h("div",{onMouseEnter:()=>setHint(waterHint),onMouseLeave:()=>setHint("")},
       setting(caption("level","Над водой"),h(PierSlider,{key:"overWater",field:"overWater",rest:.35,value:overWater,min:waterLow,max:waterHigh,step:.05,scale:100,unit:"см"})))
       :floats?line(caption("level","Высота контура"),text("по уровню воды")):levelRow()),
     // A pontoon has an edge of its own.
     compact?div("pb-compactrow pb-deckrow",levelBox(),
       !floats&&number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
       number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см")):
     [!floats&&number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
     number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см"),
     setting(caption("tone","Тон древесины"),
       h(PierSlider,{key:"tone",field:"tone",value:s.tone,min:-70,max:50,step:1,scale:1,unit:"%"}))],
     div("pb-boardrow"+(compact&&picked<0?" pb-tonerow":""),
       boardCube(0,s.color,picked===0),
       boards>1&&boardCube(1,s.color2,picked===1),
       boards>2&&boardCube(2,s.color3,picked===2),
       boards<3&&h("button",{title:"Добавить цвет",className:"pb-boardcube pb-boardadd",onClick:()=>{send("addBoard");setBoardPick(boards)},
         onMouseEnter:()=>setHint("Добавить цвет"),onMouseLeave:()=>setHint("")},"+"),
       boards>1&&h("button",{title:"Убрать цвет",className:"pb-boardcube pb-boardadd",onClick:()=>{send("dropBoard");setBoardPick(-1)},
         onMouseEnter:()=>setHint("Убрать цвет"),onMouseLeave:()=>setHint("")},"−"),
       palette,compact&&picked<0&&woodTone()),
     picked<0?null:compact?div("pb-compactrow pb-widerow",cycle(picked===2?"shade3":picked===1?"shade2":"shade","Тон доски "+(picked+1),"tone",picked===2?s.shade3:picked===1?s.shade2:s.shade,compactSteps.shade,1,"%"),woodTone()):setting(caption("tone","Тон доски "+(picked+1)),
       h(PierSlider,{key:picked===2?"shade3":picked===1?"shade2":"shade",field:picked===2?"shade3":picked===1?"shade2":"shade",value:picked===2?s.shade3:picked===1?s.shade2:s.shade,min:0,max:200,step:1,scale:1,unit:"%"})),
     div("pb-frame pb-shaderow",flag("variation","Оттенки досок"),mute(!s.variation,flag("randomShades","Случайный порядок"))),
     textureBlock("deck",s.textureSlot??0,textureTurn));
 return {deckPart};
}

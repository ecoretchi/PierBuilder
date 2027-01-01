// The contours of the pier and what is known about the chosen one.
import {h} from "./words.mjs";
import {send,div,icon,asset,text} from "./parts.mjs";
import {PierSlider} from "./slider.mjs";
export function contoursPart(p){
 const {t,s,setHint}=p;
 // The game leaves the kind out until a contour can float. Until then there is one plain plus, afterwards one for each kind.
 const kinds=[["piles","Новый контур на сваях","pile","Нарисовать ещё один контур на сваях"],["pontoon","Новый понтон","pontoon","Нарисовать понтон: плавучий настил на уровне воды"]];
 const chosen=(t.contours||[]).find(item=>item.on);
 // While a contour is being drawn, the settings are of that one, not of the ready contour it was started from.
 const floats=(t.adding||!chosen?t.addingKind:chosen.kind)==="pontoon";
 // How high the deck stands over the water. Until the game sends it, the panel only says that the water sets the height.
 const overWater=floats&&Number.isFinite(s.overWater)?s.overWater:null;
 // Along the edge of a pontoon stand mooring posts and no rails. Until the game sends them, the rails stay in the panel.
 const moored=floats&&Number.isFinite(s.moorStep);
 // The marina belongs to the contour chosen in the first column, on piles or afloat.
 const marina=t.marina;
 const plus=(command,title,glyph,words,lit)=>h("div",{key:command,className:"pb-contourwrap"},h("button",{className:"pb-contour pb-contouradd"+(glyph?" pb-contourkind":"")+(lit?" pb-contouradding":""),title:lit?title+": ставьте точки":title,
   onMouseEnter:()=>setHint(lit?title+" рисуется. Esc — отмена":words),onMouseLeave:()=>setHint(""),onClick:()=>send(command)},glyph?div("pb-plusmark","+"):"+",glyph&&icon(glyph,22)));
 // With "pontoons" the kind can be chosen for the very first contour too: its plus is lit from the start.
 const noContours=!(t.contours||[]).length;
 const pluses=t.pontoons||(t.contours||[]).some(item=>kinds.some(([id])=>id===item.kind))
   ?kinds.map(([id,title,glyph,words])=>plus("addContour:"+id,title,glyph,words,(t.adding||noContours)&&(t.addingKind||"piles")===id))
   :[plus("addContour","Новый контур",null,"Нарисовать ещё один контур",t.adding)];
 const contours=!noContours||t.pontoons?div("pb-contours",
   ...(t.contours||[]).map((item,i)=>h("div",{key:i,className:"pb-contourwrap"},
     h("button",{className:"pb-contour"+(item.kind==="pontoon"?" pb-contourfloat":"")+(item.on&&!t.adding?" pb-contouron":"")+(item.note?" pb-contourbad":""),title:item.kind==="pontoon"?"Понтон "+(i+1):String(i+1),
       ...(item.note?{onMouseEnter:()=>setHint((item.kind==="pontoon"?"Понтон ":"Контур ")+(i+1)+" · "+item.note),onMouseLeave:()=>setHint("")}:{}),onClick:()=>send("contour:"+i)},
       h("img",{src:asset(item.kind==="pontoon"?"contourPontoon":"contourBlueprint")}),div("pb-styleshade"),div("pb-stylename",String(i+1))),
     h("button",{className:"pb-contourtrash",title:"Удалить контур № "+(i+1),
       onMouseEnter:()=>setHint("Удалить контур № "+(i+1)),onMouseLeave:()=>setHint(""),
       onClick:()=>{setHint("");send("removeContour:"+i)}},icon("trash",14)))),
   // The only way to start one more contour: a click on a ready one just changes its points.
   ...pluses):null;
 // Only for a ready walkway: its width, and the tick that makes it a plain contour. Without a line there is nothing to show.
 const walkway=t.lineWidth>0,ready=chosen&&!t.adding&&!t.pathMode;
 const ofLine=ready&&(walkway||t.lineLost)&&div("pb-doorline pb-doorwidth",
   h("button",{className:"pb-tick"+(walkway?" pb-ticked":""),title:walkway?"Сделать дорожку обычным контуром":"Вернуть дорожку",
     onMouseEnter:()=>setHint(walkway?"Снять: дорожка станет обычным контуром, каждая точка двигается отдельно":"Вернуть линию дорожки. Можно, пока точки контура не менялись"),onMouseLeave:()=>setHint(""),
     onClick:()=>{setHint("");send("lineTick")}},div("pb-tickbox",walkway&&icon("check",12)),"Дорожка"),
   walkway&&h("div",{className:"pb-linewidth",onMouseEnter:()=>setHint("Ширина дорожки"),onMouseLeave:()=>setHint("")},
     h(PierSlider,{key:"lineWidth"+t.contours.indexOf(chosen),field:"lineWidth",rest:2.4,value:t.lineWidth,min:1,max:14,step:.1,scale:1,unit:"м"})));
 // The walk along the edge belongs to the contour. Until the game sends one for the next contours, the left block has the only one.
 const ofWalk=ready&&t.walkWidth>0&&h("div",{className:"pb-doorline pb-doorwidth pb-walkline",onMouseEnter:()=>setHint("Ширина прохода вдоль края у выбранного контура. Зелёная линия показывает, где он кончается"),onMouseLeave:()=>setHint("")},
   text("Проход"),h(PierSlider,{key:"passageWidth"+t.contours.indexOf(chosen),field:"passageWidth",rest:5,value:s.walkWidth,min:1,max:10,step:.5,scale:1,unit:"м"}));
 const line=ofLine||ofWalk?div("pb-doorset pb-lineset",ofLine,ofWalk):null;
 return {line,chosen,floats,overWater,moored,marina,contours};
}

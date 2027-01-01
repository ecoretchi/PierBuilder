// The presets: cards of their own shape, with a name that can be edited.
import {h,say} from "./words.mjs";
import {div,asset,icon,send} from "./parts.mjs";
import {toned,boardToneValue,toneValue} from "./woodmap.mjs";
import {names} from "./state.mjs";
export function presetsPart(p){
 const {setHint,t,nameDraft,setNameDraft,nameFocus,setBoardPick,s}=p;
 // A preset is as wide as two contours: a picture of what it sets, its name, and its boards as a strip below.
 const styleCard=(title,selected,onClick,...pic)=>h("button",{title,className:"pb-style"+(selected?" pb-styleon":""),onClick,
   onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},...pic,div("pb-presetname",title));
 const presetFace=(glyph,tones,value)=>[h("img",{className:"pb-presetblue",src:asset("presetBlueprint")}),div("pb-presetshade"),icon(glyph,24),div("pb-presetstrip",...tones.map((color,slot)=>
   h("span",{key:slot,className:"pb-presettone"},toned(asset("sample"+color),value(slot),"pb-presetpic"))))];
 // The most telling thing a preset sets.
 const presetGlyph=look=>look?.loungers>0?"lounger1":look?.seating>0?"bench":look?.rail?"rail":look?.posts===false?"deck":"pile";
 const boardCount=style=>style?.threeBoards?3:style?.twoBoards?2:1;
 const boardTones=style=>{
   const count=boardCount(style),tones=[style?.color??1];
   if(count>1)tones.push(style.color2??tones[0]);
   if(count>2)tones.push(style.color3??tones[1]);
   return tones;
 };
 const boardLabel=style=>boardTones(style).map(i=>names[i]||"").join(" / ");
 const saved=t.styles.slice();
 const woodLabel=i=>t.woodNames[i]||names[i];
 const savedLabel=item=>item.name||boardLabel(item);
 const stop=e=>{if(e&&e.stopPropagation)e.stopPropagation()};
 const commitName=(kind,index,label)=>{
   // A default name that was not touched keeps following the language.
   const value=typeof nameDraft==="string"&&nameDraft!==say(label)?nameDraft:label;
   send((kind==="wood"?"woodName:":"styleName:")+index+":"+value);
   setNameDraft(null);
 };
 const namedCard=(kind,index,label,selected,onClick,...pic)=>{
   const editing=t.namingKind===kind&&t.namingIndex===index;
   return h("div",{className:"pb-stylewrap"+(editing?" pb-stylenaming":"")},
     styleCard(label,selected,()=>{setNameDraft(null);onClick()},...pic),
     !editing&&kind==="style"&&h("button",{title:"Удалить "+label,className:"pb-styledel",
       onMouseDown:stop,onClick:e=>{stop(e);setNameDraft(null);send("deleteStyle:"+index)},
       onMouseEnter:()=>setHint("Удалить "+label),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("trash"),className:"pb-styleeditpic"})),
     !editing&&h("button",{title:"Переименовать "+label,className:"pb-styleedit",
       onMouseDown:stop,onClick:e=>{stop(e);setNameDraft(say(label));send("nameEdit:"+kind+":"+index)},
       onMouseEnter:()=>setHint("Переименовать "+label),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("edit"),className:"pb-styleeditpic"})),
     editing&&h("input",{ref:nameFocus,className:"pb-stylenameinput",value:typeof nameDraft==="string"?nameDraft:say(label),title:"Название пресета",autoFocus:true,
       onMouseDown:stop,onClick:stop,
       onChange:e=>setNameDraft(e&&e.target?e.target.value:""),
       onInput:e=>setNameDraft(e&&e.target?e.target.value:""),
       onKeyDown:e=>{stop(e);if(e.key==="Enter")commitName(kind,index,label);if(e.key==="Escape"){send("nameCancel");setNameDraft(null)}},
       onBlur:()=>commitName(kind,index,label)}));
 };
 const styleCards=[
   ...names.map((name,i)=>namedCard("wood",i,woodLabel(i),t.styleSlot<0&&t.readyWood===i,()=>{send("wood:"+i);setBoardPick(-1)},
     ...presetFace("wood",[i],()=>t.styleSlot<0&&t.readyWood===i?boardToneValue(s,0):toneValue(-30)))),
   ...saved.map((item,i)=>{
     const label=savedLabel(item);
     const look=t.styleSlot===i?s:item;
     return namedCard("style",i,label,t.styleSlot===i,()=>{send("pickStyle:"+i);setBoardPick(-1)},
       ...presetFace(presetGlyph(t.styleSlot===i?s:item.style),boardTones(look),slot=>boardToneValue(look,slot)));
   }),
   h("div",{className:"pb-stylewrap"},styleCard("Новый пресет",!!t.makingStyle,()=>{send("newStyle");setBoardPick(-1);setNameDraft(null)},
     div("pb-styleplus","+")))
 ];
 return {boardCount,boardLabel,saved,woodLabel,savedLabel,styleCards};
}

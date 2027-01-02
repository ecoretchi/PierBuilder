// Colours for what a pontoon has of its own: the eight woods, then the paints. src/Style.cs has the same ones.
import {h} from "./words.mjs";
import {woodColors} from "./woodmap.mjs";
import {asset,div,send,icon,caption} from "./parts.mjs";
import {names} from "./state.mjs";
export const paints=[["Белый",0xF2F2EE],["Чёрный",0x1E2124],["Жёлтый",0xF0B41C],["Красный",0xB8322A],["Синий",0x2463A0],["Зелёный",0x2F6B4A]];
const paintHex=color=>"#"+color.toString(16).padStart(6,"0");
const coatFace=i=>i<names.length?h("img",{src:asset("sample"+i),className:"pb-swatchpic"}):h("div",{className:"pb-swatchpic",style:{backgroundColor:paintHex(paints[i-names.length][1])}});
const coatNames=[...names,...paints.map(([name])=>name)];
// While a colour is being chosen its palette is alone in the row, then everything else comes back.
export function coatPart(p){
 const {s,setHint,coatOpen,setCoatOpen,coatBox}=p;
 const tip=text=>({title:text,onMouseEnter:()=>setHint(text),onMouseLeave:()=>setHint("")});
 const coatRow=(key,title,glyph,...rest)=>{
   if(!Number.isFinite(s[key]))return rest.length?div("pb-moorrow",...rest):null;
   const now=s[key];
   if(coatOpen!==key)return div("pb-moorrow",...(rest.length?[rest[0]]:[div("pb-setting pb-coatname",caption(glyph,title))]),
     h("button",{...tip(title+": цвет"),className:"pb5-button pb-railtintbtn",onClick:()=>{setHint("");setCoatOpen(key)}},
       now>=0&&now<coatNames.length?coatFace(now):div("pb-woodquad",...[woodColors[1],woodColors[7],paints[4][1],paints[3][1]].map(color=>h("div",{key:color,style:{backgroundColor:paintHex(color)}})))),...rest.slice(1));
   return h("div",{ref:coatBox,className:"pb-coatpick"},icon(glyph,16),
     h("button",{...tip("Обычный цвет"),className:"pb5-button pb-railkeep"+(now<0?" pb5-active":""),onClick:()=>send(key+":-1")},icon("crosshair",14)),
     ...coatNames.map((name,i)=>h("button",{key:name,...tip(name),className:"pb-swatch"+(now===i?" pb-swatchon":""),onClick:()=>send(key+":"+i)},coatFace(i))),
     h("button",{...tip("Готово"),className:"pb5-button pb-boardok",onClick:()=>{setHint("");setCoatOpen("")}},icon("check",12)));
 };
 return {coatRow};
}

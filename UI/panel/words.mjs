import {R} from "./game.mjs";
// The panel is written in Russian. `h` translates a text where it is shown, so titles that serve as keys, saved names and commands stay the same.
// The dictionary is lang/<language>.json, sent by the game; without it the panel is Russian. The other side is src/Words.cs, Tests/words.json keeps the two alike.
const russian=/[А-Яа-яЁё]/;
export let spoken={raw:null,exact:null,forms:[],known:new Map()};
export const speak=raw=>{
 if(raw===spoken.raw)return;
 let words=null;
 try{words=(typeof raw==="string"?JSON.parse(raw):raw)?.words}catch{}
 const exact=words&&typeof words==="object"?new Map(Object.entries(words)):null;
 const forms=[...exact||[]].filter(([ask])=>/\{\d#?\}/.test(ask)).map(([ask,say])=>{
  // {0#} takes only what begins with a digit, so that "Вход {0#}" leaves a name like "Вход в порт" alone.
  const parts=ask.split(/\{\d#?\}/),holes=ask.match(/\{\d#?\}/g);
  return {ask:new RegExp("^"+parts.map((part,i)=>part.replace(/[.*+?^${}()|[\]\\]/g,"\\$&")+(!holes[i]?"":holes[i].endsWith("#}")?"([-+]?\\d[^]*?)":"([^]+?)")).join("")+"$"),say,weight:parts.join("").length};
 }).sort((a,b)=>b.weight-a.weight);
 spoken={raw,exact,forms,known:new Map()};
};
export const say=text=>{
 if(!spoken.exact||typeof text!=="string"||!russian.test(text))return text;
 const before=spoken.known.get(text);
 if(before!==undefined)return before;
 const said=findWords(text)??text;
 if(spoken.known.size>2000)spoken.known.clear();
 spoken.known.set(text,said);
 return said;
};
const fillWords=text=>{
 for(const form of spoken.forms){
  const match=form.ask.exec(text);
  if(match)return form.say.replace(/\{(\d)\}/g,(_,i)=>{const part=match[Number(i)+1];return russian.test(part)?say(part):part.replace(/(\d),(\d)/g,"$1.$2")});
 }
 return null;
};
const findWords=text=>{
 const whole=spoken.exact.get(text);
 if(whole!==undefined)return whole;
 const bare=text.trim();
 if(bare.length<text.length){const at=text.indexOf(bare);return text.slice(0,at)+say(bare)+text.slice(at+bare.length)}
 if(text.includes(" · "))return text.split(" · ").map(say).join(" · ");
 const found=fillWords(text);
 if(found!==null)return found;
 // In the middle of a sentence the same words begin with a small letter.
 const big=text.charAt(0).toUpperCase()+text.slice(1);
 if(big===text)return null;
 const other=spoken.exact.get(big)??fillWords(big);
 return other===null?null:other.charAt(0).toLowerCase()+other.slice(1);
};
// A number with the decimal sign of the language.
export const dec=value=>spoken.exact?String(value):String(value).replace(".",",");
const told=node=>typeof node==="string"?say(node):Array.isArray(node)&&node.some(item=>typeof item==="string")?node.map(told):node;
export const h=(tag,props,...children)=>{
 if(!spoken.exact)return R.createElement(tag,props,...children);
 if(typeof tag==="string"&&props)for(const key of ["title","placeholder"])if(props[key])props={...props,[key]:say(props[key])};
 return R.createElement(tag,props,...children.map(told));
};
// For the tests.
export const language={speak,say};

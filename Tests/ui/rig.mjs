// The panel without the game: a small React, the answers of the game, and what every topic looks and presses with.
// A topic sets game.state, draws slots.Game() and reads the sent commands in game.events.
// PANEL=<file> in the environment tests another build of the panel, the one that goes into the game.
import assert from "node:assert/strict";
import {existsSync,readFileSync} from "node:fs";
import {resolve} from "node:path";
import {pathToFileURL} from "node:url";

export const game={state:{},events:[]};
const panelHooks=[];let panelHook=0;
export const rewind=()=>{panelHook=0;};
export const resetPanel=()=>{panelHooks.length=0;rewind();};
export const panelState=init=>{const i=panelHook++;if(panelHooks[i]===undefined)panelHooks[i]=typeof init==="function"?init():init;return [panelHooks[i],v=>{panelHooks[i]=typeof v==="function"?v(panelHooks[i]):v}];};
globalThis.window={React:{Component:class {},createElement:(tag,props,...children)=>({tag,props,children})},
 "cs2/api":{bindValue:(group,name)=>name,trigger:(group,key,val)=>game.events.push(val)},"cs2/ui":{FloatingButton:"floating"}};
// Every topic begins here: a new panel, no state of the topic before it.
export function start(){
 Object.assign(window.React,{useState:panelState,useRef:value=>({current:value}),useEffect:()=>{}});
 window["cs2/api"].useValue=()=>JSON.stringify(game.state);
 delete window.addEventListener;delete window.removeEventListener;delete globalThis.document;
 game.state={};game.events.length=0;resetPanel();
}
start();
// A panel that forgets: what is clicked changes nothing in it.
export const still=()=>Object.assign(window.React,{useState:value=>[value,()=>{}],useRef:()=>({current:null}),useEffect:()=>{}});
export function listen(){
 const listeners={};
 window.addEventListener=(key,fn)=>listeners[key]=fn;
 window.removeEventListener=key=>delete listeners[key];
 return listeners;
}

export const mod=await import(process.env.PANEL?pathToFileURL(resolve(process.env.PANEL)).href:"../../UI/PierBuilder.mjs");
export const slots={};
// Everything the tests show is shown in English as well, and nothing of it may stay Russian but the names the tests give.
const english=JSON.stringify({words:JSON.parse(readFileSync(new URL("../../lang/en.json",import.meta.url),"utf8"))}),shownBefore=new Set(),untold=new Set();
const givenNames=/Стиль \d|Причал|Старый причал|^Понтон лежит на суше$/;
const inEnglish=draw=>{
 const api=window["cs2/api"],own=api.useValue,key=JSON.stringify([game.state,panelHooks]);
 if(shownBefore.has(key))return;
 shownBefore.add(key);
 api.useValue=name=>name==="words"?english:own(name);
 const look=node=>{
  if(typeof node==="string"){if(/[А-Яа-яЁё]/.test(node))untold.add(node);return;}
  if(Array.isArray(node))return node.forEach(look);
  if(!node||typeof node!=="object")return;
  if(typeof node.tag==="string")for(const name of ["title","placeholder"])look(node.props?.[name]);
  look(node.children);
 };
 try{look(draw())}finally{api.useValue=own;mod.language.speak("{}")}
};
export function toldInEnglish(){
 assert.deepEqual([...untold].filter(text=>!givenNames.test(text)),[],"Russian left in the English panel");
 return shownBefore.size;
}
mod.default({append:(name,component)=>slots[name]=()=>{
 const draw=()=>{rewind();return component().children[0].tag()},view=draw();
 if(name==="Game"&&view)inEnglish(draw);
 return view;
}});

// Every picture of a drawn tree is a file of the mod.
export const sources=new Set();
export function check(node){
 if(!node?.children)return;
 if(node.props?.src){
  const url=node.props.src;
  assert.ok(url.startsWith("coui://ui-mods/images/pierbuilder/"),url);
  assert.ok(existsSync(new URL("../../"+url.slice("coui://ui-mods/".length),import.meta.url)),url);
  sources.add(url);
 }
 node.children.forEach(check)
}
export const buttons=n=>!n?.children?[]:[...(n.tag==="button"?[n]:[]),...n.children.flatMap(buttons)];
// The tabs of a drawn tree or of one column of it, and the names of those that are open.
export const tabsOf=node=>buttons(node).filter(b=>String(b.props.className||"").split(" ").includes("pb-tab"));
export const openTabs=node=>tabsOf(node).filter(b=>b.props.className.includes("pb-tabon")).map(b=>b.props.title);
export const openTab=title=>tabsOf(slots.Game()).find(b=>b.props.title===title)?.props.onClick();
export const openMisc=()=>openTab("Перила и скамейки");
export const openDeck=()=>openTab("Настил и контур");
export function click(label){const b=buttons(slots.Game()).find(x=>x.children.includes(label)||x.children.some(c=>c?.children?.includes(label)));assert.ok(b,label);b.props.onClick()}
export const textureCard=(node,name)=>buttons(node).find(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title===name);
export const content=n=>typeof n==="number"?String(n):typeof n==="string"?n:n?.children?.map(content).join(" ")||"";
export const find=(n,pred)=>!n?null:pred(n)?n:(n.children||[]).map(c=>find(c,pred)).find(Boolean);
export const zoneControl=(node,k)=>node?.props?.field===k?node:node?.children?.map(n=>zoneControl(n,k)).find(Boolean);

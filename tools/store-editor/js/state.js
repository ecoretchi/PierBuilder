import {defaultLogo,fitLogo,lookOf} from "./logo.js";
// What is being edited, what is selected and how the canvas is shown. No DOM here.
// The size of the open canvas: the cards are 1920×1080, the cover is a square.
export let W=1920,H=1080;
export const sizeOf=one=>({w:one?.w||1920,h:one?.h||1080});
export function fitCanvas(){
  const {w,h}=sizeOf(card()),other=w!==W||h!==H;
  W=w;H=h;
  return other;
}
export const view={zoom:50,scale:0.5,gridOn:false,gridSize:20,gridAlpha:38};
export const defaultStroke=()=>({stroke:7,strokeColor:"#009dff",strokeAlpha:0.54});
// The cover is a canvas too, number -1. Its background and light belong to the logo. raw is what cover.json holds.
export function coverOf(raw){
  return {id:"cover",name:"Обложка",cover:true,w:1024,h:1024,
    get background(){return state.logo.sea},set background(color){state.logo.sea=color},
    get glow(){return state.logo.glow},set glow(glow){state.logo.glow=glow},
    items:Array.isArray(raw?.items)?raw.items:[{id:"coverlogo",kind:"logo",x:0,y:0,w:1024,h:1024,radius:0,stroke:0,strokeColor:"#bad6e8",strokeAlpha:1,shareStroke:false,alpha:1,plate:false}]};
}
export const state={cards:[],card:0,sel:null,sels:[],edit:null,sizeEdit:null,keepRatio:false,stroke:defaultStroke(),logo:defaultLogo(),version:"",cover:coverOf(),library:{originals:[],hold:[],previous:[],pasted:[]}};
export const logoOf=entry=>lookOf(entry,state.logo,state.cover.items.includes(entry));
// A new logo starts like the one on the cover and then goes its own way.
export function newLogoLook(){
  const first=state.cover.items.find(entry=>entry.kind==="logo");
  return fitLogo(first?logoOf(first):state.logo);
}
// Layers saved when the settings were shared: each gets its own copy.
export function partLogos(){
  for(const one of [state.cover,...state.cards])for(const entry of one.items)if(entry.kind==="logo")entry.logo=fitLogo(entry.logo||state.logo);
}
// Pictures whose file is not there.
export const lost=new Set();
// Real sizes of pictures by address, and the picture itself: while the page is open it outlives its file.
export const pixels=new Map();
export const backgrounds=["#0b1824","#000000","#10283a","#0e3a52","#1a3d32","#3a2418","#c4a574","#e8eef2"];
export const card=()=>state.card<0?state.cover:state.cards[state.card];
export const item=()=>card()?.items.find(entry=>entry.id===state.sel);
export function setSelection(ids){
  state.sels=[...new Set(ids.filter(Boolean))];
  state.sel=state.sels[state.sels.length-1]||null;
}
export function dropSelection(){
  const gone=new Set(state.sels);
  card().items=card().items.filter(entry=>!gone.has(entry.id));
  setSelection([]);
  state.sizeEdit=null;
}

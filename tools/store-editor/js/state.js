// What is being edited, what is selected and how the canvas is shown. No DOM here.
export const W=1920,H=1080;
export const view={zoom:50,scale:0.5,gridOn:false,gridSize:20,gridAlpha:38};
export const defaultStroke=()=>({stroke:7,strokeColor:"#009dff",strokeAlpha:0.54});
export const state={cards:[],card:0,sel:null,sels:[],edit:null,sizeEdit:null,keepRatio:false,stroke:defaultStroke(),library:{originals:[],hold:[],previous:[]}};
// Real sizes of pictures by address.
export const pixels=new Map();
export const backgrounds=["#0b1824","#000000","#10283a","#0e3a52","#1a3d32","#3a2418","#c4a574","#e8eef2"];
export const card=()=>state.cards[state.card];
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

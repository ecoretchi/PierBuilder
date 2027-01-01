// All that the panel remembers between two pictures. Hooks run in this order every time, so nothing here may be skipped.
import {R} from "./game.mjs";
import {keepFit,remOf} from "./scroll.mjs";
export function usePanel(t){
 const [hint,setHint]=R.useState("");
 const [tip,setTip]=R.useState("");
 const [boardPick,setBoardPick]=R.useState(-1);
 const [nameDraft,setNameDraft]=R.useState(null);
 const [renaming,setRenaming]=R.useState(null);
 const textureFocus=R.useRef(null);
 R.useEffect(()=>{const input=textureFocus.current;if(input){input.focus?.();input.select?.()}},[renaming]);
 R.useEffect(()=>{setRenaming(null)},[t.textureEdit,t.textureSide,t.active]);
 R.useEffect(()=>{if(t.textureEdit>=2){setRailOpen(false);setLoungeOpen(false)}},[t.textureEdit]);
 const nameFocus=R.useRef(null);
 const [railFilter,setRailFilter]=R.useState("");
 const [railScroll,setRailScroll]=R.useState(0);
 const [railOpen,setRailOpen]=R.useState(false);
 const [loungeOpen,setLoungeOpen]=R.useState(false);
 // The size of boats the marina shows, empty for all of them.
 const [boatSize,setBoatSize]=R.useState("");
 const railDrag=R.useRef(null);
 const railBox=R.useRef(null);
 const [railRoom,setRailRoom]=R.useState(278);
 const [compact,setCompact]=R.useState(false);
 const [deckFold,setDeckFold]=R.useState(0);
 const [textureTip,setTextureTip]=R.useState("");
 const [textureTipSide,setTextureTipSide]=R.useState("");
 // Of the picture in the generator settings alone. The pier always takes the board color.
 const [textureMapTint,setTextureMapTint]=R.useState(true);
 const [railTintOpen,setRailTintOpen]=R.useState(false);
 const railTintBox=R.useRef(null);
 const railTintKey=R.useRef(null);
 // Closed sections of the first column. They open and close on their own, unlike those of the second.
 // The compact view keeps its own: the templates and the preview start closed there, and the preview is never open together with another section.
 const [sampleShut,setSampleShut]=R.useState(["compact:Пресеты","compact:Preview"]);
 // Opening one section folds those that give way to it: the entrances and the templates never stand open together.
 const openSample=title=>setSampleShut(shut=>{
  const view=compact?"compact:":"",rest=title==="Preview"?["Понтоны и контуры","Входы","Пресеты"]:[...(title==="Входы"?["Пресеты"]:title==="Пресеты"?["Входы"]:[]),...(compact?["Preview"]:[])];
  // The entrances stand under the contours, so these open with them.
  const own=title==="Входы"?[title,"Понтоны и контуры"]:[title];
  return [...new Set([...shut.filter(item=>!own.some(name=>item===view+name)),...rest.map(item=>view+item)])];
 });
 // An entrance picked on the pier itself shows its settings, even from under the open templates.
 const pickedDoors=(t.doors||[]).map((item,i)=>item.on?i:"").join(" ").trim();
 R.useEffect(()=>{if(pickedDoors)openSample("Входы")},[pickedDoors]);
 R.useEffect(()=>()=>{if(railDrag.current)railDrag.current()},[]);
 R.useEffect(()=>{
   const node=nameFocus.current;
   if(!t.namingKind||!node)return;
   if(node.focus)node.focus();
   if(node.select)node.select();
 },[t.namingKind,t.namingIndex]);
 // The CSS gives the list of prefab rails its height. Its scroll bar needs to know it.
 R.useEffect(()=>keepFit(()=>{
  const node=railBox.current,scale=remOf(node),now=scale>0?node.getBoundingClientRect().height/scale:0;
  if(now>0&&Math.abs(now-railRoom)>.5)setRailRoom(now);
 }));
 R.useEffect(()=>{
   if(!railTintOpen)return;
   const hide=e=>{
     if([railTintBox.current,railTintKey.current].some(box=>box&&box.contains&&box.contains(e.target)))return;
     setRailTintOpen(false);
   };
   window.addEventListener("mousedown",hide);
   return ()=>window.removeEventListener("mousedown",hide);
 },[railTintOpen]);
 return {hint,setHint,tip,setTip,boardPick,setBoardPick,nameDraft,setNameDraft,renaming,setRenaming,textureFocus,nameFocus,railFilter,setRailFilter,railScroll,
  setRailScroll,railOpen,setRailOpen,loungeOpen,setLoungeOpen,boatSize,setBoatSize,railDrag,railBox,railRoom,compact,setCompact,deckFold,setDeckFold,
  textureTip,setTextureTip,textureTipSide,setTextureTipSide,textureMapTint,setTextureMapTint,railTintOpen,setRailTintOpen,railTintBox,railTintKey,
  sampleShut,setSampleShut,openSample};
}

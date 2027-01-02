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
 // The open tab of the second column in the detailed view, by the number of its section.
 const [deckFold,setDeckFold]=R.useState(0);
 const [textureTip,setTextureTip]=R.useState("");
 const [textureTipSide,setTextureTipSide]=R.useState("");
 // Of the picture in the generator settings alone. The pier always takes the board color.
 const [textureMapTint,setTextureMapTint]=R.useState(true);
 const [railTintOpen,setRailTintOpen]=R.useState(false);
 const railTintBox=R.useRef(null);
 const railTintKey=R.useRef(null);
 // Which colour of the pontoon is being chosen, by the name of its value. A click anywhere else ends it.
 const [coatOpen,setCoatOpen]=R.useState("");
 const coatBox=R.useRef(null);
 R.useEffect(()=>{
   if(!coatOpen)return;
   const hide=e=>{const box=coatBox.current;if(!box||!box.contains||!box.contains(e.target))setCoatOpen("")};
   window.addEventListener("mousedown",hide);
   return ()=>window.removeEventListener("mousedown",hide);
 },[coatOpen]);
 // The open tab of the first column, empty for its first one. Each view keeps its own.
 const [sampleTab,setSampleTab]=R.useState({detailed:"",compact:""});
 const openSample=title=>setSampleTab(tabs=>({...tabs,[compact?"compact":"detailed"]:title}));
 // A contour picked on the pier itself shows the contours. The game counts the picks, and the first number only says where the count stands.
 const contourPick=R.useRef(null);
 R.useEffect(()=>{
  const now=t.contourPick,was=contourPick.current;
  if(!Number.isFinite(now))return;
  contourPick.current=now;
  if(was!==null&&now!==was)openSample("Понтоны и контуры");
 },[t.contourPick]);
 // An entrance picked there shows its settings in the same way.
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
  textureTip,setTextureTip,textureTipSide,setTextureTipSide,textureMapTint,setTextureMapTint,railTintOpen,setRailTintOpen,railTintBox,railTintKey,coatOpen,setCoatOpen,coatBox,
  sampleTab,openSample};
}

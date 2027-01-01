// The two groups of buttons in the header. It is a row of cells, one button wide. A group is taken by its dots and put
// into any free cells; over the other group that one moves aside, or they change places.
// The places are a habit of this browser, like the settings.
import {settle} from "./headcells.js";
const KEY="store-editor-header",BUTTON=36,GAP=8;
const box=document.querySelector(".tools"),groups=[...box.querySelectorAll(".toolgroup")],target=box.querySelector(".toolspot");
const size=group=>group.children.length,name=group=>group.dataset.group;
// What the user has chosen, and where the groups stand in this width of the window.
let chosen=null,at={};
try{
  const saved=JSON.parse(localStorage.getItem(KEY));
  if(groups.every(group=>Number.isInteger(saved?.[name(group)])&&saved[name(group)]>=0))chosen=saved;
}catch{}
const columns=()=>Math.floor((box.clientWidth+GAP)/(BUTTON+GAP));
// A cell with its gap. What is left of the width goes into the gaps, so the last cell ends at the edge.
const gap=()=>roomy()?(box.clientWidth-columns()*BUTTON)/(columns()-1):GAP;
const cell=()=>BUTTON+gap();
const other=group=>groups.find(one=>one!==group);
const roomy=()=>columns()>=size(groups[0])+size(groups[1]);
// Both groups with this one as near as can be to the wanted cell.
function around(group,wanted,from){
  const mate=other(group),[own,its]=settle(columns(),size(group),wanted,size(mate),from[name(mate)]);
  return {[name(group)]:own,[name(mate)]:its};
}
function show(){for(const group of groups)group.style.left=at[name(group)]*cell()+"px"}
function lay(){
  // A window too narrow for one row: the groups stand under each other.
  box.classList.toggle("stacked",!roomy());
  box.style.setProperty("--gap",gap()+"px");
  if(!roomy())return;
  const [first,second]=groups,middle=Math.max(0,Math.floor((columns()-size(first)-size(second)-1)/2));
  const from=chosen||{[name(first)]:middle,[name(second)]:middle+size(first)+1};
  at=around(first,from[name(first)],from);show();
}
function choose(places){
  at=places;chosen={...places};show();
  try{localStorage.setItem(KEY,JSON.stringify(chosen))}catch{}
}
for(const group of groups){
  const grip=group.querySelector(".groupgrip");
  grip.onpointerdown=e=>{
    if(e.button||!roomy())return;
    e.preventDefault();grip.setPointerCapture(e.pointerId);
    const before={...at},start=before[name(group)]*cell(),down=e.clientX;let moved=false;
    const mark=()=>{target.style.left=at[name(group)]*cell()+"px";target.style.width=size(group)*cell()-gap()+"px"};
    mark();box.classList.add("moving");group.classList.add("dragging");
    grip.onpointermove=e=>{
      const left=Math.max(0,Math.min(box.clientWidth-group.offsetWidth,start+e.clientX-down));
      moved||=Math.abs(e.clientX-down)>3;
      at=around(group,Math.round(left/cell()),before);
      show();group.style.left=left+"px";mark();
    };
    const end=e=>{
      grip.onpointermove=grip.onpointerup=grip.onpointercancel=grip.onlostpointercapture=null;
      box.classList.remove("moving");group.classList.remove("dragging");
      if(e.type==="pointerup"&&moved)choose(at);else{at=before;show()}
    };
    grip.onpointerup=grip.onpointercancel=grip.onlostpointercapture=end;
  };
  // The same from the keyboard, a cell at a time. The arrows must not move a layer meanwhile.
  grip.onkeydown=e=>{
    if(e.key!=="ArrowLeft"&&e.key!=="ArrowRight")return;
    e.preventDefault();e.stopPropagation();
    if(roomy())choose(around(group,at[name(group)]+(e.key==="ArrowLeft"?-1:1),at));
  };
}
new ResizeObserver(lay).observe(box);
lay();
// Only from now on do the groups glide, not while the page opens.
requestAnimationFrame(()=>requestAnimationFrame(()=>box.classList.add("glide")));

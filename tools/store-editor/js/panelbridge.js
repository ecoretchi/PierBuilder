// Runs inside panel.html, next to the live panel. Reads and restores everything the panel shows, finds a part of it under the cursor
// and draws the ring and the cursor over one of its keys. The editor and shoot.mjs talk to window.uiMock.
const parts=[".pb-foldhead",".pb-foldbody",".pb-strip",".pb-snaps",".pb-costs",".pb-column",".pb-block",".pb-body",".pb-toolbar",".pb-info",".pb-window",".pb-dock"];
const keys=["button","input",".pb5-slider",".pb-setting",".pb-statrow",".pb-fact",".pb-foldhead"];
const wait=ms=>new Promise(done=>setTimeout(done,ms));
const query=new URLSearchParams(location.search);

// The panel keeps its open sections in hooks. They are known by the names they have in its source, in the order they are called.
const source=await fetch("/UI/PierBuilder.mjs",{cache:"no-store"}).then(answer=>answer.text());
const from=source.indexOf("function Panel(){"),names=[...source.slice(from,source.indexOf("\nexport default",from)).matchAll(/const \[(\w+),\w+\]=R\.useState\(/g)].map(found=>found[1]);
if(from<0||!names.includes("compact"))throw new Error("The panel is built differently now, see panelbridge.js");
const passing=new Set(["hint","tip","textureTip","textureTipSide","nameDraft","renaming","railRoom"]);
const hooks=new Map(),useState=React.useState;
let turn=0;
React.useState=init=>{
  const pair=useState(init),name=names[turn++];
  if(name)hooks.set(name,pair);
  return pair;
};
await import("/tools/panel-live.mjs");
const api=window["cs2/api"],useValue=api.useValue;
// The panel asks for its state first, then come its own hooks. Those of its children come after them and have no names here.
api.useValue=name=>{turn=0;return useValue(name)};

const read=window.panelLive.read,write=window.panelLive.write;
// Names a player has given are not translated, so the English panel gets its own.
const inEnglish={"Причал":"Dock","123":"Promenade"};
function start(){
  const state=read();
  if(!state.selected){
    state.style.park=true;state.style.entries=state.doors.map(()=>({}));
    Object.assign(state,{attraction:8,leisure:8,wellbeing:9,coverage:1800,capacity:850,attractionSuggested:7,leisureSuggested:8,wellbeingSuggested:8,coverageSuggested:1600,capacitySuggested:800});
  }
  write(state);
}
let part=null,mark=null;
const root=()=>document.querySelector("#root .pb-dock,#root .pb-window");
function locate(node,list){
  for(let at=node;at&&at.id!=="root";at=at.parentElement){
    const css=list.find(one=>at.matches(one));
    if(css)return {css,n:[...document.querySelectorAll("#root "+css)].indexOf(at)};
  }
  return null;
}
const find=place=>place?document.querySelectorAll("#root "+place.css)[place.n]:null;
// A section is its heading together with what is open under it. What the scroll cuts off does not count.
function measure(node){
  const own=[node];
  if(node.matches(".pb-foldhead")&&node.nextElementSibling?.matches(".pb-foldbody"))own.push(node.nextElementSibling);
  if(node.matches(".pb-foldbody")&&node.previousElementSibling?.matches(".pb-foldhead"))own.push(node.previousElementSibling);
  const all=own.map(one=>one.getBoundingClientRect());
  let l=Math.min(...all.map(r=>r.left)),t=Math.min(...all.map(r=>r.top)),r=Math.max(...all.map(r=>r.right)),b=Math.max(...all.map(r=>r.bottom));
  const cut=node.closest(".pb-foldcut")?.getBoundingClientRect();
  if(cut){l=Math.max(l,cut.left);t=Math.max(t,cut.top);r=Math.min(r,cut.right);b=Math.min(b,cut.bottom)}
  return {x:l,y:t,w:Math.max(0,r-l),h:Math.max(0,b-t)};
}
function lay(node,box,grow){
  node.hidden=!box||!box.w||!box.h;
  if(node.hidden)return;
  Object.assign(node.style,{left:box.x-grow+"px",top:box.y-grow+"px",width:box.w+grow*2+"px",height:box.h+grow*2+"px",boxSizing:"border-box"});
}
const over=document.getElementById("over"),ring=document.getElementById("ring"),hand=document.getElementById("hand");
let mode="",hovered=null;
function paint(){
  const target=find(mark),box=target&&measure(target);
  lay(ring,mark?.ring?box:null,5);
  // An SVG has no hidden property, only the attribute.
  const points=!!(mark?.cursor&&box?.w);
  hand.toggleAttribute("hidden",!points);
  if(points)Object.assign(hand.style,{left:box.x+Math.min(box.w*.7,box.w-8)+"px",top:box.y+box.h*.55+"px"});
  const shown=mode?find(hovered):query.has("shot")?null:find(part);
  lay(over,shown&&measure(shown),2);
}
(function follow(){paint();requestAnimationFrame(follow)})();
// While something is being chosen, the clicks do not reach the panel.
window.addEventListener("mousemove",event=>{if(mode)hovered=locate(event.target,mode==="part"?parts:keys)},true);
for(const type of ["pointerdown","mousedown","mouseup","click"])window.addEventListener(type,event=>{
  if(!mode)return;
  event.preventDefault();event.stopPropagation();
  if(type==="pointerdown")hovered=locate(event.target,mode==="part"?parts:keys);
  if(type!=="click"||!hovered)return;
  if(mode==="part")part=hovered;
  else mark={ring:true,cursor:true,...mark,...hovered};
  mode="";hovered=null;
  window.uiMock.changed?.();
},true);

const scrolls=()=>[...document.querySelectorAll("#root .pb-foldall")].map(node=>-parseFloat(node.style.top)||0);
async function settle(){
  await wait(60);
  await document.fonts.ready;
  await Promise.all([...document.images].map(image=>image.decode().catch(()=>{})));
  await wait(60);
}
window.uiMock={
  changed:null,
  setup:()=>({lang:query.get("lang")||"ru",state:read(),hooks:Object.fromEntries([...hooks].filter(([name])=>!passing.has(name)).map(([name,pair])=>[name,pair[0]])),scroll:scrolls(),part,mark}),
  async apply(setup){
    if(setup.state)write(setup.state);
    await wait(80);
    // Twice: opening one thing makes the panel close others.
    for(let i=0;i<2;i++){
      for(const [name,value] of Object.entries(setup.hooks||{}))hooks.get(name)?.[1](()=>value);
      await wait(60);
    }
    part=setup.part||null;mark=setup.mark||null;
    await settle();
    const cuts=document.querySelectorAll("#root .pb-foldcut");
    (setup.scroll||[]).forEach((top,i)=>{if(top>0)cuts[i]?.dispatchEvent(new WheelEvent("wheel",{deltaY:top,bubbles:true,cancelable:true}))});
    await settle();
  },
  change(edit){const state=read();edit(state);write(state)},
  choose(kind){mode=mode===kind?"":kind;hovered=null},
  mode:()=>mode,
  part:()=>part,mark:()=>mark,
  whole(){part=null},
  wider(){const node=find(part);if(node)part=locate(node.parentElement,parts)||null},
  setMark(value){mark=value},
  box(){
    const node=part?find(part):root();
    if(!node)throw new Error("Этой части в панели больше нет, выберите её заново");
    const box=measure(node);
    if(box.w<2||box.h<2)throw new Error("Выбранная часть сейчас не видна в панели");
    // The ring of a key at the very edge of the whole panel may stand out of it.
    const pad=part?0:8,x=Math.floor(box.x-pad),y=Math.floor(box.y-pad);
    return {x,y,w:Math.ceil(box.x+box.w+pad)-x,h:Math.ceil(box.y+box.h+pad)-y};
  }
};
if(query.get("lang")==="en"){
  const raw=window.panelLive.show;
  window.panelLive.show=state=>{const shown=raw(state);for(const item of shown.styles)item.name=inEnglish[item.name]||item.name;return shown};
}
start();
await settle();
document.documentElement.dataset.ready="1";

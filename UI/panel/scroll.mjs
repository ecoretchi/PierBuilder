import {R} from "./game.mjs";
import {say,h} from "./words.mjs";
// How many pixels one rem takes, by the price block of a known width.
export const remOf=node=>{
 const costs=node?.closest?.(".pb-body")?.querySelector?.(".pb-costs");
 return costs?costs.getBoundingClientRect().width/312:0;
};
// The game lays a new block out a frame or two later, so the sizes are read again then. They only set the scroll bar: the heights are in the CSS.
export function keepFit(fit){
 let frame=0;
 const next=left=>{if(window.requestAnimationFrame)frame=window.requestAnimationFrame(()=>{fit(left===1);if(left>1)next(left-1)})};
 fit();next(2);
 window.addEventListener("resize",fit);
 return ()=>{window.removeEventListener("resize",fit);if(frame&&window.cancelAnimationFrame)window.cancelAnimationFrame(frame)};
}
// A whole accordion under one scroll: the headings move away together with the sections. The CSS cuts it from the first frame.
// "open" lists the open sections. One that has just been opened is brought into sight.
export function FoldScroll({open,children}){
 const view=R.useRef(null),inner=R.useRef(null),drag=R.useRef(null),was=R.useRef(null),aim=R.useRef(""),at=R.useRef(0);
 const [size,setSize]=R.useState({full:0,room:0});
 const [offset,setOffset]=R.useState(0);
 R.useEffect(()=>()=>{if(drag.current)drag.current()},[]);
 R.useEffect(()=>{
  const now=open.split("|");
  if(was.current)aim.current=now.find(title=>title&&!was.current.includes(title))||"";
  was.current=now;
 },[open]);
 R.useEffect(()=>keepFit(settled=>{
  const scale=remOf(view.current),node=inner.current;
  if(!(scale>0)||!node)return;
  const box=node.getBoundingClientRect(),full=box.height/scale,room=view.current.getBoundingClientRect().height/scale;
  if(!(room>0))return;
  if(Math.abs(full-size.full)>.5||Math.abs(room-size.room)>.5)setSize({full,room});
  if(settled!==true||!aim.current)return;
  const heads=[...node.children].filter(item=>String(item.className).includes("pb-foldhead"));
  const i=heads.findIndex(item=>item.querySelector(".pb-fold")?.title===say(aim.current)),place=item=>(item.getBoundingClientRect().top-box.top)/scale;
  aim.current="";
  if(i<0)return;
  const from=place(heads[i]),to=heads[i+1]?place(heads[i+1]):full;
  if(from<at.current||to>at.current+room)setOffset(Math.max(0,Math.min(from,to-room)));
 }));
 const cut=size.full>size.room+1,most=cut?size.full-size.room:0,top=Math.min(most,Math.max(0,offset));
 at.current=top;
 const thumb=cut?Math.max(18,100*size.room/size.full):100;
 const wheel=e=>{
  if(!cut)return;
  e.preventDefault?.();e.stopPropagation?.();
  setOffset(Math.max(0,Math.min(most,top+(e.deltaY||0))));
 };
 const start=e=>{
  if(e.button!==0||!cut)return;
  e.preventDefault();e.stopPropagation();
  if(drag.current)drag.current();
  const rect=e.currentTarget.getBoundingClientRect(),part=thumb/100;
  // The middle of the thumb follows the mouse.
  const move=ev=>setOffset(most*Math.max(0,Math.min(1,((ev.clientY-rect.top)/Math.max(1,rect.height)-part/2)/(1-part))));
  const clear=()=>{
   window.removeEventListener("mousemove",move);
   window.removeEventListener("mouseup",clear);
   window.removeEventListener("blur",clear);
   drag.current=null;
  };
  drag.current=clear;
  window.addEventListener("mousemove",move);
  window.addEventListener("mouseup",clear);
  window.addEventListener("blur",clear);
  move(e);
 };
 // Once it is known to fit, nothing is cut, and the hints over the textures may stand out of it.
 return h("div",{className:"pb-foldview",ref:view},
  h("div",{className:"pb-foldcut"+(size.room>0&&!cut?" pb-foldfree":""),onWheel:wheel},h("div",{className:"pb-foldall",ref:inner,style:{top:-top+"rem"}},children)),
  cut&&h("div",{className:"pb-foldscroll",title:"Прокрутка разделов",onMouseDown:start},h("div",{className:"pb-foldthumb",style:{height:thumb+"%",top:(100-thumb)*top/most+"%"}})));
}

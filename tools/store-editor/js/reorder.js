// Dragging a row of a list on the left. The row itself goes with the mouse, and an empty slot in the list shows where it will land.
// box holds the rows as its children, a row that may be dragged fits the selector. drop gets the old and the new place in the list.
const calm=matchMedia("(prefers-reduced-motion: reduce)");
const glide=(node,frames,time)=>node.animate(frames,{duration:calm.matches?0:time,easing:"cubic-bezier(.2,.7,.2,1)"});
export function reorder(box,selector,drop){
  let hold=null,suppress=false,landing=null;
  const rows=()=>[...box.children].filter(node=>node!==hold?.ghost);
  function scroller(){
    for(let node=box;node;node=node.parentElement)if(node.scrollHeight>node.clientHeight&&/auto|scroll/.test(getComputedStyle(node).overflowY))return node;
    return null;
  }
  // The row in the hand stands a little to the right, so the slot under it is always seen.
  function lift(event){
    const at=hold.row.getBoundingClientRect(),ghost=hold.row.cloneNode(true);
    ghost.classList.add("ghost");
    ghost.style.width=at.width+"px";ghost.style.left=at.left+12+"px";
    hold.ghost=ghost;hold.grab=hold.y-at.top;hold.scroll=scroller();
    hold.row.classList.add("slot");
    box.append(ghost);
    document.documentElement.classList.add("dragging");
    try{box.setPointerCapture(event.pointerId)}catch{}
    follow();
  }
  function place(){
    hold.ghost.style.top=hold.now-hold.grab+"px";
    // The slot goes before the first row whose middle is below the middle of the row in the hand.
    const middle=hold.now-hold.grab+hold.ghost.offsetHeight/2;
    // Places come from the layout, not from where a row is seen: the rows may still be on their way.
    const list=rows(),top=box.getBoundingClientRect().top-box.offsetTop;
    const next=list.find(row=>row!==hold.row&&top+row.offsetTop+row.offsetHeight/2>middle)||hold.ghost;
    if(hold.row.nextElementSibling===next)return;
    const seen=list.map(row=>row.getBoundingClientRect().top);
    box.insertBefore(hold.row,next);
    part(list,seen);
  }
  // The rows that made room slide from where they were seen to their new places.
  function part(list,seen){
    list.forEach((row,i)=>{
      row.getAnimations().forEach(one=>one.cancel());
      const way=seen[i]-row.getBoundingClientRect().top;
      if(row!==hold.row&&Math.abs(way)>.5)glide(row,[{transform:`translateY(${way}px)`},{transform:"none"}],180);
    });
  }
  // The row let go slides into its slot, and only then the list changes. A new press or a key does not wait for it.
  function land(done){
    const {ghost,row}=hold,from=ghost.getBoundingClientRect(),to=row.getBoundingClientRect();
    hold=null;
    document.documentElement.classList.remove("dragging");
    const move=glide(ghost,[{transform:"none"},{transform:`translate(${to.left-from.left}px,${to.top-from.top}px)`}],200);
    landing=()=>{landing=null;move.onfinish=null;ghost.remove();row.classList.remove("slot");done?.()};
    move.onfinish=landing;
  }
  // Runs while a row is in the hand: near the edge of the panel the list scrolls by itself.
  function follow(){
    if(!hold?.ghost)return;
    if(!hold.row.isConnected){end();return}
    if(hold.scroll){
      const at=hold.scroll.getBoundingClientRect(),room=36;
      if(hold.now<at.top+room)hold.scroll.scrollTop-=8;
      else if(hold.now>at.bottom-room)hold.scroll.scrollTop+=8;
    }
    place();
    requestAnimationFrame(follow);
  }
  function end(){
    hold?.ghost?.remove();
    hold?.row.classList.remove("slot");
    document.documentElement.classList.remove("dragging");
    hold=null;
  }
  function cancel(){
    if(!hold)return;
    const {row,from,ghost}=hold;
    if(!ghost||!row.isConnected){end();return}
    const list=rows(),seen=list.map(one=>one.getBoundingClientRect().top);
    row.remove();box.insertBefore(row,rows()[from]||ghost);
    part(list,seen);
    land();
  }
  for(const type of ["pointerdown","keydown"])window.addEventListener(type,()=>landing?.(),true);
  box.addEventListener("pointerdown",event=>{
    const row=event.target.closest(selector);
    if(event.button!==0||!row||event.target.closest("input,.pencil"))return;
    hold={row,from:rows().indexOf(row),y:event.clientY,now:event.clientY,ghost:null};
  });
  window.addEventListener("pointermove",event=>{
    if(!hold)return;
    // The button was let go outside the window.
    if(!event.buttons){cancel();return}
    hold.now=event.clientY;
    if(!hold.ghost&&Math.abs(hold.now-hold.y)>5&&hold.row.isConnected)lift(event);
    if(hold?.ghost)place();
  });
  window.addEventListener("pointerup",()=>{
    if(!hold)return;
    if(!hold.ghost){hold=null;return}
    const from=hold.from,to=rows().indexOf(hold.row);
    // The click that ends a drag chooses nothing.
    suppress=true;setTimeout(()=>{suppress=false},0);
    if(to<0){end();return}
    land(to===from?null:()=>drop(from,to));
  });
  window.addEventListener("pointercancel",cancel);
  window.addEventListener("keydown",event=>{if(event.key==="Escape"&&hold?.ghost){event.preventDefault();event.stopImmediatePropagation();cancel()}},true);
  box.addEventListener("click",event=>{if(suppress){suppress=false;event.stopImmediatePropagation()}},true);
}

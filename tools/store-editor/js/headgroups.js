// The groups of buttons in the two bars: the header and the one over the canvas. Each bar is a row of cells, one button wide,
// or several rows. A group is taken by its dots and put into any free cells of either bar; the groups in its way move aside.
// The dots take no cell: they stand in a narrow slot between two cells, and the cells after it move over.
// While a group is moved, the bar over the canvas always offers a second row.
// The places are a habit of this browser, like the settings.
import {fits,settle,spread} from "./headcells.js";
// END is the place at the right edge, however wide the bar is. A note gets a place of its own from NOTE cells on.
const KEY="store-editor-bars",OLD="store-editor-header",BUTTON=36,GRIP=14,GAP=8,LINE=BUTTON+GAP,END=9999,NOTE=4;
const bars=[...document.querySelectorAll(".tools")],groups=[...document.querySelectorAll(".toolgroup")],note=document.getElementById("status");
const name=group=>group.dataset.group,barOf=group=>group.parentElement;
// Without the dots. A slider takes several cells, and the settings of the grid none while it is off.
const size=group=>[...group.children].reduce((sum,one)=>sum+(one.hidden||one.matches(".groupgrip")?0:Number(one.style.getPropertyValue("--cells"))||1),0);
const members=(bar,but)=>groups.filter(group=>group!==but&&barOf(group)===bar);
// The cells of a row that holds so many groups. A button marked data-locked keeps the first cell of the first row: it has no
// dots, nothing moves it and no group gets its cell, so the places are counted after it. What is left of the width goes into the gaps, so the last cell ends at the edge.
function ruler(bar,line,count){
  const locked=line===0&&bar.querySelector(":scope>[data-locked]")?1:0;
  const columns=Math.max(0,Math.floor((bar.clientWidth+GAP-count*(GRIP+GAP))/(BUTTON+GAP)));
  const gap=Math.max(GAP,(bar.clientWidth-columns*BUTTON-count*GRIP)/Math.max(1,columns+count-1));
  return {columns:Math.max(0,columns-locked),locked,gap,cell:BUTTON+gap,slot:GRIP+gap};
}
// Where a place is in pixels: the cells before it and the slots of the groups before it.
const pixels=(rule,row,place,own)=>(rule.locked+place)*rule.cell+[...row].filter(([group,at])=>group!==own&&at<place).length*rule.slot;

// What the user has chosen: {group:{bar,line,at}}. A place is the number of cells before the group, the dots are not counted.
const chosen={};
// The rows of each bar in this width of the window, each row its groups with their places. Null: too narrow even for one group.
let rows=new Map(),held=false;
// Before, the dots took a cell of their own, and at first a place was only a number in the header.
function converted(saved){
  const list=Object.entries(saved||{}).map(([key,one])=>[key,typeof one==="number"?{bar:"head",at:one}:{...one}]);
  return Object.fromEntries(list.map(([key,one])=>{
    const before=list.filter(([,its])=>its.bar===one.bar&&its.at<one.at).length;
    return [key,{bar:one.bar,at:one.at===END?END:one.at-before}];
  }));
}
try{
  const saved=JSON.parse(localStorage.getItem(KEY))||converted(JSON.parse(localStorage.getItem(OLD)));
  for(const [key,place] of Object.entries(saved)){
    const group=groups.find(group=>name(group)===key),bar=bars.find(bar=>bar.dataset.bar===place?.bar);
    if(!group||!bar||!Number.isInteger(place.at)||place.at<0)continue;
    chosen[key]={line:0,...place};
    if(barOf(group)!==bar)bar.append(group);
  }
}catch{}
// Nothing chosen: in the middle of the header and from the left over the canvas, with a free cell between two groups.
function homes(bar){
  const list=members(bar),free=list.filter(group=>!chosen[name(group)]),wide=free.reduce((sum,group)=>sum+size(group)+1,-1);
  let next=bar.dataset.bar==="head"?Math.max(0,Math.floor((ruler(bar,0,list.length).columns-wide)/2)):0;
  return list.map(group=>{
    const own=chosen[name(group)];
    let home=own?.at;
    if(home===undefined&&"end" in group.dataset)home=END;
    if(home===undefined){home=next;next+=size(group)+1}
    return {group,line:own?.line||0,size:size(group),home};
  });
}
const put=(bar,line,list)=>{
  const places=spread(ruler(bar,line,list.length).columns,list);
  return new Map(list.map((one,i)=>[one.group,places[i]]));
};
// The groups in rows, each at its home. What does not fit into a row goes to the next one, and no row stays empty.
function arrange(bar){
  const all=homes(bar).sort((a,b)=>a.line-b.line||a.home-b.home),lines=[];
  if(all.some(one=>one.size>ruler(bar,0,1).columns))return null;
  let over=[];
  for(let line=0;over.length||all.some(one=>one.line>=line);line++){
    const list=[...over,...all.filter(one=>one.line===line)];
    over=[];
    while(!fits(ruler(bar,lines.length,list.length).columns,list)){const last=list.pop();over.unshift(last.home===END?last:{...last,home:0})}
    if(list.length)lines.push(put(bar,lines.length,list));
  }
  return lines.length?lines:[new Map()];
}
// How many rows are offered to a group that is being moved.
const offered=bar=>{const lines=rows.get(bar);return lines?Math.max(lines.length,bar.dataset.bar==="canvas"?2:1):0};
function show(but){
  for(const [bar,lines] of rows){
    if(!lines)continue;
    lines.forEach((row,line)=>{
      const rule=ruler(bar,line,row.size);
      for(const [group,place] of row){
        group.style.setProperty("--gap",rule.gap+"px");
        if(group===but)continue;
        group.style.left=pixels(rule,row,place)+"px";group.style.top=line*LINE+"px";group.style.order=line*100+place;
      }
      if(held)mark(bar,line,rule,row);
    });
  }
}
// While a group is moved, the cells are seen, and they part for its dots.
function mark(bar,line,rule,row){
  const marks=[...bar.querySelectorAll(`.cellmark[data-line="${line}"]`)],late=marks.length>0,count=rule.locked+rule.columns;
  while(marks.length>count)marks.pop().remove();
  while(marks.length<count){
    const one=document.createElement("span");
    one.className=late?"cellmark late":"cellmark";one.dataset.line=line;one.style.top=line*LINE+"px";
    // In the order of the cells: the next call finds them by their order in the page.
    if(marks.length)marks.at(-1).after(one);else bar.prepend(one);
    marks.push(one);
  }
  // A cell under a group stands after the dots of that group.
  marks.forEach((one,i)=>{one.style.left=i<rule.locked?"0px":pixels(rule,row,i-rule.locked+1)-rule.cell+"px"});
}
// The widest row of free cells in a bar.
function hole(bar){
  let best={line:0,from:0,size:0};
  (rows.get(bar)||[]).forEach((row,line)=>{
    let from=0;
    for(const [group,to] of [...[...row].sort((a,b)=>a[1]-b[1]),[null,ruler(bar,line,row.size).columns]]){
      if(to-from>best.size)best={line,from,size:to-from};
      if(group)from=to+size(group);
    }
  });
  return best;
}
// The note stands over the canvas while there is room for it, otherwise in the header.
function seat(){
  if(document.body.classList.contains("broken"))return;
  const [head,canvas]=bars,own=hole(canvas),its=hole(head),bar=own.size>=NOTE||its.size<=own.size||its.size<NOTE?canvas:head;
  const {line,from,size}=bar===canvas?own:its,row=rows.get(bar)?.[line]||new Map(),rule=ruler(bar,line,row.size);
  if(note.parentElement!==bar)bar.append(note);
  note.style.left=pixels(rule,row,from)+"px";
  note.style.top=line*LINE+BUTTON/2+"px";
  note.style.width=Math.max(0,size*rule.cell-rule.gap)+"px";
  note.style.textAlign=from?"right":"left";
}
function lay(){
  if(held)return;
  rows=new Map(bars.map(bar=>[bar,arrange(bar)]));
  for(const [bar,lines] of rows){
    // Too narrow for a whole group: the buttons simply follow one another.
    bar.classList.toggle("stacked",!lines);
    bar.style.height=lines?lines.length*LINE-GAP+"px":"";
    if(!lines)for(const {group,home} of homes(bar)){group.style.order=home;group.style.setProperty("--gap",GAP+"px")}
  }
  show();seat();
}
// The groups of a row without this one, where they are seen. A group at the right edge stays at the edge.
function rest(bar,line,row,group){
  const {columns}=ruler(bar,line,row.size);
  return [...row].filter(([one])=>one!==group).map(([one,place])=>({group:one,size:size(one),home:place+size(one)===columns?END:place}));
}
// The row with this group in it, as near as can be to the wanted cell. Null if the row has no room for it.
function around(group,bar,line,row,wanted){
  const others=rest(bar,line,row,group),{columns}=ruler(bar,line,others.length+1);
  if(!fits(columns,[...others,{size:size(group)}]))return null;
  const found=settle(columns,size(group),wanted,others);
  return found&&new Map([...others.map((one,i)=>[one.group,found.others[i]]),[group,found.own]]);
}
// The same for a place in pixels: where the slots stand depends on the groups that had to move.
function nearest(group,bar,line,row,left){
  const rule=ruler(bar,line,rest(bar,line,row,group).length+1);
  let best=null;
  for(let wanted=0;wanted<=rule.columns-size(group);wanted++){
    const next=around(group,bar,line,row,wanted);
    if(!next)return null;
    const far=Math.abs(pixels(rule,next,next.get(group))-left);
    if(!best||far<best.far)best={far,row:next};
  }
  return best&&best.row;
}
// All rows with the group in its new one. The row it has left closes the slot of its dots.
function moved(group,bar,line,row){
  const next=new Map();
  for(const [one,lines] of rows)next.set(one,lines&&lines.map((row,line)=>row.has(group)?put(one,line,rest(one,line,row,group)):row));
  next.get(bar)[line]=row;
  return next;
}
function choose(group,bar,next){
  if(barOf(group)!==bar)bar.append(group);
  for(const [bar,lines] of next)(lines||[]).forEach((row,line)=>{
    const {columns}=ruler(bar,line,row.size);
    for(const [one,place] of row)chosen[name(one)]={bar:bar.dataset.bar,line,at:place+size(one)===columns?END:place};
  });
  lay();
  try{localStorage.setItem(KEY,JSON.stringify(chosen))}catch{}
}
for(const group of groups){
  const grip=group.querySelector(".groupgrip");
  // Otherwise the mouse selects the text it passes.
  grip.onmousedown=e=>e.preventDefault();
  grip.onpointerdown=e=>{
    if(e.button)return;
    e.preventDefault();grip.setPointerCapture(e.pointerId);
    const home=barOf(group),base=home.getBoundingClientRect(),box=group.getBoundingClientRect(),before=rows,grabbed={x:e.clientX,y:e.clientY};
    const counts=bars.map(offered);
    let far=false,found=null,over=home;
    held=true;
    // The offered row lies over the canvas, so that nothing jumps under the mouse.
    const ready=new Map(bars.map((bar,i)=>[bar,before.get(bar)&&Array.from({length:counts[i]},(_,line)=>before.get(bar)[line]||new Map())]));
    bars.forEach((bar,i)=>{
      bar.classList.add("moving");
      if(before.get(bar)&&counts[i]>before.get(bar).length){
        const more=document.createElement("div");
        more.className="cellmore";more.style.top=before.get(bar).length*LINE-GAP+"px";bar.prepend(more);
      }
    });
    const move=e=>{
      const dx=e.clientX-grabbed.x,dy=e.clientY-grabbed.y;
      far||=Math.hypot(dx,dy)>3;
      const rooms=bars.map((bar,i)=>{
        const {left,right,top,bottom}=bar.getBoundingClientRect();
        return {left,right,top,bottom:Math.max(bottom,top+counts[i]*LINE-GAP)};
      });
      const middle=box.top+dy+BUTTON/2,away=rooms.map(room=>Math.max(room.top-middle,middle-room.bottom,0)),index=away[0]<=away[1]?0:1,room=rooms[index];
      over=bars[index];
      const left=Math.max(room.left,Math.min(room.right-group.offsetWidth,box.left+dx)),top=Math.max(rooms[0].top,Math.min(rooms[1].bottom-BUTTON,box.top+dy));
      const line=Math.max(0,Math.min(counts[index]-1,Math.round((middle-BUTTON/2-room.top)/LINE)));
      rows=ready;
      const row=ready.get(over)&&nearest(group,over,line,ready.get(over)[line],left-room.left);
      found=row?moved(group,over,line,row):null;
      if(found)rows=found;
      show(group);
      group.style.left=left-base.left+"px";group.style.top=top-base.top+"px";
      for(const bar of bars){
        const spot=bar.querySelector(".toolspot");
        spot.hidden=bar!==over||!found;
        if(spot.hidden)continue;
        const rule=ruler(bar,line,row.size);
        spot.style.left=pixels(rule,row,row.get(group))+"px";spot.style.top=line*LINE-3+"px";spot.style.width=size(group)*rule.cell+GRIP+"px";
      }
    };
    group.classList.add("dragging");move(e);
    grip.onpointermove=move;
    const end=e=>{
      grip.onpointermove=grip.onpointerup=grip.onpointercancel=grip.onlostpointercapture=null;
      for(const bar of bars){
        bar.classList.remove("moving");bar.querySelector(".toolspot").hidden=true;
        for(const one of bar.querySelectorAll(".cellmark,.cellmore"))one.remove();
      }
      group.classList.remove("dragging");group.style.top="";held=false;rows=before;
      if(e.type==="pointerup"&&far&&found)choose(group,over,found);else lay();
    };
    grip.onpointerup=grip.onpointercancel=grip.onlostpointercapture=end;
  };
  // The same from the keyboard: a cell to the side, or into the next row that has room. The arrows must not move a layer meanwhile.
  grip.onkeydown=e=>{
    const aside={ArrowLeft:-1,ArrowRight:1}[e.key],way={ArrowUp:-1,ArrowDown:1}[e.key];
    if(!aside&&!way)return;
    e.preventDefault();e.stopPropagation();
    if(held)return;
    const all=bars.flatMap(bar=>Array.from({length:offered(bar)},(_,line)=>({bar,line,row:rows.get(bar)[line]||new Map()})));
    let index=all.findIndex(({row})=>row.has(group)),next=null;
    if(aside){if(index>=0)next=around(group,all[index].bar,all[index].line,all[index].row,all[index].row.get(group)+aside)}
    else{
      if(index<0)index=barOf(group)===bars[0]?-1:all.length;
      while(!next&&all[index+=way])next=nearest(group,all[index].bar,all[index].line,all[index].row,group.getBoundingClientRect().left-all[index].bar.getBoundingClientRect().left);
    }
    if(next){choose(group,all[index].bar,moved(group,all[index].bar,all[index].line,next));grip.focus()}
  };
}
const watch=new ResizeObserver(lay);
for(const bar of bars)watch.observe(bar);
// The grid shows and hides its settings: the group changes its size.
const sizes=new MutationObserver(lay);
for(const group of groups)sizes.observe(group,{subtree:true,attributeFilter:["hidden"]});
lay();
// Only from now on do the groups glide, not while the page opens.
requestAnimationFrame(()=>requestAnimationFrame(()=>{for(const bar of bars)bar.classList.add("glide")}));

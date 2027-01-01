// A field of round dots: a layer that fills its frame with whole dots, from its top left corner. No DOM here.
export const dotLimits={size:[2,60],gap:[2,120]};
// gap is the empty room between two dots, so the next one begins at size+gap.
export function dotGrid(entry){
  const step=entry.size+entry.gap,count=side=>Math.max(0,Math.floor((side-entry.size)/step)+1);
  return {step,across:count(entry.w),down:count(entry.h)};
}
// The part of the frame that is painted on screen: up to the end of the last whole dot. The dot stands in the corner of its tile.
// hole: only the rim of every dot, with an empty middle of that radius.
export function dotsCss(entry,color,scale,hole){
  const {step,across,down}=dotGrid(entry),r=entry.size/2*scale,soft=Math.min(.5,r/2);
  return {
    width:Math.max(0,across*step-entry.gap)*scale+"px",height:Math.max(0,down*step-entry.gap)*scale+"px",
    backgroundImage:`radial-gradient(circle at ${r}px ${r}px,${hole===undefined?"":`transparent ${hole*scale-soft}px,${color} ${hole*scale+soft}px,`}${color} ${r-soft}px,transparent ${r+soft}px)`,
    backgroundSize:`${step*scale}px ${step*scale}px`
  };
}
// The contour of the dots: the same field of larger dots, to lie under them.
export const ringOf=(entry,wide)=>({...entry,x:entry.x-wide,y:entry.y-wide,w:entry.w+wide*2,h:entry.h+wide*2,size:entry.size+wide*2,gap:entry.gap-wide*2});
export function paintDots(ctx,entry,color,hole=0){
  const {step,across,down}=dotGrid(entry),r=entry.size/2;
  ctx.fillStyle=color;
  // A row at a time: one path of all the dots would be slow.
  for(let row=0;row<down;row++){
    ctx.beginPath();
    for(let n=0;n<across;n++){
      const x=entry.x+r+n*step,y=entry.y+r+row*step;
      ctx.moveTo(x+r,y);ctx.arc(x,y,r,0,Math.PI*2);
      if(hole>0){ctx.moveTo(x+hole,y);ctx.arc(x,y,hole,0,Math.PI*2,true)}
    }
    ctx.fill();
  }
}

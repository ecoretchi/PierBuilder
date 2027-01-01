// Frosted glass: a rectangle blurs what lies under it. On screen the browser does it, here the same is made for the file.
export const blurMost=60;
// A blur that fades is the strongest at the edges and is gone at the given share of the frame from each of them.
export const fadeSides={top:"Сверху",bottom:"Снизу",left:"Слева",right:"Справа"};
export const fadeOf=()=>({on:true,top:30,bottom:30,left:30,right:30});
export const fades=entry=>!!entry.fade?.on;
// Each step lies over the one before it and blurs it further, closer to the edge. One blurred copy that only gets
// clearer would show a second, sharp picture through itself.
const steps=[1/16,1/8,1/4,1/2,1];
// Where a step begins to go and where it is gone, in percent from each edge.
export function fadeSteps(entry){
  const sides=Object.keys(fadeSides).filter(side=>entry.fade[side]>0);
  return sides.length?steps.map((now,n)=>{
    const was=steps[n-1]||0;
    return {blur:entry.blur*Math.sqrt(now*now-was*was),sides:sides.map(side=>({side,full:entry.fade[side]*(1-now),gone:entry.fade[side]*(1-was)}))};
  }):[];
}
export const maskCss=sides=>sides.map(({side,full,gone})=>`linear-gradient(to ${({top:"bottom",bottom:"top",left:"right",right:"left"})[side]},#000 ${full}%,transparent ${gone}%)`).join(",");

export function paintBlur(ctx,entry,clip){
  if(!fades(entry))return frost(ctx,entry,entry.blur,clip);
  for(const {blur,sides} of fadeSteps(entry))frost(ctx,entry,blur,clip,sides);
}
// The browser takes only what is inside the frame and mirrors it past the edges, so nothing from outside shines in.
function frost(ctx,entry,blur,clip,sides){
  const canvas=ctx.canvas,left=Math.max(0,Math.round(entry.x)),top=Math.max(0,Math.round(entry.y));
  const w=Math.min(canvas.width,Math.round(entry.x+entry.w))-left,h=Math.min(canvas.height,Math.round(entry.y+entry.h))-top;
  if(w<1||h<1)return;
  const pad=Math.ceil(blur*3),wide=document.createElement("canvas");
  wide.width=w+pad*2;wide.height=h+pad*2;
  const own=wide.getContext("2d"),across=Math.ceil(pad/w),down=Math.ceil(pad/h);
  for(let row=-down;row<=down;row++)for(let col=-across;col<=across;col++){
    const flipX=col%2!==0,flipY=row%2!==0;
    own.setTransform(flipX?-1:1,0,0,flipY?-1:1,pad+(col+(flipX?1:0))*w,pad+(row+(flipY?1:0))*h);
    own.drawImage(canvas,left,top,w,h,0,0,w,h);
  }
  const sheet=document.createElement("canvas"),soft=sheet.getContext("2d");
  sheet.width=w;sheet.height=h;
  soft.filter=`blur(${blur}px)`;
  soft.drawImage(wide,-pad,-pad);
  if(sides){
    soft.filter="none";
    soft.globalCompositeOperation="destination-in";
    soft.drawImage(maskOf(entry,sides,left,top,w,h),0,0);
  }
  ctx.save();
  clip();
  ctx.clip();
  ctx.drawImage(sheet,left,top);
  ctx.restore();
}
function maskOf(entry,sides,left,top,w,h){
  const mask=document.createElement("canvas"),ctx=mask.getContext("2d");
  mask.width=w;mask.height=h;
  ctx.translate(entry.x-left,entry.y-top);
  for(const {side,full,gone} of sides){
    const level=side==="top"||side==="bottom",long=level?entry.h:entry.w,back=side==="bottom"||side==="right";
    const from=back?long:0,to=back?0:long;
    const ramp=level?ctx.createLinearGradient(0,from,0,to):ctx.createLinearGradient(from,0,to,0);
    ramp.addColorStop(full/100,"#000");ramp.addColorStop(gone/100,"rgba(0,0,0,0)");
    ctx.fillStyle=ramp;
    ctx.fillRect(0,0,entry.w,entry.h);
  }
  return mask;
}

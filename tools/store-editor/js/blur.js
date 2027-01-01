// Frosted glass: a rectangle blurs what lies under it. On screen the browser does it, here the same is made for the file.
export const blurMost=60;
// The browser takes only what is inside the frame and mirrors it past the edges, so nothing from outside shines in.
export function paintBlur(ctx,entry,clip){
  const canvas=ctx.canvas,left=Math.max(0,Math.round(entry.x)),top=Math.max(0,Math.round(entry.y));
  const w=Math.min(canvas.width,Math.round(entry.x+entry.w))-left,h=Math.min(canvas.height,Math.round(entry.y+entry.h))-top;
  if(w<1||h<1)return;
  const pad=Math.ceil(entry.blur*3),wide=document.createElement("canvas");
  wide.width=w+pad*2;wide.height=h+pad*2;
  const own=wide.getContext("2d"),across=Math.ceil(pad/w),down=Math.ceil(pad/h);
  for(let row=-down;row<=down;row++)for(let col=-across;col<=across;col++){
    const flipX=col%2!==0,flipY=row%2!==0;
    own.setTransform(flipX?-1:1,0,0,flipY?-1:1,pad+(col+(flipX?1:0))*w,pad+(row+(flipY?1:0))*h);
    own.drawImage(canvas,left,top,w,h,0,0,w,h);
  }
  ctx.save();
  clip();
  ctx.clip();
  ctx.beginPath();ctx.rect(left,top,w,h);ctx.clip();
  ctx.filter=`blur(${entry.blur}px)`;
  ctx.drawImage(wide,left-pad,top-pad);
  ctx.restore();
}

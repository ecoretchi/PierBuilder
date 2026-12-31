// Paints a card at full size. The preview and the exported JPG come from here.
import {W,H,view} from "./state.js";
import {hex,strokeLook,lineStep} from "./look.js";

function paintGridDots(ctx){
  ctx.fillStyle="rgba(231,238,244,"+(view.gridAlpha/100)+")";
  for(let y=0;y<=H;y+=view.gridSize){
    for(let x=0;x<=W;x+=view.gridSize){
      ctx.beginPath();
      ctx.arc(x,y,2.2,0,Math.PI*2);
      ctx.fill();
    }
  }
}
export async function paintCanvas(current,withGrid){
  const canvas=document.createElement("canvas");
  canvas.width=W;canvas.height=H;
  const ctx=canvas.getContext("2d");
  ctx.fillStyle=current.background;ctx.fillRect(0,0,W,H);
  if(withGrid)paintGridDots(ctx);
  for(const entry of current.items){
    if(entry.kind==="text"){
      ctx.fillStyle=entry.color;
      ctx.font=`${entry.weight} ${entry.size}px "${entry.font}",sans-serif`;
      paintText(ctx,entry);
    }else if(entry.kind==="rect"){
      if((entry.alpha??1)>0){
        ctx.fillStyle=hex(entry.color,entry.alpha??1);
        round(ctx,entry.x,entry.y,entry.w,entry.h,entry.radius);
        ctx.fill();
      }
      paintEdge(ctx,entry);
    }else{
      const fade=entry.alpha??1;
      if(fade>0){
        const image=await new Promise((done,fail)=>{const pic=new Image();pic.onload=()=>done(pic);pic.onerror=fail;pic.src=entry.src});
        ctx.save();
        ctx.globalAlpha=fade;
        round(ctx,entry.x,entry.y,entry.w,entry.h,entry.radius);
        ctx.clip();
        if(entry.actual){
          const cx=entry.cx||0,cy=entry.cy||0;
          const sw=Math.min(entry.w,image.naturalWidth-cx),sh=Math.min(entry.h,image.naturalHeight-cy);
          ctx.drawImage(image,cx,cy,sw,sh,entry.x,entry.y,sw,sh);
        }else ctx.drawImage(image,entry.x,entry.y,entry.w,entry.h);
        ctx.restore();
      }
      paintEdge(ctx,entry);
    }
  }
  return canvas;
}
export async function paint(current,withGrid){
  return (await paintCanvas(current,withGrid)).toDataURL("image/jpeg",0.9);
}
// Same place as in the browser: each line is centred in its own line height.
function paintText(ctx,entry){
  const step=lineStep(entry),size=ctx.measureText("x");
  const up=size.fontBoundingBoxAscent,down=size.fontBoundingBoxDescent;
  ctx.textBaseline="alphabetic";
  entry.text.split("\n").forEach((line,index)=>ctx.fillText(line,entry.x,entry.y+index*step+(step-up-down)/2+up));
}
// The edge lies wholly outside the element, like box-shadow on screen.
function paintEdge(ctx,entry){
  const edge=strokeLook(entry),wide=edge.stroke;
  if(!(wide>0&&edge.strokeAlpha>0))return;
  const radius=Math.max(0,Math.min(entry.radius,entry.w/2,entry.h/2));
  const outer=radius>=wide?radius+wide:radius+wide*(1-(1-radius/wide)**3);
  ctx.beginPath();
  trace(ctx,entry.x-wide,entry.y-wide,entry.w+wide*2,entry.h+wide*2,outer);
  trace(ctx,entry.x,entry.y,entry.w,entry.h,radius);
  ctx.fillStyle=hex(edge.strokeColor,edge.strokeAlpha);
  ctx.fill("evenodd");
}
function round(ctx,x,y,w,h,r){
  ctx.beginPath();
  trace(ctx,x,y,w,h,r);
}
function trace(ctx,x,y,w,h,r){
  const radius=Math.max(0,Math.min(r,w/2,h/2));
  ctx.moveTo(x+radius,y);
  ctx.arcTo(x+w,y,x+w,y+h,radius);
  ctx.arcTo(x+w,y+h,x,y+h,radius);
  ctx.arcTo(x,y+h,x,y,radius);
  ctx.arcTo(x,y,x+w,y,radius);
  ctx.closePath();
}

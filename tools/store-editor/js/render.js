// Paints a card at full size. The preview, the exported JPG and the cover come from here.
import {view,sizeOf} from "./state.js";
import {hex,strokeLook,lineStep,srcOf,leanOf} from "./look.js";
import {paintGlow} from "./glow.js";
import {paintDots,ringOf} from "./dots.js";
import {paintBlur} from "./blur.js";
import {paintAround,paintInside,paintPlateAround,paintPlateInside} from "./effects.js";

function paintGridDots(ctx,w,h){
  ctx.fillStyle="rgba(231,238,244,"+(view.gridAlpha/100)+")";
  for(let y=0;y<=h;y+=view.gridSize){
    for(let x=0;x<=w;x+=view.gridSize){
      ctx.beginPath();
      ctx.arc(x,y,2.2,0,Math.PI*2);
      ctx.fill();
    }
  }
}
export async function paintCanvas(current,withGrid){
  const canvas=document.createElement("canvas"),{w,h}=sizeOf(current);
  canvas.width=w;canvas.height=h;
  const ctx=canvas.getContext("2d");
  ctx.fillStyle=current.background;ctx.fillRect(0,0,w,h);
  if(current.glow?.on)paintGlow(ctx,current.glow,0,0,w,h);
  if(withGrid)paintGridDots(ctx,w,h);
  for(const entry of current.items)if(!entry.hidden)await painters[entry.kind](ctx,entry);
  return canvas;
}
const painters={text:paintText,rect:paintPlate,dots:paintField,image:paintPicture,logo:paintPicture};
export async function paint(current,withGrid){
  return (await paintCanvas(current,withGrid)).toDataURL("image/jpeg",0.9);
}
// The room the letters take, which may be more or less than the frame.
const ruler=()=>ruler.ctx??=document.createElement("canvas").getContext("2d");
const fontOf=entry=>`${entry.weight} ${entry.size}px "${entry.font}",sans-serif`;
export function textBox(entry){
  const ctx=ruler(),lines=entry.text.split("\n");
  ctx.font=fontOf(entry);
  const w=Math.max(1,...lines.map(line=>ctx.measureText(line).width));
  return {x:entry.x+(entry.w-w)*leanOf(entry),y:entry.y,w,h:lines.length*lineStep(entry)};
}
function paintText(ctx,entry){
  const box=textBox(entry),reach=entry.size/2,wide={x:box.x-reach,y:box.y-reach,w:box.w+reach*2,h:box.h+reach*2};
  return paintAround(ctx,entry,wide,own=>paintInside(own,entry,wide,1,sheet=>letters(sheet,entry)));
}
// Same place as in the browser: each line is centred in its own line height. x and y are where the base line begins.
export function linesOf(entry){
  const ctx=ruler(),step=lineStep(entry);
  ctx.font=fontOf(entry);
  const {fontBoundingBoxAscent:up,fontBoundingBoxDescent:down}=ctx.measureText("x");
  return entry.text.split("\n").map((line,index)=>({line,x:entry.x+(entry.w-ctx.measureText(line).width)*leanOf(entry),y:entry.y+index*step+(step-up-down)/2+up}));
}
function letters(ctx,entry){
  ctx.fillStyle=entry.color;
  ctx.font=fontOf(entry);
  ctx.textBaseline="alphabetic";
  const lines=linesOf(entry),edge=strokeLook(entry);
  if(edge.stroke>0&&edge.strokeAlpha>0){
    // Solid on a sheet of its own: the lines of neighbouring letters overlap.
    const sheet=document.createElement("canvas"),own=sheet.getContext("2d");
    sheet.width=ctx.canvas.width;sheet.height=ctx.canvas.height;
    own.setTransform(ctx.getTransform());
    Object.assign(own,{font:fontOf(entry),textBaseline:"alphabetic",strokeStyle:edge.strokeColor,lineWidth:edge.stroke*2,lineJoin:"round"});
    for(const {line,x,y} of lines)own.strokeText(line,x,y);
    ctx.save();
    ctx.setTransform(1,0,0,1,0,0);ctx.globalAlpha=edge.strokeAlpha;
    ctx.drawImage(sheet,0,0);
    ctx.restore();
  }
  for(const {line,x,y} of lines)ctx.fillText(line,x,y);
}
function paintField(ctx,entry){
  return paintAround(ctx,entry,entry,own=>paintInside(own,entry,entry,entry.alpha??1,sheet=>{
    const edge=strokeLook(entry);
    if(edge.stroke>0)paintDots(sheet,ringOf(entry,edge.stroke),hex(edge.strokeColor,edge.strokeAlpha));
    paintDots(sheet,entry,entry.color);
  }));
}
async function paintPicture(ctx,entry){
  const fade=entry.alpha??1;
  const image=fade>0&&await new Promise((done,fail)=>{const pic=new Image();pic.onload=()=>done(pic);pic.onerror=fail;pic.src=srcOf(entry)});
  await paintAround(ctx,entry,entry,async own=>{
    if(image)await paintInside(own,entry,entry,fade,sheet=>{
      sheet.save();
      round(sheet,entry.x,entry.y,entry.w,entry.h,entry.radius);
      sheet.clip();
      if(entry.actual){
        const cx=entry.cx||0,cy=entry.cy||0;
        const sw=Math.min(entry.w,image.naturalWidth-cx),sh=Math.min(entry.h,image.naturalHeight-cy);
        sheet.drawImage(image,cx,cy,sw,sh,entry.x,entry.y,sw,sh);
      }else sheet.drawImage(image,entry.x,entry.y,entry.w,entry.h);
      sheet.restore();
    });
    paintEdge(own,entry);
  });
}
function paintPlate(ctx,entry){
  const radius=Math.max(0,Math.min(entry.radius,entry.w/2,entry.h/2));
  const frame=grow=>{if(entry.w+grow*2>0&&entry.h+grow*2>0)trace(ctx,entry.x-grow,entry.y-grow,entry.w+grow*2,entry.h+grow*2,grow>0?outerRadius(radius,grow):radius+grow)};
  paintPlateAround(ctx,entry,frame);
  if(entry.blur>0)paintBlur(ctx,entry,()=>round(ctx,entry.x,entry.y,entry.w,entry.h,entry.radius));
  if((entry.alpha??1)>0){
    ctx.fillStyle=hex(entry.color,entry.alpha??1);
    round(ctx,entry.x,entry.y,entry.w,entry.h,entry.radius);
    ctx.fill();
  }
  if(entry.glow?.on){
    ctx.save();
    round(ctx,entry.x,entry.y,entry.w,entry.h,entry.radius);
    ctx.clip();
    paintGlow(ctx,entry.glow,entry.x,entry.y,entry.w,entry.h);
    ctx.restore();
  }
  paintPlateInside(ctx,entry,frame);
  paintEdge(ctx,entry);
}
// A frame grown outwards is rounded like box-shadow: a sharp corner stays sharp.
const outerRadius=(radius,wide)=>radius>=wide?radius+wide:radius+wide*(1-(1-radius/wide)**3);
// The edge lies wholly outside the element, like box-shadow on screen.
function paintEdge(ctx,entry){
  const edge=strokeLook(entry),wide=edge.stroke;
  if(!(wide>0&&edge.strokeAlpha>0))return;
  const radius=Math.max(0,Math.min(entry.radius,entry.w/2,entry.h/2));
  ctx.beginPath();
  trace(ctx,entry.x-wide,entry.y-wide,entry.w+wide*2,entry.h+wide*2,outerRadius(radius,wide));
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

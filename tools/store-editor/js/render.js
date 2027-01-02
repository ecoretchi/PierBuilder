// Paints a card at full size. The preview, the exported JPG and the cover come from here.
import {view,sizeOf,pixels} from "./state.js";
import {hex,radiusOf,hasFill,hasBlur,strokeLook,lineStep,pairGap,srcOf,leanOf} from "./look.js";
import {paintGlow} from "./glow.js";
import {paintDots,ringOf} from "./dots.js";
import {paintBlur} from "./blur.js";
import {paintAround,paintInside,paintTint,paintPlateAround,paintPlateInside} from "./effects.js";
import {turnOf,pivotOf} from "./turn.js";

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
// strict: a picture without its file is an error. Otherwise a mark stands in its place.
export async function paintCanvas(current,withGrid,strict){
  const canvas=document.createElement("canvas"),{w,h}=sizeOf(current);
  canvas.width=w;canvas.height=h;
  const ctx=canvas.getContext("2d");
  ctx.fillStyle=current.background;ctx.fillRect(0,0,w,h);
  if(current.glow?.on)paintGlow(ctx,current.glow,0,0,w,h);
  if(withGrid)paintGridDots(ctx,w,h);
  for(const entry of current.items)if(!entry.hidden)await painters[entry.kind](ctx,entry,strict);
  return canvas;
}
const painters={text:paintText,pair:paintText,rect:paintPlate,dots:paintField,image:paintPicture,logo:paintPicture};
export async function paint(current,withGrid){
  return (await paintCanvas(current,withGrid,true)).toDataURL("image/jpeg",0.9);
}
// The room the letters take, which may be more or less than the frame.
const ruler=()=>ruler.ctx??=document.createElement("canvas").getContext("2d");
const fontOf=entry=>`${entry.weight} ${entry.size}px "${entry.font}",sans-serif`;
// The title and the line of a pair, each as its own text face.
export function facesOf(entry){
  if(entry.kind!=="pair")return [entry];
  const head={...entry,kind:"text",text:entry.text||""};
  const tail={...entry,kind:"text",text:entry.line||"",size:entry.lineSize??24,weight:entry.lineWeight??600,color:entry.lineColor||"#d5ecf7",y:entry.y+(entry.text||"").split("\n").length*lineStep(entry)+pairGap(entry)};
  return [head,tail];
}
export function textBox(entry){
  if(entry.kind==="pair"){
    const boxes=facesOf(entry).map(textBox);
    const x=Math.min(...boxes.map(box=>box.x)),right=Math.max(...boxes.map(box=>box.x+box.w)),bottom=Math.max(...boxes.map(box=>box.y+box.h));
    return {x,y:entry.y,w:Math.max(1,right-x),h:bottom-entry.y};
  }
  const ctx=ruler(),lines=entry.text.split("\n");
  ctx.font=fontOf(entry);
  const w=Math.max(1,...lines.map(line=>ctx.measureText(line).width));
  return {x:entry.x+(entry.w-w)*leanOf(entry),y:entry.y,w,h:lines.length*lineStep(entry)};
}
async function paintText(ctx,entry){
  const box=textBox(entry),reach=Math.max(entry.size,entry.lineSize||0)/2,wide={x:box.x-reach,y:box.y-reach,w:box.w+reach*2,h:box.h+reach*2};
  const turn=turnOf(entry);
  ctx.save();
  if(turn){
    const middle=pivotOf(entry);
    ctx.translate(middle.x,middle.y);ctx.rotate(turn*Math.PI/180);ctx.translate(-middle.x,-middle.y);
  }
  await paintAround(ctx,entry,wide,own=>paintInside(own,entry,wide,entry.alpha??1,sheet=>letters(sheet,entry)));
  ctx.restore();
}
// Same place as in the browser: each line is centred in its own line height. x and y are where the base line begins.
export function linesOf(entry){
  if(entry.kind==="pair")return facesOf(entry).flatMap(linesOf);
  const ctx=ruler(),step=lineStep(entry),font=fontOf(entry);
  ctx.font=font;
  const {fontBoundingBoxAscent:up,fontBoundingBoxDescent:down}=ctx.measureText("x");
  return entry.text.split("\n").map((line,index)=>({line,font,color:entry.color,x:entry.x+(entry.w-ctx.measureText(line).width)*leanOf(entry),y:entry.y+index*step+(step-up-down)/2+up}));
}
function letters(ctx,entry){
  ctx.textBaseline="alphabetic";
  const lines=linesOf(entry),edge=strokeLook(entry);
  // A line inwards lies over the letters and is cut by them, a line outwards lies under them.
  const fill=()=>{for(const {line,font,color,x,y} of lines){ctx.font=font;ctx.fillStyle=color;ctx.fillText(line,x,y)}};
  if(edge.inside)fill();
  if(edge.stroke>0&&edge.strokeAlpha>0){
    // Solid on a sheet of its own: the lines of neighbouring letters overlap.
    const sheet=document.createElement("canvas"),own=sheet.getContext("2d");
    sheet.width=ctx.canvas.width;sheet.height=ctx.canvas.height;
    own.setTransform(ctx.getTransform());
    Object.assign(own,{textBaseline:"alphabetic",strokeStyle:edge.strokeColor,lineWidth:edge.stroke*2,lineJoin:"round"});
    for(const {line,font,x,y} of lines){own.font=font;own.strokeText(line,x,y)}
    if(edge.inside){
      const shape=document.createElement("canvas"),form=shape.getContext("2d");
      shape.width=sheet.width;shape.height=sheet.height;
      form.setTransform(ctx.getTransform());
      form.textBaseline="alphabetic";
      for(const {line,font,x,y} of lines){form.font=font;form.fillText(line,x,y)}
      own.setTransform(1,0,0,1,0,0);own.globalCompositeOperation="destination-in";own.drawImage(shape,0,0);
    }
    ctx.save();
    ctx.setTransform(1,0,0,1,0,0);ctx.globalAlpha=edge.strokeAlpha;
    ctx.drawImage(sheet,0,0);
    ctx.restore();
  }
  if(!edge.inside)fill();
}
function paintField(ctx,entry){
  return paintAround(ctx,entry,entry,own=>paintInside(own,entry,entry,entry.alpha??1,sheet=>{
    const edge=strokeLook(entry);
    const line=hex(edge.strokeColor,edge.strokeAlpha);
    if(edge.stroke>0&&!edge.inside)paintDots(sheet,ringOf(entry,edge.stroke),line);
    paintDots(sheet,entry,entry.color);
    if(edge.stroke>0&&edge.inside)paintDots(sheet,entry,line,entry.size/2-edge.stroke);
  }));
}
const openPicture=src=>new Promise(done=>{const pic=new Image();pic.onload=()=>done(pic);pic.onerror=()=>done(pixels.get(src)?.image);pic.src=src});
function paintLost(ctx,entry){
  ctx.save();
  ctx.fillStyle="rgba(20,14,8,.78)";ctx.fillRect(entry.x,entry.y,entry.w,entry.h);
  ctx.strokeStyle=ctx.fillStyle="#f0a04a";ctx.lineWidth=4;ctx.setLineDash([16,12]);ctx.strokeRect(entry.x+2,entry.y+2,entry.w-4,entry.h-4);
  ctx.font='600 28px "Segoe UI",sans-serif';ctx.textAlign="center";ctx.textBaseline="middle";ctx.fillText("Нет файла",entry.x+entry.w/2,entry.y+entry.h/2);
  ctx.restore();
}
async function paintPicture(ctx,entry,strict){
  const fade=entry.alpha??1;
  const image=fade>0&&await openPicture(srcOf(entry));
  if(fade>0&&!image){
    if(strict)throw new Error("Нет файла картинки: "+String(entry.src).slice(0,120));
    paintLost(ctx,entry);
    return;
  }
  await paintAround(ctx,entry,entry,async own=>{
    if(image)await paintInside(own,entry,entry,fade,whole=>paintTint(whole,entry,entry,sheet=>{
      sheet.save();
      round(sheet,entry.x,entry.y,entry.w,entry.h,radiusOf(entry));
      sheet.clip();
      if(entry.actual){
        const cx=entry.cx||0,cy=entry.cy||0;
        const sw=Math.min(entry.w,image.naturalWidth-cx),sh=Math.min(entry.h,image.naturalHeight-cy);
        sheet.drawImage(image,cx,cy,sw,sh,entry.x,entry.y,sw,sh);
      }else sheet.drawImage(image,entry.x,entry.y,entry.w,entry.h);
      sheet.restore();
    }));
    paintEdge(own,entry);
  });
}
function paintPlate(ctx,entry){
  const radius=Math.max(0,Math.min(radiusOf(entry),entry.w/2,entry.h/2));
  const frame=grow=>{if(entry.w+grow*2>0&&entry.h+grow*2>0)trace(ctx,entry.x-grow,entry.y-grow,entry.w+grow*2,entry.h+grow*2,grow>0?outerRadius(radius,grow):radius+grow)};
  paintPlateAround(ctx,entry,frame);
  if(hasBlur(entry))paintBlur(ctx,entry,()=>round(ctx,entry.x,entry.y,entry.w,entry.h,radiusOf(entry)));
  if(hasFill(entry)){
    ctx.fillStyle=hex(entry.color,entry.alpha??1);
    round(ctx,entry.x,entry.y,entry.w,entry.h,radiusOf(entry));
    ctx.fill();
  }
  if(entry.glow?.on){
    ctx.save();
    round(ctx,entry.x,entry.y,entry.w,entry.h,radiusOf(entry));
    ctx.clip();
    paintGlow(ctx,entry.glow,entry.x,entry.y,entry.w,entry.h);
    ctx.restore();
  }
  paintPlateInside(ctx,entry,frame);
  paintEdge(ctx,entry);
}
// A frame grown outwards is rounded like box-shadow: a sharp corner stays sharp.
const outerRadius=(radius,wide)=>radius>=wide?radius+wide:radius+wide*(1-(1-radius/wide)**3);
// The edge lies wholly outside the element or wholly inside it, like box-shadow on screen.
function paintEdge(ctx,entry){
  const edge=strokeLook(entry),wide=edge.stroke;
  if(!(wide>0&&edge.strokeAlpha>0))return;
  const radius=Math.max(0,Math.min(radiusOf(entry),entry.w/2,entry.h/2));
  ctx.beginPath();
  trace(ctx,entry.x,entry.y,entry.w,entry.h,radius);
  if(!edge.inside)trace(ctx,entry.x-wide,entry.y-wide,entry.w+wide*2,entry.h+wide*2,outerRadius(radius,wide));
  else if(entry.w>wide*2&&entry.h>wide*2)trace(ctx,entry.x+wide,entry.y+wide,entry.w-wide*2,entry.h-wide*2,Math.max(0,radius-wide));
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

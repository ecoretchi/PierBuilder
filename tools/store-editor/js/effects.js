// What a layer throws around and into itself: a shadow, an outer glow and an inner glow.
// view.js takes CSS and SVG filters from here, render.js paints the same on a canvas. A plate works with its frame, everything else with its shape.
import {hex,strokeLook,pictured,edgeOut} from "./look.js";
import {turnOf,spin} from "./turn.js";

export const fxOf={
  shadow:()=>({on:true,color:"#000000",alpha:.55,x:0,y:18,blur:36}),
  outer:()=>({on:true,color:"#4cc3f0",alpha:.9,size:50,dense:30}),
  inner:()=>({on:true,color:"#4cc3f0",alpha:.9,size:50,dense:30}),
  // A colour over a picture, only where the picture is.
  tint:()=>({on:true,color:"#4cc3f0",alpha:.5})
};
export const fxLimits={alpha:[0,100],blur:[0,160],x:[-120,120],y:[-120,120],size:[2,160],dense:[0,90]};
export const has=(entry,key)=>!!entry[key]?.on&&entry[key].alpha>0;
export const byShape=entry=>pictured(entry)||entry.kind==="dots"||entry.kind==="text"||entry.kind==="pair";
// A contour that is a part of the shape, or lies around it.
const edgeOf=entry=>byShape(entry)?edgeOut(entry):0;
const tint=fx=>hex(fx.color,fx.alpha);
// Density: a plate grows the light by a part of its size, a shape makes the soft light stronger.
const grown=fx=>fx.size/2*fx.dense/100;
const gain=fx=>1/(1-fx.dense/100);

// A plate. The first shadow of the list lies on top. Nothing of an outer one is seen inside, a clear glass stays clean.
export function plateShadows(entry,scale){
  const out=[],px=value=>value*scale+"px",edge=edgeOut(entry);
  if(has(entry,"inner"))out.push(`inset 0 0 ${px(entry.inner.size)} ${px(grown(entry.inner))} ${tint(entry.inner)}`);
  if(has(entry,"outer"))out.push(`0 0 ${px(entry.outer.size)} ${px(edge+grown(entry.outer))} ${tint(entry.outer)}`);
  if(has(entry,"shadow")){const {x,y,blur}=entry.shadow;out.push(`${px(x)} ${px(y)} ${px(blur)} ${px(edge)} ${tint(entry.shadow)}`)}
  return out;
}
// A shape. box is the size of the node the filter hangs on, defs collects the filters of the page.
const flood=(fx,from,name)=>`<feFlood flood-color="${fx.color}" flood-opacity="${fx.alpha}"/><feComposite in2="${from}" operator="in" result="${name}"/>`;
const soft=(fx,from,scale,name)=>`<feGaussianBlur in="${from}" stdDeviation="${fx.size/2*scale}"/><feComponentTransfer result="${name}"><feFuncA type="linear" slope="${gain(fx)}"/></feComponentTransfer>`;
function filter(id,pad,box,body){
  return `<filter id="${id}" x="${-pad/box.w}" y="${-pad/box.h}" width="${1+2*pad/box.w}" height="${1+2*pad/box.h}" color-interpolation-filters="sRGB">${body}</filter>`;
}
export function aroundCss(entry,scale,box,defs){
  const {outer}=entry,turn=turnOf(entry);
  // The filter turns together with its layer, but the shadow falls the same way for all.
  const shadow=turn&&entry.shadow?{...entry.shadow,...spin(entry.shadow.x,entry.shadow.y,-turn)}:entry.shadow;
  if(!has(entry,"outer")){
    if(!has(entry,"shadow"))return "";
    return `drop-shadow(${shadow.x*scale}px ${shadow.y*scale}px ${shadow.blur/2*scale}px ${tint(shadow)})`;
  }
  const cast=has(entry,"shadow"),edge=edgeOf(entry);
  const pad=(Math.max(outer.size*1.5,cast?shadow.blur*1.5+Math.max(Math.abs(shadow.x),Math.abs(shadow.y)):0)+edge)*scale+4;
  defs.push(filter("around-"+entry.id,pad,box,
    (cast?`<feGaussianBlur in="SourceAlpha" stdDeviation="${shadow.blur/2*scale}"/><feOffset dx="${shadow.x*scale}" dy="${shadow.y*scale}" result="far"/>${flood(shadow,"far","shade")}`:"")
    +soft(outer,"SourceAlpha",scale,"wide")+flood(outer,"wide","light")
    +`<feMerge>${cast?'<feMergeNode in="shade"/>':""}<feMergeNode in="light"/><feMergeNode in="SourceGraphic"/></feMerge>`));
  return `url(#around-${entry.id})`;
}
export function insideCss(entry,scale,box,defs){
  const over=has(entry,"tint")?`<feFlood flood-color="${entry.tint.color}" flood-opacity="${entry.tint.alpha}"/><feComposite in2="SourceGraphic" operator="atop" result="art"/>`:"";
  if(!has(entry,"inner")){
    if(!over)return "";
    defs.push(filter("inside-"+entry.id,4,box,over));
    return `url(#inside-${entry.id})`;
  }
  const fx=entry.inner;
  defs.push(filter("inside-"+entry.id,(fx.size*1.5+edgeOf(entry))*scale+4,box,over+
    `<feComponentTransfer in="SourceAlpha" result="rest"><feFuncA type="linear" slope="-1" intercept="1"/></feComponentTransfer>`
    +soft(fx,"rest",scale,"wide")+flood(fx,"wide","light")
    +`<feComposite in="light" in2="SourceAlpha" operator="in" result="own"/><feMerge><feMergeNode in="${over?"art":"SourceGraphic"}"/><feMergeNode in="own"/></feMerge>`));
  return `url(#inside-${entry.id})`;
}

const blank=like=>{const sheet=document.createElement("canvas");sheet.width=like.width;sheet.height=like.height;return sheet};
// The soft light of a shape, or of everything but the shape.
function light(source,fx,inverse){
  const mask=blank(source),blurred=blank(source),out=blank(source),m=mask.getContext("2d"),b=blurred.getContext("2d"),o=out.getContext("2d");
  if(inverse){m.fillRect(0,0,mask.width,mask.height);m.globalCompositeOperation="destination-out"}
  m.drawImage(source,0,0);
  b.filter=`blur(${fx.size/2}px)`;
  b.drawImage(mask,0,0);
  // Added to itself, the alpha grows by exactly so many times.
  o.globalCompositeOperation="lighter";
  for(let left=gain(fx);left>.001;left--){o.globalAlpha=Math.min(1,left);o.drawImage(blurred,0,0)}
  o.globalAlpha=1;o.globalCompositeOperation="source-in";
  o.fillStyle=tint(fx);o.fillRect(0,0,out.width,out.height);
  return out;
}
const away=10000;
// The shadow alone: what throws it is drawn far to the left of the canvas.
function castAlone(ctx,look,draw){
  ctx.save();
  ctx.shadowColor=look.color;ctx.shadowBlur=look.blur;
  ctx.shadowOffsetX=look.x+away;ctx.shadowOffsetY=look.y;
  // Along the canvas, even when what is drawn is turned: the offset of a shadow does not turn.
  ctx.setTransform(new DOMMatrix([1,0,0,1,-away,0]).multiply(ctx.getTransform()));
  draw();
  ctx.restore();
}
// draw paints on a sheet of its own. box is what it takes, room is free space around it.
async function sheetOf(box,room,draw){
  const left=Math.floor(box.x-room),top=Math.floor(box.y-room),sheet=document.createElement("canvas");
  sheet.width=Math.ceil(box.w+room*2)+1;sheet.height=Math.ceil(box.h+room*2)+1;
  const own=sheet.getContext("2d");
  own.translate(-left,-top);
  await draw(own);
  return {sheet,left,top};
}
export async function paintAround(ctx,entry,box,draw){
  if(!has(entry,"shadow")&&!has(entry,"outer"))return draw(ctx);
  const edge=edgeOf(entry),{shadow,outer}=entry;
  const {sheet,left,top}=await sheetOf(box,edge+2+(has(entry,"outer")?Math.ceil(outer.size*1.5):0),draw);
  if(has(entry,"shadow"))castAlone(ctx,{...shadow,color:tint(shadow)},()=>ctx.drawImage(sheet,left,top));
  if(has(entry,"outer"))ctx.drawImage(light(sheet,outer,false),left,top);
  ctx.drawImage(sheet,left,top);
}
// The colour over a picture. It is laid on a sheet of its own, so what is already on the canvas keeps its colours.
export async function paintTint(ctx,entry,box,draw){
  if(!has(entry,"tint"))return draw(ctx);
  const {sheet,left,top}=await sheetOf(box,1,draw),own=sheet.getContext("2d");
  own.setTransform(1,0,0,1,0,0);own.globalCompositeOperation="source-atop";
  own.fillStyle=tint(entry.tint);own.fillRect(0,0,sheet.width,sheet.height);
  ctx.drawImage(sheet,left,top);
}
// alpha fades the shape together with the light inside it.
export async function paintInside(ctx,entry,box,alpha,draw){
  ctx.save();
  const inner=has(entry,"inner");
  // Faded dots and letters must not let their own contour through, so they are faded together with it.
  if(!inner&&!(!pictured(entry)&&alpha<1&&strokeLook(entry).stroke>0)){
    ctx.globalAlpha=alpha;
    await draw(ctx);
  }else{
    const {sheet,left,top}=await sheetOf(box,Math.ceil((inner?entry.inner.size*1.5:0)+edgeOf(entry))+2,draw);
    if(inner){
      const own=light(sheet,entry.inner,true),o=own.getContext("2d"),s=sheet.getContext("2d");
      o.globalCompositeOperation="destination-in";o.drawImage(sheet,0,0);
      s.setTransform(1,0,0,1,0,0);s.drawImage(own,0,0);
    }
    ctx.globalAlpha=alpha;
    ctx.drawImage(sheet,left,top);
  }
  ctx.restore();
}
// frame(grow) traces the frame of the plate, larger or smaller by so much.
export function paintPlateAround(ctx,entry,frame){
  const edge=edgeOut(entry);
  const cast=(look,grow)=>{
    ctx.save();
    ctx.beginPath();
    ctx.rect(0,0,ctx.canvas.width,ctx.canvas.height);
    frame(0);
    ctx.clip("evenodd");
    castAlone(ctx,look,()=>{ctx.fillStyle="#000";ctx.beginPath();frame(grow);ctx.fill()});
    ctx.restore();
  };
  if(has(entry,"shadow"))cast({...entry.shadow,color:tint(entry.shadow)},edge);
  if(has(entry,"outer"))cast({x:0,y:0,blur:entry.outer.size,color:tint(entry.outer)},edge+grown(entry.outer));
}
export function paintPlateInside(ctx,entry,frame){
  if(!has(entry,"inner"))return;
  const fx=entry.inner,far=fx.size*2+10;
  ctx.save();
  ctx.beginPath();frame(0);ctx.clip();
  castAlone(ctx,{x:0,y:0,blur:fx.size,color:tint(fx)},()=>{
    ctx.fillStyle="#000";ctx.beginPath();
    ctx.rect(entry.x-far,entry.y-far,entry.w+far*2,entry.h+far*2);
    frame(-grown(fx));
    ctx.fill("evenodd");
  });
  ctx.restore();
}

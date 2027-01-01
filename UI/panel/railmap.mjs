// The side view of the custom rails.
import {woodColors} from "./woodmap.mjs";
import {canvasUrl,pngUrl} from "./png.mjs";
const railMaps=new Map();
export const railPaint=style=>{
 if(style&&style.railColorSet){
  const rgb=woodColors[Math.max(0,Math.min(woodColors.length-1,style.railColor||0))];
  return "#"+rgb.toString(16).padStart(6,"0");
 }
 return "#4e5d68";
};
export const railLook=style=>{
 if(!style)return {bar:false,baluster:false,vee:false,cross:false};
 if(style.railFence==="customBaluster")return {bar:false,baluster:true,vee:false,cross:false};
 if(style.railFence==="customDiagonal")return {bar:true,baluster:false,vee:!style.railCross,cross:!!style.railCross};
 if(style.railParts)return {bar:!!style.railBar,baluster:!!style.railBaluster,vee:!!style.railV,cross:!!style.railCross};
 if(style.railFence==="custom")return {bar:true,baluster:false,vee:false,cross:false};
 return {bar:false,baluster:false,vee:false,cross:false};
};
const railInkRgb=color=>{
 const hex=String(color||"#4e5d68").replace("#","");
 const n=parseInt(hex.length===3?hex.split("").map(c=>c+c).join(""):hex,16);
 return Number.isFinite(n)?[n>>16&255,n>>8&255,n&255]:[78,93,104];
};
const paintRail=(look,color,height,step,postStep,midH,w,h)=>{
 const rgba=new Uint8ClampedArray(w*h*4),ink=railInkRgb(color);
 const put=(x,y,r,g,b,a)=>{
  x=Math.round(x);y=Math.round(y);
  if(x<0||y<0||x>=w||y>=h)return;
  const i=(y*w+x)*4,src=a/255,dst=rgba[i+3]/255,out=src+dst*(1-src);
  if(out<=0)return;
  rgba[i]=Math.round((r*src+rgba[i]*dst*(1-src))/out);
  rgba[i+1]=Math.round((g*src+rgba[i+1]*dst*(1-src))/out);
  rgba[i+2]=Math.round((b*src+rgba[i+2]*dst*(1-src))/out);
  rgba[i+3]=Math.round(out*255);
 };
 const fill=(x,y,fw,fh,r,g,b,a=255,clipRight=w)=>{
  const x0=Math.max(0,Math.floor(x)),y0=Math.max(0,Math.floor(y)),x1=Math.min(clipRight,Math.ceil(x+fw)),y1=Math.min(h,Math.ceil(y+fh));
  for(let py=y0;py<y1;py++)for(let px=x0;px<x1;px++)put(px,py,r,g,b,a);
 };
 for(let y=0;y<h;y++){
  const t=h<=1?0:y/(h-1);
  const r=Math.round(0x9a+(0x6a-0x9a)*t),g=Math.round(0xaf+(0x82-0xaf)*t),b=Math.round(0xc0+(0x96-0xc0)*t);
  for(let x=0;x<w;x++){const i=(y*w+x)*4;rgba[i]=r;rgba[i+1]=g;rgba[i+2]=b;rgba[i+3]=255;}
 }
 const ground=h-18,railH=Math.round(52+height*42),top=ground-railH,left=16,right=w-16,span=right-left;
 fill(0,ground,w,h-ground,46,64,78,Math.round(.35*255));
 const postW=8,meters=6.6,px=span/meters,posts=[];
 for(let x=0;left+x*px-postW/2<right;x+=postStep)posts.push(left+x*px);
 fill(left,top,span,7,ink[0],ink[1],ink[2],255,right);
 const midY=ground-railH*(midH/height);
 if(look.bar)fill(left,midY,span,6,ink[0],ink[1],ink[2],255,right);
 const line=(x0,y0,x1,y1)=>{
  const steps=Math.max(1,Math.ceil(Math.hypot(x1-x0,y1-y0)));
  for(let i=0;i<=steps;i++){
   const x=x0+(x1-x0)*i/steps,y=y0+(y1-y0)*i/steps;
   fill(x-1.5,y-1.5,3,3,ink[0],ink[1],ink[2],255,right);
  }
 };
 if(look.vee||look.cross){
  const mid=midY,high=top+7;
  for(let i=0;i<posts.length-1;i++){
   const a=posts[i],b=posts[i+1];
   if(Math.abs(b-a)<2)continue;
   if(look.cross){line(a,mid,b,high);line(a,high,b,mid);}
   if(look.vee){const c=(a+b)*.5;line(a,high,c,mid);line(c,mid,b,high);}
  }
 }
 if(look.baluster){
  for(let x=step;left+x*px-1.6<right;x+=step){
   const pxAt=left+x*px;
   if(posts.some(p=>Math.abs(p-pxAt)<postW))continue;
   fill(pxAt-1.6,top+7,3.2,ground-top-11,ink[0],ink[1],ink[2],255,right);
  }
 }
 for(const x of posts)fill(x-postW/2,top-5,postW,ground-(top-5),ink[0],ink[1],ink[2],255,right);
 return rgba;
};
export const railMap=(style,color)=>{
 if(!style||typeof document==="undefined"||!document.createElement)return "";
 const look=railLook(style);
 const baluster=look.baluster;
 const height=Math.max(.5,Math.min(1.6,Number(style.railHeight)||1.05));
 const step=baluster?Math.max(.20,Math.min(.50,Number(style.railStep)||.25)):Math.max(.8,Math.min(3,Number(style.railStep)||2));
 const postStep=baluster?Math.max(.8,Math.min(3,Number(style.railPostStep)||2.2)):step;
 const midH=Math.max(.18,Math.min(height-.18,Number(style.railMid)||height*.48));
 const key=[color,look.bar?"m":"",baluster?"b":"",look.vee?"v":"",look.cross?"x":"",height.toFixed(2),midH.toFixed(2),step.toFixed(2),postStep.toFixed(2)].join("|");
 if(railMaps.has(key))return railMaps.get(key);
 const w=240,h=150;
 let canvas=null,ctx=null,rgba=null;
 try{
  if(typeof document!=="undefined"&&document.createElement){
   canvas=document.createElement("canvas");
   if(canvas&&canvas.getContext){
    canvas.width=w;canvas.height=h;
    ctx=canvas.getContext("2d");
   }
  }
  if(ctx){
   const wash=ctx.createLinearGradient(0,0,0,h);
   wash.addColorStop(0,"#9aafc0");
   wash.addColorStop(1,"#6a8296");
   ctx.fillStyle=wash;ctx.fillRect(0,0,w,h);
   const ground=h-18,railH=Math.round(52+height*42),top=ground-railH,left=16,right=w-16,span=right-left;
   ctx.fillStyle="rgba(46,64,78,.35)";ctx.fillRect(0,ground,w,h-ground);
   ctx.fillStyle=color;
   const postW=8,meters=6.6,px=span/meters;
   const posts=[];
   for(let x=0;left+x*px-postW/2<right;x+=postStep)posts.push(left+x*px);
   ctx.save();
   ctx.beginPath();ctx.rect(0,0,right,h);ctx.clip();
   ctx.fillRect(left,top,span,7);
   const midY=ground-railH*(midH/height);
   if(look.bar)ctx.fillRect(left,midY,span,6);
   if(look.vee||look.cross){
    const mid=midY, high=top+7;
    ctx.strokeStyle=color;ctx.lineWidth=3;ctx.lineCap="round";
    for(let i=0;i<posts.length-1;i++){
     const a=posts[i],b=posts[i+1];
     if(Math.abs(b-a)<2)continue;
     if(look.cross){
      ctx.beginPath();ctx.moveTo(a,mid);ctx.lineTo(b,high);ctx.stroke();
      ctx.beginPath();ctx.moveTo(a,high);ctx.lineTo(b,mid);ctx.stroke();
     }
     if(look.vee){
      const c=(a+b)*.5;
      ctx.beginPath();ctx.moveTo(a,high);ctx.lineTo(c,mid);ctx.stroke();
      ctx.beginPath();ctx.moveTo(c,mid);ctx.lineTo(b,high);ctx.stroke();
     }
    }
   }
   if(baluster){
    for(let x=step;left+x*px-1.6<right;x+=step){
     const pxAt=left+x*px;
     if(posts.some(p=>Math.abs(p-pxAt)<postW))continue;
     ctx.fillRect(pxAt-1.6,top+7,3.2,ground-top-11);
    }
   }
   for(const x of posts)ctx.fillRect(x-postW/2,top-5,postW,ground-(top-5));
   ctx.restore();
   if(typeof ctx.getImageData==="function"){
    try{rgba=ctx.getImageData(0,0,w,h).data;}catch{}
   }
  }
  if(!rgba)rgba=paintRail(look,color,height,step,postStep,midH,w,h);
  const url=canvas?canvasUrl(canvas,rgba,w,h):pngUrl(w,h,rgba);
  railMaps.set(key,url);
  return url;
 }catch(error){
  console.error("[PierBuilder] rail map",error);
  railMaps.set(key,"");
  return "";
 }
};

/*!
 * Cities: Skylines II UI Module
 * Id: PierBuilder
 * Author: PierBuilder
 * Version: 0.9.10
 * Dependencies:
 */
import {warpKnotGrain,woodKnot,woodNoise} from "./PierBuilderKnotGrain.mjs";
const R=window.React, api=window["cs2/api"], ui=window["cs2/ui"];
const binding=api.bindValue("PierBuilder","state","{}"),wordsBinding=api.bindValue("PierBuilder","words","{}");
// The panel is written in Russian. `h` translates a text where it is shown, so titles that serve as keys, saved names and commands stay the same.
// The dictionary is lang/<language>.json, sent by the game; without it the panel is Russian. The other side is src/Words.cs, Tests/words.json keeps the two alike.
const russian=/[А-Яа-яЁё]/;
let spoken={raw:null,exact:null,forms:[],known:new Map()};
const speak=raw=>{
 if(raw===spoken.raw)return;
 let words=null;
 try{words=(typeof raw==="string"?JSON.parse(raw):raw)?.words}catch{}
 const exact=words&&typeof words==="object"?new Map(Object.entries(words)):null;
 const forms=[...exact||[]].filter(([ask])=>/\{\d#?\}/.test(ask)).map(([ask,say])=>{
  // {0#} takes only what begins with a digit, so that "Вход {0#}" leaves a name like "Вход в порт" alone.
  const parts=ask.split(/\{\d#?\}/),holes=ask.match(/\{\d#?\}/g);
  return {ask:new RegExp("^"+parts.map((part,i)=>part.replace(/[.*+?^${}()|[\]\\]/g,"\\$&")+(!holes[i]?"":holes[i].endsWith("#}")?"([-+]?\\d[^]*?)":"([^]+?)")).join("")+"$"),say,weight:parts.join("").length};
 }).sort((a,b)=>b.weight-a.weight);
 spoken={raw,exact,forms,known:new Map()};
};
const say=text=>{
 if(!spoken.exact||typeof text!=="string"||!russian.test(text))return text;
 const before=spoken.known.get(text);
 if(before!==undefined)return before;
 const said=findWords(text)??text;
 if(spoken.known.size>2000)spoken.known.clear();
 spoken.known.set(text,said);
 return said;
};
const fillWords=text=>{
 for(const form of spoken.forms){
  const match=form.ask.exec(text);
  if(match)return form.say.replace(/\{(\d)\}/g,(_,i)=>{const part=match[Number(i)+1];return russian.test(part)?say(part):part.replace(/(\d),(\d)/g,"$1.$2")});
 }
 return null;
};
const findWords=text=>{
 const whole=spoken.exact.get(text);
 if(whole!==undefined)return whole;
 const bare=text.trim();
 if(bare.length<text.length){const at=text.indexOf(bare);return text.slice(0,at)+say(bare)+text.slice(at+bare.length)}
 if(text.includes(" · "))return text.split(" · ").map(say).join(" · ");
 const found=fillWords(text);
 if(found!==null)return found;
 // In the middle of a sentence the same words begin with a small letter.
 const big=text.charAt(0).toUpperCase()+text.slice(1);
 if(big===text)return null;
 const other=spoken.exact.get(big)??fillWords(big);
 return other===null?null:other.charAt(0).toLowerCase()+other.slice(1);
};
// A number with the decimal sign of the language.
const dec=value=>spoken.exact?String(value):String(value).replace(".",",");
const told=node=>typeof node==="string"?say(node):Array.isArray(node)&&node.some(item=>typeof item==="string")?node.map(told):node;
const h=(tag,props,...children)=>{
 if(!spoken.exact)return R.createElement(tag,props,...children);
 if(typeof tag==="string"&&props)for(const key of ["title","placeholder"])if(props[key])props={...props,[key]:say(props[key])};
 return R.createElement(tag,props,...children.map(told));
};
// For the tests.
export const language={speak,say};
// overWater, moorStep, pileHeight and loungers have no value of their own: NaN means that the game did not send it.
const defaults={overWater:NaN,moorPosts:true,guidePiles:true,pileHeight:NaN,moorStep:NaN,moorHeight:.6,loungers:NaN,loungerLayout:0,loungerStep:2.5,loungerRows:1,loungerTurn:0,loungerNoise:0,loungerShift:0,loungerGap:0,loungerEdge:false,parasols:false,parasolKinds:0,level:0,walkWidth:5,tileSize:50,attraction:0,park:false,walking:true,width:.85,gap:.04,rim:.80,thickness:.18,spacing:5,diameter:.34,color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,seating:0,randomSeats:false,tone:-30,shade:100,shade2:100,shade3:100,rail:false,railCross:false,railParts:false,railBar:false,railBaluster:false,railV:false,openEntry:true,railHeight:1.05,railMid:.504,railStep:2,railPostStep:2.2,seatSpacing:5,skipChance:25,entryWidth:4,climb:0,posts:true,braceHeight:2.4,braces:true,variation:true,randomShades:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureKnotSize:3,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,textureSlot:0,textureColor:true,postTextureTurn:false,postTextureGrain:4,postTextureKnots:5,postTextureKnotSize:3,postTextureNoise:3,postTextureWave:3,postTextureSharp:3,postTexturePhoto:0,postTextureScale:1,postTextureSlot:0,postTextureColor:true,railFence:"FenceCityParkHigh01",railColor:1,railColorSet:false};
const presetTextures=[{name:"Мелкое",preset:true,photo:1,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:2,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Сосна",preset:true,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:0,grain:3,knots:4,knotSize:3,noise:4,wave:3,sharp:4,scale:1},{name:"Кедр",preset:true,photo:0,grain:2,knots:2,knotSize:3,noise:2,wave:4,sharp:3,scale:1},{name:"Тик",preset:true,photo:0,grain:3,knots:1,knotSize:3,noise:5,wave:2,sharp:3,scale:1},{name:"Ясень",preset:true,photo:0,grain:1,knots:0,knotSize:3,noise:2,wave:5,sharp:4,scale:1}];
const textureSrc=card=>card.photo===1?"woodFine.jpg":card.photo===2?"woodOak.jpg":"";
const woodColors=[0xE3BE8A,0xAB7749,0x865332,0x593728,0x9D9485,0x485055,0xC56A3C,0xF0E0C4];
const boardPaint=(style,posts)=>{
 const look=style||{};
 const id=Math.max(0,Math.min(woodColors.length-1,look.color??1));
 const rgb=woodColors[id];
 let r=((rgb>>16)&255)/255,g=((rgb>>8)&255)/255,b=(rgb&255)/255;
 const value=boardToneValue(look,0),amount=Math.min(1,Math.abs(value)/100),target=value<0?0:1;
 r+=(target-r)*amount;g+=(target-g)*amount;b+=(target-b)*amount;
 const shade=posts?.58:1;
 return [r*shade,g*shade,b*shade];
};
const texturePreview=(card,tint)=>{
 const file=textureSrc(card);
 if(file)return {src:"coui://ui-mods/images/pierbuilder/"+file,gen:false,color:!tint};
 const map=woodMap(card,tint);
 return map?{src:map,gen:true,color:!!tint}:null;
};
const woodMaps=new Map();
const crcTable=(()=>{const table=new Uint32Array(256);for(let n=0;n<256;n++){let c=n;for(let k=0;k<8;k++)c=c&1?0xedb88320^(c>>>1):c>>>1;table[n]=c;}return table;})();
const crc32=(bytes,start,end)=>{let c=0xffffffff;for(let i=start;i<end;i++)c=crcTable[(c^bytes[i])&255]^(c>>>8);return (c^0xffffffff)>>>0;};
const b64=bytes=>{
 const chars="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";
 let out="";
 for(let i=0;i<bytes.length;i+=3){
  const a=bytes[i],b=i+1<bytes.length?bytes[i+1]:0,c=i+2<bytes.length?bytes[i+2]:0,n=(a<<16)|(b<<8)|c;
  out+=chars[(n>>18)&63]+chars[(n>>12)&63]+(i+1<bytes.length?chars[(n>>6)&63]:"=")+(i+2<bytes.length?chars[n&63]:"=");
 }
 return out;
};
const pngChunk=(type,data)=>{
 const chunk=new Uint8Array(12+data.length);
 chunk[0]=data.length>>>24;chunk[1]=data.length>>>16&255;chunk[2]=data.length>>>8&255;chunk[3]=data.length&255;
 for(let i=0;i<4;i++)chunk[4+i]=type.charCodeAt(i);
 chunk.set(data,8);
 const crc=crc32(chunk,4,8+data.length);
 chunk[8+data.length]=crc>>>24;chunk[9+data.length]=crc>>>16&255;chunk[10+data.length]=crc>>>8&255;chunk[11+data.length]=crc&255;
 return chunk;
};
const pngUrl=(width,height,rgba)=>{
 const raw=new Uint8Array((width*4+1)*height);
 for(let y=0;y<height;y++){raw[y*(width*4+1)]=0;raw.set(rgba.subarray(y*width*4,(y+1)*width*4),y*(width*4+1)+1);}
 const blocks=[];
 for(let offset=0;offset<raw.length;){
  const len=Math.min(65535,raw.length-offset),block=new Uint8Array(5+len);
  block[0]=offset+len>=raw.length?1:0;block[1]=len&255;block[2]=len>>8;block[3]=~len&255;block[4]=(~len>>8)&255;
  block.set(raw.subarray(offset,offset+len),5);blocks.push(block);offset+=len;
 }
 let zlen=6;for(const block of blocks)zlen+=block.length;
 const z=new Uint8Array(zlen);z[0]=0x78;z[1]=0x01;let p=2;
 for(const block of blocks){z.set(block,p);p+=block.length;}
 let a=1,b=0;for(let i=0;i<raw.length;i++){a=(a+raw[i])%65521;b=(b+a)%65521;}
 z[p++]=b>>8;z[p++]=b&255;z[p++]=a>>8;z[p]=a&255;
 const ihdr=new Uint8Array(13);
 ihdr[0]=width>>>24;ihdr[1]=width>>>16&255;ihdr[2]=width>>>8&255;ihdr[3]=width&255;
 ihdr[4]=height>>>24;ihdr[5]=height>>>16&255;ihdr[6]=height>>>8&255;ihdr[7]=height&255;
 ihdr[8]=8;ihdr[9]=6;
 const parts=[new Uint8Array([137,80,78,71,13,10,26,10]),pngChunk("IHDR",ihdr),pngChunk("IDAT",z),pngChunk("IEND",new Uint8Array())];
 let size=0;for(const part of parts)size+=part.length;
 const png=new Uint8Array(size);let at=0;for(const part of parts){png.set(part,at);at+=part.length;}
 return "data:image/png;base64,"+b64(png);
};
const canvasUrl=(canvas,rgba,width,height)=>{
 if(typeof canvas.toDataURL==="function"){
  try{const url=canvas.toDataURL("image/png");if(url)return url;}catch{}
 }
 return rgba?pngUrl(width,height,rgba):"";
};
const woodMap=(card,tint)=>{
 if(!card||typeof document==="undefined"||!document.createElement)return "";
 const grainStep=Math.max(1,Math.min(4,card.grain||4)),knots=Math.max(0,Math.min(5,card.knots??5)),knotSize=Math.max(1,Math.min(6,card.knotSize||3));
 const noiseStep=Math.max(1,Math.min(10,card.noise||3)),waveStep=Math.max(1,Math.min(6,card.wave||3)),sharpStep=Math.max(1,Math.min(6,card.sharp||3));
 const scale=[.1,.2,.25,.5,.75,1].reduce((best,step)=>Math.abs(step-(card.scale||1))<Math.abs(best-(card.scale||1))?step:best,1);
 const key=[grainStep,knots,knotSize,noiseStep,waveStep,sharpStep,scale,tint?tint.map(v=>v.toFixed(3)).join(","):""].join(":");
 if(woodMaps.has(key))return woodMaps.get(key);
 const canvas=document.createElement("canvas");
 if(!canvas.getContext){woodMaps.set(key,"");return "";}
 const size=160;canvas.width=canvas.height=size;
 const ctx=canvas.getContext("2d");
 if(!ctx){woodMaps.set(key,"");return "";}
 const grainHz=[22,30,38,46][grainStep-1],fineHz=2*Math.round(grainHz*(59/46)),fiberHz=grainHz*(28/46);
 const chaos=[.2,.55,1,1.7,2.5,3.4,4.4,5.5,6.7,8][noiseStep-1],wave=[.018,.036,.055,.080,.110,.145][waveStep-1],sharp=[.55,.78,1,1.28,1.62,2.05][sharpStep-1];
 const rgba=new Uint8ClampedArray(size*size*4);
 try{
  for(let y=0;y<size;y++)for(let x=0;x<size;x++){
   const u=.5+(x/size-.5)*scale,v=.5+(y/size-.5)*scale;
   const [wu,wv]=warpKnotGrain(u,v,knots,knotSize);
   const bend=wave*(.5+woodNoise(wu,wv,.5,.5,113))*Math.sin(wu*Math.PI*4+5*(woodNoise(wu,wv,.625,.375,71)-.5));
   const warp=(woodNoise(wu,wv,3.1,1.7)*.045+woodNoise(wu,wv,9.4,4.2)*.012)*chaos;
   const sine=Math.sin((wv+bend+warp)*Math.PI*grainHz);
   const grain=.5+.5*sine;
   const fine=.5+.5*Math.sin((wv+bend+warp*1.8)*Math.PI*fineHz+woodNoise(wu,wv,18,18)*2.4*chaos);
   const fiber=woodNoise(wu,wv,2.2,fiberHz);
   const knot=woodKnot(u,v,knots,knotSize);
   const tone=Math.max(0,Math.min(1,.5+((.78+.16*grain+.05*fine+.04*fiber-.38*knot)-.5)*sharp));
   const gray=Math.round(tone*255),i=(y*size+x)*4;
   rgba[i]=tint?Math.round(gray*tint[0]):gray;
   rgba[i+1]=tint?Math.round(gray*tint[1]):gray;
   rgba[i+2]=tint?Math.round(gray*tint[2]):gray;
   rgba[i+3]=255;
  }
  if(typeof ctx.createImageData==="function"&&typeof ctx.putImageData==="function"&&typeof canvas.toDataURL==="function"){
   const image=ctx.createImageData(size,size);image.data.set(rgba);ctx.putImageData(image,0,0);
  }
  const url=canvasUrl(canvas,rgba,size,size);
  woodMaps.set(key,url);
  return url;
 }catch(error){
  console.error("[PierBuilder] wood map",error);
  woodMaps.set(key,"");
  return "";
 }
};
const toneValue=shade=>{
  shade=shade??-20;
  if(shade<=-20)return -50+50*(shade+70)/50;
  return 50*(shade+20)/70;
};
const boardToneValue=(style,slot)=>{
  const look=style?.style||style||{};
  const shade=slot===2?look.shade3:slot===1?look.shade2:look.shade;
  return toneValue(look.tone??-30)+(shade??100)-100;
};
const toned=(src,value,pic)=>{
  const amount=Math.min(1,Math.abs(value)/100);
  return h("span",{className:"pb-tonepic "+pic},
    h("img",{src,className:"pb-toneimg"}),
    h("span",{className:"pb-tonewash",style:{background:value<0?"#000":"#fff",opacity:amount}}));
};
const railMaps=new Map();
const railPaint=style=>{
 if(style&&style.railColorSet){
  const rgb=woodColors[Math.max(0,Math.min(woodColors.length-1,style.railColor||0))];
  return "#"+rgb.toString(16).padStart(6,"0");
 }
 return "#4e5d68";
};
const railLook=style=>{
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
const railMap=(style,color)=>{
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
const boatSizes=[["small","Малые","до 9 м","boatSmall"],["medium","Средние","9–18 м","boat"],["large","Крупные","от 18 м","boatLarge"]];
const moorSides=[["left","Слева","moorLeft"],["both","Обе стороны","moorBoth"],["right","Справа","moorRight"]];
const berthBlocks={deck:"занято настилом",passage:"нужно проходу",boat:"занято другим судном",land:"суша",shallow:"мелко",unknownDepth:"глубина неизвестна",unknownDraft:"осадка неизвестна"};
const marinaNotes={
 noModels:()=>"Моделей судов не найдено. Пирс останется без судов. Проверьте, включён ли пакет с судами.",
 onlyLarge:()=>"Малых и средних судов нет. Крупные сами не подставляются: включите их, если они подходят.",
 noTypes:()=>"Выберите хотя бы одно судно. Пока пирс останется без судов.",
 missing:n=>"Недоступных моделей: "+n+". Их места сохранены, суда вернутся вместе с пакетом.",
 changed:n=>"Изменились размеры моделей: "+n+". Нажмите на карточку, чтобы пересчитать места.",
 unknownDraft:n=>"Осадка неизвестна у моделей: "+n+". Такие суда не ставятся.",
 noRoom:()=>"Край слишком короткий для выбранных судов.",
 unknownDepth:()=>"Глубина под частью мест неизвестна. Эти места закрыты.",
 allBlocked:()=>"Свободных мест нет."
};
// The other side of MarinaState in src/MarinaPanel.cs. Without a pontoon there is nothing to show.
const marinaOf=raw=>{
 if(!raw||typeof raw!=="object"||typeof raw.selected!=="string")return null;
 const list=(value,good)=>Array.isArray(value)?value.filter(item=>item&&typeof item==="object"&&good(item)):[];
 const whole=value=>Number.isFinite(value)?Math.max(0,Math.round(value)):0;
 const counted=value=>list(value,item=>typeof item.id==="string"&&item.count>0);
 return {selected:raw.selected,on:!!raw.on,alongside:!!raw.alongside,random:!!raw.random,around:!!raw.around,
  side:moorSides.some(([id])=>id===raw.side)?raw.side:"both",
  interval:Number.isFinite(raw.interval)?raw.interval:3,fill:Math.min(100,whole(raw.fill)),
  sections:list(raw.sections,item=>typeof item.id==="string"),
  sizes:list(raw.sizes,item=>typeof item.id==="string"),
  // From the shortest to the longest. The order of the game decides which boat gets which place, so it is left alone there.
  boats:list(raw.boats,item=>typeof item.key==="string").sort((a,b)=>(a.length||0)-(b.length||0)||String(a.name||"").localeCompare(String(b.name||""))),
  places:whole(raw.places),capacity:whole(raw.capacity),filled:whole(raw.filled),visible:whole(raw.visible),
  blocked:counted(raw.blocked).filter(item=>berthBlocks[item.id]),notes:counted(raw.notes).filter(item=>marinaNotes[item.id])};
};
// A thumbnail that is absent or does not load gives way to the common boat glyph.
function BoatPic({src,glyph="boat"}){
 const [failed,setFailed]=R.useState(false);
 const real=!!src&&!failed;
 return h("img",{src:real?src:asset(glyph),alt:"",className:"pb-boatpic"+(real?"":" pb-boatglyph"),onError:()=>{if(real)setFailed(true)}});
}
const fallbackRails=[
 {id:"custom",label:"Кастомные перила",icon:"rail"},
 {id:"customBaluster",label:"Кастомные балясины",icon:"customBaluster"},
 {id:"customDiagonal",label:"Кастомные диагонали",icon:"customDiagonal"},
 {id:"FenceCityParkHigh01",label:"Парковые перила",icon:"cityParkHigh",channels:true},
 {id:"FenceCityParkLow01",label:"Низкие парковые перила",icon:"cityParkLow",channels:true},
 {id:"FenceResidentialLow01",label:"Штакетник",icon:"picketLow"},
 {id:"FenceResidentialLow02",label:"Низкая металлическая ограда",icon:"metalLow"},
 {id:"FenceResidentialHigh01",label:"Высокий деревянный забор",icon:"woodHigh"},
 {id:"FenceResidentialHigh02",label:"Высокая металлическая ограда",icon:"metalHigh"}
];
function useState(){
 const raw=api.useValue(binding);
 speak(api.useValue(wordsBinding));
 try {
   const state=typeof raw==="string"?JSON.parse(raw):raw;
   if(!state || !state.ready)return {};
   const style={...defaults};
   for(const k of Object.keys(style)){
      const v=state.style && state.style[k];
   if(typeof v===typeof style[k] && (typeof v!=="number"||Number.isFinite(v)))style[k]=v;
    }
   const railTypes=Array.isArray(state.railTypes)&&state.railTypes.length>1?state.railTypes:fallbackRails;
   const styles=Array.isArray(state.styles)?state.styles.filter(item=>item&&Number.isFinite(item.color)):[];
   const woodNames=names.map((name,i)=>state.woodNames&&typeof state.woodNames[i]==="string"&&state.woodNames[i]?state.woodNames[i]:name);
   const namingKind=state.namingKind==="wood"||state.namingKind==="style"?state.namingKind:"";
   return {...state,marina:marinaOf(state.marina),style,railTypes,styles,woodNames,namingKind,namingIndex:Number.isFinite(state.namingIndex)?state.namingIndex:-1,makingStyle:!!state.makingStyle,styleSlot:Number.isFinite(state.styleSlot)?state.styleSlot:-1,readyWood:Number.isFinite(state.readyWood)?state.readyWood:(!style.twoBoards?style.color:-1),area:Number(state.area)||0,height:Number(state.height)||0,count:Number(state.count)||0,status:typeof state.status==="string"?state.status:""};
 }catch{return {}}
}
class Guard extends R.Component{
 constructor(props){super(props);this.state={failed:false}}
 static getDerivedStateFromError(){return {failed:true}}
 componentDidCatch(error){console.error("[PierBuilder] Panel disabled",error);try{send("out")}catch{}}
 render(){return this.state.failed?null:this.props.children}
}
const protectedView=View=>function PierBoundary(){return h(Guard,null,h(View,null))};
function send(key){api.trigger("PierBuilder","action",key)}
const hover={onMouseEnter:()=>send("over"),onMouseLeave:()=>send("out")};
const asset=id=>"coui://ui-mods/images/pierbuilder/"+id+".svg";
function icon(id,size=16){if(id==="railPostStep")id="railStep";return h("img",{src:asset(id),style:{width:size+"rem",height:size+"rem",marginRight:"6rem",flexShrink:0}})}
function closeMark(){return h("img",{src:asset("close"),style:{width:"14rem",height:"14rem",margin:0,flexShrink:0}})}
function caption(id,label){return h("div",{style:row},icon(id,16),text(label))}
const row={display:"flex",flexDirection:"row",alignItems:"center"};
const split={...row,justifyContent:"space-between"};
const line=(...items)=>h("div",{style:{...split,minHeight:"28rem"}},...items);
const text=(str,color="#d4e5ee")=>h("div",{style:{fontSize:"14rem",color}},str);
function btn(label,action,selected=false,id,count){
 return h("button",{className:"pb5-button"+(selected?" pb5-active":""),onClick:()=>typeof action==="function"?action():send(action)},id?icon(id):null,label,count!=null&&div("pb-entrycount",String(count)))
}
function Launcher(){
 const t=useState();if(!t.ready)return null;
 const Button=ui.FloatingButton||ui.Button;
 return h("div",{...hover,style:row},Button?h(Button,{variant:"floating",src:asset("pier"),selected:t.active,onSelect:()=>send("toggle"),tooltipLabel:"Пирс  ·  Ctrl + Alt + P"}):btn("Пирс","toggle",t.active,"pier"))
}


const names=["Сосна","Дуб","Тик","Орех","Ясень","Графит","Кедр","Берёза"];
export function sliderValue(x,left,width,min,max,step){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return Math.min(max,Math.max(min,Number((min+Math.round(fraction*(max-min)/step)*step).toFixed(4))));
}
export const tileSteps=[0,1,2,4,5,10,15,20,25,50,100,125,150,175,200,250,300];
export function nearestStep(steps,value){
 let best=steps[0];
 for(const step of steps)if(Math.abs(step-value)<Math.abs(best-value)-1e-6)best=step;
 return best;
}
export function sliderStep(x,left,width,steps){
 const fraction=Math.max(0,Math.min(1,(x-left)/Math.max(1,width)));
 return steps[Math.round(fraction*(steps.length-1))];
}
const railRow=32;
// How far over the water a pontoon can stand, in metres.
const waterLow=.15,waterHigh=1;
function railQuery(value){return typeof value==="string"?value.trim().toLowerCase():""}
function railMatches(item,query){
 const q=railQuery(query);
 if(!q)return true;
 return say(String(item.label||"")).toLowerCase().includes(q)||String(item.id||"").toLowerCase().includes(q);
}
function customRail(id){return id==="custom"||id==="customBaluster"||id==="customDiagonal"}
function railPicker(types,selected,style,setHint,query,setQuery,offset,setOffset,drag,open,setOpen,onCustom,box,room){
 const prefabs=(types||[]).filter(item=>!customRail(item.id));
 const prefabOn=!customRail(selected);
 const items=prefabs.filter(item=>railMatches(item,query));
 const full=Math.max(railRow,items.length*railRow+4),view=Math.min(room||full,full);
 const max=full-view>1?full-view:0;
 const top=Math.min(max,Math.max(0,typeof offset==="number"?offset:0));
 const thumb=max<=0?100:Math.max(18,100*view/Math.max(view,items.length*railRow+4));
 const thumbTop=max<=0?0:(100-thumb)*top/max;
 function setTop(value){setOffset(Math.max(0,Math.min(max,value)))}
 function type(e){setQuery(e&&e.target?e.target.value:"");setOffset(0)}
 function wheel(e){
   if(max<=0)return;
   if(e.preventDefault)e.preventDefault();
   if(e.stopPropagation)e.stopPropagation();
   setTop(top+(e.deltaY||0));
 }
 function start(e){
   if(e.button!==0||max<=0)return;
   e.preventDefault();e.stopPropagation();
   if(drag.current)drag.current();
   const rect=e.currentTarget.getBoundingClientRect();
   const height=rect.height||view;
   function move(ev){
     const y=Math.max(0,Math.min(1,(ev.clientY-rect.top)/Math.max(1,height)));
     setTop(y*max);
   }
   function clear(){
     window.removeEventListener("mousemove",move);
     window.removeEventListener("mouseup",clear);
     window.removeEventListener("blur",clear);
     drag.current=null;
   }
   drag.current=clear;
   window.addEventListener("mousemove",move);
   window.addEventListener("mouseup",clear);
   window.addEventListener("blur",clear);
   move(e);
 }
 const current=prefabOn?selected:((prefabs[0]&&prefabs[0].id)||"FenceCityParkHigh01");
 const toggle=(id,label,glyph)=>h("button",{key:id,title:label,className:"pb5-button"+(selected===id?" pb5-active":""),
   onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),
   onClick:()=>{setOpen(false);send("railType:"+id)}},icon(glyph,16));
 const look=railLook(style);
 const part=(key,label,glyph,on)=>h("button",{key,title:label,className:"pb5-button"+(!prefabOn&&on?" pb5-active":""),
   onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),
   onClick:()=>{setOpen(false);onCustom?.();send(key)}},icon(glyph,16));
 const buttons=div("pb-railpick",
   div("pb-rails",
     part("railBar","Средняя перекладина","railMid",look.bar),
     part("railBaluster","Балясины","customBaluster",look.baluster),
     part("railV","V-образные","customDiagonal",look.vee),
     part("railCross","X-образные","railCross",look.cross),
     // While its list is open, the button is a tab of that window: one outline goes around both.
    div("pb-railtab",open&&style&&style.rail&&div("pb-railtabedge"),h("button",{title:"Перила из префабов",className:"pb5-button pb-railprefab"+(prefabOn?" pb5-active":""),
       onMouseEnter:()=>setHint("Перила из префабов"),onMouseLeave:()=>setHint(""),
       onClick:()=>{if(open){setOpen(false);return}setOpen(true);send("closeTexture");send("railType:"+current)}},icon("railPrefab",16)))));
 const picker=!open?null:div("pb-column pb-side pb-railwin",div("pb-railframe"),
   h("div",{className:"pb-sidehead"},div("pb-heading","Перила"),
     h("button",{className:"pb-close",title:"Закрыть",onClick:()=>setOpen(false)},closeMark())),
   div("pb-railbody",
     h("input",{className:"pb-filter",type:"text",value:typeof query==="string"?query:"",placeholder:"Фильтр",
       onChange:type,onInput:type,
       onMouseDown:e=>{if(e.stopPropagation)e.stopPropagation()},
       onKeyDown:e=>{if(e.stopPropagation)e.stopPropagation()}}),
     h("div",{className:"pb-fencerow",style:{height:full+"rem"}},
       h("div",{className:"pb-fences",ref:box,onWheel:wheel},
         items.length?h("div",{className:"pb-fenceitems",style:{top:(-top)+"rem"}},
           ...items.map(item=>h("button",{key:item.id,title:item.label,className:"pb5-button"+(selected===item.id?" pb5-active":""),
             onMouseEnter:()=>setHint(item.label),onMouseLeave:()=>setHint(""),
             onClick:()=>send("railType:"+item.id)},icon(item.icon||"rail",22),item.label)))
         :div("pb-fenceempty","Ничего не найдено")),
       max>0&&h("div",{className:"pb-fencescroll",title:"Прокрутка",onMouseDown:start},
         h("div",{className:"pb-fencethumb",style:{height:thumb+"%",top:thumbTop+"%"}})))));
 return [buttons,picker];
}
// How many pixels one rem takes, by the price block of a known width.
const remOf=node=>{
 const costs=node?.closest?.(".pb-body")?.querySelector?.(".pb-costs");
 return costs?costs.getBoundingClientRect().width/312:0;
};
// The game lays a new block out a frame or two later, so the sizes are read again then. They only set the scroll bar: the heights are in the CSS.
function keepFit(fit){
 let frame=0;
 const next=left=>{if(window.requestAnimationFrame)frame=window.requestAnimationFrame(()=>{fit(left===1);if(left>1)next(left-1)})};
 fit();next(2);
 window.addEventListener("resize",fit);
 return ()=>{window.removeEventListener("resize",fit);if(frame&&window.cancelAnimationFrame)window.cancelAnimationFrame(frame)};
}
// A whole accordion under one scroll: the headings move away together with the sections. The CSS cuts it from the first frame.
// "open" lists the open sections. One that has just been opened is brought into sight.
function FoldScroll({open,children}){
 const view=R.useRef(null),inner=R.useRef(null),drag=R.useRef(null),was=R.useRef(null),aim=R.useRef(""),at=R.useRef(0);
 const [size,setSize]=R.useState({full:0,room:0});
 const [offset,setOffset]=R.useState(0);
 R.useEffect(()=>()=>{if(drag.current)drag.current()},[]);
 R.useEffect(()=>{
  const now=open.split("|");
  if(was.current)aim.current=now.find(title=>title&&!was.current.includes(title))||"";
  was.current=now;
 },[open]);
 R.useEffect(()=>keepFit(settled=>{
  const scale=remOf(view.current),node=inner.current;
  if(!(scale>0)||!node)return;
  const box=node.getBoundingClientRect(),full=box.height/scale,room=view.current.getBoundingClientRect().height/scale;
  if(!(room>0))return;
  if(Math.abs(full-size.full)>.5||Math.abs(room-size.room)>.5)setSize({full,room});
  if(settled!==true||!aim.current)return;
  const heads=[...node.children].filter(item=>String(item.className).includes("pb-foldhead"));
  const i=heads.findIndex(item=>item.querySelector(".pb-fold")?.title===say(aim.current)),place=item=>(item.getBoundingClientRect().top-box.top)/scale;
  aim.current="";
  if(i<0)return;
  const from=place(heads[i]),to=heads[i+1]?place(heads[i+1]):full;
  if(from<at.current||to>at.current+room)setOffset(Math.max(0,Math.min(from,to-room)));
 }));
 const cut=size.full>size.room+1,most=cut?size.full-size.room:0,top=Math.min(most,Math.max(0,offset));
 at.current=top;
 const thumb=cut?Math.max(18,100*size.room/size.full):100;
 const wheel=e=>{
  if(!cut)return;
  e.preventDefault?.();e.stopPropagation?.();
  setOffset(Math.max(0,Math.min(most,top+(e.deltaY||0))));
 };
 const start=e=>{
  if(e.button!==0||!cut)return;
  e.preventDefault();e.stopPropagation();
  if(drag.current)drag.current();
  const rect=e.currentTarget.getBoundingClientRect(),part=thumb/100;
  // The middle of the thumb follows the mouse.
  const move=ev=>setOffset(most*Math.max(0,Math.min(1,((ev.clientY-rect.top)/Math.max(1,rect.height)-part/2)/(1-part))));
  const clear=()=>{
   window.removeEventListener("mousemove",move);
   window.removeEventListener("mouseup",clear);
   window.removeEventListener("blur",clear);
   drag.current=null;
  };
  drag.current=clear;
  window.addEventListener("mousemove",move);
  window.addEventListener("mouseup",clear);
  window.addEventListener("blur",clear);
  move(e);
 };
 // Once it is known to fit, nothing is cut, and the hints over the textures may stand out of it.
 return h("div",{className:"pb-foldview",ref:view},
  h("div",{className:"pb-foldcut"+(size.room>0&&!cut?" pb-foldfree":""),onWheel:wheel},h("div",{className:"pb-foldall",ref:inner,style:{top:-top+"rem"}},children)),
  cut&&h("div",{className:"pb-foldscroll",title:"Прокрутка разделов",onMouseDown:start},h("div",{className:"pb-foldthumb",style:{height:thumb+"%",top:(100-thumb)*top/most+"%"}})));
}
// The arrangement from above on a piece of deck: like Lounge.cs, with four rows at most and in a scale that lets them fit.
const loungeRoom=[332,128],loungeRowsShown=4;
let loungeDrawn={key:"",view:null};
function loungeMap(s,walkway){
 const rows=Math.max(1,Math.min(20,s.loungerRows||1)),shown=Math.min(loungeRowsShown,rows);
 // Staggered: every other lounger of a row stands halfway to the next one, which makes two rows of each.
 const twice=s.loungerLayout===2?2:1,lines=shown*twice;
 const turn=s.loungerTurn||0,noise=(s.loungerNoise||0)/10,drift=(s.loungerShift||0)/10,step=Math.max(1.25,s.loungerStep||2.5);
 const models=[0,1,2].filter(i=>s.loungers&1<<i),kinds=[0,1,2].filter(i=>s.parasolKinds&1<<i);
 const space=s.loungerGap||0,edge=!!s.loungerEdge;
 const key=[!!spoken.exact,s.loungerLayout,space,edge,rows,turn,noise,drift,step,models,kinds,walkway].join("|");
 if(loungeDrawn.key===key)return loungeDrawn.view;
 const [w,d]=loungeRoom,rad=turn*Math.PI/180,line=walkway?0:rad,c=Math.cos(line),n=Math.sin(line);
 const across=w*Math.abs(n)+d*Math.abs(c),along=w*Math.abs(c)+d*Math.abs(n);
 // Half of a row, which is wider when every lounger of a walkway is turned where it stands.
 const own=walkway?rad:0,half=Math.abs(Math.cos(own))+Math.abs(Math.sin(own))*.375+.2*drift,wide=Math.abs(Math.sin(own))+Math.abs(Math.cos(own))*.375;
 const gap=Math.max(step,wide*2+.4),pitch=(half*2+(space||(shown>1?.25:1.2)))/twice,own1=space>0||shown===1;
 // Rows that keep their own distance leave some deck free, so that one sees where they begin.
 const scale=Math.min(20,across/(((lines-1)*(own1?pitch:Math.max(pitch,(half*2+1.2)/twice))+half*2+2.4)*(own1&&lines>1?1.3:1)));
 const chance=(row,place,what)=>{const v=Math.sin(row*127.1+place*311.7+what*74.7)*43758.5453;return (v-Math.floor(v))*2-1};
 const put=[],covers=[],spots=[],apart=s.loungerLayout===2||!!(own&&turn%180);
 let seat=0;
 for(let row=0;row<lines;row++){
   const first=(1.2+half)*scale-across/2;
   const off=!own1?first+row*(across-2*(1.2+half)*scale)/(lines-1):edge?first+row*pitch*scale:(row-(lines-1)/2)*pitch*scale;
   const count=Math.floor(along/2/(gap*scale))+1,heads=[];
   for(let i=-count;i<=count;i++){
     const x=(i*twice+(twice>1&&row%2?1:0))*gap*scale+chance(row,i,2)*drift*Math.min(.4,(gap-wide*2-.1)/2)*scale,y=off+chance(row,i,1)*drift*.2*scale;
     const px=w/2+x*c-y*n,py=d/2+x*n+y*c,face=turn+chance(row,i,0)*noise*15,a=face*Math.PI/180,fc=Math.cos(a),fs=Math.sin(a);
     const rx=(Math.abs(fc)*.375+Math.abs(fs)+.2)*scale,ry=(Math.abs(fc)+Math.abs(fs)*.375+.2)*scale;
     if(px<rx||py<ry||px>w-rx||py>d-ry)continue;
     put.push(h("div",{key:row+"_"+i,className:"pb-loungeseat pb-loungeseat"+models[seat++%Math.max(1,models.length)],
       style:{left:(px-.375*scale)+"rem",top:(py-scale)+"rem",width:.75*scale+"rem",height:2*scale+"rem",transform:"rotate("+face+"deg)"}},h("div")));
     heads.push({x:px-.8*fs*scale,y:py+.8*fc*scale,sx:fc*.575*scale,sy:fs*.575*scale});
   }
   // One umbrella for as many as its canopy, 3 m, needs room for: between two of them, or beside one that stands apart.
   const share=Math.max(apart?1:2,Math.ceil(3/(gap*twice)-.001));
   const before=spots.slice();
   if(kinds.length)for(let i=0;i<heads.length;i+=share){
     const last=Math.min(heads.length,i+share)-1,mid=Math.max(i,(i+last-1)>>1),alone=apart||last===i,q=heads[mid],next=heads[mid+1];
     const cx=alone?q.x+q.sx:(q.x+next.x)/2,cy=alone?q.y+q.sy:(q.y+next.y)/2;
     if(before.some(o=>Math.hypot(o[0]-cx,o[1]-cy)<2.6*scale))continue;
     spots.push([cx,cy]);
     const kind=kinds[covers.length%kinds.length],r=[1.62,1.41,1.75][kind]*scale*.8;
     covers.push(h("div",{key:"p"+row+"_"+i,className:"pb-loungeshade pb-loungeshade"+kind,style:{left:cx-r+"rem",top:cy-r+"rem",width:2*r+"rem",height:2*r+"rem"}}));
   }
 }
 const view=h("div",{className:"pb-loungemap"},...put,...covers,rows>shown&&h("div",{className:"pb-loungenote"},"Показано "+shown+" из "+rows+" рядов"));
 loungeDrawn={key,view};
 return view;
}
// low: what is written when the slider is at its beginning.
function PierSlider({field,rest,low,value,min,max,step,scale,unit,locked,mark,steps}){
 const [live,setLive]=R.useState(null);
 const cleanup=R.useRef(null);
 R.useEffect(()=>()=>{if(cleanup.current)cleanup.current()},[]);
 const shown=live===null?value:live;
 const ladder=steps&&steps.length>1?steps:null;
 const slot=ladder?ladder.indexOf(shown):-1;
 const pos=(ladder&&slot>=0?100*slot/(ladder.length-1):max<=min?100:100*Math.max(0,Math.min(1,(shown-min)/(max-min))))+"%";
 const markPos=mark==null?null:(max<=min?100:100*Math.max(0,Math.min(1,(mark-min)/(max-min))))+"%";
 function start(e){
   if(locked||e.button!==0)return;
   e.preventDefault();e.stopPropagation();
   if(cleanup.current)cleanup.current();
   const rect=e.currentTarget.getBoundingClientRect();
   if(!rect.width)return;
   let last=null;
   function move(ev){
     const next=ladder?sliderStep(ev.clientX,rect.left,rect.width,ladder):sliderValue(ev.clientX,rect.left,rect.width,min,max,step);
     if(next===last)return;
     last=next;setLive(next);send(field+":"+next);
   }
   function clear(){
     window.removeEventListener("mousemove",move);
     window.removeEventListener("mouseup",end);
     window.removeEventListener("blur",end);
     cleanup.current=null;
   }
   function end(ev){
     if(ev.type==="mouseup")move(ev);
     clear();setLive(null);
   }
   cleanup.current=clear;
   window.addEventListener("mousemove",move);
   window.addEventListener("mouseup",end);
   window.addEventListener("blur",end);
   move(e);
 }
 return h("div",{className:"pb5-sliderow",style:row},
   h("div",{className:"pb5-slider",onMouseDown:start,onDoubleClick:()=>{if(!locked)send(field+":"+(rest!==undefined?rest:field==="tone"?-20:field==="shade"||field==="shade2"||field==="shade3"?100:field==="tileSize"?50:field==="pathWidth"?2.4:0))}},
     h("div",{className:"pb5-track"},
       h("div",{className:"pb5-fill",style:{width:pos}}),
       markPos&&h("div",{className:"pb5-mark",style:{left:markPos}}),
       h("div",{className:"pb5-knob",style:{left:pos}}))),
   h("div",{className:"pb5-readout"},low&&shown<=min?low:+(shown*scale).toFixed(2)+" "+unit))
}

const div=(className,...children)=>h("div",{className},...children.flat());
const group=(title,...children)=>div("pb-block",div("pb-heading",title),...children);
const setting=(...items)=>div("pb-setting",...items);
const snaps=[["edge","Границы областей и пирсов"],["objectSide","Стороны объектов"],["road","Края дорог"],["zone","Сетка зонирования"],["right","Прямое направление и углы 90°"],["guides","Направляющие"],["angle45","Направляющие 45°"],["magnet","Первый узел"]];
let locationRem={x:10,y:75};
let dragging=false;
function moveWindow(e){
 if(e.button!==0||dragging)return;
 const panel=e.currentTarget.parentElement;
 const bounds=panel.getBoundingClientRect();
 const scale=bounds.width/400||1;
 const dx=e.clientX-bounds.left,dy=e.clientY-bounds.top;
 function move(ev){
   const x=Math.max(0,Math.min(window.innerWidth-bounds.width,ev.clientX-dx));
   const y=Math.max(0,Math.min(window.innerHeight-bounds.height,ev.clientY-dy));
   locationRem={x:x/scale,y:y/scale};
   panel.style.left=locationRem.x+"rem";panel.style.top=locationRem.y+"rem";
 }
 function end(ev){
   dragging=false;
   window.removeEventListener("mousemove",move);
   window.removeEventListener("mouseup",end);
   window.removeEventListener("blur",end);
   const r=panel.getBoundingClientRect();
   if(ev.type==="blur"||ev.clientX<r.left||ev.clientX>r.right||ev.clientY<r.top||ev.clientY>r.bottom)send("out");
 }
 e.preventDefault();e.stopPropagation();dragging=true;send("over");
 window.addEventListener("mousemove",move);
 window.addEventListener("mouseup",end);
 window.addEventListener("blur",end);
}
// The title field of the game's own info panel. Outside the game, or if an update moves it, a plain input takes its place.
let titleField;
function gameTitleField(){
 if(titleField!==undefined)return titleField;
 titleField=null;
 try{
  const find=window["cs2/modding"]?.getModule;
  const Field=find?.("game-ui/common/input/text/ellipsis-text-input/ellipsis-text-input.tsx","EllipsisTextInput");
  const theme=find?.("game-ui/game/components/selected-info-panel/shared-components/text-input/text-input.module.scss","classes");
  if(Field&&theme)titleField={Field,theme};
 }catch(error){console.warn("[PierBuilder] title field",error);}
 return titleField;
}
function PierTitle({id,name}){
 const [draft,setDraft]=R.useState(null);
 const own=gameTitleField();
 const props={value:draft??name,maxLength:64,title:say("Переименовать"),onChange:e=>setDraft(e.target.value),
   onBlur:()=>{if(draft!==null&&draft.trim()!==name)send("pierName:"+id+":"+draft.trim());setDraft(null)}};
 return h("div",{className:"pb-titlename",onMouseDown:e=>e.stopPropagation()},own
   ? h(own.Field,{...props,theme:own.theme,disableHint:true})
   : h("input",{...props,type:"text",className:"pb-titleinput",onKeyDown:e=>{e.stopPropagation();if(e.key==="Enter"||e.key==="Escape")e.currentTarget.blur()}}));
}
function Panel(){
 const t=useState();
 const [hint,setHint]=R.useState("");
 const [tip,setTip]=R.useState("");
 const [boardPick,setBoardPick]=R.useState(-1);
 const [nameDraft,setNameDraft]=R.useState(null);
 const [renaming,setRenaming]=R.useState(null);
 const textureFocus=R.useRef(null);
 R.useEffect(()=>{const input=textureFocus.current;if(input){input.focus?.();input.select?.()}},[renaming]);
 R.useEffect(()=>{setRenaming(null)},[t.textureEdit,t.textureSide,t.active]);
 R.useEffect(()=>{if(t.textureEdit>=2){setRailOpen(false);setLoungeOpen(false)}},[t.textureEdit]);
 const nameFocus=R.useRef(null);
 const [railFilter,setRailFilter]=R.useState("");
 const [railScroll,setRailScroll]=R.useState(0);
 const [railOpen,setRailOpen]=R.useState(false);
 const [loungeOpen,setLoungeOpen]=R.useState(false);
 // The size of boats the marina shows, empty for all of them.
 const [boatSize,setBoatSize]=R.useState("");
 const railDrag=R.useRef(null);
 const railBox=R.useRef(null);
 const [railRoom,setRailRoom]=R.useState(278);
 const [compact,setCompact]=R.useState(false);
 const [deckFold,setDeckFold]=R.useState(0);
 const [textureTip,setTextureTip]=R.useState("");
 const [textureTipSide,setTextureTipSide]=R.useState("");
 // Of the picture in the generator settings alone. The pier always takes the board color.
 const [textureMapTint,setTextureMapTint]=R.useState(true);
 const [railTintOpen,setRailTintOpen]=R.useState(false);
 const railTintBox=R.useRef(null);
 const railTintKey=R.useRef(null);
 // Closed sections of the first column. They open and close on their own, unlike those of the second.
 // The compact view keeps its own: the templates and the preview start closed there, and the preview is never open together with another section.
 const [sampleShut,setSampleShut]=R.useState(["compact:Пресеты","compact:Preview"]);
 // Opening one section folds those that give way to it: the entrances and the templates never stand open together.
 const openSample=title=>setSampleShut(shut=>{
  const view=compact?"compact:":"",rest=title==="Preview"?["Понтоны и контуры","Входы","Пресеты"]:[...(title==="Входы"?["Пресеты"]:title==="Пресеты"?["Входы"]:[]),...(compact?["Preview"]:[])];
  return [...new Set([...shut.filter(item=>item!==view+title),...rest.map(item=>view+item)])];
 });
 // An entrance picked on the pier itself shows its settings, even from under the open templates.
 const pickedDoors=(t.doors||[]).map((item,i)=>item.on?i:"").join(" ").trim();
 R.useEffect(()=>{if(pickedDoors)openSample("Входы")},[pickedDoors]);
 R.useEffect(()=>()=>{if(railDrag.current)railDrag.current()},[]);
 R.useEffect(()=>{
   const node=nameFocus.current;
   if(!t.namingKind||!node)return;
   if(node.focus)node.focus();
   if(node.select)node.select();
 },[t.namingKind,t.namingIndex]);
 // The CSS gives the list of prefab rails its height. Its scroll bar needs to know it.
 R.useEffect(()=>keepFit(()=>{
  const node=railBox.current,scale=remOf(node),now=scale>0?node.getBoundingClientRect().height/scale:0;
  if(now>0&&Math.abs(now-railRoom)>.5)setRailRoom(now);
 }));
 R.useEffect(()=>{
   if(!railTintOpen)return;
   const hide=e=>{
     if([railTintBox.current,railTintKey.current].some(box=>box&&box.contains&&box.contains(e.target)))return;
     setRailTintOpen(false);
   };
   window.addEventListener("mousedown",hide);
   return ()=>window.removeEventListener("mousedown",hide);
 },[railTintOpen]);
 if(!t.ready||!t.active)return null;
 const s=t.style;
 const [closed,edit]=[!!t.selected,t.editing];
 const wrap=(...children)=>h("div",{className:"pb-dock",...hover},...children);
 const mute=(off,...items)=>div(off?"pb-muted":"pb-enabled",...items);
 const flag=(key,title,before)=>h("button",{className:"pb-setting pb-switchrow",onClick:()=>{before?.();send(key)}},
     caption(key==="park"?"tree":key==="twoBoards"?"wood":key,title),div("pb-switch"+(s[key]?" pb-on":""),div("pb-ball")));
 const shownOf=(value,scale,unit)=>+(Number(value||0)*scale).toFixed(2)+(unit?" "+unit:"");
 const nextOf=(steps,value)=>{
   const list=steps.slice().sort((a,b)=>a-b);
   for(const step of list)if(step>Number(value)+1e-4)return step;
   return list[0];
 };
 const compactSteps={
   rim:[0,.25,.5,.8,1,1.25,1.5],
   width:[.2,.4,.6,.85,1,1.2,1.5],
   gap:[.01,.02,.03,.04,.06,.08,.1],
   thickness:[.04,.08,.12,.18,.24,.32,.4],
   tone:[-70,-50,-30,-10,0,20,50],
   shade:[0,50,100,150,200],
   spacing:[2,3,4,5,6,8,10,12],
   diameter:[.15,.22,.34,.46,.6,.8],
   braceHeight:[.5,1,1.5,2.4,3,4,4.5],
   railHeight:[.5,.8,1.05,1.3,1.6],
   railMid:[.25,.35,.45,.50,.60,.75,.90,1.05],
   moorStep:[2,3,4,5,6,8,10],
   moorHeight:[.3,.45,.6,.8,1,1.2],
   pileHeight:[.5,1,1.5,2,2.5,3,4],
   railStep:railLook(s).baluster?[.20,.25,.30,.35,.40,.45,.50]:[.8,1.2,1.6,2,2.4,3],
   railPostStep:[.8,1.2,1.6,2,2.2,2.4,3],
   entryWidth:[1,2,3,4,6,8,12],
   seatSpacing:[2.5,4,5,7,10,15],
   skipChance:[5,15,25,50,75,99],
   walkWidth:[1,2,3,5,7,10],
   pathWidth:[1,2,2.4,3,4,6,8,10,12,14],
   tileSize:tileSteps
 };
 const cycle=(key,title,glyph,value,steps,scale=1,unit="м",shown)=>{
   const list=steps.slice().sort((a,b)=>a-b);
   const label=shown??shownOf(value,scale,unit);
   const face=shown??shownOf(value,scale,unit==="см"||glyph==="tone"?"":unit);
   let level=list[0];
   for(const step of list)if(step<=Number(value)+1e-4)level=step;
   return h("button",{className:"pb5-button pb-liftstep pb-compactstep",title:say(title)+" "+say(label)+" · нажмите для смены",
     onClick:()=>send(key+":"+nextOf(steps,value)),
     onMouseEnter:()=>setHint(title+" · нажмите для смены"),onMouseLeave:()=>setHint("")},
     glyph&&icon(glyph,16),h("div",{className:"pb-bars"},...stepBars(level,list)),div("pb-increment",face));
 };
 const number=(key,title,min,max,step,scale=1,unit="м")=>compact
   ? cycle(key,title,key,s[key],compactSteps[key]||[min,max],scale,unit)
   : setting(caption(key,title),h(PierSlider,{key,field:key,value:s[key],min,max,step,scale,unit}));
 const label=closed?t.name||"Пирс № "+t.selected:edit?"Редактирование пирса":"Новый пирс";
 const money=n=>String(n||0).replace(/\B(?=(\d{3})+(?!\d))/g," ")+" ₡";
 // Over the land or the water, from the lowest place to the highest. Below zero there is no closed contour yet.
 const lowest=(Number(t.height)||0).toFixed(1),highest=(Number(t.heightTop)||0).toFixed(1);
 const deckHeight=t.height<0?"—":(lowest+(Number(highest)>Number(lowest)?" – "+highest:"")+" м").replace(/\./g,",");
 const detail=(key,value)=>div("pb-detail",h("span",null,key),h("strong",null,value));
 const total=s.park&&t.price?money(t.unlimited?0:t.due):money(0);
 const monthly=s.park?t.upkeep:0;
 const pointsOn=edit?t.editNodes:t.drawing!==false;
 if(t.confirming)return t.confirmReset?h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title","Сбросить настройки?"),
   div("pb-description","Настил, опоры, перила и мебель вернутся к исходным параметрам. Парк, ширина прохода, парковая зона и входы сохранятся."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Сбросить","confirm",false,"reset"))):h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title",t.deleteContour?"Удалить контур № "+t.deleteContour+"?":closed&&t.name?"Удалить «"+t.name+"»?":closed||edit?"Удалить пирс"+(closed?" № "+t.selected:"")+"?":"Очистить контур?"),
   div("pb-description",t.deleteContour?(edit&&t.contours?.length===1?"Это последний контур. Нарисуйте новый или отмените редактирование.":edit?"Изменение вступит в силу после нажатия «Применить».":"Будет удалён только выбранный контур."):closed||edit?"Настил, опоры, пешеходная зона и вход будут удалены.":"Все точки нового пирса будут удалены."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Удалить","confirm",false,"trash")));
 const meters=cm=>dec(cm/100)+" м";
 const liftStep=t.liftStep||50;
 const liftTitle="Шаг подъёма "+meters(liftStep)+" · нажмите для смены";
 const lengthStep=Math.max(1,Math.min(6,t.lengthStep||1));
 const lengthTitle="Шаг длины "+lengthStep+" м · нажмите для смены";
 const stepBars=(step,levels)=>{
  const top=4+Math.max(0,levels.length-1)*3;
  const scale=top>22?22/top:1;
  return levels.map((v,i)=>h("div",{key:v,style:{width:"3rem",height:((4+i*3)*scale)+"rem",marginRight:"1rem",backgroundColor:v<=step?"#4dc9fa":"#516371"}}));
 };
 const liftStepKey=()=>h("button",{className:"pb5-button pb-liftstep",title:liftTitle,onClick:()=>send("liftStep"),
   onMouseEnter:()=>setHint("Шаг подъёма · нажмите для смены"),onMouseLeave:()=>setHint("")},
   ...stepBars(liftStep,[5,10,25,50,100,200]),div("pb-increment",meters(liftStep)));
 const heading=div("pb-toolbar",div("pb-toolleft",
      div("pb-strip",icon("pier",18),label,
      div("pb-count","Узлов: "+t.count),
      div("pb-lift",btn("","down",false,"down"),div("pb-level",(t.liftCm>0?"+":"")+meters(t.liftCm||0)),btn("","up",false,"up")),
      liftStepKey()),
      div("pb-strip pb-viewstrip",h("button",{className:"pb5-button pb-view",title:compact?"Подробно":"Компактно",
        onClick:()=>{const next=!compact;setCompact(next);setHint(next?"Подробный вид":"Компактный вид");},
        onMouseEnter:()=>setHint(compact?"Подробный вид":"Компактный вид"),onMouseLeave:()=>setHint("")},
        icon(compact?"viewCompact":"viewDetail",18)))),
    div("pb-strip pb-hint"+(!hint&&t.alarm?" pb-alarm":""),hint||t.status||(!pointsOn&&!edit&&!t.placing?"Контур закреплён. Включите точки для продолжения.":"Замкните контур или нажмите Enter")) ,
    div("pb-toolright",
      div("pb-strip",btn("Сброс настроек","reset",false,"reset"),h("button",{className:"pb5-button pb-shut",title:"Закрыть панель",onClick:()=>send("toggle")},closeMark()))));
 if(closed){
  const comma=dec;
  const known=v=>Number.isFinite(v)&&v>=0;
  const percent=v=>known(v)?v+" %":"—";
  const fact=(name,value)=>div("pb-fact",h("div",null,name),h("div",null,value));
  const head=(name,value,...more)=>div("pb-factsection",div("pb-facthead",h("div",null,name),h("div",null,value)),...more);
  const boards=(s.threeBoards?[s.color,s.color2,s.color3]:s.twoBoards?[s.color,s.color2]:[s.color]).map(i=>names[i]).join(" / ");
  const range=(t.coverage||0)>=1000?comma((t.coverage/1000).toFixed(1))+" км":Math.round(t.coverage||0)+" м";
  const tourists=head("Привлекательность для туристов",s.park?t.attraction||0:0);
  return h("div",{className:"pb-window pb-info",style:{left:locationRem.x+"rem",top:locationRem.y+"rem"},
     onMouseEnter:hover.onMouseEnter,onMouseLeave:()=>{if(!dragging)send("out")}},
    h("div",{className:"pb-title",onMouseDown:moveWindow},s.park&&h("img",{className:"pb-titlepic",src:asset("tree-accent")}),t.nameable?h(PierTitle,{key:t.selected,id:t.selected,name:t.name||say(label)}):label),
    h("button",{className:"pb-close",title:"Закрыть",onClick:()=>send("toggle")},closeMark()),
    div("pb-infobody",
      s.park?[
        div("pb-factsection pb-about",
          h("div",null,"Деревянный настил со скамейками, со входами там, где край выходит к тропинкам."),
          div("pb-benefit",h("img",{src:asset("cardPark")}),"Отдых: "+comma(t.leisure||0)+" · Благополучие: "+comma(t.wellbeing||0)+" · Охват: "+range)),
        head("Содержание",money(monthly)+"/мес."),
        head("Эффективность",percent(t.efficiency)),
        tourists,
        head("Обслуживание",percent(t.maintenance),div("pb-upkeepbar",h("div",{style:{width:(known(t.maintenance)?Math.min(100,t.maintenance):0)+"%"}}))),
        head("Посетители",known(t.visitors)&&known(t.visitorPlaces)?t.visitors+" / "+t.visitorPlaces:"—")
      ]:tourists,
      div("pb-factsection pb-own-facts",
        div("pb-maker",h("img",{src:"coui://ui-mods/images/pierbuilder/pierLogo.png"}),
          h("div",null,div("pb-makerkind","Постройка PierBuilder"),div("pb-makername",boards+" · "+comma(t.area.toFixed(1))+" м²"))),
        fact("Высота настила",deckHeight),
        fact("Сваи",t.piles||0),
        fact("Скамейки / табуреты",(t.benches||0)+" / "+((t.seats||0)-(t.benches||0))),
        fact("Перила",s.rail?(t.railTypes.find(x=>x.id===s.railFence)?.label||"Есть"):"Нет"),
        fact("Доски / зазор",Math.round(100*s.width)+" см / "+Math.round(s.gap*100)+" см"),
        s.park&&fact("Вместимость",t.capacity||0),
        !s.park&&fact("Содержание",money(monthly)+"/мес."),
        s.walking?div("pb-factnote",caption("walk",(t.surface||"Пешеходная зона").replace("Walking Area","Пешеходная зона"))):btn("Добавить пешеходную зону","surface",false,"walk"),
        s.park&&t.service&&div("pb-factnote",caption("tree",t.service)),
        t.status&&/не удалось|слишком узко|недоступна/i.test(t.status)&&div("pb-warning",t.status),
        div("pb-infoacts",btn("Редактировать","edit",true,"editDark"),btn("Новый пирс","new",false,"plus"),
          h("button",{className:"pb5-button pb-infodrop",onClick:()=>send("remove")},icon("trash"),"Удалить")))),
    h("div",{className:"pb-infofoot",onMouseDown:moveWindow},h("button",{className:"pb-focus",title:"Показать на карте",onMouseDown:e=>e.stopPropagation(),onClick:()=>send("focus")},h("img",{src:asset("cardFocus")})),s.park&&h("button",{className:"pb-focus pb-routes"+(t.routes?" pb-routeson":""),title:"Маршруты к пирсу: пешком зелёные, машины голубые, велосипеды жёлтые",onMouseDown:e=>e.stopPropagation(),onClick:()=>send("routes")},h("img",{src:asset(t.routes?"routes-accent":"routes")}))));
 }
 const reach=m=>(m||0)>=1000?dec(((m||0)/1000).toFixed(1))+" км":Math.round(m||0)+" м";
 const num=v=>dec(v??0);
 const span=(min,max,value,fallbackMin,fallbackMax)=>[Math.min(fallbackMin,min||fallbackMin,value||fallbackMin),Math.max(fallbackMax,max||fallbackMax,value||fallbackMax)];
 const tourism=span(t.attractionMin,t.attractionMax,t.attraction,1,Math.max(1,t.attractionSuggested||t.attraction||1));
 const leisure=span(t.leisureMin,t.leisureMax,t.leisure,1,Math.max(1,t.leisureSuggested||t.leisure||1));
 const wellbeing=span(t.wellbeingMin,t.wellbeingMax,t.wellbeing,1,Math.max(1,t.wellbeingSuggested||t.wellbeing||1));
 const coverage=span(t.coverageMin,t.coverageMax,t.coverage,250,Math.max(250,t.coverageSuggested||t.coverage||250));
 const capacity=span(t.capacityMin,t.capacityMax,t.capacity,100,Math.max(100,t.capacitySuggested||t.capacity||100));
 const tips={
   tourism:{title:"Туризм "+(t.attraction||1),body:"Привлекает туристов: повышает туристическую привлекательность города. Рекомендуется: "+(t.attractionSuggested||t.attraction||1)+"."},
   leisure:{title:"Отдых "+(t.leisure||0),body:"Сколько удовольствия получает от одного посещения горожанин, который ищет, чем заняться. Рекомендуется: "+(t.leisureSuggested||t.leisure||0)+"."},
   wellbeing:{title:"Благополучие "+num(t.wellbeing||0),body:"Повышает благополучие жильцов в пределах охвата. Рекомендуется: "+num(t.wellbeingSuggested||t.wellbeing||0)+"."},
   coverage:{title:"Охват "+reach(t.coverage),body:"Как далеко жильцы готовы идти на пирс (стоимость пути, примерно в метрах). Рекомендуется: "+reach(t.coverageSuggested||t.coverage)+"."},
   capacity:{title:"Вместимость "+(t.capacity||0),body:"Сколько соседних улиц пирс может обслужить, пока не станет тесно. Рекомендуется: "+(t.capacitySuggested||t.capacity||0)+"."}
 };
 const statSteps=(min,max,step,mark)=>{
   const lo=Math.min(min,max),hi=Math.max(min,max),mid=mark>lo&&mark<hi?mark:(lo+hi)/2;
   const snap=v=>Math.max(lo,Math.min(hi,Number((Math.round(v/step)*step).toFixed(4))));
   return [...new Set([lo,lo+(mid-lo)/2,mid,mid+(hi-mid)/2,hi].map(snap))].sort((a,b)=>a-b);
 };
 const parkCardCompact=false;
 const stat=(key,label,value,shown,field,min,max,step,mark,locked)=>h("div",{className:"pb-stat"+(key==="tourism"?" pb-rating":""),
   onMouseEnter:()=>s.park&&setTip(key),onMouseLeave:()=>setTip("")},
   tip===key&&s.park&&h("div",{className:"pb-tip"},h("strong",null,tips[key].title),h("div",null,tips[key].body)),
   h("div",{className:"pb-statrow"},
     ...(parkCardCompact&&!locked?[cycle(field,label,field,value,statSteps(min,max,step,mark),1,"",shown)]:[text(label),h(PierSlider,{field,value,min,max,step,scale:1,unit:"",locked,mark}),
     h("strong",{className:s[field]>0?"pb-own":""},shown)])));
 const costs=div("pb-block pb-costs",
   h("div",{className:"pb-parkhead"},
     tip==="park"&&h("div",{className:"pb-tip"},h("strong",null,"Парк"),h("div",null,"Создаёт парковый интерес к этому пирсу: жители и туристы приходят сюда отдыхать, как в парк.")),
     h("button",{className:"pb-setting pb-switchrow",onClick:()=>send("park"),onMouseEnter:()=>setTip("park"),onMouseLeave:()=>setTip("")},
       text("Парк"),div("pb-switch"+(s.park?" pb-on":""),div("pb-ball"))),
     s.park&&h("div",{className:"pb-rec",onMouseEnter:()=>setTip("hint"),onMouseLeave:()=>setTip("")},
       tip==="hint"&&h("div",{className:"pb-tip"},h("strong",null,"Рекомендуется"),h("div",null,"Рекомендуется по ванильным паркам. Потяните, чтобы изменить.")),
       h("div",{className:"pb-recmark"}),text("Рекомендуется"))),
   s.park&&div("pb-note pb-parkhint","Парковая зона "+s.tileSize+" м · Проход "+s.walkWidth+" м · Шаг "+(s.tileSize+s.walkWidth)+" м"),
   (()=>{
     const zone=s.park&&h("div",{className:"pb-stat"},
       h("div",{className:"pb-statrow pb-zonestat"},
         ...(parkCardCompact?[cycle("tileSize","Парковая зона","zone",s.tileSize,compactSteps.tileSize,1,"м")]:[text("Парковая зона"),h(PierSlider,{field:"tileSize",value:s.tileSize,min:0,max:300,step:1,scale:1,unit:"м",steps:tileSteps}),
         h("strong",null,s.tileSize+" м")])));
     const tourismStat=stat("tourism","Туризм",t.attraction||1,String(t.attraction||1),"attraction",tourism[0],tourism[1],1,t.attractionSuggested||t.attraction||1,false);
     const rest=[
       stat("leisure","Отдых",t.leisure||0,String(t.leisure||0),"leisure",leisure[0],leisure[1],1,t.leisureSuggested||t.leisure||0),
       stat("wellbeing","Благополучие",t.wellbeing||0,num(t.wellbeing||0),"wellbeing",wellbeing[0],wellbeing[1],.5,t.wellbeingSuggested||t.wellbeing||0),
       stat("coverage","Охват",t.coverage||0,reach(t.coverage),"coverage",coverage[0],coverage[1],50,t.coverageSuggested||t.coverage||0),
       stat("capacity","Вместимость",t.capacity||0,String(t.capacity||0),"capacity",capacity[0],capacity[1],50,t.capacitySuggested||t.capacity||0)];
     if(!s.park)return null;
     return parkCardCompact?[div("pb-statrain",zone,tourismStat,rest)]:[zone,tourismStat,...rest];
   })(),
   div("pb-path",detail("Тропинка",s.walking?"Есть":"Нет")),
   s.park&&t.price>0&&div("pb-budget",
     div("pb-meter",...["deckCost","railCost","furnitureCost"].map((k,i)=>h("div",{key:k,style:{width:100*(t[k]||0)/t.price+"%",backgroundColor:["#ffc748","#60bde7","#8cdcab"][i]}}))),
     detail("Настил и опоры",money(t.deckCost)),t.railCost>0&&detail("Перила",money(t.railCost)),t.furnitureCost>0&&detail("Мебель",money(t.furnitureCost))),
   div("pb-space"),
   div("pb-bottom",div("pb-total",edit?"Доплата  "+total:total,text("+"+money(monthly)+"/мес.","#92e7bf")),
     s.park&&t.warning?div("pb-note pb-warning",t.warning):(!s.park||t.unlimited)?div("pb-note",s.park?"Неограниченный бюджет.":"Без парка строительство бесплатно."):null,
     div("pb-build",btn(edit?"Отмена":"Назад","back",false,"back"),btn(edit?"Применить":"Построить","finish",true,"checkDark"))));
 const snapItems=snaps.filter(([k])=>!edit||k!=="magnet").map(([key,name])=>h("button",{
   key,title:name,onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint(""),className:"pb5-button"+(t[key]?" pb5-active":""),onClick:()=>send(key)},icon(key,19)));
 const snapButtons=div("pb-snaps",...[0,2,4,6].filter(i=>i<snapItems.length).map(i=>h("div",{key:i,className:"pb-snaprow"},...snapItems.slice(i,i+2))));
 // A preset is as wide as two contours: a picture of what it sets, its name, and its boards as a strip below.
 const styleCard=(title,selected,onClick,...pic)=>h("button",{title,className:"pb-style"+(selected?" pb-styleon":""),onClick,
   onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},...pic,div("pb-presetname",title));
 const presetFace=(glyph,tones,value)=>[h("img",{className:"pb-presetblue",src:asset("presetBlueprint")}),div("pb-presetshade"),icon(glyph,24),div("pb-presetstrip",...tones.map((color,slot)=>
   h("span",{key:slot,className:"pb-presettone"},toned(asset("sample"+color),value(slot),"pb-presetpic"))))];
 // The most telling thing a preset sets.
 const presetGlyph=look=>look?.loungers>0?"lounger1":look?.seating>0?"bench":look?.rail?"rail":look?.posts===false?"deck":"pile";
 const boardCount=style=>style?.threeBoards?3:style?.twoBoards?2:1;
 const boardTones=style=>{
   const count=boardCount(style),tones=[style?.color??1];
   if(count>1)tones.push(style.color2??tones[0]);
   if(count>2)tones.push(style.color3??tones[1]);
   return tones;
 };
 const boardLabel=style=>boardTones(style).map(i=>names[i]||"").join(" / ");
 const saved=t.styles.slice();
 const woodLabel=i=>t.woodNames[i]||names[i];
 const savedLabel=item=>item.name||boardLabel(item);
 const stop=e=>{if(e&&e.stopPropagation)e.stopPropagation()};
 const commitName=(kind,index,label)=>{
   // A default name that was not touched keeps following the language.
   const value=typeof nameDraft==="string"&&nameDraft!==say(label)?nameDraft:label;
   send((kind==="wood"?"woodName:":"styleName:")+index+":"+value);
   setNameDraft(null);
 };
 const namedCard=(kind,index,label,selected,onClick,...pic)=>{
   const editing=t.namingKind===kind&&t.namingIndex===index;
   return h("div",{className:"pb-stylewrap"+(editing?" pb-stylenaming":"")},
     styleCard(label,selected,()=>{setNameDraft(null);onClick()},...pic),
     !editing&&kind==="style"&&h("button",{title:"Удалить "+label,className:"pb-styledel",
       onMouseDown:stop,onClick:e=>{stop(e);setNameDraft(null);send("deleteStyle:"+index)},
       onMouseEnter:()=>setHint("Удалить "+label),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("trash"),className:"pb-styleeditpic"})),
     !editing&&h("button",{title:"Переименовать "+label,className:"pb-styleedit",
       onMouseDown:stop,onClick:e=>{stop(e);setNameDraft(say(label));send("nameEdit:"+kind+":"+index)},
       onMouseEnter:()=>setHint("Переименовать "+label),onMouseLeave:()=>setHint("")},
       h("img",{src:asset("edit"),className:"pb-styleeditpic"})),
     editing&&h("input",{ref:nameFocus,className:"pb-stylenameinput",value:typeof nameDraft==="string"?nameDraft:say(label),title:"Название пресета",autoFocus:true,
       onMouseDown:stop,onClick:stop,
       onChange:e=>setNameDraft(e&&e.target?e.target.value:""),
       onInput:e=>setNameDraft(e&&e.target?e.target.value:""),
       onKeyDown:e=>{stop(e);if(e.key==="Enter")commitName(kind,index,label);if(e.key==="Escape"){send("nameCancel");setNameDraft(null)}},
       onBlur:()=>commitName(kind,index,label)}));
 };
 const boards=boardCount(s);
 const boardTitle=slot=>"Доска "+(slot+1);
 const boardCube=(slot,color,on)=>h("button",{title:boardTitle(slot),className:"pb-boardcube"+(on?" pb-boardon":""),
   onClick:()=>setBoardPick(boardPick===slot?-1:slot),
   onMouseEnter:()=>setHint(boardTitle(slot)),onMouseLeave:()=>setHint("")},
   toned(asset("sample"+color),boardToneValue(s,slot),"pb-boardpic"));
 const picked=boardPick>=0&&boardPick<boards?boardPick:-1;
 const pickedColor=picked===2?s.color3:picked===1?s.color2:s.color;
 const pickedKey=picked===2?"color3:":picked===1?"color2:":"color:";
 const palette=picked<0?null:div("pb-colorpick",
   text("Выбор цвета:","#c4d5dd"),
   div("pb-boardpal",
    ...names.map((name,i)=>h("button",{key:name,title:boardTitle(picked)+": "+name,
      className:"pb-swatch"+(pickedColor===i?" pb-swatchon":""),
      onClick:()=>send(pickedKey+i),
      onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint("")},toned(asset("sample"+i),boardToneValue(s,picked),"pb-swatchpic"))),
    h("button",{title:"Готово",className:"pb5-button pb-boardok",onClick:()=>setBoardPick(-1)},icon("check",12))));
 // The game leaves the kind out until a contour can float. Until then there is one plain plus, afterwards one for each kind.
 const kinds=[["piles","Новый контур на сваях","pile","Нарисовать ещё один контур на сваях"],["pontoon","Новый понтон","pontoon","Нарисовать понтон: плавучий настил на уровне воды"]];
 const chosen=(t.contours||[]).find(item=>item.on);
 // While a contour is being drawn, the settings are of that one, not of the ready contour it was started from.
 const floats=(t.adding||!chosen?t.addingKind:chosen.kind)==="pontoon";
 // How high the deck stands over the water. Until the game sends it, the panel only says that the water sets the height.
 const overWater=floats&&Number.isFinite(s.overWater)?s.overWater:null;
 // Along the edge of a pontoon stand mooring posts and no rails. Until the game sends them, the rails stay in the panel.
 const moored=floats&&Number.isFinite(s.moorStep);
 // The marina belongs to the contour chosen in the first column, on piles or afloat.
 const marina=t.marina;
 const plus=(command,title,glyph,words,lit)=>h("div",{key:command,className:"pb-contourwrap"},h("button",{className:"pb-contour pb-contouradd"+(glyph?" pb-contourkind":"")+(lit?" pb-contouradding":""),title:lit?title+": ставьте точки":title,
   onMouseEnter:()=>setHint(lit?title+" рисуется. Esc — отмена":words),onMouseLeave:()=>setHint(""),onClick:()=>send(command)},glyph?div("pb-plusmark","+"):"+",glyph&&icon(glyph,22)));
 // With "pontoons" the kind can be chosen for the very first contour too: its plus is lit from the start.
 const noContours=!(t.contours||[]).length;
 const pluses=t.pontoons||(t.contours||[]).some(item=>kinds.some(([id])=>id===item.kind))
   ?kinds.map(([id,title,glyph,words])=>plus("addContour:"+id,title,glyph,words,(t.adding||noContours)&&(t.addingKind||"piles")===id))
   :[plus("addContour","Новый контур",null,"Нарисовать ещё один контур",t.adding)];
 const contours=!noContours||t.pontoons?div("pb-contours",
   ...(t.contours||[]).map((item,i)=>h("div",{key:i,className:"pb-contourwrap"},
     h("button",{className:"pb-contour"+(item.kind==="pontoon"?" pb-contourfloat":"")+(item.on&&!t.adding?" pb-contouron":"")+(item.note?" pb-contourbad":""),title:item.kind==="pontoon"?"Понтон "+(i+1):String(i+1),
       ...(item.note?{onMouseEnter:()=>setHint((item.kind==="pontoon"?"Понтон ":"Контур ")+(i+1)+" · "+item.note),onMouseLeave:()=>setHint("")}:{}),onClick:()=>send("contour:"+i)},
       h("img",{src:asset(item.kind==="pontoon"?"contourPontoon":"contourBlueprint")}),div("pb-styleshade"),div("pb-stylename",String(i+1))),
     h("button",{className:"pb-contourtrash",title:"Удалить контур № "+(i+1),
       onMouseEnter:()=>setHint("Удалить контур № "+(i+1)),onMouseLeave:()=>setHint(""),
       onClick:()=>{setHint("");send("removeContour:"+i)}},icon("trash",14)))),
   // The only way to start one more contour: a click on a ready one just changes its points.
   ...pluses):null;
 const styleCards=[
   ...names.map((name,i)=>namedCard("wood",i,woodLabel(i),t.styleSlot<0&&t.readyWood===i,()=>{send("wood:"+i);setBoardPick(-1)},
     ...presetFace("wood",[i],()=>t.styleSlot<0&&t.readyWood===i?boardToneValue(s,0):toneValue(-30)))),
   ...saved.map((item,i)=>{
     const label=savedLabel(item);
     const look=t.styleSlot===i?s:item;
     return namedCard("style",i,label,t.styleSlot===i,()=>{send("pickStyle:"+i);setBoardPick(-1)},
       ...presetFace(presetGlyph(t.styleSlot===i?s:item.style),boardTones(look),slot=>boardToneValue(look,slot)));
   }),
   h("div",{className:"pb-stylewrap"},styleCard("Новый пресет",!!t.makingStyle,()=>{send("newStyle");setBoardPick(-1);setNameDraft(null)},
     div("pb-styleplus","+")))
 ];
 const foldTips={"Входы":"Входы выбранного контура. Клик — настройки входа, «+» — новый вход"};
 const foldHead=(title,open,toggle,headClass,aside)=>h("div",{className:"pb-foldhead"+(headClass?" "+headClass:""),onClick:toggle},
   h("button",{className:"pb-fold"+(open?" pb-foldopen":""),title:title,
     onMouseEnter:()=>setHint(foldTips[title]||title),onMouseLeave:()=>setHint(""),
     onClick:e=>{e?.stopPropagation?.();toggle()}},
     h("span",{className:"pb-foldmark"}),title),
   aside);
 const openSamples=[];
 const sampleFold=(title,aside,...body)=>{
   const view=compact?"compact:":"",shown=name=>!sampleShut.includes(view+name);
   // Both start open, and the templates give way as soon as the contour has the entrances section.
   const open=shown(title)&&!(title==="Пресеты"&&t.doors&&shown("Входы"));
   // Closing the entrances leaves the templates closed.
   const close=()=>setSampleShut(shut=>[...new Set([...shut,view+title,...(title==="Входы"?[view+"Пресеты"]:[])])]);
   if(open)openSamples.push(title);
   return [foldHead(title,open,open?close:()=>openSample(title),"",aside),open?div("pb-foldbody",...body):null];
 };
 // A click on a part of the custom rails brings their preview into sight: unfolded in the compact view, out from under the texture settings in the detailed one.
 const showPreview=()=>{
   if(compact)openSample("Preview");
   else if(t.textureEdit>=2)send("closeTexture");
 };
 const railInk=railPaint(s),ownRails=!moored&&s.rail&&customRail(s.railFence);
 const railPic=ownRails?railMap(s,railInk):"";
 const railView=ownRails?h("div",{className:"pb-railmap","data-color":railInk},railPic&&h("img",{src:railPic,alt:""}),div("pb-styleshade"),div("pb-stylename","Перила")):null;
 // The entrances of the chosen contour. Their settings open under the pictures and change this one entrance alone.
 const doorKinds={stairs:["Ступени","doorStairs"],ramp:["Пандус","doorRamp"],ladder:["Вертикальная лестница","doorLadder"],flat:["Ровный проход","doorFlat"],none:["Перехода нет","doorNone"]};
 const doorRise=v=>dec(Math.round(v*10)/10)+" м";
 const doorFact=item=>{
   const known=item.kind!=="none"&&doorKinds[item.kind];
   return (known||doorKinds.none)[0]+(known&&item.rise>.15?" · перепад "+doorRise(item.rise):"");
 };
 // The reason belongs to the hint over the panel. The settings show the fact alone, unless the ladder asked for is not there.
 const doorNote=item=>doorFact(item)+(item.note?" · "+item.note.charAt(0).toLowerCase()+item.note.slice(1):"");
 const doorWays=["Авто","Ступени","Пандус","Лестница"];
 const doorTip=words=>({onMouseEnter:()=>setHint(words),onMouseLeave:()=>setHint("")});
 const openDoors=(t.doors||[]).map((item,i)=>item.on?i:-1).filter(i=>i>=0);
 const doorSettings=()=>{
   const i=openDoors[0],item=t.doors[i],many=openDoors.length>1,own=openDoors.map(k=>t.doors[k]);
   const who=(many?"Входы ":"Вход ")+openDoors.map(k=>k+1).join(", "),where=many?" у выбранных входов":" у этого входа";
   const sameWay=own.every(d=>d.way===item.way),sameWidth=own.every(d=>d.width===item.width);
   const railed=own.filter(d=>d.railable).every(d=>d.railed);
   const movable=openDoors.find(k=>t.doors[k].movable)??-1;
   return div("pb-doorset",
     h("div",{className:"pb-doorline",...doorTip(many?who+" · настройка идёт на все выбранные":who+" · "+doorNote(item))},h("strong",null,who),div("pb-doornote",many?(sameWidth?"":"ширина разная"):item.missed?item.note:doorFact(item))),
     div("pb-doorline",...doorWays.map((name,way)=>h("button",{key:way,title:who+": "+name.toLowerCase(),className:"pb5-button pb-doorpick"+(sameWay&&item.way===way?" pb5-active":""),
       onClick:()=>send("doorWay:"+i+":"+way),...doorTip(way===0?"Авто"+where+": до 1,8 м ступени, выше пандус":way===1?"Ступени"+where:way===2?"Пандус"+where+", а где он не помещается — ступени":"Вертикальная лестница"+where+", жители по ней не ходят")},icon(["auto","stairs","ramp","ladder"][way],25))),
       // Nothing to put rails on, no tick.
       own.some(d=>d.railable)&&div("pb-doorspace"),
       own.some(d=>d.railable)&&h("button",{className:"pb-tick"+(railed?" pb-ticked":""),title:who+": перила",onClick:()=>send("doorRail:"+i+":"+(railed?0:1)),
         ...doorTip(railed?"Убрать перила с перехода"+where:"Поставить перила на ступени, пандус или мостик"+where)},div("pb-tickbox",railed&&icon("check",12)),"Перила")),
     div("pb-doorline pb-doorwidth",text("Ширина"),h(PierSlider,{key:"doorWidth"+i,field:"doorWidth:"+i,rest:4,value:item.width,min:1,max:12,step:.5,scale:1,unit:"м"})),
     // Only between two contours, where the climb can lie on either of them.
     movable>=0&&h("div",{className:"pb-doorline pb-doorwidth pb-doorshift",...doorTip("0 % — переход на своём контуре, 100 % — на соседнем")},text("Смещение"),
       h(PierSlider,{key:"doorShift"+i,field:"doorShift:"+i,rest:0,value:t.doors[movable].shift,min:0,max:100,step:10,scale:1,unit:"%"}),
       h("button",{className:"pb5-button pb-shiftauto"+(own.some(d=>d.movable&&d.shifted)?"":" pb5-active"),title:who+": место перехода выбирает мод",onClick:()=>send("doorShift:"+i+":-1"),
         ...doorTip("Мод сам выбирает место: сначала верхний настил, потом нижний")},"Авто")),
     // Only where a ladder stands or is asked for.
     item.length>0&&own.some(d=>d.way===3||d.kind==="ladder")&&h("div",{className:"pb-doorline pb-doorwidth pb-doorladder",...doorTip("Наибольшая длина лестницы"+where+". Если до низа дальше, она висит в воздухе")},text("Длина до"),h(PierSlider,{key:"doorLadder"+i,field:"doorLadder:"+i,rest:2.5,value:item.length,min:1,max:10,step:.5,scale:1,unit:"м"})));
 };
 const doorsMany=h("button",{className:"pb-tick"+(t.doorsMany?" pb-ticked":""),title:"Выбирать несколько входов",
   ...doorTip(t.doorsMany?"Клики добавляют входы к выбранным, настройка идёт на все":"Включите, чтобы выбрать несколько входов и настроить их вместе"),
   onClick:e=>{e?.stopPropagation?.();send("doorsMany")}},div("pb-tickbox",t.doorsMany&&icon("check",12)),"Несколько");
 const doors=t.doors&&[div("pb-contours pb-doors",
   ...t.doors.map((item,i)=>h("div",{key:i,className:"pb-contourwrap"},
     h("button",{className:"pb-contour pb-door"+(item.on?" pb-dooron":""),title:"Вход "+(i+1),onClick:()=>send("door:"+i),...doorTip("Вход "+(i+1)+" · "+doorNote(item))},
       h("img",{className:"pb-dooricon",src:asset((doorKinds[item.kind]||doorKinds.none)[1])}),div("pb-stylename",String(i+1))),
     h("button",{className:"pb-contourtrash pb-doortrash",title:"Удалить вход "+(i+1),...doorTip("Удалить вход "+(i+1)),
       onClick:()=>{setHint("");send("removeDoor:"+i)}},icon("trash",14)))),
   h("div",{key:"add",className:"pb-contourwrap"},h("button",{className:"pb-contour pb-contouradd"+(t.placing?" pb-contouradding":""),title:t.placing?"Закончить расстановку входов":"Новый вход",
     ...doorTip(t.placing?"Закончить расстановку входов":"Поставить вход: щёлкните по краю пирса"),onClick:()=>send("addDoor")},"+"))),
   openDoors.length>0&&doorSettings()];
 const samples=[
   ...(contours?sampleFold("Понтоны и контуры",null,contours,chosen?.note&&!t.adding&&div("pb-note pb-warning",chosen.note)):[]),
   ...(doors?sampleFold("Входы",doorsMany,...doors):[]),
   ...sampleFold("Пресеты",h("div",{className:"pb-samplename"},text(t.styleSlot>=0&&saved[t.styleSlot]?savedLabel(saved[t.styleSlot]):(boards>1?boardLabel(s):woodLabel(s.color)),"#5ad5fc")),
   div("pb-stylerow",div("pb-styles",div("pb-styleitems",...styleCards)))),
   // The detailed view has the preview over its totals. The compact one has no totals and keeps it here.
   ...(compact&&railView?sampleFold("Preview",null,railView):[])];
 const wood=div("pb-column pb-samples",h(FoldScroll,{key:compact?"compact":"detailed",open:openSamples.join("|")},...samples));
 const textures=(t.textures&&t.textures.length)?t.textures:presetTextures;
 const presetCount=textures.filter(card=>card.preset).length||7;
 const editCard=t.textureEdit>=2?textures[t.textureEdit]:null;
 const grain=Math.max(1,Math.min(4,(editCard?editCard.grain:s.textureGrain)||4));
 const knots=Math.max(0,Math.min(5,editCard?editCard.knots??5:s.textureKnots??5));
 const knotSize=Math.max(1,Math.min(6,editCard?editCard.knotSize||3:s.textureKnotSize||3));
 const noise=Math.max(1,Math.min(10,(editCard?editCard.noise:s.textureNoise)||3));
 const wave=Math.max(1,Math.min(6,(editCard?editCard.wave:s.textureWave)||3));
 const sharp=Math.max(1,Math.min(6,(editCard?editCard.sharp:s.textureSharp)||3));
 const scales=[.1,.2,.25,.5,.75,1];
 const textureScale=scales.reduce((best,step)=>Math.abs(step-((editCard?editCard.scale:s.textureScale)||1))<Math.abs(best-((editCard?editCard.scale:s.textureScale)||1))?step:best,1);
 const boardTurn=h("button",{title:"Развернуть доски на 90°",className:"pb5-button pb-boardturn"+(s.boardTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть доски на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("boardTurn")},icon("boardTurn",18));
 const textureTurn=h("button",{title:"Развернуть текстуру на 90°",className:"pb5-button pb-boardturn"+(s.textureTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть текстуру на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("textureTurn")},icon("textureTurn",18));
 const postTextureTurn=h("button",{title:"Развернуть текстуру опор на 90°",className:"pb5-button pb-boardturn"+(s.postTextureTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть текстуру опор на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("postTextureTurn")},icon("textureTurn",18));
 const textureTint=side=>boardPaint(s,side==="post");
 const textureFace=(card,tint)=>{
   const preview=texturePreview(card,tint);
   if(preview)return h("img",{src:preview.src,alt:"",className:(preview.gen?"pb-texturegenmap":"")+(preview.color?" pb-texturecolor":"")});
   return h("span",{className:"pb-texturegen"});
 };
 const textureRow=(side,slot,turn)=>{
   const custom=textures.length>presetCount;
   const tint=textureTint(side);
   return div("pb-textureline",div("pb-texturerow pb-texturepick",
     ...textures.map((card,index)=>h("button",{key:side+index,title:card.preset?card.name:card.name+" · нажмите ещё раз, чтобы настроить",
       className:"pb5-button pb-texturepic"+(slot===index?" pb5-active":""),
       onClick:()=>send(card.photo===0?"editTexture:"+side+":"+index:"pickTexture:"+side+":"+index),
       onMouseEnter:e=>{
         setHint(card.preset?card.name:card.name+" · своя");
         const preview=texturePreview(card,tint);
         const btn=e&&e.currentTarget, block=btn&&btn.closest&&btn.closest(".pb-textureblock");
         let left=0;
         if(preview&&btn&&block&&btn.getBoundingClientRect&&block.getBoundingClientRect){
           const scale=block.getBoundingClientRect().width/(block.offsetWidth||1)||1;
           const tipW=preview.gen?86:160;
           left=(btn.getBoundingClientRect().left-block.getBoundingClientRect().left)/scale+(btn.offsetWidth||26)/2-tipW/2;
         }
         setTextureTip(preview?{...preview,left}:null);setTextureTipSide(side);
       },
       onMouseLeave:()=>{setHint("");setTextureTip("");setTextureTipSide("");}},
       textureFace(card,tint))),
     textures.length-presetCount<6&&h("button",{title:"Добавить текстуру",className:"pb5-button pb-texturepic pb-boardadd",
       onClick:()=>send("addTexture:"+side),onMouseEnter:()=>setHint("Добавить текстуру"),onMouseLeave:()=>setHint("")},"+"),
     h("button",{title:"Убрать текстуру",className:"pb5-button pb-texturepic pb-boardadd"+(custom?"":" pb-muted"),
       onClick:()=>{if(custom)send("dropTexture:"+side)},onMouseEnter:()=>setHint(custom?"Убрать текстуру":"Готовую текстуру убрать нельзя"),onMouseLeave:()=>setHint("")},"−")),
     turn);
 };
 const textureTab=side=>!!editCard&&(t.textureSide==="post"?!!s.posts&&side==="post":side==="deck");
 const textureBlock=(side,slot,turn)=>
   // While its settings are open the row is a tab of that window: one outline goes around both.
   h("div",{className:"pb-textureblock"+(textureTab(side)?" pb-texturetab":"")},textureTab(side)&&div("pb-textureedge"),textureRow(side,slot,turn),
     textureTip&&textureTipSide===side&&h("div",{className:"pb-texturetip"+(textureTip.gen?" pb-texturetipgen":""),style:{left:(textureTip.left||0)+"rem"}},h("img",{src:textureTip.src,alt:"",className:textureTip.color?"pb-texturecolor":""})));
 // What the marina comes to stands with the totals. The compact view has no totals and keeps only the warnings.
 const marinaWarnings=()=>marina&&marina.on?marina.notes.map(item=>h("div",{key:item.id,className:"pb-note pb-warning"},marinaNotes[item.id](item.count))):[];
 const berths=()=>{
   const m=marina;
   if(!m||!m.on)return [];
   const total=(title,name,value)=>h("div",{className:"pb-berth",title,onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},h("strong",null,String(value)),h("span",null,name));
   return [div("pb-heading pb-berthhead","Места у пирса"),
     div("pb-berths",total("Сколько судов помещается у пирса","мест",m.capacity),
       total("Сколько мест занято при этой заполненности","заполнено",m.filled),
       total("У скольких занятых мест модель судна доступна","видно",m.visible)),
     m.blocked.length>0&&div("pb-note","Закрыто мест "+m.blocked.reduce((sum,item)=>sum+item.count,0)+" из "+m.places+": "+m.blocked.map(item=>say(berthBlocks[item.id])+" — "+item.count).join(", ")+"."),
     ...marinaWarnings()];
 };
 const summary=compact?null:div("pb-column pb-side pb-summary",
   ...(railView?[div("pb-heading","Preview"),railView]:[]),
   div("pb-heading"+(railView?" pb-totalhead":""),"Итог"),
   detail("Высота настила",deckHeight),
   ...(floats&&!t.piles?[]:[detail("Сваи",t.piles||0)]),
   detail("Скамейки / табуреты",(t.benches||0)+" / "+Math.max(0,(t.seats||0)-(t.benches||0))),
   t.loungers>0&&detail("Шезлонги",t.loungers),
   ...berths());
 const editPosts=t.textureSide==="post";
 const textureMap=editCard&&woodMap(editCard,textureMapTint?textureTint(editPosts?"post":"deck"):null);
 function textureHeading(card){
   if(card.preset)return div("pb-heading",card.name||"Текстура");
   const slot=t.textureEdit;
   if(renaming?.slot!==slot)return h("button",{className:"pb-heading pb-texturename",title:"Переименовать текстуру",
     onClick:()=>setRenaming({slot})},card.name);
   function finish(input,cancel){
     if(renaming.done)return;
     renaming.done=true;
     setRenaming(null);
     const label=input.value.trim();
     if(cancel||!label||label===card.name||label===say(card.name))return;
     if(textures.some((other,i)=>i!==slot&&[other.name,say(other.name)].some(name=>name.toLowerCase()===label.toLowerCase()))){
       setHint("Такое имя уже занято");return;
     }
     send("renameTexture:"+slot+":"+label);
   }
   return h("input",{className:"pb-texturename",ref:textureFocus,defaultValue:say(card.name),maxLength:32,autoFocus:true,
     title:"Название текстуры",onBlur:e=>finish(e.target,false),onKeyDown:e=>{
       e.stopPropagation();
       if(e.key==="Enter"||e.key==="Escape"){e.preventDefault();finish(e.target,e.key==="Escape")}
     }});
 }
 // A pontoon has no piles, so there is no row for the settings of their texture to belong to.
 const textureWindow=!editCard||editPosts&&floats?null:div("pb-column pb-side pb-texturewin",div("pb-railframe"),
   h("div",{className:"pb-sidehead"},textureHeading(editCard),div("pb-textureof",editPosts?"Текстура опор":"Текстура настила"),
     h("div",{className:"pb-sideacts"},
       editCard.preset&&h("button",{className:"pb-close",title:"Сбросить до дефолта",onClick:()=>send("resetTexture:"+(editPosts?"post":"deck")+":"+t.textureEdit)},h("img",{src:asset("reset"),alt:""})),
       !editCard.preset&&h("button",{className:"pb-close",title:"Удалить текстуру",onClick:()=>send("dropTexture:"+(editPosts?"post":"deck")+":"+t.textureEdit)},h("img",{src:asset("trash"),alt:""})),
       h("button",{className:"pb-close",title:"Закрыть",onClick:()=>send("closeTexture")},closeMark()))),
   div("pb-texturegrid",
     setting(caption("textureGrain","Волокно"),h(PierSlider,{field:"textureGrain",value:grain,min:1,max:4,step:1,scale:1,unit:""})),
     setting(caption("textureKnots","Сучки кол-во"),h(PierSlider,{field:"textureKnots",value:knots,min:0,max:5,step:1,scale:1,unit:""})),
     setting(caption("textureKnotSize","Размер сучков"),h(PierSlider,{field:"textureKnotSize",value:knotSize,min:1,max:6,step:1,scale:1,unit:""})),
     setting(caption("textureNoise","Шум"),h(PierSlider,{field:"textureNoise",value:noise,min:1,max:10,step:1,scale:1,unit:""})),
     setting(caption("textureWave","Волна"),h(PierSlider,{field:"textureWave",value:wave,min:1,max:6,step:1,scale:1,unit:""})),
     setting(caption("textureSharp","Четкость"),h(PierSlider,{field:"textureSharp",value:sharp,min:1,max:6,step:1,scale:1,unit:""})),
     setting(caption("textureScale","Масштаб"),h(PierSlider,{field:"textureScale",value:textureScale,min:.1,max:1,step:.05,scale:1,unit:"×"})),
   h("div",{className:"pb-texturemap","data-scale":textureScale},
     textureMap?h("img",{src:textureMap,alt:""}):h("span",{className:"pb-texturegen"}),
     h("button",{className:"pb5-button pb-texturemaptint"+(textureMapTint?" pb5-active":""),title:textureMapTint?"Показать без цвета":"Показать в цвете доски",
       onClick:()=>{setTextureMapTint(!textureMapTint);setHint(textureMapTint?"Карта без цвета":"Карта в цвете доски");},
       onMouseEnter:()=>setHint("Цвет только на этой карте, пирс не меняется"),onMouseLeave:()=>setHint("")},
       icon("tone",14)))));
 const fold=(index,title,aside,headClass,...body)=>{
   const heading=div("pb-heading"+(headClass?" "+headClass:""),title);
   if(compact)return [title&&(aside?line(heading,aside):heading),...body];
   const open=deckFold===index;
   const toggle=()=>setDeckFold(open?-1:index);
   return [foldHead(title,open,toggle,headClass,aside?h("div",{className:"pb-foldaside",onClick:e=>e?.stopPropagation?.()},aside):null),
     open?div("pb-foldbody",...body):null];
 };
 const rails=railPicker(t.railTypes,s.railFence,s,setHint,railFilter,setRailFilter,railScroll,setRailScroll,railDrag,railOpen,on=>{setRailOpen(on);if(on)setLoungeOpen(false)},showPreview,railBox,railRoom);
 const railChoice=(t.railTypes||[]).find(item=>item.id===s.railFence);
 const railTint=!!(!moored&&s.rail&&!customRail(s.railFence)&&railChoice&&railChoice.channels);
 const railPalette=railTint&&div("pb-railtint",
   !compact&&div("pb-heading","Цвет перил"),
   h("button",{title:"Как в игре",className:"pb5-button pb-railkeep"+(!s.railColorSet?" pb5-active":""),
     onClick:()=>send("railColor:-1"),onMouseEnter:()=>setHint("Как в игре"),onMouseLeave:()=>setHint("")},
     h("img",{src:asset("crosshair"),style:{width:"14rem",height:"14rem",margin:0}})),
   ...names.map((name,i)=>h("button",{key:"rail"+name,title:"Цвет перил: "+name,
     className:"pb-swatch"+(s.railColorSet&&s.railColor===i?" pb-swatchon":""),
     onClick:()=>send("railColor:"+i),onMouseEnter:()=>setHint(name),onMouseLeave:()=>setHint("")},h("img",{src:asset("sample"+i),className:"pb-swatchpic"}))));
 const moorNumber=(key,title,rest,min,max,step)=>compact?number(key,title,min,max,step)
   :setting(caption(key,title),h(PierSlider,{key,field:key,rest,value:s[key],min,max,step,scale:1,unit:"м"}));
 const berthed=!!t.marina?.on;
 const moorPart=()=>[
   h("div",{onMouseEnter:()=>setHint(berthed?"Стойки стоят между судами. Перил у понтона нет":"Столбики вдоль края, к ним привязывают суда. Перил у понтона нет"),onMouseLeave:()=>setHint("")},flag("moorPosts","Швартовые стойки")),
   // The places of the boats set the step, so the player has none to choose.
   mute(!s.moorPosts,...(items=>compact?[div("pb-compactrow pb-widerow",...items)]:items)([
     ...(berthed?[]:[moorNumber("moorStep","Шаг стоек",5,2,10,.5)]),moorNumber("moorHeight","Высота стоек",.6,.3,1.2,.05)]),
     berthed&&!compact&&div("pb-note","Стойки стоят между судами")),
   h("div",{onMouseEnter:()=>setHint("Высокие сваи у края удерживают понтон на месте"),onMouseLeave:()=>setHint("")},flag("guidePiles","Направляющие сваи")),
   ...(s.guidePiles&&Number.isFinite(s.pileHeight)?(item=>[compact?div("pb-compactrow pb-widerow",item):item])(moorNumber("pileHeight","Высота свай",2,.5,4,.1)):[])];
 const railPart=moored?moorPart():[
   // Only custom rails have a preview, so the switch shows it when it turns those on.
   div("pb-railhead",flag("rail","Перила",()=>{if(!s.rail&&customRail(s.railFence))showPreview()}),
     compact&&railTint&&h("button",{ref:railTintKey,title:"Цвет перил",className:"pb5-button pb-railtintbtn"+(railTintOpen?" pb5-active":""),
       onClick:()=>setRailTintOpen(!railTintOpen),onMouseEnter:()=>setHint("Цвет перил"),onMouseLeave:()=>setHint("")},
       // Four woods stand for the palette until a color is chosen, then the button shows that color.
       s.railColorSet?h("img",{src:asset("sample"+Math.max(0,Math.min(names.length-1,s.railColor||0))),className:"pb-swatchpic"})
         :div("pb-woodquad",...[0,6,3,5].map(i=>h("div",{key:i,style:{backgroundColor:"#"+woodColors[i].toString(16).padStart(6,"0")}})))),
     mute(!s.rail,rails[0])),
   compact&&railTint&&railTintOpen&&h("div",{ref:railTintBox},railPalette),
   customRail(s.railFence)&&mute(!s.rail,compact?div("pb-compactrow pb-widerow",number("railHeight","Высота перил",.5,1.6,.05),railLook(s).baluster?number("railPostStep","Шаг стоек",.8,3,.1):number("railStep","Шаг стоек",.8,3,.1),railLook(s).baluster?number("railStep","Шаг штакет",.20,.50,.05,100,"см"):null):[number("railHeight","Высота перил",.5,1.6,.05),railLook(s).baluster?number("railPostStep","Шаг стоек",.8,3,.1):number("railStep","Шаг стоек",.8,3,.1),railLook(s).baluster?number("railStep","Шаг штакет",.20,.50,.05,100,"см"):null]),
   !compact&&railPalette];
 // A pontoon has sun loungers along its middle in place of the benches at the edge, once the game sends them.
 // A pier has them beside its benches, in a section of their own, once the game says that it can put them there.
 const lounging=floats&&Number.isFinite(s.loungers);
 const pierLounging=!floats&&!!t.pierFurniture&&Number.isFinite(s.loungers);
 const loungeTile=(title,glyph,on,act)=>h("button",{key:title,title,className:"pb5-button"+(on?" pb5-active":""),
   onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint(""),onClick:act},icon(glyph,20));
 const loungeShown=loungeOpen&&(lounging||pierLounging)&&s.loungers>0;
 // A click on an arrangement opens its settings, like a texture of the generator. A click on the chosen one closes them again.
 const layoutTiles=()=>div("pb-seats",...[[0,"Линия","loungeRow"],[2,"Шахматный порядок","loungeCheck"]].map(([id,title,glyph])=>{
   const on=(s.loungerLayout===2?2:0)===id;
   return loungeTile(title,glyph,on,()=>{
     if(on&&loungeShown){setLoungeOpen(false);return}
     if(!on)send("loungerLayout:"+id);
     if(t.textureEdit>=2)send("closeTexture");
     setRailOpen(false);setLoungeOpen(true);
   });
 }));
 const parasolTiles=()=>div("pb-seats",...[1,2,4].map((bit,i)=>loungeTile("Зонт 0"+(i+1),"parasol"+(i+1),!!(s.parasolKinds&bit),()=>send("parasols:"+bit))));
 const loungePart=()=>{
   // While the window is open the row is its tab. In the compact view the window takes the place of this very column.
   const tab=loungeShown&&!compact;
   return [
     line(div("pb-heading","Шезлонги"),div("pb-seats",...[[1,"С подлокотниками · DeckChair01"],[2,"Складной · DeckChair02"],[4,"С подушкой · DeckChair03"]]
       .map(([bit,title],i)=>loungeTile(title,"lounger"+(i+1),!!(s.loungers&bit),()=>send("loungers:"+bit))))),
     mute(!s.loungers,...(compact?[div("pb-compactrow pb-loungerow",layoutTiles(),parasolTiles())]
       :[div("pb-textureblock pb-loungetab"+(tab?" pb-texturetab":""),tab&&div("pb-textureedge"),line(caption("loungeRow","Расстановка"),layoutTiles())),
         line(caption("parasols","Зонты"),parasolTiles())]))];
 };
 const loungeSet=(key,glyph,title,tip,rest,min,max,step,unit,low,keys)=>h("div",{className:"pb-setting",onMouseEnter:()=>setHint(tip),onMouseLeave:()=>setHint("")},
   keys?div("pb-finehead",caption(glyph,title),keys):caption(glyph,title),h(PierSlider,{key,field:key,rest,low,value:Math.max(min,s[key]||0),min,max,step,scale:1,unit}));
 const loungeWindow=!loungeShown?null:div("pb-column pb-side pb-texturewin pb-loungewin",div("pb-railframe"),
   h("div",{className:"pb-sidehead"},div("pb-heading","Расстановка шезлонгов"),
     h("div",{className:"pb-sideacts"},compact&&layoutTiles(),
       h("button",{className:"pb-close",title:"Сбросить расстановку",onClick:()=>send("loungerReset")},h("img",{src:asset("reset"),alt:""})),
       h("button",{className:"pb-close",title:"Закрыть",onClick:()=>setLoungeOpen(false)},closeMark()))),
   div("pb-texturegrid",
     loungeSet("loungerRows","loungerRows","Ряды","Сколько рядов поставить. Лишние, которым не хватает места, не ставятся",1,1,20,1,""),
     loungeSet("loungerStep","loungerStep","Плотность","Расстояние между соседними шезлонгами: чем меньше, тем теснее",2.5,1.25,6,.25,"м"),
     loungeSet("loungerGap","loungerGap","Между рядами","Проход между рядами. Авто — ряды от края до края",0,0,8,.25,"м","авто"),
     loungeSet("loungerTurn","loungerTurn","Угол","Поворот рядов: куда смотрят шезлонги",0,0,355,5,"°",null,div("pb-finekeys",...[["−",-1,"Повернуть на 1° против часовой стрелки"],["+",1,"Повернуть на 1° по часовой стрелке"]].map(([label,way,title])=>
       h("button",{key:label,title,className:"pb5-button",onClick:()=>send("loungerTurn:"+((s.loungerTurn||0)+way+360)%360),onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("Поворот рядов: куда смотрят шезлонги")},label)))),
     loungeSet("loungerNoise","textureNoise","Шум поворота","Насколько неровно повёрнуты шезлонги",0,0,10,1,""),
     loungeSet("loungerShift","loungerShift","Шум смещения","Насколько шезлонги сдвинуты со своих мест",0,0,10,1,"")),
   // Rows from edge to edge begin at both of them, so there is nothing to choose.
   div("pb-loungestart"+(s.loungerRows>1&&!s.loungerGap?" pb-muted":""),...[[0,"От центра","Ряды стоят посередине настила"],[1,"От края","Ряды начинаются от края, на который смотрят шезлонги. Другой край выбирает «Угол»"]].map(([id,title,tip])=>
     h("button",{key:id,title,className:"pb5-button"+(!!s.loungerEdge===!!id?" pb5-active":""),onClick:()=>send("loungerEdge:"+id),onMouseEnter:()=>setHint(tip),onMouseLeave:()=>setHint("")},title))),
   loungeMap(s,!!t.walkway));
 const seatPart=lounging?loungePart():[
   line(div("pb-heading","Скамейки"),div("pb-seats",...[[1,"garden03","Деревянная скамейка · GardenBench03"],[4,"garden04","Лавка без спинки · GardenBench04"],[8,"garden01","Скамейка с подлокотниками · GardenBench01"],[2,"stool","Табуреты"]].map(([bit,id,label])=>{
     return h("button",{key:bit,title:label,className:"pb5-button"+((s.seating&bit)?" pb5-active":""),
       onMouseEnter:()=>setHint(label),onMouseLeave:()=>setHint(""),onClick:()=>send("seating:"+bit)},icon(id,bit===2?16:20))
   }))),mute(!s.seating,flag("randomSeats","Случайный спавн")),
   mute(!s.seating,compact?div("pb-compactrow pb-widerow",number("seatSpacing","Шаг сидений",2.5,15,.5),s.randomSeats&&cycle("skipChance","Шанс пропуска","skipChance",s.skipChance??25,compactSteps.skipChance,1,"%")):number("seatSpacing","Шаг сидений",2.5,15,.5)),
   !compact&&mute(!s.seating||!s.randomSeats,setting(caption("skipChance","Шанс пропуска"),
     h(PierSlider,{key:"skipChance",field:"skipChance",value:s.skipChance??25,min:0,max:100,step:5,scale:1,unit:"%"})))];
 const marinaBody=()=>{
   const m=marina;
   // Every command names the contour it was made for. The game drops it once another one is chosen.
   const to="marina:@"+encodeURIComponent(m.selected)+":";
   const pick=(command,title,on,label,glyph,off)=>h("button",{key:command,title,className:"pb5-button"+(on?" pb5-active":"")+(off?" pb-muted":""),
     onClick:()=>{if(!off)send(to+command)},onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},glyph&&icon(glyph,16),label);
   const turn=(command,title,on,glyph,mini)=>h("button",{className:"pb-setting pb-switchrow"+(mini?" pb-turnmini":""),title,onClick:()=>send(to+command),
    ...(mini?{onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")}:{})},
     mini?icon(glyph,16):caption(glyph,title),div("pb-switch"+(on?" pb-on":""),div("pb-ball")));
   const metres=v=>Number.isFinite(v)?dec(Math.round(v*10)/10)+" м":"?";
   const head=[turn("on","Суда у пирса",m.on,"boat")];
   if(!m.on)return [...head,div("pb-note",(floats?"Понтон":"Пирс")+" без судов. Выбор судов и настройки сохраняются.")];
   const sideHint="Лево и право — по ходу от начала пирса к концу";
   const sides=moorSides.map(([id,name,glyph])=>pick("side:"+id,name+" · "+sideHint,m.side===id,compact?null:id==="both"?"Обе":name,glyph));
   const lies=[["end","Торцом",false],["along","Вдоль",true]].map(([id,name,along])=>
     pick("lie:"+id,name+" к пирсу",m.alongside===along,compact?null:name,along?"lieAlong":"lieEnd"));
   // The name of a size only filters the cards, a second click shows them all. The box beside it picks the whole size.
   const sized=id=>m.sizes.find(item=>item.id===id)||{},shownSize=sized(boatSize).count?boatSize:"";
   const hinted=words=>({title:words,onMouseEnter:()=>setHint(words),onMouseLeave:()=>setHint("")});
   const sizes=boatSizes.map(([id,name,range,glyph])=>{
     const size=sized(id),all=size.count||0,on=size.picked||0,whole=all>0&&on===all,lit=shownSize===id;
     return div("pb-boatsize-key"+(lit?" pb-boatsize-on":"")+(all?"":" pb-muted"),
       h("button",{className:"pb-sizetick"+(whole?" pb-ticked":""),onClick:()=>{if(all)send(to+"size:"+id)},...hinted((whole?"Снять выбор":"Выбрать все")+" · "+name+" · "+range)},
         div("pb-tickbox",whole?icon("check",12):on>0&&div("pb-tickpart"))),
       h("button",{className:"pb-sizeshow",onClick:()=>{if(all)setBoatSize(lit?"":id)},...hinted(name+" · "+range+(all?" · выбрано "+on+" из "+all:" · таких моделей нет"))},
         icon(glyph,16),!compact&&say(name)+" "+on+"/"+all));
   });
   // The compact cards carry no words: the picture tells the size, the hint tells the rest.
  const cards=m.boats.filter(boat=>!shownSize||boat.size===shownSize).map(boat=>{
     const state=boat.state==="missing"?"нет в игре":boat.state==="changed"?"размеры изменились":"";
     const named=String(boat.name||"").replace(/\s*\(floating\)/i,"");
     const title=[named,metres(boat.length)+" × "+metres(boat.width),
       boat.draft>=0?"осадка "+metres(boat.draft):"осадка неизвестна",state,!boat.icon&&"без миниатюры"].filter(Boolean).join(" · ");
     return h("button",{key:boat.key,title,className:"pb-boat"+(boat.picked?" pb-boaton":"")+(boat.state==="missing"?" pb-boatgone":"")+(compact?" pb-boatmini"+(boat.state==="changed"?" pb-boatchanged":""):""),
       onClick:()=>send(to+"type:"+boat.key),onMouseEnter:()=>setHint(title),onMouseLeave:()=>setHint("")},
       h(BoatPic,{key:boat.icon||"none",src:boat.icon,glyph:compact?boatSizes.find(([id])=>id===boat.size)?.[3]:undefined}),!compact&&div("pb-boatname",named),!compact&&div("pb-boatsize"+(state?" pb-boatstate":""),state||metres(boat.length)));
   });
   const level=(field,title,glyph,value,max,step,steps,unit)=>compact
     ?cycle(to+field,title,glyph,value,steps,1,unit)
     :setting(caption(glyph,title),h(PierSlider,{key:m.selected+field,field:to+field,rest:field==="fill"?75:3,value,min:0,max,step,scale:1,unit}));
   const levels=[level("fill","Заполненность","berthFill",m.fill,100,5,[0,25,50,75,100],"%"),
     level("interval","Интервал","berthGap",m.interval,10,.5,[0,1,2,3,5,8,10],"м")];
   return [...head,
     div("pb-marinarow"+(compact?" pb-marinatight":""),...(m.around?[]:[...sides,h("div",{className:"pb-marinagap"})]),...lies,
     ...(compact?[h("div",{className:"pb-marinagap"}),...sizes]:[])),
   !compact&&div("pb-marinarow pb-boatsizes",...sizes),
     cards.length>0&&div("pb-boats"+(compact?" pb-boatsmini":""),...cards),
     ...(compact?[div("pb-compactrow pb-marinalevels",...levels,turn("random","Случайный выбор судов",m.random,"randomShades",true))]:levels),
     !compact&&turn("random","Случайный выбор судов",m.random,"randomShades")];
 };
 const supports=floats?null:fold(1,compact?"":"Опоры и подкосы",null,"pb-supports",
     div("pb-frame",flag("posts","Сваи"),mute(!s.posts,flag("braces","Подкосы"))),
     mute(!s.posts,compact?div("pb-compactrow pb-widerow",number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см"),s.braces&&number("braceHeight","Высота подкосов",.5,4.5,.1)):[number("spacing","Шаг свай",2,12,.5),number("diameter","Диаметр",.15,.8,.01,100,"см")]),
     !compact&&mute(!s.posts||!s.braces,number("braceHeight","Высота подкосов",.5,4.5,.1)),
     mute(!s.posts,textureBlock("post",s.postTextureSlot??0,postTextureTurn)));
 const marinaPart=marina?fold(3,"Марина",null,"pb-supports",...marinaBody(),...(compact?marinaWarnings():[])):null;
 // The compact height is one box with an arrow up and an arrow down. They move by the lift step, but the height keeps only tenths.
 const levelNow=Math.round((s.level||0)*100)/100,levelStep=liftStep/100;
 const levelArrow=(face,title,way,look="pb-levelarrow")=>{
   const afloat=overWater!==null,step=afloat?.05:levelStep,now=afloat?overWater:levelNow;
   const next=afloat?Math.max(waterLow,Math.min(waterHigh,Math.round((now+way*step)*100)/100)):Math.max(-5,Math.min(5,Math.round((now+way*step)*100)/100)),off=next===now;
   return h("button",{className:look+(off?" pb-muted":""),title,onClick:()=>{if(!off)send((afloat?"overWater:":"level:")+next)},
     onMouseEnter:()=>setHint(title+" на "+meters(step*100)+" · только этот "+(afloat?"понтон":"контур")),onMouseLeave:()=>setHint("")},face);
 };
 // The detailed height has the control of the top bar, which moves the whole pier, and shares its step.
 const levelRow=()=>h("div",{className:"pb-levelrow",onMouseEnter:()=>setHint(levelHint),onMouseLeave:()=>setHint("")},
   setting(caption("level","Высота контура"),div("pb-levelkeys",
     div("pb-lift",levelArrow(icon("down"),"Опустить контур",-1,"pb5-button"),div("pb-level",(levelNow>0?"+":"")+meters(Math.round(levelNow*100))),levelArrow(icon("up"),"Поднять контур",1,"pb5-button")),
     liftStepKey())));
 const levelTitle=overWater!==null?"Над водой "+shownOf(overWater,100,"см"):floats?"Высота контура: по уровню воды":"Высота контура "+shownOf(levelNow,1,"м");
 const levelHint="Высота только этого контура, от общей высоты пирса";
 const waterHint="Высота настила над водой. Понтон держится на уровне воды";
 const levelBox=()=>div("pb-levelbox",
   h("div",{className:"pb-levelface",title:levelTitle,
     onMouseEnter:()=>setHint(overWater!==null?waterHint:floats?"Понтон держится на уровне воды":levelHint),onMouseLeave:()=>setHint("")},
     icon("level",16),div("pb-increment",overWater!==null?shownOf(overWater,100,"см"):floats?"вода":shownOf(levelNow,1,"м"))),
   (!floats||overWater!==null)&&div("pb-levelarrows",levelArrow(icon("chevronUp",12),floats?"Поднять понтон":"Поднять контур",1),levelArrow(icon("chevronDown",12),floats?"Опустить понтон":"Опустить контур",-1)),
   // The step of the whole pier is the step of these arrows too. A pontoon has a step of its own.
   !floats&&liftStepKey());
 const edgeTitle=moored?"Швартовка и мебель":"Перила и скамейки";
 // Only a walkway has boards that turn with it.
 const turnTitle="Доски по поворотам",turnTip={onMouseEnter:()=>setHint("Доски поворачивают вместе с дорожкой. Выключено — все лежат в одну сторону"),onMouseLeave:()=>setHint("")};
 const turnPart=t.walkway&&typeof t.turnBoards==="boolean"&&h("button",{className:"pb5-button pb-boardturn"+(t.turnBoards?" pb5-active":""),title:turnTitle,onClick:()=>send("turnBoards"),...turnTip},icon("turnBoards",18));
 // The tone of the wood stands to the right of the boards. An open palette needs that room, so the tone moves to the row below it.
 const woodTone=()=>cycle("tone","Тон древесины","tone",s.tone,compactSteps.tone,1,"%");
 const deckParts=[
   fold(0,"Настил и контур",div("pb-boardturns",turnPart,boardTurn),"",
     !compact&&(overWater!==null?h("div",{onMouseEnter:()=>setHint(waterHint),onMouseLeave:()=>setHint("")},
       setting(caption("level","Над водой"),h(PierSlider,{key:"overWater",field:"overWater",rest:.35,value:overWater,min:waterLow,max:waterHigh,step:.05,scale:100,unit:"см"})))
       :floats?line(caption("level","Высота контура"),text("по уровню воды")):levelRow()),
     // A pontoon has an edge of its own.
     compact?div("pb-compactrow pb-deckrow",levelBox(),
       !floats&&number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
       number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см")):
     [!floats&&number("rim","Вынос борта",0,1.5,.05,100,"см"),number("width","Ширина доски",.2,1.5,.01,100,"см"),
     number("gap","Зазор между досками",.01,.10,.01,100,"см"),number("thickness","Толщина",.04,.4,.01,100,"см"),
     setting(caption("tone","Тон древесины"),
       h(PierSlider,{key:"tone",field:"tone",value:s.tone,min:-70,max:50,step:1,scale:1,unit:"%"}))],
     div("pb-boardrow"+(compact&&picked<0?" pb-tonerow":""),
       boardCube(0,s.color,picked===0),
       boards>1&&boardCube(1,s.color2,picked===1),
       boards>2&&boardCube(2,s.color3,picked===2),
       boards<3&&h("button",{title:"Добавить цвет",className:"pb-boardcube pb-boardadd",onClick:()=>{send("addBoard");setBoardPick(boards)},
         onMouseEnter:()=>setHint("Добавить цвет"),onMouseLeave:()=>setHint("")},"+"),
       boards>1&&h("button",{title:"Убрать цвет",className:"pb-boardcube pb-boardadd",onClick:()=>{send("dropBoard");setBoardPick(-1)},
         onMouseEnter:()=>setHint("Убрать цвет"),onMouseLeave:()=>setHint("")},"−"),
       palette,compact&&picked<0&&woodTone()),
     picked<0?null:compact?div("pb-compactrow pb-widerow",cycle(picked===2?"shade3":picked===1?"shade2":"shade","Тон доски "+(picked+1),"tone",picked===2?s.shade3:picked===1?s.shade2:s.shade,compactSteps.shade,1,"%"),woodTone()):setting(caption("tone","Тон доски "+(picked+1)),
       h(PierSlider,{key:picked===2?"shade3":picked===1?"shade2":"shade",field:picked===2?"shade3":picked===1?"shade2":"shade",value:picked===2?s.shade3:picked===1?s.shade2:s.shade,min:0,max:200,step:1,scale:1,unit:"%"})),
     div("pb-frame pb-shaderow",flag("variation","Оттенки досок"),mute(!s.variation,flag("randomShades","Случайный порядок"))),
     textureBlock("deck",s.textureSlot??0,textureTurn)),
   ...(compact?[div("pb-gap"),...(supports?[supports,div("pb-gap")]:[]),...railPart]:[supports,fold(2,edgeTitle,null,"",...railPart,div("pb-gap"),...seatPart),pierLounging&&fold(4,"Мебель",null,"",...loungePart()),marinaPart])].flat();
 const deck=compact?div("pb-column pb-deck",...deckParts):div("pb-column pb-deck pb-folds",h(FoldScroll,{open:String(deckFold<0||floats&&deckFold===1||!pierLounging&&deckFold===4?"":["Настил и контур","Опоры и подкосы",edgeTitle,"Марина","Мебель"][deckFold]||"")},...deckParts));
 // The compact view has no totals: the furniture takes their column, and the marina follows it.
 const more=compact&&div("pb-column pb-deck pb-more",...seatPart,...(pierLounging?loungePart():[]),...(marinaPart||[]));
 const columns=[deck,textureWindow||(!moored&&s.rail&&rails[1])||loungeWindow||summary||more];
 // How the next entrance leads down or up. Those that stand are changed in the first column.
 const climbs=[["Авто","Для новых входов: мод выбирает сам, до 1,8 м ступени, выше пандус","auto","Авто"],["Ступени","Для новых входов: ступени","stairs","Ступени"],["Пандус","Для новых входов: пандус, а где он не помещается — ступени","ramp","Пандус"],["Лестница","Для новых входов: вертикальная лестница, жители по ней не ходят","ladder","Лестница"]];
 const climb=climbs[s.climb]?s.climb:0;
 const climbHint=i=>({onMouseEnter:()=>setHint(climbs[i][1]),onMouseLeave:()=>setHint("")});
 const climbRow=compact
   ? h("button",{className:"pb5-button pb-liftstep pb-compactstep",title:"Переход у новых входов: "+climbs[climb][0].toLowerCase()+" · нажмите для смены",onClick:()=>send("climb:"+(climb+1)%climbs.length),...climbHint(climb)},
       icon(climbs[climb][2],16),div("pb-increment",climbs[climb][3]))
   : div("pb-kinds pb-climbs",...climbs.map(([name],i)=>
       h("button",{key:i,title:"Переход у новых входов: "+name.toLowerCase(),className:"pb5-button"+(climb===i?" pb5-active":""),onClick:()=>send("climb:"+i),...climbHint(i)},icon(climbs[i][2],25))));
 const controls=div("pb-block pb-controls",
    line(div("pb-heading",t.area.toFixed(1)+" м²"),h("button",{className:"pb5-button pb-trash",title:edit?"Удалить пирс":"Очистить контур",onClick:()=>send("remove")},icon("trash",17))),
    btn("Точки","nodes",pointsOn&&!t.placing&&!t.pathMode,"nodes"),
    btn("Дорожка","path",!!t.pathMode&&!t.placing,"walkway"),
    btn("Входы","entrance",t.placing,"openEntry",(s.entries?.length|| (s.openEntry?1:0))&&t.count>=3?(s.entries?.length||1):0),
    t.pathMode&&!t.placing&&(compact?div("pb-compactrow",cycle("pathWidth","Ширина дорожки","walkway",t.pathWidth||2.4,compactSteps.pathWidth,1,"м")):div("pb-pathwidth",text("Ширина"),h(PierSlider,{field:"pathWidth",value:t.pathWidth||2.4,min:1,max:14,step:.1,scale:1,unit:"м"}))),
    t.placing&&div("pb-note","Край — новый вход, вход — настройки, ПКМ — убрать."),
    div("pb-step"+(t.grid?"":" pb-step-off"),
       h("button",{className:"pb5-button pb-step-toggle"+(t.grid?" pb5-active":""),title:"Привязка к шагу длины",
          onClick:()=>send("grid"),onMouseEnter:()=>setHint("Нажмите, чтобы "+(t.grid?"отключить":"включить")+" привязку к шагу длины"),onMouseLeave:()=>setHint("")},
          icon("length",19),"Шаг длины"),
       h("button",{className:"pb5-button pb-liftstep pb-lengthstep",title:lengthTitle,onClick:()=>send("lengthStep:"+(lengthStep>=6?1:lengthStep+1)),
          onMouseEnter:()=>setHint("Шаг длины · нажмите для смены"),onMouseLeave:()=>setHint("")},
          ...stepBars(lengthStep,[1,2,3,4,5,6]),
          div("pb-increment",lengthStep+" м"))),
    h("div",{className:"pb-zones",onMouseEnter:()=>setHint("Зелёная линия показывает проход и парковую зону. По краю проход остаётся всегда."),onMouseLeave:()=>setHint("")},
      ...(compact?[div("pb-compactrow",
        cycle("walkWidth","Ширина прохода","walk",s.walkWidth,compactSteps.walkWidth,1,"м"),
        cycle("entryWidth","Ширина входа","entryWidth",s.entryWidth,compactSteps.entryWidth,1,"м")),
        div("pb-compactrow",climbRow)]:
      [caption("walk","Ширина прохода"),h(PierSlider,{field:"walkWidth",value:s.walkWidth,min:1,max:10,step:.5,scale:1,unit:"м"}),
        h("div",{onMouseEnter:()=>setHint("Ширина новых входов. Готовые входы настраиваются в «Входы»"),onMouseLeave:()=>setHint("Зелёная линия показывает проход и парковую зону. По краю проход остаётся всегда.")},caption("entryWidth","Ширина входа"),h(PierSlider,{field:"entryWidth",value:s.entryWidth,min:1,max:12,step:.5,scale:1,unit:"м"})),climbRow])));
 return wrap(heading,div("pb-body",snapButtons,controls,
   h("div",{className:"pb-block pb-settings",onMouseDown:e=>{
     if(boardPick<0)return;
     const node=e.target;
     if(node&&node.closest&&node.closest(".pb-boardrow"))return;
     setBoardPick(-1);
   }},wood,...columns),costs))
}
export const hasCSS=true;
export default function register(registry){
 try{
  registry.append("GameTopLeft",protectedView(Launcher));
  registry.append("Game",protectedView(Panel));
 }catch(error){console.error("[PierBuilder] UI register",error);}
}







// Textures of the wood, their pictures and the tones of the boards.
import {canvasUrl} from "./png.mjs";
import {h} from "./words.mjs";
import {warpKnotGrain,woodKnot,woodNoise} from "../PierBuilderKnotGrain.mjs";
export const presetTextures=[{name:"Мелкое",preset:true,photo:1,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:2,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Причал 1",preset:true,photo:3,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Причал 2",preset:true,photo:4,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Сосна",preset:true,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:0,grain:3,knots:4,knotSize:3,noise:4,wave:3,sharp:4,scale:1},{name:"Кедр",preset:true,photo:0,grain:2,knots:2,knotSize:3,noise:2,wave:4,sharp:3,scale:1},{name:"Тик",preset:true,photo:0,grain:3,knots:1,knotSize:3,noise:5,wave:2,sharp:3,scale:1},{name:"Ясень",preset:true,photo:0,grain:1,knots:0,knotSize:3,noise:2,wave:5,sharp:4,scale:1}];
const textureSrc=card=>card.photo===1?"woodFine.jpg":card.photo===2?"woodOak.jpg":"";
// The woods of the game have no file in the mod, the game sends their pictures, src/GameWood.cs.
let sent={raw:null,pictures:{}};
export const takePictures=raw=>{
 if(raw===sent.raw)return;
 let pictures=null;
 try{pictures=(typeof raw==="string"?JSON.parse(raw):raw)?.pictures}catch{}
 sent={raw,pictures:pictures||{}};
};
const gameWood=card=>card.photo>=3;
export const textureShown=card=>!gameWood(card)||!!sent.pictures[card.photo];
export const woodColors=[0xE3BE8A,0xAB7749,0x865332,0x593728,0x9D9485,0x485055,0xC56A3C,0xF0E0C4];
export const boardPaint=(style,posts)=>{
 const look=style||{};
 const id=Math.max(0,Math.min(woodColors.length-1,look.color??1));
 const rgb=woodColors[id];
 let r=((rgb>>16)&255)/255,g=((rgb>>8)&255)/255,b=(rgb&255)/255;
 const value=boardToneValue(look,0),amount=Math.min(1,Math.abs(value)/100),target=value<0?0:1;
 r+=(target-r)*amount;g+=(target-g)*amount;b+=(target-b)*amount;
 const shade=posts?.58:1;
 return [r*shade,g*shade,b*shade];
};
export const texturePreview=(card,tint)=>{
 if(gameWood(card))return textureShown(card)?{src:sent.pictures[card.photo],gen:false,color:!tint}:null;
 const file=textureSrc(card);
 if(file)return {src:"coui://ui-mods/images/pierbuilder/"+file,gen:false,color:!tint};
 const map=woodMap(card,tint);
 return map?{src:map,gen:true,color:!!tint}:null;
};
const woodMaps=new Map();
export const woodMap=(card,tint)=>{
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
export const toneValue=shade=>{
  shade=shade??-20;
  if(shade<=-20)return -50+50*(shade+70)/50;
  return 50*(shade+20)/70;
};
export const boardToneValue=(style,slot)=>{
  const look=style?.style||style||{};
  const shade=slot===2?look.shade3:slot===1?look.shade2:look.shade;
  return toneValue(look.tone??-30)+(shade??100)-100;
};
export const toned=(src,value,pic)=>{
  const amount=Math.min(1,Math.abs(value)/100);
  return h("span",{className:"pb-tonepic "+pic},
    h("img",{src,className:"pb-toneimg"}),
    h("span",{className:"pb-tonewash",style:{background:value<0?"#000":"#fff",opacity:amount}}));
};

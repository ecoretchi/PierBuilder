// Pictures the panel draws itself: the side of the rails and the wood.
import assert from "node:assert/strict";
import {inflateSync} from "node:zlib";
import {game,slots,resetPanel,buttons,openDeck} from "./rig.mjs";

{
 const posts=[];
 globalThis.document={createElement(){
  const canvas={width:0,height:0,getContext(){
   return {createLinearGradient(){return {addColorStop(){}}},createImageData(w,h){return {data:new Uint8ClampedArray(w*h*4),width:w,height:h}},putImageData(){},
    fillRect(x,y,w){if(Math.abs(w-8)<.01)posts.push(x+w/2)},
    beginPath(){},rect(){},clip(){},save(){},restore(){},stroke(){},moveTo(){},lineTo(){},fillStyle:"",strokeStyle:"",lineWidth:0,lineCap:""};
  },toDataURL(){return "data:image/png;base64,rail"}};
  return canvas;
 }};
 game.state={ready:true,active:true,editing:true,style:{rail:true,railFence:"custom",railParts:true,railBar:true,railV:true,railHeight:1.05,railStep:2,railMid:.504}};
 resetPanel();
 const preview=JSON.stringify(slots.Game());
 assert.ok(preview.includes("pb-railmap"),"custom rails still draw the side preview");
 assert.ok(posts.length>=3,"the side preview draws the stepped posts");
 assert.ok(posts.every(x=>Math.abs(x-224)>.5),"the side preview does not plant a post on the right edge");
 const px=(224-16)/6.6;
 assert.ok(posts.some(x=>Math.abs(x-(16+6*px))<.6),"the side preview keeps the real post step");
 delete globalThis.document;
}
console.log("PASS rail preview clips the post that crosses the right edge");

{
 globalThis.document={createElement(){
  const canvas={width:0,height:0,getContext(){
   return {createLinearGradient(){return {addColorStop(){}}},
    fillRect(){},
    beginPath(){},rect(){},clip(){},save(){},restore(){},stroke(){},moveTo(){},lineTo(){},fillStyle:"",strokeStyle:"",lineWidth:0,lineCap:""};
  }};
  return canvas;
 }};
 game.state={ready:true,active:true,editing:true,style:{posts:true,tone:0,width:.3,rim:.3,gap:.01,thickness:.2,diameter:.3,spacing:5,color:1},textures:[{name:"Сосна",preset:true,photo:0,grain:1,knots:0,knotSize:1,noise:1,wave:1,sharp:1,scale:.1}]};
 resetPanel();
 openDeck();
 assert.ok(slots.Game(),"the panel stays up when the canvas has no createImageData or toDataURL");
 const pine=buttons(slots.Game()).find(b=>String(b.props.className||"").includes("pb-texturepic")&&b.props.title==="Сосна");
 assert.ok(pine,"the generator card still draws without createImageData");
 const pinePic=(pine.children||[]).flatMap(c=>c?.tag==="img"?[c]:c?.children||[]).find(c=>c?.tag==="img");
 assert.ok(String(pinePic?.props?.src||"").startsWith("data:image/png;base64,"),"the wood map becomes a PNG when the canvas cannot export one");
 const png=Buffer.from(String(pinePic.props.src).slice("data:image/png;base64,".length),"base64");
 assert.equal(png.subarray(0,8).toString("hex"),"89504e470d0a1a0a","the fallback wood map is a PNG");
 const idat=png.indexOf(Buffer.from("IDAT"));
 const idatLen=png.readUInt32BE(idat-4);
 const raw=inflateSync(png.subarray(idat+4,idat+4+idatLen));
 assert.equal(raw.length,(160*4+1)*160,"the fallback wood map keeps every pixel row");
 delete globalThis.document;
}
console.log("PASS wood map draws without createImageData");

{
 globalThis.document={createElement(){
  const canvas={width:0,height:0,getContext(){
   return {createLinearGradient(){return {addColorStop(){}}},
    fillRect(){},
    beginPath(){},rect(){},clip(){},save(){},restore(){},stroke(){},moveTo(){},lineTo(){},fillStyle:"",strokeStyle:"",lineWidth:0,lineCap:""};
  }};
  return canvas;
 }};
 game.state={ready:true,active:true,editing:true,style:{rail:true,railFence:"custom",railParts:true,railBaluster:true,railHeight:1.05,railStep:.25,railPostStep:2.2}};
 resetPanel();
 const preview=JSON.stringify(slots.Game());
 assert.ok(preview.includes("pb-railmap"),"custom rails still draw the side preview without canvas export");
 const railPic=(()=>{const walk=n=>!n?null:String(n.props?.className||"").includes("pb-railmap")?n:(n.children||[]).map(walk).find(Boolean);return walk(slots.Game());})();
 const railImg=(railPic?.children||[]).find(c=>c?.tag==="img");
 assert.ok(String(railImg?.props?.src||"").startsWith("data:image/png;base64,"),"the rail preview becomes a PNG when the canvas cannot export one");
 const png=Buffer.from(String(railImg.props.src).slice("data:image/png;base64,".length),"base64");
 assert.equal(png.subarray(0,8).toString("hex"),"89504e470d0a1a0a","the fallback rail preview is a PNG");
 const idat=png.indexOf(Buffer.from("IDAT"));
 const idatLen=png.readUInt32BE(idat-4);
 const raw=inflateSync(png.subarray(idat+4,idat+4+idatLen));
 assert.equal(raw.length,(240*4+1)*150,"the fallback rail preview keeps every pixel row");
 delete globalThis.document;
}
console.log("PASS rail preview draws without createImageData");

// New canvases and new elements on them.
import {glowOf} from "./glow.js";
import {newLogoLook} from "./state.js";
export const uid=()=>Math.random().toString(36).slice(2,9);
export const text=(value,y,size,weight)=>({id:uid(),kind:"text",text:value,x:56,y,w:1600,h:size+16,size,font:"Segoe UI",weight,color:weight>700?"#ffffff":"#d5ecf7"});
// Title and the line under it, one layer. Gap 8 matches the old pair of two texts.
export const pair=(title,line,y)=>({id:uid(),kind:"pair",text:title,line,x:56,y,w:1600,h:52+4+8+24+4+12,size:52,lineSize:24,gap:8,font:"Segoe UI",weight:800,lineWeight:600,color:"#ffffff",lineColor:"#d5ecf7"});
export const picture=(src,x,y,w,h)=>({id:uid(),kind:"image",src,x,y,w,h,radius:22,stroke:7,strokeColor:"#bad6e8",strokeAlpha:0.08,shareStroke:true,alpha:1});
export const rect=()=>({id:uid(),kind:"rect",x:750,y:420,w:420,h:240,radius:16,stroke:4,strokeColor:"#4cc3f0",strokeAlpha:1,color:"#4cc3f0",alpha:0.35,shareStroke:true});
// Light alone: a rectangle without a fill and an edge.
export const light=()=>({...rect(),x:660,y:240,w:600,h:600,radius:0,stroke:0,alpha:0,shareStroke:false,light:true,glow:glowOf({x:50,y:50,size:50,round:false})});
export const dots=()=>({id:uid(),kind:"dots",x:660,y:340,w:606,h:390,size:6,gap:18,color:"#ffffff",alpha:0.35});
export const logo=()=>({id:uid(),kind:"logo",x:660,y:240,w:600,h:600,radius:22,stroke:0,strokeColor:"#bad6e8",strokeAlpha:1,shareStroke:false,alpha:1,plate:true,logo:newLogoLook()});
export const blank=name=>({id:uid(),name,publish:true,background:"#0b1824",items:[text("New card",36,52,800),text("Short line under the title.",100,24,600)]});
export function starter(){
  const card=(name,title,line,pics)=>({id:uid(),name,publish:true,background:"#0b1824",items:[text(title,36,52,800),text(line,100,24,600),...pics]});
  return [
    card("presets","Presets, wood and texture","Pick a look, then set the grain, knots and color of the boards.",[picture("/docs/store/originals/01-presets.jpg",60,192,1800,844)]),
    card("loungers","A pier for people","Sun loungers, parasols, benches and a working park.",[picture("/docs/store/originals/02-loungers.jpg",208,167,1504,894)]),
    card("stairs","Move the stairs along the edge","Shift places the steps where they fit. Each entrance keeps its own width.",[picture("/docs/store/originals/03-stairs.png",530,168,860,892)]),
    {...card("marina","Fill your marina","Choose the boats, how they moor, and which berths stay free.",[
      picture("/docs/store/originals/05-marina.jpg",28,160,1160,542),
      picture("/docs/store/originals/06-marina-berths.jpg",28,714,1160,348),
      picture("/docs/store/originals/04-marina-cards.png",1216,160,676,543)
    ]),publish:false}
  ];
}

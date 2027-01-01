import {spoken,h} from "./words.mjs";
// The arrangement from above on a piece of deck: like Lounge.cs, with four rows at most and in a scale that lets them fit.
const loungeRoom=[332,128],loungeRowsShown=4;
let loungeDrawn={key:"",view:null};
export function loungeMap(s,walkway){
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

import {writeFileSync} from "node:fs";
import {dirname,join} from "node:path";
import {fileURLToPath} from "node:url";
const root=join(dirname(fileURLToPath(import.meta.url)),"..");
const colors=["e3be8a","ab7749","865332","593728","9d9485","485055","c56a3c","f0e0c4"];
let seed=412;
const random=()=>((seed=(seed*1664525+1013904223)>>>0)/4294967296);
colors.forEach((c,i)=>{
 let svg='<svg xmlns="http://www.w3.org/2000/svg" width="240" height="160" viewBox="0 0 240 160"><rect width="240" height="160" fill="#211c19"/>';
 const rgb=c.match(/../g).map(x=>parseInt(x,16));
 function tint(f){return "#"+rgb.map(v=>Math.min(255,Math.round(v*f)).toString(16).padStart(2,"0")).join("")}
 for(let j=0;j<5;j++){
  const y=j*32,base=.89+.19*random(),k=25+185*random(),knot=random()<.48;
  svg+='<rect y="'+y+'" width="240" height="30.7" fill="'+tint(base)+'"/>';
  for(let l=0;l<19;l++){
   let a=y+1.5+l*1.52,dy=(random()-.5)*5;
   let path="M-1 "+a.toFixed(2);
   for(let x=0;x<=250;x+=5){
    const shift=knot?(l<10?-1:1)*Math.exp(-Math.pow((x-k)/20,2))*Math.exp(-Math.abs(l-9.5)/4)*5:0;
    path+=" L"+x+" "+(a+Math.sin(x/38+j)*dy*.37+shift+random()*.45).toFixed(2);
   }
   svg+='<path d="'+path+'" stroke="'+tint(base*(.8+random()*.38))+'" fill="none" stroke-width="'+(.4+random()).toFixed(2)+'"/>';
  }
  if(knot)for(let n=3;n>=1;n--)svg+='<ellipse cx="'+k.toFixed(2)+'" cy="'+(y+16)+'" rx="'+n*4+'" ry="'+n*1.35+'" fill="'+tint(base*(n===1?.61:n===2?1.1:.84))+'"/>';
  svg+='<path stroke="'+tint(1.19)+'" d="M0 '+(y+.5)+'h240"/>';
 }
 writeFileSync(join(root,"images/pierbuilder/sample"+i+".svg"),svg+'</svg>');
});

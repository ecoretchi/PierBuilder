const knotSize=[.55,.75,1,1.35,1.75,2.2];
const hash=(x,y)=>{
 let n=(Math.imul(x,374761393)+Math.imul(y,668265263))|0;
 n=Math.imul(n^(n>>13),1274126177);
 return ((n^(n>>16))&0x7fffffff)/2147483647;
};
const wrap=d=>{
 if(d>.5)d-=1;
 if(d<-.5)d+=1;
 return d;
};
const edge=d=>{
 const t=Math.min(1,Math.abs(d)*2);
 const w=1-t;
 return w*w;
};
export const knotCenter=index=>[hash(index,3),hash(index,9)];
export const warpKnotGrain=(u,v,knots,size)=>{
 knots=Math.max(0,Math.min(5,knots|0));
 size=Math.max(1,Math.min(6,size||3));
 const radius=knotSize[size-1]/4.6*1.7;
 const sx=Math.sqrt(2.2),sy=Math.sqrt(7);
 let dv=0;
 for(let i=0;i<knots;i++){
  const [cx,cy]=knotCenter(i);
  const dx=wrap(u-cx),dy=wrap(v-cy);
  const x=dx*sx,y=dy*sy;
  const d2=x*x+y*y,r2=radius*radius;
  const fade=Math.exp(-d2/(r2*12))*edge(dx)*edge(dy);
  const block=Math.min(r2/Math.max(d2,1e-8),1);
  const bent=y*(1-block*fade);
  dv+=(bent-y)/sy;
 }
 return [u,v+dv];
};
export default function register(){}

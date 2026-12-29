const knotSize=[.55,.75,1,1.35,1.75,2.2];
const hash=(x,y)=>{
 let n=(Math.imul(x,374761393)+Math.imul(y,668265263))|0;
 n=Math.imul(n^(n>>13),1274126177);
 return ((n^(n>>16))&0x7fffffff)/2147483647;
};
const edge=d=>{
 const t=Math.min(1,Math.abs(d)*2);
 const w=1-t;
 return w*w;
};
export const knotCenter=index=>[hash(index,3),hash(index,9)];
// The map on the pier is so many tiles long, as in src/WoodMap.cs. The panel shows the first of them.
export const mapTiles=8;
const mod=(i,n)=>((i%n)+n)%n;
// Knots of the tiles beside the point, as offsets from it.
const knotsNear=(u,v,knots)=>{
 const out=[],tile=Math.floor(v);
 for(let b=tile-1;b<=tile+1;b++)for(let i=0;i<knots;i++){
  const own=mod(b,mapTiles),[cx,cy]=knotCenter(i+7*own);
  const du=u-cx,dv=v-own-cy;
  out.push([du-Math.round(du),dv-mapTiles*Math.round(dv/mapTiles)]);
 }
 return out;
};
export const woodKnot=(u,v,knots,size)=>{
 let best=0;
 const fall=4.6/knotSize[Math.max(1,Math.min(6,size||3))-1];
 for(const [dx,dy] of knotsNear(u,v,knots))best=Math.max(best,1-Math.sqrt(dx*dx*2.2+dy*dy*7)*fall);
 return best*best;
};
// Smooth noise with a whole number of cells on the map.
export const woodNoise=(u,v,perU,perV,salt=0)=>{
 const across=Math.max(1,Math.round(perU)),down=Math.max(1,Math.round(perV*mapTiles));
 const x=u*across,y=v*down/mapTiles;
 let x0=Math.floor(x),y0=Math.floor(y),tx=x-x0,ty=y-y0;
 tx=tx*tx*(3-2*tx);ty=ty*ty*(3-2*ty);
 const x1=mod(x0+1,across)+salt,y1=mod(y0+1,down);x0=mod(x0,across)+salt;y0=mod(y0,down);
 const a=hash(x0,y0),b=hash(x1,y0),c=hash(x0,y1),d=hash(x1,y1),top=a+(b-a)*tx;
 return top+(c+(d-c)*tx-top)*ty;
};
export const warpKnotGrain=(u,v,knots,size)=>{
 knots=Math.max(0,Math.min(5,knots|0));
 size=Math.max(1,Math.min(6,size||3));
 const radius=knotSize[size-1]/4.6*1.7;
 const sx=Math.sqrt(2.2),sy=Math.sqrt(7);
 let dv=0;
 for(const [dx,dy] of knotsNear(u,v,knots)){
  if(Math.abs(dy)>=.5)continue;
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

// A soft spot of light. One look for the canvas on screen, the exported file and the logo. No DOM here.
// color, power: how much of the colour is mixed in. size: how far it reaches. x, y: the centre. All but the colour are percents.
// soft: 100 fades from the very centre, less leaves an even middle. round: a circle by the longer side, otherwise it fits the box.
export const glowOf=more=>({on:true,color:"#00edbc",power:100,size:32,x:100,y:100,soft:100,round:true,...more});
const within=(value,low,high,other)=>Number.isFinite(value)?Math.max(low,Math.min(high,value)):other;
// The centre may be outside the frame, the light still reaches in.
const far=[-1000,1000];
// Whatever a file says, the result can be drawn.
export function fitGlow(raw,base=glowOf()){
  const glow={...base,...raw};
  return {on:!!glow.on,color:/^#[0-9a-f]{6}$/i.test(glow.color)?glow.color.toLowerCase():base.color,
    power:within(glow.power,0,100,base.power),size:within(glow.size,5,150,base.size),
    x:within(glow.x,...far,base.x),y:within(glow.y,...far,base.y),
    soft:within(glow.soft,1,100,base.soft),round:!!glow.round};
}
const STEPS=20;
// From the centre outwards: where, from 0 to 1, and how much colour.
export function glowStops(glow){
  const core=1-glow.soft/100,stops=core>0?[{at:0,alpha:glow.power/100}]:[];
  for(let i=0;i<=STEPS;i++){
    const t=i/STEPS;
    stops.push({at:core+(1-core)*t,alpha:(1-t)**2*(1+0.6*t)*glow.power/100});
  }
  return stops;
}
export function glowBox(glow,w,h){
  const side=Math.max(w,h),size=glow.size/100;
  return {x:w*glow.x/100,y:h*glow.y/100,rx:(glow.round?side:w)*size,ry:(glow.round?side:h)*size};
}
const channels=color=>[1,3,5].map(i=>parseInt(color.slice(i,i+2),16)).join(",");
const short=value=>Number(value.toFixed(4));
export function glowCss(glow,w,h){
  const box=glowBox(glow,w,h),color=channels(glow.color);
  return `radial-gradient(${short(box.rx)}px ${short(box.ry)}px at ${short(box.x)}px ${short(box.y)}px,${glowStops(glow).map(stop=>`rgba(${color},${short(stop.alpha)}) ${short(stop.at*100)}%`).join(",")})`;
}
// The clip of the element is set by the caller.
export function paintGlow(ctx,glow,x,y,w,h){
  const box=glowBox(glow,w,h),color=channels(glow.color);
  const light=ctx.createRadialGradient(0,0,0,0,0,1);
  for(const stop of glowStops(glow))light.addColorStop(stop.at,`rgba(${color},${short(stop.alpha)})`);
  ctx.save();
  ctx.translate(x+box.x,y+box.y);
  ctx.scale(box.rx,box.ry);
  ctx.fillStyle=light;
  ctx.fillRect(-1,-1,2,2);
  ctx.restore();
}
export const glowSvg=(glow,id)=>`<radialGradient id="${id}" cx="${glow.x}%" cy="${glow.y}%" r="${glow.size}%">
${glowStops(glow).map(stop=>`    <stop offset="${short(stop.at*100)}%" stop-color="${glow.color}" stop-opacity="${short(stop.alpha)}"/>`).join("\n")}
  </radialGradient>`;

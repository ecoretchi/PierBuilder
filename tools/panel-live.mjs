const listeners=new Set();
const state={
  ready:true,active:true,editing:true,editNodes:false,drawing:false,count:8,area:463.3,height:4,
  grid:true,lengthStep:1,pathMode:false,pathWidth:2.4,liftCm:0,liftStep:50,
  status:"Контур закреплён. Можно менять параметры пирса",
  attraction:1,leisure:1,wellbeing:1,coverage:250,capacity:100,
  attractionMin:1,attractionMax:10,leisureMin:1,leisureMax:30,wellbeingMin:1,wellbeingMax:10,coverageMin:250,coverageMax:2000,capacityMin:100,capacityMax:1000,
  attractionSuggested:4,leisureSuggested:8,wellbeingSuggested:4,coverageSuggested:800,capacitySuggested:300,
  contours:[{name:"1",on:false},{name:"2",on:true}],
  styles:[
    {name:"Ясень / Дуб",color:4,color2:1,twoBoards:true},
    {name:"123",color:1,color2:1,twoBoards:false},
    {name:"Причал",color:2,color2:6,twoBoards:true},
    {name:"Новый стиль",color:3,color2:3,twoBoards:false},
    {name:"Новый стиль 2",color:5,color2:0,twoBoards:true},
    {name:"Новый стиль 3",color:7,color2:7,twoBoards:false},
    {name:"Новый стиль 4",color:0,color2:4,twoBoards:true},
    {name:"Новый стиль 5",color:6,color2:1,color3:2,twoBoards:true,threeBoards:true}
  ],
  style:{
    posts:true,braces:true,tone:-30,shade:100,shade2:100,shade3:100,width:.85,rim:.8,gap:.04,thickness:.18,diameter:.34,spacing:5,
    color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,variation:true,randomShades:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,rail:true,railFence:"FenceCityParkHigh01",
    railHeight:1.05,railStep:2.2,openEntry:true,entryWidth:4,seating:1,randomSeats:true,seatSpacing:5,
    skipChance:25,park:false,walkWidth:5,tileSize:50,braceHeight:2.4,attraction:1,leisure:0,wellbeing:0,coverage:0,capacity:0,
    textureSlot:2,postTextureTurn:false,postTextureGrain:4,postTextureKnots:5,postTextureNoise:3,postTextureWave:3,postTextureSharp:3,postTexturePhoto:0,postTextureScale:1,postTextureSlot:0
  },
  textures:[{name:"Мелкое",preset:true,photo:1,grain:4,knots:5,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:2,grain:4,knots:5,noise:3,wave:3,sharp:3,scale:1},{name:"Сосна",preset:true,photo:0,grain:4,knots:5,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:0,grain:3,knots:4,noise:4,wave:3,sharp:4,scale:1},{name:"Кедр",preset:true,photo:0,grain:2,knots:2,noise:2,wave:4,sharp:3,scale:1},{name:"Тик",preset:true,photo:0,grain:3,knots:1,noise:5,wave:2,sharp:5,scale:1},{name:"Ясень",preset:true,photo:0,grain:1,knots:0,noise:2,wave:5,sharp:4,scale:1}],
  textureEdit:-1
};
const rawCreate=React.createElement;
React.createElement=(tag,props,...children)=>{
  if(props&&typeof props.src==="string"&&props.src.startsWith("coui://ui-mods/"))
    props={...props,src:"/"+props.src.slice("coui://ui-mods/".length)};
  return rawCreate(tag,props,...children);
};
window["cs2/api"]={
  bindValue:()=>1,
  useValue:()=>JSON.stringify(state),
  trigger:(group,key,command)=>{
    if(key!=="action"||command==="over"||command==="out")return;
    const parts=String(command).split(":");
    const style=state.style;
    const num=Number(parts[1]);
    if(parts[0]==="color"&&Number.isFinite(num)){style.color=num;if(!style.twoBoards){style.color2=num;style.color3=num;}}
    else if(parts[0]==="color2"&&Number.isFinite(num)){style.color2=num;style.twoBoards=true;}
    else if(parts[0]==="color3"&&Number.isFinite(num)){style.color3=num;style.twoBoards=true;style.threeBoards=true;}
    else if(parts[0]==="wood"&&Number.isFinite(num)){style.color=num;style.color2=num;style.color3=num;style.twoBoards=false;style.threeBoards=false;state.readyWood=num;}
    else if(parts[0]==="railType"&&parts[1]){style.rail=true;style.railFence=parts[1];}
    else if(parts[0]==="railColor"&&Number.isFinite(num)){if(num<0)style.railColorSet=false;else{style.railColor=num;style.railColorSet=true;}}
    else if(parts[0]==="removeContour"){state.confirming=true;state.confirmReset=false;state.deleteContour=num+1;}
    else if(command==="remove"){state.confirming=true;state.confirmReset=false;state.deleteContour=0;}
    else if(command==="reset"){state.confirming=true;state.confirmReset=true;state.deleteContour=0;}
    else if(command==="cancelRemove"){state.confirming=false;state.confirmReset=false;state.deleteContour=0;}
    else if(command==="confirm"&&state.confirmReset){
      const keep={park:style.park,walkWidth:style.walkWidth,tileSize:style.tileSize};
      Object.assign(style,{posts:true,braces:true,tone:-30,shade:100,shade2:100,shade3:100,width:.85,rim:.8,gap:.04,thickness:.18,diameter:.34,spacing:5,color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,variation:true,randomShades:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,rail:true,railFence:"FenceCityParkHigh01",railHeight:1.05,railStep:2.2,openEntry:true,entryWidth:4,seating:1,randomSeats:true,seatSpacing:5,skipChance:25,braceHeight:2.4,attraction:1,leisure:0,wellbeing:0,coverage:0,capacity:0},keep);
      state.confirming=false;state.confirmReset=false;
    }
    else if(command==="confirm"&&state.deleteContour){
      state.contours.splice(state.deleteContour-1,1);
      if(state.contours.length&&!state.contours.some(c=>c.on))state.contours[0].on=true;
      state.confirming=false;state.deleteContour=0;
    }
    else if(parts[0]==="contour"&&Number.isFinite(num))state.contours=state.contours.map((item,i)=>({...item,on:i===num}));
    else if(command==="addBoard"){if(!style.twoBoards){style.twoBoards=true;style.color2=style.color;style.color3=style.color;}else if(!style.threeBoards){style.threeBoards=true;style.color3=style.color2;}}
    else if(command==="dropBoard"){if(style.threeBoards){style.threeBoards=false;style.color3=style.color2;}else if(style.twoBoards){style.twoBoards=false;style.color2=style.color;style.color3=style.color;}}
    else if(command==="twoBoards"){style.twoBoards=!style.twoBoards;if(!style.twoBoards){style.threeBoards=false;style.color2=style.color;style.color3=style.color;}}
    else if(command==="variation")style.variation=!style.variation;
    else if(command==="randomShades")style.randomShades=!style.randomShades;
    else if(command==="boardTurn")style.boardTurn=!style.boardTurn;
    else if(command==="textureTurn")style.textureTurn=!style.textureTurn;
    else if(command==="postTextureTurn")style.postTextureTurn=!style.postTextureTurn;
    else if(command==="closeTexture"){state.textureEdit=-1;state.textureSide=null;}
    else if(parts[0]==="pickTexture"&&parts.length>2){
      const posts=parts[1]==="post", slot=Number(parts[2]), card=state.textures[slot];
      if(card){
        const prefix=posts?"postT":"t";
        if(posts){style.postTextureSlot=slot;style.postTexturePhoto=card.photo;style.postTextureGrain=card.grain;style.postTextureKnots=card.knots;style.postTextureNoise=card.noise;style.postTextureWave=card.wave;style.postTextureSharp=card.sharp;style.postTextureScale=card.scale;}
        else {style.textureSlot=slot;style.texturePhoto=card.photo;style.textureGrain=card.grain;style.textureKnots=card.knots;style.textureNoise=card.noise;style.textureWave=card.wave;style.textureSharp=card.sharp;style.textureScale=card.scale;}
      }
    }
    else if(parts[0]==="editTexture"&&parts.length>2){
      const posts=parts[1]==="post", slot=Number(parts[2]);
      if(slot>=7){state.textureEdit=slot-7;state.textureSide="deck";style.textureSlot=slot;}
    }
    else if(parts[0]==="addTexture"){
      const posts=parts[1]==="post";
      const card={name:"Текстура "+(state.textures.length-6),preset:false,photo:0,grain:style.textureGrain,knots:style.textureKnots,noise:style.textureNoise,wave:style.textureWave,sharp:style.textureSharp,scale:style.textureScale};
      state.textures.push(card);
      const slot=state.textures.length-1;
      state.textureEdit=slot-7;state.textureSide="deck";
      style.textureSlot=slot;
    }
    else if(parts[0]==="dropTexture"){
      const posts=parts[1]==="post", slot=posts?style.postTextureSlot:style.textureSlot;
      if(slot>=7){
        state.textures.splice(slot,1);
        if(style.textureSlot===slot)style.textureSlot=0;else if(style.textureSlot>slot)style.textureSlot--;
        if(style.postTextureSlot===slot)style.postTextureSlot=0;else if(style.postTextureSlot>slot)style.postTextureSlot--;
        state.textureEdit=-1;
      }
    }
    else if(command==="rail")style.rail=!style.rail;
    else if(command==="posts")style.posts=!style.posts;
    else if(command==="braces")style.braces=!style.braces;
    else if(command==="randomSeats")style.randomSeats=!style.randomSeats;
    else if(command==="park")style.park=!style.park;
    else if(command==="path")state.pathMode=!state.pathMode;
    else if(command==="nodes")state.editNodes=!state.editNodes;
    else if(command==="grid")state.grid=!state.grid;
    else if(parts[0]==="lengthStep"&&Number.isFinite(num)){state.lengthStep=Math.max(1,Math.min(6,Math.round(num)));state.grid=true;}
    else if(parts[0]==="textureGrain"&&Number.isFinite(num)&&state.textureEdit>=0){const card=state.textures[7+state.textureEdit];card.grain=Math.max(1,Math.min(4,Math.round(num)));if(style.textureSlot===7+state.textureEdit)style.textureGrain=card.grain;}
    else if(parts[0]==="textureKnots"&&Number.isFinite(num)&&state.textureEdit>=0){const card=state.textures[7+state.textureEdit];card.knots=Math.max(0,Math.min(5,Math.round(num)));}
    else if(parts[0]==="textureScale"&&Number.isFinite(num)&&state.textureEdit>=0){const steps=[.1,.2,.25,.5,.75,1];const card=state.textures[7+state.textureEdit];card.scale=steps.reduce((best,step)=>Math.abs(step-num)<Math.abs(best-num)?step:best,1);}
    else if(parts[0]==="textureNoise"&&Number.isFinite(num)&&state.textureEdit>=0){const card=state.textures[7+state.textureEdit];card.noise=Math.max(1,Math.min(6,Math.round(num)));}
    else if(parts[0]==="textureWave"&&Number.isFinite(num)&&state.textureEdit>=0){const card=state.textures[7+state.textureEdit];card.wave=Math.max(1,Math.min(6,Math.round(num)));}
    else if(parts[0]==="textureSharp"&&Number.isFinite(num)&&state.textureEdit>=0){const card=state.textures[7+state.textureEdit];card.sharp=Math.max(1,Math.min(6,Math.round(num)));}
    else if(parts[0]==="tileSize"&&Number.isFinite(num)){const steps=[10,16,26,42,50,68,100];style.tileSize=steps.reduce((best,step)=>Math.abs(step-num)<Math.abs(best-num)?step:best,steps[0]);}
    else if(command==="liftStep"){const steps=[5,10,25,50,100,200];state.liftStep=steps[(steps.indexOf(state.liftStep)+1)%steps.length];}
    else if(parts.length>1&&Number.isFinite(num)&&parts[0] in style){style[parts[0]]=num;if(parts[0] in state)state[parts[0]]=num;}
    else if(parts[0]==="seating"&&Number.isFinite(num))style.seating^=num;
    for(const listener of listeners)listener();
  }
};
window["cs2/ui"]={FloatingButton:"button"};
const mod=await import("/UI/PierBuilder.mjs?v=texlib");
const slots={};
mod.default({append:(name,component)=>{slots[name]=component;}});
const root=ReactDOM.createRoot(document.getElementById("root"));
function draw(){
  root.render(React.createElement(slots.Game));
}
listeners.add(draw);
draw();

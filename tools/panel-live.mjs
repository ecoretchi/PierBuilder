const listeners=new Set();
const state={
  pontoons:true,pierFurniture:true,
  ready:true,active:true,editing:true,editNodes:false,drawing:false,placing:false,count:8,area:463.3,height:4,piles:18,benches:4,seats:6,
  grid:true,lengthStep:1,pathMode:false,walkway:true,turnBoards:true,pathWidth:2.4,walkWidth:5,lineWidth:3,liftCm:0,liftStep:50,
  status:"",
  // An example of a park bill, seen once "Парк" is on. The settings do not change it.
  price:20970,due:5920,deckCost:17632,railCost:3098,furnitureCost:240,upkeep:3700,
  attraction:1,leisure:1,wellbeing:1,coverage:250,capacity:100,
  attractionMin:1,attractionMax:10,leisureMin:1,leisureMax:30,wellbeingMin:1,wellbeingMax:10,coverageMin:250,coverageMax:2000,capacityMin:100,capacityMax:1000,
  attractionSuggested:4,leisureSuggested:8,wellbeingSuggested:4,coverageSuggested:800,capacitySuggested:300,
  contours:[{name:"1",kind:"piles",on:false},{name:"2",kind:"pontoon",on:true}],
  doors:[{kind:"stairs",movable:true,shifted:true,shift:40,railable:true,railed:true,note:null,rise:1.2,length:2.5,width:4,way:0,on:false},{kind:"ramp",railable:true,railed:false,note:null,rise:2.4,length:2.5,angle:11,width:3,way:2,on:true},{kind:"ladder",note:"Жители по ней не ходят",rise:1.9,length:2.5,width:4,way:0,on:false},{kind:"none",note:"Под выходом вода",rise:0,length:2.5,width:4,way:0,on:false}],
  styles:[
    {name:"Ясень / Дуб",color:4,color2:1,twoBoards:true},
    {name:"123",color:1,color2:1,twoBoards:false},
    {name:"Причал",color:2,color2:6,twoBoards:true},
    {name:"Пресет 1",color:3,color2:3,twoBoards:false,style:{seating:1,rail:true}},
    {name:"Пресет 2",color:5,color2:0,twoBoards:true,style:{loungers:1}},
    {name:"Пресет 3",color:7,color2:7,twoBoards:false,style:{rail:true}},
    {name:"Пресет 4",color:0,color2:4,twoBoards:true},
    {name:"Пресет 5",color:6,color2:1,color3:2,twoBoards:true,threeBoards:true}
  ],
  style:{
    overWater:.35,moorPosts:true,guidePiles:true,pileHeight:2,moorColor:-1,pileColor:-1,gangColor:-1,moorStep:5,moorHeight:.6,loungers:1,loungerLayout:0,loungerStep:2.5,loungerRows:3,loungerTurn:0,loungerNoise:0,loungerShift:0,loungerGap:0,loungerEdge:false,parasols:true,parasolKinds:1,posts:true,braces:true,tone:-30,shade:100,shade2:100,shade3:100,width:.85,rim:.8,gap:.04,thickness:.18,diameter:.34,spacing:5,
    color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,variation:true,randomShades:false,boardLength:4,boardEnds:.005,boardShortFrom:.05,boardShortTo:.2,boardChance:30,boardMix:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureKnotSize:3,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,textureColor:true,rail:true,railCross:false,railParts:true,railBar:true,railBaluster:false,railV:false,railFence:"custom",
    railHeight:1.05,railMid:.504,railStep:2,railPostStep:2.2,openEntry:true,entryWidth:4,climb:0,seating:1,randomSeats:true,seatSpacing:5,
    skipChance:25,park:false,walkWidth:5,tileSize:50,braceHeight:2.4,attraction:1,leisure:0,wellbeing:0,coverage:0,capacity:0,
    textureSlot:4,postTextureTurn:false,postTextureGrain:4,postTextureKnots:5,postTextureKnotSize:3,postTextureNoise:3,postTextureWave:3,postTextureSharp:3,postTexturePhoto:0,postTextureScale:1,postTextureSlot:0,postTextureColor:true
  },
  textures:[{name:"Мелкое",preset:true,photo:1,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:2,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Причал 1",preset:true,photo:3,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Причал 2",preset:true,photo:4,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Сосна",preset:true,photo:0,grain:4,knots:5,knotSize:3,noise:3,wave:3,sharp:3,scale:1},{name:"Дуб",preset:true,photo:0,grain:3,knots:4,knotSize:3,noise:4,wave:3,sharp:4,scale:1},{name:"Кедр",preset:true,photo:0,grain:2,knots:2,knotSize:3,noise:2,wave:4,sharp:3,scale:1},{name:"Тик",preset:true,photo:0,grain:3,knots:1,knotSize:3,noise:5,wave:2,sharp:3,scale:1},{name:"Ясень",preset:true,photo:0,grain:1,knots:0,knotSize:3,noise:2,wave:5,sharp:4,scale:1}],
  textureEdit:-1,namingKind:"",namingIndex:-1,styleSlot:-1,readyWood:1,
  woodNames:["Сосна","Дуб","Тик","Орех","Ясень","Графит","Кедр","Берёза"]
};
// ?card=pier and ?card=park show the card of a built pier instead of the editor.
const cardKind=new URLSearchParams(location.search).get("card");
if(cardKind){
  Object.assign(state,{selected:2,nameable:true,name:"",editing:false,status:"",area:2901,height:1.23,heightTop:2.38,piles:177,benches:10,seats:10,price:94180,upkeep:3450,attraction:3,leisure:7,wellbeing:10,coverage:2400,capacity:850,efficiency:100,maintenance:100,visitors:0,visitorPlaces:80,surface:"Проходы: 1 · Парк: 7 · Связи: 144",service:"",railTypes:[{id:"custom",label:"Кастомные перила"},{id:"FenceCityParkHigh01",label:"Парковая ограда"}]});
  Object.assign(state.style,{park:cardKind==="park",railFence:"custom",walking:true});
}
let nextTextureNumber=1;
const presetDefaults=state.textures.map(card=>({...card}));
const rawCreate=React.createElement;
React.createElement=(tag,props,...children)=>{
  if(props&&typeof props.src==="string"&&props.src.startsWith("coui://ui-mods/"))
    props={...props,src:"/"+props.src.slice("coui://ui-mods/".length)};
  return rawCreate(tag,props,...children);
};
// The settings change here, the counts come from the C# tests and stay as they are.
function marinaCommand(m,name,value){
  if(!m)return;
  const num=Number(value);
  if(name==="on")m.on=!m.on;
  else if(name==="side")m.side=value;
  else if(name==="lie")m.alongside=value==="along";
  else if(name==="random")m.random=!m.random;
  else if((name==="fill"||name==="interval")&&Number.isFinite(num))m[name]=num;
  else if(name==="type"){const boat=m.boats.find(item=>item.key===value);if(boat)boat.picked=!boat.picked;}
  else if(name==="size"){const all=m.boats.filter(item=>item.size===value),on=!all.some(item=>item.picked);for(const item of all)item.picked=on;}
  for(const size of m.sizes)size.picked=m.boats.filter(item=>item.size===size.id&&item.picked).length;
}
// The language of the panel: ?lang=en takes lang/en.json, as the game does. The choice stays in the address.
const tongue=new URLSearchParams(location.search).get("lang")||"ru";
const dictionary=tongue==="ru"?null:await fetch("/lang/"+tongue+".json",{cache:"no-store"}).then(answer=>answer.ok?answer.json():null).catch(()=>null);
const words=dictionary?JSON.stringify({words:dictionary}):"{}";
const tongues=document.getElementById("lang");
if(tongues){
  tongues.value=dictionary?tongue:"ru";
  tongues.onchange=()=>{const at=new URL(location.href);at.searchParams.set("lang",tongues.value);location.href=at.href;};
}
// For the pictures of the store editor: its page reads the whole state here and puts it back.
window.panelLive={show:state=>state,read:()=>structuredClone(state),write:next=>{
  for(const key of Object.keys(state))delete state[key];
  Object.assign(state,structuredClone(next));
  for(const listener of listeners)listener();
}};
window["cs2/api"]={
  bindValue:(group,name)=>name,
  useValue:name=>name==="words"?words:JSON.stringify(window.panelLive.show(state)),
  trigger:(group,key,command)=>{
    if(key!=="action"||command==="over"||command==="out")return;
    const parts=String(command).split(":");
    const style=state.style;
    const num=Number(parts[1]);
    if(parts[0]==="pierName")state.name=parts.slice(2).join(":");
    else if(parts[0]==="marina"){if(parts[1]==="@"+encodeURIComponent(state.marina?.selected))marinaCommand(state.marina,parts[2],parts.slice(3).join(":"));}
    else if(parts[0]==="color"&&Number.isFinite(num)){style.color=num;if(!style.twoBoards){style.color2=num;style.color3=num;}}
    else if(parts[0]==="color2"&&Number.isFinite(num)){style.color2=num;style.twoBoards=true;}
    else if(parts[0]==="color3"&&Number.isFinite(num)){style.color3=num;style.twoBoards=true;style.threeBoards=true;}
    else if(parts[0]==="wood"&&Number.isFinite(num)){style.color=num;style.color2=num;style.color3=num;style.twoBoards=false;style.threeBoards=false;state.readyWood=num;}
    else if(parts[0]==="railType"&&parts[1]){style.rail=true;style.railFence=parts[1];style.railParts=true;if(parts[1]==="customBaluster"){style.railFence="custom";style.railBar=false;style.railBaluster=true;style.railV=false;style.railCross=false;if(style.railStep<.20||style.railStep>.50)style.railStep=.25;if(!(style.railPostStep>=.8)||style.railPostStep>3)style.railPostStep=2.2;}else if(parts[1]==="customDiagonal"){style.railFence="custom";style.railBar=true;style.railBaluster=false;style.railV=!style.railCross;if(style.railStep<.8||style.railStep>3)style.railStep=2;}else if(parts[1]==="custom"){style.railBar=true;style.railBaluster=false;style.railV=false;style.railCross=false;if(style.railStep<.8||style.railStep>3)style.railStep=2;}else{style.railBar=false;style.railBaluster=false;style.railV=false;style.railCross=false;}}
    else if(parts[0]==="railBar"||parts[0]==="railBaluster"||parts[0]==="railV"||parts[0]==="railCross"){style.rail=true;style.railFence="custom";style.railParts=true;if(parts[0]==="railBar")style.railBar=!style.railBar;else if(parts[0]==="railV"){style.railV=!style.railV;style.railCross=false;}else if(parts[0]==="railCross"){style.railCross=!style.railCross;style.railV=false;}else if(!style.railBaluster){if(style.railStep>=.8)style.railPostStep=style.railStep;style.railStep=.25;style.railBaluster=true;}else{style.railBaluster=false;style.railStep=style.railPostStep>=.8?style.railPostStep:2;}}
    else if(parts[0]==="railColor"&&Number.isFinite(num)){if(num<0)style.railColorSet=false;else{style.railColor=num;style.railColorSet=true;}}
    else if(parts[0]==="removeContour"){state.confirming=true;state.confirmReset=false;state.deleteContour=num+1;}
    else if(command==="routes")state.routes=!state.routes;
    else if(command==="remove"){state.confirming=true;state.confirmReset=false;state.deleteContour=0;}
    else if(command==="reset"){state.confirming=true;state.confirmReset=true;state.deleteContour=0;}
    else if(command==="cancelRemove"){state.confirming=false;state.confirmReset=false;state.deleteContour=0;}
    else if(command==="confirm"&&state.confirmReset){
      const keep={park:style.park,walkWidth:style.walkWidth,tileSize:style.tileSize};
      Object.assign(style,{posts:true,braces:true,tone:-30,shade:100,shade2:100,shade3:100,width:.85,rim:.8,gap:.04,thickness:.18,diameter:.34,spacing:5,color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,variation:true,randomShades:false,boardLength:4,boardEnds:.005,boardShortFrom:.05,boardShortTo:.2,boardChance:30,boardMix:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureKnotSize:3,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,textureColor:true,postTextureColor:true,postTextureKnotSize:3,rail:true,railCross:false,railParts:true,railBar:false,railBaluster:false,railV:false,railFence:"FenceCityParkHigh01",railHeight:1.05,railMid:.504,railStep:2,railPostStep:2.2,openEntry:true,entryWidth:4,seating:1,randomSeats:true,seatSpacing:5,skipChance:25,braceHeight:2.4,attraction:1,leisure:0,wellbeing:0,coverage:0,capacity:0},keep);
      state.confirming=false;state.confirmReset=false;
    }
    else if(command==="confirm"&&state.deleteContour){
      state.contours.splice(state.deleteContour-1,1);
      if(state.contours.length&&!state.contours.some(c=>c.on))state.contours[0].on=true;
      state.confirming=false;state.deleteContour=0;
    }
    else if(parts[0]==="contour"&&Number.isFinite(num))state.adding=false,state.contours=state.contours.map((item,i)=>({...item,on:i===num}));
    else if(parts[0]==="door"){const alone=state.doors.filter(item=>item.on).length===1;if(state.doorsMany)state.doors[num].on=!state.doors[num].on;else state.doors=state.doors.map((item,i)=>({...item,on:i===num&&!(item.on&&alone)}));}
    else if(parts[0]==="doorsMany"){state.doorsMany=!state.doorsMany;if(!state.doorsMany){const first=state.doors.findIndex(item=>item.on);state.doors=state.doors.map((item,i)=>({...item,on:i===first}));}}
    else if(parts[0]==="removeDoor")state.doors.splice(num,1);
    else if(parts[0]==="doorWay")for(const door of state.doors.filter(item=>item.on)){door.way=Number(parts[2]);door.angle=door.angle||11;if(door.kind!=="none"){door.kind=door.way===3&&door.rise<=2.5?"ladder":door.way===2||(door.way!==1&&door.rise>1.8)?"ramp":"stairs";door.note=door.kind==="ladder"?"Жители по ней не ходят":null;}}
    else if(parts[0]==="doorLadder")for(const door of state.doors.filter(item=>item.on))door.length=Number(parts[2]);
    else if(parts[0]==="doorAngle")for(const door of state.doors.filter(item=>item.on))door.angle=Number(parts[2]);
    else if(parts[0]==="doorShift")for(const door of state.doors.filter(item=>item.on&&item.movable)){door.shifted=Number(parts[2])>=0;door.shift=Math.max(0,Number(parts[2]));}
    else if(parts[0]==="doorRail")for(const door of state.doors.filter(item=>item.on&&item.railable))door.railed=Number(parts[2])>0;
    else if(parts[0]==="doorWidth")for(const door of state.doors.filter(item=>item.on))door.width=Number(parts[2]);
    else if(parts[0]==="addDoor")state.placing=!state.placing;
    else if(parts[0]==="addContour"){const kind=parts[1]||"piles";if(!state.contours.length){state.addingKind=kind;}else state.adding=!(state.adding&&state.addingKind===kind);state.addingKind=kind;}
    else if(parts[0]==="parasols"){style.parasolKinds^=num;style.parasols=style.parasolKinds>0;}
    else if(command==="loungerReset")Object.assign(style,{loungerRows:1,loungerStep:2.5,loungerTurn:0,loungerNoise:0,loungerShift:0,loungerGap:0,loungerEdge:false});
    else if(parts[0]==="loungers"&&Number.isFinite(num))style.loungers^=num;
    else if(parts[0].startsWith("lounger")&&Number.isFinite(num)){style[parts[0]]=parts[0]==="loungerEdge"?num>0:parts[0]==="loungerGap"&&num<.125?0:num;}
    else if(command==="turnBoards")state.turnBoards=!state.turnBoards;
    else if(command==="guidePiles")style.guidePiles=!style.guidePiles;
    else if(command==="moorPosts")style.moorPosts=!style.moorPosts;
    else if((parts[0]==="moorStep"||parts[0]==="moorHeight"||parts[0]==="moorColor"||parts[0]==="pileColor"||parts[0]==="gangColor"||parts[0]==="pileHeight")&&Number.isFinite(num))style[parts[0]]=num;
    else if(parts[0]==="overWater"&&Number.isFinite(num))style.overWater=num;
    else if(command==="addBoard"){if(!style.twoBoards){style.twoBoards=true;style.color2=style.color;style.color3=style.color;}else if(!style.threeBoards){style.threeBoards=true;style.color3=style.color2;}}
    else if(command==="dropBoard"){if(style.threeBoards){style.threeBoards=false;style.color3=style.color2;}else if(style.twoBoards){style.twoBoards=false;style.color2=style.color;style.color3=style.color;}}
    else if(command==="twoBoards"){style.twoBoards=!style.twoBoards;if(!style.twoBoards){style.threeBoards=false;style.color2=style.color;style.color3=style.color;}}
    else if(command==="variation")style.variation=!style.variation;
    else if(command==="randomShades")style.randomShades=!style.randomShades;
    else if(command==="boardMix")style.boardMix=!style.boardMix;
    else if(command==="boardTurn")style.boardTurn=!style.boardTurn;
    else if(parts[0]==="boardShorts"){style.boardShortFrom=num;style.boardShortTo=Number(parts[2]);}
    else if(parts[0]==="boardLength")style.boardLength=num;
    else if(command==="textureTurn")style.textureTurn=!style.textureTurn;
    else if(command==="postTextureTurn")style.postTextureTurn=!style.postTextureTurn;
    else if(command==="closeTexture"){state.textureEdit=-1;state.textureSide=null;}
    else if(parts[0]==="pickTexture"&&parts.length>2){
      const posts=parts[1]==="post", slot=Number(parts[2]), card=state.textures[slot];
      if(card){
        if(!state.textureBack)state.textureBack=[];
        if(state.textureBack.at(-1)!==style.textureSlot)state.textureBack.push(style.textureSlot);
        const prefix=posts?"postT":"t";
        if(posts){style.postTextureSlot=slot;style.postTexturePhoto=card.photo;style.postTextureGrain=card.grain;style.postTextureKnots=card.knots;style.postTextureKnotSize=card.knotSize;style.postTextureNoise=card.noise;style.postTextureWave=card.wave;style.postTextureSharp=card.sharp;style.postTextureScale=card.scale;}
        else {style.textureSlot=slot;style.texturePhoto=card.photo;style.textureGrain=card.grain;style.textureKnots=card.knots;style.textureKnotSize=card.knotSize;style.textureNoise=card.noise;style.textureWave=card.wave;style.textureSharp=card.sharp;style.textureScale=card.scale;}
        state.textureEdit=card.photo===0?slot:-1;state.textureSide=posts?"post":"deck";
      }
    }
    else if(parts[0]==="resetTexture"&&parts.length>2){
      const posts=parts[1]==="post", slot=Number(parts[2]), base=presetDefaults[slot];
      if(slot>=2&&slot<9&&base&&base.photo===0){
        state.textures[slot]={...base};
        const current=posts?style.postTextureSlot:style.textureSlot;
        if(current===slot||state.textureEdit===slot){
          if(posts){style.postTextureSlot=slot;style.postTexturePhoto=0;style.postTextureGrain=base.grain;style.postTextureKnots=base.knots;style.postTextureKnotSize=base.knotSize;style.postTextureNoise=base.noise;style.postTextureWave=base.wave;style.postTextureSharp=base.sharp;style.postTextureScale=base.scale;}
          else {style.textureSlot=slot;style.texturePhoto=0;style.textureGrain=base.grain;style.textureKnots=base.knots;style.textureKnotSize=base.knotSize;style.textureNoise=base.noise;style.textureWave=base.wave;style.textureSharp=base.sharp;style.textureScale=base.scale;}
        }
      }
    }
    else if(parts[0]==="editTexture"&&parts.length>2){
      const posts=parts[1]==="post", slot=Number(parts[2]), card=state.textures[slot];
      if(slot>=2&&card&&card.photo===0){
        state.textureEdit=slot;state.textureSide=posts?"post":"deck";
        if(posts){style.postTextureSlot=slot;style.postTexturePhoto=card.photo;style.postTextureGrain=card.grain;style.postTextureKnots=card.knots;style.postTextureKnotSize=card.knotSize;style.postTextureNoise=card.noise;style.postTextureWave=card.wave;style.postTextureSharp=card.sharp;style.postTextureScale=card.scale;}
        else {style.textureSlot=slot;style.texturePhoto=card.photo;style.textureGrain=card.grain;style.textureKnots=card.knots;style.textureKnotSize=card.knotSize;style.textureNoise=card.noise;style.textureWave=card.wave;style.textureSharp=card.sharp;style.textureScale=card.scale;}
      }
    }
    else if(parts[0]==="renameTexture"){
      const card=state.textures[Number(parts[1])];
      if(card&&!card.preset)card.name=parts.slice(2).join(":");
    }
    else if(parts[0]==="addTexture"){
      const custom=state.textures.filter(card=>!card.preset);
      if(custom.length>=6)return;
      for(const card of custom){
        const match=/^Текстура (\d+)$/i.exec(card.name);
        if(match)nextTextureNumber=Math.max(nextTextureNumber,Number(match[1])+1);
      }
      const posts=parts[1]==="post";
      if(!state.textureBack)state.textureBack=[];
      if(state.textureBack.at(-1)!==style.textureSlot)state.textureBack.push(style.textureSlot);
      const card={name:"Текстура "+nextTextureNumber++,preset:false,photo:0,grain:posts?style.postTextureGrain:style.textureGrain,knots:posts?style.postTextureKnots:style.textureKnots,knotSize:posts?style.postTextureKnotSize:style.textureKnotSize,noise:posts?style.postTextureNoise:style.textureNoise,wave:posts?style.postTextureWave:style.textureWave,sharp:posts?style.postTextureSharp:style.textureSharp,scale:posts?style.postTextureScale:style.textureScale};
      state.textures.push(card);
      const slot=state.textures.length-1;
      state.textureEdit=slot;state.textureSide=posts?"post":"deck";
      if(posts){style.postTextureSlot=slot;style.postTexturePhoto=0;style.postTextureGrain=card.grain;style.postTextureKnots=card.knots;style.postTextureKnotSize=card.knotSize;style.postTextureNoise=card.noise;style.postTextureWave=card.wave;style.postTextureSharp=card.sharp;style.postTextureScale=card.scale;}
      else {style.textureSlot=slot;style.texturePhoto=0;style.textureGrain=card.grain;style.textureKnots=card.knots;style.textureKnotSize=card.knotSize;style.textureNoise=card.noise;style.textureWave=card.wave;style.textureSharp=card.sharp;style.textureScale=card.scale;}
    }
    else if(parts[0]==="dropTexture"){
      if(state.textures.length>7){
        const slot=parts.length>2?Number(parts[2]):state.textures.length-1;
        if(!Number.isInteger(slot)||slot<9||slot>=state.textures.length)return;
        state.textures.splice(slot,1);
        let next=Math.max(0,slot-1);
        if(!state.textureBack)state.textureBack=[];
        while(state.textureBack.length){
          let prev=state.textureBack.pop();
          if(prev===slot)continue;
          if(prev>slot)prev--;
          if(prev>=0){next=prev;break;}
        }
        if(style.textureSlot===slot)style.textureSlot=next;else if(style.textureSlot>slot)style.textureSlot--;
        if(style.postTextureSlot===slot)style.postTextureSlot=Math.max(0,slot-1);else if(style.postTextureSlot>slot)style.postTextureSlot--;
        state.textureEdit=-1;
      }
    }
    else if(command==="rail")style.rail=!style.rail;
    else if(command==="posts")style.posts=!style.posts;
    else if(command==="braces")style.braces=!style.braces;
    else if(command==="seatSwap")style.seatSwap=!style.seatSwap;
    else if(command==="randomSeats")style.randomSeats=!style.randomSeats;
    else if(command==="park")style.park=!style.park;
    else if(command==="path"){state.placing=false;state.pathMode=!state.pathMode;if(state.pathMode)state.drawing=true;}
    else if(command==="nodes"){state.placing=false;state.pathMode=false;state.editNodes=!state.editNodes;}
    else if(command==="entrance"){if(!state.placing)state.pathMode=false;state.placing=!state.placing;if(state.placing){state.drawing=false;state.editNodes=false;}}
    else if(parts[0]==="lineWidth"&&Number.isFinite(num))state.lineWidth=num;
    else if(parts[0]==="walkWidth"&&Number.isFinite(num))state.walkWidth=num;
    else if(parts[0]==="passageWidth"&&Number.isFinite(num))style.walkWidth=num;
    else if(parts[0]==="lineTick"){state.lineLost=state.lineWidth>0;if(state.lineLost){state.lineWas=state.lineWidth;state.lineWidth=0}else state.lineWidth=state.lineWas}
    else if(parts[0]==="pathWidth"&&Number.isFinite(num))state.pathWidth=Math.max(1,Math.min(14,num));
    else if(command==="grid")state.grid=!state.grid;
    else if(parts[0]==="lengthStep"&&Number.isFinite(num)){state.lengthStep=Math.max(1,Math.min(6,Math.round(num)));state.grid=true;}
    else if(parts[0]==="textureGrain"&&Number.isFinite(num)&&state.textureEdit>=2){const card=state.textures[state.textureEdit];card.grain=Math.max(1,Math.min(4,Math.round(num)));if(style.textureSlot===state.textureEdit)style.textureGrain=card.grain;if(style.postTextureSlot===state.textureEdit)style.postTextureGrain=card.grain;}
    else if(parts[0]==="textureKnots"&&Number.isFinite(num)&&state.textureEdit>=2){const card=state.textures[state.textureEdit];card.knots=Math.max(0,Math.min(5,Math.round(num)));if(style.textureSlot===state.textureEdit)style.textureKnots=card.knots;if(style.postTextureSlot===state.textureEdit)style.postTextureKnots=card.knots;}
    else if(parts[0]==="textureKnotSize"&&Number.isFinite(num)&&state.textureEdit>=2){const card=state.textures[state.textureEdit];card.knotSize=Math.max(1,Math.min(6,Math.round(num)));if(style.textureSlot===state.textureEdit)style.textureKnotSize=card.knotSize;if(style.postTextureSlot===state.textureEdit)style.postTextureKnotSize=card.knotSize;}
    else if(parts[0]==="textureScale"&&Number.isFinite(num)&&state.textureEdit>=2){const steps=[.1,.2,.25,.5,.75,1];const card=state.textures[state.textureEdit];card.scale=steps.reduce((best,step)=>Math.abs(step-num)<Math.abs(best-num)?step:best,1);if(style.textureSlot===state.textureEdit)style.textureScale=card.scale;if(style.postTextureSlot===state.textureEdit)style.postTextureScale=card.scale;}
    else if(parts[0]==="textureNoise"&&Number.isFinite(num)&&state.textureEdit>=2){const card=state.textures[state.textureEdit];card.noise=Math.max(1,Math.min(10,Math.round(num)));if(style.textureSlot===state.textureEdit)style.textureNoise=card.noise;if(style.postTextureSlot===state.textureEdit)style.postTextureNoise=card.noise;}
    else if(parts[0]==="textureWave"&&Number.isFinite(num)&&state.textureEdit>=2){const card=state.textures[state.textureEdit];card.wave=Math.max(1,Math.min(6,Math.round(num)));if(style.textureSlot===state.textureEdit)style.textureWave=card.wave;if(style.postTextureSlot===state.textureEdit)style.postTextureWave=card.wave;}
    else if(parts[0]==="textureSharp"&&Number.isFinite(num)&&state.textureEdit>=2){const card=state.textures[state.textureEdit];card.sharp=Math.max(1,Math.min(6,Math.round(num)));if(style.textureSlot===state.textureEdit)style.textureSharp=card.sharp;if(style.postTextureSlot===state.textureEdit)style.postTextureSharp=card.sharp;}
    else if(parts[0]==="level"&&Number.isFinite(num))style.level=Math.max(-5,Math.min(5,num));
    else if(parts[0]==="tileSize"&&Number.isFinite(num)){const steps=[0,1,2,4,5,10,15,20,25,50,100,125,150,175,200,250,300];style.tileSize=steps.reduce((best,step)=>Math.abs(step-num)<Math.abs(best-num)?step:best,steps[0]);}
    else if(command==="liftStep"){const steps=[5,10,25,50,100,200];state.liftStep=steps[(steps.indexOf(state.liftStep)+1)%steps.length];}
    else if(parts[0]==="railHeight"&&Number.isFinite(num)){
      const fit=()=>{
        style.railHeight=Math.max(.5,Math.min(1.6,style.railHeight||1.05));
        if(!(style.railMid>0))style.railMid=style.railHeight*.48;
        else{
          const shorter=style.railMid+.18,snapped=Math.round(shorter/.05)*.05;
          if(style.railMid<style.railHeight*.48-.001&&shorter<style.railHeight-.001&&snapped>=.5-.001&&Math.abs(shorter-snapped)<.002)style.railMid=style.railHeight*.48;
        }
        style.railMid=Math.max(.18,Math.min(style.railHeight-.18,style.railMid));
      };
      fit();
      const previous=style.railHeight,share=previous>0&&style.railMid>0?style.railMid/previous:.48;
      style.railHeight=Math.max(.5,Math.min(1.6,num));
      style.railMid=style.railHeight*share;
      fit();
    }
    else if(parts[0]==="railMid"&&Number.isFinite(num)){style.railMid=Math.max(.18,Math.min((style.railHeight||1.05)-.18,num));}
    else if(parts.length>1&&Number.isFinite(num)&&parts[0] in style){style[parts[0]]=num;if(parts[0] in state)state[parts[0]]=num;}
    else if(parts[0]==="seating"&&Number.isFinite(num))style.seating^=num;
    else if(parts[0]==="nameEdit"&&parts.length>2){state.namingKind=parts[1];state.namingIndex=Number(parts[2]);}
    else if(command==="nameCancel"){state.namingKind="";state.namingIndex=-1;}
    else if((parts[0]==="woodName"||parts[0]==="styleName")&&parts.length>2){
      const index=Number(parts[1]), next=parts.slice(2).join(":").trim();
      if(next&&parts[0]==="woodName"&&state.woodNames[index])state.woodNames[index]=next;
      if(next&&parts[0]==="styleName"&&state.styles[index])state.styles[index].name=next;
      state.namingKind="";state.namingIndex=-1;
    }
    for(const listener of listeners)listener();
  }
};
window["cs2/ui"]={FloatingButton:"button"};
const mod=await import("/UI/PierBuilder.mjs?v=card75");
const slots={};
mod.default({append:(name,component)=>{slots[name]=component;}});
const root=ReactDOM.createRoot(document.getElementById("root"));
function draw(){
  root.render(React.createElement(slots.Game));
}
listeners.add(draw);
const samples=await fetch("/Tests/marina-states.json").then(answer=>answer.ok?answer.json():{}).catch(()=>({}));
// The tests know three models. The panel is looked at with as many as an asset pack brings, each with a drawing of its own length.
const hull=(length,sail)=>{
  const w=Math.min(112,34+length*2.6),x=(120-w)/2,cabin=w*.34;
  return "data:image/svg+xml,"+encodeURIComponent(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 46"><path d="M${x} 28h${w}l-${w*.12} 12h-${w*.8}z" fill="#e8eef2"/><path d="M${x+w*.02} 34h${w*.92}" stroke="#3b6f94" stroke-width="2.5"/>`+
    (sail?`<path d="M60 3v25M62 5l${w*.24} 20h-${w*.24}zM58 9l-${w*.18} 16h${w*.18}z" stroke="#c9d3da" fill="#f7fafc"/>`:`<path d="M${x+w*.24} 28l5-9h${cabin}l7 9z" fill="#b9c7d1"/><path d="M${x+w*.3} 25h${cabin*.8}" stroke="#22394a" stroke-width="3"/>`)+
    `<path d="M4 42q7-5 14 0t14 0 14 0 14 0 14 0 14 0 14 0 14 0" stroke="#4dc9fa" stroke-width="2" fill="none"/></svg>`);
};
for(const sample of Object.values(samples)){
  if(!["small","medium","large"].every(size=>sample.boats?.some(boat=>boat.size===size)))continue;
  const more=[["small",[4.2,5.1,6.6,6.8,7.4,8.3]],["medium",[9.4,10.2,11.8,12.6,14,15.5,17.2]],["large",[18.5,22,26.6,31,38.4]]];
  let number=0;
  for(const [size,lengths] of more)for(const length of lengths)
    sample.boats.push({key:"mock:"+size+length,name:(number%3===2?"Sailboat ":"Boat ")+(++number),size,picked:size==="small"&&length<7&&!!sample.on,state:"ready",icon:hull(length,number%3===0),length,width:Math.round(length*3)/10,draft:Math.round(length)/10});
  for(const size of sample.sizes){const own=sample.boats.filter(boat=>boat.size===size.id);size.count=own.length;size.picked=own.filter(boat=>boat.picked).length;}
}
const picker=document.getElementById("marina");
const titles={"marina":"обычная марина","second marina":"короткий пирс","contour":"контур","empty pontoon":"без судов","large boats":"крупные суда","only large":"в игре только крупные","no models":"моделей нет","no types":"модели не выбраны","all gone":"все модели пропали","model gone":"одна модель пропала","model changed":"размеры модели изменились","depth unknown":"глубина неизвестна","depth partly known":"глубина известна частично","draft unknown":"осадка неизвестна","on land":"пирс на суше","too short":"пирс слишком короткий"};
picker.add(new Option("выберите контур слева",""));
for(const name of Object.keys(samples))picker.add(new Option(titles[name]||name,name));
// Every contour keeps a marina of its own, the panel gets the one of the chosen contour.
function follow(){
  const own=state.contours.find(item=>item.on);
  if(own&&!own.marina&&samples["marina"])use(own,own.kind==="pontoon"?"marina":"contour");
  state.marina=own?.marina;
  picker.disabled=!state.marina;picker.value=state.marina?own.sample:"";
}
let copies=0;
function use(own,name){own.sample=name;own.marina=structuredClone(samples[name]);own.marina.selected+=++copies;}
picker.onchange=()=>{
  const own=state.contours.find(item=>item.on);
  if(own&&samples[picker.value])use(own,picker.value);
  follow();draw();
};
listeners.delete(draw);listeners.add(follow);listeners.add(draw);
follow();draw();

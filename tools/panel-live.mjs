const listeners=new Set();
const state={
  ready:true,active:true,editing:true,editNodes:false,drawing:false,count:8,area:463.3,height:4,
  grid:true,lengthStep:1,pathMode:false,pathWidth:2.4,liftCm:0,liftStep:50,
  status:"Контур закреплён. Можно менять параметры пирса",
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
    color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,variation:true,boardTurn:false,rail:true,railFence:"custom",
    railHeight:1.05,railStep:2.2,openEntry:true,entryWidth:4,seating:1,randomSeats:true,seatSpacing:5,
    skipChance:25,park:false
  }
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
    else if(parts[0]==="removeContour"){state.confirming=true;state.deleteContour=num+1;}
    else if(command==="cancelRemove"){state.confirming=false;state.deleteContour=0;}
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
    else if(command==="boardTurn")style.boardTurn=!style.boardTurn;
    else if(command==="rail")style.rail=!style.rail;
    else if(command==="posts")style.posts=!style.posts;
    else if(command==="braces")style.braces=!style.braces;
    else if(command==="randomSeats")style.randomSeats=!style.randomSeats;
    else if(command==="park")style.park=!style.park;
    else if(command==="path")state.pathMode=!state.pathMode;
    else if(command==="nodes")state.editNodes=!state.editNodes;
    else if(command==="grid")state.grid=!state.grid;
    else if(parts.length>1&&Number.isFinite(num)&&parts[0] in style)style[parts[0]]=num;
    else if(parts[0]==="seating"&&Number.isFinite(num))style.seating^=num;
    for(const listener of listeners)listener();
  }
};
window["cs2/ui"]={FloatingButton:"button"};
const mod=await import("/UI/PierBuilder.mjs");
const slots={};
mod.default({append:(name,component)=>{slots[name]=component;}});
const root=ReactDOM.createRoot(document.getElementById("root"));
function draw(){
  root.render(React.createElement(slots.Game));
}
listeners.add(draw);
draw();

// The rows of textures and the window of the generator.
import {presetTextures,boardPaint,texturePreview,textureShown,woodMap} from "./woodmap.mjs";
import {h,say} from "./words.mjs";
import {send,icon,div,asset,closeMark,setting,caption} from "./parts.mjs";
import {PierSlider} from "./slider.mjs";
export function texturesPart(p){
 const {t,s,setHint,setTextureTip,setTextureTipSide,textureTip,textureTipSide,textureMapTint,renaming,setRenaming,textureFocus,floats,setTextureMapTint}=p;
 const textures=(t.textures&&t.textures.length)?t.textures:presetTextures;
 const presetCount=textures.filter(card=>card.preset).length||9;
 const editCard=t.textureEdit>=2?textures[t.textureEdit]:null;
 const grain=Math.max(1,Math.min(4,(editCard?editCard.grain:s.textureGrain)||4));
 const knots=Math.max(0,Math.min(5,editCard?editCard.knots??5:s.textureKnots??5));
 const knotSize=Math.max(1,Math.min(6,editCard?editCard.knotSize||3:s.textureKnotSize||3));
 const noise=Math.max(1,Math.min(10,(editCard?editCard.noise:s.textureNoise)||3));
 const wave=Math.max(1,Math.min(6,(editCard?editCard.wave:s.textureWave)||3));
 const sharp=Math.max(1,Math.min(6,(editCard?editCard.sharp:s.textureSharp)||3));
 const scales=[.1,.2,.25,.5,.75,1];
 const textureScale=scales.reduce((best,step)=>Math.abs(step-((editCard?editCard.scale:s.textureScale)||1))<Math.abs(best-((editCard?editCard.scale:s.textureScale)||1))?step:best,1);
 const boardTurn=h("button",{title:"Развернуть доски на 90°",className:"pb5-button pb-boardturn"+(s.boardTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть доски на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("boardTurn")},icon("boardTurn",18));
 const textureTurn=h("button",{title:"Развернуть текстуру на 90°",className:"pb5-button pb-boardturn"+(s.textureTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть текстуру на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("textureTurn")},icon("textureTurn",18));
 const postTextureTurn=h("button",{title:"Развернуть текстуру опор на 90°",className:"pb5-button pb-boardturn"+(s.postTextureTurn?" pb5-active":""),
   onMouseEnter:()=>setHint("Развернуть текстуру опор на 90°"),onMouseLeave:()=>setHint(""),
   onClick:()=>send("postTextureTurn")},icon("textureTurn",18));
 const textureTint=side=>boardPaint(s,side==="post");
 const textureFace=(card,tint)=>{
   const preview=texturePreview(card,tint);
   if(preview)return h("img",{src:preview.src,alt:"",className:(preview.gen?"pb-texturegenmap":"")+(preview.color?" pb-texturecolor":"")});
   return h("span",{className:"pb-texturegen"});
 };
 const textureRow=(side,slot,turn)=>{
   const custom=textures.length>presetCount;
   const tint=textureTint(side);
   return div("pb-textureline",div("pb-texturerow pb-texturepick",
     ...textures.map((card,index)=>textureShown(card)&&h("button",{key:side+index,title:card.preset?card.name:card.name+" · нажмите ещё раз, чтобы настроить",
       className:"pb5-button pb-texturepic"+(slot===index?" pb5-active":""),
       onClick:()=>send(card.photo===0?"editTexture:"+side+":"+index:"pickTexture:"+side+":"+index),
       onMouseEnter:e=>{
         setHint(card.preset?card.name:card.name+" · своя");
         const preview=texturePreview(card,tint);
         const btn=e&&e.currentTarget, block=btn&&btn.closest&&btn.closest(".pb-textureblock");
         let left=0;
         if(preview&&btn&&block&&btn.getBoundingClientRect&&block.getBoundingClientRect){
           const scale=block.getBoundingClientRect().width/(block.offsetWidth||1)||1;
           const tipW=preview.gen?86:160;
           left=(btn.getBoundingClientRect().left-block.getBoundingClientRect().left)/scale+(btn.offsetWidth||26)/2-tipW/2;
         }
         setTextureTip(preview?{...preview,left}:null);setTextureTipSide(side);
       },
       onMouseLeave:()=>{setHint("");setTextureTip("");setTextureTipSide("");}},
       textureFace(card,tint))),
     textures.length-presetCount<6&&h("button",{title:"Добавить текстуру",className:"pb5-button pb-texturepic pb-boardadd",
       onClick:()=>send("addTexture:"+side),onMouseEnter:()=>setHint("Добавить текстуру"),onMouseLeave:()=>setHint("")},"+"),
     h("button",{title:"Убрать текстуру",className:"pb5-button pb-texturepic pb-boardadd"+(custom?"":" pb-muted"),
       onClick:()=>{if(custom)send("dropTexture:"+side)},onMouseEnter:()=>setHint(custom?"Убрать текстуру":"Готовую текстуру убрать нельзя"),onMouseLeave:()=>setHint("")},"−")),
     turn);
 };
 const textureTab=side=>!!editCard&&(t.textureSide==="post"?!!s.posts&&side==="post":side==="deck");
 const textureBlock=(side,slot,turn)=>
   // While its settings are open the row is a tab of that window: one outline goes around both.
   h("div",{className:"pb-textureblock"+(textureTab(side)?" pb-texturetab":"")},textureTab(side)&&div("pb-textureedge",div("pb-edgegap")),textureRow(side,slot,turn),
     textureTip&&textureTipSide===side&&h("div",{className:"pb-texturetip"+(textureTip.gen?" pb-texturetipgen":""),style:{left:(textureTip.left||0)+"rem"}},h("img",{src:textureTip.src,alt:"",className:textureTip.color?"pb-texturecolor":""})));
 const editPosts=t.textureSide==="post";
 const textureMap=editCard&&woodMap(editCard,textureMapTint?textureTint(editPosts?"post":"deck"):null);
 function textureHeading(card){
   if(card.preset)return div("pb-heading",card.name||"Текстура");
   const slot=t.textureEdit;
   if(renaming?.slot!==slot)return h("button",{className:"pb-heading pb-texturename",title:"Переименовать текстуру",
     onClick:()=>setRenaming({slot})},card.name);
   function finish(input,cancel){
     if(renaming.done)return;
     renaming.done=true;
     setRenaming(null);
     const label=input.value.trim();
     if(cancel||!label||label===card.name||label===say(card.name))return;
     if(textures.some((other,i)=>i!==slot&&[other.name,say(other.name)].some(name=>name.toLowerCase()===label.toLowerCase()))){
       setHint("Такое имя уже занято");return;
     }
     send("renameTexture:"+slot+":"+label);
   }
   return h("input",{className:"pb-texturename",ref:textureFocus,defaultValue:say(card.name),maxLength:32,autoFocus:true,
     title:"Название текстуры",onBlur:e=>finish(e.target,false),onKeyDown:e=>{
       e.stopPropagation();
       if(e.key==="Enter"||e.key==="Escape"){e.preventDefault();finish(e.target,e.key==="Escape")}
     }});
 }
 // A pontoon has no piles, so there is no row for the settings of their texture to belong to.
 const textureWindow=!editCard||editPosts&&floats?null:div("pb-column pb-side pb-texturewin",div("pb-railframe"),
   h("div",{className:"pb-sidehead"},textureHeading(editCard),div("pb-textureof",editPosts?"Текстура опор":"Текстура настила"),
     h("div",{className:"pb-sideacts"},
       editCard.preset&&h("button",{className:"pb-close",title:"Сбросить до дефолта",onClick:()=>send("resetTexture:"+(editPosts?"post":"deck")+":"+t.textureEdit)},h("img",{src:asset("reset"),alt:""})),
       !editCard.preset&&h("button",{className:"pb-close",title:"Удалить текстуру",onClick:()=>send("dropTexture:"+(editPosts?"post":"deck")+":"+t.textureEdit)},h("img",{src:asset("trash"),alt:""})),
       h("button",{className:"pb-close",title:"Закрыть",onClick:()=>send("closeTexture")},closeMark()))),
   div("pb-texturegrid",
     setting(caption("textureGrain","Волокно"),h(PierSlider,{field:"textureGrain",value:grain,min:1,max:4,step:1,scale:1,unit:""})),
     setting(caption("textureKnots","Сучки кол-во"),h(PierSlider,{field:"textureKnots",value:knots,min:0,max:5,step:1,scale:1,unit:""})),
     setting(caption("textureKnotSize","Размер сучков"),h(PierSlider,{field:"textureKnotSize",value:knotSize,min:1,max:6,step:1,scale:1,unit:""})),
     setting(caption("textureNoise","Шум"),h(PierSlider,{field:"textureNoise",value:noise,min:1,max:10,step:1,scale:1,unit:""})),
     setting(caption("textureWave","Волна"),h(PierSlider,{field:"textureWave",value:wave,min:1,max:6,step:1,scale:1,unit:""})),
     setting(caption("textureSharp","Четкость"),h(PierSlider,{field:"textureSharp",value:sharp,min:1,max:6,step:1,scale:1,unit:""})),
     setting(caption("textureScale","Масштаб"),h(PierSlider,{field:"textureScale",value:textureScale,min:.1,max:1,step:.05,scale:1,unit:"×"})),
   h("div",{className:"pb-texturemap","data-scale":textureScale},
     textureMap?h("img",{src:textureMap,alt:""}):h("span",{className:"pb-texturegen"}),
     h("button",{className:"pb5-button pb-texturemaptint"+(textureMapTint?" pb5-active":""),title:textureMapTint?"Показать без цвета":"Показать в цвете доски",
       onClick:()=>{setTextureMapTint(!textureMapTint);setHint(textureMapTint?"Карта без цвета":"Карта в цвете доски");},
       onMouseEnter:()=>setHint("Цвет только на этой карте, пирс не меняется"),onMouseLeave:()=>setHint("")},
       icon("tone",14)))));
 return {boardTurn,textureTurn,postTextureTurn,textureBlock,textureWindow};
}

// The state the game sends, with everything missing filled in.
import {api,binding,picturesBinding,wordsBinding} from "./game.mjs";
import {takePictures} from "./woodmap.mjs";
import {speak} from "./words.mjs";
import {marinaOf} from "./marinadata.mjs";
export const names=["Сосна","Дуб","Тик","Орех","Ясень","Графит","Кедр","Берёза"];
// overWater, moorStep, pileHeight, the colours of a pontoon and loungers have no value of their own: NaN means that the game did not send it.
const defaults={overWater:NaN,moorPosts:true,guidePiles:true,pileHeight:NaN,moorColor:NaN,pileColor:NaN,gangColor:NaN,moorStep:NaN,moorHeight:.6,loungers:NaN,loungerLayout:0,loungerStep:2.5,loungerRows:1,loungerTurn:0,loungerNoise:0,loungerShift:0,loungerGap:0,loungerEdge:false,parasols:false,parasolKinds:0,level:0,walkWidth:5,tileSize:50,attraction:0,park:false,walking:true,width:.85,gap:.04,boardLength:6,boardEnds:.01,boardShortFrom:.1,boardShortTo:.5,boardChance:30,boardMix:false,rim:.80,thickness:.18,spacing:5,diameter:.34,color:1,color2:1,color3:1,twoBoards:false,threeBoards:false,seating:0,randomSeats:false,seatSwap:false,tone:-30,shade:100,shade2:100,shade3:100,rail:false,railCross:false,railParts:false,railBar:false,railBaluster:false,railV:false,openEntry:true,railHeight:1.05,railMid:.504,railStep:2,railPostStep:2.2,seatSpacing:5,skipChance:25,entryWidth:4,climb:0,posts:true,braceHeight:2.4,braces:true,variation:true,randomShades:false,boardTurn:false,textureTurn:false,textureGrain:4,textureKnots:5,textureKnotSize:3,textureNoise:3,textureWave:3,textureSharp:3,texturePhoto:0,textureScale:1,textureSlot:0,textureColor:true,postTextureTurn:false,postTextureGrain:4,postTextureKnots:5,postTextureKnotSize:3,postTextureNoise:3,postTextureWave:3,postTextureSharp:3,postTexturePhoto:0,postTextureScale:1,postTextureSlot:0,postTextureColor:true,railFence:"FenceCityParkHigh01",railColor:1,railColorSet:false};
const fallbackRails=[
 {id:"custom",label:"Кастомные перила",icon:"rail"},
 {id:"customBaluster",label:"Кастомные балясины",icon:"customBaluster"},
 {id:"customDiagonal",label:"Кастомные диагонали",icon:"customDiagonal"},
 {id:"FenceCityParkHigh01",label:"Парковые перила",icon:"cityParkHigh",channels:true},
 {id:"FenceCityParkLow01",label:"Низкие парковые перила",icon:"cityParkLow",channels:true},
 {id:"FenceResidentialLow01",label:"Штакетник",icon:"picketLow"},
 {id:"FenceResidentialLow02",label:"Низкая металлическая ограда",icon:"metalLow"},
 {id:"FenceResidentialHigh01",label:"Высокий деревянный забор",icon:"woodHigh"},
 {id:"FenceResidentialHigh02",label:"Высокая металлическая ограда",icon:"metalHigh"}
];
export function useState(){
 const raw=api.useValue(binding);
 speak(api.useValue(wordsBinding));
 takePictures(api.useValue(picturesBinding));
 try {
   const state=typeof raw==="string"?JSON.parse(raw):raw;
   if(!state || !state.ready)return {};
   const style={...defaults};
   for(const k of Object.keys(style)){
      const v=state.style && state.style[k];
   if(typeof v===typeof style[k] && (typeof v!=="number"||Number.isFinite(v)))style[k]=v;
    }
   const railTypes=Array.isArray(state.railTypes)&&state.railTypes.length>1?state.railTypes:fallbackRails;
   const styles=Array.isArray(state.styles)?state.styles.filter(item=>item&&Number.isFinite(item.color)):[];
   const woodNames=names.map((name,i)=>state.woodNames&&typeof state.woodNames[i]==="string"&&state.woodNames[i]?state.woodNames[i]:name);
   const namingKind=state.namingKind==="wood"||state.namingKind==="style"?state.namingKind:"";
   return {...state,marina:marinaOf(state.marina),style,railTypes,styles,woodNames,namingKind,namingIndex:Number.isFinite(state.namingIndex)?state.namingIndex:-1,makingStyle:!!state.makingStyle,styleSlot:Number.isFinite(state.styleSlot)?state.styleSlot:-1,readyWood:Number.isFinite(state.readyWood)?state.readyWood:(!style.twoBoards?style.color:-1),area:Number(state.area)||0,height:Number(state.height)||0,count:Number(state.count)||0,status:typeof state.status==="string"?state.status:""};
 }catch{return {}}
}

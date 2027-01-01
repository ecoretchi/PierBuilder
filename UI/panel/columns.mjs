// The second and the third column.
import {div} from "./parts.mjs";
import {h} from "./words.mjs";
import {FoldScroll} from "./scroll.mjs";
export function columnsPart(p){
 const {compact,railView,detail,deckHeight,floats,t,berths,moored,deckPart,lengths,supports,railPart,fold,seatPart,pierLounging,loungePart,marinaPart,deckFold,
  textureWindow,s,rails,loungeWindow}=p;
 const summary=compact?null:div("pb-column pb-side pb-summary",
   ...(railView?[div("pb-heading","Preview"),railView]:[]),
   div("pb-heading"+(railView?" pb-totalhead":""),"Итог"),
   detail("Высота настила",deckHeight),
   ...(floats&&!t.piles?[]:[detail("Сваи",t.piles||0)]),
   detail("Скамейки / табуреты",(t.benches||0)+" / "+Math.max(0,(t.seats||0)-(t.benches||0))),
   t.loungers>0&&detail("Шезлонги",t.loungers),
   ...berths());
 const edgeTitle=moored?"Швартовка и мебель":"Перила и скамейки";
 const deckParts=[deckPart,
   ...(compact?[div("pb-gap"),...(supports?[supports,div("pb-gap")]:[]),...railPart]:[lengths,supports,fold(2,edgeTitle,null,"",...railPart,div("pb-gap"),...seatPart),pierLounging&&fold(4,"Мебель",null,"",...loungePart()),marinaPart])].flat();
 const deck=compact?div("pb-column pb-deck",...deckParts):div("pb-column pb-deck pb-folds",h(FoldScroll,{open:String(deckFold<0||floats&&deckFold===1||!pierLounging&&deckFold===4?"":["Настил и контур","Опоры и подкосы",edgeTitle,"Марина","Мебель","Длина досок"][deckFold]||"")},...deckParts));
 // The compact view has no totals: the furniture takes their column, and the marina follows it.
 const more=compact&&div("pb-column pb-deck pb-more",...seatPart,...(pierLounging?loungePart():[]),...(marinaPart||[]));
 const columns=[deck,textureWindow||(!moored&&s.rail&&rails[1])||loungeWindow||summary||more];
 return {columns};
}

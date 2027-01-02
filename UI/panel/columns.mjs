// The second and the third column.
import {div} from "./parts.mjs";
import {h} from "./words.mjs";
import {TabScroll} from "./scroll.mjs";
export function columnsPart(p){
 const {compact,railView,detail,deckHeight,floats,t,berths,moored,deckPart,lengths,supports,railPart,section,tabbed,seatPart,pierLounging,loungePart,marinaPart,fleet,deckFold,openSection,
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
 // The boats take the third column while the marina is open.
 let boats=null;
 const detailedDeck=()=>{
  const {open,strip}=tabbed([deckPart,lengths,supports,section(2,edgeTitle,moored?"moorPosts":"rail",null,"",...railPart,div("pb-gap"),...seatPart),
    pierLounging&&section(4,"Мебель","lounger1",null,"",...loungePart()),marinaPart],deckFold,openSection);
  if(open===marinaPart)boats=fleet;
  return div("pb-column pb-deck pb-folds",strip,h(TabScroll,{key:open.id},...open.body.flat()));
 };
 const deck=compact?div("pb-column pb-deck pb-rise",...deckPart,div("pb-gap"),...(supports?[...supports,div("pb-gap")]:[]),...railPart):detailedDeck();
 // The compact view has no totals: the furniture takes their column, and the marina follows it.
 const more=compact&&div("pb-column pb-deck pb-more",...seatPart,...(pierLounging?loungePart():[]),...(marinaPart||[]));
 const columns=[deck,boats||textureWindow||(!moored&&s.rail&&rails[1])||loungeWindow||summary||more];
 return {columns};
}

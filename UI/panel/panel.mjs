// The panel. Every part takes from p what it needs, named in its first line, and gives back what the parts after it need. So their order here matters.
import {kitPart} from "./kit.mjs";
import {factsPart} from "./facts.mjs";
import {contoursPart} from "./contours.mjs";
import {presetsPart} from "./presets.mjs";
import {boardsPart,lengthPart,deckSection} from "./deck.mjs";
import {toolbarPart} from "./toolbar.mjs";
import {parkPart} from "./park.mjs";
import {controlsPart} from "./controls.mjs";
import {texturesPart} from "./textures.mjs";
import {coatPart} from "./coats.mjs";
import {railsPart} from "./rails.mjs";
import {furniturePart} from "./furniture.mjs";
import {marinaSection} from "./marina.mjs";
import {doorsPart} from "./doors.mjs";
import {samplesPart} from "./samples.mjs";
import {supportsPart} from "./supports.mjs";
import {columnsPart} from "./columns.mjs";
import {usePanel} from "./hooks.mjs";
import {confirmWindow} from "./confirm.mjs";
import {pierCard} from "./card.mjs";
import {useState} from "./state.mjs";
import {h} from "./words.mjs";
import {hover,div} from "./parts.mjs";

const parts=[contoursPart,presetsPart,boardsPart,toolbarPart,parkPart,controlsPart,texturesPart,
 coatPart,railsPart,furniturePart,marinaSection,doorsPart,samplesPart,supportsPart,lengthPart,deckSection,
 columnsPart];
export function Panel(){
 const t=useState(),mine=usePanel(t);
 if(!t.ready||!t.active)return null;
 const p={...mine,t,s:t.style,closed:!!t.selected,edit:t.editing};
 Object.assign(p,kitPart(p));
 Object.assign(p,factsPart(p));
 if(t.confirming)return confirmWindow(p);
 if(p.closed)return pierCard(p);
 for(const part of parts)Object.assign(p,part(p));
 const {heading,snapButtons,controls,boardPick,setBoardPick,wood,columns,costs}=p;
 return h("div",{className:"pb-dock",...hover},heading,div("pb-body",snapButtons,controls,
   h("div",{className:"pb-block pb-settings",onMouseDown:e=>{
     if(boardPick<0)return;
     const node=e.target;
     if(node&&node.closest&&node.closest(".pb-boardrow"))return;
     setBoardPick(-1);
   }},wood,...columns),costs));
}

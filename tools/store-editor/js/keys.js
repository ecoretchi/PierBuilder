// Esc and Delete.
import {state,dropSelection} from "./state.js";
import {draw} from "./view.js";
import {cancelSize} from "./resize.js";
import {hidePreview} from "./preview.js";
import {uiOpen,closeUi} from "./uilive.js";
import {listingOpen,closeListing} from "./listing.js";
import {helpBox,hideHelp} from "./toolbar.js";

window.addEventListener("keydown",event=>{
  if(!document.getElementById("preview").hidden){
    if(event.key==="Escape"){event.preventDefault();hidePreview()}
    return;
  }
  if(!helpBox.hidden){
    if(event.key==="Escape"){event.preventDefault();hideHelp()}
    return;
  }
  if(listingOpen()){
    if(event.key==="Escape"){event.preventDefault();closeListing()}
    return;
  }
  if(uiOpen()){
    if(event.key==="Escape"){event.preventDefault();closeUi()}
    return;
  }
  if(event.key==="Escape"&&state.sizeEdit&&!document.getElementById("clr-picker")?.classList.contains("clr-open")){event.preventDefault();cancelSize();return}
  if(event.key==="Delete"&&state.sels.length&&event.target===document.body){dropSelection();draw()}
});

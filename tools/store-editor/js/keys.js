// Esc, Delete, undo and redo.
import {state,dropSelection} from "./state.js";
import {draw} from "./view.js";
import {cancelSize} from "./resize.js";
import {hidePreview} from "./preview.js";
import {uiOpen,closeUi} from "./uilive.js";
import {listingOpen,closeListing} from "./listing.js";
import {settingsOpen,closeSettings} from "./settings.js";
import {helpBox,hideHelp} from "./toolbar.js";
import {undo,redo,typing} from "./history.js";

// The letter itself, and on a layout without Latin letters the place of the key.
const letter=event=>/^[a-z]$/i.test(event.key)?event.key.toLowerCase():event.code.replace("Key","").toLowerCase();

window.addEventListener("keydown",event=>{
  if(!document.getElementById("preview").hidden){
    if(event.key==="Escape"){event.preventDefault();hidePreview()}
    return;
  }
  if(!helpBox.hidden){
    if(event.key==="Escape"){event.preventDefault();hideHelp()}
    return;
  }
  if(settingsOpen()){
    if(event.key==="Escape"){event.preventDefault();closeSettings()}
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
  if(!document.getElementById("ask").hidden||!document.getElementById("pick").hidden)return;
  // A field with text undoes its own typing.
  if((event.ctrlKey||event.metaKey)&&!event.altKey&&!typing(event.target)){
    const key=letter(event);
    if(key==="z"||key==="y"&&!event.shiftKey){
      event.preventDefault();
      if(key==="y"||event.shiftKey)redo();else undo();
      return;
    }
  }
  if(event.key==="Escape"&&state.sizeEdit&&!document.getElementById("clr-picker")?.classList.contains("clr-open")){event.preventDefault();cancelSize();return}
  if(event.key==="Delete"&&state.sels.length&&event.target===document.body){dropSelection();draw()}
});

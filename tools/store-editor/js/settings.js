// The page of settings. They are habits of this browser, not part of the layout.
const KEY="store-editor-settings",box=document.getElementById("settings");
const habits={pasteToLibrary:true};
try{Object.assign(habits,JSON.parse(localStorage.getItem(KEY)))}catch{}
export const setting=name=>habits[name];
export const settingsOpen=()=>!box.hidden;
export function closeSettings(){box.hidden=true;document.getElementById("settingsBtn").focus()}
for(const field of box.querySelectorAll("[data-setting]")){
  field.checked=habits[field.dataset.setting];
  field.onchange=()=>{habits[field.dataset.setting]=field.checked;try{localStorage.setItem(KEY,JSON.stringify(habits))}catch{}};
}
document.getElementById("settingsBtn").onclick=()=>{box.hidden=false;document.getElementById("settingsClose").focus()};
document.getElementById("settingsClose").onclick=closeSettings;

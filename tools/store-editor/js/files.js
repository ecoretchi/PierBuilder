// Loading, saving and exporting through the server.
import {state,defaultStroke} from "./state.js";
import {status,safe} from "./dom.js";
import {starter} from "./items.js";
import {paint} from "./render.js";

const layout=()=>JSON.stringify({stroke:state.stroke,cards:state.cards});
let saved=null,broken=false;
async function answerOf(request){
  const answer=await request,result=await answer.json().catch(()=>null);
  if(!answer.ok)throw new Error(result?.error||"Сервер ответил "+answer.status);
  return result;
}
// Reads the layout. When the file exists but cannot be read, the editor stays shut, so nothing overwrites it.
export async function load(){
  try{
    const file=await answerOf(fetch("/api/cards"));
    state.library=await answerOf(fetch("/api/library"));
    if(Array.isArray(file)&&file.length)state.cards=file;
    else if(file&&Array.isArray(file.cards)&&file.cards.length){state.cards=file.cards;state.stroke={...defaultStroke(),...file.stroke}}
    else state.cards=starter();
    saved=layout();
    return true;
  }catch(error){
    broken=true;
    document.body.classList.add("broken");
    status("Раскладка не открылась, файл не тронут. "+error.message);
    return false;
  }
}
async function save(){
  const body=layout();
  await answerOf(fetch("/api/cards",{method:"PUT",headers:{"content-type":"application/json"},body}));
  saved=body;
  status("Раскладка сохранена");
}
function slug(name,index){
  const clean=name.toLowerCase().replace(/[^a-z0-9]+/g,"-").replace(/^-|-$/g,"")||"card";
  return String(index+1).padStart(2,"0")+"-"+clean+".jpg";
}
const picked=()=>state.cards.filter((entry,index)=>document.querySelector(`#pickList [data-pick="${index}"]`).checked);
function showGone(ready){
  const keep=new Set(picked().map((entry,index)=>slug(entry.name,index)));
  const gone=ready.filter(name=>!keep.has(name));
  document.getElementById("pickGone").textContent=gone.length?"Будут удалены из docs/store: "+gone.join(", "):"";
}
async function askExport(){
  const ready=(await answerOf(fetch("/api/library"))).ready.map(file=>file.name);
  document.getElementById("pickList").innerHTML=state.cards.map((entry,index)=>`<label><input type="checkbox" data-pick="${index}" ${entry.publish===false?"":"checked"}> ${index+1}. ${safe(entry.name)}</label>`).join("");
  document.getElementById("pickList").onchange=()=>showGone(ready);
  showGone(ready);
  document.getElementById("pick").hidden=false;
}
async function exportCards(){
  const chosen=picked();
  if(!chosen.length){status("Отметьте хотя бы один холст");return}
  state.cards.forEach(entry=>{entry.publish=chosen.includes(entry)});
  document.getElementById("pick").hidden=true;
  const withGrid=document.getElementById("pickGrid").checked;
  await save();
  const files=[];
  for(let i=0;i<chosen.length;i++)files.push({name:slug(chosen[i].name,i),data:await paint(chosen[i],withGrid)});
  const result=await answerOf(fetch("/api/export",{method:"POST",headers:{"content-type":"application/json"},body:JSON.stringify({files})}));
  status("В docs/store: "+result.files.join(", "));
}
document.getElementById("save").onclick=()=>save().catch(error=>status(error.message));
document.getElementById("export").onclick=()=>askExport().catch(error=>status(error.message));
document.getElementById("pickCancel").onclick=()=>{document.getElementById("pick").hidden=true};
document.getElementById("pickGo").onclick=()=>exportCards().catch(error=>status(error.message));
document.getElementById("pick").onclick=event=>{if(event.target.id==="pick")document.getElementById("pick").hidden=true};
window.addEventListener("beforeunload",event=>{
  if(!broken&&saved!==null&&layout()!==saved)event.preventDefault();
});

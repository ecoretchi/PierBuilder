// The cover of the listing, from docs/store/cover.json with its layers, docs/store/logo.json and the version in PierBuilder.csproj.
// node tools/store-editor/cover.mjs         writes images/PierBuilder-logo-version.png, needs Chrome or Edge, and beside it the .svg: the logo alone
// node tools/store-editor/cover.mjs check   fails when a built card shows another logo than its layout
import fs from "node:fs";
import path from "node:path";
import {createHash} from "node:crypto";
import http from "node:http";
import {tmpdir} from "node:os";
import {fileURLToPath,pathToFileURL} from "node:url";
import {uiStamp,open,findBrowser} from "./shoot.mjs";
import {fitLogo,lookOf,logoSvg} from "./js/logo.js";

const root=fileURLToPath(new URL("../../",import.meta.url)),store=path.join(root,"docs","store");
const settings=path.join(store,"logo.json"),built=path.join(store,"logo-cards.json"),layers=path.join(store,"cover.json");
export function writeWhole(file,body){fs.writeFileSync(file+".tmp",body);fs.renameSync(file+".tmp",file)}
export function readVersion(){
  const version=/<Version>([^<]+)<\/Version>/.exec(fs.readFileSync(path.join(root,"PierBuilder.csproj"),"utf8"))?.[1]??"";
  if(!/^\d+(\.\d+)*$/.test(version))throw new Error(`Версия в PierBuilder.csproj не из цифр и точек: "${version}"`);
  return version;
}
export function readLogo(){
  if(!fs.existsSync(settings))return fitLogo(null);
  try{return fitLogo(JSON.parse(fs.readFileSync(settings,"utf8")))}catch(error){throw new Error("logo.json повреждён: "+error.message)}
}
export function saveLogo(raw){writeWhole(settings,JSON.stringify(fitLogo(raw),null,2)+"\n")}
// null: the cover has never been changed, it is the logo on its own background.
export function readCover(){
  if(!fs.existsSync(layers))return null;
  try{return JSON.parse(fs.readFileSync(layers,"utf8"))}catch(error){throw new Error("cover.json повреждён: "+error.message)}
}
export function saveCover(raw){
  if(!Array.isArray(raw?.items))throw new Error("В обложке нет списка слоёв");
  writeWhole(layers,JSON.stringify(raw,null,1)+"\n");
}
const layoutCards=()=>{const layout=path.join(store,"cards.json");return fs.existsSync(layout)?JSON.parse(fs.readFileSync(layout,"utf8")).cards??[]:[]};
// The logos of a card as they are drawn now. A logo without a version does not grow old with the next one.
function stamp(card){
  const sum=createHash("sha256"),base=readLogo(),version=readVersion();
  for(const entry of card.items)if(entry.kind==="logo"&&!entry.hidden)sum.update(logoSvg(fitLogo(lookOf(entry,base,false)),version,entry.plate!==false));
  return sum.digest("hex").slice(0,16);
}
// Which built cards carry a logo, and which logo that was. cards: file and id of each, keep: it was not built anew.
export function noteCards(cards){
  const layout=layoutCards(),note=fs.existsSync(built)?JSON.parse(fs.readFileSync(built,"utf8")):{cards:[]};
  writeWhole(built,JSON.stringify({version:readVersion(),cards:cards.map(({keep,...one})=>{
    if(keep)return {...one,stamp:note.cards.find(old=>old.id===one.id)?.stamp??note.stamp??"old"};
    const card=layout.find(entry=>entry.id===one.id);
    return card?{...one,stamp:stamp(card)}:one;
  })},null,2)+"\n");
}
export function staleCards(){
  const note=fs.existsSync(built)?JSON.parse(fs.readFileSync(built,"utf8")):{cards:[]},cards=layoutCards(),version=readVersion();
  const stale=note.cards.filter(one=>{
    const card=cards.find(entry=>entry.id===one.id);
    // note.stamp: a note from the time of the one logo for all.
    return card?(one.stamp??note.stamp)!==stamp(card):note.version!==version;
  }).map(one=>one.file).filter(name=>fs.existsSync(path.join(store,name)));
  if(stale.length)return `Логотип на карточках (${stale.join(", ")}) собран для версии ${note.version} или с другими настройками. Соберите карточки в редакторе.`;
  // A logo put on a card that has not been built since.
  const waiting=cards.filter(card=>card.publish!==false&&card.items.some(entry=>entry.kind==="logo"&&!entry.hidden)&&!note.cards.some(one=>one.id===card.id));
  return waiting.length?`Карточки с логотипом ещё не собраны: ${waiting.map(card=>card.name).join(", ")}. Соберите их в редакторе.`:"";
}
// Only for the hidden browser and only while it paints: the code of the editor and the pictures.
const types={".js":"text/javascript",".svg":"image/svg+xml",".png":"image/png",".jpg":"image/jpeg",".jpeg":"image/jpeg",".webp":"image/webp"};
const folders=[path.join(root,"tools","store-editor","js"),store,path.join(root,"images")].map(name=>name+path.sep);
async function lend(){
  const server=http.createServer((req,res)=>{
    const {pathname}=new URL(req.url,"http://127.0.0.1");
    if(pathname==="/"){res.writeHead(200,{"content-type":"text/html; charset=utf-8"});return res.end("<!DOCTYPE html><title>cover</title>")}
    const file=path.join(root,decodeURIComponent(pathname)),type=types[path.extname(file).toLowerCase()];
    if(!type||!folders.some(folder=>file.startsWith(folder))||!fs.existsSync(file)){res.writeHead(404);return res.end()}
    res.writeHead(200,{"content-type":type});res.end(fs.readFileSync(file));
  });
  await new Promise((done,fail)=>{server.once("error",fail);server.listen(0,"127.0.0.1",done)});
  return server;
}
// Painted by the same code as in the editor.
export async function buildCover(){
  const logo=readLogo(),version=readVersion(),raw=readCover(),out=path.join(root,"images","PierBuilder-logo-version");
  const browser=findBrowser();
  if(!browser)throw new Error("Для PNG нужен Chrome или Edge");
  const work=fs.mkdtempSync(path.join(tmpdir(),"pier-cover-")),server=await lend();
  let tab;
  try{
    tab=await open(browser,work);
    const address=`http://127.0.0.1:${server.address().port}/`;
    await tab.send("Page.navigate",{url:address});
    await tab.until(()=>tab.run(`return location.href===${JSON.stringify(address)}&&document.readyState==="complete"`),"Страница обложки не открылась");
    const data=await tab.run(`const {state,coverOf}=await import("/tools/store-editor/js/state.js"),{paintCanvas}=await import("/tools/store-editor/js/render.js");
      const raw=${JSON.stringify(raw)};
      state.logo=${JSON.stringify(logo)};state.version=${JSON.stringify(version)};
      if(raw?.stroke)state.stroke=raw.stroke;
      state.cover=coverOf(raw);
      try{return (await paintCanvas(state.cover,false,true)).toDataURL("image/png")}catch(error){throw error instanceof Event?new Error("Картинка с обложки не открылась"):error}`);
    const png=Buffer.from(data.split(",")[1],"base64");
    const first=raw?.items.find(entry=>entry.kind==="logo"&&!entry.hidden);
    writeWhole(out+".svg",logoSvg(fitLogo(first?{...lookOf(first,logo,true),sea:logo.sea,glow:logo.glow}:logo),version));writeWhole(out+".png",png);
    return {file:out+".png",size:png.length};
  }finally{
    if(tab){await tab.close();await new Promise(done=>setTimeout(done,300));tab.chrome.kill()}
    server.closeAllConnections();server.close();
    try{fs.rmSync(work,{recursive:true,force:true,maxRetries:10,retryDelay:200})}catch{}
  }
}
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href){
  if(process.argv[2]==="check"){
    const trouble=staleCards();
    const cards=layoutCards(),now=uiStamp();
    const old=cards.filter(card=>card.publish!==false&&card.items.some(entry=>entry.ui&&!entry.hidden&&entry.ui.stamp!==now));
    // The panel may have changed in a place the card does not show, so this is only said.
    if(readCover()?.items.some(entry=>entry.ui&&!entry.hidden&&entry.ui.stamp!==now))old.push({name:"Обложка"});
    if(old.length)console.warn("Панель на карточках снята до последних изменений интерфейса: "+old.map(card=>card.name).join(", ")+". Переснимите её в редакторе, если вид изменился.");
    if(trouble){console.error(trouble);process.exitCode=1}else console.log("Logo on the cards is current");
  }else console.log((await buildCover()).file);
}

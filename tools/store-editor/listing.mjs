// Paradox Mods from the editor: what would go there, and a run of tools/Publish.ps1.
// "page" changes only the page of the mod (-PageOnly), "release" builds, tests and sends a new version of the mod itself.
import fs from "node:fs";
import path from "node:path";
import {createHash} from "node:crypto";
import {spawn} from "node:child_process";
import {fileURLToPath,pathToFileURL} from "node:url";
import {readVersion,staleCards,writeWhole} from "./cover.mjs";

const root=fileURLToPath(new URL("../../",import.meta.url)),store=path.join(root,"docs","store");
const template=path.join(root,"Properties","PublishConfiguration.xml"),released=path.join(store,"published.json");
const sentPage=path.join(store,"published-page.json"),icon=path.join(root,"images","PierBuilder-logo-version.png");
// What is new, a section for every version. The only place the words of a release come from.
const news=path.join(store,"whats-new.md");
export function newsOf(version){
  if(!fs.existsSync(news))return "";
  const parts=fs.readFileSync(news,"utf8").replaceAll("\r\n","\n").split(/^## /m).slice(1);
  const own=parts.find(part=>part.split("\n",1)[0].trim()===version);
  return own?own.slice(own.split("\n",1)[0].length).trim():"";
}
const shots=()=>fs.readdirSync(store).filter(name=>/\.jpg$/i.test(name)).sort();
// Everything the mod is built from and tested with.
const sources=["src","UI","lang","Tests","images/pierbuilder","PierBuilder.csproj"];
function* filesOf(place){
  if(!fs.existsSync(place))return;
  if(!fs.statSync(place).isDirectory()){yield place;return}
  for(const name of fs.readdirSync(place).sort())if(name!=="bin"&&name!=="obj")yield* filesOf(path.join(place,name));
}
// Changes with anything that would be sent. Only what has been checked and shown may be sent.
function ticket(order){
  const sum=createHash("sha256").update(JSON.stringify([readVersion(),order.mode,order.changelog,order.gameVersion]));
  const files=[...shots().map(name=>path.join(store,name)),path.join(store,"logo.json"),path.join(store,"cover.json"),template,released,news];
  if(order.mode==="release")for(const place of sources)files.push(...filesOf(path.join(root,place)));
  for(const file of files)sum.update(path.relative(root,file)).update(fs.existsSync(file)?fs.readFileSync(file):"");
  return sum.digest("hex");
}
function newer(a,b){
  const [x,y]=[a,b].map(text=>text.split(/[-+]/)[0].split(".").map(Number));
  for(let i=0;i<3;i++)if(x[i]!==y[i])return x[i]>y[i];
  return false;
}
const plain=text=>text.replace(/&(?:#(\d+)|#x([\da-f]+)|(lt|gt|quot|apos|amp));/gi,(all,ten,hex,name)=>name?{lt:"<",gt:">",quot:'"',apos:"'",amp:"&"}[name.toLowerCase()]:String.fromCodePoint(ten?Number(ten):parseInt(hex,16)));
// The words of the page from a PublishConfiguration.xml.
function wordsOf(xml){
  const value=name=>plain(new RegExp(`<${name}\\s+Value="([^"]*)"`).exec(xml)?.[1]??"").trim();
  const long=/<LongDescription>([\s\S]*?)<\/LongDescription>/.exec(xml)?.[1]??"",whole=/^\s*<!\[CDATA\[([\s\S]*)\]\]>\s*$/.exec(long);
  return {title:value("DisplayName"),short:value("ShortDescription"),long:(whole?whole[1]:plain(long)).replaceAll("\r\n","\n").trim(),gameVersion:value("GameVersion"),changelog:value("ChangeLog"),
    tags:[...xml.matchAll(/<Tag\s+Value="([^"]*)"/g)].map(one=>plain(one[1])),
    links:[...xml.matchAll(/<ExternalLink\s+Type="([^"]*)"\s+Url="([^"]*)"/g)].map(one=>({type:plain(one[1]),url:plain(one[2])}))};
}
const print=file=>fs.existsSync(file)?createHash("sha256").update(fs.readFileSync(file)).digest("hex").slice(0,16):"";
// What has just been sent, from the folder it was sent from. The next page is compared with it.
function noteSent(stage){
  const folder=path.join(stage,"Properties"),xml=fs.readFileSync(path.join(folder,"PublishConfiguration.xml"),"utf8");
  const pictures=fs.readdirSync(folder).filter(name=>/^Screenshot\d+\.jpg$/.test(name)).sort();
  const at=fs.statSync(path.join(folder,"PublishConfiguration.xml")).mtime.toISOString();
  writeWhole(sentPage,JSON.stringify({at,version:/<ModVersion\s+Value="([^"]*)"/.exec(xml)[1],...wordsOf(xml),icon:print(path.join(folder,"Thumbnail.png")),shots:pictures.map(name=>print(path.join(folder,name)))},null,2)+"\n");
}
export function describe(){
  const version=readVersion(),last=fs.existsSync(released)?JSON.parse(fs.readFileSync(released,"utf8")):null,names=shots();
  const page=fs.readFileSync(template,"utf8"),id=/<ModId Value="\s*(\d*)/.exec(page)?.[1]||"",layout=path.join(store,"cards.json");
  const built=names.map(name=>fs.statSync(path.join(store,name)).mtimeMs);
  const pictures=!names.length?"В docs/store нет карточек. Соберите их.":staleCards();
  const pageTrouble=!id?"У мода ещё нет номера ModId: сначала опубликуйте сам мод."
    :!last?"Нет записи о последнем выпуске: docs/store/published.json."
    :last.version!==version?`В проекте версия ${version}, а опубликована ${last.version}. На обложке был бы номер, который ещё нельзя скачать. Сначала выпустите новую версию.`
    :pictures;
  // Without the number a second run would open a second page of the mod.
  const releaseTrouble=!id&&last?"Мод уже публиковали, но номера в проекте нет. Впишите его в ModId в Properties/PublishConfiguration.xml."
    :id&&!last?"Нет записи о последнем выпуске: docs/store/published.json."
    :id&&!newer(version,last.version)?`Версия ${last.version} уже опубликована, а в проекте ${version}. Для нового выпуска поднимите версию в PierBuilder.csproj.`
    :!newsOf(version)?`В docs/store/whats-new.md нет раздела «## ${version}» с текстом. Напишите там, что нового.`
    :pictures;
  const note=names.length&&fs.existsSync(layout)&&fs.statSync(layout).mtimeMs>Math.min(...built)+5000?"Раскладку сохраняли после сборки карточек. Если вы меняли карточки, соберите их заново.":"";
  const sent=fs.existsSync(sentPage)?JSON.parse(fs.readFileSync(sentPage,"utf8")):null;
  // An update of the page repeats the changelog and the game version of the last release.
  return {version,id,news:newsOf(version),...wordsOf(page),last,sent,icon:print(icon),trouble:{page:pageTrouble,release:releaseTrouble},note,shots:names.map((name,i)=>({name,hash:print(path.join(store,name)),url:`/docs/store/${name}?${Math.round(built[i])}`}))};
}
let running=false,checked="",parts=[];
// The publisher names the account. It has no business in a window that may be on a screenshot.
export const progress=()=>({running,log:Buffer.concat(parts).toString("utf8").replace(/[^\s"'<>]+@[^\s"'<>]+\.[^\s"'<>]+/g,"…").trim()});
function script(send,order){
  const file=path.join(root,"tools","Publish.ps1").replaceAll("'","''");
  // The words of the user go through the environment, never into the text of the command.
  const release=order.mode==="release",env={...process.env,PIER_CHANGELOG:order.changelog,PIER_GAME:order.gameVersion};
  const flags=(release?"-Changelog $env:PIER_CHANGELOG -GameVersion $env:PIER_GAME":"-PageOnly")+(send?" -Publish":"");
  return new Promise((done,fail)=>{
    const shell=spawn("powershell.exe",["-NoProfile","-NonInteractive","-ExecutionPolicy","Bypass","-Command",`[Console]::OutputEncoding=[Text.Encoding]::UTF8; try { & '${file}' ${flags} } catch { Write-Output $_.Exception.Message; exit 1 }`],{cwd:root,env,stdio:["ignore","pipe","pipe"],windowsHide:true});
    parts=[];
    shell.stdout.on("data",part=>parts.push(part));shell.stderr.on("data",part=>parts.push(part));
    shell.on("error",fail);
    shell.on("close",code=>done({ok:code===0,log:progress().log}));
  });
}
function orderOf(raw){
  if(raw.mode!=="release")return {mode:"page",changelog:"",gameVersion:""};
  const changelog=newsOf(readVersion()),gameVersion=String(raw.gameVersion||"").trim();
  if(!changelog)throw new Error("В docs/store/whats-new.md нет раздела этой версии");
  if(changelog.length>8000)throw new Error("Список изменений слишком длинный");
  if(!/^\d[\w.*]*$/.test(gameVersion))throw new Error("Неверная версия игры");
  return {mode:"release",changelog,gameVersion};
}
export async function runListing(raw){
  const send=raw.send===true,given=raw.ticket;
  if(running)throw new Error("Публикатор уже работает, подождите");
  const order=orderOf(raw),trouble=describe().trouble[order.mode],now=ticket(order);
  if(trouble)throw new Error(trouble);
  if(send&&(!checked||given!==checked||now!==checked)){checked="";throw new Error("После проверки что-то изменилось. Проверьте ещё раз")}
  running=true;
  checked="";
  try{
    const result=await script(send,order);
    if(!send&&result.ok&&ticket(order)===now)checked=now;
    return {...result,ticket:checked};
  }finally{running=false}
}
// node tools/store-editor/listing.mjs sent <folder>: Publish.ps1 calls it after every sending.
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href&&process.argv[2]==="sent")noteSent(path.resolve(process.argv[3]));

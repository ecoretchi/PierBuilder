// Pictures of the live panel, taken by a hidden Chrome or Edge from panel.html and kept in docs/store/ui.
import fs from "node:fs";
import path from "node:path";
import {createHash} from "node:crypto";
import {spawn} from "node:child_process";
import {tmpdir} from "node:os";
import {fileURLToPath} from "node:url";

const root=fileURLToPath(new URL("../../",import.meta.url)),folder=path.join(root,"docs","store","ui"),SCALE=2;
const pause=ms=>new Promise(done=>setTimeout(done,ms));
const project=()=>fs.readFileSync(path.join(root,"PierBuilder.csproj"),"utf8");
export const gameFonts=()=>path.join(/<Managed>([^<]+)<\/Managed>/.exec(project())?.[1]||"","..","Content","Game","UI","Fonts");
// What the look of the panel depends on. The line with the version changes with every release and means nothing here.
export function uiStamp(){
  const sum=createHash("sha256");
  const parts=fs.readdirSync(path.join(root,"UI","panel")).sort().map(name=>"UI/panel/"+name);
  for(const file of ["UI/PierBuilder.mjs",...parts,"UI/PierBuilder.css","UI/PierBuilderKnotGrain.mjs","lang/en.json"])
    sum.update(fs.readFileSync(path.join(root,file),"utf8").replace(/^ \* Version:.*$/m,""));
  return sum.digest("hex").slice(0,16);
}
export async function open(browser,profile){
  const chrome=spawn(browser,["--headless=new","--hide-scrollbars","--no-first-run","--remote-debugging-port=0","--user-data-dir="+profile,"--window-size=1920,1100","about:blank"],{stdio:"ignore"});
  const until=async(job,what)=>{for(let i=0;i<80;i++){const found=await Promise.resolve().then(job).catch(()=>null);if(found)return found;await pause(100)}throw new Error(what)};
  try{
    const port=await until(()=>fs.readFileSync(path.join(profile,"DevToolsActivePort"),"utf8").split("\n")[0],"Браузер для съёмки не запустился");
    const page=await until(async()=>(await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(one=>one.type==="page"),"Браузер для съёмки не ответил");
    const socket=new WebSocket(page.webSocketDebuggerUrl),waiting=new Map();
    let last=0;
    await new Promise((done,fail)=>{socket.onopen=done;socket.onerror=()=>fail(new Error("Нет связи с браузером для съёмки"))});
    socket.onmessage=event=>{const answer=JSON.parse(event.data),one=waiting.get(answer.id);if(!one)return;waiting.delete(answer.id);clearTimeout(one.late);answer.error?one.fail(new Error(answer.error.message)):one.done(answer.result)};
    const send=(method,params={})=>new Promise((done,fail)=>{const id=++last;waiting.set(id,{done,fail,late:setTimeout(()=>{waiting.delete(id);fail(new Error("Съёмка панели зависла"))},20000)});socket.send(JSON.stringify({id,method,params}))});
    const run=async code=>{
      const answer=await send("Runtime.evaluate",{expression:"(async()=>{"+code+"})()",awaitPromise:true,returnByValue:true});
      if(answer.exceptionDetails)throw new Error((answer.exceptionDetails.exception?.description||answer.exceptionDetails.text).split("\n")[0].replace(/^Error: /,""));
      return answer.result.value;
    };
    return {send,run,until,close:async()=>{await send("Browser.close").catch(()=>{});socket.close()},chrome};
  }catch(error){chrome.kill();throw error}
}
export const findBrowser=()=>["C:/Program Files/Google/Chrome/Application/chrome.exe","C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe","C:/Program Files/Microsoft/Edge/Application/msedge.exe"].find(fs.existsSync);
// One browser for all. A setup that fails says why and does not stop the others.
export async function shoot(setups,address){
  const browser=findBrowser();
  if(!browser)throw new Error("Для съёмки панели нужен Chrome или Edge");
  const profile=fs.mkdtempSync(path.join(tmpdir(),"pier-ui-")),stamp=uiStamp(),done=[];
  let tab;
  try{
    tab=await open(browser,profile);
    await tab.send("Emulation.setDeviceMetricsOverride",{width:1920,height:1100,deviceScaleFactor:1,mobile:false});
    await tab.send("Emulation.setDefaultBackgroundColorOverride",{color:{r:0,g:0,b:0,a:0}});
    for(const [turn,setup] of setups.entries())try{
      const lang=setup.lang==="ru"?"ru":"en";
      await tab.send("Page.navigate",{url:`${address}/tools/store-editor/panel.html?shot=${turn}&lang=${lang}`});
      await tab.until(()=>tab.run(`return location.search.includes("shot=${turn}&")&&document.documentElement.dataset.ready`),"Панель не открылась: проверьте UI/PierBuilder.mjs");
      const box=await tab.run(`await uiMock.apply(${JSON.stringify(setup)});return uiMock.box()`);
      const {data}=await tab.send("Page.captureScreenshot",{format:"png",clip:{x:box.x,y:box.y,width:box.w,height:box.h,scale:SCALE}});
      const png=Buffer.from(data,"base64"),name=createHash("sha256").update(png).digest("hex").slice(0,16)+".png";
      fs.mkdirSync(folder,{recursive:true});
      fs.writeFileSync(path.join(folder,name),png);
      done.push({src:"/docs/store/ui/"+name,w:box.w,h:box.h,stamp});
    }catch(error){done.push({error:error.message})}
  }finally{
    if(tab){await tab.close();await pause(300);tab.chrome.kill()}
    try{fs.rmSync(profile,{recursive:true,force:true,maxRetries:10,retryDelay:200})}catch{}
  }
  return done;
}
// Pictures no card uses any more. A fresh one may belong to a card that is not saved yet.
export function sweep(layoutText){
  if(!fs.existsSync(folder))return;
  for(const name of fs.readdirSync(folder)){
    const file=path.join(folder,name);
    if(/^[0-9a-f]{16}\.png$/.test(name)&&!layoutText.includes(name)&&Date.now()-fs.statSync(file).mtimeMs>24*3600e3)fs.unlinkSync(file);
  }
}

// The panel pictures of README.md, taken from the live panel: node tools/ReadmeShots.mjs
// In English for the store page, to docs/store: node tools/ReadmeShots.mjs en
// Needs Chrome or Edge. The Russian pictures go to docs/readme.
import {spawn} from "node:child_process";
import {existsSync,mkdirSync,mkdtempSync,readFileSync,rmSync,writeFileSync} from "node:fs";
import {tmpdir} from "node:os";
import {join} from "node:path";
const tongue=process.argv[2]||"ru",store=tongue!=="ru";
const root=new URL("../",import.meta.url),out=new URL(store?"docs/store/":"docs/readme/",root),port=8791,debug=9391;
const browser=["C:/Program Files/Google/Chrome/Application/chrome.exe","C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe","C:/Program Files/Microsoft/Edge/Application/msedge.exe"].find(existsSync);
if(!browser)throw new Error("Chrome or Edge is needed");
const words=store?JSON.parse(readFileSync(new URL("lang/"+tongue+".json",root),"utf8")):{},say=text=>words[text]||text;
// The names and the order of the pictures on the store page. The others are for the README alone.
const inStore={"panel-detailed":"06-panel-detailed","panel-compact":"07-panel-compact",texture:"08-texture",entrances:"09-entrances"};
const pause=ms=>new Promise(done=>setTimeout(done,ms));
const retry=async job=>{for(let i=0;;i++)try{return await job()}catch(error){if(i>40)throw error;await pause(250)}};

// Runs in the page. The figures of the park are plausible ones, the live panel has none.
const prepare=async()=>{
 const style=document.createElement("style");
 style.textContent=".note{display:none}body{background:none!important;overflow:hidden!important}#root .pb-dock{transform:none!important;left:10px!important;top:10px!important}";
 document.head.append(style);
 const api=window["cs2/api"],raw=api.useValue;
 window.asGame=true;
 api.useValue=binding=>{
  if(binding==="words")return raw(binding);
  const state=JSON.parse(raw(binding));
  // Names given by a player are not translated, so the English pictures get their own.
  if(new URLSearchParams(location.search).get("lang")!=="ru")for(const item of state.styles)item.name={"Причал":"Dock","123":"Promenade"}[item.name]||item.name;
  if(window.asGame){
   state.style.park=true;state.style.entries=state.doors.map(()=>({}));
   Object.assign(state,{attraction:8,leisure:8,wellbeing:9,coverage:1800,capacity:850,attractionSuggested:7,leisureSuggested:8,wellbeingSuggested:8,coverageSuggested:1600,capacitySuggested:800});
  }
  return JSON.stringify(state);
 };
 window.wait=()=>new Promise(done=>setTimeout(done,500));
 window.command=async text=>{api.trigger("pier","action",text);await wait()};
 window.view=async()=>{document.querySelector(".pb-view").click();await wait()};
 window.tab=async(column,title)=>{[...document.querySelectorAll(column+" .pb-tab")].find(item=>item.title===title).click();await wait()};
 window.box=(...names)=>{
  const all=names.map(name=>document.querySelector(name).getBoundingClientRect()),x=Math.min(...all.map(r=>r.left)),y=Math.min(...all.map(r=>r.top));
  return {x,y,width:Math.max(...all.map(r=>r.right))-x,height:Math.max(...all.map(r=>r.bottom))-y};
 };
 await command("redraw");
};
// Steps in order: what to do in the page, what to take, how many times larger.
const shots=[
 ["panel-detailed",`await tab(".pb-samples","${say("Пресеты")}");return box(".pb-dock")`,1],
 ["panel-compact",`await view();return box(".pb-dock")`,1],
 ["entrances",`await tab(".pb-samples","${say("Входы")}");const all=box(".pb-samples",".pb-samples .pb-tabs");all.height=document.querySelector(".pb-doorset").getBoundingClientRect().bottom+8-all.y;return all`,2],
 ["texture",`await command("editTexture:deck:4");return box(".pb-samples + .pb-deck",".pb-deck .pb-tabs",".pb-texturewin")`,1.5],
 ["park",`await command("closeTexture");return box(".pb-costs")`,2],
 ["marina",`window.asGame=false;await command("redraw");await view();await tab(".pb-deck","${say("Марина")}");return box(".pb-samples + .pb-deck",".pb-deck .pb-tabs",".pb-fleet")`,1.5]
];

const profile=mkdtempSync(join(tmpdir(),"pier-shots-"));
const server=spawn(process.execPath,["tools/serve-preview.mjs",String(port)],{cwd:root,stdio:"ignore"});
const chrome=spawn(browser,["--headless=new","--hide-scrollbars","--no-first-run","--remote-debugging-port="+debug,"--user-data-dir="+profile,"--window-size=1880,900","about:blank"],{stdio:"ignore"});
try{
 const page=await retry(async()=>(await (await fetch("http://127.0.0.1:"+debug+"/json")).json()).find(item=>item.type==="page")||Promise.reject(new Error("no page")));
 await retry(async()=>(await fetch("http://127.0.0.1:"+port+"/tools/panel-live.html")).ok||Promise.reject(new Error("no panel")));
 const socket=new WebSocket(page.webSocketDebuggerUrl),waiting=new Map();let last=0;
 await new Promise((done,fail)=>{socket.onopen=done;socket.onerror=fail});
 socket.onmessage=event=>{const answer=JSON.parse(event.data),turn=waiting.get(answer.id);if(!turn)return;waiting.delete(answer.id);answer.error?turn.fail(new Error(answer.error.message)):turn.done(answer.result)};
 const send=(method,params={})=>new Promise((done,fail)=>{waiting.set(++last,{done,fail});socket.send(JSON.stringify({id:last,method,params}))});
 const run=async code=>{
  const answer=await send("Runtime.evaluate",{expression:"(async()=>{"+code+"})()",awaitPromise:true,returnByValue:true});
  if(answer.exceptionDetails)throw new Error(answer.exceptionDetails.exception?.description||answer.exceptionDetails.text);
  return answer.result.value;
 };
 await send("Emulation.setDeviceMetricsOverride",{width:1880,height:1000,deviceScaleFactor:1,mobile:false});
 await send("Emulation.setDefaultBackgroundColorOverride",{color:{r:0,g:0,b:0,a:0}});
 await send("Page.navigate",{url:"http://127.0.0.1:"+port+"/tools/panel-live.html?lang="+tongue});
 await retry(()=>run(`if(!document.querySelector(".pb-dock"))throw new Error("no panel yet")`));
 await run("await ("+prepare+")()");
 mkdirSync(out,{recursive:true});
 for(const [name,steps,scale] of shots){
  const {x,y,width,height}=await run(steps);
  const {data}=await send("Page.captureScreenshot",{format:"png",clip:{x,y,width,height,scale}});
  if(!store||inStore[name])writeFileSync(new URL((store?inStore[name]:name)+".png",out),Buffer.from(data,"base64"));
  console.log(name,Math.round(width*scale)+"x"+Math.round(height*scale));
 }
 socket.close();
}finally{
 chrome.kill();server.kill();await pause(800);
 try{rmSync(profile,{recursive:true,force:true})}catch{}
}

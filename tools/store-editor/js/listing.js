// The window of Paradox Mods: the page alone or a new version of the mod. Shows what would go, checks it and sends it after a second yes.
import {status} from "./dom.js";
import {answerOf,unsaved} from "./files.js";
import {pageView,textView,changesOf,changesView} from "./listingpage.js";

const box=document.getElementById("listing"),by=id=>document.getElementById(id);
const check=by("listingCheck"),send=by("listingSend"),log=by("listingLog"),note=by("listingNote"),sure=by("listingSure");
const changes=by("listingChanges"),game=by("listingGame"),modes=[...box.querySelectorAll("[name=listingMode]")];
const DRAFT="store-editor-changelog";
const view=by("listingView"),tabs=by("listingTabs");
let ticket="",busy=false,page=null,mode="page",shown="page",shot=0;
// An update of the page repeats the words of the last release.
const words=()=>mode==="release"||!page.last?{changes:changes.value,game:game.value}:{changes:page.last.changelog,game:page.last.gameVersion};
function paint(){
  const now=words(),list=changesOf(page,now),top=view.scrollTop;
  for(const tab of tabs.children){tab.classList.toggle("on",tab.dataset.view===shown);tab.setAttribute("aria-selected",tab.dataset.view===shown)}
  tabs.querySelector("[data-view=changes]").textContent="Что изменится"+(list?`: ${list.length||"ничего"}`:"");
  view.innerHTML=shown==="text"?textView(page,now):shown==="changes"?changesView(page,list):pageView(page,now,shot);
  view.scrollTop=top;
}
const look=()=>answerOf(fetch("/api/listing"));
// The cover is drawn anew before every sending, so the page shows a new one too: the file may be older than the layers in the editor.
async function freshCover(){
  if((await answerOf(fetch("/api/listing/log"))).running)return "";
  return answerOf(fetch("/api/cover/build",{method:"POST"})).then(()=>"",error=>"Обложка здесь может быть старой, собрать её не удалось: "+error.message);
}
const ready=()=>!!page&&!page.trouble[mode]&&(mode==="page"||!!changes.value.trim()&&!!game.value.trim());
function tools(){
  check.disabled=busy||!ready();send.disabled=busy||!ticket;
  by("listingClose").disabled=changes.disabled=game.disabled=busy;
  for(const one of modes)one.disabled=busy;
}
const say=(text,bad)=>{note.textContent=text;note.classList.toggle("bad",!!bad)};
export const listingOpen=()=>!box.hidden;
export function closeListing(){if(!busy){box.hidden=true;sure.hidden=true}}
// Another choice or another word needs a new check.
function fresh(){
  ticket="";sure.hidden=true;
  for(const one of modes)one.checked=one.value===mode;
  by("listingRelease").hidden=mode!=="release";
  const trouble=page.trouble[mode];
  say(trouble||[unsaved()?"Есть несохранённые правки, они не уйдут.":"",page.note].filter(Boolean).join(" ")
    ||(mode==="page"?"Сначала проверка, она ничего не отправляет."
      :changes.value.trim()?"Сначала проверка: сборка и все тесты, это около минуты. Она ничего не отправляет.":"Напишите, что нового: этот текст увидят игроки."),!!trouble);
  tools();paint();
}
async function show(){
  page=null;ticket="";shot=0;view.innerHTML="";view.scrollTop=0;log.hidden=true;sure.hidden=true;box.hidden=false;say("Собираю обложку и смотрю, что готово…");tools();
  try{
    const old=await freshCover();
    page=await look();
    if(old)page.note=[old,page.note].filter(Boolean).join(" ");
    by("listingReleaseName").textContent=page.id?`Новая версия мода: ${page.version}`:`Первая публикация мода: ${page.version}`;
    changes.placeholder=`${page.version}: What is new in this version.`;
    // The draft belongs to one version: the words of the last release must not go out with the next one.
    try{const kept=JSON.parse(localStorage.getItem(DRAFT));changes.value=kept?.version===page.version?kept.text:""}catch{changes.value=""}
    game.value=page.gameVersion;
    mode=page.trouble.page&&!page.trouble.release?"release":"page";
    fresh();
  }catch(error){say(error.message,true);tools()}
}
const putLog=text=>{if(!text)return;log.textContent=text;log.hidden=false;log.scrollTop=log.scrollHeight};
async function work(go){
  const release=mode==="release";
  busy=true;sure.hidden=true;log.hidden=true;tools();
  say(release?(go?"Собираю, проверяю ещё раз и отправляю новую версию. Не закрывайте окно сервера…":"Собираю мод и запускаю тесты…")
    :go?"Отправляю страницу в Paradox Mods. Не закрывайте окно сервера…":"Проверяю и собираю иконку…");
  const watch=setInterval(async()=>{try{const now=await answerOf(fetch("/api/listing/log"));if(busy&&now.running)putLog(now.log)}catch{}},1000);
  try{
    const result=await answerOf(fetch("/api/listing",{method:"POST",headers:{"content-type":"application/json"},body:JSON.stringify({send:go,ticket,mode,changelog:changes.value,gameVersion:game.value})}));
    putLog(result.log);
    // The icon is new, and after a sending there is nothing left to change.
    try{page=await look();paint()}catch{}
    ticket=result.ticket;
    const done=!release?"Страница мода обновлена":page.id?`Версия ${page.version} опубликована`:"Мод опубликован";
    if(!result.ok)say(go?"Отправка не удалась, причина внизу в журнале. Посмотрите страницу мода, прежде чем повторять.":"Проверка не прошла, причина внизу в журнале.",true);
    else if(!go&&!ticket)say("Пока шла проверка, файлы изменились. Проверьте ещё раз.",true);
    else say(go?done+(page.id?". Проверьте на сайте.":". Впишите номер мода из журнала в ModId в Properties/PublishConfiguration.xml."):"Всё готово. Ничего ещё не отправлено.");
    if(go&&result.ok)status(done);
  }catch(error){ticket="";say(error.message,true)}
  clearInterval(watch);
  busy=false;tools();
}
by("listingBtn").onclick=show;
by("listingClose").onclick=closeListing;
for(const one of modes)one.onchange=()=>{mode=one.value;if(page)fresh()};
tabs.onclick=event=>{const one=event.target.closest("[data-view]");if(one&&page){shown=one.dataset.view;view.scrollTop=0;paint()}};
view.onclick=event=>{const one=event.target.closest("[data-shot]");if(one){shot=Number(one.dataset.shot);paint()}};
// Back from another window: the description may have been edited there.
window.addEventListener("focus",async()=>{
  if(box.hidden||busy||!page)return;
  const now=await look().catch(()=>null);
  if(!now||busy||box.hidden||JSON.stringify(now)===JSON.stringify(page))return;
  page=now;fresh();
});
changes.oninput=()=>{if(!page)return;localStorage.setItem(DRAFT,JSON.stringify({version:page.version,text:changes.value}));fresh()};
game.oninput=()=>{if(page)fresh()};
check.onclick=()=>work(false);
send.onclick=()=>{
  by("listingAsk").textContent=mode==="page"?"Отправить на публичную страницу мода? Все прежние картинки и описание на ней заменятся."
    :page.id?`Выпустить версию ${page.version} для всех игроков? Вместе с модом заменятся картинки и описание на странице.`
    :`Опубликовать мод впервые? На сайте появится новая страница мода, версия ${page.version}.`;
  sure.hidden=false;
};
by("listingNo").onclick=()=>{sure.hidden=true};
by("listingYes").onclick=()=>work(true);

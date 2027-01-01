// The page of the mod before it is sent: as it will look, its words as they are, and what differs from the last sending.
import {safe} from "./dom.js";

// The little of Markdown that Paradox Mods shows: headings, lists, bold, italic, code and links.
const inline=text=>safe(text).split(/(`[^`]+`|\[[^\]]+\]\(https?:\/\/[^\s)]+\)|https?:\/\/[^\s<]*[^\s<.,;:!?)])/).map((part,i)=>{
  if(i%2===0)return part.replace(/\*\*(.+?)\*\*/g,"<b>$1</b>").replace(/(^|[^*\w])\*([^*\s][^*]*)\*(?![*\w])/g,"$1<i>$2</i>");
  if(part[0]==="`")return `<code>${part.slice(1,-1)}</code>`;
  const named=/^\[([^\]]+)\]\((.+)\)$/.exec(part);
  return `<a href="${named?named[2]:part}" target="_blank" rel="noopener noreferrer">${named?named[1]:part}</a>`;
}).join("");
export function markdown(text){
  const out=[];let list="",lines=[];
  const shut=()=>{
    if(lines.length)out.push(list?`<${list}>${lines.map(line=>`<li>${line}</li>`).join("")}</${list}>`:`<p>${lines.join("<br>")}</p>`);
    lines=[];list="";
  };
  for(const raw of text.split("\n")){
    const line=raw.trim(),head=/^(#{1,6})\s+(.+)/.exec(line),point=/^(?:([-*+])|\d+[.)])\s+(.+)/.exec(line);
    if(!line){shut();continue}
    if(head){shut();out.push(`<h4>${inline(head[2])}</h4>`);continue}
    const kind=point?(point[1]?"ul":"ol"):"";
    if(kind!==list)shut();
    list=kind;
    lines.push(inline(point?point[2]:line));
  }
  shut();
  return out.join("");
}
const names={github:"GitHub",kofi:"Ko-fi",discord:"Discord",youtube:"YouTube",patreon:"Patreon",paypal:"PayPal",buymeacoffee:"Buy Me a Coffee"};
const linkName=one=>names[one.type]||one.type;
// What happened to the card number i since the last sending.
function fate(page,i){
  const was=page.sent?.shots;
  if(!was||was[i]===page.shots[i].hash)return "";
  return was.includes(page.shots[i].hash)?"переставлена":i<was.length?"заменена":"новая";
}
const badge=text=>text?`<em class="badge">${text}</em>`:"";
export function pageView(page,words,chosen){
  const main=page.shots[chosen]||page.shots[0];
  return `<div class="pagehead"><img src="/images/PierBuilder-logo-version.png?${page.icon}" alt="Иконка мода">
      <div><h3>${safe(page.title)}</h3><p>${safe(page.short)}</p>
      <div class="pagetags">${page.tags.map(tag=>`<span>${safe(tag)}</span>`).join("")}<small>Версия ${safe(page.version)} · игра ${safe(words.game)}</small></div></div></div>
    <div class="pagecols"><div class="pagewords">
    <h4>Описание</h4>
    <div class="pagetext">${markdown(page.long)}</div>
    <h4>Что нового в ${safe(page.version)}</h4>
    <div class="pagetext">${words.changes.trim()?markdown(words.changes):'<p class="empty">Ещё не написано</p>'}</div>
    <h4>Ссылки</h4>
    <div class="pagelinks">${page.links.map(one=>`<a href="${safe(one.url)}" target="_blank" rel="noopener noreferrer">${safe(linkName(one))}</a>`).join("")}</div></div>
    <div class="pagepictures">${main?`<img class="pagemain" src="${safe(main.url)}" alt="">`:""}
    <div class="pageshots">${page.shots.map((one,i)=>`<button data-shot="${i}" class="${one===main?"on":""}" title="${safe(one.name)}"><img src="${safe(one.url)}" alt="${safe(one.name)}">${badge(fate(page,i))}</button>`).join("")}</div></div></div>`;
}
export function textView(page,words){
  const part=(name,text)=>`<label>${name}<small>${text.length} знаков</small></label><pre>${safe(text)||" "}</pre>`;
  return part("Название",page.title)+part("Короткое описание",page.short)+part("Полное описание",page.long)+part("Что нового",words.changes.trim())
    +part("Теги",page.tags.join(", "))+part("Ссылки",page.links.map(one=>linkName(one)+": "+one.url).join("\n"));
}
// Lines of both texts: [" " the same | "-" gone | "+" new, line].
export function compare(before,after){
  const a=before.split("\n"),b=after.split("\n"),best=Array.from({length:a.length+1},()=>new Array(b.length+1).fill(0)),out=[];
  for(let i=a.length-1;i>=0;i--)for(let k=b.length-1;k>=0;k--)best[i][k]=a[i]===b[k]?best[i+1][k+1]+1:Math.max(best[i+1][k],best[i][k+1]);
  let i=0,k=0;
  while(i<a.length||k<b.length){
    if(i<a.length&&k<b.length&&a[i]===b[k]){out.push([" ",a[i]]);i++;k++}
    else if(i<a.length&&(k===b.length||best[i+1][k]>=best[i][k+1]))out.push(["-",a[i++]]);
    else out.push(["+",b[k++]]);
  }
  return out;
}
const links=list=>list.map(one=>linkName(one)+": "+one.url).join("\n");
// Everything that differs: {name, before, after} for words, {name, note} for pictures.
export function changesOf(page,words){
  const was=page.sent;
  if(!was)return null;
  const out=[],text=(name,before,after)=>{if(before!==after)out.push({name,before,after})};
  text("Версия мода",was.version,page.version);
  text("Версия игры",was.gameVersion,words.game.trim());
  text("Название",was.title,page.title);
  text("Короткое описание",was.short,page.short);
  text("Полное описание",was.long,page.long);
  text("Что нового",was.changelog.trim(),words.changes.trim());
  text("Теги",was.tags.join(", "),page.tags.join(", "));
  text("Ссылки",links(was.links),links(page.links));
  if(was.icon!==page.icon)out.push({name:"Иконка мода",note:"новая картинка"});
  page.shots.forEach((one,i)=>{const note=fate(page,i);if(note)out.push({name:one.name,note,url:one.url})});
  if(was.shots.length>page.shots.length)out.push({name:"Карточек меньше",note:`было ${was.shots.length}, станет ${page.shots.length}`});
  return out;
}
export function changesView(page,list){
  if(!list)return '<p class="empty">Сравнить не с чем: прошлая отправка не записана.</p>';
  const day=new Date(page.sent.at).toLocaleDateString("ru-RU");
  if(!list.length)return `<p class="empty">Всё так же, как в прошлой отправке от ${day}.</p>`;
  const lines=one=>compare(one.before,one.after).map(([sign,line],i,all)=>{
    // Far from any change the lines are left out.
    if(sign===" "&&!all.slice(Math.max(0,i-1),i+2).some(near=>near[0]!==" "))return "";
    return `<div class="${sign==="+"?"added":sign==="-"?"gone":""}">${sign} ${safe(line)||" "}</div>`;
  }).join("");
  return `<p class="empty">По сравнению с прошлой отправкой от ${day}. Правки, сделанные прямо на сайте, здесь не видны.</p>`
    +list.map(one=>`<label>${safe(one.name)}</label>`+(one.note?`<div class="picturechange">${one.url?`<img src="${safe(one.url)}" alt="">`:""}${safe(one.note)}</div>`:`<div class="linediff">${lines(one)}</div>`)).join("");
}

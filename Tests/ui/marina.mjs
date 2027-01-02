// The marina: boats, berths, sides and sizes.
import assert from "node:assert/strict";
import {marinaOf} from "../../UI/panel/marinadata.mjs";
import {game,slots,resetPanel,rewind,check,buttons,openTab} from "./rig.mjs";
import {samples,flat,seek,show,press} from "./marinakit.mjs";

// An ordinary pier knows nothing about marinas, whatever stands in the field.
const bare=JSON.stringify(show(undefined,false)),bareCompact=JSON.stringify(show(undefined,true));
for(const broken of [null,0,"x",[],{},{selected:null},{selected:1}]){
 assert.equal(JSON.stringify(show(broken,false)),bare,"no marina on an ordinary pier");
 assert.equal(JSON.stringify(show(broken,true)),bareCompact,"no marina in the compact view");
}
assert.ok(!bare.includes("Марина")&&!bareCompact.includes("marina"));
// Half a state does not take the panel down.
for(const half of [{selected:"a"},{selected:"a",on:true},{selected:"a",on:true,boats:[null,{},{key:"k"}],sizes:"?",notes:[{id:"new",count:1},null],blocked:[{id:"new",count:2}],interval:"3",fill:null,side:"up"}])
 for(const compact of [false,true])assert.ok(buttons(show(half,compact)).some(b=>b.props.title==="Суда у пирса"));
let seen=0;
for(const [name,m] of Object.entries(samples))for(const compact of [false,true]){
 const tree=show(m,compact),words=flat(tree),to="marina:@"+m.selected+":";check(tree);seen++;
 assert.ok(!/undefined|NaN|\[object/.test(words),name+" "+words);
 assert.deepEqual(press(tree,"Суда у пирса"),[to+"on"]);
 assert.ok(!buttons(tree).some(b=>/^Понтон \d/.test(b.props.title||"")),name+" the pontoon is chosen among the contours alone");
 if(!m.on){assert.ok(words.includes("Пирс без судов")&&!words.includes("Заполненность")&&!words.includes("мест")||compact&&words.includes("Пирс без судов"),name);continue}
 // The three counts stand apart.
 assert.deepEqual(seek(tree,n=>n.props?.className==="pb-berth").map(flat),compact?[]:[m.capacity+" мест",m.filled+" заполнено",m.visible+" видно"],name+" counts stand in the detailed view alone");
 // A contour takes boats along all of its edges, so it has no sides to choose from.
 const modes=m.around?[]:[["side:left","Слева"],["side:both","Обе"],["side:right","Справа"]];
 assert.equal(buttons(tree).some(b=>/^(Слева|Обе|Справа)/.test(b.props.title||"")),!m.around,name+" sides");
 for(const [command,title] of [...modes,["lie:end","Торцом"],["lie:along","Вдоль"],["random","Случайный выбор"]])
  assert.deepEqual(press(tree,title),[to+command]);
 const active=title=>buttons(tree).find(b=>String(b.props.title||"").startsWith(title)).props.className.includes("pb5-active");
 assert.deepEqual([active("Торцом"),active("Вдоль")],[!m.alongside,m.alongside]);
 if(!m.around)assert.deepEqual([active("Слева"),active("Обе"),active("Справа"),active("Торцом"),active("Вдоль")],[m.side==="left",m.side==="both",m.side==="right",!m.alongside,m.alongside],name+" modes");
 for(const [id,title] of [["small","Малые"],["medium","Средние"],["large","Крупные"]]){
  const size=m.sizes.find(x=>x.id===id);
  assert.deepEqual(press(tree,title),[],name+" "+title+" only filters");
  const shown=()=>buttons(slots.Game()).filter(b=>/^pb-boat( |$)/.test(String(b.props.className))).length;
  assert.equal(shown(),size.count||m.boats.length,name+" "+title+" cards");
  if(size.count){press(slots.Game(),title);assert.equal(shown(),m.boats.length,name+" "+title+" a second click shows all")}
  const tick=buttons(tree).find(b=>/^(Выбрать все|Снять выбор) · /.test(b.props.title||"")&&b.props.title.includes(title)),before=game.events.length;
  tick.props.onClick();
  assert.deepEqual(game.events.slice(before),size.count?[to+"size:"+id]:[],name+" "+title+" the box picks the size");
  assert.equal(tick.props.title.startsWith("Снять"),size.count>0&&size.picked===size.count,name+" "+title+" box");
  const button=buttons(tree).find(b=>String(b.props.title||"").startsWith(title));
  assert.equal(flat(button).trim()==="",compact,name+" "+title+" is a picture in the compact view");
 }
 const random=buttons(tree).find(b=>b.props.title==="Случайный выбор судов");
 assert.equal(flat(random).trim()==="",compact,name+" the random choice is a picture and a switch in the compact view");
 assert.equal(seek(tree,n=>n.props?.className==="pb-compactrow pb-marinalevels"&&(n.children||[]).includes(random)).length,compact?1:0,name+" it shares the row with the fill and the interval");
 assert.equal(seek(tree,n=>String(n.props?.className||"").startsWith("pb-marinarow")).length,compact?1:2,name+" the compact view keeps sides, lie and sizes in one row");
 const cards=buttons(tree).filter(b=>String(b.props.className).startsWith("pb-boat"));
 assert.equal(cards.length,m.boats.length,name+" cards");
 [...m.boats].sort((a,b)=>a.length-b.length).forEach((boat,i)=>{
  assert.equal(cards[i].props.className.includes("pb-boaton"),boat.picked);
  // The compact card is a picture alone, so its state stands in the hint.
  const told=compact?cards[i].props.title:flat(cards[i]);
  assert.equal(told.includes("нет в игре"),boat.state==="missing");
  assert.equal(told.includes("размеры изменились"),boat.state==="changed");
  if(compact){
   assert.equal(flat(cards[i]).trim(),"",name+" compact card has no words");
   assert.equal(cards[i].props.className.includes("pb-boatchanged"),boat.state==="changed");
   assert.ok(cards[i].props.title.startsWith(boat.name));
  }
  assert.equal(cards[i].props.title.includes("осадка неизвестна"),boat.draft<0);
  assert.ok(cards[i].props.title.includes("без миниатюры"),"no thumbnail is told");
  const n=game.events.length;cards[i].props.onClick();assert.deepEqual(game.events.slice(n),[to+"type:"+boat.key]);
 });
 // Every note of the model has its text here, and every closed place its reason.
 assert.equal(seek(tree,n=>String(n.props?.className||"")==="pb-note pb-warning").length,m.notes.length,name+" notes");
 const totals=seek(tree,n=>String(n.props?.className||"").includes(compact?"pb-more":m.boats.length?"pb-folds":"pb-summary"));
 assert.equal(seek(totals[0],n=>n.props?.className==="pb-berth").length,compact?0:3,name+" counts stand under the settings, or with the totals when there are no boats to show");
 if(!compact){
  const fleet=seek(tree,n=>String(n.props?.className||"").includes("pb-fleet"));
  assert.equal(fleet.length,m.boats.length?1:0,name+" the boats have the third column");
  assert.equal(seek(tree,n=>String(n.props?.className||"").includes("pb-summary")).length,m.boats.length?0:1,name+" in place of the totals");
  if(m.boats.length)assert.equal(buttons(fleet[0]).filter(b=>String(b.props.className).startsWith("pb-boat")).length,m.boats.length);
 }
 if(m.blocked.length)assert.equal(words.includes("Закрыто мест "+m.blocked.reduce((sum,b)=>sum+b.count,0)+" из "+m.places),!compact,name+" closed places");
 if(compact){
  assert.match(press(tree,"Заполненность")[0],/^marina:@[ab]:fill:\d+$/);assert.match(press(tree,"Интервал")[0],/^marina:@[ab]:interval:\d+$/);
 }else{
  const slider=field=>seek(tree,n=>n.props?.field===field)[0];
  assert.equal(slider(to+"fill").props.value,m.fill);assert.equal(slider(to+"interval").props.value,m.interval);
 }
}
const words=(name,compact=false)=>flat(show(samples[name],compact));
assert.ok(words("no models").includes("Моделей судов не найдено"));
assert.ok(words("only large").includes("Крупные сами не подставляются"));
assert.ok(words("depth unknown").includes("Глубина под частью мест неизвестна")&&words("depth unknown").includes("глубина неизвестна —"));
assert.ok(words("all gone",true).includes("Их места сохранены"));
// A slider starts from the value of its own pontoon.
const keys=["marina","second marina"].map(name=>seek(show(samples[name],false),n=>String(n.props?.field).endsWith(":fill"))[0].props.key);
assert.notEqual(keys[0],keys[1],"a slider is not shared between pontoons");
// A drag begun on one contour names that contour to its end, whatever has been chosen meanwhile.
{
 const listeners={},was={add:window.addEventListener,remove:window.removeEventListener};
 window.addEventListener=(name,fn)=>{listeners[name]=fn};window.removeEventListener=name=>{delete listeners[name]};
 const fill=tree=>seek(tree,n=>String(n.props?.field).endsWith(":fill"))[0];
 const one=fill(show(samples["marina"],false));
 resetPanel();
 const track=seek(one.tag(one.props),n=>n.props?.className==="pb5-slider")[0];
 let n=game.events.length;
 track.props.onMouseDown({button:0,clientX:50,preventDefault(){},stopPropagation(){},currentTarget:{getBoundingClientRect:()=>({left:0,width:100})}});
 assert.deepEqual(game.events.slice(n),["marina:@a:fill:50"]);
 const other=fill(show(samples["second marina"],false));
 assert.equal(other.props.field,"marina:@b:fill");assert.notEqual(other.props.key,one.props.key,"the slider of another contour is another slider");
 n=game.events.length;listeners.mousemove({clientX:80});listeners.mouseup({type:"mouseup",clientX:90});
 assert.deepEqual(game.events.slice(n),["marina:@a:fill:80","marina:@a:fill:90"],"a late drag does not name the new contour");
 Object.assign(window,{addEventListener:was.add,removeEventListener:was.remove});
 // A double click goes back to the usual value.
 resetPanel();n=game.events.length;seek(other.tag(other.props),x=>x.props?.className==="pb5-slider")[0].props.onDoubleClick();
 assert.deepEqual(game.events.slice(n),["marina:@b:fill:75"]);
 // Any id gets through the colons of a command. Tests/Program.cs reads the same line.
 for(const compact of [false,true])assert.deepEqual(press(show({...samples["marina"],selected:"порт:1 %/@"},compact),"Суда у пирса"),["marina:@%D0%BF%D0%BE%D1%80%D1%82%3A1%20%25%2F%40:on"]);
}
// A thumbnail that does not load gives way to the glyph.
const [card]=seek(show({...samples["marina"],boats:[{...samples["marina"].boats[0],icon:"coui://thumb"}]},false),n=>n.props?.src==="coui://thumb");
resetPanel();const pic=card.tag(card.props);assert.equal(pic.props.src,"coui://thumb");
pic.props.onError();rewind();assert.ok(card.tag(card.props).props.src.endsWith("/boat.svg"));
// The compact view keeps the marina whole in the third column. The detailed one has its counts in the totals.
const columnsOf=compact=>seek(show(samples["marina"],compact),n=>String(n.props?.className||"").startsWith("pb-column"));
assert.match(flat(columnsOf(true)[2]),/Марина.*75 %.*3 м/s);
assert.ok(!flat(columnsOf(true)[1]).includes("Марина"));
assert.ok(seek(show(samples["marina"],true),n=>(n.children||[]).some(c=>c?.props?.className==="pb-heading"&&flat(c).includes("Марина"))&&(n.children||[]).some(c=>c?.props?.className==="pb-headswitch"&&flat(c).includes("Суда у пирса"))).length,"the compact heading and its switch share a line");
const bodies=columnsOf(false);
assert.match(flat(bodies.find(n=>n.props.className.includes("pb-deck"))),/Марина.*Случайный выбор судов/s);
assert.ok(bodies.at(-1).props.className.includes("pb-fleet"));
// The boats stand over any window. The other tabs have their totals back.
openTab("Настил и контур");openTab("Марина");game.state.textureEdit=2;game.state.textureSide="deck";
assert.ok(JSON.stringify(slots.Game()).includes("pb-fleet")&&!JSON.stringify(slots.Game()).includes("pb-texturewin"));
delete game.state.textureEdit;delete game.state.textureSide;openTab("Настил и контур");
const totalsOnly=flat(seek(slots.Game(),n=>String(n.props?.className||"").startsWith("pb-column")).find(n=>n.props.className.includes("pb-summary")));
assert.ok(totalsOnly.includes("Места у пирса")&&!totalsOnly.includes("Суда у пирса")&&!totalsOnly.includes("Случайный выбор судов"));
// The accordion opens one part, the marina included.
show(samples["marina"],false);openTab("Настил и контур");assert.ok(!flat(slots.Game()).includes("Торцом"));
resetPanel();
console.log("PASS marina settings: "+seen+" views of the shared states, both panels, empty states, ordinary piers untouched");

// Ready titles with a line under them, one pair for every feature of the mod. A click puts that pair on the canvas as one layer.
// The words are for the store page, so they are English. The Russian title and line, the first and the last of each, are only for the list here.
import {W,H,card,setSelection} from "./state.js";
import {safe,status} from "./dom.js";
import {pair} from "./items.js";
import {draw} from "./view.js";
import {remember} from "./layers.js";

// What the last published version does not have yet. It stands first and is open from the start. After the version is out, move these to their groups below.
const fresh=["Новое",[
    ["Закладки в панели","Every setting in its tab","Clear icons, one open tab, and a set of its own for piers and pontoons.","Понятные значки, открыта одна закладка, у пирса и понтона свой набор."],
    ["Все суда сразу","All your boats at a glance","Open the marina and pick from every model side by side.","Откройте марину и выбирайте: все модели рядом."],
    ["План шезлонгов","Plan your sun loungers","Open the furniture tab and see the layout change as you set it.","Откройте «Мебель»: план расстановки меняется вместе с настройками."],
    ["Компактная панель","Small panel, all the settings","Switches and sizes share a line, so more of the city stays in view.","Переключатели и размеры в одной строке, города видно больше."],
    ["Трап на петлях","A gangway on hinges","It moves with the pontoon as the water rises, falls and rocks.","Трап движется вместе с понтоном, когда вода поднимается, опускается и качает."],
    ["Цвета понтона","Paint your pontoon","Pick colours for mooring posts, guide piles and gangway railings.","Выберите цвет швартовых стоек, направляющих свай и перил трапа."],
    ["Качание судов","Boats that rock on the waves","Set how fast and how far they move, for all piers at once.","Скорость и размах качания, сразу для всех пирсов."],
    ["Качание понтонов","Calm or choppy water","Set how high your pontoons ride the waves, or keep them still.","Задайте высоту качания понтонов или остановите их."],
    ["Скамейки на другой стороне","Choose the side for benches","On a narrow walkway one click moves them across.","На узкой дорожке один клик переносит их на другую сторону."],
    ["Пандус в дорожке","Ramps that fit the walkway","No leftover strip of deck and no second railing beside the cut.","Рядом с вырезом нет лишней полоски настила и вторых перил."],
    ["Вход двигается мышью","Slide an entrance into place","Drag it along the edge, stairs and all.","Потяните вход вдоль края вместе со ступенями."],
    ["Почему нет перехода","See why stairs do not fit","The panel tells you the reason right at the entrance.","Панель называет причину прямо у входа."],
    ["Своя ширина прохода","A passage for every deck","Each section, walkway and pontoon keeps its own width.","У каждого контура, дорожки и понтона своя ширина прохода."],
    ["Отмена правой кнопкой","Step back with a right click","The last point first, then the walkway, then the selection.","Сначала последняя точка, затем дорожка, затем выбор."]
]];
const topics=[
  fresh,
  ["Строительство",[
    ["Пирс любой формы","Draw a pier of any shape","Place the points, close the outline and the deck is there.","Поставьте точки, замкните контур, и настил готов."],
    ["Дорожка","Walkways in a few clicks","Draw a line and set its width, from 1 to 14 metres.","Проведите линию и задайте ширину от 1 до 14 метров."],
    ["Правка дорожки","Bend a walkway","Drag a corner: the whole turn follows and the width stays.","Потяните за угол: сдвинется весь поворот, ширина останется."],
    ["Привязки","Snap to what is already there","Roads, buildings, zones, right angles and 45° guide lines.","Дороги, здания, зоны, прямые углы и направляющие 45°."],
    ["Несколько контуров","Build it section by section","Join as many decks as you need into one pier.","Соедините сколько угодно настилов в один пирс."],
    ["Разная высота","Decks on different levels","Set the height of every section to the centimetre.","Высота каждой части задаётся с точностью до сантиметра."],
    ["Правка точек","Change it at any time","Move the points of a finished pier or add new ones.","Двигайте точки готового пирса и добавляйте новые."],
    ["Черновик не теряется","Your work is never lost","Close the menu, open it again and carry on.","Закройте меню, откройте снова и продолжайте."]
  ]],
  ["Входы",[
    ["Ступени у входов","Stairs for every entrance","The steps build themselves, down to a path, the ground or the next deck.","Ступени строятся сами: к тропе, к земле или к соседнему настилу."],
    ["Ступени, пандус, лестница","Pick stairs, a ramp or a ladder","Each entrance keeps its own width and transition.","У каждого входа своя ширина и свой переход."],
    ["Мостик","Bridge the gap","An entrance reaches the next section over up to 12 metres of water.","Вход дотянется до соседней части через воду, до 12 метров."],
    ["Трап к понтону","A gangway to the water","A sloped gangway links the pontoon to the pier or the shore.","Наклонный трап связывает понтон с пирсом или берегом."]
  ]],
  ["Понтоны и марина",[
    ["Понтоны","Pontoons, easy to build","Draw a floating walkway and set its length and width.","Нарисуйте плавучую дорожку, задайте длину и ширину."],
    ["Понтон на воде","Floats with the water","The deck follows the water level and rocks gently on the waves.","Настил держится уровня воды и слегка качается на волнах."],
    ["Сваи и швартовка","Ready for mooring","Guide piles, mooring posts and cleats along the edge.","Направляющие сваи, швартовые стойки и кнехты вдоль края."],
    ["Марина","Fill your marina","Choose the boats, how they moor, and which berths stay free.","Выберите суда, как они стоят и какие места свободны."],
    ["Выбор судов","Small, medium or large","Pick boats by size or let the marina mix them for you.","Выбирайте суда по размеру или доверьте выбор марине."],
    ["Свободные места","Keep a berth free","Click a place on the water to close it, click again to open it.","Клик по месту на воде закрывает его, ещё один открывает."],
    ["Пакеты судов","Works with your boat packs","Boats from your asset packs appear in the list by themselves.","Суда из ваших пакетов сами появляются в списке."]
  ]],
  ["Вид",[
    ["Пресеты и дерево","Presets, wood and texture","Pick a look, then set the grain, knots and color of the boards.","Выберите вид, затем настройте волокно, сучки и цвет досок."],
    ["Свои пресеты","Save your own look","Keep your settings as a preset and use them on the next pier.","Сохраните настройки пресетом для следующего пирса."],
    ["Генератор текстур","Make your own wood","Grain, knots, noise, waves and sharpness, with a live preview.","Волокно, сучки, шум, волна и чёткость, результат виден сразу."],
    ["Цвета досок","Up to three board colors","Mix the woods, set the tone and shuffle the shades.","Смешайте породы, задайте тон и перемешайте оттенки."],
    ["Промежутки между досками","Mind the gap between boards","Lay them tight or let the water show through, from 1 to 10 cm.","Уложите доски плотно или оставьте просвет, от 1 до 10 см."],
    ["Длина досок","Boards with real lengths","Set the longest and the shortest board, the gap at the ends and how much they vary.","Задайте самую длинную и самую короткую доску, щель у торцов и разброс длины."],
    ["Доски по поворотам","Boards follow the turns","The planks turn with the walkway, with a neat wedge at each corner.","Доски поворачивают вместе с дорожкой, на углах ровный клин."],
    ["Опоры","Piles and braces","Set their spacing, thickness and height, with a texture of their own.","Шаг, толщина и высота опор, и своя текстура."],
    ["Перила","Railings your way","Combine a middle rail, balusters, V and X braces, or use game fences.","Средняя перекладина, балясины, V и X или ограждения из игры."]
  ]],
  ["Люди и парк",[
    ["Пирс для людей","A pier for people","Sun loungers, parasols, benches and a working park.","Шезлонги, зонты, скамейки и работающий парк."],
    ["Шезлонги","Arrange the sun loungers","Set the rows, spacing and angle, in lines or staggered.","Ряды, расстояние и угол, линией или в шахматном порядке."],
    ["Парк","Turn a pier into a park","Tourism, leisure, wellbeing, coverage and capacity, all adjustable.","Туризм, отдых, благополучие, охват и вместимость, всё настраивается."],
    ["Пешеходы","Made for walking","Every deck gets a walking area linked to nearby paths.","У каждого настила есть пешеходная зона, связанная с тропами рядом."],
    ["Маршруты","See who comes here","Show the routes of the people heading for your pier.","Показывает маршруты людей, которые идут на ваш пирс."]
  ]],
  ["Панель",[
    ["Два вида панели","Detailed or compact","Sliders for precision or a small panel of quick buttons.","Ползунки для точности или маленькая панель с кнопками."],
    ["Карточка пирса","Everything about your pier","Rename it, check its figures and edit it from one card.","Название, показатели и правка пирса в одной карточке."],
    ["Языки","In English and Russian","The panel follows the language of the game.","Панель говорит на языке игры."]
  ]]
];
const flat=topics.flatMap(([,list])=>list);
const box=document.getElementById("topics");
document.getElementById("topicCount").textContent=flat.length;
let number=0;
// The groups share a name, so the browser keeps only one of them open.
box.innerHTML=topics.map(([group,list],at)=>`<details class="topicgroup" name="topics" id="topics${at?at-1:"New"}"${at===1?" open":""}><summary>${group} <span class="count">${list.length}</span></summary>`+list.map(([name,title,line,about])=>`<button data-topic="${number++}" title="На карточке: ${safe(title)}. ${safe(line)}"><strong>${safe(name)}</strong><span>${safe(about)}</span></button>`).join("")+"</details>").join("");
const groups=[...box.querySelectorAll("details")];
groups.forEach(remember);
// Whatever was open the last time, the new ones are in sight at once.
groups[0].open=true;
// The group closed above moves the opened one up, maybe out of sight.
box.addEventListener("click",event=>{
  const head=event.target.closest("summary");
  if(head)setTimeout(()=>head.scrollIntoView({block:"nearest"}),0);
});

// The usual places for a pair: the top left, the top of the right half, then the lower half. After those each one is a little lower.
const places=[[56,36],[988,36],[56,576],[988,576]];
function placeFor(items){
  const taken=([x,y])=>items.some(one=>(one.kind==="text"||one.kind==="pair")&&!one.hidden&&one.x<x+420&&one.x+Math.min(one.w,420)>x&&one.y<y+104&&one.y+one.h>y);
  if(card().cover){
    for(let y=36;y<H-104;y+=120)if(!taken([56,y]))return [56,y];
    return [56,36];
  }
  const free=places.find(place=>!taken(place));
  if(free)return free;
  const [x,y]=places[0];
  for(let step=1;step<20;step++)if(!taken([x+step*24,y+step*48]))return [x+step*24,y+step*48];
  return [x,y];
}
const ruler=document.createElement("canvas").getContext("2d");
function wide(text,weight,size,font){
  ruler.font=`${weight} ${size}px "${font}",sans-serif`;
  return Math.ceil(ruler.measureText(text).width)+8;
}
box.onclick=event=>{
  const button=event.target.closest("[data-topic]");
  if(!button)return;
  const [,title,line]=flat[button.dataset.topic],[x,y]=placeFor(card().items);
  const entry=pair(title,line,y);
  entry.x=x;
  entry.w=Math.max(wide(title,entry.weight,entry.size,entry.font),wide(line,entry.lineWeight,entry.lineSize,entry.font));
  card().items.push(entry);
  setSelection([entry.id]);
  draw();status("Вставлено: "+title);
};

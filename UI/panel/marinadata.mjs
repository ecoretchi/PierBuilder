// What the game tells about the marina.
export const boatSizes=[["small","Малые","до 9 м","boatSmall"],["medium","Средние","9–18 м","boat"],["large","Крупные","от 18 м","boatLarge"]];
export const moorSides=[["left","Слева","moorLeft"],["both","Обе стороны","moorBoth"],["right","Справа","moorRight"]];
export const berthBlocks={deck:"занято настилом",passage:"нужно проходу",boat:"занято другим судном",land:"суша",shallow:"мелко",unknownDepth:"глубина неизвестна",unknownDraft:"осадка неизвестна"};
export const marinaNotes={
 noModels:()=>"Моделей судов не найдено. Пирс останется без судов. Проверьте, включён ли пакет с судами.",
 onlyLarge:()=>"Малых и средних судов нет. Крупные сами не подставляются: включите их, если они подходят.",
 noTypes:()=>"Выберите хотя бы одно судно. Пока пирс останется без судов.",
 missing:n=>"Недоступных моделей: "+n+". Их места сохранены, суда вернутся вместе с пакетом.",
 changed:n=>"Изменились размеры моделей: "+n+". Нажмите на карточку, чтобы пересчитать места.",
 unknownDraft:n=>"Осадка неизвестна у моделей: "+n+". Такие суда не ставятся.",
 noRoom:()=>"Край слишком короткий для выбранных судов.",
 unknownDepth:()=>"Глубина под частью мест неизвестна. Эти места закрыты.",
 allBlocked:()=>"Свободных мест нет."
};
// The other side of MarinaState in src/MarinaPanel.cs. Without a pontoon there is nothing to show.
export const marinaOf=raw=>{
 if(!raw||typeof raw!=="object"||typeof raw.selected!=="string")return null;
 const list=(value,good)=>Array.isArray(value)?value.filter(item=>item&&typeof item==="object"&&good(item)):[];
 const whole=value=>Number.isFinite(value)?Math.max(0,Math.round(value)):0;
 const counted=value=>list(value,item=>typeof item.id==="string"&&item.count>0);
 return {selected:raw.selected,on:!!raw.on,alongside:!!raw.alongside,random:!!raw.random,around:!!raw.around,
  side:moorSides.some(([id])=>id===raw.side)?raw.side:"both",
  interval:Number.isFinite(raw.interval)?raw.interval:3,fill:Math.min(100,whole(raw.fill)),
  swaySpeed:Number.isFinite(raw.swaySpeed)?Math.min(100,whole(raw.swaySpeed)):25,swayAmount:Number.isFinite(raw.swayAmount)?Math.min(100,whole(raw.swayAmount)):50,
  sections:list(raw.sections,item=>typeof item.id==="string"),
  sizes:list(raw.sizes,item=>typeof item.id==="string"),
  // From the shortest to the longest. The order of the game decides which boat gets which place, so it is left alone there.
  boats:list(raw.boats,item=>typeof item.key==="string").sort((a,b)=>(a.length||0)-(b.length||0)||String(a.name||"").localeCompare(String(b.name||""))),
  places:whole(raw.places),capacity:whole(raw.capacity),filled:whole(raw.filled),visible:whole(raw.visible),
  blocked:counted(raw.blocked).filter(item=>berthBlocks[item.id]),notes:counted(raw.notes).filter(item=>marinaNotes[item.id])};
};

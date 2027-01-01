// The question before something is deleted or reset.
import {h} from "./words.mjs";
import {hover,div,btn} from "./parts.mjs";
export function confirmWindow(p){
 const {t,closed,edit}=p;
 return t.confirmReset?h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title","Сбросить настройки?"),
   div("pb-description","Настил, опоры, перила и мебель вернутся к исходным параметрам. Парк, ширина прохода, парковая зона и входы сохранятся."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Сбросить","confirm",false,"reset"))):h("div",{className:"pb-window pb-confirm",...hover},
   div("pb-title",t.deleteContour?"Удалить контур № "+t.deleteContour+"?":closed&&t.name?"Удалить «"+t.name+"»?":closed||edit?"Удалить пирс"+(closed?" № "+t.selected:"")+"?":"Очистить контур?"),
   div("pb-description",t.deleteContour?(edit&&t.contours?.length===1?"Это последний контур. Нарисуйте новый или отмените редактирование.":edit?"Изменение вступит в силу после нажатия «Применить».":"Будет удалён только выбранный контур."):closed||edit?"Настил, опоры, пешеходная зона и вход будут удалены.":"Все точки нового пирса будут удалены."),
   div("pb-footer",btn("Отмена","cancelRemove",true,"back"),btn("Удалить","confirm",false,"trash")));
}

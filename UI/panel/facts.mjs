// Figures that more than one part of the panel shows.
export function factsPart(p){
 const {closed,t,edit,s,money}=p;
 const label=closed?t.name||"Пирс № "+t.selected:edit?"Редактирование пирса":"Новый пирс";
 // Over the land or the water, from the lowest place to the highest. Below zero there is no closed contour yet.
 const lowest=(Number(t.height)||0).toFixed(1),highest=(Number(t.heightTop)||0).toFixed(1);
 const deckHeight=t.height<0?"—":(lowest+(Number(highest)>Number(lowest)?" – "+highest:"")+" м").replace(/\./g,",");
 const total=s.park&&t.price?money(t.unlimited?0:t.due):money(0);
 const monthly=s.park?t.upkeep:0;
 const pointsOn=edit?t.editNodes:t.drawing!==false;
 return {label,deckHeight,total,monthly,pointsOn};
}

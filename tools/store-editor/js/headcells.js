// Where groups of buttons stand in a row of cells. An item is {size,home}: how many cells it takes and where it wants to be.
// Items in the order given, each as near as can be to its home and none over another. All of them must fit between the two ends.
function pack(items,from,to){
  const at=[];
  let edge=to;
  for(let i=items.length-1;i>=0;i--)edge=at[i]=Math.min(items[i].home,edge-items[i].size);
  edge=from;
  for(let i=0;i<items.length;i++){at[i]=Math.max(at[i],edge);edge=at[i]+items[i].size}
  return at;
}
const total=items=>items.reduce((sum,one)=>sum+one.size,0);
const sorted=items=>items.map((one,index)=>({...one,index})).sort((a,b)=>a.home-b.home||a.index-b.index);
const unsorted=(list,at)=>{const places=[];list.forEach((one,i)=>{places[one.index]=at[i]});return places};
export const fits=(columns,items)=>total(items)<=columns;
// A whole row at once: after the window or a group has changed its size.
export function spread(columns,items){
  const list=sorted(items);
  return unsorted(list,pack(list,0,columns));
}
// One group is being moved: it gets the wanted cell or the nearest one that leaves room for the others. Each of them keeps
// its cell if it is free, otherwise it goes to the nearest free one on either side.
export function settle(columns,size,wanted,others){
  const list=sorted(others),cells=Array.from({length:Math.max(0,columns-size+1)},(_,i)=>i);
  for(const own of cells.sort((a,b)=>Math.abs(a-wanted)-Math.abs(b-wanted)||a-b)){
    let best=null;
    for(let cut=list.length;cut>=0;cut--){
      const left=list.slice(0,cut),right=list.slice(cut);
      if(total(left)>own||total(right)>columns-own-size)continue;
      const at=[...pack(left,0,own),...pack(right,own+size,columns)];
      const way=at.reduce((sum,place,i)=>sum+Math.abs(place-list[i].home),0);
      if(!best||way<best.way)best={way,at};
    }
    if(best)return {own,others:unsorted(list,best.at)};
  }
  return null;
}

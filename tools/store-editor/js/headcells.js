// Where two groups stand in a row of cells. The first is the one being moved: it gets the wanted cell or the nearest one that
// leaves room for both. The second keeps its cell if it is free, otherwise it takes the nearest free one on either side.
export function settle(columns,size,wanted,mate,home){
  const near=(list,aim)=>list.sort((a,b)=>Math.abs(a-aim)-Math.abs(b-aim)||a-b);
  const cells=count=>Array.from({length:Math.max(0,columns-count+1)},(_,i)=>i);
  for(const own of near(cells(size),wanted)){
    const free=near(cells(mate).filter(its=>its+mate<=own||its>=own+size),home);
    if(free.length)return [own,free[0]];
  }
  return [0,size];
}

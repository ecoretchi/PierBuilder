using System.Collections.Generic;

namespace PierBuilder
{
    // Which entrances of the contour are chosen. A click takes one, and with the tick in the panel it adds or takes away.
    internal sealed class DoorPick
    {
        readonly List<int> picked=new List<int>();
        // The tick. Off until the player sets it.
        internal bool Many{get;private set;}
        // Without the tick only the first of the chosen ones stays.
        internal void Switch(){Many=!Many;if(!Many&&picked.Count>1)Only(picked[0]);}
        internal bool Has(int index)=>picked.Contains(index);
        internal int Count=>picked.Count;
        internal void Clear()=>picked.Clear();
        internal void Only(int index){picked.Clear();picked.Add(index);}
        internal void Click(int index){
            if(Many){if(!picked.Remove(index))picked.Add(index);}
            else if(picked.Count==1&&picked[0]==index)picked.Clear();
            else Only(index);
        }
        // The entrance is gone, those after it move up.
        internal void Drop(int index){
            picked.Remove(index);
            for(int i=0;i<picked.Count;i++)if(picked[i]>index)picked[i]--;
        }
        internal void Trim(int count)=>picked.RemoveAll(index=>index>=count);
        // A setting named for a chosen entrance goes to all the chosen ones, for any other to that one alone.
        internal List<int> Targets(int index)=>Has(index)?new List<int>(picked):new List<int>{index};
    }
}

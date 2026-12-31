using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Everything drawn or changed but not built yet, as it was when the tool was closed.
    internal sealed class KeptDraft
    {
        internal Style style;
        internal float height,offset,liftBase,pathWidth,openWater;
        internal int active,startedFrom,liftCm;
        internal bool drawing,nodes,path,adding,floats;
        internal List<Part> shapes=new List<Part>();
        internal List<Vector2> points=new List<Vector2>(),axis=new List<Vector2>();
        internal Vector2 start,start2,pathStart,pathStart2;
        internal Part reopened;
    }
    // One draft for the new pier and one for every built pier being changed. Only in memory, until another city is loaded.
    internal sealed class KeptDrafts
    {
        internal const int New=0;
        readonly Dictionary<int,KeptDraft> items=new Dictionary<int,KeptDraft>();
        // The pier the player was busy with last.
        internal int Last {get;private set;}
        internal IEnumerable<KeptDraft> All=>items.Values;
        internal bool Has(int pier)=>items.ContainsKey(pier);
        internal void Put(int pier,KeptDraft draft){items[pier]=draft;Last=pier;}
        // A draft goes back to the editor only once, from there it is kept again.
        internal KeptDraft Take(int pier){
            if(!items.TryGetValue(pier,out var draft))return null;
            Drop(pier);
            return draft;
        }
        internal void Drop(int pier){items.Remove(pier);if(Last==pier)Last=New;}
        internal void Clear(){items.Clear();Last=New;}
    }
}

using System;
using System.Collections.Generic;

namespace PierBuilder
{
    [Serializable]
    internal sealed class WoodPair
    {
        // Stays with the card when it is renamed or others are deleted. Contours name their card by it.
        public string id;
        public int color, color2, color3;
        public bool twoBoards=true, threeBoards;
        public string name;
        public Style style;
    }

    // Which card a contour was made from: an own one by its id, a ready wood, or none.
    internal static class CardPick
    {
        const string Wood="wood:";
        internal const string None="-";
        internal static string Fresh()=>Guid.NewGuid().ToString("N").Substring(0,12);
        internal static string OfWood(int wood)=>Wood+wood;
        internal static string Name(List<WoodPair> styles,int slot,int wood)=>
            styles!=null&&slot>=0&&slot<styles.Count?styles[slot].id:wood>=0?OfWood(wood):None;
        // Cards saved before the ids get theirs. True when the file has to be written again.
        internal static bool Number(List<WoodPair> styles){
            bool changed=false;var seen=new HashSet<string>();
            foreach(var item in styles)
                if(string.IsNullOrEmpty(item.id)||item.id==None||item.id.StartsWith(Wood,StringComparison.Ordinal)||!seen.Add(item.id)){
                    do item.id=Fresh();while(!seen.Add(item.id));
                    changed=true;
                }
            return changed;
        }
        internal static void Find(List<WoodPair> styles,Style style,out int slot,out int wood){
            slot=wood=-1;
            if(!string.IsNullOrEmpty(style.card)){
                if(style.card.StartsWith(Wood,StringComparison.Ordinal)){
                    if(int.TryParse(style.card.Substring(Wood.Length),out int ready)&&ready>=0&&ready<Style.Names.Length)wood=ready;
                    return;
                }
                // A deleted card is not replaced by a lookalike, or its settings would go into that one.
                if(styles!=null)slot=styles.FindIndex(item=>item!=null&&item.id==style.card);
                return;
            }
            // Contours of older saves know only their colors: a card is theirs when no other looks the same.
            int same=0,boards=style.Boards();
            if(boards==1){same++;wood=Math.Max(0,Math.Min(Style.Names.Length-1,style.color));}
            if(styles!=null)for(int i=0;i<styles.Count;i++){
                var item=styles[i];
                if(item==null||(item.threeBoards?3:item.twoBoards?2:1)!=boards||item.color!=style.color)continue;
                if(boards>1&&item.color2!=style.color2||boards>2&&item.color3!=style.color3)continue;
                same++;slot=i;
            }
            if(same>1)slot=wood=-1;
        }
    }
}

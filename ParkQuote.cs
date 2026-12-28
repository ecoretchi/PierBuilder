using System;
using System.Collections.Generic;
using UnityEngine;
namespace PierBuilder
{
    internal readonly struct ParkQuote
    {
        public readonly int price,tier,deckCost,railCost,furnitureCost;
        public readonly float area;
        public int attraction=>tier*10;
        public int upkeep=>tier*120;
        public int leisure=>tier*10+10;
        public ParkQuote(int tier,int price,float area=0,int rail=0,int furniture=0){
            this.tier=tier;this.price=price;this.area=area;railCost=rail;furnitureCost=furniture;deckCost=price-rail-furniture;
        }
        public static ParkQuote Calculate(List<Vector2> points,Style s){
            if(points.Count<3||s.Error(points)!=null)return default;
            var border=s.Border(points);
            float doubleArea=0,perimeter=0;
            for(int i=0;i<border.Count;i++){
                var a=border[i]-border[0];var b=border[(i+1)%border.Count]-border[0];
                doubleArea+=a.x*b.y-a.y*b.x;perimeter+=(b-a).magnitude;
            }
            float area=Math.Abs(doubleArea)/2;
            int tier=(area>=400?3:area>=120?2:1)+(s.seating!=0?1:0);
            int furniture=s.seating==0?0:(int)Math.Floor(perimeter/s.seatSpacing)*(s.seating==1?120:50);
            if(s.seating>=3||(s.seating!=0&&s.randomSeats)){
                furniture=0;
                Furnish.Layout(border,s,(a,b,c,d,e,f)=>{},bench=>furniture+=bench?120:50);
            }
            if(s.seating!=0&&furniture==0)tier--;
            int cost=(int)Math.Ceiling((1000+area*(s.posts?30:22)+perimeter*(s.rail?12:0)
                +furniture)/10)*10;
            int rail=s.rail?(int)Math.Round(perimeter*12):0;
            int chosen=s.attraction==0?tier:Math.Max(1,Math.Min(4,s.attraction/10));
            // Keep the automatic quote unchanged. Adjust only the deck and supports.
            int deck=cost-rail-furniture;
            cost+=10*(int)Math.Round(deck*.015*(chosen-tier),MidpointRounding.AwayFromZero);
            return new ParkQuote(chosen,cost,area,rail,furniture);
        }
        public int Due(ParkQuote previous)=>Math.Max(0,price-previous.price);
    }
}


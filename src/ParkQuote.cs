using System;
using System.Collections.Generic;
using UnityEngine;
namespace PierBuilder
{
    internal readonly struct ParkQuote
    {
        public readonly int price,attraction,leisure,coverage,capacity,upkeep,deckCost,railCost,furnitureCost;
        public readonly int attractionSuggested,leisureSuggested,coverageSuggested,capacitySuggested;
        public readonly int attractionMin,attractionMax,leisureMin,leisureMax,coverageMin,coverageMax,capacityMin,capacityMax;
        public readonly float area,wellbeing,wellbeingSuggested,wellbeingMin,wellbeingMax;
        public int tier=>attraction;
        public ParkQuote(int attraction,int price,float area=0,int rail=0,int furniture=0,
            int leisure=0,float wellbeing=0,int coverage=0,int capacity=0,int upkeep=0,
            int attractionSuggested=0,int leisureSuggested=0,float wellbeingSuggested=0,int coverageSuggested=0,int capacitySuggested=0,
            int attractionMin=1,int attractionMax=1,int leisureMin=1,int leisureMax=1,float wellbeingMin=1,float wellbeingMax=1,
            int coverageMin=250,int coverageMax=250,int capacityMin=100,int capacityMax=100){
            this.attraction=attraction;this.price=price;this.area=area;railCost=rail;furnitureCost=furniture;deckCost=price-rail-furniture;
            this.leisure=leisure;this.wellbeing=wellbeing;this.coverage=coverage;this.capacity=capacity;this.upkeep=upkeep;
            this.attractionSuggested=attractionSuggested;this.leisureSuggested=leisureSuggested;this.wellbeingSuggested=wellbeingSuggested;
            this.coverageSuggested=coverageSuggested;this.capacitySuggested=capacitySuggested;
            this.attractionMin=attractionMin;this.attractionMax=attractionMax;this.leisureMin=leisureMin;this.leisureMax=leisureMax;
            this.wellbeingMin=wellbeingMin;this.wellbeingMax=wellbeingMax;this.coverageMin=coverageMin;this.coverageMax=coverageMax;
            this.capacityMin=capacityMin;this.capacityMax=capacityMax;
        }
        public string GateId=>"PierBuilder_ParkEntrance_v2_a"+attraction+"_l"+leisure+"_r"+coverage+"_c"+capacity+"_m"+Mathf.RoundToInt(wellbeing*2)+"_u"+upkeep;
        public static int MaxAppeal(float area){Band("attraction",area,out _,out double max);return Math.Max(1,(int)Math.Round(max));}
        public static ParkQuote Calculate(Plan plan,Style s){
            plan.Ensure();
            if(plan.parts.Count==1)return Calculate(plan.parts[0].points,plan.parts[0].style??s,plan.parts[0].floats,Rest(plan,0),MarinaSite.Step(plan.parts[0]));
            float area=0;int price=0,rail=0,furniture=0,seats=0;
            for(int i=0;i<plan.parts.Count;i++){
                var part=plan.parts[i];var quote=Calculate(part.points,part.style,part.floats,Rest(plan,i),MarinaSite.Step(part));
                area+=quote.area;price+=quote.price;rail+=quote.railCost;furniture+=quote.furnitureCost;
            }
            if(area<=0)return default;
            price=Math.Max(0,price-1000*(plan.parts.Count-1));
            var park=s??plan.parts[0].style;
            Suggest(area,seats,out int sugA,out int sugL,out float sugW,out int sugR,out int sugC);
            Band("attraction",area,out double a0,out double a1);
            Band("leisure",area,out double l0,out double l1);
            Band("wellbeing",area,out double w0,out double w1);
            Band("coverage",area,out double r0,out double r1);
            Band("capacity",area,out double c0,out double c1);
            int attraction=Pick(park.attraction,sugA,1,100,1);
            int leisure=Pick(park.leisure,sugL,1,300,1);
            float wellbeing=Pick(park.wellbeing,sugW,1,30,.5f);
            int coverage=Pick(park.coverage,sugR,250,20000,50);
            int capacity=Pick(park.capacity,sugC,100,50000,50);
            int upkeep=Upkeep(area,attraction);
            return new ParkQuote(attraction,price,area,rail,furniture,leisure,wellbeing,coverage,capacity,upkeep,
                sugA,sugL,sugW,sugR,sugC,
                Math.Max(1,(int)Math.Round(a0)),Math.Max(1,(int)Math.Round(a1)),
                Math.Max(1,(int)Math.Round(l0)),Math.Max(1,(int)Math.Round(l1)),
                (float)w0,(float)w1,(int)Math.Round(r0),(int)Math.Round(r1),(int)Math.Round(c0),(int)Math.Round(c1));
        }
        // Loungers and umbrellas.
        static int Rest(Plan plan,int part){var rest=Lounge.Of(plan,part,null);return rest==null?0:rest.seats.Count*80+rest.shades.Count*60;}
        // Floats cost as much as piles, whatever the style says about posts.
        public static ParkQuote Calculate(List<Vector2> points,Style s,bool floats=false,int rest=0,float step=0){
            if(points.Count<3||s.Error(points)!=null)return default;
            s.Ensure(points.Count);
            var border=s.Border(points);
            float doubleArea=0,perimeter=0;
            for(int i=0;i<border.Count;i++){
                var a=border[i]-border[0];var b=border[(i+1)%border.Count]-border[0];
                doubleArea+=a.x*b.y-a.y*b.x;perimeter+=(b-a).magnitude;
            }
            float area=Math.Abs(doubleArea)/2;
            int seats=0;
            int furniture=s.seating==0?0:(int)Math.Floor(perimeter/s.seatSpacing)*(s.seating==1?120:50);
            if(s.seating!=0)seats=(int)Math.Floor(perimeter/Math.Max(2.5f,s.seatSpacing));
            if(s.seating>=3||s.seating!=0&&(s.randomSeats||Seating.Stretches(border,s)!=null)){
                furniture=0;seats=0;
                Furnish.Layout(border,s,(a,b,c,d,e,f)=>{},bench=>{furniture+=bench?120:50;seats++;});
            }
            if(floats){furniture=rest;seats=0;}else furniture+=rest;
            // The posts along a pontoon cost far less than rails.
            float edge=floats?s.moorPosts?perimeter/Math.Max(2,step>0?step:s.moorStep)*30:0:s.rail?perimeter*12:0;
            int cost=(int)Math.Ceiling((1000+area*(s.posts||floats?30:22)+edge
                +furniture)/10)*10;
            int rail=(int)Math.Round(edge);
            Suggest(area,seats,out int sugA,out int sugL,out float sugW,out int sugR,out int sugC);
            Band("attraction",area,out double a0,out double a1);
            Band("leisure",area,out double l0,out double l1);
            Band("wellbeing",area,out double w0,out double w1);
            Band("coverage",area,out double r0,out double r1);
            Band("capacity",area,out double c0,out double c1);
            int attraction=Pick(s.attraction,sugA,1,100,1);
            int leisure=Pick(s.leisure,sugL,1,300,1);
            float wellbeing=Pick(s.wellbeing,sugW,1,30,.5f);
            int coverage=Pick(s.coverage,sugR,250,20000,50);
            int capacity=Pick(s.capacity,sugC,100,50000,50);
            int upkeep=Upkeep(area,attraction);
            return new ParkQuote(attraction,cost,area,rail,furniture,leisure,wellbeing,coverage,capacity,upkeep,
                sugA,sugL,sugW,sugR,sugC,
                Math.Max(1,(int)Math.Round(a0)),Math.Max(1,(int)Math.Round(a1)),
                Math.Max(1,(int)Math.Round(l0)),Math.Max(1,(int)Math.Round(l1)),
                (float)w0,(float)w1,(int)Math.Round(r0),(int)Math.Round(r1),(int)Math.Round(c0),(int)Math.Round(c1));
        }
        public int Due(ParkQuote previous)=>Math.Max(0,price-previous.price);
        static int Pick(int chosen,int suggested,int min,int max,int step){
            if(chosen<=0)return suggested;
            return (int)Snap(Math.Max(min,Math.Min(max,chosen)),step);
        }
        static float Pick(float chosen,float suggested,float min,float max,float step){
            if(chosen<=0)return suggested;
            return (float)Snap(Math.Max(min,Math.Min(max,chosen)),step);
        }
        static void Suggest(float area,int seats,out int attraction,out int leisure,out float wellbeing,out int coverage,out int capacity){
            double ha=Math.Max(0,area)/10000.0;
            double seat=Sat(seats/Math.Max(4.0,ha*15.0));
            double quality=.55+.15*seat;
            double size=1.9*Math.Pow(Math.Max(0,area)/1000.0,.85);
            double raw=Math.Max(1,Math.Round(Math.Min(100,size*quality)));
            Band("attraction",area,out double amin,out double amax);
            attraction=(int)Snap(Clamp(raw,amin,amax),1);
            double activity=0;
            Band("leisure",area,out double lmin,out double lmax);
            leisure=(int)Snap(Clamp(Math.Max(1,Math.Round(attraction*(.33+.67*activity))),lmin,lmax),1);
            double small=area>=1000?1:Math.Max(.3,Math.Sqrt(Math.Max(0,area)/1000.0));
            Band("coverage",area,out double rmin,out double rmax);
            coverage=(int)Snap(Clamp(Snap(Math.Min(6000,2200+150*attraction)*small,50),rmin,rmax),50);
            Band("capacity",area,out double cmin,out double cmax);
            capacity=(int)Snap(Clamp(Snap((700+90*attraction)*small,50),cmin,cmax),50);
            double mag=area<200?8:Math.Round(Clamp(9+.28*attraction,8,16)*2)/2;
            Band("wellbeing",area,out double wmin,out double wmax);
            wellbeing=(float)Snap(Clamp(mag,wmin,wmax),.5);
        }
        static int Upkeep(float area,int attraction){
            double scale=area>=1000?1:Math.Max(.2,area/1000.0);
            return (int)Snap((1500+650*attraction)*scale,50);
        }
        static readonly float[][] Parks={
            new float[]{64,1,1,500,200,8,400},new float[]{64,1,1,500,200,8,400},
            new float[]{128,1,1,1000,400,8,600},new float[]{128,1,1,1000,400,8,600},
            new float[]{256,1,1,2000,600,10,1000},new float[]{256,1,1,2000,600,10,1000},
            new float[]{256,1,1,2000,600,10,1000},new float[]{384,1,1,2250,700,10,1500},
            new float[]{256,1,1,2000,600,10,1000},new float[]{384,1,1,2250,700,10,1500},
            new float[]{384,1,1,2250,700,10,1500},new float[]{1024,1,1,2500,800,10,2000},
            new float[]{1024,1,1,2500,800,10,2000},new float[]{768,1,2,3500,800,10,2000},
            new float[]{1600,3,2,3200,1000,10,3000},new float[]{3072,4,2,2000,1000,10,3360},
            new float[]{4096,8,3,2400,1250,12,6750},new float[]{5120,10,3,3000,1600,14,8500},
            new float[]{8192,13,5,3600,1800,12,10000},new float[]{9216,20,7,5000,2500,14,14000},
            new float[]{2304,5,2,4000,1200,10,4000},new float[]{3840,10,3,3000,1600,14,8500},
            new float[]{14400,18,6,4000,2000,15,15000},new float[]{2304,5,2,4000,1200,10,4000},
            new float[]{3072,20,7,5000,2500,14,14000},new float[]{5120,25,9,6000,3000,16,18000},
            new float[]{12288,15,5,4000,2000,14,12500},new float[]{35840,99,66,5000,3500,14,30000},
            new float[]{256,1,1,2000,600,10,1000},new float[]{768,5,5,2500,800,14,2500},
            new float[]{576,1,1,2500,800,10,2000},new float[]{576,1,1,2500,800,10,2000},
            new float[]{1024,1,1,2500,800,10,2000},new float[]{256,1,1,2500,600,10,1000},
            new float[]{1024,1,1,2500,800,10,2000},new float[]{3072,8,3,2400,1250,12,6750},
            new float[]{5120,10,3,3000,1600,14,8500},new float[]{256,5,5,3500,1000,10,3000},
            new float[]{768,5,5,3500,800,14,2500},new float[]{1792,5,5,3500,800,14,2500},
            new float[]{2048,5,5,3500,1000,10,3000},new float[]{3136,15,20,3500,2000,16,8000},
            new float[]{3072,15,20,3500,2000,16,8000},new float[]{11520,25,20,4000,4000,16,15000},
            new float[]{15360,25,20,4000,4000,16,15000},new float[]{7168,10,3,6000,1600,10,6000},
            new float[]{7040,10,3,6000,1600,10,6000}
        };
        static int StatIndex(string id)=>id=="leisure"?2:id=="coverage"?3:id=="capacity"?4:id=="wellbeing"?5:1;
        static double Scale(string id)=>id=="attraction"||id=="leisure"||id=="upkeep"?.85:id=="capacity"?.5:id=="coverage"?.25:0;
        static void Limits(string id,out double min,out double max,out double step){
            if(id=="leisure"){min=0;max=300;step=1;return;}
            if(id=="coverage"){min=250;max=20000;step=50;return;}
            if(id=="capacity"){min=100;max=50000;step=50;return;}
            if(id=="wellbeing"){min=1;max=30;step=.5;return;}
            min=0;max=500;step=1;
        }
        internal static void Band(string id,double area,out double min,out double max){
            Limits(id,out double lo,out double hi,out double step);
            area=Math.Max(1,area);
            var near=new List<float[]>();
            foreach(var park in Parks){
                double ratio=area/park[0];
                if(ratio>=1.0/3&&ratio<=3)near.Add(park);
            }
            if(near.Count<3){
                near.Clear();near.AddRange(Parks);
                near.Sort((x,y)=>Math.Abs(Math.Log(area/x[0])).CompareTo(Math.Abs(Math.Log(area/y[0]))));
                if(near.Count>4)near.RemoveRange(4,near.Count-4);
            }
            min=double.MaxValue;max=double.MinValue;
            int col=StatIndex(id);double exp=Scale(id);
            foreach(var park in near){
                double value=park[col]*Math.Pow(area/park[0],exp);
                min=Math.Min(min,value);max=Math.Max(max,value);
            }
            if(min>max){min=lo;max=hi;return;}
            double cap=id=="attraction"?100:hi;
            min=Snap(Clamp(min*.85,Math.Max(lo,id=="attraction"||id=="leisure"?1:lo),cap),step);
            max=Snap(Clamp(max*1.15,min,cap),step);
        }
        static double Sat(double v)=>Math.Max(0,Math.Min(1,v));
        static double Clamp(double v,double min,double max)=>Math.Max(min,Math.Min(max,v));
        static double Snap(double v,double step)=>Math.Round(v/step)*step;
    }
}

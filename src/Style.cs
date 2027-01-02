using UnityEngine;
using System.Collections.Generic;
using System;
namespace PierBuilder
{
    [Serializable] internal sealed class Opening
    {
        public int edge;
        public float t=.5f;
        // Zero for both means as the contour says: saves made before every entrance had its own have only that.
        public float width;
        // 1 the mod decides, 2 steps, 3 a ramp, 4 a ladder.
        public int way;
        // The greatest length of its ladder in metres. Zero until the player sets it.
        public float ladder;
        // Degrees of its ramp, see Incline. Zero until the player sets them.
        public float angle;
        // Rails of its stairs or ramp: 0 as the contour has them, 1 yes, 2 no.
        public int rail;
        // Where its stairs or ramp to the next contour lie: 0 the mod decides, otherwise 1 plus the share of the climb on that contour.
        public float shift;
        internal Opening Copy()=>new Opening{edge=edge,t=t,width=width,way=way,ladder=ladder,angle=angle,rail=rail,shift=shift};
    }
    [Serializable] internal sealed class Style
    {
        internal Style Copy(){
            var copy=(Style)MemberwiseClone();
            if(entries!=null){
                copy.entries=new List<Opening>(entries.Count);
                foreach(var entry in entries)copy.entries.Add(entry.Copy());
            }
            return copy;
        }
        public float width=.85f,gap=.04f,rim=.80f,thickness=.18f,spacing=5f,diameter=.34f;
        // Of this contour alone, from the common height of the pier.
        public float level;
        // Of a pontoon alone, from the water up to its deck. Its level means nothing.
        public float overWater=Afloat.Over;
        // The rest a pontoon has in place of rails, benches and piles: mooring posts, sun loungers and the piles that guide it.
        public bool moorPosts=true,parasols,guidePiles=true;
        public float moorStep=Afloat.PostStep,moorHeight=Afloat.PostHeight,loungerStep=Lounge.Rest;
        // Of the guide piles, over the deck.
        public float pileHeight=Afloat.PileTall;
        // Colours of its posts, of its guide piles and of the sides of its gangways, see Coat. -1 leaves them as they are: the wood of the supports and steel.
        public int moorColor=-1,pileColor=-1,gangColor=-1;
        // Whether the boards of a walkway turn with it, see TurnBoards.On: 0 is off, 14 is on, and older saves hold a width between them.
        public float turnWide=TurnBoards.Narrow;
        // Set by the plan for a pontoon and never saved: it has no piles under its deck, so the rim means nothing there.
        internal bool afloat;
        // 1, 2 and 4 for the three models. The layout: 0 one row, 1 two rows, 2 like a chessboard.
        // Layout: 0 in lines, 2 staggered. 1 was two rows once, 0 rows is a save that did not know them.
        public int loungers,loungerLayout,loungerRows,loungerTurn,loungerNoise,loungerShift,parasolKinds;
        // The way between the rows, 0 from edge to edge, and whether they begin at the edge they look at.
        public float loungerGap;
        public bool loungerEdge;
        // The boards of a row: the longest one, the gap between their ends, and how much some of them differ from that length. See BoardRun.
        // An older save has none of them and opens with these.
        public float boardLength=6,boardEnds=.01f,boardShortFrom=.1f,boardShortTo=.5f;
        public int boardChance=30;
        // The shortest board is always half of the longest one.
        internal float boardShortest=>boardLength*.5f;
        // The longest and the shortest board by turns.
        public bool boardMix;
        // False marks the ready presets saved before, which get the values of their wood.
        public bool boardRun;
        internal const float MostLevel=5f;
        internal static float FitLevel(float v)=>float.IsNaN(v)||float.IsInfinity(v)?0:Math.Max(-MostLevel,Math.Min(MostLevel,(float)Math.Round(v*100)/100f));
        // What the next entrance leads down or up by: 0 the mod decides, 1 steps, 2 a ramp, 3 a ladder. The same numbers as Way.
        public int climb;
        static Way WayOf(int number)=>number==1?Way.Steps:number==2?Way.Ramp:number==3?Way.Ladder:Way.Auto;
        internal Way DoorWay(Opening entry)=>WayOf(entry.way>0?entry.way-1:climb);
        internal float DoorWidth(Opening entry)=>entry.width>0?entry.width:entryWidth;
        internal static float FitDoor(float v)=>Math.Max(1,Math.Min(12,v));
        internal Opening NewDoor(int edge,float t)=>new Opening{edge=edge,t=t,width=entryWidth,way=climb+1};
        // From here on the entrances no longer follow the values meant for new ones.
        internal void Settle(){
            Ensure();
            foreach(var entry in entries){entry.width=DoorWidth(entry);entry.way=(int)DoorWay(entry)+1;}
        }
        // The template card it was made from, see CardPick. Empty in older saves.
        public string card="";
        public int entryEdge;
        public float entryT=.5f;
        public List<Opening> entries;
        internal void ToggleDiagonal(bool cross){
            if(cross){railCross=!railCross;railV=false;}
            else{railV=!railV;railCross=false;}
        }
        internal void Ensure(int count=-1){
            if(entries==null){
                entries=new List<Opening>();
                if(openEntry)entries.Add(new Opening{edge=entryEdge,t=entryT});
                if(through&&(count<0||count>2)&&entryEdge!=2)entries.Add(new Opening{edge=2,t=entryT});
                through=false;
            }
            if(count>=0)entries.RemoveAll(e=>e.edge<0||e.edge>=count);
            openEntry=entries.Count>0;
            if(openEntry){entryEdge=entries[0].edge;entryT=entries[0].t;}
            level=FitLevel(level);overWater=Afloat.Fit(overWater);
            moorStep=Afloat.FitStep(moorStep);moorHeight=Afloat.FitHeight(moorHeight);pileHeight=Afloat.FitPile(pileHeight);moorColor=FitCoat(moorColor);pileColor=FitCoat(pileColor);gangColor=FitCoat(gangColor);turnWide=TurnBoards.Fit(turnWide);
            boardLength=BoardRun.FitLength(boardLength);boardEnds=BoardRun.FitEnds(boardEnds);
            boardShortFrom=BoardRun.FitError(boardShortFrom);boardShortTo=Math.Max(boardShortFrom,BoardRun.FitError(boardShortTo));boardChance=Math.Max(0,Math.Min(100,(int)Math.Round(boardChance/5.0)*5));boardRun=true;
            loungers&=7;if(loungerRows<=0)loungerRows=loungerLayout==1?2:1;loungerRows=Math.Min(Lounge.Rows,loungerRows);loungerLayout=loungerLayout==2?2:0;
            // Older saves only know whether there are umbrellas.
            parasolKinds&=7;if(!parasols)parasolKinds=0;else if(parasolKinds==0)parasolKinds=1;
            loungerTurn=Lounge.FitTurn(loungerTurn);loungerNoise=Math.Max(0,Math.Min(Lounge.Noise,loungerNoise));loungerShift=Math.Max(0,Math.Min(Lounge.Noise,loungerShift));loungerStep=Lounge.Fit(loungerStep);loungerGap=Lounge.FitGap(loungerGap);
            if(string.IsNullOrEmpty(railFence))railFence=RailPath.DefaultFence;
            if(RailPath.BalusterFence(railFence)||RailPath.DiagonalFence(railFence)||(!railParts&&railFence==RailPath.CustomFence)){
                bool wasBaluster=RailPath.BalusterFence(railFence),wasDiagonal=RailPath.DiagonalFence(railFence);
                railBar=!wasBaluster;
                railBaluster=wasBaluster;
                railV=wasDiagonal&&!railCross;
                if(wasDiagonal&&railCross)railCross=true;
                else if(!wasDiagonal)railCross=false;
                railFence=RailPath.CustomFence;
                railParts=true;
            }else if(!railParts)railParts=true;
            if(railCross)railV=false;
            if(!toneShift){
                tone=tone<=0?tone-20:(int)Math.Round(-20+tone*70f/50f,MidpointRounding.AwayFromZero);
                toneShift=true;
            }
            tone=Math.Max(-70,Math.Min(50,tone));
            if(!boardColors){color2=color;color3=color;boardColors=true;}
            color=Math.Max(0,Math.Min(LastColor,color));
            color2=Math.Max(0,Math.Min(LastColor,color2));
            color3=Math.Max(0,Math.Min(LastColor,color3));
            if(threeBoards)twoBoards=true;
            if(!twoBoards){threeBoards=false;color2=color;color3=color;}
            else if(!threeBoards)color3=color2;
            if(!shadePercent){shade=100;shade2=100;shade3=100;shadePercent=true;}
            shade=Math.Max(0,Math.Min(200,shade));
            shade2=Math.Max(0,Math.Min(200,shade2));
            shade3=Math.Max(0,Math.Min(200,shade3));
            if(!twoBoards){shade2=shade;shade3=shade;}
            else if(!threeBoards)shade3=shade2;
            railColor=Math.Max(0,Math.Min(LastColor,railColor));
            railHeight=Math.Max(.5f,Math.Min(1.6f,railHeight<=0?1.05f:railHeight));
            FitRailMid();
            railMid=Math.Max(.18f,Math.Min(railHeight-.18f,railMid));
            if(railPostStep<.8f)railPostStep=2.2f;
            railPostStep=Math.Max(.8f,Math.Min(3f,railPostStep));
            if(railBaluster){
                if(railStep<.20f||railStep>.50f)railStep=.25f;
                else railStep=Math.Max(.20f,Math.Min(.50f,(float)Math.Round(railStep/.05f)*.05f));
            }else{
                if(railStep<.8f)railStep=2f;
                railStep=Math.Max(.8f,Math.Min(3f,railStep));
            }
            if(!appealUnits){
                if(attraction>=10)attraction/=10;
                appealUnits=true;
            }
            if(!parkScale){
                if(attraction>0&&attraction<=32)attraction*=10;
                parkScale=true;
            }
            if(!skipChanceSet){skipChance=25;skipChanceSet=true;}
            skipChance=FitSkipChance(skipChance);
            if(!textureGen){textureGrain=4;textureKnots=5;textureKnotSize=3;textureScale=1f;textureNoise=3;textureWave=3;textureSharp=3;textureSharpSet=true;textureGen=true;}
            textureGrain=Math.Max(1,Math.Min(4,textureGrain));
            textureKnots=Math.Max(0,Math.Min(5,textureKnots));
            if(textureKnotSize<=0)textureKnotSize=3;
            textureKnotSize=Math.Max(1,Math.Min(6,textureKnotSize));
            textureScale=SnapTextureScale(textureScale);
            if(textureNoise<=0)textureNoise=3;
            textureNoise=Math.Max(1,Math.Min(10,textureNoise));
            if(textureWave<=0)textureWave=3;
            textureWave=Math.Max(1,Math.Min(6,textureWave));
            if(!textureSharpSet){
                textureSharp=textureWave>=4?textureWave:3;
                if(textureWave>=4)textureWave=3;
                textureSharpSet=true;
            }
            if(textureSharp<=0)textureSharp=3;
            textureSharp=Math.Max(1,Math.Min(6,textureSharp));
            texturePhoto=Math.Max(0,Math.Min(Photos,texturePhoto));
            if(!texturePick){
                textureSlot=texturePhoto==1?1:texturePhoto==2?2:texturePhoto==0&&textureGrain==4&&textureKnots==5&&textureKnotSize==3&&textureNoise==3&&textureWave==3&&textureSharp==3&&Math.Abs(textureScale-1f)<.001f?0:-1;
                texturePick=true;
            }
            if(textureRev<1){
                textureSlot=ShiftPresetSlot(textureSlot,texturePhoto);
                postTextureSlot=ShiftPresetSlot(postTextureSlot,postTexturePhoto);
                textureRev=1;
            }
            if(textureRev<2){
                textureSlot=ShiftFileSlot(textureSlot,texturePhoto);
                postTextureSlot=ShiftFileSlot(postTextureSlot,postTexturePhoto);
                textureRev=2;
            }
            if(textureRev<3){
                textureSlot=ShiftGameSlot(textureSlot);
                postTextureSlot=ShiftGameSlot(postTextureSlot);
                textureRev=3;
            }
            if(textureSlot< -1)textureSlot=-1;
            // The board color always tints the pier. Older saves could switch it off, and nothing can switch it back.
            textureColor=postTextureColor=textureColorSet=true;
            if(!postTextureSet){
                postTextureGrain=textureGrain;postTextureKnots=textureKnots;postTextureKnotSize=textureKnotSize;postTextureNoise=textureNoise;postTextureWave=textureWave;postTextureSharp=textureSharp;postTexturePhoto=texturePhoto;postTextureScale=textureScale;postTextureTurn=textureTurn;postTextureSlot=textureSlot;postTextureColor=textureColor;
                postTextureSet=true;
            }
            postTextureGrain=Math.Max(1,Math.Min(4,postTextureGrain<=0?4:postTextureGrain));
            postTextureKnots=Math.Max(0,Math.Min(5,postTextureKnots));
            if(postTextureKnotSize<=0)postTextureKnotSize=3;
            postTextureKnotSize=Math.Max(1,Math.Min(6,postTextureKnotSize));
            postTextureNoise=Math.Max(1,Math.Min(10,postTextureNoise<=0?3:postTextureNoise));
            postTextureWave=Math.Max(1,Math.Min(6,postTextureWave<=0?3:postTextureWave));
            postTextureSharp=Math.Max(1,Math.Min(6,postTextureSharp<=0?3:postTextureSharp));
            postTextureScale=SnapTextureScale(postTextureScale);
            postTexturePhoto=Math.Max(0,Math.Min(Photos,postTexturePhoto));
            if(postTextureSlot< -1)postTextureSlot=-1;
        }
        void FitRailMid(){
            if(railMid<=0){railMid=railHeight*.48f;return;}
            float shorter=railMid+.18f;
            float snapped=(float)Math.Round(shorter/.05f)*.05f;
            if(railMid<railHeight*.48f-.001f&&shorter<railHeight-.001f&&snapped>=.5f-.001f&&Math.Abs(shorter-snapped)<.002f)
                railMid=railHeight*.48f;
        }
        internal void SetRailHeight(float height){
            Ensure();
            float previous=railHeight;
            float share=previous>.01f&&railMid>0?railMid/previous:.48f;
            railHeight=Math.Max(.5f,Math.Min(1.6f,height));
            railMid=railHeight*share;
            Ensure();
        }
        internal static int ShiftPresetSlot(int slot,int photo){
            if(photo==1||photo==2)return -1;
            if(slot>=3)return slot+2;
            if(slot==1||slot==2)return -1;
            return slot;
        }
        internal static int ShiftFileSlot(int slot,int photo){
            if(photo==1)return 0;
            if(photo==2)return 1;
            if(slot>=0)return slot+2;
            return slot;
        }
        // The two woods of the game stand after the two files.
        internal static int ShiftGameSlot(int slot)=>slot>=2?slot+2:slot;
        // Kinds of texturePhoto: two files of the mod and two woods of the game, 0 is the generator.
        internal const int Photos=4;
        internal static int SnapTileSize(float value){
            int[] steps={0,1,2,4,5,10,15,20,25,50,100,125,150,175,200,250,300};
            int next=Mathf.Clamp(Mathf.RoundToInt(value),0,300);
            int best=steps[0];
            foreach(int step in steps)if(Math.Abs(step-next)<Math.Abs(best-next))best=step;
            return best;
        }
        internal static float SnapTextureScale(float value){
            float[] steps={.1f,.2f,.25f,.5f,.75f,1f};
            if(value<=0)return 1f;
            float best=steps[0];
            for(int i=1;i<steps.Length;i++)if(Math.Abs(steps[i]-value)<Math.Abs(best-value))best=steps[i];
            return best;
        }
        internal float Center(float length)=>entries!=null&&entries.Count>0?Center(length,entries[0]):Center(length,entryT,entryWidth);
        internal float Center(float length,Opening entry)=>Center(length,entry.t,DoorWidth(entry));
        internal static float Center(float length,float t,float width){
            float half=Math.Min(length,width)*.5f;
            return Math.Max(half,Math.Min(length-half,length*t));
        }
        float Half(float length,Opening entry)=>Math.Min(length,DoorWidth(entry))*.5f;
        internal int Hit(int edge,float fraction,float length){
            Ensure();
            float at=fraction*length;
            for(int i=0;i<entries.Count;i++){
                if(entries[i].edge!=edge)continue;
                if(Math.Abs(at-Center(length,entries[i]))<=Half(length,entries[i]))return i;
            }
            return -1;
        }
        internal bool Overlaps(int index,float length){
            Ensure();
            if(index<0||index>=entries.Count)return false;
            var a=entries[index];
            float ca=Center(length,a),half=Half(length,a);
            for(int i=0;i<entries.Count;i++){
                if(i==index||entries[i].edge!=a.edge)continue;
                if(Math.Abs(ca-Center(length,entries[i]))<half+Half(length,entries[i]))return true;
            }
            return false;
        }
        internal bool OverlapsNew(int edge,float t,float length){
            Ensure();
            float center=Center(length,t,entryWidth),half=Math.Min(length,entryWidth)*.5f;
            foreach(var entry in entries){
                if(entry.edge!=edge)continue;
                if(Math.Abs(center-Center(length,entry))<half+Half(length,entry))return true;
            }
            return false;
        }
        internal List<Opening> OnEdge(int edge){
            Ensure();
            var list=new List<Opening>();
            foreach(var entry in entries)if(entry.edge==edge)list.Add(entry);
            list.Sort((a,b)=>a.t.CompareTo(b.t));
            return list;
        }
        internal void SplitEdge(int slot,float fraction){
            Ensure();
            foreach(var entry in entries){
                if(slot<=entry.edge)entry.edge++;
                else if(slot==entry.edge+1 && fraction>0 && fraction<1){
                    if(entry.t<fraction)entry.t/=fraction;
                    else {entry.edge++;entry.t=(entry.t-fraction)/(1-fraction);}
                }
            }
            openEntry=entries.Count>0;
            if(openEntry){entryEdge=entries[0].edge;entryT=entries[0].t;}
        }
        internal void DropPoint(List<Vector2> points,int index){
            Ensure();
            int n=points==null?0:points.Count;
            if(n<=3||index<0||index>=n)return;
            int prev=(index+n-1)%n;
            float lenA=(points[index]-points[prev]).magnitude;
            float lenB=(points[(index+1)%n]-points[index]).magnitude;
            float merged=Math.Max(.001f,lenA+lenB);
            foreach(var entry in entries){
                if(entry.edge==prev||entry.edge==index){
                    float along=entry.edge==prev?entry.t*lenA:lenA+entry.t*lenB;
                    entry.t=Math.Max(0,Math.Min(1,along/merged));
                    entry.edge=index==0?n-2:index-1;
                }else if(index==0||entry.edge>index)entry.edge--;
            }
            openEntry=entries.Count>0;
            if(openEntry){entryEdge=entries[0].edge;entryT=entries[0].t;}
        }
        public int color=1,color2=1,color3=1,seating,tone=-30,tone2=-30,tone3=-30;
        public int shade=100,shade2=100,shade3=100;
        public bool toneShift=true,boardColors=true,shadePercent,twoBoards,threeBoards;
        internal int Boards()=>threeBoards?3:twoBoards?2:1;
        internal int BoardTone(int slot)=>slot<=0?color:slot==1?color2:color3;
        internal int BoardShade(int slot)=>slot<=0?shade:slot==1?shade2:shade3;
        internal bool MixedBoards(){
            int count=Boards();
            if(count<2)return false;
            for(int i=1;i<count;i++)if(BoardTone(i)!=color||BoardShade(i)!=shade)return true;
            return false;
        }
        internal void AddBoard(){
            Ensure();
            if(!twoBoards){twoBoards=true;color2=color;color3=color;shade2=shade;shade3=shade;return;}
            if(!threeBoards){threeBoards=true;color3=color2;shade3=shade2;}
        }
        internal void DropBoard(){
            Ensure();
            if(threeBoards){threeBoards=false;color3=color2;shade3=shade2;return;}
            if(twoBoards){twoBoards=false;color2=color;color3=color;shade2=shade;shade3=shade;}
        }
        public bool randomSeats;
        // Where there is room on one side only, seats stand on the other one.
        public bool seatSwap;
        public int furnitureSeed;
        public int skipChance=25;
        public bool skipChanceSet;
        public int attraction; // zero keeps the suggested tourism; otherwise 1..100
        public int leisure,coverage,capacity; // zero keeps the suggested park stat
        public float wellbeing;
        public bool appealUnits; // false marks old saves that stored 10/20/30/40
        public bool parkScale; // false marks 1-based tiers saved before tourism used park attractiveness
        internal static float Centimeters(float meters,int min,int max)=>
            Math.Max(min,Math.Min(max,(int)Math.Round(Math.Max(0f,Math.Min(2f,meters))*100f,MidpointRounding.AwayFromZero)))/100f;
        internal float ToneValue()=>ToneValue(tone);
        internal float ToneValue(int shade){
            if(shade<=-20)return -50f+50f*(shade+70)/50f;
            return 50f*(shade+20)/70f;
        }
        internal Color Wood()=>Wood(color);
        internal Color Wood(int id)=>Wood(id,tone);
        internal float BoardToneValue(int slot)=>ToneValue(tone)+BoardShade(slot)-100f;
        internal Color BoardWood(int slot)=>Paint(BoardTone(slot),BoardToneValue(slot));
        internal Color Wood(int id,int shade)=>Paint(id,ToneValue(shade));
        internal Color Paint(int id,float value){
            Color c=Tint(Math.Max(0,Math.Min(LastColor,id)));
            float amount=Math.Min(1f,Math.Abs(value)/100f);
            float target=value<0?0:1;
            return new Color(c.r+(target-c.r)*amount,c.g+(target-c.g)*amount,c.b+(target-c.b)*amount,1);
        }
        public float walkWidth=5f,tileSize=50f;
        public bool park,walking=true,through,rail,openEntry=true,railCross,railParts,railBar,railBaluster,railV;
        public float braceHeight=2.4f;
        public float railHeight=1.05f,railMid,railStep=2f,railPostStep=2.2f,seatSpacing=5,entryWidth=4;
        public string railFence=RailPath.DefaultFence;
        public int railColor=1;
        public bool railColorSet;
        public bool posts=true,braces=true,variation=true,boardTurn,textureTurn,randomShades;
        public bool textureGen,textureSharpSet,texturePick,postTextureSet,postTextureTurn;
        public bool textureColor=true,postTextureColor=true,textureColorSet;
        public int textureGrain=4,textureKnots=5,textureKnotSize=3,textureNoise=3,textureWave=3,textureSharp=3,texturePhoto,textureSlot,textureRev;
        public float textureScale=1f;
        public int postTextureGrain=4,postTextureKnots=5,postTextureKnotSize=3,postTextureNoise=3,postTextureWave=3,postTextureSharp=3,postTexturePhoto,postTextureSlot;
        public float postTextureScale=1f;
        public int shadeSeed;
        // The colour goes by the row and the shade by the board, number is its place in the row.
        internal int BoardSlot(int row,int number=0){
            int boards=Boards();
            bool mixed=MixedBoards();
            bool pair=mixed&&boards==2;
            bool trio=mixed&&boards==3;
            if(variation&&randomShades){
                int roll=ShadeRoll(unchecked(row+number*7919),shadeSeed);
                if(trio)return (row%3)*2+roll%2;
                if(!pair)return roll%4;
                return (row%2==0?0:2)+roll%2;
            }
            if(trio)return (row%3)*2+(variation?(row/3+number)%2:0);
            if(!pair)return (row*13+row/3+number*2+number/2)%4;
            return (row%2==0?0:2)+(variation?(row/2+number)%2:0);
        }
        static int ShadeRoll(int row,int seed){
            unchecked{
                uint x=(uint)(row*747796405+seed*2891336453+1);
                x^=x>>16;x*=2246822519u;x^=x>>13;x*=3266489917u;x^=x>>16;
                return (int)(x&0x7fffffff);
            }
        }
        public static readonly int[] Colors={0xE3BE8A,0xAB7749,0x865332,0x593728,0x9D9485,0x485055,0xC56A3C,0xF0E0C4};
        public static readonly string[] Names={"Сосна","Дуб","Тик","Орех","Ясень","Графит","Кедр","Берёза"};
        internal static int LastColor=>Colors.Length-1;
        public static Color Tint(int i){
            int rgb=Colors[Math.Max(0,Math.Min(LastColor,i))];
            return new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
        // Paints after the woods. The panel has the same ones in coats.mjs.
        internal static readonly int[] Paints={0xF2F2EE,0x1E2124,0xF0B41C,0xB8322A,0x2463A0,0x2F6B4A};
        internal static int FitCoat(int i)=>Math.Max(-1,Math.Min(LastColor+Paints.Length,i));
        internal static Color Coat(int i){
            if(i<=LastColor)return Tint(i);
            int rgb=Paints[Math.Min(Paints.Length-1,i-LastColor-1)];
            return new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
        public List<Vector2> Border(List<Vector2> p){
            if(rim>=0||p.Count<3)return p;
            float area=0;
            for(int i=1;i<p.Count-1;i++){
                var a=p[i]-p[0];var b=p[i+1]-p[0];
                area+=a.x*b.y-b.x*a.y;
            }
            var edge=new List<Vector2>();
            for(int i=0;i<p.Count;i++){
                var a=(p[i]-p[(i+p.Count-1)%p.Count]).normalized;
                var b=(p[(i+1)%p.Count]-p[i]).normalized;
                var bisector=(a+b).normalized;
                var normal=new Vector2(bisector.y,-bisector.x)*Math.Sign(area);
                edge.Add(p[i]+normal*(rim/Math.Max(.33f,Vector2.Dot(bisector,a))));
            }
            return edge;
        }
        public List<Vector2> Support(List<Vector2> p){
            if(rim<=0||p==null||p.Count<3)return p;
            return new Style{rim=-rim}.Border(p);
        }
        public string Error(List<Vector2> p){
            var error=Deck.Check(p);if(error!=null)return error;
            if(rim<=0||afloat)return null;
            var e=Support(p);
            for(int i=0;i<p.Count;i++){
                int j=(i+1)%p.Count;
                if(Vector2.Dot(p[j]-p[i],e[j]-e[i])<=0)return "Уменьшите вынос борта";
            }
            return Deck.Check(e)==null?null:"Уменьшите вынос борта";
        }
        internal void FitRim(List<Vector2> p){
            if(afloat||p==null||Deck.Check(p)!=null)return;
            while(rim>0f&&Error(p)!=null)rim=Mathf.Max(0f,rim-.05f);
        }
        internal static int FitSkipChance(int value){
            if(value==99)return 99;
            return Math.Max(0,Math.Min(100,(int)Math.Round(value/5.0)*5));
        }
    }
}

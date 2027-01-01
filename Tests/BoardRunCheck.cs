using System;
using System.Collections.Generic;
using PierBuilder;
using UnityEngine;

// Boards of a limited length with their ends in sight, docs/prd/deck.md.
static class BoardRunCheck
{
    static float Area(IList<Vector2> p){float s=0;for(int i=1;i<p.Count-1;i++){var a=p[i]-p[0];var b=p[i+1]-p[0];s+=a.x*b.y-a.y*b.x;}return Math.Abs(s)*.5f;}
    static void Is(bool ok,string what){if(!ok)throw new Exception("Board lengths: "+what);}
    static bool Same(float a,float b)=>Math.Abs(a-b)<.003f;
    static Style Look(float most,float ends,float from,float to,int chance,float gap=.04f){
        var style=new Style{width=.5f,gap=gap,rim=0,boardLength=most,boardEnds=ends,boardShortFrom=from,boardShortTo=to,boardChance=chance,entries=new List<Opening>()};
        style.Ensure();return style;
    }
    static List<BoardRun.Board> Boards(List<Vector2> ring,Style style,List<List<Vector2>> holes=null){
        var rows=new List<(Vector2[],int)>();
        Deck.Generate(ring,(a,b,c,d,row)=>rows.Add((new[]{a,b,c,d},row)),q=>{},style);
        return BoardRun.Of(rows,ring,style,holes);
    }
    static float Whole(List<Vector2> ring,Style style){float sum=0;Deck.Generate(ring,(a,b,c,d,row)=>sum+=Area(new[]{a,b,c,d}),q=>{},style);return sum;}
    static (float from,float to) Span(BoardRun.Board board,Func<Vector2,float> x){float a=float.MaxValue,b=-a;foreach(var q in board.shape){a=Math.Min(a,x(q));b=Math.Max(b,x(q));}return (a,b);}
    internal static void Run(){
        // Limits.
        var set=Look(4,.07f,2,1,33);
        Is(set.boardShortest==2&&set.boardEnds==.05f&&set.boardShortFrom==2&&set.boardShortTo==2&&set.boardChance==35,"limits");
        foreach(float most in new[]{2,2.5f,5.5f,12})Is(Same(Look(most,0,0,0,0).boardShortest,most/2),"half of "+most);
        Is(Same(Look(5.5f,0,0,0,0).boardShortest,2.75f)&&Look(99,0,0,0,0).boardLength==12&&Look(1,0,0,0,0).boardLength==2,"steps");
        var old=new Style();old.Ensure();Is(old.boardShortest==3&&old.boardLength==6&&old.boardEnds==.01f&&old.boardShortFrom==.1f&&old.boardShortTo==.5f&&old.boardChance==30,"an old save");
        for(int i=0;i<Style.Names.Length;i++){var wood=BoardRun.Ready(new Style(),i);var was=wood.Copy();wood.Ensure();Is(wood.boardLength==was.boardLength&&wood.boardEnds==was.boardEnds&&wood.boardShortFrom==was.boardShortFrom&&wood.boardShortTo==was.boardShortTo&&wood.boardChance==was.boardChance,"preset "+Style.Names[i]);}

        // One row: no board shorter than the least, none longer than the most, the whole row is used.
        var dice=new System.Random(5);int laid=0,shorter=0,could=0;
        for(int n=0;n<60000;n++){
            var style=Look((float)dice.NextDouble()*12,(float)dice.NextDouble()*.05f,(float)dice.NextDouble()*2,(float)dice.NextDouble()*10,dice.Next(101));style.boardMix=n%3==0;
            float length=.1f+(float)dice.NextDouble()*40;var at=BoardRun.Lay(length,style,n,0,n%2==1);int turn0=style.boardMix&&n%2==1?1:0;
            Is(at[0]==0&&at[at.Count-1]==length&&at.Count%2==0,"the row is filled");
            for(int k=0;k<at.Count;k+=2){
                float board=at[k+1]-at[k];laid++;
                if(at.Count>2){Is(board>=style.boardShortest-.002f,"too short "+board+" of "+style.boardShortest+" in "+length);Is(board<=style.boardLength+.004f||k+2==at.Count&&board<style.boardShortest*2+style.boardEnds,"too long "+board);}
                else Is(length<=style.boardLength+.003f||length<style.boardShortest*2+style.boardEnds,"a long row in one board");
                if(k>0)Is(Same(at[k]-at[k-1],style.boardEnds),"gap");
                if(k<turn0){if(k+4<at.Count)Is(board<=style.boardLength*.75f+.002f&&(style.boardChance>0||Same(board,style.boardLength*.75f)),"a second row begins with three quarters "+board);}
                else if(style.boardMix&&(k/2-turn0)%2==1){if(k+4<at.Count)Is(style.boardChance>0?board<=style.boardShortest+style.boardShortTo+.002f:Same(board,style.boardShortest),"every second one is short "+board);}
                else if(k+4<at.Count){could++;if(board<style.boardLength-.001f)shorter++;Is(style.boardChance>0||Same(board,style.boardLength),"no error at 0");}
            }
        }
        var tail=BoardRun.Lay(15,Look(6,0,0,0,0),0);Is(tail.Count==6&&Same(tail[3],12)&&Same(tail[5]-tail[4],3),"an edge as it comes");
        tail=BoardRun.Lay(12.3f,Look(6,0,0,0,0),0);Is(Same(tail[1],6)&&Same(tail[3],9.3f)&&Same(tail[5]-tail[4],3),"an edge that takes from the board before it");
        var mix=Look(4,0,0,0,0);mix.boardMix=true;tail=BoardRun.Lay(13,mix,0);
        Is(tail.Count==8&&Same(tail[1],4)&&Same(tail[3],6)&&Same(tail[5],10)&&Same(tail[7],13),"long and short by turns");
        tail=BoardRun.Lay(13,mix,0,0,true);Is(tail.Count==8&&Same(tail[1],3)&&Same(tail[3],7)&&Same(tail[5],9)&&Same(tail[7],13),"the row beside it");
        // The ends of two neighbours never meet, whatever the length of the rows. Only a row hardly longer than one board has no room for that.
        for(float most=2;most<=12;most+=.5f)foreach(float ends in new[]{0,.01f,.05f}){
            var pair=Look(most,ends,0,0,0);pair.boardMix=true;
            for(float length=most*1.25f+ends;length<45;length+=.07f){
                var one=BoardRun.Lay(length,pair,0);var two=BoardRun.Lay(length,pair,1,0,true);
                for(int i=1;i+1<one.Count;i+=2)for(int k=1;k+1<two.Count;k+=2)Is(Math.Abs(one[i]-two[k])>=most*.25f-ends*3-.01f,"ends of neighbours meet "+most+" "+length+" "+one[i]+" "+two[k]);
            }
        }
        mix=Look(4,0,.2f,.5f,100);mix.boardMix=true;
        for(int row=0;row<500;row++){tail=BoardRun.Lay(40,mix,row*68917+17);float tall=tail[1],brief=tail[3]-tail[2];Is(tall>=3.499f&&tall<=3.801f&&brief>=2.199f&&brief<=2.501f,"the error takes a long one down and a short one up "+tall+" "+brief);}
        mix=Look(4,0,9,10,100);mix.boardMix=true;tail=BoardRun.Lay(40,mix,3);Is(Same(tail[1],2)&&Same(tail[3]-tail[2],4),"no further than the other limit");
        Is(Same(BoardRun.Lay(9,mix,7,64)[1],2),"every part of a row begins with a long one");
        int some=0;var often=Look(6,.01f,.1f,.5f,30);for(int row=0;row<4000;row++){float first=BoardRun.Lay(100,often,row*68917+17)[1];if(first<5.999f){some++;Is(first>=5.499f&&first<=5.901f,"error "+first);}}
        Is(some>1050&&some<1350,"the chance "+some);

        // A deck: every metre is covered, ends stand in one line at 0, both ways.
        foreach(bool turn in new[]{false,true}){
            var ring=new List<Vector2>{new(100,50),new(130,50),new(130,60),new(100,60)};var style=Look(6,0,0,0,0);style.boardTurn=turn;
            var boards=Boards(ring,style);float sum=0;var ends=new HashSet<int>();
            foreach(var b in boards){sum+=Area(b.shape);var (from,to)=Span(b,q=>turn?q.y-50:q.x-100);ends.Add((int)Math.Round(to*100));}
            Is(Math.Abs(sum-Whole(ring,style))<.05f,"covered "+sum);Is(ends.Count==(turn?2:5),"ends in one line "+ends.Count);
            var loose=Boards(ring,Look(6,0,.5f,2,100));ends.Clear();foreach(var b in loose)ends.Add((int)Math.Round(Span(b,q=>q.x-100).to*100));Is(ends.Count>20,"ends apart "+ends.Count);
            var again=Boards(ring,Look(6,0,.5f,2,100));for(int i=0;i<again.Count;i++)Is(again[i].shape[0]==loose[i].shape[0],"the same every time");
        }
        // By turns on a deck: the ends of a row are not those of the row beside it, both ways.
        foreach(bool turn in new[]{false,true}){
            var ring=new List<Vector2>{new(0,0),new(40,0),new(40,33),new(0,33)};var style=Look(4,.01f,0,0,0);style.boardTurn=turn;style.boardMix=true;
            var rows=new SortedDictionary<int,List<float>>();
            foreach(var b in Boards(ring,style)){if(!rows.ContainsKey(b.row))rows[b.row]=new List<float>();rows[b.row].Add(Span(b,q=>turn?q.y:q.x).to);}
            int pairs=0;foreach(var row in rows){row.Value.Sort();if(!rows.TryGetValue(row.Key+1,out var beside))continue;beside.Sort();pairs++;
                for(int i=0;i+1<row.Value.Count;i++)for(int k=0;k+1<beside.Count;k++)Is(Math.Abs(row.Value[i]-beside[k])>.9f,"rows "+row.Key+" meet at "+beside[k]);}
            Is(pairs>50,"rows beside each other "+pairs);
        }
        // Across a bay each side begins on its own.
        {
            var bay=new List<Vector2>{new(0,0),new(30,0),new(30,20),new(20,20),new(20,5),new(10,5),new(10,20),new(0,20)};var style=Look(6,0,0,0,0);
            foreach(int way in new[]{1,2}){
                var boards=Boards(bay,style);float sum=0;int right=0;
                foreach(var b in boards){
                    sum+=Area(b.shape);var (from,to)=Span(b,q=>q.x);float y=Span(b,q=>q.y).from;
                    if(way==1&&y>6&&from>15){right++;Is(Same(from,20)&&Same(to,26)||Same(from,26)&&Same(to,30),"the far side "+from+" "+to);}
                }
                Is(Math.Abs(sum-Whole(bay,style))<.05f&&(way==2||right>30),"a bay "+sum+" "+right);bay.Reverse();
            }
        }
        // Stairs: the ends stay, a scrap of up to 40 cm joins the next board.
        {
            var ring=new List<Vector2>{new(0,0),new(30,0),new(30,10),new(0,10)};var style=Look(6,.01f,0,0,0);
            List<Vector2> Hole(float from,float to,float a=3,float b=7)=>new(){new(from,a),new(to,a),new(to,b),new(from,b)};
            int Ends(float from,float to,float at,out float scrap){
                int there=0;scrap=99;
                foreach(var b in Boards(ring,style,new(){Hole(from,to)})){var y=Span(b,q=>q.y);if(y.from<3.5f||y.to>6.5f)continue;var x=Span(b,q=>q.x);scrap=Math.Min(scrap,x.to-x.from);if(Same(x.to,at)||Same(x.from,at))there++;}
                return there;
            }
            Is(Ends(3,5.7f,6,out float left)==0&&left>2.9f,"a scrap before the end is glued "+left);
            Is(Ends(3,5.5f,6,out left)>0&&Same(left,.5f),"a longer one stays "+left);
            Is(Ends(6.3f,9,6,out left)==0&&left>2.5f,"a scrap after the end is glued "+left);
            Is(Ends(3,9,6,out _)==0&&Ends(7,9,6,out _)>0,"the other ends stay");
            foreach(var hole in new[]{Hole(3,5.7f),Hole(6.3f,9),Hole(13.1f,17.9f,2.1f,2.3f)}){
                float sum=0,want=Whole(ring,style);foreach(var b in Boards(ring,Look(6,0,0,0,0),new(){hole}))sum+=Area(b.shape);
                Deck.Generate(ring,(a,b,c,d,row)=>{var both=Deck.Common(new[]{a,b,c,d},hole);if(both!=null)want-=Area(both);},q=>{},style);
                Is(Math.Abs(sum-want)<.05f,"covered round the stairs "+sum+" "+want);
            }
        }
        // A walkway with turns: every stretch begins on its own, and nothing is lost.
        foreach(bool across in new[]{false,true}){
            var axis=new List<Vector2>{new(0,0),new(20,0),new(34,14),new(34,40)};var ring=WalkPath.Outline(axis,3);
            var style=Look(6,0,0,0,0);style.boardTurn=across;style.turnWide=TurnBoards.Widest;
            var turned=TurnBoards.Lay(ring,axis,3,style);var boards=BoardRun.Of(turned,style,null);float sum=0,want=0;
            foreach(var b in turned)want+=Area(b.shape);foreach(var b in boards)sum+=Area(b.shape);
            Is(Math.Abs(sum-want)<.05f&&(across?boards.Count==turned.Count:boards.Count>turned.Count),"a walkway "+sum+" of "+want);
            if(!across)foreach(var b in boards)if(b.along.x>.999f){var (from,to)=Span(b,q=>q.x);Is(from>11||Same(from/6,Mathf.Round(from/6))&&Same(to-from,6),"the first stretch "+from+" "+to);}
        }
        // Slanted shapes of every kind keep their whole deck and the way they are wound.
        for(int n=0;n<400;n++){
            var ring=new List<Vector2>();int count=3+n%7;float turn=(float)dice.NextDouble()*6;
            for(int i=0;i<count;i++){float a=turn+i*Mathf.PI*2/count,r=6+(float)dice.NextDouble()*25;ring.Add(new Vector2(500+Mathf.Cos(a)*r,-200+Mathf.Sin(a)*r));}
            if(n%2==0)ring.Reverse();
            if(Deck.Check(ring)!=null)continue;
            var style=Look(2+(float)dice.NextDouble()*8,0,0,3,50);style.boardTurn=n%3==0;
            float sum=0;foreach(var b in Boards(ring,style))sum+=Area(b.shape);
            float want=Whole(ring,style);Is(Math.Abs(sum-want)<want*.002f+.05f,"shape "+n+" "+sum+" of "+want);
        }
        // Colour goes by rows, shade by boards.
        {
            var style=new Style{twoBoards=true,color=0,color2=3};style.Ensure();
            foreach(bool random in new[]{false,true}){style.randomShades=random;for(int row=0;row<30;row++){var shades=new HashSet<int>();for(int k=0;k<12;k++){int slot=style.BoardSlot(row,k);Is(slot/2==row%2,"the colour of a row");shades.Add(slot);}Is(shades.Count==2,"shades of a row");}}
            style.variation=false;for(int k=0;k<9;k++)Is(style.BoardSlot(1,k)==2,"no shades");
            var places=new HashSet<int>();for(int row=0;row<300;row++)for(int k=0;k<50;k++)places.Add(BoardGrain.Seed(0,row,k));Is(places.Count==15000,"every board has a grain of its own");
        }
        // The largest pier there can be, and a usual one.
        var clock=System.Diagnostics.Stopwatch.StartNew();
        var huge=Boards(new(){new(0,0),new(180,0),new(180,180),new(0,180)},new Style());double big=clock.Elapsed.TotalMilliseconds;
        clock.Restart();var usual=Boards(new(){new(0,0),new(60,0),new(60,30),new(0,30)},new Style());double small=clock.Elapsed.TotalMilliseconds;
        Console.WriteLine($"PASS board lengths: {laid} boards, {shorter} of {could} shorter; 180x180 m {huge.Count} boards {big:0} ms, 60x30 m {usual.Count} boards {small:0.0} ms");
    }
}

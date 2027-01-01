using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // A row of the deck is laid from boards of a limited length, and their ends show. Rules in docs/prd/deck.md.
    // Only the look of the deck: piles, areas and prices still come from the outline.
    internal static class BoardRun
    {
        internal struct Board
        {
            // Convex and wound like the row it is cut from.
            internal Vector2[] shape;
            internal Vector2 along;
            // row picks the colour and number the shade, seed and number the place in the texture.
            internal int row,seed,number;
        }
        internal const float Longest=12,Scrap=.4f;
        // Numbers of the boards in the next part of the same row.
        const int Part=64;
        const float Loose=.002f;

        // Limits of the settings.
        internal static float FitLength(float v)=>Snap(v,.5f,2,Longest,6);
        internal static float FitEnds(float v)=>Snap(v,.005f,0,.05f,.01f);
        internal static float FitError(float v)=>Snap(v,.05f,0,10,0);
        static float Snap(float v,float step,float min,float max,float rest)=>
            float.IsNaN(v)||float.IsInfinity(v)?rest:Math.Max(min,Math.Min(max,(float)Math.Round(Math.Round(v/step)*step,3)));
        // What the ready presets begin with, in the order of Style.Names: longest, gap, error from and to, its chance.
        static readonly float[][] Woods={
            new[]{6,.01f,.1f,.5f,30},new[]{4,.005f,.05f,.2f,30},new[]{3,.005f,.05f,.2f,15},new[]{3,.005f,.1f,.5f,50},
            new[]{4,.01f,.1f,.5f,30},new[]{5,.005f,0,.1f,0},new[]{8,.01f,.3f,1,30},new[]{4,.01f,.3f,1,50}};
        internal static Style Ready(Style style,int wood){
            if(wood<0||wood>=Woods.Length)return style;
            var set=Woods[wood];
            style.boardLength=set[0];style.boardEnds=set[1];style.boardShortFrom=set[2];style.boardShortTo=set[3];style.boardChance=(int)set[4];style.boardRun=true;
            return style;
        }

        // Where the boards of a row of this length begin and end, from 0. Pairs in one list.
        // By turns a board is the longest or half of it, so the ends of a row stand on a grid of halves. Every second row begins
        // with three quarters of the longest board, which puts its ends half way between those of its neighbours.
        internal static List<float> Lay(float length,Style style,int seed,int number=0,bool second=false){
            second&=style.boardMix;
            var at=new List<float>();float from=0,gap=style.boardEnds,most=style.boardLength,least=style.boardShortest;
            for(int k=number;;k++){
                float left=length-from;int turn=k-number-(second?1:0);bool first=turn<0,small=style.boardMix&&turn%2==1;
                // The second case is a row with no room for two boards of the least length and the gap between them.
                if(left<=(small?least:most)+Loose||left<least*2+gap){at.Add(from);at.Add(length);return at;}
                float whole=first?most*.75f:most,board=small?least:whole;
                if(style.boardChance>0&&KnotGrain.Hash(unchecked(seed+k*7919),41)*100<style.boardChance)
{
                    // A long board gets shorter and a short one longer.
                    float error=style.boardShortFrom+(style.boardShortTo-style.boardShortFrom)*KnotGrain.Hash(unchecked(seed+k*7919),53);
                    board=small?Math.Min(most,least+error):Math.Max(least,whole-error);
                }
                // The board at the edge takes what it lacks from the one before it. By turns that one becomes a short one, which keeps the grid.
                if(left-board-gap<least)board=style.boardMix&&!first?least:left-gap-least;
                at.Add(from);at.Add(from+board);from+=board+gap;
            }
        }

        // Boards of a whole deck from what Deck.Generate gives for every row.
        internal static List<Board> Of(List<(Vector2[] shape,int row)> slices,List<Vector2> world,Style style,List<List<Vector2>> holes){
            var made=new List<Board>();
            if(slices.Count==0)return made;
            var u=(world[1]-world[0]).normalized;if(style.boardTurn)u=new Vector2(-u.y,u.x);
            var v=new Vector2(-u.y,u.x);var o=world[0];
            float X(Vector2 q)=>Vector2.Dot(q-o,u);float Z(Vector2 q)=>Vector2.Dot(q-o,v);
            var parts=new List<List<Vector2[]>>();
            for(int i=0;i<slices.Count;){
                int row=slices[i].row;parts.Clear();
                // A corner of the contour cuts a row into slices. Those that touch are one part of it, those across a bay are not.
                for(;i<slices.Count&&slices[i].row==row;i++){
                    var shape=slices[i].shape;List<Vector2[]> home=null;
                    for(int k=parts.Count-1;k>=0;k--){
                        if(!parts[k].Exists(under=>Math.Abs(Z(under[1])-Z(shape[0]))<.001f&&X(under[1])<X(shape[3])&&X(under[2])>X(shape[0])))continue;
                        if(home==null){home=parts[k];continue;}
                        parts[k].AddRange(home);parts.Remove(home);home=parts[k];
                    }
                    if(home==null)parts.Add(home=new List<Vector2[]>());
                    home.Add(shape);
                }
                for(int k=0;k<parts.Count;k++)Cut(parts[k],o,u,row,row,k*Part,style,holes,made);
            }
            return made;
        }
        // The same for the boards of a walkway that turn with it, each of them a row of its own.
        internal static List<Board> Of(List<TurnBoards.Board> turned,Style style,List<List<Vector2>> holes){
            var made=new List<Board>();var one=new List<Vector2[]>();
            foreach(var board in turned){
                one.Clear();one.Add(board.shape);
                Cut(one,board.shape[0],board.along,board.row,board.seed,0,style,holes,made);
            }
            return made;
        }
        static void Cut(List<Vector2[]> slices,Vector2 o,Vector2 u,int row,int seed,int number,Style style,List<List<Vector2>> holes,List<Board> made){
            var v=new Vector2(-u.y,u.x);
            float low=float.MaxValue,high=float.MinValue,near=float.MaxValue,far=float.MinValue;
            foreach(var shape in slices)foreach(var q in shape){
                float x=Vector2.Dot(q-o,u),z=Vector2.Dot(q-o,v);
                low=Math.Min(low,x);high=Math.Max(high,x);near=Math.Min(near,z);far=Math.Max(far,z);
            }
            var at=Lay(high-low,style,unchecked(seed*68917+17),number,(row&1)==1);
            if(holes!=null&&holes.Count>0)
                for(int k=at.Count-2;k>0;k-=2)
                    if(Left(at[k-1]+low,-1,at[k-2]+low)||Left(at[k]+low,1,at[k+1]+low))at.RemoveRange(k-1,2);
            for(int k=0;k<at.Count;k+=2){
                foreach(var slice in slices){
                    var board=slice;
                    if(k>0)board=Deck.Half(board,o+u*(low+at[k]),v,-1);
                    if(board!=null&&k+2<at.Count)board=Deck.Half(board,o+u*(low+at[k+1]),v,1);
                    if(board==null)continue;
                    if(holes==null||holes.Count==0)Put(board);
                    else foreach(var piece in Deck.Rest(board,holes,u))Put(piece);
                }
                void Put(Vector2[] shape)=>made.Add(new Board{shape=shape,along=u,row=row,seed=seed,number=number+k/2});
            }
            // Whether a hole leaves nothing but a scrap of a board at this end of it. Such a scrap goes to the next board of the row.
            bool Left(float end,int way,float other){
                float most=0;bool cut=false;
                for(int i=0;i<5;i++){
                    float z=near+(far-near)*(.02f+.24f*i),free=Math.Abs(other-end);
                    foreach(var hole in holes){
                        if(!Across(hole,z,out float from,out float to))continue;
                        float start=way>0?from-end:end-to,stop=way>0?to-end:end-from;
                        if(stop<=0||start>=free)continue;
                        free=Math.Max(0,start);cut=true;
                    }
                    most=Math.Max(most,free);
                }
                return cut&&most>Loose&&most<=Scrap+Loose;
            }
            // The stretch of a convex hole on a line along the row.
            bool Across(List<Vector2> hole,float z,out float from,out float to){
                from=float.MaxValue;to=float.MinValue;
                for(int i=0;i<hole.Count;i++){
                    var a=hole[i]-o;var b=hole[(i+1)%hole.Count]-o;
                    float za=Vector2.Dot(a,v),zb=Vector2.Dot(b,v);
                    if(za>z==zb>z)continue;
                    float x=Vector2.Dot(a+(b-a)*((z-za)/(zb-za)),u);
                    from=Math.Min(from,x);to=Math.Max(to,x);
                }
                return to>from;
            }
        }
    }
}

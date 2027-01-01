using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Boards of a narrow walkway that turn together with it: square to every stretch or along it, and aslant only at the turn itself.
    // Rules in docs/prd/walkway-boards.md. Only the look of the deck: piles, areas and everything else still come from the outline.
    internal static class TurnBoards
    {
        internal struct Board
        {
            // Convex and wound like the boards of Deck.Generate.
            internal Vector2[] shape;
            internal Vector2 along;
            // row picks the colour, seed the place in the texture.
            internal int row,seed;
        }
        internal const float Narrow=4,Widest=WalkPath.Widest,Whole=1.5f;
        // The setting is a switch: 0 is off, Widest is on. Older saves hold the widest walkway that turned, and keep the look they had.
        internal static float Fit(float wide)=>float.IsNaN(wide)||float.IsInfinity(wide)?Narrow:Mathf.Clamp((float)Math.Round(wide*2)*.5f,0,Widest);
        // Degrees: a smaller turn is as good as straight, a sharper one would make a long thin wedge.
        internal const float Slight=5,Sharp=100;
        // The outline is that of the axis, but for its ends, which may be cut along a contour.
        const float Loose=.06f;

        // Null when the boards should lie the way they do everywhere else.
        internal static bool On(Style style,float wide)=>wide<=style.turnWide+.001f;
        // For a new walkway and for a preset, which have no old look to keep.
        internal static Style Plain(Style style){style.turnWide=style.turnWide>0?Widest:0;return style;}
        internal static List<Board> Of(Part part)=>part.style==null?null:Lay(part.points,part.axis,part.pathWidth,part.style);
        internal static List<Board> Lay(List<Vector2> ring,List<Vector2> axis,float wide,Style style){
            if(axis==null||ring==null||wide<=0||!On(style,wide))return null;
            var line=new List<Vector2>();
            foreach(var q in axis)if(line.Count==0||(q-line[line.Count-1]).sqrMagnitude>.01f)line.Add(q);
            int n=line.Count;
            if(n<3||ring.Count!=n*2||!WalkPath.Sides(line,wide,out var a,out var b)||a.Count!=n)return null;
            var left=new Vector2[n];var right=new Vector2[n];
            for(int i=0;i<n;i++){
                left[i]=ring[i];right[i]=ring[n*2-1-i];
                if(i>0&&i<n-1&&((left[i]-a[i]).magnitude>Loose||(right[i]-b[i]).magnitude>Loose))return null;
            }
            // The way of every stretch, and at every turn its angle and how far along the axis the inner corner lies from the point.
            var way=new Vector2[n-1];var length=new float[n-1];
            for(int i=0;i<n-1;i++){way[i]=line[i+1]-line[i];length[i]=way[i].magnitude;way[i]/=length[i];}
            var turn=new float[n];var inner=new float[n];var wedge=new bool[n];bool bent=false;
            for(int i=1;i<n-1;i++){
                turn[i]=(float)Math.Atan2(way[i-1].x*way[i].y-way[i-1].y*way[i].x,Vector2.Dot(way[i-1],way[i]));
                float angle=Math.Abs(turn[i])*Mathf.Rad2Deg;bent|=angle>.5f;
                inner[i]=wide*.5f*(float)Math.Tan(Math.Abs(turn[i])*.5f);
                wedge[i]=angle>Slight&&angle<=Sharp;
            }
            if(!bent)return null;
            // Two turns with no room for a board between them do without wedges, both of them.
            var tight=new bool[n];
            for(int i=0;i<n-1;i++)
                if(length[i]-(wedge[i]?inner[i]:0)-(wedge[i+1]?inner[i+1]:0)<style.width)tight[i]=tight[i+1]=true;
            for(int i=0;i<n;i++)if(tight[i])wedge[i]=false;

            float half=style.gap*.5f;bool across=style.boardTurn;
            var made=new List<Board>();int row=0;
            for(int i=0;i<n-1;i++){
                if(i>0&&wedge[i]&&!Wedge(i))return null;
                var cell=new[]{left[i],left[i+1],right[i+1],right[i]};
                if(!Convex(cell))return null;
                var u=way[i];var v=new Vector2(-u.y,u.x);
                // The cut before the wedge goes through the inner corner, square to the stretch. Without a wedge the boards meet on the line between the corners.
                cell=Trim(cell,i,true);if(cell!=null)cell=Trim(cell,i+1,false);
                if(cell==null)return null;
                if(across)row=Split(cell,u,style.width,row);else Split(cell,v,style.width,0,true);
                Vector2[] Trim(Vector2[] piece,int k,bool first){
                    if(k==0||k==n-1)return piece;
                    if(wedge[k]){
                        var corner=turn[k]>0?left[k]:right[k];
                        return first?Deck.Half(piece,corner+u*half,v,-1):Deck.Half(piece,corner-u*half,v,1);
                    }
                    var seam=(left[k]-right[k]).normalized;var ahead=new Vector2(seam.y,-seam.x);
                    return first?Deck.Half(piece,left[k]+ahead*half,seam,-1):Deck.Half(piece,left[k]-ahead*half,seam,1);
                }
            }
            return made;

            bool Wedge(int k){
                var corner=turn[k]>0?left[k]:right[k];var outer=turn[k]>0?right[k]:left[k];
                var one=outer-way[k-1]*(inner[k]*2);var two=outer+way[k]*(inner[k]*2);
                var piece=new[]{corner,one,outer,two};
                if(!Convex(piece))return false;
                var u=(two-one).normalized;
                float wideness=(two-one).magnitude;
                // One board, or as many as fit, in the middle of the turn.
                int next=Split(piece,u,!across&&wideness<=Whole?wideness*2:style.width,across?row:Rows(style,wide));
                if(across)row=next;
                return true;
            }
            // Cuts a piece into boards that share it evenly from one end to the other. Returns the next row.
            int Split(Vector2[] piece,Vector2 u,float width,int from,bool ahead=false){
                var v=new Vector2(-u.y,u.x);float low=float.MaxValue,high=float.MinValue;
                foreach(var q in piece){float x=Vector2.Dot(q-line[0],u);low=Math.Min(low,x);high=Math.Max(high,x);}
                int count=Math.Max(1,(int)Math.Round((high-low+style.gap)/(width+style.gap)));
                float each=(high-low-style.gap*(count-1))/count;
                for(int k=0;k<count;k++){
                    float at=low+k*(each+style.gap);
                    var board=k==0?piece:Deck.Half(piece,line[0]+u*at,v,-1);
                    if(board!=null&&k<count-1)board=Deck.Half(board,line[0]+u*(at+each),v,1);
                    if(board==null)continue;
                    if(Twice(board)>0)Array.Reverse(board);
                    made.Add(new Board{shape=board,along=ahead?-v:v,row=from+k,seed=made.Count});
                }
                return from+count;
            }
        }
        static int Rows(Style style,float wide)=>Math.Max(1,(int)Math.Round((wide+style.gap)/(style.width+style.gap)));
        static float Twice(Vector2[] p){
            float sum=0;
            for(int i=1;i<p.Length-1;i++){var a=p[i]-p[0];var b=p[i+1]-p[0];sum+=a.x*b.y-a.y*b.x;}
            return sum;
        }
        static bool Convex(Vector2[] p){
            int sign=0;
            for(int i=0;i<p.Length;i++){
                var a=p[(i+1)%p.Length]-p[i];var b=p[(i+2)%p.Length]-p[(i+1)%p.Length];float cross=a.x*b.y-a.y*b.x;
                if(Math.Abs(cross)<1e-5f)continue;
                if(sign!=0&&Math.Sign(cross)!=sign)return false;
                sign=Math.Sign(cross);
            }
            return sign!=0;
        }
    }
}

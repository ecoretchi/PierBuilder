using System;
using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // The settings of a ready walkway in the first column: its width, and whether it is a walkway at all.
    public partial class PierTool
    {
        Part ChosenPart=>selected==null&&Count==0&&pathAxis.Count==0&&!Adding&&activeContour>=0&&activeContour<shapes.Count?shapes[activeContour]:null;
        // Metres, zero for a contour without a line.
        float LineWidth()=>ChosenPart is Part part&&PathBend.Line(part)!=null?part.pathWidth:0;
        bool LineLost()=>ChosenPart is Part part&&PathBend.CanReturn(part);
        bool LineCommand(string command,float value){
            if(command!="lineWidth"&&command!="lineTick")return false;
            var part=ChosenPart;
            if(part==null||Dragging)return true;
            RememberActive();
            if(command=="lineTick"){
                if(!(PathBend.Line(part)!=null?PathBend.Forget(part):PathBend.Return(part)))return true;
            }else{
                string no=Widen(part,Mathf.Clamp((float)Math.Round(value,1),1,WalkPath.Widest));
                if(no!=null){Status=no;return true;}
            }
            style=part.style.Copy();
            ClearHold();ClearBranch();drag=dragRing=-1;InsertionMark=null;
            nextGateCheck=0;dirty=true;
            return true;
        }
        // Null when the walkway has got its new width.
        string Widen(Part part,float width){
            var line=PathBend.Line(part);
            if(line==null)return "У контура нет ширины: он не дорожка";
            var others=OtherRings(part);
            var outline=PathBend.Widen(line,part.points,part.pathWidth,width,others);
            if(outline==null)return "С такой шириной дорожка не строится";
            // What was wrong before the change does not stop it.
            foreach(var ring in others)if(Join.InteriorsOverlap(outline,ring)&&!Join.InteriorsOverlap(part.points,ring))return "Шире нельзя: дорожка заденет соседний контур";
            if(Deck.Check(outline)!=null&&Deck.Check(part.points)==null)return "С такой шириной дорожка не строится";
            bool turned=TurnBoards.On(part.style,part.pathWidth);
            Lay(part,line,outline);part.pathWidth=width;
            part.style.turnWide=turned?TurnBoards.Widest:0;
            part.style.afloat=part.floats;part.style.Ensure(outline.Count);part.style.FitRim(outline);
            return null;
        }
    }
}

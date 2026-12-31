using System.Collections.Generic;
using UnityEngine;

namespace PierBuilder
{
    // Closing the tool loses nothing: what is not built yet waits in memory and comes back with the tool.
    // Only Cancel, the removal and the building itself end a draft.
    public partial class PierTool
    {
        readonly KeptDrafts kept=new KeptDrafts();
        // The pier as it was when its editing began, to tell whether anything has changed.
        string untouched;
        float resumedUntil;
        // Drawing puts its own hint in the line at once, so this one is shown over it for a while. A warning is more important.
        internal string Line=>selected==null&&UnityEngine.Time.unscaledTime<resumedUntil&&!Hints.Alarm(Status)?Editing?Hints.ResumedEdit:Hints.Resumed:Status;
        string Print(){
            var plan=LivePlan(false);
            // The water moves by itself, and the card is only matched to the look.
            foreach(var part in plan.parts){part.water=0;part.style.card=null;}
            return SavedDeck.Json(plan,null);
        }
        void KeepDraft(){
            if(!loaded||!Editing&&!HasDraft)return;
            if(Editing&&shapes.Count>0&&Count==0&&pathAxis.Count==0&&Print()==untouched)return;
            RememberActive();
            kept.Put(Editing?editing.Id:KeptDrafts.New,new KeptDraft{
                style=style.Copy(),height=draft.height,offset=offset,liftBase=liftBase,liftCm=liftCm,
                active=activeContour,startedFrom=startedFrom,drawing=DrawingEnabled,nodes=EditNodes,
                path=pathMode,pathWidth=pathWidth,adding=adding,floats=drawFloat,openWater=openWater,reopened=reopened,
                shapes=shapes.ConvertAll(part=>part.Copy()),points=new List<Vector2>(draft.points),axis=new List<Vector2>(pathAxis),
                start=startAxis,start2=startAxis2,pathStart=pathStart,pathStart2=pathStart2
            });
        }
        // Nothing else may be in the editor, except the pier the draft belongs to.
        bool ResumeDraft(int pier){
            var old=kept.Take(pier);
            if(old==null)return false;
            ClearShapes();
            shapes.AddRange(old.shapes);
            draft=new Plan{height=old.height};
            draft.points.AddRange(old.points);pathAxis.AddRange(old.axis);
            style=old.style;activeContour=old.active;startedFrom=old.startedFrom;
            offset=old.offset;liftBase=old.liftBase;liftCm=old.liftCm;
            DrawingEnabled=old.drawing;EditNodes=old.nodes;
            pathMode=old.path;pathWidth=old.pathWidth;adding=old.adding;
            drawFloat=old.floats;openWater=old.openWater;reopened=old.reopened;
            startAxis=old.start;startAxis2=old.start2;pathStart=old.pathStart;pathStart2=old.pathStart2;
            MatchCard();
            drag=-1;InsertionMark=null;shown=closing=false;last=null;dirty=true;nextGateCheck=0;
            resumedUntil=UnityEngine.Time.unscaledTime+8;
            return true;
        }
        // The tool is open again. A pier chosen or about to be removed comes first, its draft waits for the edit button.
        void ResumeLast(){
            if(!loaded||selected!=null||confirming||Editing||HasDraft)return;
            if(kept.Last!=KeptDrafts.New){
                foreach(var pier in store.Items)if(pier.Id==kept.Last){selected=pier;break;}
                if(selected!=null){BeginEdit();return;}
                kept.Drop(kept.Last);
            }
            ResumeDraft(KeptDrafts.New);
        }
    }
}

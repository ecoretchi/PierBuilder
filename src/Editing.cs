using UnityEngine;
using UnityEngine.InputSystem;
using Game.Tools;

namespace PierBuilder
{
    public partial class PierTool
    {
        Pier selected,editing;
        internal int drag=-1;
        internal Vector3? InsertionMark;
        internal bool DrawingEnabled=true;
        internal bool EditNodes { get; private set; }
        internal bool PointsOn=>Editing?EditNodes:DrawingEnabled;
        internal void ToggleNodes(){
            if(!Editing)return;
            EditNodes=!EditNodes;
            drag=-1;InsertionMark=null;ClearHold();ClearBranch();dirty=true;
        }
        Style previousStyle;
        internal Pier Selected=>selected;
        internal bool Editing=>editing!=null;
        internal Vector3 Node(int i)=>new Vector3(draft.points[i].x,draftHeight,draft.points[i].y);
        internal Pier Hovered {get;private set;}
        internal void PickFromDefaultTool(){
            Hovered=null;
            if(!confirming&&!Editing&&!HasDraft&&OpenGate())return;
            var mouse=Mouse.current;
            if(confirming||store.Last==null||Editing||HasDraft||(!Active&&!Removing&&m_ToolSystem.activeTool!=m_DefaultToolSystem)||
                mouse==null||!Cam)return;
            var pos=mouse.position.ReadValue();
            if(Controller.OverUI(pos))return;
            var ray=Cam.ScreenPointToRay(pos);
            Hovered=m_ToolSystem.activeTool is BulldozeToolSystem?PickToRemove(ray):store.Pick(ray);
            if(Removing||Active||Hovered==null||!mouse.leftButton.wasPressedThisFrame)return;
            Toggle();selected=Hovered;
        }
        internal void StartNew(){
            ResetEntrance();DrawingEnabled=true;selected=null;style.through=false;Status=Hints.Start;
            ResumeDraft(KeptDrafts.New);
        }
        internal void BeginEdit(){
            if(selected==null)return;
            editing=selected;selected=null;ShowBenches(editing.Id,false);
            previousStyle=style;style.walking=true;
            ClearShapes();
            foreach(var part in editing.Plan.parts)shapes.Add(part.Copy());
            // One set of values for the entrances to come, while every one that stands keeps its own.
            foreach(var part in shapes){part.style.Settle();part.style.climb=shapes[0].style.climb;part.style.entryWidth=shapes[0].style.entryWidth;}
            activeContour=0;style=shapes[0].style.Copy();style.walking=true;MatchCard();
            draft=new Plan{height=editing.Plan.height};liftCm=0;offset=.35f;
            EditNodes=false;drag=-1;InsertionMark=null;ClearHold();ClearBranch();dirty=true;shown=false;
            Status=EditHint;
            untouched=Print();ResumeDraft(editing.Id);
        }
        internal void CancelEdit(){
            if(!Editing)return;
            ClearPreviewRails();
            store.Visible(editing,true);ShowBenches(editing.Id,true);
            selected=editing;editing=null;drag=-1;
            style=previousStyle;previousStyle=null;MatchCard();
            ResetDraft();Status="";
        }
        void EndSelection(){CancelEdit();selected=null;}
    }
}

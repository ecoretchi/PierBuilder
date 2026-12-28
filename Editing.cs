using UnityEngine;
using UnityEngine.InputSystem;
using Game.Tools;

namespace PierBuilder
{
    public partial class PierTool
    {
        Pier selected,editing;
        int drag=-1;
        readonly Vector3[] projected=new Vector3[64];
        Vector2 press;
        internal Vector3? InsertionMark;
        internal bool DrawingEnabled=true;
        internal bool EditNodes { get; private set; }
        string EditHint=>EditNodes?"ЛКМ по линии — новая точка. Тяните узел для перемещения.":"Контур закреплён. Можно менять параметры пирса";
        internal void ToggleNodes(){
            if(!Editing)return;
            EditNodes=!EditNodes;
            drag=-1;InsertionMark=null;dirty=true;
        }
        Style previousStyle;
        internal Pier Selected=>selected;
        internal bool Editing=>editing!=null;
        internal Vector3 Node(int i)=>new Vector3(draft.points[i].x,draft.height,draft.points[i].y);
        internal Pier Hovered {get;private set;}
        internal void PickFromDefaultTool(){
            Hovered=null;
            var mouse=Mouse.current;
            if(confirming||store.Last==null||Editing||Count>0||(!Active&&!Removing&&m_ToolSystem.activeTool!=m_DefaultToolSystem)||
                mouse==null||!Cam)return;
            var pos=mouse.position.ReadValue();
            if(Controller.OverUI(pos))return;
            Hovered=store.Pick(Cam.ScreenPointToRay(pos));
            if(Removing||Active||Hovered==null||!mouse.leftButton.wasPressedThisFrame)return;
            Toggle();selected=Hovered;
        }
        internal void StartNew(){
            ResetEntrance();DrawingEnabled=true;selected=null;style.through=false;Status="Выбери начальную точку";
        }
        internal void BeginEdit(){
            if(selected==null)return;
            editing=selected;selected=null;ShowBenches(editing.Id,false);
            previousStyle=style;style=editing.Style.Copy();style.walking=true;
            draft=editing.Plan.Copy();liftCm=0;offset=.35f;
            EditNodes=false;drag=-1;InsertionMark=null;dirty=true;shown=false;
            Status=EditHint;
        }
        internal void CancelEdit(){
            if(!Editing)return;
            store.Visible(editing,true);ShowBenches(editing.Id,true);
            selected=editing;editing=null;drag=-1;
            style=previousStyle;previousStyle=null;
            ResetDraft();Status="";
        }
        void EndSelection(){CancelEdit();selected=null;}
        void EditInput(Mouse mouse,Vector2 pos,bool blocked){
            InsertionMark=null;
            if(!mouse.leftButton.isPressed)drag=-1;
            if(EditNodes && !blocked && Cam){
                if(drag<0){
                    var camera=Cam;
                    for(int i=0;i<Count;i++)projected[i]=camera.WorldToScreenPoint(Node(i));
                    int handle=EdgePick.Find(draft.points,projected,pos,!camera.orthographic,out int slot,out var point);
                    if(slot>=0)InsertionMark=new Vector3(point.x,draft.height,point.y);
                    if(mouse.leftButton.wasPressedThisFrame){
                        press=pos;drag=handle;
                        if(slot>=0){
                            var a=draft.points[slot-1];
                            style.SplitEdge(slot,(point-a).magnitude/(draft.points[slot%Count]-a).magnitude);
                            draft.points.Insert(slot,point);
                            drag=slot;dirty=true;InsertionMark=null;
                        }else if(handle<0&&Count>=64)Status="Максимум 64 точки";
                    }
                }
                if(drag>=0 && mouse.leftButton.isPressed && (pos-press).sqrMagnitude>=9){
                    var ray=Cam.ScreenPointToRay(pos);
                    if(new Plane(Vector3.up,-draft.height).Raycast(ray,out float distance)){
                        var hit=ray.GetPoint(distance);
                        var q=MoveNode(drag,new Vector2(hit.x,hit.z));
                        if((draft.points[drag]-q).sqrMagnitude>.0001f){
                            draft.points[drag]=q;dirty=true;
                        }
                    }
                }
            }
            if(!dirty)return;
            if(preview==null)preview=new Structure(mats);
            Draw(preview,draft.points,draft.height);
            store.Visible(editing,false);
            Status=style.Error(draft.points)??EditHint;
            dirty=false;
        }
    }
}




using UnityEngine;
using UnityEngine.InputSystem;
using Game.Tools;

namespace PierBuilder
{
    public partial class PierTool
    {
        Pier selected,editing;
        internal int drag=-1;
        readonly Vector3[] projected=new Vector3[PointLimit];
        Vector2 press;
        internal Vector3? InsertionMark;
        internal bool DrawingEnabled=true;
        internal bool EditNodes { get; private set; }
        string EditHint=>EditNodes?(Count>0?"Ставьте точки следующего контура. ЛКМ по первой точке замыкает его.":"ЛКМ — новый контур или точка на линии. Тяните узел. ПКМ по узлу — удалить."):"Контур закреплён. Можно менять параметры пирса";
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
            if(confirming||store.Last==null||Editing||HasDraft||(!Active&&!Removing&&m_ToolSystem.activeTool!=m_DefaultToolSystem)||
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
            previousStyle=style;style.walking=true;
            ClearShapes();
            foreach(var part in editing.Plan.parts)shapes.Add(part.Copy());
            activeContour=0;style=shapes[0].style.Copy();style.walking=true;MatchCard();
            draft=new Plan{height=editing.Plan.height};liftCm=0;offset=.35f;
            EditNodes=false;drag=-1;InsertionMark=null;dirty=true;shown=false;
            Status=EditHint;
        }
        internal void CancelEdit(){
            if(!Editing)return;
            ClearPreviewRails();
            store.Visible(editing,true);ShowBenches(editing.Id,true);
            selected=editing;editing=null;drag=-1;
            style=previousStyle;previousStyle=null;
            ResetDraft();Status="";
        }
        void EndSelection(){CancelEdit();selected=null;}
        void EditInput(Mouse mouse,Vector2 pos,bool blocked){
            InsertionMark=null;
            string notice=null;
            if(!mouse.leftButton.isPressed){drag=-1;dragRing=-1;}
            if(EditNodes && !blocked && Cam){
                if(drag<0){
                    var camera=Cam;
                    int handle=-1,slot=-1,ring=-1;var point=Vector2.zero;float best=16*16;
                    for(int r=0;r<shapes.Count;r++){
                        var nodes=shapes[r].points;
                        if(projected.Length<nodes.Count)continue;
                        for(int i=0;i<nodes.Count;i++)projected[i]=camera.WorldToScreenPoint(new Vector3(nodes[i].x,draft.height,nodes[i].y));
                        int found=EdgePick.Find(nodes,projected,pos,!camera.orthographic,out int foundSlot,out var foundPoint);
                        if(found>=0){
                            float d=((Vector2)projected[found]-pos).sqrMagnitude;
                            if(d<best){best=d;handle=found;slot=-1;ring=r;point=foundPoint;}
                        }else if(foundSlot>=0&&handle<0){
                            ring=r;slot=foundSlot;point=foundPoint;
                        }
                    }
                    if(slot>=0)InsertionMark=new Vector3(point.x,draft.height,point.y);
                    if(mouse.rightButton.wasPressedThisFrame&&handle>=0&&ring>=0){
                        var nodes=shapes[ring].points;
                        if(nodes.Count<=3){notice="Нужно минимум 3 точки";dirty=true;}
                        else{
                            shapes[ring].style.DropPoint(nodes,handle);
                            nodes.RemoveAt(handle);
                            shapes[ring].style.Ensure(nodes.Count);
                            shapes[ring].axis.Clear();
                            InsertionMark=null;dirty=true;
                        }
                    }else if(mouse.leftButton.wasPressedThisFrame){
                        press=pos;drag=handle;dragRing=ring;
                        if(slot>=0&&ring>=0){
                            var nodes=shapes[ring].points;
                            var a=nodes[slot-1];
                            shapes[ring].style.SplitEdge(slot,(point-a).magnitude/(nodes[slot%nodes.Count]-a).magnitude);
                            nodes.Insert(slot,point);
                            shapes[ring].axis.Clear();
                            drag=slot;dirty=true;InsertionMark=null;
                        }else if(handle<0&&ring>=0&&shapes[ring].points.Count>=PointLimit)Status="Максимум "+PointLimit+" точек";
                        else if(handle<0&&slot<0)StartContour(pos);
                    }
                }
                if(drag>=0 && dragRing>=0 && mouse.leftButton.isPressed && (pos-press).sqrMagnitude>=9){
                    var ray=Cam.ScreenPointToRay(pos);
                    if(new Plane(Vector3.up,-draft.height).Raycast(ray,out float distance)){
                        var hit=ray.GetPoint(distance);
                        var nodes=shapes[dragRing].points;
                        var q=MoveNode(drag,new Vector2(hit.x,hit.z),nodes);
                        if((nodes[drag]-q).sqrMagnitude>.0001f){
                            nodes[drag]=q;shapes[dragRing].axis.Clear();dirty=true;
                        }
                    }
                }
            }
            if(!dirty&&(!style.rail||shapes.Count==0||PreviewRailsLive()))return;
            if(preview==null)preview=new Structure(mats);
            DrawPreview(null,draft.height);
            store.Visible(editing,false);
            Status=notice??EditHint;
            dirty=false;
        }
        void StartContour(Vector2 pos){
            var cam=Cam;if(!cam)return;
            var ray=cam.ScreenPointToRay(pos);
            if(!new Plane(Vector3.up,-draft.height).Raycast(ray,out float distance))return;
            BeginNextContour();
            var q=SnapContour(Match(ray.GetPoint(distance).xz()));
            draft.points.Add(q);
            top=new Vector3(q.x,draft.height,q.y);
            shown=true;segment=0;dirty=true;Status=EditHint;
        }
    }
}




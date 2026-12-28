using UnityEngine;
using UnityEngine.InputSystem;
using Game.Tools;

namespace PierBuilder
{
    public partial class PierTool
    {
        Pier selected,editing;
        internal int drag=-1;
        internal int branchRing=-1,branchIndex=-1;
        internal bool branchHover;
        int bornRing=-1,bornIndex=-1;
        Vector2 branchAxis,branchAxis2;
        readonly Vector3[] projected=new Vector3[PointLimit];
        Vector2 press;
        internal Vector3? InsertionMark;
        internal bool DrawingEnabled=true;
        internal bool EditNodes { get; private set; }
        string EditHint=>EditNodes?(Count>0?"Ставьте точки следующего контура. ЛКМ по первой точке замыкает его.":"ЛКМ — новый контур или точка на линии. Тяните узел. ПКМ по узлу — удалить."):"Контур закреплён. Можно менять параметры пирса";
        internal void ToggleNodes(){
            if(!Editing)return;
            EditNodes=!EditNodes;
            drag=-1;InsertionMark=null;ClearBranch();dirty=true;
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
            EditNodes=false;drag=-1;InsertionMark=null;ClearBranch();dirty=true;shown=false;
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
            if(!mouse.leftButton.isPressed){
                drag=-1;dragRing=-1;
                if(bornRing>=0){branchRing=bornRing;branchIndex=bornIndex;bornRing=-1;bornIndex=-1;dirty=true;}
            }
            branchHover=false;shown=false;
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
                            SelectContour(ring);
                            shapes[ring].style.DropPoint(nodes,handle);
                            nodes.RemoveAt(handle);
                            shapes[ring].style.Ensure(nodes.Count);style=shapes[ring].style.Copy();
                            shapes[ring].axis.Clear();
                            DropBranch(ring,handle);
                            InsertionMark=null;dirty=true;
                        }
                    }else if(mouse.leftButton.wasPressedThisFrame){
                        if(ring>=0&&ring!=activeContour)SelectContour(ring);
                        press=pos;drag=handle;dragRing=ring;
                        if(slot>=0&&ring>=0){
                            var nodes=shapes[ring].points;
                            var a=nodes[slot-1];
                            shapes[ring].style.SplitEdge(slot,(point-a).magnitude/(nodes[slot%nodes.Count]-a).magnitude);
                            style=shapes[ring].style.Copy();
                            nodes.Insert(slot,point);
                            shapes[ring].axis.Clear();
                            if(branchRing==ring&&branchIndex>=slot)branchIndex++;
                            bornRing=ring;bornIndex=slot;
                            int around=nodes.Count;
                            branchAxis=nodes[(slot+1)%around]-nodes[(slot+around-1)%around];
                            branchAxis2=default;
                            drag=slot;dirty=true;InsertionMark=null;
                        }else if(handle>=0&&branchRing==ring&&branchIndex==handle){
                            branchHover=true;
                        }else if(handle<0&&ring>=0&&shapes[ring].points.Count>=PointLimit)Status="Максимум "+PointLimit+" точек";
                        else if(handle<0&&slot<0){
                            if(branchRing>=0)CommitBranch(pos);
                            else if(!PickContour(pos))StartContour(pos);
                        }
                    }
                }
                if(branchRing>=0&&branchIndex>=0&&branchRing<shapes.Count&&branchIndex<shapes[branchRing].points.Count){
                    var camera=Cam;
                    var node=shapes[branchRing].points[branchIndex];
                    var screen=camera.WorldToScreenPoint(new Vector3(node.x,draft.height,node.y));
                    branchHover=screen.z>0&&((Vector2)screen-pos).sqrMagnitude<=16*16;
                }
                if(branchRing>=0&&!branchHover&&drag<0)AimBranch(pos);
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
        void ClearBranch(){branchRing=-1;branchIndex=-1;branchHover=false;bornRing=-1;bornIndex=-1;branchAxis=branchAxis2=default;}
        void DropBranch(int ring,int handle){
            if(bornRing==ring){
                if(handle==bornIndex){bornRing=-1;bornIndex=-1;}
                else if(handle<bornIndex)bornIndex--;
            }
            if(branchRing!=ring)return;
            if(handle==branchIndex)ClearBranch();
            else if(handle<branchIndex)branchIndex--;
        }
        bool TryBranch(out Vector2 point){
            point=default;
            if(branchRing<0||branchIndex<0||branchRing>=shapes.Count||branchIndex>=shapes[branchRing].points.Count)return false;
            point=shapes[branchRing].points[branchIndex];
            return true;
        }
        void AimBranch(Vector2 pos){
            if(!TryBranch(out var from))return;
            var ray=Cam.ScreenPointToRay(pos);
            if(!new Plane(Vector3.up,-draft.height).Raycast(ray,out float distance))return;
            var axis=branchAxis;var axis2=branchAxis2;
            if(axis.sqrMagnitude<.0001f)TakeContourAxis(from,out axis,out axis2);
            var q=AimFrom(from,ray.GetPoint(distance).xz(),axis,axis2);
            segment=(q-from).magnitude;
            top=new Vector3(q.x,draft.height,q.y);
            foot=top;
            shown=true;
        }
        void CommitBranch(Vector2 pos){
            if(!TryBranch(out var from)){StartContour(pos);return;}
            var ray=Cam.ScreenPointToRay(pos);
            if(!new Plane(Vector3.up,-draft.height).Raycast(ray,out float distance))return;
            var axis=branchAxis;var axis2=branchAxis2;
            if(axis.sqrMagnitude<.0001f)TakeContourAxis(from,out axis,out axis2);
            var q=AimFrom(from,ray.GetPoint(distance).xz(),axis,axis2);
            if((q-from).magnitude<.3f){Status="Слишком близко к последней точке";return;}
            BeginNextContour();
            draft.points.Add(from);
            draft.points.Add(q);
            ClearBranch();
            top=new Vector3(q.x,draft.height,q.y);
            shown=true;segment=0;dirty=true;Status=EditHint;
        }
        void StartContour(Vector2 pos){
            var cam=Cam;if(!cam)return;
            var ray=cam.ScreenPointToRay(pos);
            if(!new Plane(Vector3.up,-draft.height).Raycast(ray,out float distance))return;
            BeginNextContour();
            var raw=ray.GetPoint(distance).xz();
            var matched=Match(raw);
            var q=SnapContour(matched);
            draft.points.Add(q);
            RememberStart(q);
            top=new Vector3(q.x,draft.height,q.y);
            shown=true;segment=0;dirty=true;Status=EditHint;
        }
    }
}




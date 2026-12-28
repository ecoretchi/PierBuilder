using Game;
using Game.Tools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PierBuilder
{
    public sealed partial class PierBulldoze : GameSystemBase
    {
        protected override void OnUpdate()=>PierTool.Instance?.CheckBulldozer();
    }
    public partial class PierTool
    {
        bool confirming,removeNow;
        internal int removingContour=-1;
        void AskContourRemoval(int index){
            if(index<0||index>=shapes.Count||selected!=null)return;
            AskRemoval();
            removingContour=index;
        }
        BulldozeToolSystem bulldozer;
        internal bool Removing=>confirming||m_ToolSystem.activeTool is BulldozeToolSystem;
        internal void CheckBulldozer(){
            if(!Ready||!(m_ToolSystem.activeTool is BulldozeToolSystem tool)||store.Last==null)return;
            var mouse=Mouse.current;
            if(mouse==null||!mouse.leftButton.wasPressedThisFrame)return;
            var pos=mouse.position.ReadValue();
            if(Controller.OverUI(pos))return;
            var item=store.Pick(Cam.ScreenPointToRay(pos));
            if(item==null)return;
            m_ToolSystem.activeTool=this;
            if(!Active)return;
            selected=item;bulldozer=tool;AskRemoval();
        }
        void AskRemoval(){
            if(selected==null&&!Editing&&!HasDraft)return;
            removingContour=-1;confirming=true;removeNow=false;requestFinish=false;drag=-1;shown=false;
            Controller.hover=false;
        }
        void ResolveRemoval(bool remove){
            var previous=bulldozer;
            confirming=false;removeNow=false;bulldozer=null;Controller.hover=false;
            int index=removingContour;
            removingContour=-1;
            if(index>=0){
                if(remove)DropContour(index);
                return;
            }
            if(remove){
                var target=selected??editing;
                if(Editing)CancelEdit();
                if(target!=null){Retire(target.Id);store.Remove(target);}
                ResetDraft();StartNew();
            }
            if(previous!=null)m_ToolSystem.activeTool=previous;
        }
    }
}

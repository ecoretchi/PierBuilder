using Colossal.UI.Binding;
using Game.UI;
using UnityEngine;
using Game.Prefabs;
using System.Globalization;
namespace PierBuilder
{
    public partial class PierUI : UISystemBase
    {
        ValueBinding<string> binding;
        string previous;
        protected override void OnCreate(){
            base.OnCreate();
            AddBinding(binding=new ValueBinding<string>("PierBuilder","state","{}"));
            AddBinding(new TriggerBinding<string>("PierBuilder","action",Dispatch));
        }
        void Dispatch(string action){
            var t=PierTool.Instance;
            if(t!=null && t.Ready)t.Command(action);
        }
        protected override void OnUpdate(){
            base.OnUpdate();
            var t=PierTool.Instance;
            string json=t!=null && t.Ready?t.State():"{}";
            if(json!=previous){binding.Update(json);previous=json;}
        }
    }
    public partial class PierTool
    {
        [System.Serializable] class UiState {
            public bool placing,confirming,fromBulldozer,drawing,ready=true,active,editing,editNodes,right,grid,magnet,guides;
            public bool edge,road,objectSide,zone;
            public int liftCm,liftStep,lengthStep,selected,count,price,due,upkeep,attraction,leisure;
            public string service,warning;
            public int benches,seats,piles,deckCost,railCost,furnitureCost;
            public bool unlimited;
            public float area,height;
            public string status,surface;
            public Style style;
            public RailChoice[] railTypes;
        }
        internal string State(){
            var plan=selected?.Plan??draft;
            var quote=ParkQuote.Calculate(plan.points,selected?.Style??style);
            return Newtonsoft.Json.JsonConvert.SerializeObject(new UiState{
                warning=GateWarning(),benches=selected==null?0:store.View(selected).Benches,seats=selected==null?0:store.View(selected).Seats,piles=selected==null?0:store.View(selected).Piles,
                deckCost=quote.deckCost,railCost=quote.railCost,furnitureCost=quote.furnitureCost,
                service=ServiceStatus(),price=quote.price,due=UnityEngine.Mathf.Max(0,quote.price-Paid()),upkeep=quote.upkeep,leisure=quote.leisure,attraction=quote.attraction,unlimited=FreePlay(),
                liftCm=liftCm,liftStep=LiftSteps[liftIndex],lengthStep=lengthStep,placing=placing,confirming=confirming,fromBulldozer=bulldozer!=null,drawing=DrawingEnabled,active=Active,editing=Editing,editNodes=EditNodes,right=right,grid=grid,magnet=magnet,guides=guides,
                edge=EnabledSnap(Game.Tools.Snap.ExistingGeometry),road=EnabledSnap(Game.Tools.Snap.NetSide),
                objectSide=EnabledSnap(Game.Tools.Snap.ObjectSide),zone=EnabledSnap(Game.Tools.Snap.ZoneGrid),
                selected=selected?.Id??0,count=selected?.Plan.points.Count??Count,
                area=selected?.Area??quote.area,height=selected?.Plan.height??draft.height,
                status=Status,surface=SurfaceStatus(),style=selected?.Style??style,railTypes=RailChoices()
            });
        }
        internal void Command(string command){
            if(command=="over"||command=="out"){Controller.hover=command=="over";return;}
            if(confirming){
                if(command=="confirm")removeNow=true;
                if(command=="cancelRemove")ResolveRemoval(false);
                return;
            }
            if(command=="toggle"){Controller.hover=false;Toggle();return;}
            if(!Active)return;
            if(command=="remove"){AskRemoval();return;}
            if(command=="edit"||command=="new"||command=="finish")Controller.hover=false;
            if(selected!=null){
                switch(command){
                    case "surface":attachId=selected.Id;break;
                    case "edit":BeginEdit();break;
                    case "new":StartNew();break;


                }
                return;
            }
            var parts=command.Split(':');
            if(parts[0]=="railType"&&parts.Length>1&&RailPath.NetworkFence(parts[1])){
                style.rail=true;style.railFence=parts[1];dirty=true;return;
            }
            float v=0;
            if(parts.Length>1 && (!float.TryParse(parts[1],NumberStyles.Float,CultureInfo.InvariantCulture,out v)||float.IsNaN(v)||float.IsInfinity(v)))return;
            switch(parts[0]){
                case "finish":requestFinish=true;break;
                case "entrance":SetPlacement(!placing);break;
                case "nodes":
                    if(placing)SetPlacement(false);
                    if(Editing)ToggleNodes();
                    else DrawingEnabled=!DrawingEnabled;
                    break;
                case "back":if(placing)SetPlacement(false);else if(Editing)CancelEdit();else Undo();break;
                case "liftStep":liftIndex=(liftIndex+1)%LiftSteps.Length;break;
                case "up":Raise(1);break;
                case "down":Raise(-1);break;
                case "reset":style.Ensure();style=new Style{park=style.park,entryEdge=style.entryEdge,entryT=style.entryT,openEntry=style.openEntry,entries=style.Copy().entries};break;
                case "attraction":style.attraction=v==0?0:10*Mathf.Clamp(Mathf.RoundToInt(v/10),1,4);break;
                case "park":style.park=!style.park;if(style.park){style.Ensure();if(!style.openEntry){style.entries.Add(new Opening());style.Ensure();}}break;
                case "rail":style.rail=!style.rail;break;
                case "openEntry":style.openEntry=!style.openEntry;break;
                case "entryWidth":style.entryWidth=Mathf.Clamp(v,1,12);break;
                case "seating":if(v==1||v==2||v==4||v==8)style.seating^=(int)v;break;
                case "randomSeats":
                    style.randomSeats=!style.randomSeats;
                    if(style.randomSeats)style.furnitureSeed=System.Environment.TickCount;
                    break;
                case "railHeight":style.railHeight=Mathf.Clamp(v,.5f,1.6f);break;
                case "seatSpacing":style.seatSpacing=Mathf.Clamp(v,2.5f,15);break;
                case "width":style.width=Style.Centimeters(v,20,150);break;
                case "gap":style.gap=Style.Centimeters(v,1,10);break;
                case "tone":style.tone=Mathf.RoundToInt(Mathf.Clamp(v,-50,50));break;
                case "rim":style.rim=Mathf.Clamp(v,0,1.5f);break;
                case "thickness":style.thickness=Mathf.Clamp(v,.04f,.4f);break;
                case "braceHeight":style.braceHeight=Mathf.Clamp(v,.5f,4.5f);break;
                case "braces":style.braces=!style.braces;break;
                case "posts":style.posts=!style.posts;break;
                case "spacing":style.spacing=Mathf.Clamp(v,2,12);break;
                case "diameter":style.diameter=Mathf.Clamp(v,.15f,.8f);break;
                case "color":style.color=Mathf.Clamp((int)v,0,5);break;
                case "variation":style.variation=!style.variation;break;
                case "edge":ChangeSnap(Game.Tools.Snap.ExistingGeometry);break;
                case "road":ChangeSnap(Game.Tools.Snap.NetSide);break;
                case "objectSide":ChangeSnap(Game.Tools.Snap.ObjectSide);break;
                case "zone":ChangeSnap(Game.Tools.Snap.ZoneGrid);break;
                case "right":ChangeSnap(Game.Tools.Snap.StraightDirection);break;
                case "magnet":magnet=!magnet;break;
                case "lengthStep":lengthStep=Mathf.Clamp(Mathf.RoundToInt(v),1,8);grid=true;break;
                case "grid":grid=!grid;break;
                case "guides":ChangeSnap(Game.Tools.Snap.GuideLines);break;
            }
            dirty=true;
        }
    }
}



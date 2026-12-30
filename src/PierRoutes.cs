using Game;
using Game.Tools;
using Unity.Entities;

namespace PierBuilder
{
    // The game draws the ways of everybody who goes to the selected building. The building of a pier is hidden and never selected,
    // because that would open the game's own panel over the card. So it is the selected one only while the game looks for the ways.
    public partial class PierTool
    {
        // One switch for the piers and all buildings of the game, as its own button has it.
        TrafficRoutesSystem Ways=>World.GetOrCreateSystemManaged<TrafficRoutesSystem>();
        void ToggleRoutes(){Ways.routesVisible=!Ways.routesVisible;}
        internal Entity ShownGate=>Active&&selected!=null?GateOf(selected.Id):Entity.Null;
    }

    public partial class PierRoutesOn : GameSystemBase
    {
        ToolSystem tools;TrafficRoutesSystem ways;
        Entity selected;int index;bool swapped;
        protected override void OnCreate(){
            base.OnCreate();
            tools=World.GetOrCreateSystemManaged<ToolSystem>();
            ways=World.GetOrCreateSystemManaged<TrafficRoutesSystem>();
        }
        protected override void OnUpdate(){
            if(!ways.routesVisible)return;
            var gate=PierTool.Instance?.ShownGate??Entity.Null;
            if(gate==Entity.Null)return;
            selected=tools.selected;index=tools.selectedIndex;swapped=true;
            tools.selected=gate;tools.selectedIndex=-1;
        }
        internal void Restore(){
            if(!swapped)return;
            swapped=false;
            tools.selected=selected;tools.selectedIndex=index;
        }
    }

    public partial class PierRoutesOff : GameSystemBase
    {
        PierRoutesOn on;
        protected override void OnCreate(){base.OnCreate();on=World.GetOrCreateSystemManaged<PierRoutesOn>();}
        protected override void OnUpdate(){on.Restore();}
    }
}

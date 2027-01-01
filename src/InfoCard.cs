using Game.UI.Tooltip;
using Game.UI.Localization;
namespace PierBuilder
{
    public sealed partial class PierMeasurement : TooltipSystemBase
    {
        readonly StringTooltip height=new StringTooltip{path="PierBuilder.height"};
        readonly StringTooltip length=new StringTooltip{path="PierBuilder.length"};
        protected override void OnUpdate(){
            var t=PierTool.Instance;
            if(t==null||!t.Ready||!t.Active||t.Selected!=null||t.Hovered!=null||
               t.Placing||!t.shown||Controller.OverUI())return;
            height.value=LocalizedString.Value(Words.Of($"До грунта  {t.top.y-t.foot.y:F2} м"));
            length.value=LocalizedString.Value(Words.Of(t.closing?(t.pathMode?"ЛКМ — завершить дорожку":"ЛКМ — замкнуть пирс"):$"{t.segment:F1} м  {t.SnapLabel}"));
            AddMouseTooltip(height);AddMouseTooltip(length);
        }
    }
}

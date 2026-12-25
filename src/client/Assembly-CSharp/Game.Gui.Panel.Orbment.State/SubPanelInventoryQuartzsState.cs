using Game.Gui.Component.Orbment.Common;

namespace Game.Gui.Panel.Orbment.State
{
	public sealed class SubPanelInventoryQuartzsState : PanelStateBase
	{
		public bool IsSlotSelecting => SelectingSlot != null;

		public bool IsQuartzSelecting => IsSlotSelecting && SelectingSlot.Quartz.Quartz != null;

		public UISlotBase SelectingSlot { get; set; }

		public UIQuartzBase SelectingQuartz => (!IsQuartzSelecting) ? null : SelectingSlot.Quartz;
	}
}

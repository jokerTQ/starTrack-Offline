using Game.Gui.Component.Orbment.Common;

namespace Game.Gui.Panel.Orbment.State
{
	public sealed class SubPanelOrbmentSlotsState : PanelStateBase
	{
		public bool IsSlotSelecting => SelectingSlot != null;

		public UISlotBase SelectingSlot { get; set; }
	}
}

using System;
using Game.Core.Extension;
using Game.Gui.Component.Orbment.Common;

namespace Game.Gui.Panel.Orbment.State
{
	public sealed class SubPanelOrbmentQuartzsState : PanelStateBase
	{
		private UISlotBase _selectingSlot;

		private UISlotBase _switchSlot;

		public Action OnSelectingSlotChanged { get; set; }

		public Action OnSwitchSlotChanged { get; set; }

		public bool IsSlotSelecting => SelectingSlot != null;

		public bool IsSlotSwitching => SwitchingSlot != null;

		public bool IsQuartzSelecting => IsSlotSelecting && SelectingSlot.Quartz.Quartz != null;

		public bool IsQuartzSwitching => (bool)SwitchingSlot && SwitchingSlot.Quartz.Quartz != null;

		public UISlotBase SelectingSlot
		{
			get
			{
				return _selectingSlot;
			}
			set
			{
				Update(ref _selectingSlot, value, OnSelectingSlotChanged);
			}
		}

		public UISlotBase SwitchingSlot
		{
			get
			{
				return _switchSlot;
			}
			set
			{
				Update(ref _switchSlot, value, OnSwitchSlotChanged);
			}
		}

		public UIQuartzBase SelectingQuartz => (!IsQuartzSelecting) ? null : SelectingSlot.Quartz;

		public UIQuartzBase SwitchingQuartz => (!IsQuartzSwitching) ? null : SwitchingSlot.Quartz;

		private void Update<T>(ref T target, T value, Action cb)
		{
			bool flag = !object.Equals(target, value);
			target = value;
			if (flag)
			{
				cb.SafeInvoke();
			}
		}
	}
}

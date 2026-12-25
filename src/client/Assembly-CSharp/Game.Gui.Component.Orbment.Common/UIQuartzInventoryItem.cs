using System.Collections.Generic;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[RequireComponent(typeof(UIQuartzInventorySlot))]
	public class UIQuartzInventoryItem : UIPageViewItemBase<Quartz>
	{
		private UIQuartzInventorySlot _slot;

		private UIToggle _toggle;

		public UIQuartzInventorySlot Slot
		{
			get
			{
				if (_slot == null)
				{
					_slot = GetComponent<UIQuartzInventorySlot>();
				}
				return _slot;
			}
		}

		public bool ToggleState
		{
			get
			{
				return Toggle != null && Toggle.value;
			}
			set
			{
				if (Toggle != null)
				{
					bool optionCanBeNone = Toggle.optionCanBeNone;
					Toggle.optionCanBeNone = true;
					Toggle.value = value;
					Toggle.optionCanBeNone = optionCanBeNone;
					if ((bool)_slot.highlight)
					{
						_slot.highlight.SetActive(value);
					}
					Toggle.onChange.Clear();
					EventDelegate.Add(Toggle.onChange, OnToggleChanged);
				}
			}
		}

		private UIToggle Toggle
		{
			get
			{
				if (_toggle == null)
				{
					_toggle = GetComponent<UIToggle>();
				}
				return _toggle;
			}
		}

		public override void OnSetData()
		{
			Slot.Quartz.Quartz = Data;
			base.gameObject.SetGoActive(bActive: true);
			if (Slot.Quartz.Quartz.Type != QuartzType.Master)
			{
				return;
			}
			Transform transform = base.transform.FindChild("_Equipped");
			List<Quartz> quartzsByType = OrbmentUtil.GetQuartzsByType(QuartzType.Master);
			if (transform != null)
			{
				transform.gameObject.SetActive(quartzsByType.Find((Quartz x) => x.Item.UId.Equals(Slot.Quartz.Quartz.Item.UId)) == null);
			}
			Transform transform2 = base.transform.FindChild("Label_Indicator");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(Slot.Quartz.Quartz.IsUpgradable());
			}
		}

		public override void OnCancelData()
		{
			Slot.Quartz.Quartz = null;
			base.gameObject.SetGoActive(bActive: false);
		}

		public void OnToggleChanged()
		{
			if ((bool)_slot.highlight)
			{
				_slot.highlight.SetActive(Toggle.value);
			}
		}
	}
}

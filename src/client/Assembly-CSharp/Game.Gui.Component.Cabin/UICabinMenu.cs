using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UICabinMenu : UICabinBase
	{
		[SerializeField]
		private UIButton bridgeButton;

		[SerializeField]
		private UIButton pruchaseButton;

		[SerializeField]
		private UIButton inventoryButton;

		[SerializeField]
		private UIButton removeButton;

		[SerializeField]
		private UIButton returnButton;

		private void Awake()
		{
			isHideing = false;
		}

		public void AddBridgeButtonOnClickCallback(EventDelegate.Callback callback)
		{
			if (!(bridgeButton == null))
			{
				EventDelegate.Add(bridgeButton.onClick, callback);
			}
		}

		public void RemoveBridgeButtonOnClickCallback(EventDelegate.Callback callback)
		{
			if (!(bridgeButton == null))
			{
				EventDelegate.Remove(bridgeButton.onClick, callback);
			}
		}

		public void AddOnClickPurchaseButtonCB(EventDelegate.Callback callback)
		{
			if (!(pruchaseButton == null))
			{
				EventDelegate.Add(pruchaseButton.onClick, callback);
			}
		}

		public void AddOnClickInventoryButtonCB(EventDelegate.Callback callback)
		{
			if (!(inventoryButton == null))
			{
				EventDelegate.Add(inventoryButton.onClick, callback);
			}
		}

		public void AddOnClickRemoveButtonCB(EventDelegate.Callback callback)
		{
			if ((bool)removeButton)
			{
				EventDelegate.Add(removeButton.onClick, callback);
			}
		}

		public void RemoveOnClickRemoveButtonCB(EventDelegate.Callback callback)
		{
			EventDelegate.Remove(removeButton.onClick, callback);
		}

		public void AddReturnButtonOnClickCallback(EventDelegate.Callback callback)
		{
			EventDelegate.Add(returnButton.onClick, callback);
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.AP;
using Game.Item;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelAp : PanelBase
	{
		private List<UIOptionBase> _options;

		public UIPanel uiPanel { get; private set; }

		public void CloseCB()
		{
			BR.GCorePanelMgr.ClosePanel("panel_aprecharge");
		}

		protected override void OnPanelAwake()
		{
			uiPanel = GetComponent<UIPanel>();
			_options = new List<UIOptionBase>(GetComponentsInChildren<UIOptionBase>());
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			UpdateData();
			PlayTweens(base.gameObject, 1);
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(9, OnChange);
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(8, OnUseApItemComplete);
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(7, OnBuyApItemComplete);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnChange);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnChange);
		}

		protected override void OnPanelDisable()
		{
			SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(9, OnChange);
			SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(8, OnUseApItemComplete);
			SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(7, OnBuyApItemComplete);
			SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnChange);
			SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnChange);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnChange(EventBase e)
		{
			UpdateData();
		}

		private void OnUseApItemComplete(ShopEvent evt)
		{
			ShopRpcMessageArgs shopRpcMessageArgs = (ShopRpcMessageArgs)evt.EventArgs;
			if (shopRpcMessageArgs.Message == ShopRpcMessage.ModifyAmount)
			{
				R_DesignTextForm textForm = RTDesignUtil.TextForm;
				string text = textForm.GetText(75);
				BR.GSceneMgr.ShowConfirmMsg(text, null);
			}
		}

		private void OnBuyApItemComplete(ShopEvent evt)
		{
			ShopRpcMessageArgs shopRpcMessageArgs = (ShopRpcMessageArgs)evt.EventArgs;
			if (shopRpcMessageArgs.Message == ShopRpcMessage.ModifyAmount)
			{
				R_DesignTextForm textForm = RTDesignUtil.TextForm;
				string text = textForm.GetText(76);
				BR.GSceneMgr.ShowConfirmMsg(text, null);
			}
		}

		private void UpdateData()
		{
			for (int i = 0; i < _options.Count; i++)
			{
				ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(_options[i].ItemID);
				itemStruct.Amount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(_options[i].ItemID);
				_options[i].SetData(new ApItem(itemStruct));
			}
		}

		private void PlayTweens(GameObject target, int id, Action cb = null)
		{
			UITweener[] componentsInChildren = target.GetComponentsInChildren<UITweener>();
			if (componentsInChildren != null)
			{
				AddCallBack(componentsInChildren, id, cb);
				foreach (UITweener uITweener in componentsInChildren)
				{
					if (uITweener.tweenGroup == id)
					{
						uITweener.ResetToBeginning();
						uITweener.Play(forward: true);
					}
				}
			}
			else
			{
				cb.SafeInvoke();
			}
		}

		private void AddCallBack(IList tweens, int id, Action cb)
		{
			if (cb == null)
			{
				return;
			}
			UITweener uITweener = null;
			float num = 0f;
			for (int i = 0; i < tweens.Count; i++)
			{
				UITweener uITweener2 = (UITweener)tweens[i];
				if (uITweener2.tweenGroup == id && uITweener2.delay + uITweener2.duration > num)
				{
					uITweener = uITweener2;
					num = uITweener2.delay + uITweener2.duration;
				}
			}
			if ((bool)uITweener)
			{
				EventDelegate eventDelegate = new EventDelegate(cb.Invoke);
				eventDelegate.oneShot = true;
				uITweener.AddOnFinished(eventDelegate);
			}
		}
	}
}

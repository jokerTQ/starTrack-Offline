using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Inventory;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelInventory : PanelBase
	{
		[SerializeField]
		private UIPrepareInventory _uiPrepareInventory;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private readonly int tweenPlayEnter = 1;

		private readonly int tweenPlayStorageStart = 21;

		private readonly int tweenPlayStorageEnd = 29;

		private readonly int tweenPlayExit = 99;

		protected override bool IsUseCommBackground => true;

		protected override bool IsCommBgClipping => true;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnBackpackChange);
			_uiPrepareInventory.Reset();
			if (_uiTweens.ContainsKey(tweenPlayEnter))
			{
				_uiTweens[tweenPlayEnter].Play(forward: true);
			}
			if (_uiTweens.ContainsKey(tweenPlayStorageStart))
			{
				_uiTweens[tweenPlayStorageStart].Play(forward: true);
			}
			BR.GPanelMgr.PushReturnEvent(Back);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnBackpackChange);
			}
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
			EventDelegate.Add(_uiTweens[tweenPlayStorageEnd].onFinished, StorageEnd, oneShot: false);
			EventDelegate.Add(_uiTweens[tweenPlayExit].onFinished, BackOnFinished, oneShot: false);
		}

		private void OnBackpackChange(BackpackEvent e)
		{
			ClientBackpackType clientBackpackType = (ClientBackpackType)(int)e.EventArgs;
			switch (clientBackpackType)
			{
			case ClientBackpackType.DungeonNormal:
				_uiPrepareInventory.SetBackpack();
				_uiPrepareInventory.SetStorage();
				return;
			case ClientBackpackType.StorageNormal:
			case ClientBackpackType.StorageEquipment:
			case ClientBackpackType.StorageMaterial:
			case ClientBackpackType.Remains:
				_uiPrepareInventory.SetStorage();
				_uiPrepareInventory.SetBackpack();
				return;
			}
			if (clientBackpackType >= ClientBackpackType.StorageWeapon && clientBackpackType <= ClientBackpackType.StorageQuartz)
			{
				_uiPrepareInventory.SetStorage();
				_uiPrepareInventory.SetBackpack();
			}
		}

		private void Back()
		{
			if (_uiTweens.ContainsKey(tweenPlayStorageEnd))
			{
				_uiTweens[tweenPlayStorageEnd].Play(forward: true);
			}
			DoDisableCommBackground();
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		private void StorageEnd()
		{
			if (_uiTweens.ContainsKey(tweenPlayExit))
			{
				_uiTweens[tweenPlayExit].Play(forward: true);
			}
		}

		private void BackOnFinished()
		{
			BR.GCorePanelMgr.ClosePanel("panel_inventory");
		}
	}
}

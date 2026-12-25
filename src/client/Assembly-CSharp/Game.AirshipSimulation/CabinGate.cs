#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Level;
using Game.Res;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class CabinGate : MonoBehaviour
	{
		private static bool enableAudioPlay;

		public CabinModleType cabinModleType;

		public Airship AirshipRef;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private int _gateSize;

		[SerializeField]
		private GameObject _fxLayer;

		private BoxCollider boxCollider;

		private bool _isRemote;

		private bool _isEnable;

		private int gateSlotID = -1;

		public static bool EnableAudioPlay
		{
			get
			{
				return enableAudioPlay;
			}
			set
			{
				enableAudioPlay = value;
			}
		}

		public bool IsEnable => _isEnable;

		public Action OnClose { get; set; }

		public int GateSlotID => gateSlotID;

		private void OnDisable()
		{
			if (OnClose != null)
			{
				OnClose();
				OnClose = null;
			}
		}

		private void Awake()
		{
			boxCollider = GetComponent<BoxCollider>();
			RevertCabinsLayerMask();
		}

		private void Start()
		{
			if (!GameRuntime.IsDevelopmentMode)
			{
				AirshipRef = SingletonBase<PlayerAirship>.Instance.currentAirship;
				gateSlotID = AirshipRef.MyCabinCtrl.CabinGates.IndexOf(this) + 1;
			}
		}

		public void Enable()
		{
			if (enableAudioPlay)
			{
				AirshipRef.PlayUnlockGateAudio();
			}
			_animator.Play("greenlight");
			_isEnable = true;
		}

		public void Disable()
		{
			_animator.Play("redlight");
			_isEnable = false;
		}

		public void Open()
		{
			if (enableAudioPlay)
			{
				AirshipRef.PlayOpenGateAudio();
			}
			_animator.Play("open");
			_isEnable = true;
			boxCollider.enabled = false;
			UIRemoteObject component = GetComponent<UIRemoteObject>();
			if (component != null)
			{
				component.enabled = false;
			}
		}

		public void Close(Action callback = null)
		{
			Log.Debug("Cabin close");
			if (enableAudioPlay)
			{
				AirshipRef.PlayCloseGateAudio();
			}
			_animator.Play("close");
			boxCollider.enabled = true;
			OnClose = callback;
			Timing.RunCoroutine(WaitCabinClose());
		}

		private IEnumerator<float> WaitCabinClose()
		{
			AnimatorStateInfo animatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			float timer2 = 0f;
			while (!animatorStateInfo.IsName("close"))
			{
				animatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
				timer2 += Time.deltaTime;
				if (timer2 > 5f)
				{
					Log.Warn("IsName waiting time out.");
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			timer2 = 0f;
			while (!_animator.IsStateFinished("close"))
			{
				timer2 += Time.deltaTime;
				if (timer2 > 5f)
				{
					Log.Warn("IsStateFinished waiting time out.");
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			UIRemoteObject remoteObject = GetComponent<UIRemoteObject>();
			if (remoteObject != null)
			{
				remoteObject.enabled = true;
			}
			if (OnClose != null)
			{
				OnClose();
				OnClose = null;
			}
		}

		private void OnClick()
		{
			if (GameRuntime.IsDevelopmentMode)
			{
				return;
			}
			AirshipRef.MyCabinCtrl.CabinSelectFX(base.transform, AirshipCabinPointFxCtrl.Info.Unlock, Show: false, 0f);
			if (_isEnable)
			{
				if (AirshipRef.BuildMode == AirshipBuildMode.Not)
				{
					ShowPurchaseOrInventoryUI();
				}
			}
			else if (AirshipRef.BuildMode == AirshipBuildMode.Not)
			{
				int iRowId = AirshipRef.MyCabinCtrl.GetUnlookGabinGateCount() + 1;
				R_DesignCabinUnlockRow row = RTDesignUtil.CabinUnlockForm.GetRow(iRowId);
				if (row.UnlockPrice == 0)
				{
					Log.Debug("Cabin gate unlock price ID = 0");
				}
				if (UnlockCabinGateLvDemand(row))
				{
					UnlockCabinGateItemDemand(row);
				}
			}
		}

		private void OnDrag(Vector2 delta)
		{
			if (!(AirshipRef == null))
			{
				AirshipRef.OnDrag(delta);
			}
		}

		private void OnPress(bool pressed)
		{
			if (!(AirshipRef == null))
			{
				AirshipRef.OnPress(pressed);
			}
		}

		private void Remote(bool isRemote)
		{
			_isRemote = isRemote;
		}

		private void OnHover(bool hover)
		{
			if (!hover || GameRuntime.IsDevelopmentMode || AirshipRef == null)
			{
				return;
			}
			switch (AirshipRef.BuildMode)
			{
			case AirshipBuildMode.Not:
				if (_isEnable)
				{
					AirshipRef.MyCabinCtrl.CabinSelectFX(base.transform, AirshipCabinPointFxCtrl.Info.Build, hover, 0f);
				}
				else
				{
					AirshipRef.MyCabinCtrl.CabinSelectFX(base.transform, AirshipCabinPointFxCtrl.Info.Unlock, hover, 0f);
				}
				break;
			case AirshipBuildMode.CabinIn:
			case AirshipBuildMode.BuyCabinIn:
				if (!_isEnable || AirshipRef.CurWorkingcabinModleType != cabinModleType)
				{
					return;
				}
				AirshipRef.MyCabinCtrl.CabinSelectFX(base.transform, AirshipCabinPointFxCtrl.Info.Build, hover, 0f);
				break;
			}
			if (_isRemote && AirshipRef != null)
			{
				AirshipRef.PlayCameraAlignmentCabin(base.transform.parent, null);
			}
			_isRemote = false;
		}

		private void ShowPurchaseOrInventoryUI()
		{
			AirshipRef.ShowCabinGateMask(gateSlotID);
			PanelUtil.CheckToLaunchPanel("panel_cabin_modify", PanelAnchor.Center, OnGetCabinModify, PanelControlOption.ActivePanel, -1);
		}

		private void OnGetCabinModify()
		{
			PanelCabinModify panel = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
			if (SingletonBase<PlayerAirship>.Instance.CabinStorage.Count == 0)
			{
				AirshipRef.BuildMode = AirshipBuildMode.BuyCabinIn;
				panel.CabinTypeNeedToShow = cabinModleType;
				panel.ShowUIPurchase();
			}
			else
			{
				AirshipRef.BuildMode = AirshipBuildMode.CabinIn;
				panel.CabinTypeNeedToShow = cabinModleType;
				panel.ShowUIInventory();
			}
			panel.AddOnClickPurchasePageItemCB(CbOnClickPurchaseUI);
			panel.AddOnClickInventoryPageItemCB(CbOnClickInventoryUI);
		}

		private void CbUnlockCabinGate(UnitSettingOption[] settingOption)
		{
			AirshipRef.DoEventSuccess = CbShowUnlockCabinGate;
			AirshipRef.DoEventFail = CbUnlockCabinGateFail;
			SingletonBase<PlayerAirship>.Instance.UnLockCabin(gateSlotID, 0f);
			AirshipRef.StartWaitingServerResponese();
		}

		private void CbOnClickInventoryUI(CabinDataInfo cabinDataInfo)
		{
			AirshipRef.CabinDataInfo = cabinDataInfo;
			AirshipRef.DoEventSuccess = CbCabinGoIn;
			AirshipRef.DoEventFail = CbCabinInFail;
			SingletonBase<PlayerAirship>.Instance.MoveCabinToShip(gateSlotID, AirshipRef.CabinDataInfo.SlotID, 0f);
			AirshipRef.StartWaitingServerResponese();
		}

		private void CbOnClickPurchaseUI(R_DesignCabinRow cabinRow)
		{
			AirshipRef.designCabinRow = cabinRow;
			AirshipRef.DoEventSuccess = CbBuyCabinGoIn;
			AirshipRef.DoEventFail = CbBuyCabinInFail;
			SingletonBase<PlayerAirship>.Instance.BuyCabin(gateSlotID, AirshipRef.designCabinRow.Id, 0f);
			AirshipRef.StartWaitingServerResponese();
		}

		private void CbShowUnlockCabinGate()
		{
			Enable();
			AirshipRef.PlayCameraToMiddle(base.transform.parent);
			ShowPurchaseOrInventoryUI();
		}

		private void CbCabinGoIn()
		{
			Log.Debug("CbCabinGoIn");
			CabinGoInItem();
			AirshipRef.MyCabinCtrl.LoadCabinModel(ResType.Item, AirshipRef.CabinDataInfo.Row.CabinModel, gateSlotID);
		}

		private void CbBuyCabinGoIn()
		{
			CabinGoInItem();
			AirshipRef.MyCabinCtrl.LoadCabinModel(ResType.Item, AirshipRef.designCabinRow.CabinModel, gateSlotID);
		}

		private void CabinGoInItem()
		{
			Log.Debug("CabinGoInItem");
			Open();
			AirshipRef.PlayCameraToMiddle(base.transform.parent);
			AirshipRef.MyCabinCtrl.CabinSelectFX(base.transform, AirshipCabinPointFxCtrl.Info.Build, Show: false, 0f);
			PanelUtil.CheckToLaunchPanel("panel_cabin", PanelAnchor.Center, CabinDefine.DoGetCabinToLeave, PanelControlOption.ActivePanel, -1);
		}

		private void CbCabinInFail()
		{
			Log.Warn("CbCabinInFail");
			BR.GSceneMgr.ShowConfirmMsg(TextID.CABIN_FAIL, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void CbBuyCabinInFail()
		{
			Log.Warn("CbBuyCabinInFail");
			BR.GSceneMgr.ShowConfirmMsg(TextID.CABIN_FAIL, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void CbUnlockCabinGateFail()
		{
			Log.Warn("UnlockCabinGateFail");
			BR.GSceneMgr.ShowConfirmMsg(TextID.CABIN_FAIL, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private bool UnlockCabinGateLvDemand(R_DesignCabinUnlockRow rowCabinUnlock)
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			if (SingletonBase<PlayerAirship>.Instance.ShipRank < rowCabinUnlock.ShipRank || uniqueLevel.Lv < rowCabinUnlock.PlayerLevel)
			{
				BR.GSceneMgr.ShowConfirmMsg(TextID.CABIN_GATE_UNLOCK_LV, null, UnitSettingOption.TextFormatParam(rowCabinUnlock.PlayerLevel.ToString(), rowCabinUnlock.ShipRank.ToString(), rowCabinUnlock.UnlockConut.ToString()));
				return false;
			}
			return true;
		}

		private void UnlockCabinGateItemDemand(R_DesignCabinUnlockRow rowCabinUnlock)
		{
			R_DesignCostRow row = RTDesignUtil.CostForm.GetRow(rowCabinUnlock.UnlockPrice);
			bool flag = false;
			string text = " ";
			for (int i = 0; i < row.CurrType.Length; i++)
			{
				if (row.CurrType[i] > 0)
				{
					string text2 = text;
					text = text2 + CurrencyUtil.GetCurrencyName((CurrencyType)row.CurrType[i]) + row.CurrAmount[i] + " ";
					if (!CensorCurrencyEnough((CurrencyType)row.CurrType[i], row.CurrAmount[i]))
					{
						flag = true;
					}
				}
			}
			for (int j = 0; j < row.ItemId.Length; j++)
			{
				if (row.ItemId[j] > 0)
				{
					R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(row.ItemId[j]);
					string text2 = text;
					text = text2 + row2.ItemName + row.ItemAmount[j] + " ";
					int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(row.ItemId[j]);
					if (row.ItemAmount[j] > itemCount)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				BR.GSceneMgr.ShowConfirmMsg(TextID.CABIN_GATE_UNLOCK_ITEM, null, UnitSettingOption.TextFormatParam(text));
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(TextID.CABIN_SPEND_COST, CbUnlockCabinGate, null, UnitSettingOption.TextFormatParam(text));
			}
		}

		private bool CensorCurrencyEnough(CurrencyType type, int count)
		{
			int num = Convert.ToInt32(SingletonBase<PlayerCurrency>.Instance.Balance(type).ToString());
			if (num > count)
			{
				return true;
			}
			return false;
		}

		public void FxCabinsLayerMask()
		{
			_fxLayer.SetLayer(0);
		}

		public void RevertCabinsLayerMask()
		{
			if ((bool)_fxLayer)
			{
				_fxLayer.SetLayer(1);
			}
		}
	}
}

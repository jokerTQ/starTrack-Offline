using System;
using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Common;
using Game.Common.Button;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common.ProcessBar;
using Game.Player.Currency;
using Game.Player.Energy;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Components
{
	public class UIProductLineInCabin : MonoBehaviour
	{
		public delegate void OnClickBtnCB(R_DesignCabinRecipeRow recipeRow, int productLineIndex);

		private OnClickBtnCB onClickIdleBtnCB;

		private OnClickBtnCB onClickCollectBtnCB;

		private OnClickBtnCB onClickHasteAPBtnCB;

		private OnClickBtnCB onClickCancleBtnCB;

		[SerializeField]
		private UIButton idleButton;

		[SerializeField]
		private GameObject idleModeParentObj;

		[SerializeField]
		private GameObject busyModeParentObj;

		[SerializeField]
		private GameObject lockedModeParentObj;

		[SerializeField]
		private UIProcessBar processBar;

		[SerializeField]
		private ConfirmBtn hasteBtn;

		[SerializeField]
		private ConfirmBtn collectBtn;

		[SerializeField]
		private ConfirmBtn cancleBtn;

		[SerializeField]
		private UILabel hasteLabel;

		[SerializeField]
		private GameObject hasteMsgObj;

		[SerializeField]
		private UILabel productionNameLabel;

		private int lastProcessBarPercent = -1;

		private int productLineIndex;

		private bool _isAp = true;

		private List<int> _productLineParams;

		public float _endTime;

		private R_DesignCabinRecipeRow recipeRow;

		private UIProductLineMode curMode;

		public UIProductLineMode CurMode => curMode;

		private void Update()
		{
			if (base.gameObject.activeInHierarchy)
			{
				UpApRequireNum();
			}
		}

		public void Init(int productLineIndex)
		{
			this.productLineIndex = productLineIndex;
			EventDelegate.Add(idleButton.onClick, CbOnClickIdleBtn);
			hasteBtn.Init();
			hasteBtn.AddOnClickBtnCB(CbOnClickHasteAPBtn);
			collectBtn.Init();
			collectBtn.AddOnClickBtnCB(CbOnClickCollectBtn);
			cancleBtn.Init();
			cancleBtn.AddOnClickBtnCB(CbOnClickCancleBtn);
		}

		public void ChangeMode(UIProductLineMode mode)
		{
			curMode = mode;
			switch (mode)
			{
			case UIProductLineMode.Idle:
				idleButton.enabled = true;
				idleModeParentObj.SetGoActive(bActive: true);
				busyModeParentObj.SetGoActive(bActive: false);
				lockedModeParentObj.SetGoActive(bActive: false);
				break;
			case UIProductLineMode.Busy:
				idleButton.enabled = false;
				busyModeParentObj.SetGoActive(bActive: true);
				idleModeParentObj.SetGoActive(bActive: false);
				lockedModeParentObj.SetGoActive(bActive: false);
				break;
			case UIProductLineMode.Locked:
				idleButton.enabled = false;
				lockedModeParentObj.SetGoActive(bActive: true);
				busyModeParentObj.SetGoActive(bActive: false);
				idleModeParentObj.SetGoActive(bActive: false);
				break;
			}
		}

		public void SetBusyModeValue(List<int> productLineParams)
		{
			int num = productLineParams[0];
			int num2 = productLineParams[1];
			int num3 = productLineParams[2];
			UICabinUtil.SetRecipeItemTitle(num, productionNameLabel, null);
			processBar.SetValue(num3, num2);
			_endTime = Time.realtimeSinceStartup + (float)num3;
			_productLineParams = productLineParams;
			recipeRow = RTDesignUtil.CabinRecipeForm.GetRow(num);
		}

		private void UpApRequireNum()
		{
			if (_productLineParams == null)
			{
				return;
			}
			int num = _productLineParams[0];
			int totalTime = _productLineParams[1];
			int itemCount = _productLineParams[3];
			if (!RTDesignUtil.CabinRecipeForm.HasRow(num))
			{
				Log.Warn("RTDesignUtil.CabinRecipeForm.HasRow = false. ID " + num);
				return;
			}
			float num2 = _endTime - Time.realtimeSinceStartup;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			int recipeItem = UICabinUtil.GetRecipeItem(itemCount, recipeRow, ref _isAp);
			recipeItem = UICabinUtil.GetNowTimeRequireNum(recipeItem, Convert.ToInt32(num2), totalTime);
			hasteLabel.text = recipeItem.ToString();
			bool bActive = UICabinUtil.IsHasteEnable(recipeRow);
			hasteMsgObj.SetGoActive(bActive);
			if (_isAp)
			{
				hasteBtn.IsEnable = SingletonBase<PlayerEnergy>.Instance.GetEnergy(EnergyType.Action) >= recipeItem;
			}
			else
			{
				hasteBtn.IsEnable = SingletonBase<PlayerCurrency>.Instance.CanWithdraw(CurrencyType.Cash, recipeItem);
			}
		}

		public void UpdateBusyMode()
		{
			if (curMode != UIProductLineMode.Busy)
			{
				Log.Warn("Please switch to busy mode first.");
				return;
			}
			processBar.UpdateValue();
			if (lastProcessBarPercent == (int)processBar.CurPercent)
			{
				return;
			}
			lastProcessBarPercent = (int)processBar.CurPercent;
			if (processBar.CurPercent < 1f)
			{
				hasteBtn.Show();
				cancleBtn.Show();
				collectBtn.Hide();
				if (!UICabinUtil.IsHasteEnable(recipeRow))
				{
					hasteBtn.Hide();
				}
			}
			else
			{
				collectBtn.Show();
				hasteBtn.Hide();
				cancleBtn.Hide();
			}
		}

		public void AddOnClickIdleBtnCB(OnClickBtnCB callback)
		{
			onClickIdleBtnCB = (OnClickBtnCB)Delegate.Combine(onClickIdleBtnCB, callback);
		}

		public void AddOnClickCollectBtnCB(OnClickBtnCB callback)
		{
			onClickCollectBtnCB = (OnClickBtnCB)Delegate.Combine(onClickCollectBtnCB, callback);
		}

		public void AddOnClickHasteAPBtnCB(OnClickBtnCB callback)
		{
			onClickHasteAPBtnCB = (OnClickBtnCB)Delegate.Combine(onClickHasteAPBtnCB, callback);
		}

		public void AddOnClickCancleBtnCB(OnClickBtnCB callback)
		{
			onClickCancleBtnCB = (OnClickBtnCB)Delegate.Combine(onClickCancleBtnCB, callback);
		}

		private void CbOnClickIdleBtn()
		{
			if (onClickIdleBtnCB != null)
			{
				onClickIdleBtnCB(recipeRow, productLineIndex);
			}
		}

		private void CbOnClickCollectBtn()
		{
			if (onClickCollectBtnCB != null)
			{
				onClickCollectBtnCB(recipeRow, productLineIndex);
			}
		}

		private void CbOnClickHasteAPBtn()
		{
			int contentID = ((!_isAp) ? TextID.PRODUCTION_HASTE_BC : TextID.PRODUCTION_HASTE_AP);
			BR.GSceneMgr.ShowConfirmCacelMsg(contentID, OnConfirmHasteAP, null, UnitSettingOption.TextFormatParam(hasteLabel.text));
		}

		private void OnConfirmHasteAP(UnitSettingOption[] obj)
		{
			if (onClickHasteAPBtnCB != null)
			{
				onClickHasteAPBtnCB(recipeRow, productLineIndex);
			}
		}

		private void CbOnClickCancleBtn()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(TextID.PRODUCTION_CANCEL, OnConfirmCancel, null);
		}

		private void OnConfirmCancel(UnitSettingOption[] obj)
		{
			if (onClickCancleBtnCB != null)
			{
				onClickCancleBtnCB(recipeRow, productLineIndex);
			}
		}
	}
}

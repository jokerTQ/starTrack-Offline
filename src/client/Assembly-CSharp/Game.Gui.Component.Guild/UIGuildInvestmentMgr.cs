using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Currency;
using Game.Player.Guild;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildInvestmentMgr : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_Title;

		[SerializeField]
		private UILabel m_DonateCount;

		[SerializeField]
		private UILabel m_TotalExp;

		[SerializeField]
		private GameObject m_BtnInputConfirm;

		[SerializeField]
		private GameObject _btnInputCancel;

		[SerializeField]
		private GameObject m_BtnUpgrade;

		[SerializeField]
		private GameObject _btnCancel;

		[SerializeField]
		private UIPanelInput m_UIPanelInput;

		[SerializeField]
		private UIGuildInvestSepith m_MaterialSepith;

		[SerializeField]
		private UIGuildInvestMineral m_MaterialMineral;

		[SerializeField]
		private UIPlayTween _updateTween;

		private UIGuildInvestMaterialItem[] _materialItems;

		private UIGuildInvestMaterialBase m_MaterialConsole;

		private long currentGainExp;

		private long previousGainExp;

		private long nowLVExp;

		private long nextLVExp;

		private uint currentDonateCount;

		private uint previousDonateCount;

		private uint previousCount;

		private Action<List<uint>> devFunc;

		private void Awake()
		{
			UIEventListener.Get(m_BtnInputConfirm).onClick = OnSepithConfirmClick;
			UIEventListener.Get(_btnInputCancel).onClick = OnInputCancelClick;
			UIEventListener.Get(m_BtnUpgrade).onClick = OnUpgradeClick;
			UIEventListener.Get(_btnCancel).onClick = OnCancelClick;
		}

		private void OnEnable()
		{
			AddInputListener();
			SingletonBase<PlayerGuild>.Instance.SendSyncCmd(0f);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				m_UIPanelInput.Event.RemoveExistListener(1, OnInputValueChange);
			}
		}

		public void Init(long now, long next, string title, Action<List<uint>> btnFunc)
		{
			currentGainExp = 0L;
			nowLVExp = now;
			nextLVExp = next;
			m_Title.text = title;
			devFunc = btnFunc;
		}

		public void SetItem(InvestType type, Dictionary<int, int[]> itemToXP)
		{
			Reset();
			if (type == InvestType.Sepith)
			{
				m_MaterialConsole = m_MaterialSepith;
			}
			else
			{
				m_MaterialConsole = m_MaterialMineral;
			}
			_materialItems = m_MaterialConsole.GetItems();
			m_MaterialConsole.SetSepith(itemToXP);
			m_MaterialConsole.SetPanelInputValue = SetPanelInputValue;
			m_MaterialConsole.OnPanelInputCancel = InputCancelEvent;
			m_MaterialConsole.SetActive(active: true);
			m_MaterialConsole.Refresh();
			TotalGetExpUpdate();
		}

		public void Refresh(long now, long next)
		{
			if (!(m_MaterialConsole == null))
			{
				currentGainExp = 0L;
				nowLVExp = now;
				nextLVExp = next;
				m_DonateCount.text = SingletonBase<PlayerGuild>.Instance.DonateCount.ToString();
				m_MaterialConsole.Refresh();
				TotalGetExpUpdate();
			}
		}

		private void Reset()
		{
			m_MaterialSepith.SetActive(active: false);
			m_MaterialMineral.SetActive(active: false);
		}

		private void TotalGetExpUpdate()
		{
			currentGainExp = 0L;
			currentDonateCount = 0u;
			for (int i = 0; i < _materialItems.Length; i++)
			{
				currentGainExp += _materialItems[i].GetExp;
				currentDonateCount += _materialItems[i].PayAmount;
			}
			SetTotalExp(currentGainExp);
		}

		private void SetTotalExp(long exp)
		{
			float num = Mathf.Min((float)nowLVExp / (float)nextLVExp, 1f) * 10000f;
			float num2 = Mathf.Min((float)(exp + nowLVExp) / (float)nextLVExp, 1f) * 10000f;
			string arg = string.Format("{0}% → {1}%", ((float)(int)num / 100f).ToString("F2"), ((float)(int)num2 / 100f).ToString("F2"));
			m_TotalExp.text = $"{exp} ({arg})";
			m_DonateCount.text = (SingletonBase<PlayerGuild>.Instance.DonateCount - currentDonateCount).ToString();
		}

		private void AddInputListener()
		{
			if (m_UIPanelInput.Event != null)
			{
				m_UIPanelInput.Event.AddNotExistListener(1, OnInputValueChange);
			}
		}

		private void OnBalanceChange(CurrencyEvent evt)
		{
			m_MaterialConsole.Refresh();
		}

		private void OnInputValueChange(UIPanelInputEvent evt)
		{
			if (m_MaterialConsole == null || m_MaterialConsole.NowMaterial == null)
			{
				return;
			}
			int amount = (int)evt.Arg;
			if (previousDonateCount + amount > SingletonBase<PlayerGuild>.Instance.DonateCount)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001268, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				m_UIPanelInput.SetDefaultValue((int)m_MaterialConsole.NowMaterial.PayAmount);
				return;
			}
			if (amount * m_MaterialConsole.NowMaterial.BaseCount > m_MaterialConsole.NowMaterial.TotalAmount)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001269, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				m_UIPanelInput.SetDefaultValue((int)m_MaterialConsole.NowMaterial.PayAmount);
				return;
			}
			m_MaterialConsole.SetPayAmount(previousGainExp + nowLVExp, nextLVExp, ref amount);
			if (amount != (int)evt.Arg)
			{
				m_UIPanelInput.SetDefaultValue(amount);
			}
			TotalGetExpUpdate();
		}

		private void SetPanelInputValue()
		{
			if (!(m_MaterialConsole.NowMaterial == null))
			{
				previousGainExp = currentGainExp - m_MaterialConsole.NowMaterial.GetExp;
				previousDonateCount = currentDonateCount - m_MaterialConsole.NowMaterial.PayAmount;
				previousCount = m_MaterialConsole.NowMaterial.PayAmount;
				m_UIPanelInput.MaxNumber = int.MaxValue;
				m_UIPanelInput.SetDefaultValue((int)m_MaterialConsole.NowMaterial.PayAmount);
				AddInputListener();
			}
		}

		private void OnSepithConfirmClick(GameObject go)
		{
			BR.GPanelMgr.RemoveReturnEvent(null);
			if (!(m_MaterialConsole.NowMaterial == null))
			{
				TotalGetExpUpdate();
				m_MaterialConsole.SetDefaultValue();
			}
		}

		private void OnInputCancelClick(GameObject go)
		{
			BR.GPanelMgr.RemoveReturnEvent(null);
			InputCancelEvent();
		}

		private void InputCancelEvent()
		{
			if (!(m_MaterialConsole.NowMaterial == null))
			{
				m_MaterialConsole.SetPayAmount((int)previousCount);
				m_UIPanelInput.SetDefaultValue((int)previousCount);
				TotalGetExpUpdate();
				m_MaterialConsole.SetDefaultValue();
			}
		}

		private void OnUpgradeClick(GameObject go)
		{
			if (SingletonBase<PlayerGuild>.Instance.DonateCount == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001266, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (currentDonateCount == 0)
			{
				BR.GSceneMgr.ShowConfirmMsg(2001267, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			List<uint> donate = new List<uint>();
			m_MaterialConsole.GetDonate(ref donate);
			if (donate.Count != 0)
			{
				if (devFunc != null)
				{
					devFunc(donate);
				}
				else
				{
					Log.Warn("It is useless !!!");
				}
				Refresh(nowLVExp, nextLVExp);
			}
		}

		private void OnCancelClick(GameObject go)
		{
			_updateTween.Play(forward: false);
			BR.GPanelMgr.RemoveReturnEvent(null);
		}
	}
}

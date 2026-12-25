using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Currency;
using Game.Player.Role;
using UnityEngine;

namespace Game.Common
{
	public sealed class RoleExpandButton : MonoBehaviour
	{
		[SerializeField]
		private UIButton _expandBtn;

		[SerializeField]
		private UILabel _memberLabel;

		private void OnEnable()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(12, RoleExpanded);
			ShowMember();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(12, RoleExpanded);
			}
		}

		public void OnExpandButtonClicked()
		{
			StatusChecking();
		}

		private void RoleExpanded(RoleEvent evt)
		{
			CloseLoadingMinor();
		}

		private void StatusChecking()
		{
			int maxNumber = SingletonBase<PlayerRole>.Instance.MaxNumber;
			int maxCapacity = SingletonBase<PlayerRole>.Instance.MaxCapacity;
			if (maxNumber >= maxCapacity)
			{
				BR.GSceneMgr.ShowConfirmMsg(1152, null);
				return;
			}
			int num = 70;
			if (SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash) < num)
			{
				CommonUtil.ShowPrepayMsg(null, null);
				return;
			}
			int num2 = maxNumber + 5;
			List<string> list = new List<string>();
			list.Add(num.ToString());
			list.Add(num2.ToString());
			BR.GSceneMgr.ShowConfirmCacelMsg(1151, SendRoleExpandRpc, null, UnitSettingOption.TextFormatParam(list.ToArray()));
		}

		private void SendRoleExpandRpc(UnitSettingOption[] settingOption)
		{
			OpenLoadingMinor();
			SingletonBase<PlayerRole>.Instance.Expand(1u);
		}

		private void OpenLoadingMinor()
		{
			BR.GPanelMgr.RegPureNeedShow("RoleExpand");
		}

		private void CloseLoadingMinor()
		{
			BR.GPanelMgr.UnRegPureNeedShow("RoleExpand");
			ShowMember();
		}

		public void ShowMember()
		{
			if (!(_memberLabel == null))
			{
				_memberLabel.text = $"{SingletonBase<PlayerRole>.Instance.RolePool.Count}/{SingletonBase<PlayerRole>.Instance.MaxNumber}";
			}
		}
	}
}

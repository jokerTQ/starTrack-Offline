#define LOG_DEBUG
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Gacha;
using Game.Player.Mall;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIRecruit : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnDisband;

		[SerializeField]
		private UIButton _buyPregacha;

		[SerializeField]
		private UIButton _retryPregacha;

		[SerializeField]
		private UIGachaLotteryButtonInfo _buyPregachaInfo;

		private List<string> willDisband = new List<string>();

		public void OnEnable()
		{
			EventDelegate.Add(_btnDisband.onClick, OnClickQuickDisband);
			EventDelegate.Add(_buyPregacha.onClick, OnClickBuyPregacha);
			EventDelegate.Add(_retryPregacha.onClick, OnClickRetryPregacha);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(13, DisbandEnd);
			SingletonBase<PlayerGacha>.Instance.Event.AddNotExistListener(7, FetchPregachaComplete);
		}

		public void OnDisable()
		{
			EventDelegate.Remove(_btnDisband.onClick, OnClickQuickDisband);
			EventDelegate.Remove(_buyPregacha.onClick, OnClickBuyPregacha);
			EventDelegate.Remove(_retryPregacha.onClick, OnClickRetryPregacha);
			if ((bool)SingletonBase<PlayerRole>.FInstanced)
			{
				SingletonBase<PlayerRole>.FInstanced.Event.RemoveExistListener(13, DisbandEnd);
			}
			if ((bool)SingletonBase<PlayerGacha>.FInstanced)
			{
				SingletonBase<PlayerGacha>.FInstanced.Event.RemoveExistListener(7, FetchPregachaComplete);
			}
		}

		public void ButtonReset()
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			willDisband.Clear();
			if (panel.tempRoleUids != null)
			{
				for (int i = 0; i < panel.tempRoleUids.Count; i++)
				{
					if (SingletonBase<PlayerRole>.Instance.HasRole(panel.tempRoleUids[i]))
					{
						RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(panel.tempRoleUids[i]);
						if (!role.NonRegular && role.Rarity <= 3 && role.IsConsumable(RoleConsumeContextFlag.ConsumeOnDisband))
						{
							willDisband.Add(role.uid);
						}
					}
				}
			}
			if (willDisband.Count > 0)
			{
				_btnDisband.state = UIButtonColor.State.Normal;
				_btnDisband.GetComponent<BoxCollider>().enabled = true;
			}
			else
			{
				_btnDisband.state = UIButtonColor.State.Disabled;
				_btnDisband.GetComponent<BoxCollider>().enabled = false;
			}
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(SingletonBase<PlayerGacha>.Instance.LastGachaBoxId);
			int pregachaVersion = row.PregachaVersion;
			if (pregachaVersion != 0)
			{
				_buyPregacha.gameObject.SetGoActive(bActive: true);
				_buyPregacha.state = UIButtonColor.State.Normal;
				_buyPregacha.GetComponent<BoxCollider>().enabled = true;
				_retryPregacha.gameObject.SetGoActive(bActive: true);
				_retryPregacha.state = UIButtonColor.State.Normal;
				_retryPregacha.GetComponent<BoxCollider>().enabled = true;
				if ((bool)_buyPregachaInfo)
				{
					_buyPregachaInfo.SetInfo(0, SingletonBase<PlayerGacha>.Instance.LastGachaBoxDemand, null, 0, pregachaVersion);
					int mallId = row.MallId;
					R_DesignMallFormRow row2 = RTDesignUtil.MallForm.GetRow(mallId);
					_buyPregachaInfo.SetIcon(SingletonBase<PlayerGacha>.Instance.LastGachaBoxDemandIconId, (CurrencyType)row2.CurrencyType);
				}
			}
			else
			{
				_buyPregacha.gameObject.SetGoActive(bActive: false);
				_retryPregacha.gameObject.SetGoActive(bActive: false);
			}
		}

		public void OnClickQuickDisband()
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(200002756, quickDisband, null);
		}

		private void quickDisband(UnitSettingOption[] settingOption)
		{
			if (willDisband.Count > 0)
			{
				SingletonBase<PlayerRole>.Instance.Disband(willDisband);
			}
			_btnDisband.state = UIButtonColor.State.Disabled;
			_btnDisband.GetComponent<BoxCollider>().enabled = false;
		}

		private void DisbandEnd(RoleEvent evt)
		{
			BR.GSceneMgr.ShowConfirmMsg(200002757, null);
		}

		public void OnClickBuyPregacha()
		{
			if ((CommonUtil.GetMobileOSType() != 1 && CommonUtil.GetMobileOSType() != 2) || CommonUtil.MarsOfficialEnabled())
			{
				BR.GSceneMgr.ShowConfirmMsg(200002771, null);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmCacelMsg(200002769, BuyPregacha, null);
			}
		}

		private void BuyPregacha(UnitSettingOption[] settingOption)
		{
			int lastGachaBoxID = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>().LastGachaBoxID;
			if (BR.Lang == E_Lang.Cn)
			{
				SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>().PreGachaFinish = false;
				SingletonBase<PlayerGacha>.Instance.SendPayPregachaReq(lastGachaBoxID);
			}
			else
			{
				SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>().PreGachaFinish = false;
				SingletonBase<PlayerGacha>.Instance.SendFetchPregachaReq(lastGachaBoxID);
			}
		}

		private void SentPayPregachaRpc(UnitSettingOption[] settingOption)
		{
			Debug.LogError("發送支付破冰轉蛋指令");
			int lastGachaBoxID = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>().LastGachaBoxID;
			SingletonBase<PlayerGacha>.Instance.SendPayPregachaReq(lastGachaBoxID);
		}

		private void DoNothing(UnitSettingOption[] settingOption)
		{
		}

		public void OnClickRetryPregacha()
		{
			SingletonBase<PlayerGacha>.Instance.SendGachaReq(SingletonBase<PlayerGacha>.Instance.LastGachaBoxId, SingletonBase<PlayerGacha>.Instance.LastGachaMethodType, SingletonBase<PlayerGacha>.Instance.LastAutoBuy, SingletonBase<PlayerGacha>.Instance.LastSpTicketType, retryPregacha: true);
		}

		public void FetchPregachaComplete(GachaEvent e)
		{
			PanelGacha panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelGacha>();
			panel.PreGachaFinish = true;
			if (e.Errno != 0)
			{
				Log.Debug("fetch pregacha failure!!!  Code: " + e.Errno);
				return;
			}
			BR.GSceneMgr.ShowConfirmMsg(200002770, null);
			_buyPregacha.state = UIButtonColor.State.Disabled;
			_buyPregacha.GetComponent<BoxCollider>().enabled = false;
			_retryPregacha.state = UIButtonColor.State.Disabled;
			_retryPregacha.GetComponent<BoxCollider>().enabled = false;
		}
	}
}

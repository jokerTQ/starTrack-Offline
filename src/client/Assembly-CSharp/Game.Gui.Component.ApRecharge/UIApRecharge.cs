using System;
using Game.Core.Common;
using Game.Player.LimitedReward;
using UnityEngine;

namespace Game.Gui.Component.ApRecharge
{
	public class UIApRecharge : MonoBehaviour
	{
		private const float _CHECK_PERIOD = 5f;

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UIButton _btnCancle;

		private int _selectedRewardID;

		private void Awake()
		{
			UIEventListener.Get(_btnConfirm.gameObject).onClick = ButtonOnClick;
		}

		private void OnEnable()
		{
			SingletonBase<PlayerLimitedReward>.Instance.Event.AddNotExistListener(2, ApRecharged);
			InvokeRepeating("UpdateReceiveButton", 0f, 5f);
		}

		private void OnDisable()
		{
			if ((bool)SingletonBase<PlayerLimitedReward>.FInstanced)
			{
				SingletonBase<PlayerLimitedReward>.FInstanced.Event.RemoveExistListener(2, ApRecharged);
			}
			CancelInvoke("UpdateReceiveButton");
		}

		private void ButtonOnClick(GameObject go)
		{
			_btnConfirm.gameObject.SetGoActive(bActive: false);
			_btnCancle.gameObject.SetGoActive(bActive: true);
			SingletonBase<PlayerLimitedReward>.Instance.SendReceiveReq(_selectedRewardID, 0f);
			BR.GPanelMgr.RegPureNeedShow("APRecharge");
		}

		private void ApRecharged(LimitedRewardEvent evt)
		{
			LimitedRewardReceiveEventArgs limitedRewardReceiveEventArgs = (LimitedRewardReceiveEventArgs)evt.EventArgs;
			if (limitedRewardReceiveEventArgs.Success)
			{
			}
			UpdateReceiveButton();
			BR.GPanelMgr.UnRegPureNeedShow("APRecharge");
		}

		private void UpdateReceiveButton()
		{
			bool flag = false;
			_selectedRewardID = 0;
			try
			{
				for (int i = 0; i < LimitedRewardDefine.FreeApIDs.Count; i++)
				{
					if (LimitedRewardUtil.IsRewardReceiveable(LimitedRewardDefine.FreeApIDs[i]))
					{
						_selectedRewardID = LimitedRewardDefine.FreeApIDs[i];
						flag = true;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace, this);
				flag = false;
			}
			_btnConfirm.gameObject.SetGoActive(flag);
			_btnCancle.gameObject.SetGoActive(!flag);
		}
	}
}

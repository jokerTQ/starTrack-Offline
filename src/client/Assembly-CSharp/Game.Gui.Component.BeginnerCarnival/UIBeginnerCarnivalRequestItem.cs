using System;
using Game.Common;
using Game.Player.BeginnerCarnival;
using UnityEngine;

namespace Game.Gui.Component.BeginnerCarnival
{
	public class UIBeginnerCarnivalRequestItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnReceive;

		[SerializeField]
		private UIButton _btnShortCut;

		[SerializeField]
		private UIButton _btnRewardView;

		[SerializeField]
		private UILabel _lbRequestDesc;

		[SerializeField]
		private UISprite _spCompleteMark;

		private int _bcID;

		private int _shortCutTriggerID;

		private Action<int> _receiveOnClickAction;

		private Action<int> _shortCutOnClickAction;

		private Action<int> _rewardViewOnClickAction;

		private void Awake()
		{
			CommonUtil.SetNGUIListinerClick(_btnReceive, ButtonReceiveOnClick);
			CommonUtil.SetNGUIListinerClick(_btnShortCut, ButtonShortCutOnClick);
			CommonUtil.SetNGUIListinerClick(_btnRewardView, ButtonRewardViewOnClick);
		}

		public void SetInfoAndUpdate(int bcID)
		{
			_bcID = bcID;
			_shortCutTriggerID = BeginnerCarnivalUtil.GetRequestShortCutTrigger(bcID);
			UpdateInfo();
		}

		public void SetReceiveOnClickAction(Action<int> action)
		{
			_receiveOnClickAction = action;
		}

		public void SetShortCutOnClickAction(Action<int> action)
		{
			_shortCutOnClickAction = action;
		}

		public void SetRewardViewOnClickAction(Action<int> action)
		{
			_rewardViewOnClickAction = action;
		}

		public void Refresh()
		{
			UpdateInfo();
		}

		private void ButtonReceiveOnClick(GameObject go)
		{
			if (_receiveOnClickAction != null)
			{
				_receiveOnClickAction(_bcID);
			}
		}

		private void ButtonShortCutOnClick(GameObject go)
		{
			if (_shortCutOnClickAction != null)
			{
				_shortCutOnClickAction(_shortCutTriggerID);
			}
		}

		private void ButtonRewardViewOnClick(GameObject go)
		{
			if (_rewardViewOnClickAction != null)
			{
				_rewardViewOnClickAction(_bcID);
			}
		}

		private void UpdateInfo()
		{
			bool flag = BeginnerCarnivalUtil.IsRequestCompleted(_bcID);
			bool flag2 = BeginnerCarnivalUtil.IsRequestRewardReceived(_bcID);
			bool flag3 = _shortCutTriggerID != 0;
			_btnReceive.gameObject.SetGoActive((flag && !flag2) || (!flag3 && !flag));
			_btnReceive.isEnabled = flag && !flag2;
			UILabel componentInChildren = _btnReceive.GetComponentInChildren<UILabel>();
			if (componentInChildren != null)
			{
				componentInChildren.alpha = ((!_btnReceive.isEnabled) ? 0.5f : 1f);
			}
			_btnShortCut.gameObject.SetGoActive(!flag && flag3);
			_lbRequestDesc.text = BeginnerCarnivalUtil.GetRequestName(_bcID);
			_spCompleteMark.gameObject.SetGoActive(flag && flag2);
		}
	}
}

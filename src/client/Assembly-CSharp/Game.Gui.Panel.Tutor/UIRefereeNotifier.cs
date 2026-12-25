using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Level;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UIRefereeNotifier : MonoBehaviour
	{
		[SerializeField]
		private GameObject _refereeInfo;

		[SerializeField]
		private GameObject _referralSearch;

		[SerializeField]
		private GameObject _referralInfo;

		[SerializeField]
		private GameObject _refereeRequest;

		private bool _isInit;

		private bool _request;

		private bool _referralReward;

		private bool Request
		{
			get
			{
				return _request;
			}
			set
			{
				if (_request != value)
				{
					_request = value;
					_refereeRequest.SetGoActive(_request);
					HasChange = true;
				}
			}
		}

		private bool ReferralReward
		{
			get
			{
				return _referralReward;
			}
			set
			{
				if (_referralReward != value)
				{
					_referralReward = value;
					_referralInfo.SetGoActive(_referralReward);
					HasChange = true;
				}
			}
		}

		private bool HasChange { get; set; }

		private R_DesignTutorForm Form => RTDesignUtil.TutorForm;

		public bool ActiveTab { get; private set; }

		public Action OnTabChange { get; set; }

		public void Init()
		{
			if (!_isInit)
			{
				_isInit = true;
			}
		}

		private void Update()
		{
			if (SingletonBase<PlayerReferee>.Instance.applys != null)
			{
				Request = SingletonBase<PlayerReferee>.Instance.applys.Count > 0;
			}
			if (SingletonBase<PlayerReferee>.Instance.referral != null && SingletonBase<PlayerReferee>.Instance.referral.state != "apply")
			{
				ReferralReward = CheckHasReward();
			}
			if (HasChange)
			{
				ActiveTab = Request || ReferralReward;
				OnTabChange.SafeInvoke();
			}
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
			}
		}

		private bool CheckHasReward()
		{
			Level uniqueLevel = SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(LevelType.Player);
			int nextRewardLevel = RefereeUtil.GetNextRewardLevel(SingletonBase<PlayerReferee>.Instance.referral, uniqueLevel.Lv);
			int num = int.Parse(SingletonBase<PlayerReferee>.Instance.referral.state);
			if (nextRewardLevel > Form.HighestRewardLevel)
			{
				return false;
			}
			if (num == uniqueLevel.Lv)
			{
				return false;
			}
			if (nextRewardLevel > uniqueLevel.Lv)
			{
				return false;
			}
			return uniqueLevel.Lv >= nextRewardLevel;
		}
	}
}

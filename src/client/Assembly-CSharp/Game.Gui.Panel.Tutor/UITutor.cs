using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.General;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UITutor : MonoBehaviour
	{
		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _squadLabel;

		[SerializeField]
		private UILabel _lastLoginLabel;

		[SerializeField]
		private UILabel _squadLevel;

		[SerializeField]
		private UILabel _arenaPos;

		[SerializeField]
		private UILabel _battleScore;

		[SerializeField]
		private UIClick _removeBtn;

		[SerializeField]
		private UISprite _headSprite;

		[SerializeField]
		private UILabel _oid;

		private RefereeInfo _nowRefereeInfo;

		public Action OnRemoveBtnClick { get; set; }

		public void Show(RefereeInfo info, bool showRemoveOption)
		{
			_removeBtn.gameObject.SetGoActive(showRemoveOption);
			base.gameObject.SetGoActive(bActive: true);
			_nowRefereeInfo = info;
			_rarity.SetRarity(0, 0);
			_squadLabel.text = _nowRefereeInfo.PlayerInfo.playername;
			_lastLoginLabel.text = string.Format(CommonUtil.GetText(140), CommonUtil.ParseLoginTimeToHour(_nowRefereeInfo.PlayerInfo.updatetime));
			_squadLevel.text = _nowRefereeInfo.PlayerInfo.alv.ToString();
			_arenaPos.text = "-";
			_battleScore.text = _nowRefereeInfo.PlayerInfo.rbp.ToString();
			_oid.text = CommonUtil.PName(_nowRefereeInfo.PlayerInfo.otype, _nowRefereeInfo.PlayerInfo.oid);
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(info.PlayerInfo.icon, _headSprite);
		}

		public void Close()
		{
			base.gameObject.SetGoActive(bActive: false);
			_nowRefereeInfo = null;
		}

		private void OnEnable()
		{
			_removeBtn.Event.AddNotExistListener(1, OnRemoveClick);
		}

		private void OnDisable()
		{
			_removeBtn.Event.RemoveExistListener(1, OnRemoveClick);
		}

		private void OnDestroy()
		{
			OnRemoveBtnClick = null;
		}

		private void OnRemoveConfirmDo(UnitSettingOption[] options)
		{
			SingletonBase<PlayerReferee>.Instance.RequestServerReferralRemove();
			OnRemoveBtnClick.SafeInvoke();
		}

		private void OnRemoveClick(UIClickEvent obj)
		{
			BR.GSceneMgr.ShowConfirmCacelMsg(2001402, OnRemoveConfirmDo, null);
		}
	}
}

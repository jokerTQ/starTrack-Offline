using System;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.General;
using Game.Player.Referee;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UIRecruitInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel _playerName;

		[SerializeField]
		private UILabel _charLevel;

		[SerializeField]
		private UILabel _playerLevel;

		[SerializeField]
		private UILabel _strength;

		[SerializeField]
		private UILabel _timestemp;

		[SerializeField]
		private UISprite _headShot;

		[SerializeField]
		private UIClick _btnApply;

		[SerializeField]
		private UIClick _btnBreak;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _oid;

		private RefereeInfo _refereeInfo;

		public Action<RefereeInfo> OnApply { get; set; }

		public Action<RefereeInfo> OnBreak { get; set; }

		public void SetInfo(RefereeInfo info)
		{
			_refereeInfo = info;
			_playerName.text = info.PlayerInfo.playername;
			_charLevel.text = info.PlayerInfo.helper.level.ToString();
			_playerLevel.text = info.PlayerInfo.alv.ToString();
			_strength.text = info.PlayerInfo.rbp.ToString();
			_timestemp.text = string.Format(CommonUtil.GetText(140), CommonUtil.ParseLoginTimeToHour(info.PlayerInfo.updatetime));
			_rarity.SetRarity(0, 0);
			_oid.text = CommonUtil.PName(info.PlayerInfo.otype, info.PlayerInfo.oid);
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(info.PlayerInfo.icon, _headShot);
		}

		private void OnEnable()
		{
			_btnApply.Event.AddNotExistListener(1, OnApplyClick);
			_btnBreak.Event.AddNotExistListener(1, OnBreakClick);
		}

		private void OnDisable()
		{
			_btnApply.Event.RemoveExistListener(1, OnApplyClick);
			_btnBreak.Event.RemoveExistListener(1, OnBreakClick);
		}

		private void OnDestroy()
		{
			OnApply = null;
			OnBreak = null;
		}

		private void OnApplyClick(UIClickEvent evt)
		{
			Log.Info("---------- apply");
			OnApply.SafeInvoke(_refereeInfo);
		}

		private void OnBreakClick(UIClickEvent evt)
		{
			Log.Info("---------- break");
			OnBreak.SafeInvoke(_refereeInfo);
		}
	}
}

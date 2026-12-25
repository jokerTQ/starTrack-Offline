using System;
using Game.Common;
using Game.Gui.Component.Common;
using Game.Player.Friend;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Sharing
{
	public class UIRoleSharingFriendItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbPlayerName;

		[SerializeField]
		private UILabel _lbTeamName;

		[SerializeField]
		private UILabel _lbPName;

		[SerializeField]
		private UILabel _lbRoleLevel;

		[SerializeField]
		private UILabel _lbScore;

		[SerializeField]
		private UILabel _lbLastLogin;

		[SerializeField]
		private UILabel _lbAttrBonus;

		[SerializeField]
		private UISprite _spHeadShot;

		[SerializeField]
		private UISprite _spSelected;

		[SerializeField]
		private RarityComponent _roleRarity;

		[SerializeField]
		private UIButton _btnConfirm;

		private Friend _friend;

		public Friend Friend => _friend;

		public Action<Friend> ConfirmAction { get; set; }

		private void Awake()
		{
			UIEventListener.Get(_btnConfirm.gameObject).onClick = ButtonConfirmOnClick;
		}

		private void OnDestroy()
		{
			_friend = null;
			ConfirmAction = null;
		}

		public void SetFriendInfo(Friend friend)
		{
			_friend = friend;
			UpdateInfo();
		}

		public void SetSelected(bool selected)
		{
			if (!(_spSelected == null))
			{
				_spSelected.gameObject.SetGoActive(selected);
			}
		}

		private void ButtonConfirmOnClick(GameObject go)
		{
			if (ConfirmAction != null)
			{
				ConfirmAction(_friend);
			}
		}

		private void UpdateInfo()
		{
			if (_friend == null)
			{
				Log.Warn("Null friend info, abort updating");
				return;
			}
			_lbPlayerName.text = _friend.playername;
			_lbTeamName.text = _friend.teamname;
			_lbPName.text = CommonUtil.PName(_friend.otype, _friend.oid);
			_lbRoleLevel.text = _friend.helper.level.ToString();
			_lbScore.text = _friend.rbp.ToString();
			_lbLastLogin.text = string.Format(CommonUtil.GetText(140), GetLastTime(_friend.updatetime));
			_lbAttrBonus.text = _friend.attrBonus.ToString();
			AtlasUtil.LoadAtlas(_friend.helper.Portrait110, _spHeadShot);
			_roleRarity.SetRarity(_friend.helper);
		}

		private string GetLastTime(int lastTime)
		{
			long num = ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds - lastTime) / 3600;
			if (num > 0)
			{
				return num.ToString();
			}
			return "1";
		}
	}
}

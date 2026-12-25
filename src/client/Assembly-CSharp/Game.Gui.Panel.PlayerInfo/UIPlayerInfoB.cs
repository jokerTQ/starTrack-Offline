using Game.Common;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.Component.PlayerInfo;
using Game.Player.Arena;
using Game.Player.Friend;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Panel.PlayerInfo
{
	public class UIPlayerInfoB : MonoBehaviour
	{
		private const int DEFAULT_LV = 1;

		[SerializeField]
		private GameObject _closeButton;

		[SerializeField]
		private UISelectEffect _infoUISelectEffect;

		[SerializeField]
		private UILabel _playerName;

		[SerializeField]
		private UILabel _GuildName;

		[SerializeField]
		private UILabel _nickName;

		[SerializeField]
		private UILabel _age;

		[SerializeField]
		private UILabel _gender;

		[SerializeField]
		private UILabel _area;

		[SerializeField]
		private UILabel _intro;

		[SerializeField]
		private UISprite _roleIcon;

		[SerializeField]
		private UIArenaPlayerList _uiArenaPlayerList;

		[SerializeField]
		private UILabel _lv;

		[SerializeField]
		private UILabel _totalBattlePoints;

		private Friend _friendData;

		private ArenaPlayerInfo _arenaPlayerInfo;

		private void Awake()
		{
			UIEventListener.Get(_closeButton).onClick = OnCloseClick;
		}

		public void OpenPanel(Friend friendData, ArenaPlayerInfo arenaPlayerInfo)
		{
			base.gameObject.SetActive(value: true);
			_infoUISelectEffect.TurnEffect(isOn: true);
			_friendData = friendData;
			_playerName.text = _friendData.playername;
			_GuildName.text = _friendData.guild_name;
			_nickName.text = _friendData.teamname;
			_age.text = _friendData.age.ToString();
			_gender.text = CommonUtil.Gender(_friendData.sex);
			_area.text = CommonUtil.AreaName(_friendData.area);
			_intro.text = _friendData.context;
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(_friendData.icon, _roleIcon);
			_arenaPlayerInfo = arenaPlayerInfo;
			if (_arenaPlayerInfo == null)
			{
				_uiArenaPlayerList.ShowDefaultRoleTeams();
				_lv.text = 1.ToString();
				_totalBattlePoints.text = _uiArenaPlayerList.GetDefaultRoleTeamsScore().ToString();
			}
			else
			{
				_uiArenaPlayerList.ShowRoleTeams(_arenaPlayerInfo.teams);
				_lv.text = _arenaPlayerInfo.alv.ToString();
				_totalBattlePoints.text = _arenaPlayerInfo.tbp.ToString();
			}
		}

		private void OnCloseClick(GameObject go)
		{
			ClosePanel();
		}

		public void ClosePanel()
		{
			base.gameObject.SetActive(value: false);
		}
	}
}

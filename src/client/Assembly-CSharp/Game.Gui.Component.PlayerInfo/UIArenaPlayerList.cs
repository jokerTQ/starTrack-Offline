using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.UIBasse;
using Game.Player.Role;
using TitanUtil;

namespace Game.Gui.Component.PlayerInfo
{
	public class UIArenaPlayerList : UIAutoCreateListBase
	{
		private const int DEFAULT_ROLE_ID_1 = 202;

		private const int DEFAULT_ROLE_ID_2 = 302;

		private const int DEFAULT_ROLE_ID_3 = 402;

		private const int DEFAULT_ROLE_ID_4 = 502;

		private const int DEFAULT_ROLE_LV = 1;

		private const int DEFAULT_ROLE_COUNT = 4;

		private List<RoleData> _defaultRoleDatalist;

		private Dictionary<string, RoleData> _roleTeams;

		private List<RoleData> _roleDataList = new List<RoleData>();

		private bool _isShowDefault;

		public void ShowRoleTeams(Dictionary<string, RoleData> roleTeams)
		{
			_isShowDefault = false;
			_roleTeams = roleTeams;
			_roleDataList.Clear();
			for (int i = 1; i <= 4; i++)
			{
				string key = i.ToString();
				if (roleTeams.ContainsKey(key))
				{
					_roleDataList.Add(roleTeams[key]);
				}
			}
			ShowData(_roleDataList.Count);
		}

		public void ShowDefaultRoleTeams()
		{
			_isShowDefault = true;
			ShowData(4);
		}

		public int GetDefaultRoleTeamsScore()
		{
			return RoleUtil.GetTeamScore(_defaultRoleDatalist);
		}

		public RoleData GetRoleDataByIndex(int index)
		{
			List<RoleData> list;
			if (_isShowDefault)
			{
				if (_defaultRoleDatalist == null)
				{
					_defaultRoleDatalist = new List<RoleData>();
					_defaultRoleDatalist.Add(SingletonBase<PlayerRole>.Instance.CreateDummyRole(202, 1));
					_defaultRoleDatalist.Add(SingletonBase<PlayerRole>.Instance.CreateDummyRole(302, 1));
					_defaultRoleDatalist.Add(SingletonBase<PlayerRole>.Instance.CreateDummyRole(402, 1));
					_defaultRoleDatalist.Add(SingletonBase<PlayerRole>.Instance.CreateDummyRole(502, 1));
				}
				list = _defaultRoleDatalist;
			}
			else
			{
				list = _roleDataList;
			}
			if (index >= list.Count)
			{
				Log.Error("index = {0}, 超出 _roleDatalist count = {1} ", index, list.Count);
				return null;
			}
			return list[index];
		}
	}
}

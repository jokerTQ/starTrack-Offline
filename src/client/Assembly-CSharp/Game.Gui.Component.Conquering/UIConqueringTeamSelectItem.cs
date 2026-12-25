using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.Conquering;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringTeamSelectItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbCredit;

		[SerializeField]
		private UIConqueringRoleInfo[] _teamRoles;

		[SerializeField]
		private UILabel _lbCreditMax;

		[SerializeField]
		private UILabel _lbTeamName;

		private int _teamID;

		private int _teamCredit;

		private Action<int, int> _onClickAction;

		private void Awake()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnClick;
		}

		public void SetOnClickAction(Action<int, int> action)
		{
			_onClickAction = action;
		}

		public void SetTeamID(int teamID)
		{
			_teamID = teamID;
		}

		public void Refresh()
		{
			UpdateInfo();
		}

		public void RefreshRecommandInfo()
		{
			UpdateRecommandInfo();
		}

		private void ButtonOnClick(GameObject go)
		{
			if (_onClickAction != null)
			{
				_onClickAction(_teamID, _teamCredit);
			}
		}

		private void UpdateRecommandInfo()
		{
			Dictionary<string, List<List<RoleData>>> teamData = SingletonBase<PlayerConquering>.Instance.RecommendData.teamData;
			int num = 1;
			List<List<RoleData>> value = null;
			string key = string.Empty;
			using (Dictionary<string, List<List<RoleData>>>.KeyCollection.Enumerator enumerator = teamData.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (num == _teamID)
					{
						key = enumerator.Current;
						teamData.TryGetValue(key, out value);
					}
					num++;
				}
			}
			for (int i = 0; i < _teamRoles.Length; i++)
			{
				if (value == null || i >= value[0].Count)
				{
					_teamRoles[i].SetRoleInfo(0, 0);
				}
				else
				{
					_teamRoles[i].SetRoleInfo(value[0][i].id, value[0][i].level);
				}
			}
			if (_lbTeamName != null && value != null)
			{
				SingletonBase<PlayerConquering>.Instance.RecommendData.playerData.TryGetValue(key, out var value2);
				_lbTeamName.text = value2;
			}
		}

		private void UpdateInfo()
		{
			PlayerConquering.ConqueringTeamData conqueringTeamData = ((!SingletonBase<PlayerConquering>.Instance.TeamData.ContainsKey(_teamID)) ? new PlayerConquering.ConqueringTeamData() : SingletonBase<PlayerConquering>.Instance.TeamData[_teamID]);
			_lbCredit.text = conqueringTeamData.credit.ToString();
			_lbCreditMax.text = "/" + SingletonBase<PlayerConquering>.Instance.TeamCreditMax;
			for (int i = 0; i < _teamRoles.Length; i++)
			{
				if (i >= conqueringTeamData.curRoleUIDs.Count)
				{
					_teamRoles[i].SetRoleInfo(0, 0);
					continue;
				}
				RoleData roleData = null;
				roleData = ((!SingletonBase<PlayerConquering>.Instance.RoleOriData.ContainsKey(conqueringTeamData.curRoleUIDs[i])) ? SingletonBase<PlayerRole>.Instance.GetRole(conqueringTeamData.curRoleUIDs[i], showErrorMsg: false) : SingletonBase<PlayerConquering>.Instance.RoleOriData[conqueringTeamData.curRoleUIDs[i]]);
				if (roleData == null)
				{
					SingletonBase<PlayerConquering>.Instance.RoleHelperData.TryGetValue(conqueringTeamData.curRoleUIDs[i], out roleData);
				}
				_teamRoles[i].SetRoleInfo(roleData.id, roleData.level, SingletonBase<PlayerConquering>.Instance.IsHelperRole(conqueringTeamData.curRoleUIDs[i]));
			}
			_teamCredit = conqueringTeamData.credit;
		}
	}
}

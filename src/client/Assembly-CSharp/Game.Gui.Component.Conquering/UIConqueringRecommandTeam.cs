using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Challenge;
using Game.Player.Conquering;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringRecommandTeam : MonoBehaviour
	{
		[SerializeField]
		private List<UIConqueringTeamSelectItem> _teamSelectItemList;

		[SerializeField]
		private UITeamInfo _teamInfo;

		private int _teamID;

		private void Awake()
		{
			for (int i = 0; i < _teamSelectItemList.Count; i++)
			{
				_teamSelectItemList[i].SetTeamID(i + 1);
				_teamSelectItemList[i].SetOnClickAction(TeamSelectItemOnClickAction);
			}
		}

		private void OnEnable()
		{
			UpdateTeamSelectItems();
		}

		private void UpdateTeamSelectItems()
		{
			if (_teamSelectItemList == null)
			{
				_teamSelectItemList = new List<UIConqueringTeamSelectItem>();
			}
			int count = SingletonBase<PlayerConquering>.Instance.RecommendData.teamData.Count;
			for (int i = 0; i < _teamSelectItemList.Count; i++)
			{
				_teamSelectItemList[i].gameObject.SetGoActive(i < count);
				_teamSelectItemList[i].RefreshRecommandInfo();
			}
			TeamSelectItemOnClickAction(1, 0);
		}

		private void TeamSelectItemOnClickAction(int teamID, int teamCredit)
		{
			_teamID = teamID;
			if (!(_teamInfo != null))
			{
				return;
			}
			Dictionary<string, List<List<RoleData>>> teamData = SingletonBase<PlayerConquering>.Instance.RecommendData.teamData;
			int num = 1;
			List<List<RoleData>> value = null;
			int value2 = 0;
			using (Dictionary<string, List<List<RoleData>>>.KeyCollection.Enumerator enumerator = teamData.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (num == _teamID)
					{
						string current = enumerator.Current;
						if (teamData.TryGetValue(current, out value))
						{
							SingletonBase<PlayerConquering>.Instance.RecommendData.playerLevel.TryGetValue(current, out value2);
							_teamInfo.Show(value, value2);
							break;
						}
					}
					num++;
				}
			}
		}
	}
}

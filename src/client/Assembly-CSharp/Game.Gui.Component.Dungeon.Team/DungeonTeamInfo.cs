using System.Collections.Generic;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Team
{
	public class DungeonTeamInfo : MonoBehaviour
	{
		private static readonly List<RoleData> EmptyData = new List<RoleData>();

		[SerializeField]
		private List<DungeonRoleInfo> _roleInfoList;

		private IList<RoleData> _teamData;

		public IList<RoleData> SubTeamData;

		public IList<RoleData> TeamData
		{
			get
			{
				if (_teamData == null)
				{
					return EmptyData;
				}
				return _teamData;
			}
			set
			{
				_teamData = value;
			}
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void UpdateData()
		{
			for (int i = 0; i < _roleInfoList.Count; i++)
			{
				if (i < TeamData.Count)
				{
					_roleInfoList[i].Data = TeamData[i];
					if (SubTeamData != null && i < SubTeamData.Count)
					{
						_roleInfoList[i].SubData = SubTeamData[i];
					}
				}
				else
				{
					_roleInfoList[i].Data = null;
					_roleInfoList[i].SubData = null;
				}
			}
			for (int j = 0; j < _roleInfoList.Count; j++)
			{
				_roleInfoList[j].UpdateData();
			}
		}

		public void SetVisible(bool value)
		{
			if (value)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}

		public void Hide()
		{
			base.transform.localScale = Vector3.zero;
		}

		public void Show()
		{
			base.transform.localScale = Vector3.one;
		}
	}
}

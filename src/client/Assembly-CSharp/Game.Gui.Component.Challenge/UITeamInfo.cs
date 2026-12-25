using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Challenge
{
	public class UITeamInfo : MonoBehaviour
	{
		[SerializeField]
		private UITeamInfoRoleItem[] roleItem;

		[SerializeField]
		private UIButton closeCollider;

		[SerializeField]
		private UILabel playerLv;

		[SerializeField]
		private UILabel teamScore;

		private List<RoleData> teamRole;

		private int _index;

		private void Awake()
		{
			UIEventListener.Get(closeCollider.gameObject).onClick = Close;
			for (int i = 0; i < roleItem.Length; i++)
			{
				roleItem[i].Index = i;
				UIEventListener.Get(roleItem[i].gameObject).onClick = ShowCharInfo;
			}
			teamRole = new List<RoleData>();
		}

		public void Show(List<List<RoleData>> team, int lv)
		{
			if (team == null)
			{
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			teamRole.Clear();
			for (int i = 0; i < roleItem.Length; i++)
			{
				int num = i / 4;
				int num2 = i % 4;
				if (num < team.Count && num2 < team[num].Count)
				{
					roleItem[i].SetData(team[num][num2]);
					teamRole.Add(team[num][num2]);
				}
				else
				{
					roleItem[i].SetData(null);
				}
			}
			teamScore.text = RoleUtil.GetTeamScore(teamRole).ToString();
			playerLv.text = lv.ToString();
		}

		private void Close(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void ShowCharInfo(GameObject go)
		{
			UITeamInfoRoleItem component = go.GetComponent<UITeamInfoRoleItem>();
			if (component == null)
			{
				Log.Error("UITeamInfoRoleItem is null");
			}
			else if (component.Role != null)
			{
				_index = component.Index;
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, SetCharInfo);
			}
		}

		private void SetCharInfo()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRoleList(teamRole, _index, DisplayType.Player);
		}
	}
}

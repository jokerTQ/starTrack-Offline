using System.Collections.Generic;
using System.Text;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Colosseum;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelColosseumFirstCompetition : PanelBase
	{
		[SerializeField]
		private GameObject _defaultInfo;

		[SerializeField]
		private GameObject _banModeInfo;

		[SerializeField]
		private UIColosseumEntry uiFirstEntry;

		[SerializeField]
		private UILabel _lbNomalPLusRole;

		[SerializeField]
		private UILabel _lbBanModePLusRole;

		[SerializeField]
		private UILabel _lbBanModeBanRole;

		[SerializeField]
		private GameObject _defaultEntry;

		[SerializeField]
		private GameObject _nomalEntry;

		[SerializeField]
		private GameObject _banModeEntry;

		protected override void OnPanelAwake()
		{
			_defaultEntry.GetOrAddComponent<UIEventListener>().onClick = OnClickNomalEntry;
			_nomalEntry.GetOrAddComponent<UIEventListener>().onClick = OnClickNomalEntry;
			_banModeEntry.GetOrAddComponent<UIEventListener>().onClick = OnClickBanModeEntry;
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			_defaultInfo.SetGoActive(!SingletonBase<PlayerArena>.Instance.IsBanModeOn);
			_banModeInfo.SetGoActive(SingletonBase<PlayerArena>.Instance.IsBanModeOn);
			PanelColosseum panel = BR.GCorePanelMgr.GetPanel<PanelColosseum>();
			if ((bool)panel)
			{
				BR.GPanelMgr.SubPanelChangeReturnBtnDepth(panel.ExitColosseum, this);
			}
			if (SingletonBase<PlayerArena>.Instance.IsBanModeOn)
			{
				using (Dictionary<ArenaMode, ArenaData>.Enumerator enumerator = SingletonBase<PlayerArena>.Instance.ArenaDic.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SingletonBase<PlayerArena>.Instance.RequestServerArenaDataSync(enumerator.Current.Key);
					}
				}
			}
			SingletonBase<PlayerArena>.Instance.Event.AddNotExistListener(1, OnArenaSynced);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			InitPlusAndBanRoleUI();
		}

		protected override void OnPanelDisable()
		{
			SingletonBase<PlayerArena>.Instance.Event.RemoveExistListener(1, OnArenaSynced);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
		}

		protected override void OnPanelDestroy()
		{
		}

		private void OnClickNomalEntry(GameObject go)
		{
			SingletonBase<PlayerArena>.Instance.CurrentMode = ArenaMode.Normal;
			OnClickEntry();
		}

		private void OnClickBanModeEntry(GameObject go)
		{
			SingletonBase<PlayerArena>.Instance.CurrentMode = ArenaMode.Ban;
			OnClickEntry();
		}

		private void OnClickEntry()
		{
			if (SingletonBase<PlayerArena>.Instance.IndividualGeneral.honorScore == 0)
			{
				uiFirstEntry.CheckHasArenaTeam();
				SingletonBase<PlayerArena>.Instance.RequestServerSeasonStart();
			}
			else
			{
				SingletonBase<PlayerArena>.Instance.RequestServerArenaDataSync();
			}
			PanelUtil.CheckToLaunchPanel("panel_colosseum", PanelAnchor.Center, OnLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1);
			BR.GCorePanelMgr.RemovePanel("panel_colosseum_first_competition");
			CloseQuickBarColosseumNotice();
		}

		private void InitPlusAndBanRoleUI()
		{
			int[] plusRoleGroup = SingletonBase<PlayerArena>.Instance.ArenaDic[ArenaMode.Normal].arenaAchievement.plusRoleGroup;
			int[] plusRoleGroup2 = SingletonBase<PlayerArena>.Instance.ArenaDic[ArenaMode.Ban].arenaAchievement.plusRoleGroup;
			int[] banRoleGroup = SingletonBase<PlayerArena>.Instance.ArenaDic[ArenaMode.Ban].arenaAchievement.banRoleGroup;
			SetPlusAndBanRoleLabel(plusRoleGroup, _lbNomalPLusRole);
			SetPlusAndBanRoleLabel(plusRoleGroup2, _lbBanModePLusRole);
			SetPlusAndBanRoleLabel(banRoleGroup, _lbBanModeBanRole);
		}

		private void SetPlusAndBanRoleLabel(int[] roleGroup, UILabel label)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < roleGroup.Length; i++)
			{
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleGroup[i]);
				stringBuilder.Append(RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo).Name);
				if (i + 1 < roleGroup.Length)
				{
					stringBuilder.Append("\n");
				}
			}
			label.text = stringBuilder.ToString();
		}

		private void ClosePanel()
		{
			BR.GCorePanelMgr.RemovePanel("panel_colosseum");
			if (BR.GCorePanelMgr.HasPanel("panel_colosseum_first_competition"))
			{
				BR.GCorePanelMgr.RemovePanel("panel_colosseum_first_competition");
			}
			if (BR.GCorePanelMgr.HasPanel("panel_colosseum_team_editor"))
			{
				BR.GCorePanelMgr.RemovePanel("panel_colosseum_team_editor");
			}
			if (BR.GCorePanelMgr.HasPanel("panel_colosseum_ranking"))
			{
				BR.GCorePanelMgr.RemovePanel("panel_colosseum_ranking");
			}
			if (BR.GCorePanelMgr.HasPanel("panel_colosseum_reward"))
			{
				BR.GCorePanelMgr.RemovePanel("panel_colosseum_reward");
			}
		}

		private void CloseQuickBarColosseumNotice()
		{
			PanelQuickBar panel = BR.GCorePanelMgr.GetPanel<PanelQuickBar>("panel_main_quickbar");
			if ((bool)panel)
			{
				panel.UpdateColosseumNotice(false);
				panel.UpdateEventNotice(isShow: false);
			}
		}

		private void OnLaunchedPanelColosseumDo()
		{
			BR.GCorePanelMgr.GetPanel<PanelColosseum>().InitWithCurrentMode();
		}

		private void OnArenaSynced(ArenaEvent evt)
		{
			InitPlusAndBanRoleUI();
		}
	}
}

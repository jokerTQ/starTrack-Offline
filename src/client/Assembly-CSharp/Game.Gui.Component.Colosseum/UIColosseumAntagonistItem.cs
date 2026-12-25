using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Arena;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumAntagonistItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel mInfo;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mForce;

		[SerializeField]
		private UILabel mPSNID;

		[SerializeField]
		private UISprite[] mMemberIcon;

		[SerializeField]
		private UISprite[] mMemberIconAvatarBack;

		[SerializeField]
		private UIButton btnBattle;

		[SerializeField]
		private UIButton btnInfo;

		[SerializeField]
		private GameObject btnDisable;

		[SerializeField]
		private UIButton[] _roleBtns;

		private string UID;

		private void Awake()
		{
			EventDelegate.Add(btnBattle.onClick, onClick_Battle);
			for (int i = 0; i < _roleBtns.Length; i++)
			{
				EventDelegate eventDelegate = new EventDelegate(this, "OnRoleBtnClick");
				eventDelegate.parameters[0] = new EventDelegate.Parameter(i);
				_roleBtns[i].onClick.Add(eventDelegate);
			}
		}

		private void OnDestory()
		{
		}

		public void SetInfo(ArenaPlayerInfo rival)
		{
			Dictionary<string, RoleData> teams = rival.teams;
			string text = "th";
			switch (rival.rank)
			{
			case 0:
				text = "st";
				break;
			case 1:
				text = "nd";
				break;
			case 2:
				text = "rd";
				break;
			default:
				text = "th";
				break;
			}
			UID = rival.uid;
			mInfo.text = $"{rival.playername}";
			mRank.text = $"{rival.rank + 1}{text}";
			mForce.text = rival.tbp.ToString();
			string text2 = CommonUtil.PName(rival.ptype, rival.pid);
			mPSNID.text = text2;
			string empty = string.Empty;
			for (int i = 0; i < mMemberIcon.Length; i++)
			{
				empty = (i + 1).ToString();
				if (teams.ContainsKey(empty))
				{
					mMemberIcon[i].gameObject.SetGoActive(bActive: true);
					AtlasUtil.LoadAtlas(teams[empty].Portrait110, mMemberIcon[i]);
					mMemberIconAvatarBack[i].gameObject.SetGoActive(bActive: true);
					CommonUtil.SetAvatarBonusBack(mMemberIconAvatarBack[i], teams[empty].AvatarBonusRank);
				}
				else
				{
					mMemberIcon[i].gameObject.SetGoActive(bActive: false);
					mMemberIconAvatarBack[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (rival.win_cnt > 0 || rival.win_cnt < -2)
			{
				btnBattle.gameObject.SetGoActive(bActive: false);
				btnDisable.SetGoActive(bActive: true);
			}
			else
			{
				btnBattle.gameObject.SetGoActive(bActive: true);
				btnDisable.SetGoActive(bActive: false);
			}
		}

		public bool GetStatus()
		{
			return btnBattle.gameObject.activeSelf;
		}

		private void onClick_Battle()
		{
			PanelUtil.CheckToLaunchPanel("panel_colosseum", PanelAnchor.Center, OnClickBattleLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnRoleBtnClick(int btnIndex)
		{
			SingletonBase<PlayerArena>.Instance.PreviewPlayer(UID, btnIndex);
		}

		private void OnClickBattleLaunchedPanelColosseumDo()
		{
			if (SingletonBase<PlayerArena>.Instance.MyArenaTeam.teams.Count == 4)
			{
				SingletonBase<PlayerArena>.Instance.CurrentAntagonistsUID = UID;
				BR.GCorePanelMgr.GetPanel<PanelColosseum>().StartBattle(UID);
			}
			else
			{
				BR.GSceneMgr.ShowConfirmMsg(2651, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}
	}
}

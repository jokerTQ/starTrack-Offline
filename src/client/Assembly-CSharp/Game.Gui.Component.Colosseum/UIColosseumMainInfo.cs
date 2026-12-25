#define LOG_DEBUG
using System.Linq;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Panel;
using Game.Player.Arena;
using Game.Player.Role;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumMainInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel mTheme;

		[SerializeField]
		private UILabel mScore;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UILabel mWon;

		[SerializeField]
		private UILabel mLost;

		[SerializeField]
		private UILabel mLastScore;

		[SerializeField]
		private UILabel mBestScore;

		[SerializeField]
		private UILabel mBattleForce;

		[SerializeField]
		private UISprite[] mRoleIcons;

		[SerializeField]
		private UILabel[] mRoleAttrBonuses;

		[SerializeField]
		private FormationRoleSub[] mFormationRoleSub;

		private R_DesignTextForm textTable;

		public void Init()
		{
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			RefreshAchievement();
			RefreshTeamMember();
			for (int i = 0; i < mFormationRoleSub.Length; i++)
			{
				UIEventListener.Get(mFormationRoleSub[i].gameObject).onClick = OnRoleClick;
			}
		}

		public void RefreshAchievement()
		{
			if (SingletonBase<PlayerArena>.Instance.IndividualGeneral != null)
			{
				if (textTable == null)
				{
					textTable = RTDesignUtil.TextForm;
				}
				ArenaAchievement individualGeneral = SingletonBase<PlayerArena>.Instance.IndividualGeneral;
				mScore.text = individualGeneral.honorScore.ToString();
				mRank.text = (individualGeneral.rank + 1).ToString();
				mWon.text = $"{individualGeneral.wonSelf} (+ {individualGeneral.wonDefense})";
				mLost.text = $"{individualGeneral.lostSelf} (+ {individualGeneral.lostDefense})";
				string text = ((individualGeneral.lastScore != 0) ? getRankTxt(individualGeneral.lastRank) : "-");
				mLastScore.text = text;
				mBestScore.text = individualGeneral.lastScore.ToString();
				mTheme.text = textTable.GetText(individualGeneral.themeTextID);
			}
		}

		public void RefreshTeamMember()
		{
			if (SingletonBase<PlayerArena>.Instance.MyArenaTeam == null)
			{
				Log.Debug("Player Arena Team is NULL !!!");
				reset();
				return;
			}
			ArenaPlayerInfo myArenaTeam = SingletonBase<PlayerArena>.Instance.MyArenaTeam;
			string empty = string.Empty;
			for (int i = 0; i < mRoleIcons.Length; i++)
			{
				empty = (i + 1).ToString();
				if (myArenaTeam.teams.ContainsKey(empty))
				{
					mRoleIcons[i].gameObject.SetGoActive(bActive: true);
					mFormationRoleSub[i].SetRole(myArenaTeam.teams[empty]);
					mRoleAttrBonuses[i].gameObject.SetGoActive(bActive: true);
					mRoleAttrBonuses[i].text = myArenaTeam.teams[empty].GetAttrBonusText();
				}
				else
				{
					mRoleIcons[i].gameObject.SetGoActive(bActive: false);
					mRoleAttrBonuses[i].gameObject.SetGoActive(bActive: false);
					mFormationRoleSub[i].ResetRole();
				}
			}
			int teamScore = RoleUtil.GetTeamScore(myArenaTeam.teams.Values.ToList(), doConstructRole: true);
			mBattleForce.text = teamScore.ToString();
		}

		private string getRankTxt(int rank)
		{
			string text = "th";
			switch (rank)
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
			return $"{rank + 1}{text}";
		}

		private void reset()
		{
			for (int i = 0; i < mRoleIcons.Length; i++)
			{
				mRoleIcons[i].gameObject.SetGoActive(bActive: false);
				mRoleAttrBonuses[i].gameObject.SetGoActive(bActive: false);
			}
			mBattleForce.text = "0";
		}

		private void OnRoleClick(GameObject go)
		{
			FormationRoleSub component = go.GetComponent<FormationRoleSub>();
			if (!(component == null) && component.Role != null)
			{
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
				{
					PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
					panel.SetRole(go.GetComponent<FormationRoleSub>().Role, DisplayType.Normal);
				});
			}
		}
	}
}

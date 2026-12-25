using System;
using System.Collections.Generic;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Conquering;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringRivalMenu : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnStart;

		[SerializeField]
		private UIButton _btnRecommendTeam;

		[SerializeField]
		private UIGrid _gridButton;

		[SerializeField]
		private UILabel _lbTeamCombatScore;

		[SerializeField]
		private UILabel _lbStage;

		[SerializeField]
		private List<UIConqueringRoleInfo> _rivalRoles;

		[SerializeField]
		private GameObject _combatTip;

		public Action ConfirmOnClick { get; set; }

		public Action RecommendOnClick { get; set; }

		public int stageID { get; set; }

		public void SetRivalInfo(ConqueringRivalInfo rivalInfo)
		{
			UpdateInfo(rivalInfo);
		}

		public void SetCombatTipVisiable(bool visiable)
		{
			_combatTip.SetGoActive(visiable);
		}

		private void Awake()
		{
			_btnStart.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonStartOnClick;
			_btnRecommendTeam.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonRecommand;
			bool bActive = RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("ConqueringRecommendTeam");
			_btnRecommendTeam.gameObject.SetGoActive(bActive);
			_gridButton.Reposition();
		}

		private void ButtonStartOnClick(GameObject go)
		{
			if (ConfirmOnClick != null)
			{
				ConfirmOnClick();
			}
		}

		private void ButtonRecommand(GameObject go)
		{
			if (RecommendOnClick != null)
			{
				RecommendOnClick();
			}
		}

		private void UpdateInfo(ConqueringRivalInfo rivalInfo)
		{
			_lbTeamCombatScore.text = rivalInfo.CombatScore.ToString();
			_lbStage.text = rivalInfo.StageID.ToString();
			for (int i = 0; i < _rivalRoles.Count; i++)
			{
				int roleID = ((i < rivalInfo.RoleIDs.Count) ? rivalInfo.RoleIDs[i] : 0);
				int roleLevel = ((i < rivalInfo.RoleLevels.Count) ? rivalInfo.RoleLevels[i] : 0);
				_rivalRoles[i].SetRoleInfo(roleID, roleLevel);
			}
			_btnStart.isEnabled = ConqueringUtil.IsStageStartable(rivalInfo.StageID);
			stageID = rivalInfo.StageID;
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common.Remote;
using Game.Player.Conquering;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringTeamSelectMenu : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private List<UIConqueringTeamSelectItem> _teamSelectItemList;

		[SerializeField]
		private UIRemoteCtrl _stageRemoteCtrl;

		private int _DEFAULT_REMOTE_CONTROL_INDEX = 1;

		private int _CONFIRM_BTN_REMOTE_CONTROL_INDEX = 4;

		private int _teamID;

		public Action<int> ConfirmOnClick { get; set; }

		public Action CancelOnClick { get; set; }

		private void Awake()
		{
			_btnConfirm.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonConfirmOnClick;
			for (int i = 0; i < _teamSelectItemList.Count; i++)
			{
				_teamSelectItemList[i].SetTeamID(i + 1);
				_teamSelectItemList[i].SetOnClickAction(TeamSelectItemOnClickAction);
			}
		}

		private void OnEnable()
		{
			UpdateTeamSelectItems();
			UpdateConfirmButton();
			UpdateRemoteControlIndex();
		}

		private void ButtonConfirmOnClick(GameObject go)
		{
			if (ConfirmOnClick != null)
			{
				ConfirmOnClick(_teamID);
			}
		}

		private void ButtonCancelOnClick(GameObject go)
		{
			if (CancelOnClick != null)
			{
				CancelOnClick();
			}
		}

		private void TeamSelectItemOnClickAction(int teamID, int teamCredit)
		{
			_teamID = teamID;
			UpdateConfirmButton();
		}

		private void UpdateTeamSelectItems()
		{
			if (_teamSelectItemList == null)
			{
				_teamSelectItemList = new List<UIConqueringTeamSelectItem>();
			}
			for (int i = 0; i < _teamSelectItemList.Count; i++)
			{
				_teamSelectItemList[i].Refresh();
			}
		}

		private void UpdateConfirmButton()
		{
			bool flag = true;
			if (SingletonBase<PlayerConquering>.Instance.ChallengedCount <= 0)
			{
				for (int i = 0; i < 3; i++)
				{
					int key = i + 1;
					if (SingletonBase<PlayerConquering>.Instance.TeamData[key].curRoleUIDs.Count == 0)
					{
						flag = false;
						break;
					}
				}
			}
			PlayerConquering.ConqueringTeamData conqueringTeamData = ((!SingletonBase<PlayerConquering>.Instance.TeamData.ContainsKey(_teamID)) ? null : SingletonBase<PlayerConquering>.Instance.TeamData[_teamID]);
			_btnConfirm.isEnabled = flag && conqueringTeamData != null && conqueringTeamData.curRoleUIDs.Count > 0 && conqueringTeamData.credit > 0;
		}

		private void UpdateRemoteControlIndex()
		{
		}
	}
}

using System;
using System.Collections.Generic;
using AnimationOrTween;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Team
{
	public class DungeonTeamTargetSelectMenu : UIAlphaWindowBase
	{
		private static readonly List<RoleData> EmptyData = new List<RoleData>();

		[SerializeField]
		private List<DungeonTeamTargetSelectItem> _forwardTeamList;

		[SerializeField]
		private List<DungeonTeamTargetSelectItem> _waitingTeamList;

		[SerializeField]
		private UIClick _cancelButton;

		[SerializeField]
		private UILabel _uiUsingItemAmount;

		private Action<DungeonTeamTargetSelectItem> _onClickTarget;

		private IList<RoleData> _forwardTeam;

		private IList<RoleData> _waitingTeam;

		public UILabel ItemAmount => _uiUsingItemAmount;

		public Action<DungeonTeamTargetSelectItem> OnClickTarget
		{
			get
			{
				return _onClickTarget;
			}
			set
			{
				for (int i = 0; i < _forwardTeamList.Count; i++)
				{
					_forwardTeamList[i].OnTargetClick = value;
					_forwardTeamList[i].gameObject.GetOrAddComponent<UIEventListener>().onClick = _forwardTeamList[i].OnBtnClick;
				}
				for (int j = 0; j < _waitingTeamList.Count; j++)
				{
					_waitingTeamList[j].OnTargetClick = value;
					_waitingTeamList[j].gameObject.GetOrAddComponent<UIEventListener>().onClick = _waitingTeamList[j].OnBtnClick;
				}
				_onClickTarget = value;
			}
		}

		public IList<RoleData> ForwardTeam
		{
			get
			{
				if (_forwardTeam == null)
				{
					return EmptyData;
				}
				return _forwardTeam;
			}
			set
			{
				_forwardTeam = value;
			}
		}

		public IList<RoleData> WaitingTeam
		{
			get
			{
				if (_waitingTeam == null)
				{
					return EmptyData;
				}
				return _waitingTeam;
			}
			set
			{
				_waitingTeam = value;
			}
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void UpdateData()
		{
			for (int i = 0; i < _forwardTeamList.Count; i++)
			{
				if (i < ForwardTeam.Count)
				{
					_forwardTeamList[i].Data = ForwardTeam[i];
					if (i < WaitingTeam.Count)
					{
						_forwardTeamList[i].SubData = WaitingTeam[i];
					}
				}
				else
				{
					_forwardTeamList[i].Data = null;
					_forwardTeamList[i].SubData = null;
				}
			}
			for (int j = 0; j < _waitingTeamList.Count; j++)
			{
				if (j < WaitingTeam.Count)
				{
					_waitingTeamList[j].Data = WaitingTeam[j];
					_waitingTeamList[j].SubData = null;
				}
				else
				{
					_waitingTeamList[j].Data = null;
					_waitingTeamList[j].SubData = null;
				}
			}
			for (int k = 0; k < _forwardTeamList.Count; k++)
			{
				_forwardTeamList[k].UpdateData();
			}
			for (int l = 0; l < _waitingTeamList.Count; l++)
			{
				_waitingTeamList[l].UpdateData();
			}
		}

		protected override void OnShow(object obj)
		{
			BR.GPanelMgr.PushReturnEvent(OnLeftClick, this);
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(value: true);
			}
			UpdateData();
			ShowHoverResult(_forwardTeamList);
			ShowHoverResult(_waitingTeamList);
		}

		private void ShowHoverResult(List<DungeonTeamTargetSelectItem> itemList)
		{
			if (itemList == null)
			{
				return;
			}
			for (int i = 0; i < itemList.Count; i++)
			{
				UIPlayTween component = itemList[i].gameObject.GetComponent<UIPlayTween>();
				if (component != null && component.trigger == Trigger.OnHoverTrue)
				{
					component.Play(forward: true);
				}
			}
		}

		private void OnLeftClick()
		{
			Hide();
		}
	}
}

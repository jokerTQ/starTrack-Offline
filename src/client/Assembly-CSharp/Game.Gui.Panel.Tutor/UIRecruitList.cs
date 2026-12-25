using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UIRecruitList : MonoBehaviour
	{
		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollView;

		[SerializeField]
		private UIRecruitListItem _cardRes;

		[SerializeField]
		private UILabel _num;

		private List<UIRecruitListItem> _list = new List<UIRecruitListItem>();

		private void OnEnable()
		{
			InitUI();
			AddEvents();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvents();
			}
		}

		private void InitUI()
		{
			HideList();
			List<RefereeInfo> referee = SingletonBase<PlayerReferee>.Instance.referee;
			if (referee != null)
			{
				for (int i = 0; i < referee.Count; i++)
				{
					RefereeInfo info = referee[i];
					UIRecruitListItem orCreateUIRecruitListItem = GetOrCreateUIRecruitListItem(i);
					orCreateUIRecruitListItem.SetInfo(info);
					orCreateUIRecruitListItem.gameObject.SetGoActive(bActive: true);
				}
				_grid.Reposition();
				_scrollView.ResetPosition();
				_num.text = $"{referee.Count}/{15}";
			}
		}

		private UIRecruitListItem GetOrCreateUIRecruitListItem(int i)
		{
			if (i < _list.Count)
			{
				return _list[i];
			}
			UIRecruitListItem uIRecruitListItem = (UIRecruitListItem)UnityEngine.Object.Instantiate(_cardRes);
			uIRecruitListItem.OnRemove = OnRecruitRemove;
			_grid.transform.AddChild(uIRecruitListItem.transform);
			uIRecruitListItem.transform.localScale = Vector3.one;
			uIRecruitListItem.transform.localRotation = Quaternion.identity;
			_list.Add(uIRecruitListItem);
			return uIRecruitListItem;
		}

		private void HideList()
		{
			for (int i = 0; i < _list.Count; i++)
			{
				_list[i].gameObject.SetGoActive(bActive: false);
			}
			_num.text = $"{0}/{15}";
		}

		private void AddEvents()
		{
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(1, OnSync);
			SingletonBase<PlayerReferee>.Instance.Event.AddNotExistListener(2, OnError);
		}

		private void RemoveEvents()
		{
			SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(1, OnSync);
			SingletonBase<PlayerReferee>.Instance.Event.RemoveExistListener(2, OnError);
		}

		private void OnSync(RefereeEvent obj)
		{
			BR.GPanelMgr.UnRegPureNeedShow("RefereeUpdate");
			InitUI();
		}

		private void OnError(RefereeEvent obj)
		{
			BR.GPanelMgr.UnRegPureNeedShow("RefereeUpdate");
		}

		private void OnRecruitRemove(RefereeInfo info)
		{
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				BR.GPanelMgr.RegPureNeedShow("RefereeUpdate");
				SingletonBase<PlayerReferee>.Instance.RequestServerRefereeRemove(info.PlayerInfo.uid);
			};
			BR.GSceneMgr.ShowConfirmCacelMsg(2001403, confirmCb, null);
		}
	}
}

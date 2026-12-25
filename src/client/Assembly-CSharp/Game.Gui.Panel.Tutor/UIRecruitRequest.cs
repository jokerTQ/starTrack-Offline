using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel.Tutor
{
	public class UIRecruitRequest : MonoBehaviour
	{
		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollView;

		[SerializeField]
		private UIRecruitInfo _cardRes;

		[SerializeField]
		private UILabel _num;

		private List<UIRecruitInfo> _list = new List<UIRecruitInfo>();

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
			List<RefereeInfo> applys = SingletonBase<PlayerReferee>.Instance.applys;
			if (applys != null)
			{
				for (int i = 0; i < applys.Count; i++)
				{
					RefereeInfo info = applys[i];
					UIRecruitInfo orCreateUIRecruitInfo = GetOrCreateUIRecruitInfo(i);
					orCreateUIRecruitInfo.SetInfo(info);
					orCreateUIRecruitInfo.gameObject.SetGoActive(bActive: true);
				}
				_grid.Reposition();
				_scrollView.ResetPosition();
				_num.text = $"{applys.Count}/{15}";
			}
		}

		private void HideList()
		{
			for (int i = 0; i < _list.Count; i++)
			{
				_list[i].gameObject.SetGoActive(bActive: false);
			}
			_num.text = $"{0}/{15}";
		}

		private UIRecruitInfo GetOrCreateUIRecruitInfo(int i)
		{
			if (i < _list.Count)
			{
				return _list[i];
			}
			UIRecruitInfo uIRecruitInfo = (UIRecruitInfo)Object.Instantiate(_cardRes);
			uIRecruitInfo.OnApply = OnRefereeApply;
			uIRecruitInfo.OnBreak = OnRefereeBreak;
			_grid.transform.AddChild(uIRecruitInfo.transform);
			uIRecruitInfo.transform.localScale = Vector3.one;
			uIRecruitInfo.transform.localRotation = Quaternion.identity;
			_list.Add(uIRecruitInfo);
			return uIRecruitInfo;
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

		private void OnRefereeApply(RefereeInfo info)
		{
			BR.GPanelMgr.RegPureNeedShow("RefereeUpdate");
			SingletonBase<PlayerReferee>.Instance.RequestServerRefereeAccept(info.PlayerInfo.uid);
		}

		private void OnRefereeBreak(RefereeInfo info)
		{
			BR.GPanelMgr.RegPureNeedShow("RefereeUpdate");
			SingletonBase<PlayerReferee>.Instance.RequestServerRefereeReject(info.PlayerInfo.uid);
		}
	}
}

using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.EndlessTower;
using Game.Player.Friend;
using Game.Player.Quest;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.EndlessTower
{
	public class TowerStageInfo : MonoBehaviour
	{
		private class CompareHighestStage : IComparer<Friend>
		{
			public int Compare(Friend x, Friend y)
			{
				int alv = x.alv;
				int alv2 = y.alv;
				if (alv > alv2)
				{
					return -1;
				}
				if (alv == alv2)
				{
					return 0;
				}
				return 1;
			}
		}

		private const int BasicTreasureBoxClose = 3101;

		private const int BasicTreasureBoxOpen = 3102;

		[SerializeField]
		private GameObject _lockObj;

		[SerializeField]
		private GameObject _bgObj;

		[SerializeField]
		private GameObject _selectObj;

		[SerializeField]
		private UISprite _stageBg;

		[SerializeField]
		private GameObject _friendObj;

		[SerializeField]
		private UISprite _friendSprite;

		[SerializeField]
		private List<GameObject> _multiFriendObjs;

		[SerializeField]
		private UISprite _treasure;

		[SerializeField]
		private UILabel _stageNameLabel;

		[SerializeField]
		private UIClick _click;

		[SerializeField]
		private UIButton _button;

		[SerializeField]
		private int _stageNameFmtId;

		[SerializeField]
		private GameObject _rating;

		[SerializeField]
		private UISprite[] _ratingStar;

		private EventDispatcher<TowerStageEvent> _event;

		private List<Friend> _friends = new List<Friend>();

		public R_DesignEndlessTowerRow DesignData { get; private set; }

		public EventDispatcher<TowerStageEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<TowerStageEvent>();
				}
				return _event;
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			if (_friends != null && _friends.Count > 0)
			{
				_friends.Clear();
			}
			_friends = null;
		}

		public void Init(R_DesignEndlessTowerRow row)
		{
			DesignData = row;
			CheckState();
			UpdateTreasureFacade(row);
			UpdateLabel(row.Sort);
			ResetBg(row.StageBg);
			UpdateRating();
			base.gameObject.SetGoActive(bActive: true);
		}

		public void UpdateState()
		{
			CheckState();
			UpdateTreasureFacade(DesignData);
		}

		public void Clear()
		{
			RemoveClickEvent();
		}

		public void TryFocus()
		{
			_selectObj.SetGoActive(bActive: true);
		}

		public void UnFocus()
		{
			_selectObj.SetGoActive(bActive: false);
		}

		public void CheckState()
		{
			if (IsAchvSumEnoughUnlock())
			{
				SetLock(!QuestUtil.IsBrowsable(DesignData.Quest));
			}
			else
			{
				SetLock(isLock: true);
			}
		}

		public bool IsAchvSumEnoughUnlock()
		{
			int totalAchievedStarValue = SingletonBase<PlayerEndlessTower>.Instance.TotalAchievedStarValue;
			return totalAchievedStarValue >= DesignData.UnlockAchvSum;
		}

		private void SetLock(bool isLock)
		{
			_lockObj.SetGoActive(isLock);
			_bgObj.SetGoActive(!isLock);
			_rating.SetGoActive(!isLock);
			_click.Event.AddNotExistListener(1, OnSelect);
		}

		private void RemoveClickEvent()
		{
			_click.Event.RemoveExistListener(1, OnSelect);
		}

		private void OnSelect(UIClickEvent evt)
		{
			Event.Dispatch(1, new TowerStageEvent(this));
		}

		private void UpdateTreasureFacade(R_DesignEndlessTowerRow row)
		{
			bool flag = QuestUtil.GetStatus(row.Quest) == QuestStatus.Completed;
			int num = ((!flag) ? row.TreasureFacade : row.TreasureFacadeOpen);
			if (num != 0)
			{
				AtlasUtil.LoadAtlas(num, _treasure);
			}
			else if (_treasure != null)
			{
				AtlasUtil.LoadAtlas((!flag) ? 3101 : 3102, _treasure);
			}
		}

		private void UpdateLabel(int order)
		{
			_stageNameLabel.text = ((_stageNameFmtId == 0) ? $">> {order} <<" : string.Format(CommonUtil.GetText(_stageNameFmtId), order));
		}

		private void UpdateRating()
		{
			for (int i = 0; i < DesignData.StageAchvs.Length; i++)
			{
				int achvID = DesignData.StageAchvs[i];
				if (TowerUtil.IsAchieved(achvID))
				{
					_ratingStar[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_ratingStar[i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void ResetBg(int stageBg)
		{
			if (stageBg != 0)
			{
				AtlasUtil.LoadAtlas(stageBg, _stageBg);
			}
		}

		public void AddFriend(Friend friend)
		{
			_friends.Add(friend);
			_friends.Sort(new CompareHighestStage());
			_friendObj.SetGoActive(bActive: true);
			for (int i = 0; i < _multiFriendObjs.Count; i++)
			{
				_multiFriendObjs[i].SetGoActive(bActive: false);
			}
			for (int j = 0; j < _friends.Count; j++)
			{
				if (j == 0)
				{
					AtlasUtil.LoadAtlas(_friends[j].helper.Portrait110, _friendSprite);
					continue;
				}
				if (j > _multiFriendObjs.Count)
				{
					break;
				}
				_multiFriendObjs[j - 1].SetGoActive(bActive: true);
			}
		}

		public void ResetFriend()
		{
			_friendObj.SetGoActive(bActive: false);
			_friends.Clear();
			_friendSprite.spriteName = string.Empty;
			for (int i = 0; i < _multiFriendObjs.Count; i++)
			{
				_multiFriendObjs[i].SetGoActive(bActive: false);
			}
		}
	}
}

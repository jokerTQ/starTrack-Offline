using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Achievement;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleRatingRewardMenu : MonoBehaviour
	{
		[SerializeField]
		private UIQuickBattleRatingRewardItem[] _items;

		private int _group;

		private void OnEnable()
		{
			AddEvent();
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
			}
		}

		public void SetRatingGroup(int group)
		{
			_group = group;
			RefreshInfo();
		}

		private void AchievementConditionChanged(AchievementEvent evt)
		{
			RefreshInfo();
		}

		private void RefreshInfo()
		{
			List<int> list = new List<int>();
			if (RTDesignUtil.AchievementForm.TrainingEventGroupList.ContainsKey(_group))
			{
				list = RTDesignUtil.AchievementForm.TrainingEventGroupList[_group];
			}
			ActivateUI(list);
			SetItemInfo(list);
		}

		private void ActivateUI(List<int> achvList)
		{
			base.gameObject.SetGoActive(achvList.Count != 0);
		}

		private void SetItemInfo(List<int> achvList)
		{
			for (int i = 0; i < _items.Length; i++)
			{
				if (i < achvList.Count)
				{
					_items[i].SetAchvID(achvList[i]);
				}
			}
		}

		private void AddEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, AchievementConditionChanged);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, AchievementConditionChanged);
		}
	}
}

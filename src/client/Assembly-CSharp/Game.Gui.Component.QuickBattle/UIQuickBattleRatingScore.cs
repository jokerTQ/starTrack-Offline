using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Achievement;
using UnityEngine;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleRatingScore : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbScore;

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
			List<int> list = null;
			if (_group != 0 && RTDesignUtil.AchievementForm.TrainingEventStageList.ContainsKey(_group))
			{
				list = RTDesignUtil.AchievementForm.TrainingEventStageList[_group];
			}
			base.gameObject.SetGoActive(list != null && list.Count > 0);
			int num = 0;
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					int achvID = list[i];
					if (SingletonBase<PlayerAchievement>.Instance.GetAchievement(achvID).IsAchieved)
					{
						num++;
					}
				}
			}
			_lbScore.text = $"{num}";
		}

		private void AddEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(2, AchievementConditionChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.AddNotExistListener(3, AchievementConditionChanged);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(2, AchievementConditionChanged);
			SingletonBase<PlayerAchievement>.Instance.Event.RemoveExistListener(3, AchievementConditionChanged);
		}
	}
}

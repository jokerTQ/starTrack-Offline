using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Achievement;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIAchievementTabItem : MonoBehaviour
	{
		private const string _MAIN_TAB_SPRITE = "btn_MainItem";

		private const string _SUB_TAB_SPRITE = "btn_SubItem";

		[SerializeField]
		private UISprite _spBackground;

		[SerializeField]
		private UISprite _spArrow;

		[SerializeField]
		private UISprite _spNotice;

		[SerializeField]
		private UISprite _spRoutine;

		[SerializeField]
		private UILabel _lbCategory;

		[SerializeField]
		private UIButton _btn;

		private R_DesignAchievementRow _achvRow;

		private Action<int> _tabOnClickAction;

		public int TabID => _achvRow.IsAvailable() ? _achvRow.Id : 0;

		private void OnDestroy()
		{
			CleanCache();
		}

		public void SetInfo(int tabID)
		{
			R_DesignAchievementRow r_DesignAchievementRow = default(R_DesignAchievementRow);
			if (RTDesignUtil.AchievementForm.HasRow(tabID))
			{
				r_DesignAchievementRow = RTDesignUtil.AchievementForm.GetRow(tabID);
				_achvRow = r_DesignAchievementRow;
				ShowInfo();
			}
			else
			{
				Log.Error("Invalid tab ID {0}", tabID);
			}
		}

		public void SetIsReviewing(bool isReviewing)
		{
			_spArrow.gameObject.SetGoActive(isReviewing);
		}

		public void Refresh()
		{
			ShowInfo();
		}

		public void SetTabOnClickAction(Action<int> action)
		{
			_tabOnClickAction = action;
		}

		public void TabButtonOnClick()
		{
			if (_tabOnClickAction != null)
			{
				_tabOnClickAction(TabID);
			}
		}

		private void CleanCache()
		{
			_tabOnClickAction = null;
		}

		private void ShowInfo()
		{
			SetCategoryLabel();
			SetBackGround();
			SetHasUnrewared();
			SetHasExpiration();
		}

		private void SetCategoryLabel()
		{
			_lbCategory.text = CommonUtil.GetText(_achvRow.AchvNameBefore);
		}

		private void SetBackGround()
		{
			if (RTDesignUtil.AchievementForm.ParentTabData.ContainsKey(_achvRow.Id))
			{
				_spBackground.spriteName = "btn_MainItem";
				return;
			}
			if (RTDesignUtil.AchievementForm.ChildTabData.ContainsKey(_achvRow.Id))
			{
				_spBackground.spriteName = "btn_SubItem";
				return;
			}
			Log.Error("Invalid tab ID {0} to set background", _achvRow.Id);
			_spBackground.spriteName = string.Empty;
		}

		private void SetHasUnrewared()
		{
			_spNotice.gameObject.SetGoActive(HasAnyUnrewardInTab(_achvRow.Id));
		}

		private void SetHasExpiration()
		{
			_spRoutine.gameObject.SetGoActive(_achvRow.AchvType == 2 && HasAnyExpirationInTab(_achvRow.Id));
		}

		private bool HasAnyUnrewardInTab(int tabID)
		{
			if (RTDesignUtil.AchievementForm.ParentTabData.ContainsKey(tabID))
			{
				List<int> children = RTDesignUtil.AchievementForm.ParentTabData[tabID].Children;
				for (int i = 0; i < children.Count; i++)
				{
					if (HasAnyUnrewardInTab(children[i]))
					{
						return true;
					}
				}
			}
			else if (RTDesignUtil.AchievementForm.ChildTabData.ContainsKey(tabID))
			{
				List<int> children2 = RTDesignUtil.AchievementForm.ChildTabData[tabID].Children;
				for (int j = 0; j < children2.Count; j++)
				{
					Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(children2[j]);
					if (achievement == null)
					{
						continue;
					}
					if (achievement.IsUnrewarded && achievement.IsTriggerPass)
					{
						return true;
					}
					if (achievement.Children == null)
					{
						continue;
					}
					for (int k = 0; k < achievement.Children.Count; k++)
					{
						if (achievement.Children[k].IsUnrewarded && achievement.IsTriggerPass)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private bool HasAnyExpirationInTab(int tabID)
		{
			if (RTDesignUtil.AchievementForm.ParentTabData.ContainsKey(tabID))
			{
				List<int> children = RTDesignUtil.AchievementForm.ParentTabData[tabID].Children;
				for (int i = 0; i < children.Count; i++)
				{
					if (HasAnyExpirationInTab(children[i]))
					{
						return true;
					}
				}
			}
			else if (RTDesignUtil.AchievementForm.ChildTabData.ContainsKey(tabID))
			{
				List<int> children2 = RTDesignUtil.AchievementForm.ChildTabData[tabID].Children;
				for (int j = 0; j < children2.Count; j++)
				{
					Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(children2[j]);
					if (achievement == null)
					{
						continue;
					}
					if (SingletonBase<PlayerAchievement>.Instance.HasExpiration(achievement.Design.AchvExpire))
					{
						return true;
					}
					if (achievement.Children == null)
					{
						continue;
					}
					for (int k = 0; k < achievement.Children.Count; k++)
					{
						if (SingletonBase<PlayerAchievement>.Instance.HasExpiration(achievement.Children[k].Design.AchvExpire))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}
}

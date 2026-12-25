using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Util;
using Game.Gui.Component.Common;
using Game.Player.Achievement;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIAchievementParentItem : MonoBehaviour
	{
		public enum FilterType
		{
			All,
			Pending
		}

		[SerializeField]
		private GameObject _tagClear;

		[SerializeField]
		private UILabel _pointLb;

		[SerializeField]
		private UILabel _filterLb;

		[SerializeField]
		private UILabel _mainDescLb;

		[SerializeField]
		private UILabel _latestInfoLb;

		[SerializeField]
		private UIButton _filterAllBtn;

		[SerializeField]
		private UIButton _filterPendingBtn;

		[SerializeField]
		private UILabel _filterAllLb;

		[SerializeField]
		private UILabel _filterPendingLb;

		[SerializeField]
		private UILabel _percentageLb;

		[SerializeField]
		private UISlider _percentageSlider;

		[SerializeField]
		private TweenAlpha _expandTA;

		[SerializeField]
		private TweenAlpha _collapseTA;

		[SerializeField]
		private UIAchievementChildItem _achvChildItem;

		[SerializeField]
		private UIGrid _achvChildGrid;

		[SerializeField]
		private GameObject _expirationGo;

		[SerializeField]
		private UILabel _expirationLb;

		private bool _isOpening;

		private Achievement _achv;

		private FilterType _type;

		private List<UIAchievementChildItem> _achvChildItemList;

		private Action<UIAchievementParentItem> _detailOnClickAction;

		private Action<UIAchievementParentItem> _filterOnClickAction;

		public bool IsOpening => _isOpening;

		public int AchvID => (_achv != null) ? _achv.ID : 0;

		public FilterType Type => _type;

		private void OnEnable()
		{
			Init();
		}

		private void OnDisable()
		{
			CancelInvoke("UpdateExpiration");
		}

		private void OnDestroy()
		{
			CleanCache();
		}

		public void OpenParent()
		{
			ShowChildren();
			ShowExpanding(active: false);
			_isOpening = true;
		}

		public void CloseParent()
		{
			ResetChildren();
			ShowExpanding(active: true);
			_isOpening = false;
		}

		public void SetAchievement(Achievement achv)
		{
			_achv = achv;
			SetInfo();
		}

		public void SetFilterType(FilterType type)
		{
			_type = type;
			SetFilterLabel();
			if (_type != type && _isOpening)
			{
				ShowChildren();
			}
		}

		public void Refresh()
		{
			SetInfo();
			if (_type == FilterType.Pending && _isOpening)
			{
				ShowChildren();
				return;
			}
			for (int i = 0; i < _achvChildItemList.Count; i++)
			{
				_achvChildItemList[i].Refresh();
			}
		}

		public void SetDetailOnClickAction(Action<UIAchievementParentItem> action)
		{
			_detailOnClickAction = action;
		}

		public void SetFilterOnClickAction(Action<UIAchievementParentItem> action)
		{
			_filterOnClickAction = action;
		}

		public void DetailOnClick()
		{
			if (_detailOnClickAction != null)
			{
				_detailOnClickAction(this);
			}
		}

		public void FilterAllOnClick()
		{
			if (_type != 0)
			{
				_type = FilterType.All;
				SetFilterLabel();
				if (_filterOnClickAction != null)
				{
					_filterOnClickAction(this);
				}
			}
		}

		public void FilterPendingOnClick()
		{
			if (_type != FilterType.Pending)
			{
				_type = FilterType.Pending;
				SetFilterLabel();
				if (_filterOnClickAction != null)
				{
					_filterOnClickAction(this);
				}
			}
		}

		private void ShowChildren()
		{
			ResetChildren();
			List<Achievement> children = _achv.Children;
			if (children != null)
			{
				for (int i = 0; i < children.Count; i++)
				{
					AddAchievementChildItem(children[i]);
				}
				_achvChildGrid.Reposition();
			}
		}

		private void AddAchievementChildItem(Achievement achv)
		{
			if (_type == FilterType.Pending)
			{
				int achvPreceding = achv.Design.AchvPreceding;
				if ((achvPreceding != 0 && !SingletonBase<PlayerAchievement>.Instance.IsAchieved(achvPreceding)) || (achv.IsAchieved && !achv.IsUnrewarded))
				{
					return;
				}
			}
			if (achv.IsTriggerPass)
			{
				GameObject gameObject = _achvChildGrid.gameObject.AddChild(_achvChildItem.gameObject);
				UIAchievementChildItem component = gameObject.GetComponent<UIAchievementChildItem>();
				if (component == null)
				{
					Log.Warn("Can not find component 'UIAchievementChildItem' in gameobject");
					return;
				}
				component.gameObject.SetGoActive(bActive: true);
				component.SetAchievement(achv);
				_achvChildItemList.Add(component);
			}
		}

		private void ResetChildren()
		{
			if (_achvChildItemList != null)
			{
				for (int i = 0; i < _achvChildItemList.Count; i++)
				{
					_achvChildItemList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_achvChildItemList[i].gameObject);
				}
				_achvChildItemList.Clear();
			}
			_achvChildItemList = new List<UIAchievementChildItem>();
		}

		private void SetInfo()
		{
			if (_achv == null)
			{
				Log.Warn("Get null achievement data");
				return;
			}
			SetTagClear();
			SetPoint();
			SetDescription();
			SetPercentage();
			SetExpiration();
		}

		private void SetTagClear()
		{
			_tagClear.SetGoActive(_achv.IsAchieved);
		}

		private void SetPoint()
		{
			_pointLb.gameObject.SetGoActive(!HasExpiration());
			_pointLb.text = $"{_achv.Design.RewardPoint}";
		}

		private void SetDescription()
		{
			_mainDescLb.text = _achv.Name;
			Achievement latestAchievedChild = GetLatestAchievedChild();
			if (latestAchievedChild != null)
			{
				string text = latestAchievedChild.Name;
				int year = latestAchievedChild.AchievedDate.ToLocalTime().Year;
				int month = latestAchievedChild.AchievedDate.ToLocalTime().Month;
				int day = latestAchievedChild.AchievedDate.ToLocalTime().Day;
				_latestInfoLb.text = string.Format(CommonUtil.GetText(99991), text, year, month, day);
			}
			else
			{
				_latestInfoLb.text = string.Empty;
			}
		}

		private void SetPercentage()
		{
			_percentageLb.gameObject.SetGoActive(!HasExpiration());
			int num = ((!_achv.IsAchieved) ? GetParentAchievementPercentage() : 100);
			_percentageLb.text = string.Format(CommonUtil.GetText(99992), num);
			_percentageSlider.value = 1f - (float)num / 100f;
		}

		private void SetExpiration()
		{
			CancelInvoke("UpdateExpiration");
			if (!HasExpiration())
			{
				_expirationGo.SetGoActive(bActive: false);
				return;
			}
			if (!SingletonBase<PlayerAchievement>.Instance.GetExpiration(_achv.Design.AchvExpire).isCyclic)
			{
				_expirationGo.SetGoActive(bActive: false);
				return;
			}
			_expirationGo.SetGoActive(bActive: true);
			InvokeRepeating("UpdateExpiration", 0f, 1f);
		}

		private void UpdateExpiration()
		{
			DateTime nextExpiration = SingletonBase<PlayerAchievement>.Instance.GetExpiration(_achv.Design.AchvExpire).NextExpiration;
			DateTime now = EpochTime.ToDateTime(EpochTime.Current);
			_expirationLb.text = GetExpirationString(nextExpiration, now);
		}

		private void SetFilterLabel()
		{
			BRLabel component = _filterLb.GetComponent<BRLabel>();
			UILabel uILabel = null;
			if (_type == FilterType.All)
			{
				uILabel = _filterAllLb;
			}
			else
			{
				if (_type != FilterType.Pending)
				{
					Log.Warn("Unknown filter type {0}", _type);
					return;
				}
				uILabel = _filterPendingLb;
			}
			_filterLb.text = uILabel.text;
			if (component != null)
			{
				BRLabel component2 = uILabel.gameObject.GetComponent<BRLabel>();
				if (component2 != null)
				{
					component.textID = component2.textID;
				}
				else
				{
					component.enabled = false;
				}
			}
		}

		private void ShowExpanding(bool active)
		{
			_expandTA.Play(active);
			_collapseTA.Play(active);
		}

		private void Init()
		{
			_type = FilterType.All;
			ResetChildren();
		}

		private void CleanCache()
		{
			_achv = null;
			_detailOnClickAction = null;
			_filterOnClickAction = null;
			if (_achvChildItemList != null)
			{
				_achvChildItemList.Clear();
				_achvChildItemList = null;
			}
		}

		private bool HasExpiration()
		{
			if (_achv == null)
			{
				return false;
			}
			return SingletonBase<PlayerAchievement>.Instance.HasExpiration(_achv.Design.AchvExpire);
		}

		private int GetParentAchievementPercentage()
		{
			if (_achv == null)
			{
				return 0;
			}
			if (_achv.Children == null)
			{
				return 0;
			}
			int num = 0;
			int num2 = _achv.Children.Count;
			for (int i = 0; i < _achv.Children.Count; i++)
			{
				if (!_achv.Children[i].IsTriggerPass)
				{
					num2--;
				}
				else if (_achv.Children[i].IsAchieved)
				{
					num++;
				}
			}
			return (num2 != 0) ? (num * 100 / num2) : 0;
		}

		private Achievement GetLatestAchievedChild()
		{
			if (_achv == null)
			{
				return null;
			}
			if (_achv.Children == null)
			{
				return null;
			}
			Achievement result = null;
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
			for (int i = 0; i < _achv.Children.Count; i++)
			{
				if (_achv.Children[i].IsTriggerPass && _achv.Children[i].IsUnrewarded && dateTime < _achv.Children[i].AchievedDate)
				{
					result = _achv.Children[i];
					dateTime = _achv.Children[i].AchievedDate;
				}
			}
			return result;
		}

		private string GetExpirationString(DateTime expiration, DateTime now)
		{
			TimeSpan timeSpan = expiration - now;
			if (timeSpan.Days > 0)
			{
				return string.Format(CommonUtil.GetText(8615), timeSpan.Days);
			}
			if (timeSpan.Hours > 0)
			{
				return string.Format(CommonUtil.GetText(8616), timeSpan.Hours);
			}
			return string.Format(CommonUtil.GetText(8617), timeSpan.Minutes);
		}
	}
}

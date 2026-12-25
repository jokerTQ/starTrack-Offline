using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel.Production;
using Game.Notifier;
using Game.Player.Notification;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelNotifier : PanelBase
	{
		private enum TweenGroup
		{
			Open = 11,
			Close = 19
		}

		private class TweenGroupComparer : IEqualityComparer<TweenGroup>
		{
			public bool Equals(TweenGroup x, TweenGroup y)
			{
				return x == y;
			}

			public int GetHashCode(TweenGroup x)
			{
				return (int)x;
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct CategoryIndex
		{
			public const int OverView = 0;

			public const int Adventure = 1;

			public const int AirShip = 2;

			public const int Guide = 3;
		}

		[SerializeField]
		private GameObject _nextPageBtn;

		[SerializeField]
		private GameObject _previousPageBtn;

		[SerializeField]
		private GameObject[] _tabUnreadMark = new GameObject[4];

		[SerializeField]
		private UILabel _pageText;

		[SerializeField]
		private UIGrid _uiGrid;

		[SerializeField]
		private UIToggle[] _toggle;

		public int notificationCountPerPage;

		public float loadingTime;

		private readonly string _NOTIFIER_ITEM_MODULE_ROOT = "Module_";

		private readonly int _DEFAULT_COUNT_PER_PAGE = 5;

		private readonly float _DEFAULT_LOADING_TIME = 1f;

		private int _categoryIndex;

		private int _categoryNotificationConut;

		private int _pageNumber;

		private float _loadingCounter;

		private bool _initDone;

		private bool _showingLoading;

		private List<GameObject> _notifierItemCloneList;

		private Dictionary<TweenGroup, UIPlayTween> _uiPlayTweens;

		private Dictionary<string, NotifierItem> _notifierItemModules;

		private Action _closePanelAction;

		private List<int> _readList;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			Init();
			AddEvent();
			OpenPanel();
		}

		protected override void OnPanelDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				RemoveEvent();
				SendReadList();
			}
		}

		protected override void OnPanelDestroy()
		{
			CleanCache();
		}

		public void SetCategoryIndex(int index)
		{
			_categoryIndex = index;
			_pageNumber = 1;
			ShowPageContents();
		}

		public void CategoryOverviewButtonOnClick()
		{
			_categoryIndex = 0;
			_pageNumber = 1;
			ShowPageContents();
		}

		public void CategoryAdventureButtonOnClick()
		{
			_categoryIndex = 1;
			_pageNumber = 1;
			ShowPageContents();
		}

		public void CategoryAirshipButtonOnClick()
		{
			_categoryIndex = 2;
			_pageNumber = 1;
			ShowPageContents();
		}

		public void CategoryGuideButtonOnClick()
		{
			_categoryIndex = 3;
			_pageNumber = 1;
			ShowPageContents();
		}

		public void NextPageButtonOnClick()
		{
			if (_pageNumber * notificationCountPerPage >= _categoryNotificationConut)
			{
				Log.Warn("Unexpected behaviour: can not switch to next page");
				return;
			}
			_pageNumber++;
			ShowPageContents();
		}

		public void PreviousPageButtonOnClick()
		{
			if (_pageNumber <= 1)
			{
				Log.Warn("Unexpected behaviour: can not switch to previous page");
				return;
			}
			_pageNumber--;
			ShowPageContents();
		}

		public void CloseButtonOnClick()
		{
			ClosePanel();
		}

		private void NotifierItemRemoveButtonOnClick(GameObject go)
		{
			NotifierItem componentInParent = go.GetComponentInParent<NotifierItem>();
			if (componentInParent == null)
			{
				Log.Warn("Can not find notifier item component in parent");
				return;
			}
			int notificationID = componentInParent.NotificationID;
			SingletonBase<PlayerNotification>.Instance.SendRemoveReq(0f, notificationID);
		}

		private void NotifierItemShortcutButtonOnClick(GameObject go)
		{
			NotifierItem componentInParent = go.GetComponentInParent<NotifierItem>();
			if (componentInParent == null)
			{
				Log.Warn("Can not find notifier item component in parent");
			}
			else
			{
				if (componentInParent.ShortcutType == 0)
				{
					return;
				}
				if (componentInParent.ShortcutType == 1)
				{
					CommonUtil.ShowRedirectMsg(componentInParent.ShortcutStrParam);
					return;
				}
				string strName = null;
				object[] objs = null;
				switch ((NotifierShortcutType)componentInParent.ShortcutType)
				{
				case NotifierShortcutType.Quest:
					strName = "panel_bracer_journal";
					objs = new object[2] { 1, componentInParent.ShortcutIntParam };
					break;
				case NotifierShortcutType.Achievement:
					strName = "panel_bracer_journal";
					objs = new object[2] { 7, componentInParent.ShortcutIntParam };
					break;
				case NotifierShortcutType.Airship:
					strName = "panel_bridge";
					break;
				case NotifierShortcutType.Mail:
					strName = "panel_mailbox";
					objs = new object[1] { 0 };
					break;
				case NotifierShortcutType.Invatation:
					strName = "panel_bracer_journal";
					objs = new object[2] { 6, 2 };
					break;
				case NotifierShortcutType.Chat:
					strName = "panel_telegram";
					break;
				case NotifierShortcutType.Gacha:
					strName = "panel_gacha";
					break;
				case NotifierShortcutType.Backing:
					strName = "panel_production_summery";
					objs = new object[1] { ProductionSummeryTab.DCraft };
					break;
				case NotifierShortcutType.Delegation:
					strName = "panel_delegation";
					break;
				case NotifierShortcutType.Expedition:
					strName = "panel_bridge";
					break;
				}
				_closePanelAction = delegate
				{
					SingletonBase<PlayerNotification>.Instance.ShortcutOnExecute(strName, objs);
				};
				ClosePanel();
			}
		}

		private void NotificationChanged(NotificationEvent evt)
		{
			Timing.RunCoroutine(ShowLoadingMinor());
			ShowPageContents();
		}

		private void AddToReadList(int notificationID)
		{
			if (!_readList.Contains(notificationID))
			{
				_readList.Add(notificationID);
			}
		}

		private void ShowPageContents()
		{
			if (_notifierItemCloneList != null)
			{
				for (int i = 0; i < _notifierItemCloneList.Count; i++)
				{
					_notifierItemCloneList[i].SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_notifierItemCloneList[i]);
				}
				_notifierItemCloneList.Clear();
			}
			_notifierItemCloneList = new List<GameObject>();
			Dictionary<int, Notification> notificationList = SingletonBase<PlayerNotification>.Instance.NotificationList;
			List<int> categorizedAndSortedList = GetCategorizedAndSortedList(notificationList);
			if (_pageNumber <= 0)
			{
				_pageNumber = 1;
			}
			_categoryNotificationConut = categorizedAndSortedList.Count;
			if (_pageNumber > 1 && (_pageNumber - 1) * notificationCountPerPage >= _categoryNotificationConut)
			{
				_pageNumber--;
			}
			for (int j = 0; j < notificationCountPerPage; j++)
			{
				int num = (_pageNumber - 1) * notificationCountPerPage + j;
				if (num >= _categoryNotificationConut)
				{
					break;
				}
				if (num < _categoryNotificationConut)
				{
					int num2 = categorizedAndSortedList[num];
					SetNotifierItemInfo(num2);
					AddToReadList(num2);
				}
			}
			UpdateTabUnreadMark();
			SetPageButton();
			SetPageText();
			_uiGrid.Reposition();
		}

		private void UpdateTabUnreadMark()
		{
			for (int i = 0; i < _tabUnreadMark.Length; i++)
			{
				_tabUnreadMark[i].SetGoActive(bActive: false);
			}
			List<int> unreadList = SingletonBase<PlayerNotification>.Instance.UnreadList;
			for (int j = 0; j < unreadList.Count; j++)
			{
				int num = unreadList[j];
				if (RTDesignUtil.NotificationForm.HasRow(num))
				{
					if (!_readList.Contains(num))
					{
						R_DesignNotificationRow row = RTDesignUtil.NotificationForm.GetRow(num);
						switch ((NotifierCategoryType)row.Category)
						{
						case NotifierCategoryType.System:
							_tabUnreadMark[0].SetGoActive(bActive: true);
							break;
						case NotifierCategoryType.Adventure:
							_tabUnreadMark[0].SetGoActive(bActive: true);
							_tabUnreadMark[1].SetGoActive(bActive: true);
							break;
						case NotifierCategoryType.Airship:
							_tabUnreadMark[0].SetGoActive(bActive: true);
							_tabUnreadMark[2].SetGoActive(bActive: true);
							break;
						case NotifierCategoryType.Guide:
							_tabUnreadMark[0].SetGoActive(bActive: true);
							_tabUnreadMark[3].SetGoActive(bActive: true);
							break;
						default:
							Log.Warn("Unknown category type {0} of notification ID {1}", row.Category, num);
							break;
						}
					}
				}
				else
				{
					Log.Warn("Unknown notification ID {0}", num);
				}
			}
		}

		private List<int> GetCategorizedAndSortedList(Dictionary<int, Notification> notificationList)
		{
			List<NotifierItemSortData> list = new List<NotifierItemSortData>();
			if (RTDesignUtil.NotificationForm != null)
			{
				foreach (int key in notificationList.Keys)
				{
					if (RTDesignUtil.NotificationForm.HasRow(key))
					{
						R_DesignNotificationRow row = RTDesignUtil.NotificationForm.GetRow(key);
						if (_categoryIndex == 0 || (row.Category == 1 && _categoryIndex == 1) || (row.Category == 2 && _categoryIndex == 2) || (row.Category == 3 && _categoryIndex == 3))
						{
							NotifierItemSortData item = default(NotifierItemSortData);
							item.NotificationID = key;
							item.Time = notificationList[key].time;
							item.Sort = row.Sort;
							list.Add(item);
						}
					}
					else
					{
						Log.Warn("Unknown notification ID {0}", key);
					}
				}
			}
			list.Sort(NotifierItemSortCompar);
			List<int> list2 = new List<int>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(list[i].NotificationID);
			}
			return list2;
		}

		private static int NotifierItemSortCompar(NotifierItemSortData xData, NotifierItemSortData yData)
		{
			int num = 1;
			if (xData.Sort > 0 && yData.Sort > 0)
			{
				num = xData.Sort.CompareTo(yData.Sort);
			}
			else if (xData.Sort <= 0 && yData.Sort <= 0)
			{
				num = -xData.Sort.CompareTo(yData.Sort);
			}
			else if (xData.Sort > 0 && yData.Sort <= 0)
			{
				num = -1;
			}
			else if (xData.Sort <= 0 && yData.Sort > 0)
			{
				num = 1;
			}
			if (num == 0)
			{
				num = -xData.Time.CompareTo(yData.Time);
			}
			return num;
		}

		private void SetNotifierItemInfo(int notificationID)
		{
			if (RTDesignUtil.NotificationForm.HasRow(notificationID))
			{
				R_DesignNotificationRow row = RTDesignUtil.NotificationForm.GetRow(notificationID);
				int style = row.Style;
				string text = $"{_NOTIFIER_ITEM_MODULE_ROOT}{style}";
				if (!_notifierItemModules.ContainsKey(text))
				{
					Log.Warn("Can not find '{0}' module", text);
					return;
				}
				GameObject gameObject = _uiGrid.gameObject.AddChild(_notifierItemModules[text].gameObject);
				_notifierItemCloneList.Add(gameObject);
				NotifierItem component = gameObject.GetComponent<NotifierItem>();
				if (component == null)
				{
					Log.Warn("Gameobject {0} does not contain compenent 'NotifierItem' ", text);
					gameObject.SetGoActive(bActive: false);
					return;
				}
				gameObject.SetGoActive(bActive: true);
				component.NotificationID = notificationID;
				component.ShortcutType = row.ShortcutType;
				component.ShortcutStrParam = row.ShortcutStrParam;
				component.ShortcutIntParam = row.ShortcutIntParam;
				component.SetMainDesc(row.MainDesc);
				component.SetSubDesc(row.SubDesc);
				component.SetIconName(row.Icon);
				UIButton btnRemove = component.BtnRemove;
				UIEventListener uIEventListener = null;
				if ((bool)btnRemove)
				{
					uIEventListener = btnRemove.gameObject.GetOrAddComponent<UIEventListener>();
				}
				else
				{
					Debug.LogWarning("NotifierItem的RemoveButton索引遺失!");
				}
				UIButton btnDetail = component.BtnDetail;
				UIEventListener uIEventListener2 = null;
				if ((bool)btnDetail)
				{
					uIEventListener2 = btnDetail.gameObject.GetOrAddComponent<UIEventListener>();
				}
				else
				{
					Debug.LogWarning("NotifierItem的MoreButton索引遺失!");
				}
				if (row.ShortcutType == 0)
				{
					GlobalFunc.SetGOActive(btnDetail, bActive: false);
					if ((bool)uIEventListener2)
					{
						uIEventListener2.onClick = null;
					}
					GlobalFunc.SetGOActive(btnRemove, bActive: true);
					if ((bool)uIEventListener)
					{
						uIEventListener.onClick = NotifierItemRemoveButtonOnClick;
					}
				}
				else
				{
					GlobalFunc.SetGOActive(btnDetail, bActive: true);
					if ((bool)uIEventListener2)
					{
						uIEventListener2.onClick = NotifierItemShortcutButtonOnClick;
					}
					GlobalFunc.SetGOActive(btnRemove, bActive: false);
					if ((bool)uIEventListener)
					{
						uIEventListener.onClick = null;
					}
				}
			}
			else
			{
				Log.Warn("Unknown notification ID {0}", notificationID);
			}
		}

		private void SetPageButton()
		{
			_nextPageBtn.gameObject.SetGoActive(_pageNumber * notificationCountPerPage < _categoryNotificationConut);
			_previousPageBtn.gameObject.SetGoActive(_pageNumber > 1);
		}

		private void SetPageText()
		{
			int num = _categoryNotificationConut / notificationCountPerPage;
			num = ((_categoryNotificationConut % notificationCountPerPage <= 0) ? num : (num + 1));
			num = ((num >= _pageNumber) ? num : _pageNumber);
			_pageText.text = $"{_pageNumber}/{num}";
		}

		private IEnumerator<float> ShowLoadingMinor()
		{
			_loadingCounter = loadingTime;
			if (!_showingLoading)
			{
				OpenLoadingMinor();
				while (_loadingCounter > 0f)
				{
					_loadingCounter -= Time.deltaTime;
					yield return Timing.WaitForOneFrame;
				}
				CloseLoadingMinor();
			}
		}

		private void OpenLoadingMinor()
		{
			_showingLoading = true;
			BR.GPanelMgr.RegPureNeedShow("Notifier");
		}

		private void CloseLoadingMinor()
		{
			_showingLoading = false;
			BR.GPanelMgr.UnRegPureNeedShow("Notifier");
		}

		private void SendReadList()
		{
			SingletonBase<PlayerNotification>.Instance.SendReadReq(0f, _readList);
			_readList = new List<int>();
		}

		private void Init()
		{
			for (int i = 0; i < _toggle.Length; i++)
			{
				if (i == 0)
				{
					_toggle[i].Set(state: true);
				}
				else
				{
					_toggle[i].Set(state: false);
				}
			}
			if (_initDone)
			{
				return;
			}
			if (notificationCountPerPage <= 0)
			{
				notificationCountPerPage = _DEFAULT_COUNT_PER_PAGE;
			}
			if (loadingTime <= 0f)
			{
				loadingTime = _DEFAULT_LOADING_TIME;
			}
			_notifierItemModules = new Dictionary<string, NotifierItem>();
			for (int j = 0; j < _uiGrid.transform.childCount; j++)
			{
				Transform child = _uiGrid.transform.GetChild(j);
				NotifierItem component = child.GetComponent<NotifierItem>();
				if (component != null && !_notifierItemModules.ContainsKey(child.name))
				{
					_notifierItemModules.Add(child.name, component);
				}
				child.gameObject.SetGoActive(bActive: false);
			}
			_uiPlayTweens = new Dictionary<TweenGroup, UIPlayTween>(new TweenGroupComparer());
			UIPlayTween[] components = GetComponents<UIPlayTween>();
			for (int k = 0; k < components.Length; k++)
			{
				if (!_uiPlayTweens.ContainsKey((TweenGroup)components[k].tweenGroup))
				{
					_uiPlayTweens.Add((TweenGroup)components[k].tweenGroup, components[k]);
					continue;
				}
				Log.Warn("Repeatedly UIPlayTween group {0}", components[k].tweenGroup);
			}
			_readList = new List<int>();
			_uiGrid.hideInactive = true;
			_initDone = true;
		}

		private void CleanCache()
		{
			if (_notifierItemCloneList != null)
			{
				for (int i = 0; i < _notifierItemCloneList.Count; i++)
				{
					UnityEngine.Object.Destroy(_notifierItemCloneList[i]);
				}
				_notifierItemCloneList.Clear();
				_notifierItemCloneList = null;
			}
			if (_notifierItemModules != null)
			{
				_notifierItemModules.Clear();
				_notifierItemModules = null;
			}
			if (_uiPlayTweens != null)
			{
				_uiPlayTweens.Clear();
				_uiPlayTweens = null;
			}
			_closePanelAction = null;
		}

		private void AddEvent()
		{
			SingletonBase<PlayerNotification>.Instance.Event.AddNotExistListener(1, NotificationChanged);
			SingletonBase<PlayerNotification>.Instance.Event.AddNotExistListener(2, NotificationChanged);
		}

		private void RemoveEvent()
		{
			SingletonBase<PlayerNotification>.Instance.Event.RemoveExistListener(1, NotificationChanged);
			SingletonBase<PlayerNotification>.Instance.Event.RemoveExistListener(2, NotificationChanged);
		}

		private void OpenPanel()
		{
			_categoryIndex = 0;
			_pageNumber = 1;
			ShowPageContents();
			PlayTweenGroup(TweenGroup.Open, forward: true, null);
		}

		private void OnCloseNotifierTweenFinishDo()
		{
			BR.GCorePanelMgr.ClosePanel("panel_notifier");
			if (_closePanelAction != null)
			{
				_closePanelAction();
				_closePanelAction = null;
			}
		}

		private void ClosePanel()
		{
			PlayTweenGroup(TweenGroup.Close, forward: true, OnCloseNotifierTweenFinishDo);
		}

		private void PlayTweenGroup(TweenGroup group, bool forward, Action cb)
		{
			if (!_uiPlayTweens.ContainsKey(group))
			{
				Log.Warn("Unknown tween group to play {0}", group);
				return;
			}
			UIPlayTween uIPlayTween = _uiPlayTweens[group];
			if (cb != null)
			{
				EventDelegate.Add(uIPlayTween.onFinished, cb.Invoke, oneShot: true);
			}
			uIPlayTween.Play(forward);
		}
	}
}

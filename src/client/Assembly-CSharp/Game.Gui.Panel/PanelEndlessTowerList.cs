using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel.EndlessTower;
using Game.Player.EndlessTower;
using Game.Player.Quest;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelEndlessTowerList : PanelBase
	{
		private const int _CRON_TIME_CASE_ZERO_NUMS = 0;

		private const int _CRON_TIME_CASE_HAS_NUMS = 1;

		private const int _CRON_TIME_CASE_ADJUST_SEC_SET = 2;

		private const int _FAKE_MAX_YEAR_NUMBER = 2050;

		private const int _FAKE_MAX_MONTH_NUMBER = 12;

		private const int _FAKE_MAX_HOUR_NUMBER = 24;

		private const int _FAKE_MAX_MINUTE_NUMBER = 60;

		[SerializeField]
		private bool _desc = true;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UITowerSelectItem _item;

		[SerializeField]
		private UISlider _slider;

		private List<int> opendGroupID = new List<int>();

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			BR.GPanelMgr.PushReturnEvent(OnBackBtnClick, this);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true, this);
			BR.GPanelMgr.RegPureNeedShow("EndlessTower");
			SingletonBase<PlayerEndlessTower>.Instance.Event.AddNotExistListener(1, OnSyncComplete);
			SingletonBase<PlayerEndlessTower>.Instance.SendSyncInGameReq();
		}

		protected override void OnPanelDisable()
		{
			BR.GPanelMgr.RemoveReturnEvent(OnBackBtnClick);
			BR.GPanelMgr.SetCommObj(PanelCommObj.Dector, isShow: true);
			ClearGridItems();
		}

		protected override void OnPanelDestroy()
		{
		}

		public void SetView()
		{
			ClearGridItems();
			Dictionary<int, List<int>> endlessTowerEffectListByGroupID = RTDesignUtil.CronForm.EndlessTowerEffectListByGroupID;
			List<GameObject> list = new List<GameObject>();
			EndlessTowerData endlessTowerData = null;
			foreach (int key in endlessTowerEffectListByGroupID.Keys)
			{
				int showGroupID = 0;
				switch (CheckTowerOpen(key, ref showGroupID))
				{
				case 0:
					endlessTowerData = CreateData(showGroupID, isopen: false);
					if (endlessTowerData != null)
					{
						GameObject gameObject2 = UnityEngine.Object.Instantiate(_item.gameObject) as GameObject;
						gameObject2.GetComponent<UITowerSelectItem>().SetData(endlessTowerData, this);
						list.Add(gameObject2);
					}
					break;
				case 1:
					endlessTowerData = CreateData(showGroupID, isopen: true);
					if (endlessTowerData != null)
					{
						GameObject gameObject = UnityEngine.Object.Instantiate(_item.gameObject) as GameObject;
						gameObject.GetComponent<UITowerSelectItem>().SetData(endlessTowerData, this);
						gameObject.transform.parent = _grid.transform;
						gameObject.transform.localScale = Vector3.one;
						gameObject.SetGoActive(bActive: true);
					}
					break;
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				list[i].transform.parent = _grid.transform;
				list[i].transform.localScale = Vector3.one;
				list[i].SetGoActive(bActive: true);
			}
			_grid.Reposition();
		}

		private void ClearGridItems()
		{
			for (int num = _grid.transform.childCount - 1; num >= 0; num--)
			{
				GameObject gameObject = _grid.transform.GetChild(num).gameObject;
				gameObject.SetGoActive(bActive: false);
				gameObject.transform.parent = null;
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		public EndlessTowerData CreateData(int cronID, bool isopen)
		{
			R_DesignCronRow row = RTDesignUtil.CronForm.GetRow(cronID);
			if (!row.IsAvailable())
			{
				return null;
			}
			EndlessTowerData endlessTowerData = new EndlessTowerData();
			endlessTowerData.cronID = cronID;
			endlessTowerData.groupID = row.IntArgs[1];
			if (row.StrArgs.ContainsKey(3))
			{
				endlessTowerData.titleName = row.StrArgs[3][0];
			}
			endlessTowerData.bgID = row.IntArgs[2];
			endlessTowerData.energyType = row.IntArgs[3];
			endlessTowerData.progressiveDesignID = row.IntArgs[4];
			if (row.StrArgs.ContainsKey(1))
			{
				endlessTowerData.limitType = int.Parse(row.StrArgs[1][0]);
				for (int i = 0; i < row.StrArgs[2].Count; i++)
				{
					endlessTowerData.limitParams.Add(int.Parse(row.StrArgs[2][i]));
				}
			}
			endlessTowerData.maxStage = RTDesignUtil.EndlessTowerForm.GetGroupRows(endlessTowerData.groupID).Count;
			if (!isopen)
			{
				string text = string.Empty;
				if (row.StrArgs.ContainsKey(4) && row.StrArgs[4][0].Length > 0)
				{
					text = string.Format(CommonUtil.GetText(int.Parse(row.StrArgs[4][0])), row.Year, row.Month, row.Day, row.Hour, row.Minute, WeekShow(row.Wday));
				}
				if (text.Length <= 0)
				{
					text = "ERROR";
				}
				endlessTowerData.openTimeStr = text;
				endlessTowerData.lastClearStage = 0;
			}
			else
			{
				if (endlessTowerData.maxStage <= 0)
				{
				}
				endlessTowerData.openTimeStr = string.Empty;
				endlessTowerData.lastClearStage = CountLastClearTower(endlessTowerData.groupID);
			}
			return endlessTowerData;
		}

		private string WeekShow(string cronSetting)
		{
			string text = string.Empty;
			string[] array = cronSetting.Split(',');
			int result = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					switch (result)
					{
					case 1:
						text = text + CommonUtil.GetText(200011709) + ",";
						break;
					case 2:
						text = text + CommonUtil.GetText(200011710) + ",";
						break;
					case 3:
						text = text + CommonUtil.GetText(200011711) + ",";
						break;
					case 4:
						text = text + CommonUtil.GetText(200011712) + ",";
						break;
					case 5:
						text = text + CommonUtil.GetText(200011713) + ",";
						break;
					case 6:
						text = text + CommonUtil.GetText(200011714) + ",";
						break;
					case 7:
						text = text + CommonUtil.GetText(200011715) + ",";
						break;
					}
				}
			}
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		public static int CheckTowerOpen(int groupID, ref int showGroupID)
		{
			if (!RTDesignUtil.CronForm.EndlessTowerEffectListByGroupID.ContainsKey(groupID))
			{
				return -1;
			}
			List<int> list = RTDesignUtil.CronForm.EndlessTowerEffectListByGroupID[groupID];
			bool flag = false;
			if (SingletonBase<PlayerEndlessTower>.Instance.IsGroupOpend(groupID))
			{
				if (list.Count > 0)
				{
					showGroupID = list[0];
					return 1;
				}
				return -1;
			}
			DateTime now = DateTime.Now;
			for (int i = 0; i < list.Count; i++)
			{
				R_DesignCronRow row = RTDesignUtil.CronForm.GetRow(list[i]);
				if (row.Repeattimes > 0 && !SingletonBase<PlayerEndlessTower>.Instance.RemainCronIDs.Contains(list[i]))
				{
					continue;
				}
				if (row.Year.Length <= 0)
				{
					showGroupID = list[i];
					return 0;
				}
				int maxNumberFromStr = GetMaxNumberFromStr(row.Year, 2050);
				int maxNumberFromStr2 = GetMaxNumberFromStr(row.Month, 12);
				int day = GetMaxNumberFromStr(row.Day, DateTime.DaysInMonth(maxNumberFromStr, maxNumberFromStr2));
				if (row.Wday != null && row.Wday.Length > 0 && maxNumberFromStr == now.Year && maxNumberFromStr2 == now.Month)
				{
					string[] array = row.Wday.Split(',');
					List<int> list2 = new List<int>();
					for (int j = 0; j < array.Length; j++)
					{
						int result = 1;
						if (int.TryParse(array[j], out result))
						{
							list2.Add(result);
						}
					}
					if (list2.Count > 0)
					{
						DateTime dateTime = new DateTime(maxNumberFromStr, maxNumberFromStr2, DateTime.DaysInMonth(now.Year, now.Month), 23, 59, 0, 0);
						while (!list2.Contains(DayOfWeekToNumber(dateTime.DayOfWeek)) && dateTime.Day > 1)
						{
							dateTime = dateTime.AddDays(-1.0);
						}
						day = dateTime.Day;
					}
				}
				int maxNumberFromStr3 = GetMaxNumberFromStr(row.Hour, 24);
				int maxNumberFromStr4 = GetMaxNumberFromStr(row.Minute, 60);
				DateTime t = new DateTime(maxNumberFromStr, maxNumberFromStr2, day, maxNumberFromStr3, maxNumberFromStr4, 0, 0);
				if (DateTime.Compare(t, now) > 0)
				{
					showGroupID = list[i];
					return 0;
				}
			}
			return -1;
		}

		private static int GetMaxNumberFromStr(string timestr, int zeroMax)
		{
			if (timestr == null || timestr.Length <= 0)
			{
				return zeroMax;
			}
			int num = 0;
			string[] array = timestr.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				int result = 0;
				if (int.TryParse(array[i], out result) && num < result)
				{
					num = result;
				}
			}
			return num;
		}

		private static int DayOfWeekToNumber(DayOfWeek theDay)
		{
			return (int)(theDay + 1);
		}

		public static int CountLastClearTower(int groupID)
		{
			List<R_DesignEndlessTowerRow> groupRows = RTDesignUtil.EndlessTowerForm.GetGroupRows(groupID);
			if (groupRows.Count <= 0)
			{
				return 0;
			}
			for (int i = 0; i < groupRows.Count; i++)
			{
				if (!groupRows[i].IsAvailable())
				{
					return i;
				}
				if (!QuestUtil.IsBrowsable(groupRows[i].Quest))
				{
					return i - 1;
				}
			}
			for (int j = 0; j < groupRows[groupRows.Count - 1].StageAchvs.Length; j++)
			{
				if (TowerUtil.IsAchieved(groupRows[groupRows.Count - 1].StageAchvs[j]))
				{
					return groupRows.Count;
				}
			}
			return groupRows.Count - 1;
		}

		private void OnBackBtnClick()
		{
			BR.GPanelMgr.DelPanelAliveRef(BR.GPanelMgr);
			BR.GCorePanelMgr.ClosePanel("panel_tower_selectlist");
		}

		private void OnSyncComplete(PlayerEndlessTowerEvent obj)
		{
			SingletonBase<PlayerEndlessTower>.Instance.Event.RemoveExistListener(1, OnSyncComplete);
			BR.GPanelMgr.UnRegPureNeedShow("EndlessTower");
			SetView();
		}
	}
}

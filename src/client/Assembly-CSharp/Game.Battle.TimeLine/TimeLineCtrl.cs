#define LOG_DEBUG
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Util;
using Game.Player.Battle;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.TimeLine
{
	public class TimeLineCtrl
	{
		private List<TimeLineData> _mainActionQueue;

		private List<TimeLineData> _oldDataList;

		private List<TimeLineData> _preViewQueue;

		public BattleUnit GetFirst
		{
			get
			{
				if (_mainActionQueue.Count > 0)
				{
					return _mainActionQueue[0].Unit;
				}
				return null;
			}
		}

		public float CurrentTarry { get; set; }

		public List<TimeLineData> GetMainQueue => new List<TimeLineData>(_mainActionQueue);

		public TimeLineCtrl()
		{
			_mainActionQueue = new List<TimeLineData>();
			_oldDataList = new List<TimeLineData>();
		}

		private static int TimeLineDataCompare(TimeLineData dataX, TimeLineData dataY)
		{
			if (dataX.Delay < dataY.Delay)
			{
				return -1;
			}
			if (dataX.Delay > dataY.Delay)
			{
				return 1;
			}
			if (dataX.ID < dataY.ID)
			{
				return -1;
			}
			if (dataX.ID > dataY.ID)
			{
				return 1;
			}
			return 0;
		}

		public void UnUse()
		{
			_mainActionQueue.Clear();
			_mainActionQueue = null;
		}

		public void AddUnit(BattleUnit unit)
		{
			RpcTimelineInfo value = null;
			if (!SingletonBase<PlayerBattle>.Instance.Timeline.TryGetValue(unit.Property.Order, out value))
			{
				Log.Warn("AddUnit Fail! The Order: " + unit.Property.Order + "doesn't in ServerTimeline!");
				return;
			}
			if (ListContains(_mainActionQueue, unit))
			{
				Log.Warn("TimeLine._mainActionQueue : " + unit.Name + " already exist");
				return;
			}
			if (unit.GameTeam == EnTeam.Obstacle)
			{
				Log.Warn(string.Concat("TimeLine : ", unit.GameTeam, " GameTeam is error"));
				return;
			}
			int delay = value.delay;
			TimeLineData timeLineData = new TimeLineData(unit, delay);
			timeLineData.ID = value.id;
			_mainActionQueue.Add(timeLineData);
		}

		public TimeLineData Resurrect(BattleUnit unit)
		{
			TimeLineData timeLineData = new TimeLineData(unit, CalcDelay(20f, unit));
			timeLineData.ID = _mainActionQueue.Count + 1;
			_mainActionQueue.Add(timeLineData);
			Sort(_mainActionQueue);
			return timeLineData;
		}

		public TimeLineData UnitIsDead(BattleUnit unit)
		{
			TimeLineData timeLineData = FindListData(_mainActionQueue, unit);
			if (timeLineData == null)
			{
				return null;
			}
			_mainActionQueue.Remove(timeLineData);
			Sort(_mainActionQueue);
			return timeLineData;
		}

		public void Accept()
		{
			AcceptPreViewResult();
			SortAndPush("Accept");
		}

		public void Sort(string action_type)
		{
			LogList(_mainActionQueue, $"[{action_type}] Sort");
			Sort(_mainActionQueue);
			LogList(_mainActionQueue, $"[{action_type}] SortAndPush");
		}

		public void SortAndPush(string action_type)
		{
			LogList(_mainActionQueue, $"[{action_type}] SortAndPush");
			Sort(_mainActionQueue);
			UpDateDelay();
			LogList(_mainActionQueue, $"[{action_type}] SortAndPush");
		}

		public TimeLinePreData PreView(List<BattleUnit> targets, int delay)
		{
			_preViewQueue = new List<TimeLineData>(_mainActionQueue);
			_oldDataList.Clear();
			List<TimeLineData> list = new List<TimeLineData>();
			int num = CalcDelay(CurrentTarry, GetFirst);
			if (targets != null)
			{
				targets = new List<BattleUnit>(targets);
				if (targets.Contains(GetFirst))
				{
					targets.Remove(GetFirst);
					num += delay;
				}
				for (int i = 0; i < targets.Count; i++)
				{
					TimeLineData timeLineData = FindListData(_mainActionQueue, targets[i]);
					TimeLineData item = timeLineData.Clone(delay);
					_oldDataList.Add(timeLineData);
					list.Add(item);
					_preViewQueue.Add(item);
				}
			}
			TimeLineData timeLineData2 = _mainActionQueue[0].Clone(num);
			timeLineData2.ID += 10000;
			_oldDataList.Add(_mainActionQueue[0]);
			list.Add(timeLineData2);
			_preViewQueue.Add(timeLineData2);
			PreViewSort();
			return new TimeLinePreData(list, _oldDataList);
		}

		public void PreviewCancel()
		{
			_oldDataList.Clear();
			if (_preViewQueue != null)
			{
				_preViewQueue.Clear();
				_preViewQueue = null;
			}
			Sort(_mainActionQueue);
		}

		public void SBreak(BattleUnit unit)
		{
			if (ListContains(_mainActionQueue, unit))
			{
				TimeLineData timeLineData = FindListData(_mainActionQueue, unit);
				timeLineData.Delay = -1;
				SortAndPush("SBreak");
			}
		}

		public void ChangeFirst(BattleUnit target)
		{
			TimeLineData timeLineData = _mainActionQueue[0];
			TimeLineData timeLineData2 = new TimeLineData(target, timeLineData.Delay);
			timeLineData2.ID = timeLineData.ID;
			_mainActionQueue[0] = timeLineData2;
		}

		public void ChangeRole(BattleUnit current, BattleUnit target)
		{
			TimeLineData timeLineData = FindListData(_mainActionQueue, current);
			TimeLineData timeLineData2 = new TimeLineData(target, timeLineData.Delay);
			timeLineData2.ID = timeLineData.ID;
			int index = _mainActionQueue.IndexOf(timeLineData);
			_mainActionQueue[index] = timeLineData2;
		}

		public void Clear()
		{
			_mainActionQueue.Clear();
			_oldDataList.Clear();
		}

		public void ChangeDelay(List<BattleUnit> targets, int delay)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				TimeLineData timeLineData = FindListData(_mainActionQueue, targets[i]);
				timeLineData.ID += 10000;
				timeLineData.Delay += delay;
				if (timeLineData.Delay < 0)
				{
					timeLineData.Delay = 0;
				}
			}
			Sort(_mainActionQueue);
			LogList(_mainActionQueue, $"[AffectedDelay] After Sort");
		}

		public bool CheckNeedSync(List<BattleUnit> units)
		{
			BattleUnit battleUnit = null;
			for (int i = 0; i < units.Count; i++)
			{
				battleUnit = units[i];
				RpcTimelineInfo value = null;
				if (!SingletonBase<PlayerBattle>.Instance.Timeline.TryGetValue(battleUnit.Property.Order, out value))
				{
					continue;
				}
				TimeLineData timeLineData = FindListData(_mainActionQueue, battleUnit);
				if (timeLineData == null)
				{
					if (BR.GDeveLogBattle)
					{
						Log.Warn($"Timeline dosen't have Order:{battleUnit.Property.Order} Role:{battleUnit.Name}, try sync to fix");
					}
					LogServerTimeline();
					return true;
				}
				if (timeLineData.ID != value.id - 1)
				{
					if (BR.GDeveLogBattle)
					{
						Log.Info($"timeline Id not match C:{timeLineData.ID} S:{value.id - 1}, try sync to fix");
					}
					LogServerTimeline();
					return true;
				}
				if (timeLineData.Delay != value.delay)
				{
					if (BR.GDeveLogBattle)
					{
						Log.Info($"timeline Delay not match C:{timeLineData.Delay} S:{value.delay}, try sync to fix");
					}
					LogServerTimeline();
					return true;
				}
			}
			return false;
		}

		private void LogServerTimeline()
		{
			if (!BR.GDeveLogBattle)
			{
				return;
			}
			string text = "\n";
			Dictionary<int, RpcTimelineInfo> timeline = SingletonBase<PlayerBattle>.Instance.Timeline;
			using (Dictionary<int, RpcTimelineInfo>.Enumerator enumerator = timeline.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RpcTimelineInfo value = enumerator.Current.Value;
					text = $"{text} Key:{enumerator.Current.Key}, Id:{value.id}, Order:{value.order}, Delay:{value.delay} \n";
				}
			}
			text = $"{text} ============================== \n ============================== \n";
			for (int i = 0; i < _mainActionQueue.Count; i++)
			{
				text = $"{text} \n ({_mainActionQueue[i].ID}) [Order] {_mainActionQueue[i].Unit.Property.Order} [Delay] {_mainActionQueue[i].Delay} [Spd] {_mainActionQueue[i].Unit.Property.Spd}";
			}
			Log.Warn(text);
		}

		public void LogOnSyncFinish()
		{
			LogList(_mainActionQueue, "OnSyncFinish", logInfo: true);
		}

		private bool ListContains(List<TimeLineData> list, BattleUnit unit)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Unit == unit)
				{
					return true;
				}
			}
			return false;
		}

		private TimeLineData FindListData(List<TimeLineData> list, BattleUnit unit)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Unit == unit)
				{
					return list[i];
				}
			}
			return null;
		}

		private void Sort(List<TimeLineData> actionQueue)
		{
			actionQueue.Sort(TimeLineDataCompare);
			for (int i = 0; i < actionQueue.Count; i++)
			{
				actionQueue[i].ID = i;
			}
		}

		private void PreViewSort()
		{
			TimeLineData item = _preViewQueue[0];
			_preViewQueue.Remove(item);
			_preViewQueue.Sort(TimeLineDataCompare);
			_preViewQueue.Insert(0, item);
			for (int i = 0; i < _preViewQueue.Count; i++)
			{
				_preViewQueue[i].ID = i;
			}
		}

		private void AcceptPreViewResult()
		{
			if (_preViewQueue != null)
			{
				LogAcceptPreView();
				for (int i = 0; i < _oldDataList.Count; i++)
				{
					_preViewQueue.Remove(_oldDataList[i]);
				}
				_oldDataList.Clear();
				for (int j = 0; j < _preViewQueue.Count; j++)
				{
					_preViewQueue[j].ClearTag();
				}
				_mainActionQueue = _preViewQueue;
				_preViewQueue = null;
			}
		}

		private void UpDateDelay()
		{
			if (_mainActionQueue.Count >= 1)
			{
				int delay = _mainActionQueue[0].Delay;
				for (int i = 0; i < _mainActionQueue.Count; i++)
				{
					_mainActionQueue[i].Delay = _mainActionQueue[i].Delay - delay;
				}
			}
		}

		private void LogList(List<TimeLineData> actionQueue, string msg, bool logInfo = false)
		{
			if (TimeLineManager.IsLog)
			{
				string text = string.Empty;
				if (msg != string.Empty)
				{
					text = $"=================== {msg} ===================";
				}
				for (int i = 0; i < actionQueue.Count; i++)
				{
					text = $"{text} \n ({actionQueue[i].ID}) [Order] {actionQueue[i].Unit.Property.Order} [Delay] {actionQueue[i].Delay} [Spd] {actionQueue[i].Unit.Property.Spd}";
				}
				if (logInfo)
				{
					Log.Info(text);
				}
				else
				{
					Log.Debug(text);
				}
			}
		}

		private void LogAcceptPreView()
		{
			if (TimeLineManager.IsLog)
			{
				string empty = string.Empty;
				empty = $"[Order {GetFirst.Property.Order}] [Current Tarry {CurrentTarry}] [CalcDelay {CalcDelay(CurrentTarry, GetFirst)}] [Spd {GetFirst.Property.Spd}]";
				empty = $"{empty} \n =================== PreView ===================";
				for (int i = 0; i < _preViewQueue.Count; i++)
				{
					empty = $"{empty} \n ({_preViewQueue[i].ID}) [Order] {_preViewQueue[i].Unit.Property.Order} [Delay] {_preViewQueue[i].Delay} [Spd] {_preViewQueue[i].Unit.Property.Spd}";
				}
				if (BR.GDeveLogBattle)
				{
					Log.Debug(empty);
				}
			}
		}

		private int CalcDelay(float tarry, BattleUnit unit)
		{
			return CalcDelay(tarry, unit.Property.Spd);
		}

		private int CalcDelay(float tarry, int spd)
		{
			spd = Mathf.Clamp(spd, 0, 130);
			if (tarry == 0f || spd == 0)
			{
				return 0;
			}
			return MathUtil.SafeFloorToInt(tarry * 100f / (float)spd, 4);
		}
	}
}

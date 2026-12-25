using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.General;
using UnityEngine;

namespace Game.Player.EventDungeon
{
	public class EventDungeon
	{
		private string _eventKey = string.Empty;

		private int _eventId;

		private int _instanceId;

		private int _bnnerSortOrder;

		private int _banner2;

		private bool _outTime;

		private long _startTime;

		private long _restTime;

		private List<long> _unlockStatus;

		private List<int> _passLimit;

		private List<Member> _members;

		private R_DesignEventDungeonRow _evtData;

		private int _refreshTimeBase = (int)Time.realtimeSinceStartup;

		public string EventKey => _eventKey;

		public int EventId
		{
			get
			{
				return _eventId;
			}
			private set
			{
				_eventId = value;
				R_DesignEventDungeonForm eventDungeonForm = RTDesignUtil.EventDungeonForm;
				if (eventDungeonForm.HasRow(_eventId))
				{
					R_DesignEventDungeonRow row = eventDungeonForm.GetRow(_eventId);
					_instanceId = row.InstanceId;
					_bnnerSortOrder = row.BannerSortOrder;
					_banner2 = row.Banner2;
					_evtData = row;
				}
			}
		}

		public R_DesignEventDungeonRow Data => _evtData;

		public int Type => 1;

		public int SubType => 1;

		public int InstanceId => _instanceId;

		public int BannerSortOrder => _bnnerSortOrder;

		public int Banner2 => _banner2;

		public bool IsMaster
		{
			get
			{
				if (_members == null)
				{
					return false;
				}
				for (int i = 0; i < _members.Count; i++)
				{
					if (_members[i].playerUid == SingletonBase<PlayerGeneral>.Instance.Uid && _members[i].identity == "master")
					{
						return true;
					}
				}
				return false;
			}
		}

		public bool OutTime
		{
			get
			{
				return _outTime;
			}
			set
			{
				_outTime = value;
			}
		}

		public long StartTime
		{
			get
			{
				return _startTime;
			}
			set
			{
				_startTime = value;
			}
		}

		public long RestTime
		{
			get
			{
				return _restTime;
			}
			set
			{
				_restTime = value;
			}
		}

		public bool IsExpired
		{
			get
			{
				Refresh();
				return _restTime == 0L && !_outTime;
			}
		}

		public List<long> UnlockStatus
		{
			get
			{
				Refresh();
				return _unlockStatus;
			}
			set
			{
				_unlockStatus = value;
			}
		}

		public List<int> PassLimit
		{
			get
			{
				Refresh();
				return _passLimit;
			}
			set
			{
				_passLimit = value;
			}
		}

		public List<Member> Members
		{
			get
			{
				return _members;
			}
			set
			{
				_members = value;
			}
		}

		public EventDungeon(string eventKey)
		{
			string[] array = eventKey.Split('_');
			_eventKey = eventKey;
			if (array.Length == 1)
			{
				EventId = int.Parse(eventKey);
			}
			else
			{
				EventId = int.Parse(array[1]);
			}
		}

		public bool CheckOverLimit(int index)
		{
			if (_passLimit[index] == -1)
			{
				return false;
			}
			if (_passLimit[index] == 0)
			{
				return true;
			}
			return false;
		}

		public bool CheckSectionClose(int index)
		{
			return _unlockStatus[index] == -2;
		}

		public bool CheckAllSectionClose()
		{
			for (int i = 0; i < _unlockStatus.Count; i++)
			{
				if (_unlockStatus[i] != -2)
				{
					return false;
				}
			}
			return true;
		}

		public double GetSectionRestTime(int index)
		{
			Refresh();
			return _unlockStatus[index];
		}

		public static int SortByStartTime(EventDungeon a, EventDungeon b)
		{
			if (a.StartTime > b.StartTime)
			{
				return -1;
			}
			if (a.StartTime > b.StartTime)
			{
				return 1;
			}
			return 0;
		}

		private void Refresh()
		{
			int num = (int)Time.realtimeSinceStartup;
			if (num == _refreshTimeBase)
			{
				return;
			}
			int num2 = num - _refreshTimeBase;
			_restTime -= num2;
			if (_restTime < 0)
			{
				_restTime = 0L;
			}
			for (int i = 0; i < _unlockStatus.Count; i++)
			{
				if (_unlockStatus[i] > 0)
				{
					List<long> unlockStatus;
					List<long> list = (unlockStatus = _unlockStatus);
					int index;
					int index2 = (index = i);
					long num3 = unlockStatus[index];
					list[index2] = num3 - num2;
					if (_unlockStatus[i] <= 0)
					{
						_unlockStatus[i] = (OutTime ? (-2) : 0);
					}
				}
			}
			_refreshTimeBase = num;
		}

		public override string ToString()
		{
			return $"[Member]Id:{EventId} UnlockStatus:{IListExtension.ToString(UnlockStatus)}";
		}
	}
}

#define LOG_DEBUG
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Exploration;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration
{
	public class WorldObjInfo : MonoBehaviour
	{
		public int worldObjDesignID;

		public LocationType locationType = LocationType.City;

		public int order;

		public List<WorldObjInfo> connectLocation = new List<WorldObjInfo>();

		private WorldMap _rootMap;

		public string modelName;

		public int TargetEvetID;

		public int TriggerActionTime;

		public GameObject effectPath;

		public GameObject effectNow;

		public GameObject modelGameObject;

		private List<uint> _eventList = new List<uint>();

		private bool _lock;

		public List<uint> EventList
		{
			get
			{
				return _eventList;
			}
			set
			{
				_eventList = value;
			}
		}

		public void GetWorldObjDesign()
		{
		}

		public void Start()
		{
			_rootMap = GetComponentInParent<WorldMap>();
		}

		private void OnEnable()
		{
			_eventList = new List<uint>();
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(17, OnCheckSuccess);
			SingletonBase<PlayerExploration>.Instance.Event.AddNotExistListener(18, OnCheckFail);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(17, OnCheckSuccess);
				SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(18, OnCheckFail);
			}
		}

		private void OnCheckSuccess(ExplorationEvent evt)
		{
			_lock = false;
		}

		private void OnCheckFail(ExplorationEvent evt)
		{
			_lock = false;
		}

		private void OnClick()
		{
			if (_lock)
			{
				Log.Debug("npc is locking " + worldObjDesignID);
				return;
			}
			_lock = true;
			Log.Debug("npc is onclicked" + worldObjDesignID);
			_rootMap.Target = this;
			_rootMap.sceneCamera.transform.position = base.transform.position;
			_rootMap.Event2.Dispatch(4, new PanelWorldInfoEvent(this));
			if (_eventList.Count == 1)
			{
				R_DesignWorldEventRow row = RTDesignUtil.WorldEventForm.GetRow((int)_eventList[0]);
				TargetEvetID = (int)_eventList[0];
				TriggerActionTime = row.ActionTime;
			}
			else
			{
				TriggerActionTime = 0;
			}
		}

		public void OnLandMarkClick()
		{
			OnClick();
		}
	}
}

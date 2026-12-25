#define LOG_DEBUG
using System.Collections.Generic;
using AnimationOrTween;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Exploration;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration
{
	public class DistrictObjInfo : MonoBehaviour
	{
		public int id;

		private List<uint> _eventList;

		public UISprite Icon;

		public UILabel Lable;

		public UIPlayTween LocationTween;

		public GameObject Highlight;

		public TweenPosition NPCTween;

		public UIPlayTween NPCTweenPlay;

		public UISprite NPC;

		public GameObject ClickMask;

		private float NPCx = 333f;

		private float NPCy = 146f;

		private EventDispatcher<DistrictObjEvent> _event;

		private bool _lock;

		private int _curEvtCount;

		public EventDispatcher<DistrictObjEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<DistrictObjEvent>();
				}
				return _event;
			}
		}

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

		private void OnEnable()
		{
			_eventList = new List<uint>();
			SingletonBase<PlayerExploration>.Instance.Event.AddListener(9, OnCheckSuccess);
			SingletonBase<PlayerExploration>.Instance.Event.AddListener(16, OnCheckFail);
			_curEvtCount = 0;
			InvokeRepeating("CheckUpdateIcon", 0f, 0.5f);
		}

		private void OnDisable()
		{
			CancelInvoke("CheckUpdateIcon");
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(9, OnCheckSuccess);
				SingletonBase<PlayerExploration>.Instance.Event.RemoveExistListener(16, OnCheckFail);
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_eventList = null;
		}

		private void CheckUpdateIcon()
		{
			if (_curEvtCount == _eventList.Count)
			{
				return;
			}
			_curEvtCount = _eventList.Count;
			if (_curEvtCount > 1)
			{
				AtlasUtil.LoadAtlas(501, Icon);
			}
			else if (_curEvtCount != 0)
			{
				int iRowId = (int)_eventList[0];
				if (RTDesignUtil.DistrictEventForm.HasRow(iRowId))
				{
					AtlasUtil.LoadAtlas(RTDesignUtil.DistrictEventForm.GetRow(iRowId).NpcIcon, Icon);
				}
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
				if (BR.GDeveLog)
				{
					Log.Debug("It's Locking" + id);
				}
				return;
			}
			_lock = true;
			if (BR.GDeveLog)
			{
				Log.Debug("npc is onclicked" + id);
			}
			NPCx = base.transform.localPosition.x;
			NPCy = base.transform.localPosition.y;
			NPCTween.to.x = NPCx;
			NPCTween.to.y = NPCy + 70f;
			if (NPCx < NPC.gameObject.transform.localPosition.x)
			{
				NPC.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			}
			else
			{
				NPC.gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			Vector2 a = new Vector2(NPCTween.from.x, NPCTween.from.y);
			Vector2 b = new Vector2(NPCTween.to.x, NPCTween.to.y);
			float num = 0f;
			num = 0.2f + 3f * Vector2.Distance(a, b) / 1000f;
			NPCTween.duration = num;
			NPCTweenPlay.tweenGroup = 9;
			NPCTweenPlay.playDirection = Direction.Forward;
			NPCTweenPlay.Play(forward: true);
			ClickMask.SetGoActive(bActive: true);
			InvokeRepeating("MovePlayer", num + 0.1f, 1f);
		}

		private void OnMovePlayerLaunchedNpcInfoDo(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelShowNpcInfo panel = BR.GCorePanelMgr.GetPanel<PanelShowNpcInfo>();
			panel.npcInfoHolder.Clear();
			for (int i = 0; i < EventList.Count; i++)
			{
				NPCInfoHolder nPCInfoHolder = new NPCInfoHolder();
				nPCInfoHolder.npcID = id;
				uint item = EventList[i];
				nPCInfoHolder.eventID.Add(item);
				nPCInfoHolder.npcName = string.Empty;
				nPCInfoHolder.npcIcon = 0;
				panel.npcInfoHolder.Add(nPCInfoHolder);
				panel.SetNpcInfo();
			}
			_lock = false;
			CancelInvoke("MovePlayer");
			ClickMask.SetGoActive(bActive: false);
		}

		private void MovePlayer()
		{
			NPCTween.from.x = NPCx;
			NPCTween.from.y = NPCy + 70f;
			GameObject gameObject = BR.GCorePanelMgr.GetPanel("panel_delegation").gameObject;
			if (gameObject != null && gameObject.activeSelf)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_show_npc_info", PanelAnchor.Center, OnMovePlayerLaunchedNpcInfoDo, PanelControlOption.ActivePanel);
				return;
			}
			CancelInvoke("MovePlayer");
			ClickMask.SetGoActive(bActive: false);
			_lock = false;
		}

		private void OnHover()
		{
			if (_eventList != null && _eventList.Count != 0)
			{
				int eventID = (int)_eventList[0];
				Event.Dispatch(1, new DistrictObjEvent(id, eventID));
			}
		}
	}
}

using System.Collections.Generic;
using Game.Common;
using Game.Common.Cameras;
using Game.Common.Curve;
using Game.Core.Common;
using Game.Core.Event;
using Game.Gui.Panel;
using Game.Player.Exploration;
using Game.Res;
using Game.Res.Item;
using Game.Scene;
using TitanUtil;
using UnityEngine;

namespace Game.Exploration
{
	public class WorldMap : MonoBehaviour
	{
		private const int NC = 1000;

		private const int COST = 2;

		public Vector2 rangeXZ = new Vector2(5000f, 5000f);

		public GameObject sceneCamera;

		public WorldObjInfo[] worldObjInfos;

		private Dictionary<int, WorldObjInfo> _cityLookUp;

		public Animator ship;

		public bool shipOnFly;

		public string mapName;

		public GameObject mapGameObject;

		public float shipSpeed = 4f;

		public MapType type;

		public bool isPlanning;

		public SubSceneWorld parentSubScene;

		public Camera WroldMapCamera;

		private UICamera WorldMapUICamera;

		private Vector3 _lastHitPoint;

		private Vector3 _deltaPosition;

		private bool _isClickInCollider = true;

		private int _nowNode = -1;

		private bool _init;

		private IAlgorithm<int> _algorithm = new DijkstraAlgorithm();

		private SimpleAlgorithmArgument<int> _nodeArg = new SimpleAlgorithmArgument<int>();

		private CurveBase _curveLine;

		private float _animDuration;

		private float _endAnimTime;

		private WorldObjInfo _target;

		private List<List<WorldObjInfo>> _listPath = new List<List<WorldObjInfo>>();

		private List<Vector3> _listPathVector3 = new List<Vector3>();

		private EventDispatcher<PanelWorldEvent> _event;

		private EventDispatcher<PanelWorldInfoEvent> _event2;

		public Dictionary<int, WorldObjInfo> CityLookUp
		{
			get
			{
				if (_cityLookUp == null)
				{
					SetCityLookUp();
				}
				return _cityLookUp;
			}
		}

		public int NowNode
		{
			get
			{
				return _nowNode;
			}
			set
			{
				_nowNode = value;
				if (_nowNode != -1 && worldObjInfos[_nowNode].locationType != LocationType.StoryPoint)
				{
					SingletonBase<PlayerExploration>.Instance.LastCityID = worldObjInfos[_nowNode].worldObjDesignID;
				}
			}
		}

		public WorldObjInfo Target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
			}
		}

		public EventDispatcher<PanelWorldEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<PanelWorldEvent>();
				}
				return _event;
			}
		}

		public EventDispatcher<PanelWorldInfoEvent> Event2
		{
			get
			{
				if (_event2 == null)
				{
					_event2 = new EventDispatcher<PanelWorldInfoEvent>();
				}
				return _event2;
			}
		}

		public Vector3 ShortestPathAndReturnNextNodePosition()
		{
			List<WorldObjInfo> shortestPath = GetShortestPath(worldObjInfos[NowNode], Target);
			_listPath.Add(shortestPath);
			return shortestPath[1].transform.position;
		}

		public void Fly()
		{
			for (int i = 0; i < _listPath.Count; i++)
			{
				for (int j = 0; j < _listPath[i].Count; j++)
				{
					_listPathVector3.Add(_listPath[i][j].transform.position);
					if (i > 0 || j > 0)
					{
						_animDuration += Vector3.Distance(_listPathVector3[_listPathVector3.Count - 2], _listPathVector3[_listPathVector3.Count - 1]);
					}
				}
			}
			_animDuration /= shipSpeed;
			_curveLine = CurveFactory.Create(CurveBase.CurveType.Spline, _listPathVector3);
			_endAnimTime = Time.time + _animDuration;
			ClearPlan();
			isPlanning = false;
			if (WorldMapUICamera != null)
			{
				WorldMapUICamera.eventReceiverMask = 0;
			}
			NowNode = Target.order;
		}

		public void AddPlan()
		{
			List<WorldObjInfo> shortestPath = GetShortestPath(worldObjInfos[NowNode], Target);
			if (_listPath.Count != 0)
			{
				shortestPath.RemoveAt(0);
			}
			_listPath.Add(shortestPath);
			worldObjInfos[NowNode].effectNow.SetGoActive(bActive: false);
			worldObjInfos[NowNode].effectPath.SetGoActive(bActive: true);
			NowNode = Target.order;
			for (int i = 0; i < shortestPath.Count - 1; i++)
			{
				shortestPath[i].effectPath.SetGoActive(bActive: true);
			}
			worldObjInfos[NowNode].effectNow.SetGoActive(bActive: true);
		}

		public void ClearPlan()
		{
			_listPath.Clear();
		}

		public DijkstraMap MapInit(WorldObjInfo[] listLocation)
		{
			DijkstraMap dijkstraMap = new DijkstraMap(listLocation.Length, listLocation.Length);
			for (int i = 0; i < listLocation.Length; i++)
			{
				for (int j = 0; j < listLocation.Length; j++)
				{
					dijkstraMap.GetNode(i, j).GetMapComponent<DijkstraNodeSetting>().Weight = 1000;
				}
				listLocation[i].order = i;
			}
			for (int k = 0; k < listLocation.Length; k++)
			{
				for (int l = 0; l < listLocation[k].connectLocation.Count; l++)
				{
					if (listLocation[k].connectLocation[l] != null)
					{
						dijkstraMap.GetNode(k, listLocation[k].connectLocation[l].order).GetMapComponent<DijkstraNodeSetting>().Weight = 2;
					}
				}
			}
			return dijkstraMap;
		}

		public List<WorldObjInfo> GetShortestPath(WorldObjInfo start, WorldObjInfo end)
		{
			_nodeArg.Start = start.order;
			_nodeArg.Target = end.order;
			IList<int> list = _algorithm.ComputingStart(_nodeArg);
			List<WorldObjInfo> list2 = new List<WorldObjInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				list2.Add(worldObjInfos[list[i]]);
			}
			return list2;
		}

		public void OpenCity(int id, int eventID)
		{
			WorldObjInfo value = null;
			if (CityLookUp.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: true);
				value.EventList.Add((uint)eventID);
			}
		}

		public void CloseCity(int id, int eventID)
		{
			WorldObjInfo value = null;
			if (CityLookUp.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: false);
				value.EventList.RemoveAt(CityLookUp[id].EventList.IndexOf((uint)eventID));
			}
		}

		public void OpenCity(int id)
		{
			WorldObjInfo value = null;
			if (CityLookUp.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: true);
			}
		}

		public void CloseCity(int id)
		{
			WorldObjInfo value = null;
			if (CityLookUp.TryGetValue(id, out value))
			{
				value.gameObject.SetGoActive(bActive: false);
			}
		}

		private void LoadWorldObj()
		{
			SceneExploration sceneExploration = parentSubScene.Parent as SceneExploration;
			for (int i = 0; i < worldObjInfos.Length; i++)
			{
				sceneExploration.explorationResPool.ResAgent.AddCommand(ResType.Item, worldObjInfos[i].modelName, new ItemResCmd(string.Format("{0}/{0}", worldObjInfos[i].modelName)));
			}
			sceneExploration.explorationResPool.ResAgent.ExecuteAllCmd(0f);
		}

		private void AfterWorldObjLoaded()
		{
			ExplorationContent explorationResPool = ((SceneExploration)parentSubScene.Parent).explorationResPool;
			for (int i = 0; i < worldObjInfos.Length; i++)
			{
				GameObject clone = explorationResPool.ResAgent.GetClone<GameObject>(ResType.Item, worldObjInfos[i].modelName);
				clone.transform.SetParent(worldObjInfos[i].transform, worldPositionStays: false);
				clone.SetGoActive(bActive: true);
				clone.layer = worldObjInfos[i].gameObject.layer;
				for (int j = 0; j < clone.transform.childCount; j++)
				{
					clone.transform.GetChild(j).gameObject.layer = clone.layer;
				}
			}
		}

		private void Start()
		{
			LoadWorldObj();
			if (sceneCamera != null)
			{
				WroldMapCamera = sceneCamera.GetComponentInChildren<Camera>();
			}
			WorldMapUICamera = WroldMapCamera.GetComponent<UICamera>();
			_algorithm.SetMap(MapInit(worldObjInfos));
			for (int i = 0; i < worldObjInfos.Length; i++)
			{
				if (worldObjInfos[i].worldObjDesignID == SingletonBase<PlayerExploration>.Instance.LastCityID)
				{
					NowNode = i;
					break;
				}
			}
			ship.transform.position = worldObjInfos[NowNode].transform.position;
			Target = worldObjInfos[NowNode];
			SetCityLookUp();
		}

		private void OnPress(bool pressed)
		{
			if (pressed)
			{
				Ray ray = WroldMapCamera.ScreenPointToRay(Input.mousePosition);
				if (base.collider.Raycast(ray, out var hitInfo, 100f) && _isClickInCollider)
				{
					_lastHitPoint = hitInfo.point;
				}
			}
		}

		private void OnDisable()
		{
			_nowNode = -1;
		}

		private void OnDrag(Vector2 delta)
		{
			if (WroldMapCamera == null)
			{
				Log.Error("Map Camera is null!");
				return;
			}
			if (sceneCamera == null)
			{
				Log.Error("Camera Obj is null!");
				return;
			}
			Ray ray = WroldMapCamera.ScreenPointToRay(Input.mousePosition);
			if (base.collider.Raycast(ray, out var hitInfo, 100f) && _isClickInCollider)
			{
				_deltaPosition = hitInfo.point - _lastHitPoint;
				sceneCamera.transform.position -= _deltaPosition;
				if (sceneCamera.GetComponent<MovementRestrictions>() != null)
				{
					sceneCamera.GetComponent<MovementRestrictions>().Restrictions();
				}
			}
		}

		private void Update()
		{
			if (!_init && !((SceneExploration)parentSubScene.Parent).explorationResPool.ResAgent.IsAgentExecuting)
			{
				AfterWorldObjLoaded();
				_init = true;
			}
			if (ship != null && Time.time < _endAnimTime)
			{
				Vector3 vector = _curveLine.Eval(1f - (_endAnimTime - Time.time) / _animDuration);
				ship.transform.LookAt(vector);
				ship.transform.position = vector;
				sceneCamera.transform.position = new Vector3(vector.x, sceneCamera.transform.position.y, vector.z);
			}
			else if (_animDuration > 0f)
			{
				ship.transform.position = _curveLine.Eval(1f);
				_animDuration = 0f;
				if (WorldMapUICamera != null)
				{
					WorldMapUICamera.eventReceiverMask = -1;
				}
				_listPathVector3.Clear();
				SceneExploration sceneExploration = parentSubScene.Parent as SceneExploration;
				sceneExploration.ChangeToLocation();
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			if (_event2 != null)
			{
				_event2.Dispose();
			}
			_event2 = null;
			if (_cityLookUp != null && _cityLookUp.Count > 0)
			{
				_cityLookUp.Clear();
			}
			_cityLookUp = null;
		}

		private void SetCityLookUp()
		{
			_cityLookUp = new Dictionary<int, WorldObjInfo>();
			for (int i = 0; i < worldObjInfos.Length; i++)
			{
				_cityLookUp.Add(worldObjInfos[i].worldObjDesignID, worldObjInfos[i]);
			}
		}
	}
}

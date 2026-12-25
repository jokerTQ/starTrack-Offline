using Game.Battle.Map;
using Game.Battle.Role;
using Game.Battle.TimeLine;
using Game.Common;
using Game.Core.Event;
using Game.Gui.Component;
using Game.Gui.Component.Battle.Common;
using Game.Gui.Component.Common.Remote;
using Game.Player.Quest;
using UnityEngine;

namespace Game.Battle.Mouse
{
	public class MouseInputer : MonoBehaviour
	{
		private const float CAMERA_MOVE_LIMIT = 150f;

		private const float CAMERA_MOVE_ADJUSTMENT_VALUE = 0.01f;

		private const float SCREEN_X_VALUE = 1280f;

		private const float SCREEN_Y_VALUE = 720f;

		private const int TRAINING_QUEST_ID = 9065;

		[SerializeField]
		private EnMouseStatus _mouseStatus;

		[SerializeField]
		private GameObject _currentDrag;

		private Camera _camera;

		private GameObject _centerObject;

		private GameObject _lastDispatch;

		private GameObject _lockTargetObject;

		private bool _canHit;

		private GameObject _selectFrame;

		private Vector3 _smallFrameScale;

		private Vector3 _mediumFrameScale;

		private MapManager _mapManager;

		private TimeLineManager _timeLineMgr;

		private UITargetCheck _uiTargetCheck;

		private Point _point = new Point();

		private Point _calculatePoint = new Point();

		private Ray _mouseRay;

		private RaycastHit _mouseRayHit;

		private bool _isMouse = true;

		private bool _isPressLeft;

		private bool _isDrag;

		private bool _isNeedBlock;

		private bool _isMouseDoubleClickEnable;

		private Vector3 _lastMousePos = Vector3.zero;

		private Vector3 _moveOriginPoint;

		private EventDispatcher<BattleMouseEvent> _event;

		[SerializeField]
		private bool _showLine;

		private float _boardX = 7f;

		private float _boardZ = 7f;

		private bool IsMouse
		{
			get
			{
				return _isMouse;
			}
			set
			{
				_isMouse = value;
				if (!value)
				{
					_lastMousePos = Input.mousePosition;
				}
			}
		}

		private float Inductor
		{
			get
			{
				float num = Screen.height;
				float num2 = 1f;
				if (num < 540f)
				{
					num2 = num / 540f;
				}
				if (num > 540f)
				{
					num2 = 540f / num;
				}
				return 200f * num2;
			}
		}

		public EventDispatcher<BattleMouseEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<BattleMouseEvent>();
				}
				return _event;
			}
		}

		public EnMouseStatus MouseStatus
		{
			get
			{
				return _mouseStatus;
			}
			set
			{
				_mouseStatus = value;
				_lastDispatch = null;
			}
		}

		public bool CanHit
		{
			get
			{
				return _canHit;
			}
			set
			{
				_canHit = value;
			}
		}

		public bool isMouseDouClickEnable
		{
			get
			{
				if (!_isMouseDoubleClickEnable)
				{
					return QuestUtil.GetStatus(9065) == QuestStatus.Completed;
				}
				return true;
			}
		}

		public void Init(MapManager mapManager)
		{
			_mapManager = mapManager;
		}

		public void InitTimeLineMgr(TimeLineManager timeLineMgr)
		{
			_timeLineMgr = timeLineMgr;
		}

		public void InitSelectFrame(GameObject selectFrame)
		{
			_selectFrame = selectFrame;
			_selectFrame.SetGoActive(bActive: false);
			_smallFrameScale = _selectFrame.transform.localScale;
			_mediumFrameScale.x = _smallFrameScale.x * 3f;
			_mediumFrameScale.y = _smallFrameScale.y * 3f;
			_mediumFrameScale.z = _smallFrameScale.z * 3f;
		}

		public void InitTargetCheck(UITargetCheck targetCheck)
		{
			_uiTargetCheck = targetCheck;
		}

		public void SetFirstSelectFrame(GameObject targetObject)
		{
			_lastDispatch = targetObject;
			_lockTargetObject = _lastDispatch;
			CanHit = true;
			_uiTargetCheck.AddClick(CheckBtnType.confirm, OnSuccessClick);
			_uiTargetCheck.AddClick(CheckBtnType.cancel, OnCancelClick);
			UpdateFramePos();
		}

		public void SetBlock(bool isNeed)
		{
			_isNeedBlock = isNeed;
		}

		public void ResetSelectFrame()
		{
			_lockTargetObject = null;
			_selectFrame.transform.localScale = _smallFrameScale;
			SelectFrameHide();
		}

		public void OnMouseStatus(Point point)
		{
			MouseStatus = EnMouseStatus.On;
			if (point != null)
			{
				_centerObject.transform.position = _mapManager.GetTilePosition(point);
				_point.SetPoint(point);
			}
		}

		private void Awake()
		{
			_centerObject = new GameObject("MouseCenter");
			_centerObject.transform.parent = base.gameObject.transform;
		}

		private void Start()
		{
			IsMouse = false;
		}

		private void Update()
		{
			CheckState();
			if (_mouseStatus == EnMouseStatus.On)
			{
				if (IsMouse)
				{
					UpdateMouseSystem();
				}
				else
				{
					UpdateKeyboardSystem();
				}
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
			_camera = null;
			_centerObject = null;
			_lastDispatch = null;
			_lockTargetObject = null;
			_selectFrame = null;
			_mapManager = null;
			_timeLineMgr = null;
			_uiTargetCheck = null;
			_point = null;
			_calculatePoint = null;
		}

		private void CheckState()
		{
			if (PlatformDefine.Type == PlatformsType.Ps4)
			{
				CheckStateForPs4();
			}
			else
			{
				CheckStateForNormal();
			}
		}

		private void CheckStateForNormal()
		{
			if (Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2) || IsMouseMove())
			{
				if (!IsMouse)
				{
					IsMouse = true;
				}
			}
			else if (Input.anyKey && IsMouse)
			{
				IsMouse = false;
			}
		}

		private void CheckStateForPs4()
		{
			if (Input.GetMouseButton(2) || IsMouseMove())
			{
				if (!IsMouse)
				{
					IsMouse = true;
				}
			}
			else if (Input.anyKey && !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && IsMouse)
			{
				IsMouse = false;
			}
		}

		private bool IsMouseMove()
		{
			if (Input.mousePosition.x < 0f || Input.mousePosition.y < 0f || Input.mousePosition.x > (float)Screen.width || Input.mousePosition.y > (float)Screen.height)
			{
				return false;
			}
			if (Mathf.Abs(Vector3.Distance(_lastMousePos, Input.mousePosition)) > 0.5f)
			{
				_lastMousePos = Input.mousePosition;
				return true;
			}
			return false;
		}

		private void UpdateKeyboardSystem()
		{
			if (!UIInputBlocker.IsBlock)
			{
				OnKeyboard();
			}
		}

		private void OnKeyboard()
		{
			if (InputTool.GetKeyUp(RemoteKey.Key4))
			{
				Event.Dispatch(BattleMouseEvent.RIGHT_CLICK, new BattleMouseEvent());
				return;
			}
			UpdatePoint();
			UpdateCurrentDrag();
			UpdateCenter();
			if (InputTool.GetKeyUp(RemoteKey.Key1))
			{
				Event.Dispatch(BattleMouseEvent.LEFT_CLICK, new BattleMouseEvent(_currentDrag));
			}
		}

		private void UpdatePoint()
		{
			InputTool.Update();
			_calculatePoint.SetPoint(_point);
			if (InputTool.GetDelayKey(RemoteKey.Up))
			{
				_calculatePoint.y--;
			}
			else if (InputTool.GetDelayKey(RemoteKey.Down))
			{
				_calculatePoint.y++;
			}
			else if (InputTool.GetDelayKey(RemoteKey.Left))
			{
				_calculatePoint.x++;
			}
			else if (InputTool.GetDelayKey(RemoteKey.Right))
			{
				_calculatePoint.x--;
			}
			if (!Point.Same(_point, _calculatePoint) && _mapManager.CheckInSide(_calculatePoint))
			{
				_point.SetPoint(_calculatePoint);
			}
		}

		private void UpdateCurrentDrag()
		{
			_currentDrag = _mapManager.GetTile(_point).gameObject;
			if (_lastDispatch != _currentDrag)
			{
				Event.Dispatch(BattleMouseEvent.MOUSE_DRAG, new BattleMouseEvent(_currentDrag, _centerObject));
				_lastDispatch = _currentDrag;
			}
		}

		private void UpdateCenter()
		{
			Vector3 position = _centerObject.transform.position;
			Vector3 position2 = _currentDrag.transform.position;
			if (Mathf.Abs(Vector3.Distance(position, position2)) >= 5f)
			{
				_centerObject.transform.position = _currentDrag.transform.position;
			}
		}

		private void UpdateMouseSystem()
		{
			OnMouse();
			ScreenBorder();
		}

		private void OnMouse()
		{
			if (Input.GetMouseButtonDown(1))
			{
				return;
			}
			_mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(_mouseRay, out _mouseRayHit, 100f, 4096))
			{
				_currentDrag = _mouseRayHit.transform.gameObject;
				if (_lastDispatch != _currentDrag && Input.touchCount < 2)
				{
					Event.Dispatch(BattleMouseEvent.MOUSE_DRAG, new BattleMouseEvent(_currentDrag, _centerObject));
					_lastDispatch = _currentDrag;
					_point.SetPoint(_lastDispatch.GetComponent<MapTile>().Data.Point);
				}
				if (Input.GetMouseButtonUp(0))
				{
					if (_isDrag)
					{
						_isDrag = false;
					}
					else if (_isNeedBlock)
					{
						_isNeedBlock = false;
					}
					else
					{
						TargetCheck();
					}
				}
			}
			else
			{
				_currentDrag = null;
			}
		}

		private void ScreenBorder()
		{
			if (!Input.GetMouseButton(0) || Input.touchCount > 1)
			{
				_isPressLeft = false;
				return;
			}
			if (!_isPressLeft)
			{
				_moveOriginPoint = Input.mousePosition;
				_isPressLeft = true;
			}
			float num = 0f;
			float num2 = 0f;
			DrawBox();
			if (Mathf.Abs(Input.mousePosition.x - _moveOriginPoint.x) > 150f)
			{
				num += (Input.mousePosition.x - _moveOriginPoint.x) * 0.01f;
				_moveOriginPoint.x = Input.mousePosition.x;
			}
			if (Mathf.Abs(Input.mousePosition.y - _moveOriginPoint.y) > 150f)
			{
				num2 += (Input.mousePosition.y - _moveOriginPoint.y) * 0.01f;
				_moveOriginPoint.y = Input.mousePosition.y;
			}
			if (num != 0f || num2 != 0f)
			{
				if (num > 0f && _centerObject.transform.position.x > _boardX)
				{
					num = 0f;
				}
				if (num < 0f && _centerObject.transform.position.x < 0f - _boardX)
				{
					num = 0f;
				}
				if (num2 > 0f && _centerObject.transform.position.z > _boardZ)
				{
					num2 = 0f;
				}
				if (num2 < 0f && _centerObject.transform.position.z < 0f - _boardZ)
				{
					num2 = 0f;
				}
				_isDrag = true;
				_centerObject.transform.Translate(num, 0f, num2);
			}
		}

		private void TargetCheck()
		{
			if (isMouseDouClickEnable)
			{
				if (_lockTargetObject == null)
				{
					Event.Dispatch(BattleMouseEvent.CLICK_LOCK, new BattleMouseEvent(_currentDrag));
					UpdateFramePos();
				}
				else if (_lockTargetObject == _lastDispatch && CanHit)
				{
					OnSuccessClick();
				}
				else if (_lastDispatch.GetComponent<MapTile>().Data.Unit != null && _lockTargetObject.GetComponent<MapTile>().Data.Unit == _lastDispatch.GetComponent<MapTile>().Data.Unit)
				{
					OnSuccessClick();
				}
				else
				{
					Event.Dispatch(BattleMouseEvent.CLICK_LOCK, new BattleMouseEvent(_currentDrag));
					UpdateFramePos();
				}
			}
		}

		private void OnSuccessClick()
		{
			_isNeedBlock = true;
			Event.Dispatch(BattleMouseEvent.LEFT_CLICK, new BattleMouseEvent(_lockTargetObject));
			SelectFrameHide();
			_uiTargetCheck.OnHide();
			_uiTargetCheck.RemoveClick(CheckBtnType.confirm, OnSuccessClick);
			_uiTargetCheck.RemoveClick(CheckBtnType.cancel, OnCancelClick);
		}

		private void OnCancelClick()
		{
			_isNeedBlock = true;
			_uiTargetCheck.OnHide();
			_lockTargetObject = null;
			SelectFrameHide();
			Event.Dispatch(BattleMouseEvent.TARGET_CANCEL, new BattleMouseEvent());
		}

		private void UpdateFramePos()
		{
			BattleUnit getFirst = _timeLineMgr.GetFirst;
			if (!getFirst.CurrSelectSkill.TargetInfo.SelectMap && CanHit)
			{
				MapData data = _lastDispatch.GetComponent<MapTile>().Data;
				BattleUnit unit = data.Unit;
				if (unit == null)
				{
					OnTargetChange();
					return;
				}
				SetSelectFrameScale(unit);
				_selectFrame.transform.position = unit.DollPos;
			}
			else if (getFirst.CurrSelectSkill.TargetInfo.SelectMap && CanHit)
			{
				_selectFrame.transform.localScale = _smallFrameScale;
				_selectFrame.transform.position = _lastDispatch.transform.position;
			}
			else
			{
				MapData data2 = _lastDispatch.GetComponent<MapTile>().Data;
				BattleUnit unit2 = data2.Unit;
				if (unit2 == null || !CanHit)
				{
					return;
				}
				SetSelectFrameScale(unit2);
				_selectFrame.transform.position = unit2.DollPos;
			}
			OnTargetChange();
			_lockTargetObject = _lastDispatch;
		}

		private void SetSelectFrameScale(BattleUnit targetUnit)
		{
			if (targetUnit != null)
			{
				if (targetUnit.BodyType == BodyType.Small)
				{
					_selectFrame.transform.localScale = _smallFrameScale;
				}
				else if (targetUnit.BodyType == BodyType.Medium || targetUnit.BodyType == BodyType.Large)
				{
					_selectFrame.transform.localScale = _mediumFrameScale;
				}
			}
		}

		private void OnTargetChange()
		{
			_selectFrame.SetGoActive(bActive: true);
			if (_canHit)
			{
				_uiTargetCheck.OnShow();
			}
			else
			{
				_uiTargetCheck.OnHide();
				_selectFrame.SetGoActive(bActive: false);
			}
			_uiTargetCheck.AddClick(CheckBtnType.confirm, OnSuccessClick);
			_uiTargetCheck.AddClick(CheckBtnType.cancel, OnCancelClick);
		}

		private void SelectFrameShow()
		{
			_selectFrame.SetGoActive(bActive: true);
		}

		private void SelectFrameHide()
		{
			_selectFrame.SetGoActive(bActive: false);
		}

		private void DrawBox()
		{
			if (_showLine)
			{
				DrawLine(0f + Inductor, 0f, 0f + Inductor, Screen.height);
				DrawLine((float)Screen.width - Inductor, 0f, (float)Screen.width - Inductor, Screen.height);
				DrawLine(0f, 0f + Inductor, Screen.width, 0f + Inductor);
				DrawLine(0f, (float)Screen.height - Inductor, Screen.width, (float)Screen.height - Inductor);
			}
		}

		private void DrawLine(float sx, float sy, float ex, float ey)
		{
			Camera camera = GameObject.FindGameObjectWithTag("UIMainCam").camera;
			Vector3 start = camera.ScreenToWorldPoint(new Vector3(sx, sy, 0f));
			Vector3 end = camera.ScreenToWorldPoint(new Vector3(ex, ey, 0f));
			Debug.DrawLine(start, end, Color.red);
		}
	}
}

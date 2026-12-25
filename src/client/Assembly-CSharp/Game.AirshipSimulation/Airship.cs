using System;
using System.Collections.Generic;
using Game.Common;
using Game.Common.Effect.ImageEffects;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Gui.Component.Cabin;
using Game.Gui.Component.Common;
using Game.Gui.Component.Common.Remote;
using Game.Gui.Panel;
using Game.Gui.Panel.Cabin;
using Game.Player.Airship;
using Game.Player.Role;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Character;
using Game.Res.Scene;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class Airship : MonoBehaviour
	{
		private const string CABINROOTNAME = "cabin_{0:00}";

		private const string LOADING_KEY = "Airship";

		[SerializeField]
		private Camera _cameraMap;

		[SerializeField]
		private TwoPositionMove cameraMapMovePoint;

		[SerializeField]
		private TweenPosition cameraMapTween;

		[SerializeField]
		private TwoPositionMove cabinMovePoint;

		[SerializeField]
		private UIPlayTween cabinMoveTween;

		[SerializeField]
		private TweenRotation cabinLoopTween;

		[SerializeField]
		private float panelDelayPlay = 0.5f;

		[SerializeField]
		private CabinCtrl cabinCtrl;

		[SerializeField]
		private SceneLightmapConf sceneLightmapConf;

		[SerializeField]
		private SceneRenderConf sceneRenderConf;

		[SerializeField]
		private CabinWalker[] cabinWalkers;

		[SerializeField]
		private UIRemoteCtrl _remoteCtrl;

		private UICamera arishipUICamera;

		private ResAgent resAgent;

		private IFXAirshipWorkMask airshipWorkMaskIFX;

		private bool isUIShowing;

		private Vector3 _lastHitPoint;

		private Vector3 _camOriPos;

		private Vector3 _deltaPosition;

		private float mouseWheelDelta;

		private float curMouseWheelValue = 0.3f;

		private CabinModleType curWorkingcabinModleType;

		private int curWorkingSlot;

		private AudioPlayCtrl unlockGateAudio;

		private AudioPlayCtrl openGateAudio;

		private AudioPlayCtrl closeGateAudio;

		private AudioPlayCtrl pullOutCabinAudio;

		private AudioPlayCtrl selectCabinAudio;

		private bool isWaitingServerResponse;

		private bool serverSayOK;

		private EventDelegate.Callback _manageGoInCallback;

		private CabinDataInfo _manageGoInCabinInfo;

		private EventDelegate.Callback _manageGoOutCallback;

		private EventDelegate.Callback _bridgeGoInCallback;

		private EventDelegate.Callback _bridgeGoOutCallback;

		public Action<bool> arrowlBtnEnable;

		public AirshipBuildMode BuildMode { get; set; }

		public CabinDataInfo CabinDataInfo { get; set; }

		public R_DesignCabinRow designCabinRow { get; set; }

		public Camera CameraMap => _cameraMap;

		public TwoPositionMove CabinMovePoint => cabinMovePoint;

		public UIPlayTween CabinMoveTween => cabinMoveTween;

		public TweenRotation CabinLoopTween => cabinLoopTween;

		public CabinCtrl MyCabinCtrl => cabinCtrl;

		public UIRemoteCtrl RemoteCtrl
		{
			get
			{
				if (_remoteCtrl == null)
				{
					_remoteCtrl = GetComponent<UIRemoteCtrl>();
				}
				return _remoteCtrl;
			}
		}

		public UICamera ArishipUICamera
		{
			get
			{
				if (arishipUICamera == null)
				{
					arishipUICamera = _cameraMap.GetComponent<UICamera>();
				}
				return arishipUICamera;
			}
		}

		public ResAgent MyResAgent
		{
			get
			{
				return resAgent;
			}
			set
			{
				resAgent = value;
			}
		}

		public CabinModleType CurWorkingcabinModleType => curWorkingcabinModleType;

		public int CurWorkingSlot
		{
			get
			{
				return curWorkingSlot;
			}
			set
			{
				curWorkingSlot = value;
			}
		}

		public Action DoEventSuccess { get; set; }

		public Action DoEventFail { get; set; }

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				ReleaseAudio();
				ReleasedEvent();
				EventDelegate.Remove(CabinMoveTween.onFinished, CbCabinMovePlayerTween);
				if (!GameRuntime.IsDevelopmentMode && SingletonBase<PlayerAirship>.Instance.currentAirship == this)
				{
					SingletonBase<PlayerAirship>.Instance.currentAirship = null;
				}
			}
		}

		private void Awake()
		{
			cabinCtrl.AirshipRef = this;
			_cameraMap.cullingMask = 1024;
			if (!GameRuntime.IsDevelopmentMode)
			{
				RegisterEvent();
				SingletonBase<PlayerAirship>.Instance.currentAirship = this;
			}
			_remoteCtrl = null;
		}

		private void OnPanelCabinCreateDo()
		{
			BR.GCorePanelMgr.GetPanel<PanelCabin>().AddBridgeButtonOnClickCallback(OnClickBridge);
			AddPanelCallback();
		}

		private void Start()
		{
			airshipWorkMaskIFX = _cameraMap.GetComponent<IFXAirshipWorkMask>();
			BuildMode = AirshipBuildMode.Not;
			EventDelegate.Add(CabinMoveTween.onFinished, CbCabinMovePlayerTween);
			if (!GameRuntime.IsDevelopmentMode)
			{
				PanelUtil.CheckPanelToDo("panel_cabin", OnPanelCabinCreateDo);
			}
			cabinMovePoint.DisableInputWhenPlaying = true;
		}

		private void OnDisable()
		{
			_cameraMap.transform.localPosition = Vector3.zero;
			CabinGate.EnableAudioPlay = false;
			InputBlocker.ForceEnableInput();
			for (int i = 0; i < cabinWalkers.Length; i++)
			{
				cabinWalkers[i].enabled = false;
			}
		}

		private void OnEnable()
		{
			curMouseWheelValue = 0.3f;
			SetCameraLocalPosByMouseWheel();
			UICabinBase.EnableAirShipCamera();
			sceneLightmapConf.SendUpdate();
			RenderSettings.fog = sceneRenderConf.Fog;
			RenderSettings.fogColor = sceneRenderConf.FogColor;
			RenderSettings.fogMode = sceneRenderConf.FogMode;
			RenderSettings.fogDensity = sceneRenderConf.FogDensity;
			RenderSettings.fogStartDistance = sceneRenderConf.FogStartDistance;
			RenderSettings.fogEndDistance = sceneRenderConf.FogEndDistance;
			if (!GameRuntime.IsDevelopmentMode)
			{
				PanelUtil.CheckPanelToDo("panel_cabin", OnPanelCabinCreateDo);
			}
		}

		private void Update()
		{
			if (!isUIShowing)
			{
				UpdateMouseWheel();
			}
		}

		public void LoadWalkerOfTeam()
		{
			if (cabinWalkers == null || cabinWalkers.Length == 0)
			{
				Log.Warn("cabinWalkers == null || cabinWalkers.Length == 0");
			}
			else
			{
				Timing.RunCoroutine(WaitForLoadingTeamRoles());
			}
		}

		private IEnumerator<float> WaitForLoadingTeamRoles()
		{
			while (MyResAgent.IsAgentExecuting)
			{
				yield return Timing.WaitForOneFrame;
			}
			List<RoleData>[] roles = SingletonBase<PlayerRole>.Instance.GetTeamRoles();
			List<RoleData> teamRoleList = roles[0];
			int roleNeedCount = Mathf.Min(cabinWalkers.Length, teamRoleList.Count);
			if (roleNeedCount == 0)
			{
				yield break;
			}
			ShowLoading();
			int loadCount = 0;
			string animControllerName = string.Empty;
			for (int j = 0; j < teamRoleList.Count; j++)
			{
				if (loadCount < roleNeedCount && j < cabinWalkers.Length)
				{
					loadCount++;
					MyResAgent.ReleaseRes(ResType.Char, teamRoleList[j].BattleModel);
					CharResCmd charCmd = new CharResCmd(controllerPath: teamRoleList[j].BattleAct.Replace("_bat", "_adv"), modelPath: teamRoleList[j].BattleModel, weaponPath: teamRoleList[j].WeaponModel);
					MyResAgent.AddCommand(ResType.Char, teamRoleList[j].BattleModel, charCmd);
				}
			}
			if (loadCount > 0)
			{
				MyResAgent.ResetProgress();
				MyResAgent.ExecuteAllCmd(0f);
				float timer = 0f;
				while (MyResAgent.IsAgentExecuting)
				{
					timer += Time.deltaTime;
					if (timer > 20f)
					{
						Log.Warn("WaitRoleLoadingFinished out of time.");
						CloseLoading();
						BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
						yield break;
					}
					yield return Timing.WaitForOneFrame;
				}
			}
			for (int i = 0; i < cabinWalkers.Length; i++)
			{
				if (i < roleNeedCount)
				{
					GameObject roleObj = MyResAgent.GetClone<GameObject>(ResType.Char, teamRoleList[i].BattleModel);
					cabinCtrl.ProcessRoleModel(roleObj.transform, keepWeapon: true);
					cabinWalkers[i].SetNewWalker(roleObj);
				}
				else
				{
					cabinWalkers[i].SetOriWalker();
				}
				cabinWalkers[i].enabled = true;
			}
			CloseLoading();
		}

		public void PanelCabinManageGoIn(EventDelegate.Callback callback, CabinDataInfo cabinInfo)
		{
			_manageGoInCallback = callback;
			_manageGoInCabinInfo = cabinInfo;
			PanelUtil.CheckPanelToDo("panel_cabin_manage", PanelCabinManageGoInCallBack);
		}

		public void PanelCabinManageGoOnt(EventDelegate.Callback callback)
		{
			_manageGoOutCallback = callback;
			PanelUtil.CheckPanelToDo("panel_cabin_manage", PanelCabinManageGoOntCallBack);
		}

		public void PanelCabinBridgeGoIn(EventDelegate.Callback callback, CabinDataInfo cabinInfo)
		{
			_bridgeGoInCallback = callback;
			PanelUtil.CheckPanelToDo("panel_cabin_bridge", PanelCabinBridgeGoInCallBack);
		}

		public void PanelCabinBridgeGoOnt(EventDelegate.Callback callback)
		{
			_bridgeGoOutCallback = callback;
			PanelUtil.CheckPanelToDo("panel_cabin_bridge", PanelCabinBridgeGoOntCallBack);
		}

		public void PanelCabinManageGoInCallBack()
		{
			PanelCabinManage panel = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			if (_manageGoInCallback != null)
			{
				panel.AddOnHideCallback(_manageGoInCallback);
			}
			else
			{
				Debug.LogError("_manageGoInCallback = null!");
			}
			if (_manageGoInCabinInfo != null)
			{
				panel.SetContent(default(R_DesignCabinRow), _manageGoInCabinInfo);
			}
			else
			{
				Debug.LogError("_manageGoInCabinInfo = null!");
			}
			panel.Show(panelDelayPlay);
			isUIShowing = true;
			_manageGoInCallback = null;
			_manageGoInCabinInfo = null;
		}

		public void PanelCabinManageGoOntCallBack()
		{
			if (_manageGoOutCallback != null)
			{
				BR.GCorePanelMgr.GetPanel<PanelCabinManage>().RemoveOnHideCallback(_manageGoOutCallback);
			}
			else
			{
				Debug.LogError("_manageGoOutCallback = null!");
			}
			isUIShowing = false;
			_manageGoOutCallback = null;
		}

		public void PanelCabinBridgeGoInCallBack()
		{
			PanelCabinBridge panel = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
			if (_bridgeGoInCallback != null)
			{
				panel.AddOnHideCallback(_bridgeGoInCallback);
			}
			else
			{
				Debug.LogError("_bridgeGoInCallback = null!");
			}
			panel.Show(panelDelayPlay);
			isUIShowing = true;
			_bridgeGoInCallback = null;
		}

		public void PanelCabinBridgeGoOntCallBack()
		{
			if (_bridgeGoOutCallback != null)
			{
				BR.GCorePanelMgr.GetPanel<PanelCabinBridge>().RemoveOnHideCallback(_bridgeGoOutCallback);
			}
			else
			{
				Debug.LogError("_bridgeGoOutCallback = null!");
			}
			isUIShowing = false;
			_bridgeGoOutCallback = null;
		}

		private void AddPanelCallback()
		{
			PanelUtil.CheckPanelToDo("panel_cabin_modify", AddPanelCabinModifyCallBack);
			PanelUtil.CheckPanelToDo("panel_cabin", AddPanelCabinCallBack);
			PanelUtil.CheckPanelToDo("panel_cabin_manage", AddPanelCabinManageCallBack);
		}

		private void AddPanelCabinModifyCallBack()
		{
			PanelCabinModify panel = BR.GCorePanelMgr.GetPanel<PanelCabinModify>();
			panel.AddCancelEditCabinModeCB(CbOnClickBackButtonOnUI);
		}

		private void AddPanelCabinCallBack()
		{
			PanelCabin panel = BR.GCorePanelMgr.GetPanel<PanelCabin>();
			panel.AddRemoveCabinBtnCB(CabinOutBuildMode);
			panel.AddBackFromRemoveCabinModeCB(CbOnClickBackButtonOnUI);
		}

		private void AddPanelCabinManageCallBack()
		{
			PanelCabinManage panel = BR.GCorePanelMgr.GetPanel<PanelCabinManage>();
			panel.AddOnClickCrewAssignBtnCB(cabinCtrl.OnClickRoleToCabin);
			panel.AddOnClickCrewDismissBtnCB(cabinCtrl.OnClickDisbandCabinRole);
			panel.AddUpgradeCabinSuccessCB(cabinCtrl.CbUpgradeCabinObject);
		}

		private void CabinInBuildMode(CabinDataInfo cabinDataInfo)
		{
			CabinDataInfo = cabinDataInfo;
			curWorkingcabinModleType = CabinModleType.Normal;
			if (cabinDataInfo.Row.CabinSize > 1)
			{
				curWorkingcabinModleType = CabinModleType.Medium;
			}
			ShowCabinGateMask(curWorkingcabinModleType);
			BuildMode = AirshipBuildMode.CabinIn;
		}

		private void BuyCabinInBuildMode(R_DesignCabinRow rowData)
		{
			designCabinRow = rowData;
			curWorkingcabinModleType = CabinModleType.Normal;
			if (rowData.CabinSize > 1)
			{
				curWorkingcabinModleType = CabinModleType.Medium;
			}
			ShowCabinGateMask(curWorkingcabinModleType);
			BuildMode = AirshipBuildMode.BuyCabinIn;
		}

		private void CabinOutBuildMode()
		{
			ShowCabinGateMaskWhichCabinExist();
			BuildMode = AirshipBuildMode.CabinOut;
		}

		private void CbOnClickBackButtonOnUI()
		{
			switch (BuildMode)
			{
			case AirshipBuildMode.CabinIn:
			case AirshipBuildMode.BuyCabinIn:
				airshipWorkMaskIFX.Hide(HideCabinGateMask);
				BuildMode = AirshipBuildMode.Not;
				UICabinBase.EnableAirShipCamera();
				break;
			case AirshipBuildMode.CabinOut:
				airshipWorkMaskIFX.Hide(HideCabinGateMaskWhichCabinExist);
				BuildMode = AirshipBuildMode.Not;
				UICabinBase.EnableAirShipCamera();
				break;
			}
		}

		private void ShowCabinGateMaskWhichCabinExist()
		{
			cabinCtrl.HideAllCabinGateMask();
			CabinGate cabinGate = null;
			using (Dictionary<int, Cabin>.Enumerator enumerator = cabinCtrl.CabinList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					cabinGate = cabinCtrl.GetCabinGate(enumerator.Current.Value.CabinDataInfo.SlotID);
					if (cabinGate != null)
					{
						cabinGate.FxCabinsLayerMask();
					}
				}
			}
			airshipWorkMaskIFX.Show();
		}

		private void HideCabinGateMaskWhichCabinExist()
		{
			CabinGate cabinGate = null;
			using (Dictionary<int, Cabin>.Enumerator enumerator = cabinCtrl.CabinList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					cabinGate = cabinCtrl.GetCabinGate(enumerator.Current.Value.CabinDataInfo.SlotID);
					if (cabinGate != null)
					{
						cabinGate.RevertCabinsLayerMask();
					}
				}
			}
		}

		public void ShowCabinGateMask(int slotID)
		{
			cabinCtrl.HideAllCabinGateMask();
			int num = slotID - 1;
			if (num < cabinCtrl.CabinGates.Count)
			{
				cabinCtrl.CabinGates[num].FxCabinsLayerMask();
				airshipWorkMaskIFX.Show();
			}
			else
			{
				Log.Warn("gateIndex >= cabinCtrl.CabinGates.Count. gateIndex : " + num);
			}
		}

		private void ShowCabinGateMask(CabinModleType modelType)
		{
			cabinCtrl.HideAllCabinGateMask();
			for (int i = 0; i < cabinCtrl.CabinGates.Count; i++)
			{
				if (cabinCtrl.CabinGates[i].IsEnable && cabinCtrl.GetCabin(i + 1) == null && cabinCtrl.CabinGates[i].cabinModleType == modelType)
				{
					cabinCtrl.CabinGates[i].FxCabinsLayerMask();
				}
			}
			airshipWorkMaskIFX.Show();
		}

		private void HideCabinGateMask()
		{
			for (int i = 0; i < cabinCtrl.CabinGates.Count; i++)
			{
				if (cabinCtrl.CabinGates[i].IsEnable)
				{
					cabinCtrl.CabinGates[i].RevertCabinsLayerMask();
				}
			}
		}

		private void OnClickBridge()
		{
			cabinCtrl.FixCabins[0].OnClick();
		}

		public void LetRolesPlayAnim()
		{
			cabinCtrl.LetRolesPlayAnim();
		}

		public void PlayCameraToMiddle(Transform cabinPos, Action AlignmentEnd = null)
		{
			if (!isUIShowing)
			{
				Transform transform = _cameraMap.transform;
				Vector3 position = cabinPos.position;
				Vector3 position2 = transform.position;
				PlayCameraMapMove(endVec3: new Vector3(position.x - 2.5f, position.y + 2.5f, position2.z), startVec3: position2, EndAction: AlignmentEnd);
			}
		}

		public void PlayCameraAlignmentCabin(Transform cabinPos, Action AlignmentEnd)
		{
			if (!isUIShowing)
			{
				Transform transform = _cameraMap.transform;
				Transform transform2 = cabinMovePoint.transform.parent.transform;
				Vector3 position = transform.position;
				Vector3 position2 = cabinPos.position;
				Vector3 endVec = new Vector3(position2.x + (position.x - transform2.position.x), position2.y + (position.y - transform2.position.y), position.z);
				PanelCabinBridge panel = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
				panel.isAirShipPlaying = true;
				PlayCameraMapMove(position, endVec, AlignmentEnd);
				cabinLoopTween.GetComponent<UIPlayTween>().Play(forward: true);
			}
		}

		public void PlayCameraMapMove(Vector3 startVec3, Vector3 endVec3, Action EndAction)
		{
			cameraMapMovePoint.Play(startVec3, endVec3, CbCameraMapMove, EndAction);
		}

		public void PlayCabinMove(Transform start, Transform end, Action EndAction)
		{
			cabinMovePoint.Play(start, end, CbCabinMove, EndAction);
		}

		public void PlayCameraMapTween(bool forward)
		{
			if (forward)
			{
				Vector3 localPosition = cameraMapTween.transform.localPosition;
				cameraMapTween.from = localPosition;
				cameraMapTween.to = localPosition + new Vector3(0f, 0f, -10f);
			}
			cameraMapTween.Play(forward);
		}

		private void CbCabinMovePlayerTween()
		{
			PanelCabinBridge panel = BR.GCorePanelMgr.GetPanel<PanelCabinBridge>();
			panel.isAirShipPlaying = false;
		}

		private void CbCameraMapMove(Vector3 vec3)
		{
			Vector3 position = new Vector3(vec3.x, vec3.y, _cameraMap.transform.position.z);
			_cameraMap.transform.position = position;
		}

		private void CbCabinMove(Vector3 vec3)
		{
			cabinMovePoint.transform.position = vec3;
		}

		private void RegisterEvent()
		{
			EventDispatcher<AirshipEvent> @event = SingletonBase<PlayerAirship>.Instance.Event;
			@event.AddNotExistListener(4, EventCabinSuccess);
			@event.AddNotExistListener(5, EventCabinFail);
			@event.AddNotExistListener(16, EventCabinSuccess);
			@event.AddNotExistListener(17, EventCabinFail);
			@event.AddNotExistListener(19, EventCabinSuccess);
			@event.AddNotExistListener(20, EventCabinFail);
			@event.AddNotExistListener(22, EventCabinSuccess);
			@event.AddNotExistListener(23, EventCabinFail);
		}

		private void ReleasedEvent()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				EventDispatcher<AirshipEvent> @event = SingletonBase<PlayerAirship>.Instance.Event;
				@event.RemoveExistListener(4, EventCabinSuccess);
				@event.RemoveExistListener(5, EventCabinFail);
				@event.RemoveExistListener(16, EventCabinSuccess);
				@event.RemoveExistListener(17, EventCabinFail);
				@event.RemoveExistListener(19, EventCabinSuccess);
				@event.RemoveExistListener(20, EventCabinFail);
				@event.RemoveExistListener(22, EventCabinSuccess);
				@event.RemoveExistListener(23, EventCabinFail);
			}
		}

		public void OnPress(bool pressed)
		{
			if (pressed)
			{
				Ray ray = _cameraMap.ScreenPointToRay(Input.mousePosition);
				if (base.collider.Raycast(ray, out var hitInfo, 100f))
				{
					_lastHitPoint = hitInfo.point;
				}
			}
		}

		public void OnDrag(Vector2 delta)
		{
			if (_cameraMap == null)
			{
				Log.Error("Map Camera is null!");
				return;
			}
			Ray ray = _cameraMap.ScreenPointToRay(Input.mousePosition);
			if (base.collider.Raycast(ray, out var hitInfo, 100f))
			{
				_deltaPosition = hitInfo.point - _lastHitPoint;
				_cameraMap.transform.position -= _deltaPosition;
			}
		}

		public void LoadAudio()
		{
			AudioUtil.LoadSfx(29, autoPlay: false, CbLoadedUnlockGateAudio);
			AudioUtil.LoadSfx(104, autoPlay: false, CbLoadedOpenGateAudio);
			AudioUtil.LoadSfx(105, autoPlay: false, CbLoadedCloseGateAudio);
			AudioUtil.LoadSfx(107, autoPlay: false, CbLoadedPullOutCabinAudio);
		}

		public void ReleaseAudio()
		{
			if (unlockGateAudio != null)
			{
				UnityEngine.Object.Destroy(unlockGateAudio.gameObject);
				unlockGateAudio = null;
			}
			if (openGateAudio != null)
			{
				UnityEngine.Object.Destroy(openGateAudio.gameObject);
				openGateAudio = null;
			}
			if (closeGateAudio != null)
			{
				UnityEngine.Object.Destroy(closeGateAudio.gameObject);
				closeGateAudio = null;
			}
			if (pullOutCabinAudio != null)
			{
				UnityEngine.Object.Destroy(pullOutCabinAudio.gameObject);
				pullOutCabinAudio = null;
			}
		}

		public void PlayUnlockGateAudio()
		{
			if (unlockGateAudio != null)
			{
				unlockGateAudio.Play();
			}
		}

		public void PlayOpenGateAudio()
		{
			if (openGateAudio != null)
			{
				openGateAudio.Play();
			}
		}

		public void PlayCloseGateAudio()
		{
			if (closeGateAudio != null)
			{
				closeGateAudio.Play();
			}
		}

		public void PlayPullOutCabinAudio()
		{
			if (pullOutCabinAudio != null)
			{
				pullOutCabinAudio.Play();
			}
		}

		private void CbLoadedSelectCabinAudio(AudioPlayCtrl playCtrl)
		{
			if (selectCabinAudio == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(playCtrl.gameObject) as GameObject;
				gameObject.transform.parent = base.transform.parent;
				selectCabinAudio = gameObject.GetComponent<AudioPlayCtrl>();
			}
			else
			{
				Log.Warn("selectCabinAudio != null");
			}
		}

		private void CbLoadedUnlockGateAudio(AudioPlayCtrl playCtrl)
		{
			if (unlockGateAudio == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(playCtrl.gameObject) as GameObject;
				gameObject.transform.parent = base.transform.parent;
				unlockGateAudio = gameObject.GetComponent<AudioPlayCtrl>();
			}
			else
			{
				Log.Warn("unlockGateAudio != null");
			}
		}

		private void CbLoadedOpenGateAudio(AudioPlayCtrl playCtrl)
		{
			if (openGateAudio == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(playCtrl.gameObject) as GameObject;
				gameObject.transform.parent = base.transform.parent;
				openGateAudio = gameObject.GetComponent<AudioPlayCtrl>();
			}
			else
			{
				Log.Warn("openGateAudio != null");
			}
		}

		private void CbLoadedCloseGateAudio(AudioPlayCtrl playCtrl)
		{
			if (closeGateAudio == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(playCtrl.gameObject) as GameObject;
				gameObject.transform.parent = base.transform.parent;
				closeGateAudio = gameObject.GetComponent<AudioPlayCtrl>();
			}
			else
			{
				Log.Warn("closeGateAudio != null");
			}
		}

		private void CbLoadedPullOutCabinAudio(AudioPlayCtrl playCtrl)
		{
			if (pullOutCabinAudio == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(playCtrl.gameObject) as GameObject;
				gameObject.transform.parent = base.transform.parent;
				pullOutCabinAudio = gameObject.GetComponent<AudioPlayCtrl>();
			}
			else
			{
				Log.Warn("pullOutCabinAudio != null");
			}
		}

		public void ShowLoading()
		{
			BR.GPanelMgr.RegPureNeedShow("Airship");
		}

		public void CloseLoading()
		{
			BR.GPanelMgr.UnRegPureNeedShow("Airship");
		}

		public void StartWaitingServerResponese()
		{
			isWaitingServerResponse = true;
			serverSayOK = false;
			Timing.RunCoroutine(WaitingServerResponse());
		}

		private void UpdateMouseWheel()
		{
			mouseWheelDelta = Input.GetAxis("Mouse ScrollWheel");
			if (mouseWheelDelta != 0f)
			{
				curMouseWheelValue += mouseWheelDelta * 0.5f;
				curMouseWheelValue = Mathf.Clamp01(curMouseWheelValue);
				SetCameraLocalPosByMouseWheel();
			}
		}

		private void SetCameraLocalPosByMouseWheel()
		{
			float num = 90f * curMouseWheelValue;
			Vector3 localPosition = _cameraMap.transform.localPosition;
			localPosition.z = Mathf.Lerp(-3f, 5f, Mathf.Sin((float)Math.PI / 180f * num));
			_cameraMap.transform.localPosition = localPosition;
		}

		private void EventCabinSuccess(object eventArgs)
		{
			isWaitingServerResponse = false;
			serverSayOK = true;
		}

		private void EventCabinFail(object eventArgs)
		{
			isWaitingServerResponse = false;
			serverSayOK = false;
		}

		private IEnumerator<float> WaitingServerResponse()
		{
			ShowLoading();
			float timer = 0f;
			while (isWaitingServerResponse)
			{
				timer += Time.deltaTime;
				if (timer > 10f)
				{
					Log.Warn("Wait too long in WaitingServerResponse.");
					CloseLoading();
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			CloseLoading();
			if (serverSayOK)
			{
				if (DoEventSuccess != null)
				{
					DoEventSuccess();
					DoEventSuccess = null;
				}
			}
			else if (DoEventFail != null)
			{
				DoEventFail();
				DoEventFail = null;
			}
		}

		public void ArrowBtnEnable(bool enable)
		{
			if (arrowlBtnEnable != null)
			{
				arrowlBtnEnable(enable);
			}
		}
	}
}

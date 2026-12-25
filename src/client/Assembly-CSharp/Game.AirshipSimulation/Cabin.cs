using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Gui.Component.Cabin;
using Game.Gui.Panel.Production;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Role;
using Game.Res;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class Cabin : MonoBehaviour
	{
		private const string PANEL_LOADING_LOCK_KEY = "Cabin";

		private const string LolitaAnimationName = "lor_idle";

		private const string NormalAnimationName = "nrm_idle";

		private const string StrongAnimationName = "sto_idle";

		private const string DogAnimationName = "dog_idle";

		private const string CatAnimationName = "cat_idle";

		public CabinModleType cabinModleType;

		[SerializeField]
		private RuntimeAnimatorController[] animControllers;

		[SerializeField]
		private GameObject hideWall;

		private bool[] isAnimControllerUsing;

		private Airship _airshipRef;

		private string _bodyName;

		private bool _isRemote;

		private Transform _parentOnAirship;

		private GameObject myGameObj;

		private List<CabinCharacter> cabinChas = new List<CabinCharacter>();

		private int _slot;

		private CabinDataInfo _cabinInfo;

		private AirshipEvent curAirshipEvent;

		private bool isServerSayHarvestOK;

		private bool isWaitingHarvestDone;

		private Transform myTranf;

		private GameObject _cabinCloseObj;

		private AirshipCabinPointFxCtrl airshipCabinPointFxCtrl;

		public Airship AirshipRef
		{
			get
			{
				return _airshipRef;
			}
			set
			{
				_airshipRef = value;
			}
		}

		public int AnimControllersCount => animControllers.Length;

		public GameObject HideWall => hideWall;

		public GameObject MyGameObj
		{
			get
			{
				if (myGameObj == null)
				{
					myGameObj = base.gameObject;
				}
				return myGameObj;
			}
		}

		public List<CabinCharacter> CabinChas => cabinChas;

		public CabinDataInfo CabinDataInfo
		{
			get
			{
				return _cabinInfo;
			}
			set
			{
				_cabinInfo = value;
				_slot = _cabinInfo.SlotID;
			}
		}

		private void OnDestroy()
		{
			if (_cabinInfo != null)
			{
				_cabinInfo.Model = null;
			}
		}

		private void Awake()
		{
			myTranf = base.transform;
			isAnimControllerUsing = new bool[animControllers.Length];
			AirshipRef = SingletonBase<PlayerAirship>.Instance.currentAirship;
		}

		private void Start()
		{
			if (!GameRuntime.IsDevelopmentMode)
			{
			}
		}

		private void OnEnable()
		{
			if (myTranf != null && _parentOnAirship != null && myTranf != _parentOnAirship)
			{
				ChangeCabinTransformParent(_parentOnAirship);
			}
			CheckCabinLife();
		}

		public bool EnableAddRole()
		{
			if (animControllers.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < isAnimControllerUsing.Length; i++)
			{
				if (!isAnimControllerUsing[i])
				{
					return true;
				}
			}
			return false;
		}

		public List<string> GetNewRoleData()
		{
			if (_cabinInfo == null)
			{
				Log.Warn("_cabinInfo == null");
				return null;
			}
			List<string> list = new List<string>();
			bool flag = false;
			foreach (KeyValuePair<string, bool> crew in _cabinInfo.CrewList)
			{
				string key = crew.Key;
				flag = false;
				for (int i = 0; i < cabinChas.Count; i++)
				{
					if (cabinChas[i].CurRoleData.uid == key)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(key);
				}
			}
			return list;
		}

		public void RemoveCharacter(List<string> roleUIDs)
		{
			List<int> list = new List<int>();
			bool flag = false;
			for (int i = 0; i < roleUIDs.Count; i++)
			{
				for (int j = 0; j < cabinChas.Count; j++)
				{
					if (cabinChas[j].CurGameObj != null && cabinChas[j].CurRoleData.RoleGroup == SingletonBase<PlayerRole>.Instance.GetRole(roleUIDs[i]).RoleGroup)
					{
						UnityEngine.Object.Destroy(cabinChas[j].CurGameObj);
						cabinChas[j].CurGameObj = null;
						SetAnimControllerUsingState(cabinChas[j].ControllerIndex, usingState: false);
						list.Add(j);
						flag = true;
					}
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				cabinChas.RemoveAt(list[k]);
			}
			if (flag)
			{
				if (cabinChas.Count > 0)
				{
					cabinChas[0].CurGameObj.SetGoActive(bActive: true);
				}
				if (cabinModleType == CabinModleType.Medium && cabinChas.Count > 1)
				{
					cabinChas[1].CurGameObj.SetGoActive(bActive: true);
				}
				if (cabinChas.Count > 0)
				{
					LetRolesPlayAnim();
				}
			}
		}

		public void ClearAllCharacter()
		{
			for (int i = 0; i < cabinChas.Count; i++)
			{
				UnityEngine.Object.Destroy(cabinChas[i].CurGameObj);
				SetAnimControllerUsingState(cabinChas[i].ControllerIndex, usingState: false);
			}
			cabinChas.Clear();
		}

		public void ClearUnUsedCharacter()
		{
			List<int> list = new List<int>();
			bool flag = false;
			for (int i = 0; i < cabinChas.Count; i++)
			{
				flag = false;
				foreach (KeyValuePair<string, bool> crew in _cabinInfo.CrewList)
				{
					string key = crew.Key;
					RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(key);
					if (role == null)
					{
						Log.Warn($"PlayerRole.Instance.GetRole = null. roleUID from Cabin's CrewList : {key}. CabinSlotID {_cabinInfo.CabinID}");
					}
					else if (cabinChas[i].CurRoleData.BattleModel == role.BattleModel)
					{
						cabinChas[i].CurRoleData = role;
						flag = true;
					}
				}
				if (!flag)
				{
					list.Add(i);
				}
			}
			if (list.Count > 0)
			{
				for (int j = 0; j < list.Count; j++)
				{
					UnityEngine.Object.Destroy(cabinChas[list[j]].CurGameObj);
					cabinChas[list[j]].CurGameObj = null;
					SetAnimControllerUsingState(cabinChas[list[j]].ControllerIndex, usingState: false);
				}
				List<CabinCharacter> list2 = new List<CabinCharacter>();
				for (int k = 0; k < cabinChas.Count; k++)
				{
					if (cabinChas[k].CurGameObj != null)
					{
						list2.Add(cabinChas[k]);
					}
				}
				cabinChas = list2;
			}
			if (cabinChas.Count > 0 && !cabinChas[0].CurGameObj.activeSelf)
			{
				cabinChas[0].CurGameObj.SetGoActive(bActive: true);
			}
			if (cabinModleType == CabinModleType.Medium && cabinChas.Count > 1 && !cabinChas[1].CurGameObj.activeSelf)
			{
				cabinChas[1].CurGameObj.SetGoActive(bActive: true);
			}
			if (cabinChas.Count > 0)
			{
				LetRolesPlayAnim();
			}
		}

		public void SetNewCharacter(GameObject role, RoleData roleData)
		{
			if (role == null)
			{
				Log.Warn("role == null in SetCharacter().");
				return;
			}
			if (roleData == null)
			{
				Log.Warn("roleData == null.");
				return;
			}
			int num = -1;
			for (int i = 0; i < isAnimControllerUsing.Length; i++)
			{
				if (!isAnimControllerUsing[i])
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				Log.Warn("No controller could use. Cabin : " + base.gameObject.name);
				return;
			}
			Transform transform = role.transform;
			transform.SetParent(myTranf, worldPositionStays: false);
			Animator component = role.GetComponent<Animator>();
			component.runtimeAnimatorController = null;
			if (animControllers[num] != null)
			{
				SetAnimControllerUsingState(num, usingState: true);
				component.runtimeAnimatorController = animControllers[num];
			}
			else
			{
				Log.Warn("animController = null in cabin. " + base.gameObject.name);
			}
			CabinCharacter cabinCharacter = new CabinCharacter();
			cabinCharacter.CurAnimator = component;
			cabinCharacter.CurGameObj = role;
			cabinCharacter.CurRoleData = roleData;
			cabinCharacter.ControllerIndex = num;
			cabinChas.Add(cabinCharacter);
			cabinCharacter.CurGameObj.SetGoActive(bActive: true);
			if (_airshipRef.gameObject.activeSelf)
			{
				LetRolesPlayAnim();
			}
		}

		public bool HavingCha(string roleDataUID)
		{
			for (int i = 0; i < cabinChas.Count; i++)
			{
				if (cabinChas[i].CurRoleData.uid == roleDataUID)
				{
					return true;
				}
			}
			return false;
		}

		public void LetRolesPlayAnim()
		{
			Animator animator = null;
			for (int i = 0; i < cabinChas.Count; i++)
			{
				if (!cabinChas[i].CurGameObj.activeSelf)
				{
					continue;
				}
				animator = cabinChas[i].CurAnimator;
				if (!(animator.runtimeAnimatorController == null))
				{
					CharacterBody component = animator.GetComponent<CharacterBody>();
					if (component == null)
					{
						CabinCharacter cabinCharacter = cabinChas[i];
						RoleData curRoleData = cabinCharacter.CurRoleData;
						Debug.LogError($"此角色在房間內的互動動畫有問題，若為測試用角色可忽略, cabinChas.Count = {cabinChas.Count}, RoleGroup = {curRoleData.RoleGroup}, name = {curRoleData.Name}, animator.name = {animator.name}, CurGameObj.name = {cabinCharacter.CurGameObj.name}");
						break;
					}
					if (component.feature == BodyFeature.Lolita)
					{
						animator.CrossFade("lor_idle", 0f, 0, UnityEngine.Random.Range(0f, 1f));
					}
					else if (component.feature == BodyFeature.Normal)
					{
						animator.CrossFade("nrm_idle", 0f, 0, UnityEngine.Random.Range(0f, 1f));
					}
					else if (component.feature == BodyFeature.Strong)
					{
						animator.CrossFade("sto_idle", 0f, 0, UnityEngine.Random.Range(0f, 1f));
					}
					else if (component.feature == BodyFeature.Dog)
					{
						animator.CrossFade("dog_idle", 0f, 0, UnityEngine.Random.Range(0f, 1f));
					}
					else if (component.feature == BodyFeature.Cat)
					{
						animator.CrossFade("cat_idle", 0f, 0, UnityEngine.Random.Range(0f, 1f));
					}
				}
			}
		}

		public void SetCabinSlotParent(Transform parent)
		{
			_parentOnAirship = parent;
		}

		public void OnClick()
		{
			if (GameRuntime.IsDevelopmentMode)
			{
				return;
			}
			if (_cabinCloseObj != null)
			{
				_cabinCloseObj.SetGoActive(bActive: false);
			}
			if (!(_airshipRef != null))
			{
				return;
			}
			_airshipRef.MyCabinCtrl.CabinSelectFX(myTranf, AirshipCabinPointFxCtrl.Info.Build, Show: false, 0f);
			switch (_airshipRef.BuildMode)
			{
			case AirshipBuildMode.Not:
				_airshipRef.PlayPullOutCabinAudio();
				_parentOnAirship = myTranf.parent;
				if (cabinModleType == CabinModleType.Normal || cabinModleType == CabinModleType.Medium)
				{
					_airshipRef.PlayCameraAlignmentCabin(_parentOnAirship, CbMoveCabinInFrontOfCamera);
					_airshipRef.PanelCabinManageGoIn(CbLetCabinBackToAirship, _cabinInfo);
					UICabinBase.DisableAirShipCamera();
					_airshipRef.MyCabinCtrl.LockCabinSelectFX(onLock: true);
				}
				else if (cabinModleType == CabinModleType.Bridge)
				{
					_airshipRef.PlayCameraAlignmentCabin(_parentOnAirship, CbMoveCabinInFrontOfCamera);
					_airshipRef.PanelCabinBridgeGoIn(CbLetBridgeBackToAirship, _cabinInfo);
					UICabinBase.DisableAirShipCamera();
					_airshipRef.MyCabinCtrl.LockCabinSelectFX(onLock: true);
				}
				break;
			case AirshipBuildMode.CabinOut:
				_airshipRef.BuildMode = AirshipBuildMode.Not;
				if (cabinModleType == CabinModleType.Normal || cabinModleType == CabinModleType.Medium)
				{
					if (EnableCollectProduct())
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(TextID.CABIN_HARVEST, (Action<UnitSettingOption[]>)RunCabinOutHarvestProduct, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					}
					else if (SingletonBase<PlayerAirship>.Instance.IsCrewBusy(_cabinInfo.SlotID))
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(TextID.CABIN_ROLE_BUSY, (Action<UnitSettingOption[]>)RunCabinOutRoleBusy, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					}
					else
					{
						SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(TextID.CABIN_TO_WAREHOUSE, (Action<UnitSettingOption[]>)RunCabinOut, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					}
				}
				break;
			case AirshipBuildMode.CabinIn:
			case AirshipBuildMode.BuyCabinIn:
				break;
			}
		}

		private void OnDrag(Vector2 delta)
		{
			if (!GameRuntime.IsDevelopmentMode && !(_airshipRef == null))
			{
				_airshipRef.OnDrag(delta);
			}
		}

		private void OnPress(bool pressed)
		{
			if (!(_airshipRef == null))
			{
				_airshipRef.OnPress(pressed);
			}
		}

		private void Remote(bool isRemote)
		{
			_isRemote = isRemote;
		}

		private void OnHover(bool hover)
		{
			if (hover && !GameRuntime.IsDevelopmentMode && !(_airshipRef == null) && cabinModleType != 0)
			{
				float offsetX = 0f;
				if (cabinModleType == CabinModleType.Bridge)
				{
					offsetX = -3f;
				}
				switch (AirshipRef.BuildMode)
				{
				case AirshipBuildMode.Not:
					_airshipRef.MyCabinCtrl.CabinSelectFX(myTranf, AirshipCabinPointFxCtrl.Info.Review, hover, offsetX);
					break;
				case AirshipBuildMode.CabinOut:
					_airshipRef.MyCabinCtrl.CabinSelectFX(myTranf, AirshipCabinPointFxCtrl.Info.Build, hover, offsetX);
					break;
				}
				_isRemote = false;
			}
		}

		public void ReleaseCabin()
		{
			CabinGate cabinGate = _airshipRef.MyCabinCtrl.GetCabinGate(CabinDataInfo.SlotID);
			if (cabinGate != null)
			{
				cabinGate.RevertCabinsLayerMask();
			}
			CabinCtrl myCabinCtrl = AirshipRef.MyCabinCtrl;
			myCabinCtrl.RemoveAllRolesInCabin(_slot);
			myCabinCtrl.RemoveCabin(_slot);
			UnityEngine.Object.Destroy(base.gameObject);
		}

		private void RunCabinOutHarvestProduct(UnitSettingOption[] unitSettingOption = null)
		{
			if (!SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull())
			{
				SingletonBase<PanelManager>.Instance.LaunchPanel("panel_production_result", PanelAnchor.Center, OnGetProductionResu, PanelControlOption.ActivePanel);
			}
		}

		private void OnGetProductionResu(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelProductionResult panel = SingletonBase<PanelManager>.Instance.GetPanel<PanelProductionResult>();
			panel.AddOnClickConfirmBtn(DoRunCabinOut);
			panel.CheckRoleHarvestInCabin(_cabinInfo.GetCrewUIDs());
		}

		private void RunCabinOutRoleBusy(UnitSettingOption[] unitSettingOption = null)
		{
			if (EnableCollectProduct())
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(TextID.CABIN_HARVEST, (Action<UnitSettingOption[]>)RunCabinOutHarvestProduct, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
			else
			{
				RunCabinOut();
			}
		}

		private void RunCabinOut(UnitSettingOption[] unitSettingOption = null)
		{
			DoRunCabinOut();
		}

		private void DoRunCabinOut()
		{
			AirshipRef.DoEventSuccess = CbCabinOut;
			AirshipRef.DoEventFail = CbCabinOutFail;
			_slot = CabinDataInfo.SlotID;
			SingletonBase<PlayerAirship>.Instance.MoveCabinToStorage(CabinDataInfo.SlotID, 0f);
			AirshipRef.StartWaitingServerResponese();
		}

		private void CbCabinOut()
		{
			AirshipRef.MyCabinCtrl.CloseGate(_slot, ReleaseCabin);
		}

		private void CbCabinOutFail()
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(TextID.CABIN_FAIL, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
		}

		private void CbMoveCabinInFrontOfCamera()
		{
			ChangeCabinTransformParent(_airshipRef.CabinLoopTween.transform);
			_airshipRef.PlayCabinMove(_parentOnAirship, _airshipRef.CabinMovePoint.transform.parent, null);
			_airshipRef.CabinMoveTween.Play(forward: true);
			_airshipRef.PlayCameraMapTween(forward: true);
			if (hideWall != null)
			{
				hideWall.SetGoActive(bActive: false);
			}
		}

		public void CbLetCabinBackToAirship()
		{
			_airshipRef.PlayCabinMove(_airshipRef.CabinMovePoint.transform.parent, _parentOnAirship, CbCabinBackToAirshipEnd);
			CabinShowOut();
		}

		public void CbLetBridgeBackToAirship()
		{
			_airshipRef.PlayCabinMove(_airshipRef.CabinMovePoint.transform.parent, _parentOnAirship, CbBridgeBackToAirshipEnd);
			CabinShowOut();
		}

		private void CbCabinBackToAirshipEnd()
		{
			_airshipRef.PanelCabinManageGoOnt(CbLetCabinBackToAirship);
			ChangeCabinTransformParent(_parentOnAirship);
			_airshipRef.CabinLoopTween.to = new Vector3(0f, 8.2f, 0f);
			UICabinBase.EnableAirShipCamera();
		}

		private void CbBridgeBackToAirshipEnd()
		{
			_airshipRef.PanelCabinBridgeGoOnt(CbLetBridgeBackToAirship);
			ChangeCabinTransformParent(_parentOnAirship);
			_airshipRef.CabinLoopTween.to = new Vector3(0f, 8.2f, 0f);
			UICabinBase.EnableAirShipCamera();
		}

		private void CabinShowOut()
		{
			_airshipRef.CabinMoveTween.Play(forward: false);
			_airshipRef.PlayCameraMapTween(forward: false);
			EventDelegate.Add(_airshipRef.CabinMoveTween.onFinished, CbHideWall, oneShot: true);
			_airshipRef.CabinLoopTween.to = Vector3.zero;
			_airshipRef.MyCabinCtrl.LockCabinSelectFX(onLock: false);
			CheckCabinLife();
		}

		private void ChangeCabinTransformParent(Transform parent)
		{
			base.transform.SetParent(parent, worldPositionStays: false);
			for (int i = 0; i < cabinChas.Count; i++)
			{
				cabinChas[i].CurGameObj.transform.SetParent(parent, worldPositionStays: false);
			}
		}

		private void CbHideWall()
		{
			if (hideWall != null)
			{
				hideWall.SetGoActive(bActive: true);
			}
		}

		private bool EnableCollectProduct()
		{
			int num = 0;
			List<int> list = null;
			for (int i = 0; i < _cabinInfo.ProduceLineCount; i++)
			{
				num = i + 1;
				if (_cabinInfo.ProduceLine.ContainsKey(num))
				{
					list = _cabinInfo.ProduceLine[num];
					if (list != null && list.Count == 4 && list[2] == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void SetAnimControllerUsingState(int index, bool usingState)
		{
			if (index >= 0 && index < isAnimControllerUsing.Length)
			{
				isAnimControllerUsing[index] = usingState;
			}
		}

		private void CheckCabinLife()
		{
			if (AirshipRef == null || CabinDataInfo == null)
			{
				return;
			}
			if (CabinDataInfo.IsCabinLife())
			{
				if (_cabinCloseObj != null)
				{
					airshipCabinPointFxCtrl.Hide();
				}
				return;
			}
			if (_cabinCloseObj == null)
			{
				_cabinCloseObj = AirshipRef.MyResAgent.GetClone<GameObject>(ResType.Item, "obj202_02");
				_cabinCloseObj.transform.parent = base.transform;
				airshipCabinPointFxCtrl = _cabinCloseObj.GetComponent<AirshipCabinPointFxCtrl>();
			}
			_cabinCloseObj.SetGoActive(bActive: true);
			airshipCabinPointFxCtrl.Show(base.transform, 0f);
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Airship;
using Game.Player.Role;
using Game.Res;
using Game.Res.Character;
using Game.Res.Item;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class CabinCtrl : MonoBehaviour
	{
		public const float LOAD_WAITING_TIME = 20f;

		private Airship _airShip;

		private Dictionary<int, Cabin> _cabinList = new Dictionary<int, Cabin>();

		[SerializeField]
		private List<Transform> _anchors;

		[SerializeField]
		private List<CabinGate> _cabinGates;

		[SerializeField]
		private List<Cabin> _fixCabins;

		private GameObject _airshipCabinPointfx;

		private GameObject _fxMedium;

		private AirshipCabinPointFxCtrl airshipCabinPointFxCtrl;

		private RoleData _roleToCabinData;

		private int _slotID;

		private bool _lockCabinSelectFX;

		private bool bNeedChangeModelAfterUpgrade;

		private R_DesignCabinRow _lastCabinRow;

		private R_DesignCabinRow _curCabinRow;

		public Action OnLoadCabinEnd { get; set; }

		public Airship AirshipRef
		{
			get
			{
				return _airShip;
			}
			set
			{
				_airShip = value;
			}
		}

		public Dictionary<int, Cabin> CabinList => _cabinList;

		public List<Transform> Anchors
		{
			get
			{
				return _anchors;
			}
			set
			{
				if (Application.isPlaying && _anchors == null)
				{
					_anchors = value;
				}
				else
				{
					_anchors = value;
				}
			}
		}

		public List<CabinGate> CabinGates
		{
			get
			{
				return _cabinGates;
			}
			set
			{
				if (Application.isPlaying && _cabinGates == null)
				{
					_cabinGates = value;
				}
				else
				{
					_cabinGates = value;
				}
			}
		}

		public List<Cabin> FixCabins
		{
			get
			{
				return _fixCabins;
			}
			set
			{
				if (Application.isPlaying && _fixCabins == null)
				{
					_fixCabins = value;
				}
				else
				{
					_fixCabins = value;
				}
			}
		}

		private void Start()
		{
			SingletonBase<PlayerAirship>.Instance.Event.AddNotExistListener(1, CbAirshipSync);
		}

		private void OnDisable()
		{
			OnLoadCabinEnd = null;
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerAirship>.Instance.Event.RemoveExistListener(1, CbAirshipSync);
				DeleteCabinSelectFx();
			}
		}

		public void SetCabinParent(int slotID, Transform transform, bool worldPositionStays)
		{
			GetCabin(slotID).transform.SetParent(transform, worldPositionStays);
		}

		public Cabin GetCabin(int slotID)
		{
			Cabin value = null;
			if (!_cabinList.TryGetValue(slotID, out value))
			{
				Log.Error("_cabinList.ContainsKey = false. SlotID : " + slotID);
			}
			return value;
		}

		public CabinGate GetCabinGate(int slotID)
		{
			if (!CheckGateIndex(slotID))
			{
				return null;
			}
			return _cabinGates[slotID - 1];
		}

		public void OpenGate(int slotID)
		{
			if (CheckGateIndex(slotID))
			{
				_cabinGates[slotID - 1].Open();
			}
		}

		public void CloseGate(int slotID, Action callback = null)
		{
			if (CheckGateIndex(slotID))
			{
				_cabinGates[slotID - 1].Close(callback);
			}
		}

		public void EnableGate(int slotID)
		{
			if (CheckGateIndex(slotID))
			{
				_cabinGates[slotID - 1].Enable();
			}
		}

		public void DisableGate(int slotID)
		{
			if (CheckGateIndex(slotID))
			{
				_cabinGates[slotID - 1].Disable();
			}
		}

		public void RemoveCabin(int slotID)
		{
			if (!_cabinList.Remove(slotID))
			{
				Log.Warn("this slot {0} is no exist cabin", slotID);
			}
		}

		public void SetAnchor(int anchorID, Cabin cabin)
		{
			if (_anchors == null)
			{
				return;
			}
			if (anchorID - 1 >= _anchors.Count)
			{
				Log.Warn("anchorID-1 >= this._anchors.Count. anchorID " + anchorID);
				return;
			}
			cabin.transform.SetParent(_anchors[anchorID - 1], worldPositionStays: false);
			if (!_cabinList.ContainsKey(anchorID))
			{
				_cabinList.Add(anchorID, cabin);
			}
		}

		public int GetUnlookGabinGateCount()
		{
			int num = 0;
			for (int i = 0; i < CabinGates.Count; i++)
			{
				if (CabinGates[i].IsEnable)
				{
					num++;
				}
			}
			return num;
		}

		public void HideAllCabinGateMask()
		{
			for (int i = 0; i < CabinGates.Count; i++)
			{
				CabinGates[i].RevertCabinsLayerMask();
			}
		}

		public void LetRolesPlayAnim()
		{
			using (Dictionary<int, Cabin>.Enumerator enumerator = _cabinList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value != null)
					{
						enumerator.Current.Value.LetRolesPlayAnim();
					}
				}
			}
		}

		private bool CheckGateIndex(int slotID)
		{
			if (slotID - 1 >= _cabinGates.Count)
			{
				Log.Warn("slotID - 1 >= this._cabinGates.Count. ID " + slotID);
				return false;
			}
			if (slotID < 1)
			{
				Log.Warn("slotID < 1. ID " + slotID);
				return false;
			}
			return true;
		}

		public void CbUpgradeCabinObject(R_DesignCabinRow lastCabinRow, R_DesignCabinRow curCabinRow, CabinDataInfo cabinDataInfo)
		{
			bNeedChangeModelAfterUpgrade = false;
			if (lastCabinRow.IsAvailable() && curCabinRow.IsAvailable())
			{
				bNeedChangeModelAfterUpgrade = lastCabinRow.CabinModel != curCabinRow.CabinModel;
			}
			_slotID = cabinDataInfo.SlotID;
			_airShip.designCabinRow = curCabinRow;
			_lastCabinRow = lastCabinRow;
			_curCabinRow = curCabinRow;
			LevelUpEffect();
		}

		private void LevelUpEffect()
		{
			Cabin cabin = GetCabin(_slotID);
			CabinLevelUpEffect component = GetComponent<CabinLevelUpEffect>();
			if (component == null)
			{
				Log.Warn("effect == null");
				return;
			}
			InputBlocker.ForceDisableInput();
			MeshRenderer[] componentsInChildren = cabin.GetComponentsInChildren<MeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] materials = new Material[2]
				{
					componentsInChildren[i].material,
					component.material
				};
				componentsInChildren[i].materials = materials;
			}
			component.OnTweenEnd = CbChangeCabin;
			component.OnParticleEnd = CbLevelUpShowConfirmMsg;
			component.PlayLevelFx(cabin.transform);
		}

		private void CbChangeCabin()
		{
			Cabin cabin = GetCabin(_slotID);
			if (bNeedChangeModelAfterUpgrade)
			{
				cabin.ReleaseCabin();
				AddLoadingCabin(_airShip.designCabinRow.CabinModel, _slotID, CbChangeCabinResult);
				return;
			}
			MeshRenderer[] componentsInChildren = cabin.GetComponentsInChildren<MeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] materials = new Material[1] { componentsInChildren[i].material };
				componentsInChildren[i].materials = materials;
			}
			CbChangeCabinResult();
		}

		private void CbLevelUpShowConfirmMsg()
		{
			InputBlocker.ForceEnableInput();
			BR.GSceneMgr.ShowConfirmMsg(800055, CbHavingNewRecipeWhenCabinUpgrade, UnitSettingOption.TextFormatParam(_airShip.designCabinRow.CabinRank.ToString()));
		}

		private void CbHavingNewRecipeWhenCabinUpgrade(UnitSettingOption[] unitSettingOption)
		{
			if (CheckToShowRecipeMsg())
			{
				BR.GSceneMgr.ShowConfirmMsg(800094, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
			}
		}

		private bool CheckToShowRecipeMsg()
		{
			if (_curCabinRow.ProduceRecipe != 0)
			{
				return true;
			}
			int num = 0;
			int num2 = 0;
			using (Dictionary<int, CabinAdditionDataValue>.Enumerator enumerator = _curCabinRow.AdditionValueMap.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.AdditionType == 12)
					{
						num = _lastCabinRow.AdditionValueMap[enumerator.Current.Key].Values[1];
						num2 = enumerator.Current.Value.Values[1];
						if (num2 != num)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private void CbChangeCabinResult()
		{
			Cabin cabin = GetCabin(_slotID);
			cabin.transform.SetParent(AirshipRef.CabinLoopTween.transform, worldPositionStays: false);
			cabin.HideWall.SetGoActive(bActive: false);
			cabin.SetCabinSlotParent(_anchors[_slotID - 1]);
			AirshipRef.PanelCabinManageGoIn(cabin.CbLetCabinBackToAirship, cabin.CabinDataInfo);
			if (cabin.CabinDataInfo.CrewList.Count > 0)
			{
				List<int> list = new List<int>();
				list.Add(_slotID);
				LoadRoleToCabin(list);
			}
		}

		public void LoadCabinModel(ResType resType, string cabinModel, int slot)
		{
			GameObject clone = AirshipRef.MyResAgent.GetClone<GameObject>(resType, cabinModel);
			if (clone == null)
			{
				AddLoadingCabin(cabinModel, slot);
			}
			else
			{
				CabinToSlot(clone, slot);
			}
		}

		public void CabinToSlot(GameObject obj, int slot)
		{
			if (!(obj == null))
			{
				obj.SetGoActive(bActive: true);
				Cabin component = obj.GetComponent<Cabin>();
				component.AirshipRef = AirshipRef;
				component.CabinDataInfo = SingletonBase<PlayerAirship>.Instance.CabinList[slot];
				SetAnchor(slot, component);
			}
		}

		private void AddLoadingCabin(string cabinModel, int slot, Action cbOnLoadCabinEnd = null)
		{
			OnLoadCabinEnd = cbOnLoadCabinEnd;
			if (!AirshipRef.MyResAgent.HasObject(ResType.Item, cabinModel))
			{
				AirshipRef.MyResAgent.AddCommand(ResType.Item, cabinModel, new ItemResCmd(string.Format("{0}/{0}", cabinModel)));
				AirshipRef.MyResAgent.ResetProgress();
				AirshipRef.MyResAgent.ExecuteAllCmd(0f);
			}
			Timing.RunCoroutine(WaitLoadingCabin(slot));
		}

		private IEnumerator<float> WaitLoadingCabin(int slot)
		{
			AirshipRef.ShowLoading();
			float timer = 0f;
			while (AirshipRef.MyResAgent.IsAgentExecuting)
			{
				timer += Time.deltaTime;
				if (timer > 20f)
				{
					Log.Warn("WaitLoadingCabin out of time.");
					AirshipRef.CloseLoading();
					BR.GSceneMgr.ShowConfirmMsg(3, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			GameObject obj = AirshipRef.MyResAgent.GetClone<GameObject>(ResType.Item, AirshipRef.designCabinRow.CabinModel);
			CabinToSlot(obj, slot);
			AirshipRef.CloseLoading();
			if (OnLoadCabinEnd != null)
			{
				OnLoadCabinEnd();
				OnLoadCabinEnd = null;
			}
		}

		public void CheckRolesInCabin()
		{
			List<string> list = null;
			using (Dictionary<int, Cabin>.Enumerator enumerator = _cabinList.GetEnumerator())
			{
				Cabin cabin = null;
				while (enumerator.MoveNext())
				{
					cabin = enumerator.Current.Value;
					list = cabin.GetNewRoleData();
					if (list != null && list.Count > 0)
					{
						OnClickRoleToCabin(cabin.CabinDataInfo, list);
					}
					else
					{
						cabin.ClearUnUsedCharacter();
					}
				}
			}
		}

		public void OnClickRoleToCabin(CabinDataInfo cabinDataInfo, List<string> roleUids)
		{
			using (Dictionary<int, Cabin>.Enumerator enumerator = _cabinList.GetEnumerator())
			{
				Cabin cabin = null;
				while (enumerator.MoveNext())
				{
					cabin = enumerator.Current.Value;
					if (cabin.CabinDataInfo.SlotID != cabinDataInfo.SlotID)
					{
						cabin.RemoveCharacter(roleUids);
					}
				}
			}
			RemoveAllRolesInCabin(cabinDataInfo.SlotID);
			if (cabinDataInfo.CrewList.Count > 0)
			{
				List<int> list = new List<int>();
				list.Add(cabinDataInfo.SlotID);
				LoadRoleToCabin(list);
			}
		}

		public void LoadRoleToCabin(List<int> havingRoleCabins, MonoBehaviour monoBehaviour = null)
		{
			CabinDataInfo cabinDataInfo = null;
			RoleData roleData = null;
			List<RoleData> list = new List<RoleData>();
			List<int> list2 = new List<int>();
			List<string> list3 = new List<string>();
			bool flag = false;
			for (int i = 0; i < havingRoleCabins.Count; i++)
			{
				cabinDataInfo = SingletonBase<PlayerAirship>.Instance.CabinList[havingRoleCabins[i]];
				list3.Clear();
				Cabin cabin = GetCabin(cabinDataInfo.SlotID);
				using (Dictionary<string, bool>.Enumerator enumerator = cabinDataInfo.CrewList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (list3.Count < cabin.AnimControllersCount)
						{
							list3.Add(enumerator.Current.Key);
						}
					}
				}
				for (int j = 0; j < list3.Count; j++)
				{
					if (cabin.EnableAddRole())
					{
						roleData = SingletonBase<PlayerRole>.Instance.GetRole(list3[j]);
						list.Add(roleData);
						list2.Add(havingRoleCabins[i]);
						CharResCmd cmd = new CharResCmd(roleData.BattleModel, roleData.BattleAct, string.Empty);
						_airShip.MyResAgent.AddCommand(ResType.Char, roleData.BattleModel, cmd);
						flag = true;
					}
				}
			}
			if (list.Count > 0)
			{
				if (flag)
				{
					_airShip.MyResAgent.ResetProgress();
					_airShip.MyResAgent.ExecuteAllCmd(0f);
				}
				Timing.RunCoroutine(WaitRoleLoadingFinished(list, list2));
			}
		}

		private IEnumerator<float> WaitRoleLoadingFinished(List<RoleData> roles, List<int> slots)
		{
			AirshipRef.ShowLoading();
			float timer = 0f;
			while (_airShip.MyResAgent.IsAgentExecuting)
			{
				timer += Time.deltaTime;
				if (timer > 20f)
				{
					Log.Warn("WaitRoleLoadingFinished out of time.");
					AirshipRef.CloseLoading();
					yield break;
				}
				yield return Timing.WaitForOneFrame;
			}
			for (int i = 0; i < roles.Count; i++)
			{
				GameObject roleObj = _airShip.MyResAgent.GetClone<GameObject>(ResType.Char, roles[i].BattleModel);
				ProcessRoleModel(roleObj.transform, keepWeapon: false);
				Cabin cabin = GetCabin(slots[i]);
				cabin.SetNewCharacter(roleObj, roles[i]);
			}
			AirshipRef.CloseLoading();
		}

		public void ProcessRoleModel(Transform roleTransf, bool keepWeapon)
		{
			string[] array = roleTransf.name.Split(","[0]);
			if (array.Length == 0)
			{
				Log.Warn("name format not match. Name : " + roleTransf.name);
				roleTransf.SetChildLayer(10);
				return;
			}
			string arg = array[0].Replace("Char(", string.Empty);
			Transform transform = roleTransf.Find($"{arg}_face");
			if (transform != null)
			{
				transform.gameObject.layer = 10;
			}
			transform = null;
			transform = roleTransf.Find($"{arg}_body");
			if (transform != null)
			{
				transform.gameObject.layer = 10;
			}
			transform = null;
			transform = roleTransf.Find($"{arg}_wep01");
			if (transform == null)
			{
				transform = roleTransf.Find($"{arg}_wep");
			}
			if (transform != null)
			{
				if (keepWeapon)
				{
					transform.gameObject.layer = 10;
				}
				else
				{
					transform.gameObject.SetGoActive(bActive: false);
				}
			}
			transform = null;
			transform = roleTransf.Find("shadow");
			if (transform != null)
			{
				ShadowObject component = transform.GetComponent<ShadowObject>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}

		public void OnClickDisbandCabinRole(CabinDataInfo cabinDataInfo)
		{
			_slotID = cabinDataInfo.SlotID;
			RemoveAllRolesInCabin(_slotID);
		}

		public void RemoveAllRolesInCabin(int slotID)
		{
			Cabin cabin = GetCabin(slotID);
			if (cabin != null)
			{
				cabin.ClearAllCharacter();
			}
		}

		private void RemoveUnUsedRoleInCabin(int slotID)
		{
			Cabin cabin = GetCabin(slotID);
			if (cabin != null)
			{
				cabin.ClearUnUsedCharacter();
			}
		}

		public void LockCabinSelectFX(bool onLock)
		{
			_lockCabinSelectFX = onLock;
		}

		public void CabinSelectFX(Transform tra, AirshipCabinPointFxCtrl.Info fxShowType, bool Show, float offsetX = 0f)
		{
			if (_airshipCabinPointfx == null)
			{
				_airshipCabinPointfx = _airShip.MyResAgent.GetClone<GameObject>(ResType.Item, "obj202_01");
				_airshipCabinPointfx.SetGoActive(bActive: true);
				airshipCabinPointFxCtrl = _airshipCabinPointfx.GetComponent<AirshipCabinPointFxCtrl>();
			}
			airshipCabinPointFxCtrl.FxShow = fxShowType;
			if (Show)
			{
				if (!_lockCabinSelectFX)
				{
					airshipCabinPointFxCtrl.Show(tra, offsetX);
				}
			}
			else
			{
				airshipCabinPointFxCtrl.Hide();
			}
		}

		private void SetCabinSelectFxPos(GameObject obj, Vector3 pos)
		{
			obj.transform.position = pos;
		}

		private void DeleteCabinSelectFx()
		{
			UnityEngine.Object.Destroy(_airshipCabinPointfx);
		}

		private void CbAirshipSync(AirshipEvent e)
		{
			Dictionary<int, CabinDataInfo> cabinList = SingletonBase<PlayerAirship>.Instance.CabinList;
			using (Dictionary<int, Cabin>.Enumerator enumerator = _cabinList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Cabin value = enumerator.Current.Value;
					if (value != null)
					{
						CabinDataInfo value2 = null;
						if (cabinList.TryGetValue(enumerator.Current.Key, out value2))
						{
							value.CabinDataInfo = value2;
						}
					}
				}
			}
		}
	}
}

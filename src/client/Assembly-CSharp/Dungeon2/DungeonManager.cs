using System;
using System.Collections.Generic;
using Game.Avg;
using Game.Core.Common;
using Game.Core.Event;
using Game.Design;
using Game.Gui.Component.Common.FloatingText;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Res;
using Game.Res.Audio;
using MovementEffects;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonManager : SingletonBase<DungeonManager>
	{
		private static EventDispatcher<DungeonEvent> _dispatcher = new EventDispatcher<DungeonEvent>();

		private AudioRes _bgm;

		private InteractCtrler _interactCtrl;

		private ResHolder _resHolder;

		private DungeonPanelCtrl _panelCtrl;

		private RoleCtrler _roleCtrl;

		private MapCtrler _mapCtrler;

		private InputCtrler _inputCtrler;

		private BreakBoxCtrler _breakCtrler;

		private AvgPlayerCtrl _avgCtrler;

		private IDungeonUnit _interactTarget;

		public int WorldSize { get; set; }

		public FloorData FloorData { get; private set; }

		public InteractCollector InteractCollector { get; private set; }

		public DungeonCameraCtrl CameraCtrl { get; set; }

		public MapCtrler MapCtrl => _mapCtrler;

		public AvgPlayerCtrl AvgCtrl => _avgCtrler;

		public static void Dispatch(int type, DungeonEvent evt = null)
		{
			if (evt == null)
			{
				evt = DungeonEvent.Empty;
			}
			_dispatcher.Dispatch(type, evt);
		}

		public static void AddListener(int type, Action<DungeonEvent> cb)
		{
			_dispatcher.AddNotExistListener(type, cb);
		}

		public static void RemoveListener(int type, Action<DungeonEvent> cb)
		{
			_dispatcher.RemoveExistListener(type, cb);
		}

		public void SetFloorData(FloorData floorData)
		{
			FloorData = floorData;
			InteractCollector = new InteractCollector(floorData);
		}

		public void ClearFloorData()
		{
			FloorData = null;
			InteractCollector = null;
		}

		private void Awake()
		{
			_dispatcher = new EventDispatcher<DungeonEvent>();
			_roleCtrl = new RoleCtrler();
			_mapCtrler = new MapCtrler();
			_interactCtrl = new InteractCtrler();
			_panelCtrl = new DungeonPanelCtrl();
			_inputCtrler = new InputCtrler();
			_breakCtrler = new BreakBoxCtrler();
			_avgCtrler = new GameObject("DungeonAvgCtrl").AddComponent<AvgPlayerCtrl>();
			_avgCtrler.CBAvgFinish = CB_AvgPlayComplete;
			_avgCtrler.transform.parent = base.transform;
		}

		private void Update()
		{
			if (!SingletonBase<PlayerBattle>.Instance.IsInBattle)
			{
				if (_roleCtrl != null)
				{
					_roleCtrl.OnUpdate();
				}
				if (IsCaptainCanInteractWithTarget())
				{
					PlayerInteractTarget();
				}
			}
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				DebugTool.Log("Destroy Dungeon Manager......");
				_interactTarget = null;
				CameraCtrl = null;
				_bgm = null;
				ClearFloorData();
				ReleaseRsources();
				ReleaseMap();
				ReleaseRole();
				ReleaseInteract();
				ReleasePanel();
				ReleaseInput();
				ReleaseAvg();
			}
		}

		public void LockInput(string key)
		{
			if (_inputCtrler != null)
			{
				_inputCtrler.Add(key);
			}
		}

		public void UnlockInput(string key)
		{
			if (_inputCtrler != null)
			{
				_inputCtrler.Remove(key);
			}
		}

		public bool IsInputEnable()
		{
			if (_inputCtrler != null && !_inputCtrler.HasAnyKey())
			{
				return true;
			}
			return false;
		}

		public void UpdateSelectedUnit(Vector3 pos)
		{
			IDungeonUnit dungeonUnit = _roleCtrl.GetEnemyDoll(pos);
			if (dungeonUnit == null || !dungeonUnit.IsActive())
			{
				dungeonUnit = _interactCtrl.GetAnyInteract(pos);
			}
			if (dungeonUnit != null && dungeonUnit.IsUnlock())
			{
				_interactTarget = dungeonUnit;
				DebugTool.Log("!!!!Interact target:{0}  pos:{1}", _interactTarget.GetName(), _interactTarget.GetPosition());
			}
			else
			{
				if (dungeonUnit != null)
				{
					Debug.Log($"=== select interact lock:{dungeonUnit.GetName()}  pos:{dungeonUnit.GetPosition()} unlock:{dungeonUnit.IsUnlock()} ===");
				}
				_interactTarget = null;
			}
		}

		public bool IsCaptainCanInteractWithTarget()
		{
			if (_interactTarget == null)
			{
				return false;
			}
			if (!SingletonBase<DungeonManager>.Instance.IsInputEnable())
			{
				return false;
			}
			IInteractively captain = _roleCtrl.GetCaptain();
			return CheckInteractValid(captain, _interactTarget);
		}

		public void PlayerInteractTarget()
		{
			_roleCtrl.StopMoveMember();
			if (_interactTarget != null)
			{
				InteractType interactedType = _interactTarget.GetInteractedType();
				CaptainLookAt(_interactTarget.GetPosition());
				if (interactedType == InteractType.Attack)
				{
					PlayerAttack();
				}
				else
				{
					PlayerInteract(_interactTarget);
				}
				_interactTarget = null;
			}
		}

		public bool HaveSelectTarget()
		{
			return _interactTarget != null;
		}

		public void ReleaseInput()
		{
			if (_inputCtrler != null)
			{
				_inputCtrler.Release();
				_inputCtrler = null;
			}
		}

		public void LockAndReleaseInput(string lockKey, float releaseSec = 2f)
		{
			LockInput(lockKey);
			Timing.RunCoroutine(InputLockRelease(lockKey, releaseSec));
		}

		private IEnumerator<float> InputLockRelease(string lockKey, float releaseSec)
		{
			yield return Timing.WaitForSeconds(releaseSec);
			UnlockInput(lockKey);
		}

		public void ResetInteractTarget()
		{
			_interactTarget = null;
		}

		public void InitMap()
		{
			_mapCtrler.Init(WorldSize);
		}

		public void SetRoom(int spaceId, GameObject room)
		{
			_mapCtrler.SetRoom(spaceId, room);
		}

		public GameObject GetRoom(int spaceId)
		{
			return _mapCtrler.GetRoom(spaceId);
		}

		public List<Vector3> FindPath(Vector3 start, Vector3 target, int bodySize)
		{
			return _mapCtrler.FindPath(start, target, bodySize);
		}

		public Vector3 GetRoundValidPos(Vector3 target)
		{
			return _mapCtrler.GetRoundValidPos(target);
		}

		public void SetMovable(Vector3 nodePos, bool movable)
		{
			_mapCtrler.SetMovable(nodePos, movable);
		}

		public bool IsMovable(Vector3 pos)
		{
			return _mapCtrler.IsMovable(pos);
		}

		private void ReleaseMap()
		{
			if (_mapCtrler != null)
			{
				_mapCtrler.Release();
				_mapCtrler = null;
			}
		}

		public IGridNode GetMapGrid(int x, int y)
		{
			return _mapCtrler.GetNode(x, y);
		}

		public IDungeonUnit GetEnemyDoll(int x, int y)
		{
			return _roleCtrl.GetEnemyDoll(new Vector3(x, 0f, y));
		}

		public IDungeonUnit GetEnemyDoll(string uid)
		{
			return _roleCtrl.GetEnemyDoll(uid);
		}

		public IDollContainer[] GetEnemyDolls()
		{
			return _roleCtrl.GetTeam(1);
		}

		public int GetDollOrder(int teamType, string uid)
		{
			return _roleCtrl.GetDollOrder(teamType, uid);
		}

		public int GetTeamCount(int teamType)
		{
			return _roleCtrl.GetTeamCount(teamType);
		}

		public int GetEnemyTotalCount()
		{
			return _roleCtrl.GetTotalEnemyCountWithoutHideCase();
		}

		public int AddEnemyKilledCount()
		{
			return _roleCtrl.killedEnemyCount++;
		}

		public int GetEnemyKilledCount()
		{
			return _roleCtrl.killedEnemyCount;
		}

		public int ResetEnemyKilledCount()
		{
			return _roleCtrl.ReCountKilledEnemyCount();
		}

		public void InitTeam(int count)
		{
			_roleCtrl.InitTeam(count);
		}

		public void InitEnemy(int count)
		{
			_roleCtrl.InitEnemy(count);
		}

		public void SetDollPosition(int team, int order, Vector3 pos)
		{
			IDungeonDoll doll = _roleCtrl.GetDoll(team, order);
			doll.SetPosition(pos);
		}

		public void SetDollForward(int team, int order, Vector3 forward)
		{
			IDungeonDoll doll = _roleCtrl.GetDoll(team, order);
			doll.SetForward(forward);
		}

		public void SetMemberDoll(int order, IDungeonDoll doll)
		{
			_roleCtrl.SetMemberDoll(order, doll);
		}

		public IDungeonUnit GetMemberDoll(int order)
		{
			return _roleCtrl.GetMemberDoll(order);
		}

		public void SetEnemyDoll(int order, int sid, DungeonDoll doll)
		{
			_roleCtrl.SetEnemyDoll(order, sid, doll);
		}

		public void SetDollShow(int teamType, string uid, bool show)
		{
			int dollOrder = GetDollOrder(teamType, uid);
			_roleCtrl.GetDoll(teamType, dollOrder)?.Active(show);
		}

		public bool MovePlayer(Vector3 target)
		{
			if (_roleCtrl.playerMoveTargetPos != target)
			{
				List<Vector3> list = _mapCtrler.FindPath(_roleCtrl.GetCaptainPos(), target);
				_roleCtrl.MoveMember(list);
				if (list.Count > 0)
				{
					return true;
				}
			}
			return false;
		}

		public void PlayerInteract(IDungeonUnit target)
		{
			IDungeonUnit captain = _roleCtrl.GetCaptain();
			PlayerInteract(captain, target);
		}

		public void PlayerInteract(IDungeonUnit src, IDungeonUnit target)
		{
			_roleCtrl.Interact(0);
			_interactCtrl.Interact(src, target.GetUnitType(), target.GetUId());
		}

		public void PlayerAttack()
		{
			_roleCtrl.Attack(0);
			List<int> list = AttackRole(0, 0, 1);
			if (list.Count > 0)
			{
				_roleCtrl.EnemyInjured(list);
			}
			List<string> list2 = CollectInteract(6);
			if (list2.Count > 0)
			{
				IDungeonUnit captain = _roleCtrl.GetCaptain();
				_interactCtrl.Interact(captain, 6, list2);
			}
		}

		public void EnemyInjured(List<int> orders)
		{
			_roleCtrl.EnemyInjured(orders);
		}

		public void EnemyAttack(int order)
		{
			_roleCtrl.Attack(1, order);
			_roleCtrl.GetCaptain().Hurt();
		}

		public void RemoveRole(int teamType, string uid)
		{
			_roleCtrl.RemoveRole(teamType, uid);
			ResetEnemyKilledCount();
			UpdatePanelUI();
		}

		private List<int> AttackRole(int attackTeam, int attackOrder, int attackeeTeam)
		{
			List<int> list = new List<int>();
			IDungeonDoll doll = _roleCtrl.GetDoll(attackTeam, attackOrder);
			for (int i = 0; i < _roleCtrl.GetTeamCount(attackeeTeam); i++)
			{
				IDungeonDoll doll2 = _roleCtrl.GetDoll(attackeeTeam, i);
				if (doll2 != null)
				{
					bool flag = _mapCtrler.CheckLineOfSightPass(doll.GetPosition(), doll2.GetPosition());
					bool flag2 = _roleCtrl.CheckInteractValid(doll, doll2);
					DebugTool.Log("*** player attack: enemy order:{0} name:{1} los pass:{2} in atk range:{3}  pos:{4}", i, doll2.GetName(), flag, flag2, doll2.GetPosition());
					if (flag && flag2)
					{
						list.Add(i);
					}
				}
			}
			return list;
		}

		public bool CheckLineOfSightPass(Vector3 vStart, Vector3 vEnd)
		{
			return _mapCtrler.CheckLineOfSightPass(vStart, vEnd);
		}

		public Vector3 GetCaptainPos()
		{
			return _roleCtrl.GetCaptainPos();
		}

		public IDungeonDoll GetCaptain()
		{
			return _roleCtrl.GetCaptain();
		}

		public void CaptainLookAt(Vector3 target)
		{
			IDungeonDoll memberDoll = _roleCtrl.GetMemberDoll(0);
			if (memberDoll == null)
			{
				DebugTool.LogError("Captain is null.............");
			}
			else
			{
				memberDoll.LookAt(target);
			}
		}

		private void ReleaseRole()
		{
			if (_roleCtrl != null)
			{
				_roleCtrl.Release();
				_roleCtrl = null;
			}
		}

		public void RecordEnemyPos(string uid, Vector3 bornPos, Vector3 pos)
		{
			if (_roleCtrl != null)
			{
				_roleCtrl.RecordEnemyPos(uid, bornPos, pos);
			}
		}

		public Vector3 GetEnemyLastPos(string uid, Vector3 defaultValue)
		{
			Vector3 result = defaultValue;
			if (_roleCtrl != null)
			{
				result = _roleCtrl.GetEnemyLastPos(uid, defaultValue);
			}
			return result;
		}

		public void ReadLastEnemyPos()
		{
			if (_roleCtrl != null)
			{
				_roleCtrl.ReadLastEnemyPos();
			}
		}

		public void ClearEnemyPosRecord()
		{
			if (_roleCtrl != null)
			{
				_roleCtrl.ClearEnemyPosRecord();
			}
		}

		public void StopMoveMember()
		{
			if (_roleCtrl != null)
			{
				_roleCtrl.StopMoveMember();
			}
		}

		public void AddInteract(int unitType, string uid, DungeonInteract interact, bool addCollectionIcon = true)
		{
			_interactCtrl.AddInteract(unitType, interact);
			if (addCollectionIcon)
			{
				_panelCtrl.AddCollection(interact);
			}
		}

		public DungeonInteract GetAnyInteract(string uid)
		{
			return _interactCtrl.GetAnyInteract(uid);
		}

		public Dictionary<int, Dictionary<string, DungeonInteract>> GetInteractMap()
		{
			return _interactCtrl.GetInteractMap();
		}

		public void UnlockInteract(int unitType, string uid)
		{
			_panelCtrl.EnableCollection(uid);
		}

		public void LockInteract(int unitType, string uid)
		{
			_panelCtrl.DisableCollection(uid);
		}

		public void SetInteractLock(int unitType, string uid, bool isLock)
		{
			if (isLock)
			{
				SingletonBase<DungeonManager>.Instance.LockInteract(unitType, uid);
			}
			else
			{
				SingletonBase<DungeonManager>.Instance.UnlockInteract(unitType, uid);
			}
		}

		public void UpdateInteract(int unitType, string uid, bool status, bool isLock)
		{
			DebugTool.Log("UpdateInteract unittype:{0}, uid:{1}, status:{2} isLock:{3}", unitType, uid, status, isLock);
			_interactCtrl.UpdateInteract(unitType, uid, status, isLock);
			SetInteractLock(unitType, uid, isLock);
		}

		public bool CheckInteractValid(IInteractively src, IDungeonUnit target)
		{
			return _roleCtrl.CheckInteractValid(src, _interactTarget);
		}

		private List<string> CollectInteract(int kind)
		{
			List<string> list = new List<string>();
			IDungeonDoll captain = _roleCtrl.GetCaptain();
			IEnumerable<string> interactUIds = _interactCtrl.GetInteractUIds(kind);
			if (interactUIds != null)
			{
				IEnumerator<string> enumerator = interactUIds.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					DungeonInteract interact = _interactCtrl.GetInteract(kind, current);
					if (_roleCtrl.CheckInteractValid(captain, interact) && interact.IsUnlock())
					{
						list.Add(current);
					}
				}
			}
			return list;
		}

		public void ReleaseInteract()
		{
			if (_interactCtrl != null)
			{
				_interactCtrl.Release();
				_interactCtrl = null;
			}
		}

		public bool CheckMainPanelExist()
		{
			return _panelCtrl != null && _panelCtrl.CheckMainPanelExist();
		}

		public void SetData()
		{
			_panelCtrl.SetData();
		}

		public void ShowSettingPanel(bool show)
		{
			_panelCtrl.ShowSettingPanel(show);
		}

		public void UpdatePanelUI()
		{
			_panelCtrl.UpdateMainPanelUI();
		}

		public void AddInstantLog(DungeonMessageLog log)
		{
			_panelCtrl.AddInstantLog(log);
		}

		public void ShowAllPanel()
		{
			_panelCtrl.ShowAllPanel();
		}

		public void HideAllPanel()
		{
			_panelCtrl.HideAllPanel();
		}

		public void GetCompeletePanel()
		{
			_panelCtrl.GetCompeletePanel();
		}

		public void ShowFTMessage(FTData ft)
		{
			_panelCtrl.ShowFTMessage(ft);
		}

		public void OnInteractStartFx(DungeonInteract interact, BreakBoxRequest request)
		{
			_breakCtrler.OnInteractStartFx(interact, request);
		}

		public void OnInteractAnimeFinish(BreakBoxRequest request)
		{
			_breakCtrler.OnInteractAnimeFinish(request);
		}

		public void StartBgm()
		{
			if (_bgm != null)
			{
				_bgm.PlayCtrl.Play();
				return;
			}
			int sectionId = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.SectionId;
			R_DesignDgnSectionRow row = RTDesignUtil.DungeonSectionForm.GetRow(sectionId);
			if (row.Music != string.Empty)
			{
				_bgm = GetResObject<AudioRes>(ResType.Audio, row.Music);
				if (_bgm != null)
				{
					_bgm.PlayCtrl.Play();
					return;
				}
			}
			SingletonBase<AudioManager>.Instance.Stop(Game.Res.Audio.AudioType.Bgm, 0f);
		}

		public void PlayAvg(AvgPlayCmd cmd)
		{
			if (_avgCtrler != null)
			{
				_avgCtrler.Play(cmd);
			}
		}

		private void CB_AvgPlayComplete()
		{
			if (_avgCtrler != null)
			{
				_avgCtrler.Close();
			}
		}

		private void ReleaseAvg()
		{
			if (_avgCtrler != null)
			{
				UnityEngine.Object.Destroy(_avgCtrler);
				_avgCtrler = null;
			}
		}

		private void ReleasePanel()
		{
			if (_panelCtrl != null)
			{
				_panelCtrl.Release();
				_panelCtrl = null;
			}
		}

		public GameObject GetResource(ResType resType, string keyName)
		{
			if (_resHolder == null)
			{
				return null;
			}
			return _resHolder.GetResource(resType, keyName);
		}

		public T GetResObject<T>(ResType type, string name) where T : UnityEngine.Object
		{
			return _resHolder.GetObject<T>(type, name);
		}

		public void LoadStageResources(Action<float> onProgressupdate, Action onFinish)
		{
			if (_resHolder == null)
			{
				_resHolder = new ResHolder();
				_resHolder.OnLoadFinish = onFinish;
				_resHolder.OnLoadResourceProgressUpdated = onProgressupdate;
			}
			_resHolder.Load();
		}

		private void ReleaseRsources()
		{
			if (_resHolder != null)
			{
				_resHolder.Release();
				_resHolder = null;
			}
		}
	}
}

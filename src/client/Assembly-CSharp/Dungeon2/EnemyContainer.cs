using System.Collections.Generic;
using Game.Common.StatusFx;
using Game.Core.Common;
using Game.Player.Dungeon;
using Game.Res;
using Game.Res.Audio;
using MovementEffects;
using UnityEngine;

namespace Dungeon2
{
	public class EnemyContainer : IDollContainer
	{
		private const float RETUNR_BORN_POS_TIME = 5f;

		private const float MOB_MOVE_SPEED = 1.6666666f;

		private const float ATTACK_TRIGGER_TIME = 0.9f;

		private const float ATTACK_CONFUSE_TRIGGER_TIME = 3f;

		private const float ATTACK_CONFUSE_RESET_TIME = 3f;

		private const float ATTACK_NEXT_STATUS_TIME = 3.5f;

		private const float RETURN_BORN_NEXT_STATUS_TIME = 0.5f;

		private const float WANDER_NEXT_STATUS_TIME = 3f;

		private const float GETAWAY_NEXT_STATUS_TIME = 0.75f;

		private const int FX_MAD = 177;

		private const int FX_CONFUSE = 180;

		private const int FX_ALERT = 176;

		private const int FX_SLEEP = 181;

		private const int FX_SCARE = 178;

		private DungeonDoll _doll;

		private AudioRes _attackSFX;

		private MobAIType _aiType;

		private MobActStatus _nowStatus;

		private MobActStatus _lastStatus;

		private InteractRangeSetting _attackSetting;

		private InteractRangeSetting _alertSetting;

		private float _canDoNowStatusActTime;

		private float _lastFindTargetTime;

		private bool _hasDoneStatusAct;

		private bool _isInAttackRange;

		private bool _isInAlertRange;

		private bool _isSight;

		private bool _hasEverChase;

		private IDungeonDoll _target;

		private EnemyMoveHandler _moveHandler;

		public int Order { get; private set; }

		public MobAIType AIType
		{
			get
			{
				return _aiType;
			}
			set
			{
				_aiType = value;
			}
		}

		public MobActStatus NowStatus
		{
			get
			{
				return _nowStatus;
			}
			set
			{
				if (_nowStatus != value || IsForceSetStatus(value))
				{
					_hasDoneStatusAct = false;
					BeforeUpdateStatus(_nowStatus);
					_lastStatus = _nowStatus;
					_nowStatus = value;
					AfterUpdateStatus(_nowStatus);
				}
			}
		}

		private bool IsAsleep => NowStatus == MobActStatus.Asleep;

		public EnemyContainer(int order, EnemyMoveHandler moveHandler)
		{
			Order = order;
			_moveHandler = moveHandler;
			_moveHandler.Init(this);
			_moveHandler.SetMoveSpeed(1.6666666f);
		}

		public void Init()
		{
			if (_attackSFX == null)
			{
				_attackSFX = SingletonBase<DungeonManager>.Instance.GetResObject<AudioRes>(ResType.Audio, "se/other_7007.ogg");
			}
		}

		public void SetDoll(IDungeonDoll doll)
		{
			if (doll != null)
			{
				_doll = (DungeonDoll)doll;
				_attackSetting = doll.GetInteractRangeSetting(InteractType.Attack);
				_alertSetting = doll.GetInteractRangeSetting(InteractType.Alert);
			}
			else
			{
				_doll = null;
			}
		}

		public IDungeonDoll GetDoll()
		{
			return _doll;
		}

		public void Release()
		{
			_doll = null;
			_moveHandler.Release();
			_moveHandler = null;
		}

		public void OnUpdate()
		{
			if (!SingletonBase<PlayerDungeon>.Instance.IsMobMove || SingletonBase<DungeonManager>.Instance.AvgCtrl.IsPlaying || _doll == null || !_doll.IsActive())
			{
				return;
			}
			SingletonBase<DungeonManager>.Instance.RecordEnemyPos(_doll.GetUId(), _doll.GetBornPosition(), _doll.GetPosition());
			if (Time.time > _canDoNowStatusActTime)
			{
				if (NowStatus != MobActStatus.ReturnBorn && NowStatus != MobActStatus.AttackConfuse)
				{
					UpdateStatusAct();
				}
				if (!_hasDoneStatusAct)
				{
					DoOnceStatusAct();
				}
			}
			if (_hasDoneStatusAct)
			{
				DoContinueStatusAct();
			}
		}

		public void StartMove(List<Vector3> positionNodes)
		{
			_moveHandler.StartMove(positionNodes);
		}

		public void StopMove()
		{
			_moveHandler.StopMove();
		}

		public void Attack()
		{
			if (!(_doll == null))
			{
				if (_attackSFX != null)
				{
					_attackSFX.PlayCtrl.Play();
				}
				_doll.Attack();
			}
		}

		public void Hurt()
		{
			if (!(_doll == null))
			{
				_doll.Hurt();
				Timing.RunCoroutine(AttackCunfuseCoroutine());
			}
		}

		public void Interact()
		{
			if (!(_doll == null))
			{
				_doll.Interact();
			}
		}

		private bool IsForceSetStatus(MobActStatus status)
		{
			switch (status)
			{
			case MobActStatus.Wander:
			case MobActStatus.GetAway:
				return true;
			default:
				return false;
			}
		}

		private void UpdateNowStatus(bool inAlertRange, bool inAttackRange, bool isSight)
		{
			MobActStatus nowStatus = NowStatus;
			if (nowStatus == MobActStatus.Chase)
			{
				object target;
				if (inAlertRange || inAttackRange)
				{
					IDungeonDoll captain = SingletonBase<DungeonManager>.Instance.GetCaptain();
					target = captain;
				}
				else
				{
					target = null;
				}
				_target = (IDungeonDoll)target;
			}
			else
			{
				object target2;
				if (isSight && (inAlertRange || inAttackRange))
				{
					IDungeonDoll captain = SingletonBase<DungeonManager>.Instance.GetCaptain();
					target2 = captain;
				}
				else
				{
					target2 = null;
				}
				_target = (IDungeonDoll)target2;
			}
			if (_target != null)
			{
				_lastFindTargetTime = Time.time;
			}
			switch (AIType)
			{
			case MobAIType.Normal:
				if (inAttackRange)
				{
					NowStatus = MobActStatus.Attack;
				}
				else if (inAlertRange && isSight)
				{
					NowStatus = MobActStatus.Chase;
				}
				else if (_hasEverChase)
				{
					if (Time.time - _lastFindTargetTime > 5f)
					{
						NowStatus = MobActStatus.ReturnBorn;
					}
					else if (_target == null)
					{
						NowStatus = MobActStatus.Confuse;
					}
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Wander;
				}
				break;
			case MobAIType.Defense:
				if (inAttackRange)
				{
					NowStatus = MobActStatus.Attack;
				}
				else if (inAlertRange)
				{
					NowStatus = MobActStatus.Threaten;
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Wander;
				}
				break;
			case MobAIType.Cowardice:
				if (inAttackRange || inAlertRange)
				{
					NowStatus = MobActStatus.GetAway;
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Wander;
				}
				break;
			case MobAIType.Wandering:
				if (inAttackRange || inAlertRange)
				{
					NowStatus = MobActStatus.Wander;
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Wander;
				}
				break;
			case MobAIType.Alert:
				if (inAttackRange)
				{
					NowStatus = MobActStatus.Attack;
				}
				else if (inAlertRange && isSight)
				{
					NowStatus = MobActStatus.Chase;
				}
				else if (_hasEverChase)
				{
					if (Time.time - _lastFindTargetTime > 5f)
					{
						NowStatus = MobActStatus.ReturnBorn;
					}
					else if (_target == null)
					{
						NowStatus = MobActStatus.Confuse;
					}
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Stay;
				}
				break;
			case MobAIType.Guard:
				if (inAttackRange)
				{
					NowStatus = MobActStatus.Attack;
				}
				else if (inAlertRange)
				{
					NowStatus = MobActStatus.Threaten;
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Stay;
				}
				break;
			case MobAIType.Scared:
				if (inAttackRange || inAlertRange)
				{
					NowStatus = MobActStatus.GetAway;
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Stay;
				}
				break;
			default:
				if (inAttackRange || inAlertRange)
				{
					NowStatus = MobActStatus.Stay;
				}
				else if (!IsAsleep)
				{
					NowStatus = MobActStatus.Stay;
				}
				break;
			}
		}

		private void BeforeUpdateStatus(MobActStatus status)
		{
			switch (status)
			{
			case MobActStatus.Attack:
				if (_doll != null)
				{
					_doll.Idle();
				}
				break;
			case MobActStatus.Wander:
			case MobActStatus.Chase:
			case MobActStatus.GetAway:
			case MobActStatus.ReturnBorn:
				StopMove();
				break;
			case MobActStatus.Threaten:
				break;
			}
		}

		private void AfterUpdateStatus(MobActStatus status)
		{
			if (_lastStatus != status)
			{
				ResetNowStatusFx();
			}
			switch (status)
			{
			case MobActStatus.Attack:
				_canDoNowStatusActTime = Time.time + 3.5f;
				break;
			case MobActStatus.ReturnBorn:
				if (_doll != null)
				{
					List<Vector3> positionNodes = SingletonBase<DungeonManager>.Instance.FindPath(_doll.GetPosition(), _doll.GetBornPosition(), _doll.GetSize());
					StartMove(positionNodes);
				}
				_canDoNowStatusActTime = Time.time + 0.5f;
				_hasEverChase = false;
				break;
			case MobActStatus.Chase:
				_hasEverChase = true;
				_canDoNowStatusActTime = 0f;
				SetNowStatusFx(176, resetFx: false);
				SetNowStatusFx(177, resetFx: false);
				break;
			case MobActStatus.Wander:
				if (_doll != null && !_moveHandler.IsPlayerMoving)
				{
					Vector3 wanderPos = GetWanderPos();
					if (wanderPos != Vector3.zero)
					{
						List<Vector3> positionNodes = SingletonBase<DungeonManager>.Instance.FindPath(_doll.GetPosition(), wanderPos, _doll.GetSize());
						StartMove(positionNodes);
					}
					_canDoNowStatusActTime = Time.time + 3f;
				}
				break;
			case MobActStatus.GetAway:
				if (!(_doll != null))
				{
					break;
				}
				if (!_moveHandler.IsPlayerMoving)
				{
					Vector3 getAwayPos = GetGetAwayPos();
					if (getAwayPos != Vector3.zero)
					{
						List<Vector3> positionNodes = SingletonBase<DungeonManager>.Instance.FindPath(_doll.GetPosition(), getAwayPos, _doll.GetSize());
						StartMove(positionNodes);
					}
					_canDoNowStatusActTime = Time.time + 0.75f;
				}
				SetNowStatusFx(176, resetFx: false);
				SetNowStatusFx(178, resetFx: false);
				break;
			case MobActStatus.Asleep:
				SetNowStatusFx(181);
				_canDoNowStatusActTime = 0f;
				break;
			case MobActStatus.Threaten:
				SetNowStatusFx(176);
				_canDoNowStatusActTime = 0f;
				break;
			case MobActStatus.Confuse:
			case MobActStatus.AttackConfuse:
				SetNowStatusFx(180);
				_canDoNowStatusActTime = 0f;
				break;
			default:
				_canDoNowStatusActTime = 0f;
				break;
			}
		}

		private void ResetNowStatusFx()
		{
			if (_doll != null)
			{
				_doll.RemoveAllStatusFx();
			}
		}

		private void SetNowStatusFx(int fxID, bool resetFx = true)
		{
			if (resetFx)
			{
				ResetNowStatusFx();
			}
			if (_doll != null)
			{
				_doll.AddStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(fxID));
			}
		}

		private Vector3 GetWanderPos()
		{
			Vector3 result = Vector3.zero;
			if (_doll == null)
			{
				return result;
			}
			List<IGridNode> neighborNodes = new List<IGridNode>();
			List<IGridNode> list = new List<IGridNode>();
			SingletonBase<DungeonManager>.Instance.MapCtrl.GetNeighboringNodes(_doll.GetPosition(), 3, ref neighborNodes);
			for (int i = 0; i < neighborNodes.Count; i++)
			{
				IGridNode gridNode = neighborNodes[i];
				if (gridNode != null && gridNode.IsMovable)
				{
					list.Add(gridNode);
				}
			}
			if (list.Count > 0)
			{
				int index = Random.Range(0, list.Count - 1);
				result = list[index].WorldPosition;
			}
			return result;
		}

		private Vector3 GetGetAwayPos()
		{
			Vector3 result = Vector3.zero;
			if (_doll == null)
			{
				return result;
			}
			if (_target != null)
			{
				List<IGridNode> neighborNodes = new List<IGridNode>();
				float num = 0f;
				SingletonBase<DungeonManager>.Instance.MapCtrl.GetNeighboringNodes(_doll.GetPosition(), 3, ref neighborNodes);
				for (int i = 0; i < neighborNodes.Count; i++)
				{
					IGridNode gridNode = neighborNodes[i];
					if (gridNode != null && gridNode.IsMovable)
					{
						float num2 = Vector3.Distance(_target.GetPosition(), gridNode.WorldPosition);
						if (num2 > num)
						{
							num = num2;
							result = gridNode.WorldPosition;
						}
					}
				}
			}
			return result;
		}

		private void UpdateStatusAct()
		{
			if (!(_doll == null))
			{
				IDungeonDoll captain = SingletonBase<DungeonManager>.Instance.GetCaptain();
				_isInAttackRange = false;
				_isInAlertRange = false;
				_isSight = false;
				if (captain != null)
				{
					Vector3 position = _doll.GetPosition();
					Vector3 position2 = captain.GetPosition();
					_isSight = SingletonBase<DungeonManager>.Instance.CheckLineOfSightPass(position, position2);
					_isInAlertRange = RoleCtrler.CheckInteractValid(position, _doll.GetForward(), position2, captain.GetSize(), _alertSetting);
					_isInAttackRange = RoleCtrler.CheckInteractValid(position, _doll.GetForward(), position2, captain.GetSize(), _attackSetting);
				}
				UpdateNowStatus(_isInAlertRange, _isInAttackRange, _isSight);
			}
		}

		private IEnumerator<float> AttackCoroutine()
		{
			yield return Timing.WaitForSeconds(0.9f);
			if (_doll != null && SingletonBase<PlayerDungeon>.Instance.IsMobMove && !SingletonBase<DungeonManager>.Instance.AvgCtrl.IsPlaying)
			{
				IDungeonDoll cap = SingletonBase<DungeonManager>.Instance.GetCaptain();
				if (cap != null)
				{
					Vector3 capPos = cap.GetPosition();
					string uid = GetDoll().GetUId();
					BattleRequest req = SingletonBase<PlayerDungeon>.FInstanced.BattleReq;
					req.Clear();
					req.SetActPos(capPos);
					req.AddBattleMob(uid, ((IDungeonUnit)cap).GetForward(), _doll.GetForward(), isPlayer: false);
					req.CheckMob(uid);
					req.CheckFireInteract();
					SingletonBase<DungeonManager>.Instance.ResetInteractTarget();
					SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
					SingletonBase<PlayerDungeon>.Instance.SceneFloorStatusFlag |= 1;
					Timing.RunCoroutine(AttackCunfuseCoroutine());
				}
				else if (NowStatus == MobActStatus.Attack)
				{
					NowStatus = MobActStatus.Stay;
				}
			}
		}

		private IEnumerator<float> AttackCunfuseCoroutine()
		{
			yield return Timing.WaitForSeconds(3f);
			NowStatus = MobActStatus.AttackConfuse;
		}

		private void DoOnceStatusAct()
		{
			_hasDoneStatusAct = true;
			switch (NowStatus)
			{
			case MobActStatus.Attack:
				if (_target != null)
				{
					_doll.LookAt(_target.GetPosition());
				}
				if (_isInAttackRange)
				{
					Attack();
					string uId = _doll.GetUId();
					SingletonBase<DungeonManager>.Instance.LockAndReleaseInput(uId);
					SingletonBase<DungeonManager>.Instance.StopMoveMember();
					Timing.RunCoroutine(AttackCoroutine());
				}
				break;
			case MobActStatus.AttackConfuse:
				NowStatus = MobActStatus.Confuse;
				_canDoNowStatusActTime = Time.time + 3f;
				break;
			case MobActStatus.Asleep:
			case MobActStatus.Confuse:
				break;
			}
		}

		private void DoContinueStatusAct()
		{
			switch (NowStatus)
			{
			case MobActStatus.Threaten:
			case MobActStatus.Attack:
				if (_target != null && _doll != null)
				{
					_doll.LookAt(_target.GetPosition());
				}
				break;
			case MobActStatus.Chase:
				if (_target != null && _doll != null)
				{
					List<Vector3> positionNodes = SingletonBase<DungeonManager>.Instance.FindPath(_doll.GetPosition(), _target.GetPosition(), _doll.GetSize());
					StartMove(positionNodes);
				}
				_moveHandler.OnUpdate();
				break;
			case MobActStatus.Wander:
			case MobActStatus.GetAway:
			case MobActStatus.ReturnBorn:
				if (!_moveHandler.IsPlayerMoving)
				{
					UpdateStatusAct();
				}
				else
				{
					_moveHandler.OnUpdate();
				}
				break;
			}
		}
	}
}

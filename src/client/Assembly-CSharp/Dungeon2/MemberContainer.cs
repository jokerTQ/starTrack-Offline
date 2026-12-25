using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;
using Game.Res;
using Game.Res.Audio;
using UnityEngine;

namespace Dungeon2
{
	public class MemberContainer : IDollContainer, IMemberContainer
	{
		private IDungeonDoll _doll;

		private IDollContainer _captain;

		private IDollContainer _frontMember;

		private IDollContainer _backMember;

		private IMemberMoveHandler _moveHandler;

		private bool _isInBattle;

		private bool _isWalking;

		private float _nextWalkSoundStartTime;

		private float _walkSoundSec;

		private AudioRes _walkSFX;

		private AudioRes _attackSFX;

		public int Order { get; private set; }

		public MemberContainer(int order, IMemberMoveHandler moveHandler)
		{
			Order = order;
			_moveHandler = moveHandler;
		}

		public void Init()
		{
			if (_moveHandler != null)
			{
				_moveHandler.Init(this);
			}
			_isInBattle = (_isWalking = false);
			_nextWalkSoundStartTime = 0f;
			_walkSoundSec = 9999f;
		}

		public void InitSound()
		{
			if (_walkSFX == null)
			{
				_walkSFX = SingletonBase<DungeonManager>.Instance.GetResObject<AudioRes>(ResType.Audio, "bat_utility_walk.ogg");
				if (_walkSFX != null)
				{
					_walkSoundSec = _walkSFX.PlayCtrl.DefaultClip.length;
					SingletonBase<PlayerBattle>.Instance.Event.AddListener(2, OnMoveFinishedWhenBattle);
					SingletonBase<PlayerBattle>.Instance.Event.AddListener(9, OnBattleRewardEnd);
					DungeonManager.AddListener(10, OnMoveFinished);
				}
				else
				{
					_walkSoundSec = 9999f;
				}
			}
			if (_attackSFX == null)
			{
				_attackSFX = SingletonBase<DungeonManager>.Instance.GetResObject<AudioRes>(ResType.Audio, "se/fight_6024.ogg");
			}
		}

		public void SetFrontMember(IDollContainer member)
		{
			_frontMember = member;
		}

		public IDollContainer GetFrontMember()
		{
			return _frontMember;
		}

		public void SetBackMember(IDollContainer member)
		{
			_backMember = member;
		}

		public IDollContainer GetBackMember()
		{
			return _backMember;
		}

		public void SetCaptain(IDollContainer member)
		{
			_captain = member;
		}

		public IDollContainer GetCaptain()
		{
			return _captain;
		}

		public void SetDoll(IDungeonDoll doll)
		{
			_doll = doll;
		}

		public IDungeonDoll GetDoll()
		{
			return _doll;
		}

		public void Release()
		{
			if (_moveHandler != null)
			{
				_moveHandler.Release();
				_moveHandler = null;
			}
			_doll = null;
			_backMember = null;
			_frontMember = null;
			_walkSFX = null;
			_attackSFX = null;
			DungeonManager.RemoveListener(10, OnMoveFinished);
			SingletonBase<PlayerBattle>.Instance.Event.RemoveListener(2, OnMoveFinishedWhenBattle);
			SingletonBase<PlayerBattle>.Instance.Event.RemoveListener(9, OnBattleRewardEnd);
		}

		public void OnUpdate()
		{
			_moveHandler.OnUpdate();
		}

		public void StartMove(List<Vector3> positionNodes)
		{
			_moveHandler.StartMove(positionNodes);
			if (_walkSFX != null && !_isWalking)
			{
				_isWalking = true;
				if (_nextWalkSoundStartTime <= Time.time)
				{
					RepeatWalkSFX();
				}
			}
		}

		private void RepeatWalkSFX()
		{
			if (_isWalking && _walkSFX != null && !_isInBattle)
			{
				_walkSFX.PlayCtrl.Play(RepeatWalkSFX);
				_nextWalkSoundStartTime = Time.time + _walkSoundSec;
			}
			else
			{
				_nextWalkSoundStartTime = 0f;
			}
		}

		public void StopMove()
		{
			_moveHandler.StopMove();
			_isWalking = false;
		}

		public void Attack()
		{
			if (_doll != null)
			{
				if (_attackSFX != null)
				{
					_attackSFX.PlayCtrl.Play();
				}
				_isWalking = false;
				_doll.Attack();
			}
		}

		public void Hurt()
		{
			if (_doll != null)
			{
				_isWalking = false;
				_doll.Hurt();
			}
		}

		public void Interact()
		{
			if (_doll != null)
			{
				_isWalking = false;
				_doll.Interact();
			}
		}

		private void OnMoveFinished(DungeonEvent evt)
		{
			_isWalking = false;
		}

		private void OnMoveFinishedWhenBattle(BattleEvent obj)
		{
			_isWalking = false;
			_isInBattle = true;
		}

		private void OnBattleRewardEnd(BattleEvent obj)
		{
			_isWalking = false;
			_isInBattle = false;
		}
	}
}

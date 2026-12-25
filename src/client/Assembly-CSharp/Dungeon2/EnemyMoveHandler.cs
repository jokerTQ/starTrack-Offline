using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Dungeon2
{
	public class EnemyMoveHandler
	{
		private EnemyContainer _container;

		private Vector3 _nowTargetPos = Vector3.zero;

		private int _count = -1;

		private List<Vector3> _playerMoveNodes;

		private bool _startAnim;

		private DungeonEvent _evt;

		private int _moveNodeCount;

		private IDungeonDoll _doll;

		private float _moveSpeed = 5f;

		public bool IsPlayerMoving { get; private set; }

		public EnemyMoveHandler()
		{
			_moveSpeed = 1.6666666f;
		}

		public void SetMoveSpeed(float speed)
		{
			_moveSpeed = speed;
		}

		public void Init(EnemyContainer container)
		{
			_container = container;
		}

		public void StartMove(List<Vector3> positionNodes)
		{
			_doll = _container.GetDoll();
			if (_doll != null)
			{
				_count = -1;
				_playerMoveNodes = positionNodes;
				_moveNodeCount = _playerMoveNodes.Count;
				IsPlayerMoving = true;
			}
		}

		public void OnUpdate()
		{
			if (!IsPlayerMoving)
			{
				return;
			}
			if (_count == -1 || _doll.GetPosition() == _nowTargetPos)
			{
				_count++;
				if (_count >= _moveNodeCount)
				{
					StopMove();
					return;
				}
				_nowTargetPos = _playerMoveNodes[_count];
			}
			UpdatePlayerLoaction();
		}

		public void StopMove()
		{
			if (IsPlayerMoving)
			{
				DebugTool.Log(10, "!!!!!!!!!!**** player final pos:{0}  {1}", _doll.GetName(), _doll.GetPosition().ToString());
				IsPlayerMoving = false;
				_playerMoveNodes = null;
				_nowTargetPos = Vector3.zero;
				_doll.StopMoveAnim();
				_startAnim = false;
				if (_evt == null)
				{
					_evt = new DungeonEvent();
					_evt.Intargs = new List<int>();
				}
				_evt.Intargs.Clear();
				_evt.Intargs.Add(_container.Order);
			}
		}

		private void UpdatePlayerLoaction()
		{
			if (!_startAnim)
			{
				_startAnim = true;
				_doll.PlayMoveAnim();
			}
			_doll.LookAt(_nowTargetPos);
			Vector3 smoothMoveTarget = DungeonUtil.GetSmoothMoveTarget(_doll.GetPosition(), _nowTargetPos, _moveSpeed);
			if (!SingletonBase<DungeonManager>.Instance.IsMovable(smoothMoveTarget) && _count >= _moveNodeCount)
			{
				StopMove();
			}
			else
			{
				_doll.SetPosition(smoothMoveTarget);
			}
		}

		public void Release()
		{
			_container = null;
			_evt = null;
			if (_playerMoveNodes != null)
			{
				_playerMoveNodes.Clear();
				_playerMoveNodes = null;
			}
		}
	}
}

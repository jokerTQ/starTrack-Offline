using System.Collections.Generic;
using Game.Core.Common;
using UnityEngine;

namespace Dungeon2
{
	public class PathMoveHandler : IDollMoveHandler, IMemberMoveHandler
	{
		private IMemberContainer _container;

		private Vector3 _nowTargetPos = Vector3.zero;

		private int _count = -1;

		private List<Vector3> _playerMoveNodes;

		private bool _isPlayerMoving;

		private bool _startAnim;

		private DungeonEvent _evt;

		private int _moveNodeCount;

		private IDungeonDoll _doll;

		public void Init(IMemberContainer container)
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
				_isPlayerMoving = true;
			}
		}

		public void OnUpdate()
		{
			if (!_isPlayerMoving)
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
			if (_isPlayerMoving)
			{
				DebugTool.Log(10, "!!!!!!!!!!**** player final pos:{0}  {1}", _doll.GetName(), _doll.GetPosition().ToString());
				_isPlayerMoving = false;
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
				DungeonManager.Dispatch(10, _evt);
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
			Vector3 smoothMoveTarget = DungeonUtil.GetSmoothMoveTarget(_doll.GetPosition(), _nowTargetPos);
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

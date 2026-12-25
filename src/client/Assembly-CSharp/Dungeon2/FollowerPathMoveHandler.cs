using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class FollowerPathMoveHandler : IDollMoveHandler, IMemberMoveHandler
	{
		private IDollContainer _container;

		private IDollContainer _frontContainer;

		private IDollContainer _captainConatiner;

		private IDungeonDoll _doll;

		private IDungeonDoll _preDoll;

		private IDungeonDoll _captainDoll;

		private Vector3 _nowTargetPos = Vector3.zero;

		private int _count = -1;

		private List<Vector3> _playerMoveNodes;

		private bool _startAnim;

		private bool _startMove;

		public void Init(IMemberContainer container)
		{
			_container = container;
			_frontContainer = container.GetFrontMember();
			_captainConatiner = container.GetCaptain();
			_playerMoveNodes = new List<Vector3>();
		}

		public void StartMove(List<Vector3> positionNodes)
		{
			_playerMoveNodes.Clear();
			_doll = _container.GetDoll();
			if (_frontContainer != null)
			{
				_preDoll = _frontContainer.GetDoll();
			}
			if (_captainConatiner != null)
			{
				_captainDoll = _captainConatiner.GetDoll();
			}
			if (_captainDoll != null && _captainDoll.GetPosition() != _doll.GetPosition())
			{
				_playerMoveNodes.Add(_captainDoll.GetPosition());
			}
			if (positionNodes != null)
			{
				for (int i = 0; i < positionNodes.Count; i++)
				{
					_playerMoveNodes.Add(positionNodes[i]);
				}
			}
			if (_doll != null && _preDoll != null)
			{
				_count = -1;
			}
		}

		public void OnUpdate()
		{
			if (_doll == null || _preDoll == null)
			{
				return;
			}
			if (Vector3.Distance(_preDoll.GetPosition(), _doll.GetPosition()) < 0.8f)
			{
				_startAnim = false;
				_doll.StopMoveAnim();
				return;
			}
			float num = Vector3.Distance(_doll.GetPosition(), _nowTargetPos);
			if (_count == -1 || num <= 0.05f)
			{
				_count++;
				if (_count >= _playerMoveNodes.Count)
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
		}

		private void UpdatePlayerLoaction()
		{
			if (!_startAnim)
			{
				_startAnim = true;
				_doll.PlayMoveAnim();
			}
			if (!_startMove)
			{
				_startMove = true;
			}
			_doll.LookAt(_nowTargetPos);
			Vector3 smoothMoveTarget = DungeonUtil.GetSmoothMoveTarget(_doll.GetPosition(), _nowTargetPos);
			_doll.SetPosition(smoothMoveTarget);
		}

		public void Release()
		{
			_container = null;
			_captainConatiner = null;
			_frontContainer = null;
			_doll = null;
			_preDoll = null;
			_captainDoll = null;
			if (_playerMoveNodes != null)
			{
				_playerMoveNodes.Clear();
				_playerMoveNodes = null;
			}
		}
	}
}

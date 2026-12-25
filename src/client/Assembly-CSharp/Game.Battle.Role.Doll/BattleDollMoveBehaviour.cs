using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Common.Role.Doll;
using MovementEffects;
using UnityEngine;

namespace Game.Battle.Role.Doll
{
	public sealed class BattleDollMoveBehaviour : DollMoveBehaviour
	{
		private Vector3 _target;

		private int _count;

		public BatCameraCtrl BatCamera { get; set; }

		public void MoveDollToResult()
		{
			int index = base.Args.paths.Count - 1;
			_target = base.Args.paths[index];
			base.Args.doll.transform.position = _target;
			base.Args.doll.LookAt(_target);
			base.Args.doll.StopMove();
			_isMoving = false;
		}

		private void Awake()
		{
			_speed = 10f;
		}

		private void Update()
		{
			OnMoveDoll();
		}

		protected override void OnExecute()
		{
			if (base.Args.paths.Count <= 1)
			{
				if (BatCamera.IsApproachStop)
				{
					OnCameraStop();
				}
				else
				{
					BatCamera.OnApproachStopCB = OnCameraStop;
				}
			}
			else
			{
				_isMoving = true;
				_count = 0;
				base.Args.doll.StartMove();
				OnGetNextTarget();
			}
		}

		private void OnCameraStop()
		{
			BatCamera.OnApproachStopCB = null;
			base.Args.OnMoveFinish();
		}

		private void OnMoveDoll()
		{
			if (_isMoving)
			{
				if (base.Args.doll.transform.position == _target)
				{
					OnGetNextTarget();
				}
				base.Args.doll.transform.position = LinearV3(base.Args.doll.transform.position, _target, _speed);
			}
		}

		private void OnGetNextTarget()
		{
			_count++;
			if (_count < base.Args.paths.Count)
			{
				_target = base.Args.paths[_count];
				base.Args.doll.LookAt(_target);
			}
			else
			{
				OnMoveEnd();
			}
		}

		private void OnMoveEnd()
		{
			_isMoving = false;
			Timing.RunCoroutine(Coroutine());
		}

		private IEnumerator<float> Coroutine()
		{
			base.Args.doll.StopMove();
			while (!base.Args.doll.IsStatePlaying("bat_idle"))
			{
				yield return Timing.WaitForOneFrame;
			}
			base.Args.OnMoveFinish();
		}
	}
}

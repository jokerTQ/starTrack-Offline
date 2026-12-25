using System.Collections.Generic;
using Game.Common.StatusFx;
using Game.Core.Extension;
using Game.Res.Character;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public abstract class DollBase : MonoBehaviour
	{
		protected Animator _animator;

		protected CharHardpointConf _hpConf;

		protected CharRes _charRes;

		protected CharStatusFxCtrl _fxCtrl;

		public CharRes CharRes => _charRes;

		public BodyType BodyType => _fxCtrl.BodyType;

		protected bool IsAnimator
		{
			get
			{
				if (!base.gameObject.activeSelf)
				{
					return false;
				}
				if (_animator == null)
				{
					return false;
				}
				return true;
			}
		}

		public void LookAt(Vector3 target)
		{
			target.y = 0f;
			if (!(Vector3.Distance(base.transform.position, target) < 0.5f))
			{
				base.transform.LookAt(target);
			}
		}

		public void StartMove()
		{
			if (IsAnimator && !_animator.GetBool("LoopMove"))
			{
				_animator.SetTrigger("StartMove");
				_animator.SetBool("LoopMove", value: true);
			}
		}

		public void StopMove()
		{
			if (IsAnimator && _animator.GetBool("LoopMove"))
			{
				_animator.SetBool("LoopMove", value: false);
			}
		}

		public void PlayIdle()
		{
			_animator.SetTrigger("Idle");
		}

		public void PlayBattle()
		{
			_animator.SetTrigger("Battle");
		}

		public void PlayAttack()
		{
			_animator.SetTrigger("Attack");
		}

		public void PlayInjured()
		{
			_animator.SetTrigger("Injured");
			OnInjured();
		}

		public bool IsStatePlaying(string stateName)
		{
			return _animator.IsStatePlaying(stateName);
		}

		public bool IsStateFinished(string stateName)
		{
			return _animator.IsStateFinished(stateName);
		}

		public bool IsState(string stateName)
		{
			return _animator.IsState(stateName);
		}

		public List<int> GetStatusFxIds()
		{
			return (!_fxCtrl) ? new List<int>() : _fxCtrl.GetFxIds();
		}

		public void AddStatusFx(StatusFxData status)
		{
			if (_fxCtrl != null)
			{
				_fxCtrl.AddStatus(status);
			}
		}

		public void RemoveStatusFx(StatusFxData status)
		{
			if (_fxCtrl != null)
			{
				_fxCtrl.RemoveStatus(status);
			}
		}

		public void RemoveAllStatusFx()
		{
			_fxCtrl.RemoveAll();
		}

		public void ShowFx()
		{
			_fxCtrl.Show();
		}

		public void HideFx()
		{
			_fxCtrl.Hide();
		}

		protected virtual void Awake()
		{
			_animator = GetComponent<Animator>();
			_hpConf = GetComponent<CharHardpointConf>();
			_charRes = GetComponent<CharRes>();
			_fxCtrl = base.gameObject.AddComponent<CharStatusFxCtrl>();
		}

		protected virtual void OnInjured()
		{
		}
	}
}

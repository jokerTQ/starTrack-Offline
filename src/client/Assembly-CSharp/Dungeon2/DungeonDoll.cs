using System.Collections.Generic;
using Game.Common.StatusFx;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonDoll : MonoBehaviour, IDungeonDoll, IDungeonUnit, IGameObject, IInteractively
	{
		private IAnimationHandler _hurtAnimHandler;

		private Animator _animator;

		private CharStatusFxCtrl _fxCtrl;

		private bool _isMoving;

		private bool _status;

		private bool _isEnable = true;

		private float _hurtTimer;

		private int _type;

		private string _uid;

		public int bodySize = 1;

		private Vector3 _bornPos = Vector3.zero;

		private Dictionary<int, InteractRangeSetting> _interactRangeSetting;

		private void Awake()
		{
			ForceInit();
		}

		private void Update()
		{
			if (_hurtTimer > 0.0001f && Time.realtimeSinceStartup - _hurtTimer >= 0.5f)
			{
				_Hurt();
				_hurtTimer = 0f;
			}
		}

		private void OnDestroy()
		{
			_animator = null;
			_hurtAnimHandler = null;
		}

		public GameObject GetObject()
		{
			return base.gameObject;
		}

		public bool IsActive()
		{
			return base.gameObject.activeSelf;
		}

		public void Active(bool active)
		{
			base.gameObject.SetGoActive(active);
		}

		public void AddInteractRangeSetting(InteractType type, InteractRangeSetting setting)
		{
			if (_interactRangeSetting == null)
			{
				_interactRangeSetting = new Dictionary<int, InteractRangeSetting>();
			}
			_interactRangeSetting[(int)type] = setting;
		}

		public InteractRangeSetting GetInteractRangeSetting(InteractType type)
		{
			if (_interactRangeSetting == null || !_interactRangeSetting.ContainsKey((int)type))
			{
				return default(InteractRangeSetting);
			}
			return _interactRangeSetting[(int)type];
		}

		public void ForceInit()
		{
			if (_animator == null)
			{
				_animator = GetComponentInChildren<Animator>();
			}
			if (_fxCtrl == null)
			{
				_fxCtrl = base.gameObject.AddComponent<CharStatusFxCtrl>();
				_fxCtrl.ForceInit();
			}
		}

		public void SetUId(string uid)
		{
			_uid = uid;
		}

		public string GetUId()
		{
			return _uid;
		}

		public int GetSize()
		{
			return bodySize;
		}

		public void SetUnitType(int type)
		{
			_type = type;
		}

		public int GetUnitType()
		{
			return _type;
		}

		public string GetName()
		{
			return base.name;
		}

		public InteractType GetInteractedType()
		{
			return InteractType.Attack;
		}

		public void PlayMoveAnim()
		{
			if (_animator != null)
			{
				_animator.SetTrigger("StartMove");
				_animator.SetBool("LoopMove", value: true);
			}
			_isMoving = true;
		}

		public void StopMoveAnim()
		{
			if (_animator != null)
			{
				_animator.SetBool("LoopMove", value: false);
			}
			_isMoving = false;
		}

		public void Attack()
		{
			if (_animator != null)
			{
				_animator.SetTrigger("Attack");
			}
		}

		public void Hurt()
		{
			_hurtTimer = Time.realtimeSinceStartup;
		}

		public void Interact()
		{
		}

		public Vector3 GetPosition()
		{
			return base.transform.localPosition;
		}

		public Vector3 GetForward()
		{
			return base.transform.forward;
		}

		public void SetForward(Vector3 forward)
		{
			base.transform.forward = forward;
		}

		public void SetPosition(Vector3 pos)
		{
			base.transform.localPosition = pos;
		}

		public void SetBornPosition(Vector3 pos)
		{
			_bornPos = pos;
		}

		public Vector3 GetBornPosition()
		{
			return _bornPos;
		}

		public bool IsMoving()
		{
			return _isMoving;
		}

		public void LookAt(Vector3 target)
		{
			if (!(Vector3.Distance(base.transform.localPosition, target) < 0.5f))
			{
				base.transform.LookAt(target);
			}
		}

		private void _Hurt()
		{
			if (_animator != null)
			{
				_animator.SetTrigger("Injured");
			}
			if (_hurtAnimHandler != null)
			{
				_hurtAnimHandler.DoAction(GetUId());
			}
		}

		public void Idle()
		{
			if (_animator != null)
			{
				_animator.SetTrigger("Idle");
			}
		}

		public bool IsUnlock()
		{
			return base.isActiveAndEnabled;
		}

		public void SetHurtAnimHandler(IAnimationHandler handler)
		{
			_hurtAnimHandler = handler;
		}

		public void SetStatus(bool status)
		{
			_status = status;
		}

		public bool GetStatus()
		{
			return _status;
		}

		public void SetEnable(bool isEnable)
		{
			_isEnable = isEnable;
		}

		public bool GetEnable()
		{
			return _isEnable;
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
			if (_fxCtrl != null)
			{
				_fxCtrl.RemoveAll();
			}
		}

		public void ShowFx()
		{
			if (_fxCtrl != null)
			{
				_fxCtrl.Show();
			}
		}

		public void HideFx()
		{
			if (_fxCtrl != null)
			{
				_fxCtrl.Hide();
			}
		}
	}
}

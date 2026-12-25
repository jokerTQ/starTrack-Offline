using TitanUtil;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class NPCCursor : MonoBehaviour
	{
		private BodyFeature _bodyType;

		private Animator _animator;

		private float _mousePosPrevious;

		private float _displacement;

		private float _nowVelocity;

		private float _mAccelerate;

		public BodyFeature bodyType = BodyFeature.Normal;

		public float distance = 5f;

		public float moveScale = 50f;

		public float friction = 0.02f;

		public float gravity = 0.002f;

		private void SetBodyType(Animator animator, BodyFeature bodyType)
		{
			animator.SetBool("str", value: false);
			animator.SetBool("lor", value: false);
			animator.SetBool("nrm", value: false);
			switch (bodyType)
			{
			case BodyFeature.Strong:
				animator.SetBool("str", value: true);
				break;
			case BodyFeature.Lolita:
				animator.SetBool("lor", value: true);
				break;
			default:
				animator.SetBool("nrm", value: true);
				break;
			}
		}

		private void Start()
		{
			_animator = GetComponent<Animator>();
			if (_animator == null || _animator.runtimeAnimatorController == null)
			{
				Log.Error("Please set controller.");
				return;
			}
			_bodyType = bodyType;
			if (_bodyType == BodyFeature.Strong)
			{
				_animator.SetBool("str", value: true);
			}
			else if (_bodyType == BodyFeature.Lolita)
			{
				_animator.SetBool("lor", value: true);
			}
			else
			{
				_animator.SetBool("nrm", value: true);
			}
		}

		private void Update()
		{
			if (!(_animator == null) && !(_animator.runtimeAnimatorController == null))
			{
				if (bodyType != _bodyType)
				{
					_bodyType = bodyType;
					SetBodyType(_animator, _bodyType);
				}
				Vector3 mousePosition = Input.mousePosition;
				mousePosition.z = distance;
				_displacement += (mousePosition.x - _mousePosPrevious) * moveScale;
				_mousePosPrevious = mousePosition.x;
				base.transform.position = Vector3.Lerp(base.transform.position, Camera.main.ScreenToWorldPoint(mousePosition), 0.67f);
				_mAccelerate = (0f - _displacement) * gravity;
				_mAccelerate += (0f - _nowVelocity) * friction;
				_nowVelocity += _mAccelerate;
				if (_displacement > 10000f)
				{
					_displacement = 10000f;
				}
				else if (_displacement < -10000f)
				{
					_displacement = -10000f;
				}
				_displacement += _nowVelocity;
				if (Mathf.Abs(_displacement) < 500f && Mathf.Abs(_nowVelocity) < 10f)
				{
					_displacement = 0f;
					_nowVelocity = 0f;
					_mAccelerate = 0f;
				}
				_animator.SetFloat("Mcursor", _displacement / 10000f);
			}
		}
	}
}

#define LOG_DEBUG
using TitanUtil;
using UnityEngine;

namespace Game.Camping
{
	public class CampingTracePos : MonoBehaviour
	{
		private Transform _myTrans;

		private Transform _destTrans;

		private Vector3 _bias;

		private bool _doFacing;

		private float _bounceTime = 2f;

		private float test = 0.1f;

		public bool DoBounce
		{
			set
			{
				if (!value)
				{
				}
			}
		}

		private void Awake()
		{
			_myTrans = base.transform;
			base.enabled = false;
		}

		public void CampTracePosInit(Transform desttrans, bool dofacing)
		{
			if (!base.enabled && !(desttrans == null))
			{
				_destTrans = desttrans;
				_bias = _myTrans.position - _destTrans.position;
				_doFacing = dofacing;
				base.enabled = true;
			}
		}

		private void LateUpdate()
		{
			if (_bounceTime < 1f)
			{
				_bounceTime += Time.deltaTime * test;
				_myTrans.position = Vector3.Slerp(_myTrans.position, _destTrans.position + _bias, _bounceTime);
				if (_bounceTime >= 1f)
				{
					Log.Debug("bounce done");
				}
			}
			else
			{
				_myTrans.position = _destTrans.position + _bias;
			}
			if (_doFacing)
			{
				_myTrans.forward = _destTrans.forward;
			}
		}
	}
}

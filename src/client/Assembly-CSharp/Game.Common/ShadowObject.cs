using UnityEngine;

namespace Game.Common
{
	public class ShadowObject : MonoBehaviour
	{
		public GameObject followTarget;

		public GameObject groundObject;

		[SerializeField]
		private float _groundHeight;

		public float GroundHeight
		{
			get
			{
				if (HasGroundObject())
				{
					return groundObject.transform.position.y;
				}
				return _groundHeight;
			}
			set
			{
				_groundHeight = value;
			}
		}

		private void LateUpdate()
		{
			DoFollow();
			HideOnTargetUnderground();
			KeepHorizontal();
		}

		private void DoFollow()
		{
			if (HasFollowTarget())
			{
				Vector3 position = followTarget.transform.position;
				Vector3 position2 = new Vector3(position.x, GroundHeight, position.z);
				base.transform.position = position2;
			}
		}

		private void KeepHorizontal()
		{
			base.transform.eulerAngles = Vector3.zero;
		}

		private void HideOnTargetUnderground()
		{
			SetVisible(!IsTargetUnderground());
		}

		private void SetVisible(bool value)
		{
			base.renderer.enabled = value;
		}

		private bool IsTargetUnderground()
		{
			if (!HasFollowTarget())
			{
				return false;
			}
			return followTarget.transform.position.y < GroundHeight;
		}

		private bool HasFollowTarget()
		{
			return followTarget != null;
		}

		private bool HasGroundObject()
		{
			return groundObject != null;
		}

		private void UpdateGroundHeight()
		{
			if (HasGroundObject())
			{
				_groundHeight = groundObject.transform.position.y;
			}
		}
	}
}

using UnityEngine;

namespace Game.Common
{
	public class LookAtMainCamera : MonoBehaviour
	{
		[SerializeField]
		private Camera _target;

		private Camera Target
		{
			get
			{
				if (!_target)
				{
					_target = Camera.main;
				}
				return _target;
			}
			set
			{
				_target = value;
			}
		}

		private void Update()
		{
			if ((bool)Target)
			{
				base.transform.LookAt(Target.transform);
			}
		}
	}
}

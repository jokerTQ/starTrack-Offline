using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UIFollow : MonoBehaviour
	{
		private Camera _uiCamera;

		public Transform Target { get; set; }

		public Camera MainCamera { get; set; }

		private Camera UICamera
		{
			get
			{
				if (!_uiCamera)
				{
					_uiCamera = base.transform.GetComponentInParent<Camera>();
				}
				return _uiCamera;
			}
		}

		public void SetTarget(Transform target, Camera camera)
		{
			Target = target;
			MainCamera = camera;
			Following();
		}

		private void Update()
		{
			Following();
		}

		private void OnEnable()
		{
			Following();
		}

		private void Following()
		{
			if (!Target || !MainCamera || !UICamera)
			{
				return;
			}
			if (MainCamera == UICamera)
			{
				base.transform.position = Target.transform.position;
				return;
			}
			Vector3 position = MainCamera.WorldToScreenPoint(Target.transform.position);
			if (Target.IsInFrontOf(MainCamera.transform))
			{
				base.transform.position = UICamera.ScreenToWorldPoint(position).FlattenZ();
			}
			else
			{
				base.transform.localPosition = new Vector3(0f, -10000f, 0f);
			}
		}
	}
}

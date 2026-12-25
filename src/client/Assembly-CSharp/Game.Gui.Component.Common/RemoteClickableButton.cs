using Game.Core.Common;
using Game.Core.Util;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[RequireComponent(typeof(UIButton), typeof(UIWidget))]
	public class RemoteClickableButton : MonoBehaviour
	{
		private static readonly Vector3 _CLICKABLE_SCALE_THRESHOLD = new Vector3(0.001f, 0.001f, 0.001f);

		private UIButton _button;

		private UIWidget _widget;

		public bool IsClickable
		{
			get
			{
				if (base.gameObject == null || !base.gameObject.activeInHierarchy)
				{
					return false;
				}
				if (!Widget.isVisible)
				{
					return false;
				}
				int flag = 1 << base.gameObject.layer;
				for (int i = 0; i < Camera.allCamerasCount; i++)
				{
					Camera camera = Camera.allCameras[i];
					if (BitwiseFlagHelper.HasFlag(camera.cullingMask, flag) && IsColliderVisible(camera) && IsColliderClickable(camera))
					{
						return true;
					}
				}
				return false;
			}
		}

		private UIButton Button
		{
			get
			{
				if (_button == null)
				{
					_button = GetComponent<UIButton>();
				}
				return _button;
			}
		}

		private UIWidget Widget
		{
			get
			{
				if (_widget == null)
				{
					_widget = GetComponent<UIWidget>();
				}
				return _widget;
			}
		}

		public void Click()
		{
			Button.SendMessage("OnClick");
		}

		private void OnEnable()
		{
			Widget.hitCheck = HitCheck;
			SingletonBase<RemoteClickableButtonManager>.Instance.RegisterButton(this);
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				Widget.hitCheck = null;
				SingletonBase<RemoteClickableButtonManager>.Instance.DeregisterButton(this);
			}
		}

		private bool HitCheck(Vector3 pos)
		{
			Collider collider = base.collider;
			float x = collider.transform.lossyScale.x;
			Vector3 cLICKABLE_SCALE_THRESHOLD = _CLICKABLE_SCALE_THRESHOLD;
			if (x < cLICKABLE_SCALE_THRESHOLD.x)
			{
				return false;
			}
			float y = collider.transform.lossyScale.y;
			Vector3 cLICKABLE_SCALE_THRESHOLD2 = _CLICKABLE_SCALE_THRESHOLD;
			if (y < cLICKABLE_SCALE_THRESHOLD2.y)
			{
				return false;
			}
			float z = collider.transform.lossyScale.z;
			Vector3 cLICKABLE_SCALE_THRESHOLD3 = _CLICKABLE_SCALE_THRESHOLD;
			if (z < cLICKABLE_SCALE_THRESHOLD3.z)
			{
				return false;
			}
			return true;
		}

		private bool IsColliderVisible(Camera cam)
		{
			Collider collider = base.collider;
			if (collider == null)
			{
				return false;
			}
			Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
			return GeometryUtility.TestPlanesAABB(planes, collider.bounds);
		}

		private bool IsColliderClickable(Camera cam)
		{
			Collider collider = base.collider;
			if (collider == null)
			{
				return false;
			}
			Vector3 inPos = cam.WorldToScreenPoint(collider.bounds.center);
			if (!UICamera.Raycast(inPos))
			{
				return false;
			}
			RaycastHit lastHit = UICamera.lastHit;
			if (lastHit.collider == null)
			{
				return false;
			}
			return lastHit.collider == collider;
		}
	}
}

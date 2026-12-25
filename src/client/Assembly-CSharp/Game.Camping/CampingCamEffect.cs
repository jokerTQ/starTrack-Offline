using System;
using UnityEngine;

namespace Game.Camping
{
	public class CampingCamEffect : MonoBehaviour
	{
		private Material _mat;

		private Color _color = Color.white;

		private void Awake()
		{
			Transform transform = base.transform;
			if (transform.parent == null)
			{
				base.enabled = false;
				return;
			}
			Camera camera = transform.parent.camera;
			if (camera == null)
			{
				base.enabled = false;
				return;
			}
			transform.localPosition = Vector3.forward;
			float f = (float)Math.PI / 180f * camera.fieldOfView / 2f;
			float num = Mathf.Tan(f) * 2.1f;
			float num2 = camera.aspect * num;
			num = num2;
			transform.localScale = new Vector3(num2, num, 1f);
			_mat = base.renderer.material;
		}

		public void Fade(float ratio)
		{
			_color.a = ratio;
			_mat.SetColor("_Color", _color);
			if (ratio == 0f)
			{
				base.gameObject.SetGoActive(bActive: false);
			}
			else if (!base.gameObject.activeInHierarchy)
			{
				base.gameObject.SetGoActive(bActive: true);
			}
		}
	}
}

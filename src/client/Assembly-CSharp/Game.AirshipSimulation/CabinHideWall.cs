using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.AirshipSimulation
{
	public class CabinHideWall : MonoBehaviour
	{
		public float timeMax = 0.3f;

		private float time;

		private Material _material;

		private string _CABIN_ALPHA_SHADER = "Custom/Lightmapped/Color_Alpha_exr";

		public void Play(bool forward)
		{
			if (!(_material == null))
			{
				if (forward)
				{
					ChangeShader();
				}
				time = 0f;
				Timing.RunCoroutine(IEWallShow(forward));
			}
		}

		private void ChangeShader()
		{
			Material material = new Material(Shader.Find(_CABIN_ALPHA_SHADER));
			if ((bool)base.renderer.material)
			{
				NGUITools.DestroyImmediate(base.renderer.material);
			}
			base.renderer.material = material;
		}

		private IEnumerator<float> IEWallShow(bool forward)
		{
			while (HideWallShow(forward))
			{
				yield return Timing.WaitForOneFrame;
			}
			if (!forward && base.renderer.material != _material)
			{
				base.renderer.material = _material;
			}
		}

		private bool HideWallShow(bool forward)
		{
			time += Time.deltaTime;
			float num = time / timeMax;
			Color color = base.renderer.material.GetColor("_Color");
			if (forward)
			{
				color.a = 1f - num;
				base.renderer.material.SetColor("_Color", color);
			}
			else
			{
				color.a = num;
				base.renderer.material.SetColor("_Color", color);
			}
			if (time < timeMax)
			{
				return true;
			}
			return false;
		}

		private void Awake()
		{
			if (base.renderer.material != null)
			{
				_material = base.renderer.material;
			}
		}
	}
}

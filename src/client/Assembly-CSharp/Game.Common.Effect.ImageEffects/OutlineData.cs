using System;
using Game.Core.Common;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	[Serializable]
	public sealed class OutlineData
	{
		public bool useDirectOutline;

		public Color outlineColor;

		public int obscuredOutlineObjectLayers;

		public int outlineObjectLayers;

		public int blurCount;

		public bool useFlash;

		public float flashFloatMax;

		public float flashFloatMin;

		public float flashFloat;

		private bool flashBool = true;

		public OutlineData()
		{
			outlineColor = new Color(0.6f, 0f, 0f, 0.5f);
			obscuredOutlineObjectLayers = 16;
			outlineObjectLayers = 15;
			blurCount = 2;
			useFlash = false;
			flashFloatMax = 0.7f;
			flashFloatMin = 0.2f;
			flashFloat = 0.01f;
		}

		public int GetObscuredOutlineObjectLayers()
		{
			return LayerMaskUtil.ToCullingMask(new int[1] { obscuredOutlineObjectLayers });
		}

		public int GetOutlineObjectLayers()
		{
			return LayerMaskUtil.ToCullingMask(new int[1] { outlineObjectLayers });
		}

		public void UpdateStatus()
		{
			if (useFlash)
			{
				if (outlineColor.a > flashFloatMax)
				{
					flashBool = true;
				}
				else if (outlineColor.a < flashFloatMin)
				{
					flashBool = false;
				}
				if (flashBool)
				{
					outlineColor.a -= flashFloat;
				}
				else
				{
					outlineColor.a += flashFloat;
				}
			}
		}
	}
}

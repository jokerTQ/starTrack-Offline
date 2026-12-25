using Game.Core.Extension;
using UnityEngine;

namespace Game.Core.Common
{
	public static class LayerMaskUtil
	{
		public static int ToCullingMask(int[] layers)
		{
			int cullingMask = 0;
			layers.Map(delegate(int layer)
			{
				if (layer >= 0)
				{
					cullingMask |= 1 << (layer & 0x1F);
				}
			});
			return cullingMask;
		}

		public static int ToCullingMask(string[] names)
		{
			int[] array = new int[names.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = LayerMask.NameToLayer(names[i]);
			}
			return ToCullingMask(array);
		}
	}
}

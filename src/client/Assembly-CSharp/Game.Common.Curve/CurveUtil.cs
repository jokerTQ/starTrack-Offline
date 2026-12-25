using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Curve
{
	public static class CurveUtil
	{
		public static IList<Vector4> ToVector4Nodes(IList<Vector3> nodes)
		{
			Vector4[] array = new Vector4[nodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				ref Vector4 reference = ref array[i];
				reference = new Vector4(nodes[i].x, nodes[i].y, nodes[i].z, 0f);
			}
			return array;
		}
	}
}

using UnityEngine;

namespace Game.Core.Extension
{
	public static class TransformExtension
	{
		public static void AddChild(this Transform tran, Transform child, bool resetLocal = false)
		{
			child.parent = tran;
			if (resetLocal)
			{
				child.ResetLocal();
			}
		}

		public static Transform CloneAndAddChild(this Transform tran, Transform child, bool resetLocal = false)
		{
			Transform transform = (Transform)Object.Instantiate(child);
			tran.AddChild(transform, resetLocal);
			return transform;
		}

		public static void ResetLocal(this Transform tran)
		{
			tran.localPosition = Vector3.zero;
			tran.localRotation = Quaternion.identity;
			tran.localScale = Vector3.one;
		}

		public static bool IsInFrontOf(this Transform tran, Transform target)
		{
			Vector3 rhs = tran.position - target.position;
			return (Vector3.Dot(target.forward, rhs) > 0f) ? true : false;
		}
	}
}

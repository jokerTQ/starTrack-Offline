using UnityEngine;

namespace Game.Core.Res
{
	internal struct RBuildInfo
	{
		internal Object FObj;

		internal bool FFromWWW;

		internal bool IsAvailable => FObj;

		internal RBuildInfo(Object o, bool bFrom)
		{
			FObj = o;
			FFromWWW = bFrom;
		}
	}
}

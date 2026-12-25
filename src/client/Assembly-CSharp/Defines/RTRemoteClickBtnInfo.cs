using System;

namespace Defines
{
	public struct RTRemoteClickBtnInfo
	{
		public int iButtonId;

		public Type cBtnClass;

		public RTRemoteClickBtnInfo(int iId, Type tp)
		{
			iButtonId = iId;
			cBtnClass = tp;
		}
	}
}

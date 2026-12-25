using System;

namespace Game.Core.Extension
{
	public static class DelegateExtension
	{
		public static bool Exists(this Delegate source, Delegate handler)
		{
			if ((object)source != null)
			{
				Delegate[] invocationList = source.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					if (handler == invocationList[i])
					{
						return true;
					}
				}
			}
			return false;
		}
	}
}

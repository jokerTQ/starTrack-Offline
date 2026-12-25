using System.Collections.Generic;
using Game.Gui.Component.Common.Remote;

namespace Game.Battle.Mouse
{
	public static class InputTool
	{
		private static Dictionary<RemoteKey, InputData> _pool = new Dictionary<RemoteKey, InputData>(RemoteKeyComparer.CommInst);

		public static void ClearStaticRef()
		{
			_pool.Clear();
		}

		public static void Update()
		{
			foreach (InputData value in _pool.Values)
			{
				value.Update();
			}
		}

		public static bool GetDelayKey(RemoteKey key)
		{
			InputData value = null;
			if (!_pool.TryGetValue(key, out value))
			{
				value = new InputData(key);
				_pool.Add(key, value);
			}
			return value.GetDelayKey();
		}

		public static bool GetKeyUp(RemoteKey key)
		{
			return RemoteInput.GetKeyUp(key);
		}
	}
}

using System.Collections.Generic;
using Game.Gui.Component.Common.Remote;
using UnityEngine;

namespace Game.Battle.Mouse
{
	public class InputData
	{
		private RemoteKey _key;

		private float _count;

		private float _delay = 0.25f;

		private List<RemoteKey> _exceptKeys = new List<RemoteKey>();

		public InputData(RemoteKey key, float delay = 0.15f)
		{
			_key = key;
			_delay = delay;
			_exceptKeys.Add(RemoteKey.Up);
			_exceptKeys.Add(RemoteKey.Down);
			_exceptKeys.Add(RemoteKey.Left);
			_exceptKeys.Add(RemoteKey.Right);
		}

		public void Update()
		{
			if (RemoteInput.GetKeyUp(_key))
			{
				_count = 0f;
			}
			if (RemoteInput.GetKey(_key, _exceptKeys) && _count > 0f)
			{
				_count -= Time.deltaTime;
			}
		}

		public bool GetDelayKey()
		{
			if (RemoteInput.GetKey(_key, _exceptKeys) && _count <= 0f)
			{
				_count = _delay;
				return true;
			}
			return false;
		}
	}
}

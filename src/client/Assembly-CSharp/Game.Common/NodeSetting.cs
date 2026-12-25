using System;
using UnityEngine;

namespace Game.Common
{
	[Serializable]
	public class NodeSetting : MapComponent, INodeSetting
	{
		[SerializeField]
		private bool _enable;

		public NodeSetting()
		{
		}

		public NodeSetting(bool value)
		{
			_enable = value;
		}

		public bool GetEnable()
		{
			return _enable;
		}

		public void SetEnable(bool value)
		{
			_enable = value;
		}
	}
}

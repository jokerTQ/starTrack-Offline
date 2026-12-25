using System;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[Serializable]
	public class ClassStringData
	{
		[SerializeField]
		private ClassType _type;

		[SerializeField]
		private int _stringID;

		public ClassType Type => _type;

		public int StringID => _stringID;
	}
}

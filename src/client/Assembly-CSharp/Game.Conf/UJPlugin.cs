using System;
using UnityEngine;

namespace Game.Conf
{
	[Serializable]
	public sealed class UJPlugin
	{
		[SerializeField]
		private int _gameID;

		[SerializeField]
		private string _clientID;

		[SerializeField]
		private string _secret;

		[SerializeField]
		private bool _testMode;

		[SerializeField]
		private int _mycard;

		public bool TestMode => _testMode;

		public int MyCard => _mycard;
	}
}

using System;
using UnityEngine;

namespace Game.Conf
{
	[Serializable]
	public sealed class ServerAddress
	{
		[SerializeField]
		private string _host;

		[SerializeField]
		private int _port;

		public string Host
		{
			get
			{
				return _host;
			}
			set
			{
				_host = value;
			}
		}

		public int Port
		{
			get
			{
				return _port;
			}
			set
			{
				_port = value;
			}
		}
	}
}

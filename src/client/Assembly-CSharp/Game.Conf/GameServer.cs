using System;
using UnityEngine;

namespace Game.Conf
{
	[Serializable]
	public sealed class GameServer
	{
		[SerializeField]
		private string _name;

		[SerializeField]
		private int _id;

		[SerializeField]
		private ServerAddress[] _addresses = new ServerAddress[0];

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public int Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
			}
		}

		public ServerAddress[] Addresses
		{
			get
			{
				return _addresses;
			}
			set
			{
				_addresses = value;
			}
		}
	}
}

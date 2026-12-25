using System;
using UnityEngine;

namespace Game.Conf
{
	[Serializable]
	public sealed class BillingWebApi
	{
		[SerializeField]
		private ConfigBilling.WebApiID _id;

		[SerializeField]
		private string _checksumKey;

		public ConfigBilling.WebApiID ID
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

		public string ChecksumKey
		{
			get
			{
				return _checksumKey;
			}
			set
			{
				_checksumKey = value;
			}
		}
	}
}

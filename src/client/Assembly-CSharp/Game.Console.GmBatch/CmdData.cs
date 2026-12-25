using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Console.GmBatch
{
	[Serializable]
	public class CmdData
	{
		[JsonProperty]
		[SerializeField]
		private bool _active = true;

		[SerializeField]
		[JsonProperty]
		private string _cmd = string.Empty;

		[JsonIgnore]
		public bool Active
		{
			get
			{
				return _active;
			}
			set
			{
				_active = value;
			}
		}

		[JsonIgnore]
		public string Cmd
		{
			get
			{
				return _cmd;
			}
			set
			{
				_cmd = value;
			}
		}
	}
}

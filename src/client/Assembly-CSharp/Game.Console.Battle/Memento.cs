using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Console.Battle
{
	[Serializable]
	public class Memento
	{
		[JsonProperty]
		[SerializeField]
		private string _name = string.Empty;

		[JsonProperty]
		[SerializeField]
		private int _combatState = 1;

		[JsonProperty]
		[SerializeField]
		private int _deployment;

		[JsonProperty]
		[SerializeField]
		private int _lv = 1;

		[SerializeField]
		[JsonProperty]
		private List<int> mobIds = new List<int>();

		[JsonIgnore]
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

		[JsonIgnore]
		public int CombatState
		{
			get
			{
				return _combatState;
			}
			set
			{
				_combatState = value;
			}
		}

		[JsonIgnore]
		public int Deployment
		{
			get
			{
				return _deployment;
			}
			set
			{
				_deployment = value;
			}
		}

		[JsonIgnore]
		public int Lv
		{
			get
			{
				return _lv;
			}
			set
			{
				_lv = value;
			}
		}

		[JsonIgnore]
		public List<int> JoinIds
		{
			get
			{
				return mobIds;
			}
			set
			{
				mobIds = value;
			}
		}
	}
}

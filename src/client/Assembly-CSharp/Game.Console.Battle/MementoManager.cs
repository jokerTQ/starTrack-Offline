using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Console.Battle
{
	public class MementoManager
	{
		[JsonIgnore]
		private const string Define = "BattleConsole";

		[SerializeField]
		[JsonProperty]
		private List<Memento> _datas = new List<Memento>();

		[JsonIgnore]
		public List<Memento> Datas
		{
			get
			{
				return _datas;
			}
			set
			{
				_datas = value;
			}
		}

		public static MementoManager GetMementos()
		{
			MementoManager mementoManager = null;
			string @string = PlayerPrefs.GetString("BattleConsole", string.Empty);
			if (@string != string.Empty)
			{
				try
				{
					mementoManager = JsonConvert.DeserializeObject<MementoManager>(@string);
				}
				finally
				{
				}
			}
			if (mementoManager == null)
			{
				mementoManager = new MementoManager();
			}
			return mementoManager;
		}

		public void SaveMementos()
		{
			string value = JsonConvert.SerializeObject(this);
			PlayerPrefs.SetString("BattleConsole", value);
		}
	}
}

using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Console.GmBatch
{
	[Serializable]
	public class GmTable
	{
		[JsonProperty]
		[SerializeField]
		private List<GmData> _datas = new List<GmData>();

		[JsonIgnore]
		public List<GmData> Datas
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

		[JsonIgnore]
		public GmData Current
		{
			get
			{
				for (int i = 0; i < Datas.Count; i++)
				{
					if (Datas[i].Edit)
					{
						return Datas[i];
					}
				}
				return null;
			}
		}

		public void EditClose()
		{
			for (int i = 0; i < Datas.Count; i++)
			{
				Datas[i].Edit = false;
			}
		}

		public bool ContainKeyCode(KeyCode key)
		{
			for (int i = 0; i < Datas.Count; i++)
			{
				if (Datas[i].Key == key)
				{
					return true;
				}
			}
			return false;
		}

		public GmData GetDataByKeyCode(KeyCode key)
		{
			for (int i = 0; i < Datas.Count; i++)
			{
				if (Datas[i].Key == key)
				{
					return Datas[i];
				}
			}
			return null;
		}
	}
}

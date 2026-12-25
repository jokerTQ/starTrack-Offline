using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Console.GmBatch
{
	[Serializable]
	public class GmData
	{
		[JsonProperty]
		[SerializeField]
		private string _name = "Empty";

		[SerializeField]
		[JsonProperty]
		private bool _edit;

		[SerializeField]
		[JsonProperty]
		private KeyCode _key;

		[SerializeField]
		[JsonProperty]
		private List<string> _cmds = new List<string>();

		[SerializeField]
		[JsonProperty]
		private List<CmdData> _cmdDatas = new List<CmdData>();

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
		public bool Edit
		{
			get
			{
				return _edit;
			}
			set
			{
				_edit = value;
			}
		}

		[JsonIgnore]
		public KeyCode Key
		{
			get
			{
				return _key;
			}
			set
			{
				_key = ((!Case((int)value)) ? _key : value);
			}
		}

		[JsonIgnore]
		public string StringKey => (Key != 0) ? Key.ToString() : string.Empty;

		[JsonIgnore]
		public int CmdCount => Cmds.Count;

		[JsonIgnore]
		public List<CmdData> Cmds
		{
			get
			{
				return _cmdDatas;
			}
			set
			{
				_cmdDatas = value;
			}
		}

		public void Override(GmData data)
		{
			_name = data._name;
			_edit = data._edit;
			_cmds = data._cmds;
			_cmdDatas = data._cmdDatas;
			Merge();
		}

		public void IndexUp(int index)
		{
			if (index > 0)
			{
				CmdData item = Cmds[index];
				Cmds.RemoveAt(index);
				Cmds.Insert(index - 1, item);
			}
		}

		public void IndexDown(int index)
		{
			if (index < Cmds.Count - 1)
			{
				CmdData item = Cmds[index];
				Cmds.RemoveAt(index);
				Cmds.Insert(index + 1, item);
			}
		}

		public void AddCmd()
		{
			Cmds.Add(new CmdData());
		}

		public void RemoveCmdAt(int index)
		{
			Cmds.RemoveAt(index);
		}

		public void Merge()
		{
			if (_cmds.Count > 0)
			{
				for (int i = 0; i < _cmds.Count; i++)
				{
					CmdData cmdData = new CmdData();
					cmdData.Cmd = _cmds[i];
					Cmds.Add(cmdData);
				}
				_cmds.Clear();
			}
		}

		private bool Case(int key)
		{
			return key == 0 || (key >= 282 && key <= 293);
		}
	}
}

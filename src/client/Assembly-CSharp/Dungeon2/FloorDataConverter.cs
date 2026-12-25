using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dungeon2
{
	public class FloorDataConverter : BaseDataConverter<FloorData>
	{
		private FloorData _floorData;

		private int _currentNode = -1;

		private Dictionary<int, StageNodeParser> _stageNodeParsers;

		public FloorDataConverter()
		{
			Reset();
		}

		public override void Reset()
		{
			_currentNode = -1;
			_floorData = new FloorData();
			_stageNodeParsers = new Dictionary<int, StageNodeParser>();
		}

		public override object Get()
		{
			return _floorData;
		}

		protected override void ParseKeyValue(string key, string value)
		{
			if (key.Contains("RNode"))
			{
				_currentNode = int.Parse(value);
				if (_stageNodeParsers.ContainsKey(_currentNode))
				{
					Debug.LogError("Duplicate Stage Node: " + _currentNode);
					_stageNodeParsers.Remove(_currentNode);
				}
				_stageNodeParsers.Add(_currentNode, new StageNodeParser());
			}
			else if (key.Contains("$Model"))
			{
				AddModleList(key, value);
			}
			else
			{
				_stageNodeParsers[_currentNode].ParseKeyValue(key, value);
			}
		}

		protected override void PostParse()
		{
			using (Dictionary<int, StageNodeParser>.Enumerator enumerator = _stageNodeParsers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.Value.PostParse();
					FloorNodeData data = enumerator.Current.Value.Get();
					_floorData.SetNodeData(enumerator.Current.Key, data);
				}
			}
		}

		private void AddModleList(string key, string value)
		{
			if (_floorData.Models == null)
			{
				_floorData.Models = new Dictionary<string, List<string>>();
			}
			_floorData.Models[key] = new List<string>(value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries));
		}
	}
}

using System.Collections.Generic;
using TitanUtil;
using UnityEngine;

namespace Game.Common.StatusFx
{
	public class SkillStatusFxConf : MonoBehaviour
	{
		[SerializeField]
		private List<StatusFxData> _status;

		private Dictionary<int, StatusFxData> _table;

		private static StatusFxData _empty;

		public StatusFxData Empty
		{
			get
			{
				if (_empty == null)
				{
					_empty = StatusFxData.NewEmpty(base.transform);
				}
				return _empty;
			}
		}

		public int StatusFxLength => _status.Count;

		public StatusFxData GetStatusFx(int id)
		{
			InitTable();
			if (!_table.ContainsKey(id))
			{
				Log.Error("there doesn't have id({0}), please check out!", id);
				return Empty;
			}
			return _table[id];
		}

		private void Awake()
		{
			InitTable();
		}

		private void OnDestroy()
		{
			if (_table != null && _table.Count > 0)
			{
				_table.Clear();
			}
			_table = null;
		}

		private void InitTable()
		{
			if (_table != null)
			{
				return;
			}
			_table = new Dictionary<int, StatusFxData>();
			for (int i = 0; i < _status.Count; i++)
			{
				if (!_table.ContainsKey(_status[i].ID))
				{
					_table.Add(_status[i].ID, _status[i]);
					continue;
				}
				Log.Error("this id({0}) is already exist, please check out!", _status[i].ID);
			}
		}
	}
}

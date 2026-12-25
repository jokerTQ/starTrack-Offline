using System;
using Game.Core.Util;
using Newtonsoft.Json;

namespace Game.Player.Dungeon
{
	[Serializable]
	public class InstanceListData
	{
		[JsonProperty("1")]
		private int _sectionId;

		[JsonProperty("8")]
		private bool _enable;

		[JsonProperty("9")]
		private bool _clear;

		[JsonProperty("10")]
		private bool _isNew;

		[JsonProperty("11")]
		private string _scrore = string.Empty;

		[JsonProperty("42")]
		private int _enabledTime;

		public int InstanceId { get; set; }

		public int SectionId => _sectionId;

		public bool Enable => _enable;

		public bool SectionClear => _clear;

		public bool IsNew => _isNew;

		public string Score => _scrore;

		public int EnabledTime => _enabledTime;

		public InstanceDataUpdatedFlag UpdatedFlag { get; private set; }

		public InstanceListData()
		{
		}

		public InstanceListData(int section, bool enable, bool clear, bool isNew, string score)
		{
			_sectionId = section;
			_enable = enable;
			_enable = clear;
			_isNew = isNew;
			_scrore = score;
		}

		public void Update(InstanceListData data)
		{
			if (data.SectionId == SectionId)
			{
				if (data.Enable != _enable)
				{
					UpdatedFlag |= InstanceDataUpdatedFlag.Enable;
				}
				if (data.SectionClear != _clear)
				{
					UpdatedFlag |= InstanceDataUpdatedFlag.Clear;
				}
				if (data.IsNew != _isNew)
				{
					UpdatedFlag |= InstanceDataUpdatedFlag.IsNew;
				}
				if (data.Score != _scrore)
				{
					UpdatedFlag |= InstanceDataUpdatedFlag.Score;
				}
				_enable = data.Enable;
				_clear = data.SectionClear;
				_isNew = data.IsNew;
				_scrore = data.Score;
				_enabledTime = data.EnabledTime;
			}
		}

		public bool HasFlag(InstanceDataUpdatedFlag flag)
		{
			return BitwiseFlagHelper.HasFlag((int)UpdatedFlag, (int)flag);
		}

		public void ClearlUpdatedFlag(InstanceDataUpdatedFlag flag)
		{
			if (HasFlag(flag))
			{
				UpdatedFlag &= flag;
			}
		}

		public override string ToString()
		{
			return $"sec id: {SectionId}";
		}
	}
}

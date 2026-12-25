using System;
using System.Collections.Generic;
using Game.Core.Common.Json;
using Game.Gui.Component.RewardReport;
using Newtonsoft.Json;

namespace Game.Common
{
	public class GiftBoxResultInfo : IDisposable
	{
		public static readonly GiftBoxResultInfo Empty = new GiftBoxResultInfo();

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("currency")]
		private Dictionary<int, int> _currencies;

		[JsonConverter(typeof(LuaTableConverter))]
		[JsonProperty("item")]
		private Dictionary<int, int> _items;

		[JsonProperty("role")]
		[JsonConverter(typeof(LuaTableConverter))]
		private Dictionary<int, int> _roles;

		[JsonIgnore]
		public Dictionary<int, int> Currencies => _currencies;

		[JsonIgnore]
		public Dictionary<int, int> Items => _items;

		[JsonIgnore]
		public Dictionary<int, int> Roles => _roles;

		public void Dispose()
		{
			if (_currencies != null)
			{
				_currencies.Clear();
			}
			_currencies = null;
			if (_items != null)
			{
				_items.Clear();
			}
			_items = null;
			if (_roles != null)
			{
				_roles.Clear();
			}
			_roles = null;
		}

		public List<RRewardReport> GetReportItems()
		{
			List<RRewardReport> list = new List<RRewardReport>();
			list.AddRange(ParseRewardItems(RewardReportItemType.Currency, _currencies));
			list.AddRange(ParseRewardItems(RewardReportItemType.Item, _items));
			list.AddRange(ParseRewardItems(RewardReportItemType.Role, _roles));
			return list;
		}

		private List<RRewardReport> ParseRewardItems(RewardReportItemType type, Dictionary<int, int> dic)
		{
			List<RRewardReport> list = new List<RRewardReport>();
			if (dic != null)
			{
				using (Dictionary<int, int>.Enumerator enumerator = dic.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Value > 0)
						{
							RRewardReport item = new RRewardReport(type, enumerator.Current.Key, enumerator.Current.Value);
							list.Add(item);
						}
					}
				}
			}
			return list;
		}
	}
}

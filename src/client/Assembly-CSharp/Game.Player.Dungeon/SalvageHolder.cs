using System.Collections.Generic;
using Dungeon2;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;

namespace Game.Player.Dungeon
{
	public class SalvageHolder
	{
		public int TotalSalvageCount;

		public int OpenSalvageCount;

		private Dictionary<string, SalvageResult> _cache;

		public SalvageHolder()
		{
			_cache = new Dictionary<string, SalvageResult>();
		}

		public void Clear()
		{
			_cache.Clear();
			OpenSalvageCount = 0;
			TotalSalvageCount = 0;
		}

		public void AddInfo(string uid, int salvageId, GiftBoxResultInfo info, List<int> lst)
		{
			OpenSalvageCount++;
			SalvageResult value = default(SalvageResult);
			List<SalvageItem> items = new List<SalvageItem>();
			if (info != null)
			{
				AddResult(items, info.Currencies, SalvageResultType.Currency);
				AddResult(items, info.Items, SalvageResultType.Item);
				AddResult(items, info.Roles, SalvageResultType.Role);
			}
			value.salvageId = salvageId;
			value.items = items;
			_cache.Add(uid, value);
			if (lst != null)
			{
				BR.GCorePanelMgr.LaunchPanel("panel_dungeon_buff", PanelAnchor.Center, delegate
				{
					PanelDungeonBuff panel = BR.GCorePanelMgr.GetPanel<PanelDungeonBuff>();
					panel.SkillList = lst;
					panel.SalvageId = salvageId;
					panel.OpenBuffSelect();
				}, PanelControlOption.ActivePanel);
			}
		}

		public void Display(string uid)
		{
			if (!_cache.TryGetValue(uid, out var value))
			{
				return;
			}
			PlayerDungeon.Dispatch(18, new PlayerDungeonEvent(new SalvageFinishEvent(value)));
			int num = 680001;
			DungeonMessageLog log;
			if (num != 0)
			{
				log = new DungeonMessageLog(1, num);
				SingletonBase<DungeonManager>.Instance.AddInstantLog(log);
			}
			if (value.items != null && value.items.Count > 0)
			{
				for (int i = 0; i < value.items.Count; i++)
				{
					SalvageItem salvageItem = value.items[i];
					log = new DungeonMessageLog(GetMsgType(salvageItem.salvageResultType), 680009, salvageItem.sid, salvageItem.amount);
					SingletonBase<DungeonManager>.Instance.AddInstantLog(log);
				}
			}
		}

		private void AddResult(List<SalvageItem> items, Dictionary<int, int> dic, SalvageResultType type)
		{
			if (dic == null)
			{
				return;
			}
			using (Dictionary<int, int>.Enumerator enumerator = dic.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SalvageItem item = default(SalvageItem);
					item.salvageResultType = type;
					item.sid = enumerator.Current.Key;
					item.amount = enumerator.Current.Value;
					items.Add(item);
				}
			}
		}

		private int GetMsgType(SalvageResultType type)
		{
			switch (type)
			{
			case SalvageResultType.Currency:
				return 6;
			case SalvageResultType.Role:
				return 7;
			default:
				return 3;
			}
		}
	}
}

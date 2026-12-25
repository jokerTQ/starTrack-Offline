using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.Currency;
using TitanUtil;

namespace Game.Gui.Component.Guild
{
	public class UIGuildInvestSepith : UIGuildInvestMaterialBase
	{
		public override void Refresh()
		{
			uint num = 0u;
			for (int i = 0; i < m_MaterialItems.Length; i++)
			{
				num = m_MaterialItems[i].ItemID;
				m_MaterialItems[i].TotalAmount = SingletonBase<PlayerCurrency>.Instance.Balance((CurrencyType)num);
			}
		}

		public override void SetSepith(Dictionary<int, int[]> xps)
		{
			int num = 0;
			using (Dictionary<int, int[]>.Enumerator enumerator = xps.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (num >= m_MaterialItems.Length)
					{
						if (BR.GDeveLog)
						{
							Log.Warn("MaterialItems of UIGuildInvestSepith is less than " + xps.Count);
						}
						break;
					}
					m_MaterialItems[num].gameObject.SetGoActive(bActive: true);
					m_MaterialItems[num].Init(enumerator.Current.Key, enumerator.Current.Value[0], enumerator.Current.Value[1], CommonUtil.GetCurrencyTextString((CurrencyType)enumerator.Current.Key));
					num++;
				}
			}
		}
	}
}

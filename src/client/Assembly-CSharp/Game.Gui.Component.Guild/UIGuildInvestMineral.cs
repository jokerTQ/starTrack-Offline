using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using TitanUtil;

namespace Game.Gui.Component.Guild
{
	public class UIGuildInvestMineral : UIGuildInvestMaterialBase
	{
		public override void Refresh()
		{
			int num = 0;
			for (int i = 0; i < m_MaterialItems.Length; i++)
			{
				num = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Storage, (int)m_MaterialItems[i].ItemID);
				m_MaterialItems[i].TotalAmount = num;
			}
		}

		public override void SetSepith(Dictionary<int, int[]> xps)
		{
			int num = 0;
			R_DesignItemRow r_DesignItemRow = default(R_DesignItemRow);
			using (Dictionary<int, int[]>.Enumerator enumerator = xps.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (num >= m_MaterialItems.Length)
					{
						if (BR.GDeveLog)
						{
							Log.Warn("MaterialItems of UIGuildInvestMineral is less than " + xps.Count);
						}
						break;
					}
					r_DesignItemRow = RTDesignUtil.ItemForm.GetRow(enumerator.Current.Key);
					m_MaterialItems[num].gameObject.SetGoActive(bActive: true);
					m_MaterialItems[num].Init(enumerator.Current.Key, enumerator.Current.Value[0], enumerator.Current.Value[1], r_DesignItemRow.ItemName);
					num++;
				}
			}
			for (int i = num; i < m_MaterialItems.Length; i++)
			{
				m_MaterialItems[i].gameObject.SetGoActive(bActive: false);
			}
		}
	}
}

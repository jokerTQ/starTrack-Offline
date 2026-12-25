using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildInvestMaterialItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel m_ItemName;

		[SerializeField]
		private UILabel m_NowAmount;

		[SerializeField]
		private UILabel m_PayAmount;

		[SerializeField]
		private UILabel m_GetExp;

		[SerializeField]
		private UISprite m_Icon;

		private int exRate;

		private int baseCount;

		private int payAmount;

		private long nowAmount;

		private long getExp;

		private int itemID;

		public int XPRate => exRate;

		public int BaseCount => baseCount;

		public uint PayAmount => (uint)payAmount;

		public long TotalAmount
		{
			get
			{
				return nowAmount;
			}
			set
			{
				nowAmount = value;
				SetPayAmount(0);
			}
		}

		public long GetExp => getExp;

		public uint ItemID => (uint)itemID;

		public void Init(int itemId, int count, int rate, string name)
		{
			itemID = itemId;
			m_ItemName.text = $"{name}x{count}";
			exRate = rate;
			baseCount = count;
			AtlasUtil.LoadAtlas(ItemIcon.GetIconID(itemId), m_Icon);
		}

		public void SetPayAmount(int amount)
		{
			payAmount = amount;
			m_PayAmount.text = payAmount.ToString();
			m_NowAmount.text = (nowAmount - payAmount * baseCount).ToString();
			getExp = exRate * payAmount;
			m_GetExp.text = getExp.ToString();
		}
	}
}

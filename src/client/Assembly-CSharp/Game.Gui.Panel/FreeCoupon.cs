using System;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using UnityEngine;

namespace Game.Gui.Panel
{
	[Serializable]
	internal class FreeCoupon
	{
		[SerializeField]
		private UILabel m_Title;

		[SerializeField]
		private UILabel m_Amount;

		[SerializeField]
		private GameObject TokenInfo;

		[SerializeField]
		private GameObject TipInfo;

		private int mCouponID;

		private void getGounponInfo(int rowId)
		{
			R_DesignSystemDefineRow row = RTDesignUtil.SystemDefineForm.GetRow(rowId);
			if (!row.IsAvailable())
			{
				mCouponID = -1;
				TokenInfo.SetGoActive(bActive: false);
				TipInfo.SetGoActive(bActive: true);
			}
			else
			{
				mCouponID = row.DefineInt;
				R_DesignItemRow row2 = RTDesignUtil.ItemForm.GetRow(mCouponID);
				m_Title.text = row2.ItemName2;
				TokenInfo.SetGoActive(bActive: true);
				TipInfo.SetGoActive(bActive: false);
			}
		}

		public void SetCouponInfo(int dicID)
		{
			switch (dicID)
			{
			case 0:
				getGounponInfo(16);
				return;
			case 1:
				getGounponInfo(15);
				return;
			}
			mCouponID = -1;
			TokenInfo.SetGoActive(bActive: false);
			TipInfo.SetGoActive(bActive: true);
		}

		public int GetAmount()
		{
			if (mCouponID < 0)
			{
				TokenInfo.SetGoActive(bActive: false);
				TipInfo.SetGoActive(bActive: true);
				return 0;
			}
			int itemCount = SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Soul, mCouponID);
			m_Amount.text = itemCount.ToString();
			TokenInfo.SetGoActive(bActive: true);
			TipInfo.SetGoActive(bActive: false);
			return itemCount;
		}

		public void Hide()
		{
			TokenInfo.SetGoActive(bActive: false);
			TipInfo.SetGoActive(bActive: true);
		}
	}
}

using System;
using Game.Common;
using Game.Design;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIStageItem : UIPageItemBase
	{
		private Action<R_DesignExpeditionRow> onClickItemCB;

		[SerializeField]
		private UILabel nameLabel;

		[SerializeField]
		private UILabel lvLabel;

		[SerializeField]
		private UIButton uiButton;

		private R_DesignExpeditionRow expeditionRow;

		public void Init()
		{
			EventDelegate.Add(uiButton.onClick, CbOnClickItem);
		}

		public void SetContent(R_DesignExpeditionRow expeditionRow)
		{
			this.expeditionRow = expeditionRow;
			lvLabel.text = expeditionRow.SectionLV.ToString();
			nameLabel.text = CommonUtil.GetText(expeditionRow.NameID);
		}

		public void AddOnClickStateItemCB(Action<R_DesignExpeditionRow> callback)
		{
			onClickItemCB = (Action<R_DesignExpeditionRow>)Delegate.Combine(onClickItemCB, callback);
		}

		private void CbOnClickItem()
		{
			onClickItemCB(expeditionRow);
		}
	}
}

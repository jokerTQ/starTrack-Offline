using System;
using Game.Design;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.Explore
{
	public class UIExploreStage : UICabinSubUIBase
	{
		[SerializeField]
		private UITweener[] showTweeners;

		[SerializeField]
		private StagePageContent pageContent;

		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		[SerializeField]
		private UILabel curWorldNameLabel;

		[SerializeField]
		private UIWorldIDBtn[] worldBtn;

		private UIWorldIDBtn curSelectingWorldBtn;

		public void Init()
		{
			InitBase();
			parentObj.SetGoActive(bActive: true);
			Hide();
			for (int i = 0; i < worldBtn.Length; i++)
			{
				worldBtn[i].Init();
				worldBtn[i].AddOnClickWorldBtnCB(SetPageContent);
			}
			pageContent.Init();
			pageSwitcher.AddPageClickCallback(pageContent.CbForwardPage, pageContent.CbBackWardPage);
		}

		public override void Show()
		{
			if (!base.IsShowing)
			{
				SetPageContent(curSelectingWorldBtn);
				base.Show();
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].PlayForward();
				}
			}
		}

		public override void Hide()
		{
			if (base.IsShowing)
			{
				base.Hide();
				for (int i = 0; i < showTweeners.Length; i++)
				{
					showTweeners[i].ResetToBeginning();
				}
			}
		}

		public void AddOnClickStateItemCB(Action<R_DesignExpeditionRow> callback)
		{
			pageContent.AddOnClickStateItemCB(callback);
		}

		private void SetPageContent(UIWorldIDBtn worldIDBtn)
		{
			if (worldIDBtn != null)
			{
				curSelectingWorldBtn = worldIDBtn;
				curWorldNameLabel.text = worldIDBtn.WorldName;
				pageContent.SetContent((uint)curSelectingWorldBtn.WorldID);
			}
			else
			{
				pageContent.SetContent(1u);
			}
			pageSwitcher.SetPageInfo(1, pageContent.MaxPages);
		}
	}
}

using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerJournal.ContentPage;
using Game.Player.General;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelJournalManual : PanelBase
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _content;

		[SerializeField]
		private UISprite _picture;

		[SerializeField]
		private UIButton _goToUrl;

		[SerializeField]
		private UICustomGrid _manualGrid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UIManualTabItem _manualTabItem;

		[SerializeField]
		private UICustomScrollView _listScrollView;

		private List<UIManualTabItem> _manualTabItemList;

		public static int indexNow;

		protected override void OnPanelAwake()
		{
			EventDelegate.Add(_goToUrl.onClick, onClick_Goto);
			_manualTabItemList = new List<UIManualTabItem>();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			indexNow = 0;
			if (_manualTabItemList.Count == 0)
			{
				List<int> list = R_DesignTutorialForm.SortMap.Keys.ToList();
				list.Sort();
				for (int i = 0; i < list.Count; i++)
				{
					int sort = list[i];
					R_DesignTutorialRow tutDataBySort = RTDesignUtil.TutorialForm.GetTutDataBySort(sort);
					if (tutDataBySort.Show)
					{
						AddAchievementTabItem(tutDataBySort.Id, tutDataBySort.Tab);
						if (indexNow == 0 && tutDataBySort.IsAvailable())
						{
							indexNow = tutDataBySort.Id;
						}
					}
				}
				if (indexNow == 0)
				{
					indexNow = 1;
				}
			}
			_setCurRow();
			_updateUI();
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		private void _setCurRow()
		{
			R_DesignTutorialRow row = RTDesignUtil.TutorialForm.GetRow(indexNow);
			if (row.IsAvailable())
			{
				PanelUtilityTutorial.tutRow = row;
			}
		}

		private void _updateUI()
		{
			if (PanelUtilityTutorial.tutRow.IsAvailable())
			{
				R_DesignTextForm textForm = RTDesignUtil.TextForm;
				R_DesignTextRow row = textForm.GetRow(PanelUtilityTutorial.tutRow.Title);
				_title.text = row.Text;
				row = textForm.GetRow(PanelUtilityTutorial.tutRow.Content);
				_content.text = row.Text;
				R_DesignSpriteRow row2 = RTDesignUtil.SpriteForm.GetRow(PanelUtilityTutorial.tutRow.Picture);
				if (row2.IsAvailable())
				{
					AtlasUtil.LoadAtlas(row2.Atlas, row2.Sprite, _picture);
					_scrollView.ResetPosition();
				}
			}
		}

		private void AddAchievementTabItem(int tabID, int textID)
		{
			GameObject gameObject = ((_manualTabItemList.Count != 0) ? _manualGrid.gameObject.AddChild(_manualTabItem.gameObject) : _manualTabItem.gameObject);
			UIManualTabItem component = gameObject.GetComponent<UIManualTabItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIManualTabItem' in gameobject");
				return;
			}
			component.gameObject.SetGoActive(bActive: true);
			string key = tabID.ToString();
			bool flag = SingletonBase<PlayerGeneral>.Instance.Tutorial.ContainsKey(key) && SingletonBase<PlayerGeneral>.Instance.Tutorial[key] == 1;
			component.SetInfo(tabID, textID, flag);
			if (flag)
			{
				component.SetTabOnClickAction(AchievementTabItemOnClick);
			}
			_manualTabItemList.Add(component);
		}

		public void AchievementTabItemOnClick(int tabID)
		{
			indexNow = tabID;
			_setCurRow();
			_updateUI();
		}

		public void SetScrollViewValue()
		{
			int num = 0;
			float num2 = 0f;
			for (int i = 0; i < _manualTabItemList.Count; i++)
			{
				if (indexNow == _manualTabItemList[i].TabID)
				{
					num = i;
				}
			}
			float num3 = (float)num / (float)_manualGrid.GetItemCount();
			num2 = ((num3 >= 0.9f) ? 1f : ((!(num3 <= 0.1f)) ? num3 : 0f));
			_listScrollView.SetDragAmount(0f, num2, updateScrollbars: true);
		}

		private void onClick_Goto()
		{
			CommonUtil.ShowRedirectMsg(PanelUtilityTutorial.tutRow.Url);
		}
	}
}

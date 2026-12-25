using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.General;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIJournalManual : MonoBehaviour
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
		private UIManualTabItem _manualTabItem;

		private List<UIManualTabItem> _manualTabItemList;

		public static int indexNow;

		private void Awake()
		{
			EventDelegate.Add(_goToUrl.onClick, onClick_Goto);
			_manualTabItemList = new List<UIManualTabItem>();
		}

		private void OnEnable()
		{
			indexNow = 1;
			if (_manualTabItemList.Count == 0)
			{
				List<int> list = R_DesignTutorialForm.SortMap.Keys.ToList();
				list.Sort();
				for (int i = 0; i < list.Count; i++)
				{
					int sort = list[i];
					R_DesignTutorialRow tutDataBySort = RTDesignUtil.TutorialForm.GetTutDataBySort(sort);
					AddAchievementTabItem(tutDataBySort.Id, tutDataBySort.Tab);
				}
			}
			_setCurRow();
			_updateUI();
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
				R_DesignTextRow row = RTDesignUtil.TextForm.GetRow(PanelUtilityTutorial.tutRow.Title);
				_title.text = row.Text;
				row = RTDesignUtil.TextForm.GetRow(PanelUtilityTutorial.tutRow.Content);
				_content.text = row.Text;
				R_DesignSpriteRow row2 = RTDesignUtil.SpriteForm.GetRow(PanelUtilityTutorial.tutRow.Picture);
				if (row2.IsAvailable())
				{
					AtlasUtil.LoadAtlas(row2.Atlas, row2.Sprite, _picture);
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

		private void AchievementTabItemOnClick(int tabID)
		{
			indexNow = tabID;
			_setCurRow();
			_updateUI();
		}

		private void onClick_Goto()
		{
			CommonUtil.ShowRedirectMsg(PanelUtilityTutorial.tutRow.Url);
		}
	}
}

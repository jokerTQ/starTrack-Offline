using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Gui.Panel;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Tutorial
{
	public class UIBookTutorial : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _content;

		[SerializeField]
		private UISprite _picture;

		[SerializeField]
		private UILabel _page;

		[SerializeField]
		private UIButton _close;

		[SerializeField]
		private UIButton _goToUrl;

		private int _maxPage;

		private Queue<int> tutorialQueue = new Queue<int>();

		private void Awake()
		{
			EventDelegate.Add(_goToUrl.onClick, onClick_Goto);
			EventDelegate.Add(_close.onClick, onClick_Close);
		}

		private void OnEnable()
		{
			_updateUI();
		}

		private void _updateUI()
		{
			if (PanelUtilityTutorial.tutRow.IsAvailable())
			{
				_page.text = _maxPage - tutorialQueue.Count + "/" + _maxPage;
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

		private void onClick_Goto()
		{
			CommonUtil.ShowRedirectMsg(PanelUtilityTutorial.tutRow.Url);
		}

		private void _nextPage(int add)
		{
		}

		private void onClick_Close()
		{
			if (tutorialQueue.Count == 0)
			{
				BR.GCorePanelMgr.ClosePanel("panel_utility_tutorial");
			}
			else
			{
				CheckTutorialQueue();
			}
		}

		public void PushToTutorialQueue(int tutorialID)
		{
			tutorialQueue.Enqueue(tutorialID);
			PanelUtilityTutorial panel = BR.GCorePanelMgr.GetPanel<PanelUtilityTutorial>();
			if (panel != null && !panel.IsActive)
			{
				_maxPage = 1;
				CheckTutorialQueue();
			}
			else
			{
				_maxPage++;
				_page.text = "1/" + _maxPage;
			}
		}

		public void CheckTutorialQueue()
		{
			if (RTDesignUtil.TutorialForm == null)
			{
				return;
			}
			PanelUtilityTutorial panel = BR.GCorePanelMgr.GetPanel<PanelUtilityTutorial>();
			if (panel == null || tutorialQueue.Count == 0)
			{
				return;
			}
			int iRowId = tutorialQueue.Dequeue();
			R_DesignTutorialRow row = RTDesignUtil.TutorialForm.GetRow(iRowId);
			if (row.IsAvailable())
			{
				PanelUtilityTutorial.tutRow = row;
				if (panel.IsActive)
				{
					_updateUI();
				}
				else
				{
					BR.GCorePanelMgr.OpenPanel("panel_utility_tutorial");
				}
			}
		}
	}
}

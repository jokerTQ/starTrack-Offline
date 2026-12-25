using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Gui.UIBasse;
using Game.Player.TrainingEvent;
using UnityEngine;

namespace Game.Gui.Component.Drop
{
	public class UItemSourceSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UILabel _sourceName;

		private UItemSourceList _uitemSourceList;

		private int _trainingDesingID;

		private R_DesignTrainingEventRow _row;

		protected override void ShowData(bool isUpdate)
		{
			_uitemSourceList = uIStableListBase.GetComponent<UItemSourceList>();
			_trainingDesingID = _uitemSourceList.trainingIDs[slotIndex];
			_row = RTDesignUtil.TrainingEventForm.GetRow(_trainingDesingID);
			if (TrainingEventUtil.IsStageBrowsable(_trainingDesingID))
			{
				_sourceName.supportEncoding = true;
				_sourceName.text = "[u]" + _row.GetDropSourceName() + "[/u]";
				_sourceName.alpha = 1f;
				if (_sourceName.gameObject.GetComponent<BoxCollider>() == null)
				{
					_sourceName.gameObject.AddComponent<BoxCollider>();
				}
				UIButton uIButton = _sourceName.gameObject.GetComponent<UIButton>();
				if (uIButton == null)
				{
					uIButton = _sourceName.gameObject.AddComponent<UIButton>();
				}
				EventDelegate.Add(uIButton.onClick, OnClick);
				_sourceName.ResizeCollider();
			}
			else
			{
				_sourceName.supportEncoding = true;
				_sourceName.text = _row.GetDropSourceName();
				_sourceName.alpha = 0.5f;
			}
		}

		private void OnClick()
		{
			BR.GCorePanelMgr.LaunchPanel("panel_quickbattle", PanelAnchor.Center, OnDistrictLaunchedPanelQuickBattle, PanelControlOption.ActivePanel);
		}

		private void OnDistrictLaunchedPanelQuickBattle(PanelRes resObj, ExceptionBase resException, object[] args)
		{
			PanelQuickBattle panelQuickBattle = resObj as PanelQuickBattle;
			panelQuickBattle.SwitchToStageItem(_trainingDesingID);
		}
	}
}

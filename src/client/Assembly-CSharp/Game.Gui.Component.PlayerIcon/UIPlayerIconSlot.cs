using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.BracerJournal.ContentPage;
using Game.Gui.UIBasse;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.PlayerIcon
{
	public class UIPlayerIconSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UISprite _playerIconSprite;

		private UIPlayerIconList _uiPlayerIconList;

		private int _iconDesignID;

		private void Awake()
		{
			UIEventListener.Get(base.gameObject).onClick = OnOwnButtonClick;
		}

		protected override void ShowData(bool isUpdate)
		{
			_uiPlayerIconList = uIStableListBase.GetComponent<UIPlayerIconList>();
			int realDataIndex = _uiPlayerIconList.uiPage.GetRealDataIndex(slotIndex);
			List<int> iconDesignIDList = GetIconDesignIDList();
			if (realDataIndex >= iconDesignIDList.Count)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			_iconDesignID = iconDesignIDList[realDataIndex];
			SingletonBase<PlayerGeneral>.Instance.ShowIconSprite(_iconDesignID, _playerIconSprite);
		}

		private void OnOwnButtonClick(GameObject go)
		{
			UICardProfile component = _uiPlayerIconList.GetListController().GetComponent<UICardProfile>();
			component.ChangeIcon(_iconDesignID);
			_uiPlayerIconList.Close(null);
		}

		private List<int> GetIconDesignIDList()
		{
			return _uiPlayerIconList.GetIconDesignIDList();
		}
	}
}

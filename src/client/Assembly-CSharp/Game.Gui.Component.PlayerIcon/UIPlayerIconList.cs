using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.UIBasse;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.PlayerIcon
{
	public class UIPlayerIconList : UIAutoCreateListBase
	{
		private const int PLAYER_ICON_PAGE_MAX = 12;

		public UIPage uiPage;

		private List<int> _iconSpriteIDList = new List<int>();

		private List<int> _iconDesignIDList = new List<int>();

		public void OpenPanel(GameObject listController)
		{
			base.gameObject.SetGoActive(bActive: true);
			SingletonBase<PlayerRole>.Instance.GetRecords();
			SingletonBase<PlayerRole>.Instance.showPlayerIconsAction = ShowPlayerIcons;
			base.listController = listController;
		}

		private void SetIconNameList(List<int> charsRecords)
		{
			_iconSpriteIDList.Clear();
			_iconDesignIDList.Clear();
			for (int i = 0; i < charsRecords.Count; i++)
			{
				int num = charsRecords[i];
				if (num != 0)
				{
					R_DesignRoleModelInfoRow row = RTDesignUtil.RoleModelInfoForm.GetRow(num);
					if (!_iconSpriteIDList.Contains(row.Portrait110))
					{
						_iconSpriteIDList.Add(row.Portrait110);
						_iconDesignIDList.Add(num);
					}
				}
			}
		}

		private void ShowPlayerIcons()
		{
			List<int> list = SingletonBase<PlayerRole>.Instance.GetCharsRecords();
			if (list == null)
			{
				list = new List<int>();
			}
			SetIconNameList(list);
			uiPage.Init(12, _iconSpriteIDList.Count, OnPageChange);
			ShowData(12);
		}

		public override void Close(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
			SingletonBase<PlayerRole>.Instance.showPlayerIconsAction = null;
		}

		private void OnPageChange()
		{
			ShowData(12);
		}

		public List<int> GetIconDesignIDList()
		{
			return _iconDesignIDList;
		}
	}
}

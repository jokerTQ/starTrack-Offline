using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.UIBasse;
using Game.Pandora;

namespace Game.Gui.Component.Login
{
	public class UIBulletinLoginList : UICustomListBase
	{
		public int SelectIndex;

		private UIBulletinLoginItem[] items;

		private void Awake()
		{
			ShowData((SingletonBase<PandoraManager>.Instance.BoardList != null) ? SingletonBase<PandoraManager>.Instance.BoardList.Count : 0, 7);
			InitItems();
		}

		protected override void OnDestroy()
		{
			items = null;
			base.OnDestroy();
		}

		private void InitItems()
		{
			if (items == null)
			{
				items = new UIBulletinLoginItem[itemList.Length];
			}
			for (int i = 0; i < itemList.Length; i++)
			{
				if (items[i] == null)
				{
					items[i] = itemList[i].GetComponent<UIBulletinLoginItem>();
				}
			}
			ClickDefaultItem();
		}

		public void UpdateSelected(int idx)
		{
			SelectIndex = idx;
			for (int i = 0; i < items.Length; i++)
			{
				items[i].SetSelected();
			}
		}

		public void ClickDefaultItem()
		{
			if (itemList != null && itemList.Length > 0)
			{
				itemList[0].GetComponent<UIBulletinLoginItem>().ClickItem();
			}
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIBulletinLoginItem component = scrollViewItem.GetComponent<UIBulletinLoginItem>();
			List<PandoraBoardData> boardList = SingletonBase<PandoraManager>.Instance.BoardList;
			component.SetItem(idx, boardList[idx].titleType, boardList[idx].title);
		}
	}
}

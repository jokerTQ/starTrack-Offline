using System;
using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Gui.Panel;
using Game.Item;
using UnityEngine;

namespace Game.Gui.Component.Camping
{
	public class UICampFriendship : MonoBehaviour
	{
		private const int PAGE_ITEM_AMOUNT = 7;

		[SerializeField]
		private UILabel presentInfo;

		[SerializeField]
		private UILabel tipNoPresent;

		[SerializeField]
		private UILabel txtPage;

		[SerializeField]
		private GameObject[] mBtnPageSwitch;

		[SerializeField]
		private UICampRoleInteraction uiRoleInteraction;

		[SerializeField]
		private UICampFriendshipItem[] mPresentArray;

		private int maxPage;

		private int currentPage;

		private int currentItemID;

		private List<ItemStruct> presentList;

		private R_DesignItemForm itemTable;

		public List<ItemStruct> ResourceList
		{
			get
			{
				return presentList;
			}
			set
			{
				if (value == null)
				{
					presentList = new List<ItemStruct>();
				}
				else
				{
					presentList = new List<ItemStruct>(value.ToArray());
				}
			}
		}

		public void Init()
		{
			if (itemTable == null)
			{
				itemTable = RTDesignUtil.ItemForm;
			}
			calculateMaxPage();
			refreshPresents();
		}

		private void refreshPresents()
		{
			int num = 0;
			int i = currentPage * 7;
			ItemStruct itemStruct = null;
			resetPage();
			for (; i < presentList.Count; i++)
			{
				int amount = presentList[i].Amount;
				itemStruct = itemTable.GetItemStruct(presentList[i].Id, bClone: false);
				if (itemStruct != null)
				{
					mPresentArray[num].SetInfo(itemStruct.Id, itemStruct.Icon, itemStruct.ItemName, amount.ToString());
					mPresentArray[num].Index = i;
					mPresentArray[num].gameObject.SetGoActive(bActive: true);
					num++;
				}
				if (num >= 7)
				{
					break;
				}
			}
			txtPage.text = $"{currentPage + 1} / {maxPage}";
		}

		private void calculateMaxPage()
		{
			int num = presentList.Count + 6;
			maxPage = num / 7;
			if (maxPage <= 0)
			{
				maxPage = 1;
			}
			if (currentPage >= maxPage)
			{
				currentPage = maxPage - 1;
			}
			txtPage.text = $"{currentPage + 1} / {maxPage}";
			if (presentList.Count > 0)
			{
				tipNoPresent.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				tipNoPresent.gameObject.SetGoActive(bActive: true);
			}
		}

		private void resetPage()
		{
			for (int i = 0; i < mPresentArray.Length; i++)
			{
				mPresentArray[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void onSend_Present(UnitSettingOption[] settingOption)
		{
			uiRoleInteraction.OnSend_Present(currentItemID);
		}

		private void onClick_Present(GameObject go)
		{
			int index = go.GetComponent<UICampFriendshipItem>().Index;
			currentItemID = presentList[index].Id;
			ItemStruct itemStruct = itemTable.GetItemStruct(currentItemID, bClone: false);
			string text = string.Empty;
			if (itemStruct != null)
			{
				text = itemStruct.ItemName;
			}
			BR.GSceneMgr.ShowConfirmCacelMsg(7905, onSend_Present, null, UnitSettingOption.TextFormatParam(text));
		}

		private void onHover_Present(GameObject go, bool isHover)
		{
			int index = go.GetComponent<UICampFriendshipItem>().Index;
			ItemStruct itemStruct = itemTable.GetItemStruct(presentList[index].Id, bClone: false);
			presentInfo.text = $"{itemStruct.Note1}\n{itemStruct.Note2}";
		}

		private void onClick_PageSwitch(GameObject go)
		{
			int num = 0;
			int num2 = maxPage - 1;
			if (num2 > 0)
			{
				num = ((Array.IndexOf(mBtnPageSwitch, go) != 0) ? ((currentPage + 1) % maxPage) : ((currentPage + num2) % maxPage));
				currentPage = num;
				refreshPresents();
			}
		}

		private void Awake()
		{
			UIEventListener.Get(mBtnPageSwitch[0].gameObject).onClick = onClick_PageSwitch;
			UIEventListener.Get(mBtnPageSwitch[1].gameObject).onClick = onClick_PageSwitch;
			for (int i = 0; i < mPresentArray.Length; i++)
			{
				UIEventListener.Get(mPresentArray[i].gameObject).onClick = onClick_Present;
				UIEventListener.Get(mPresentArray[i].gameObject).onHover = onHover_Present;
			}
		}
	}
}

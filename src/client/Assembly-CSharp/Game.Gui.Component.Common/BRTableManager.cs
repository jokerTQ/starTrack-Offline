using System.Collections.Generic;
using Game.Gui.Component.Chatroom;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[RequireComponent(typeof(UITable))]
	[RequireComponent(typeof(UIEventListener))]
	public class BRTableManager : MonoBehaviour
	{
		public delegate void onclickItem(GameObject go);

		[SerializeField]
		private int MaxAmount;

		[SerializeField]
		private UIScrollView mUIScrollView;

		[SerializeField]
		private UITable mUITable;

		[SerializeField]
		private GameObject mItem;

		private int index;

		private List<GameObject> itemList;

		public onclickItem OnClick_Item;

		private void Start()
		{
			if (mUITable == null)
			{
				mUITable = GetComponent<UITable>();
			}
			index = 0;
		}

		public GameObject AddNewItem()
		{
			if (itemList == null)
			{
				itemList = new List<GameObject>();
			}
			GameObject gameObject = null;
			if (itemList.Count < MaxAmount)
			{
				gameObject = Object.Instantiate(mItem) as GameObject;
				UIEventListener.Get(gameObject).onClick = SendItemMessage;
				itemList.Add(gameObject);
			}
			else
			{
				gameObject = itemList[0];
				itemList.Remove(gameObject);
				itemList.Insert(itemList.Count, gameObject);
			}
			gameObject.name = "Msg_" + index;
			gameObject.transform.parent = base.gameObject.transform;
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetGoActive(bActive: true);
			index++;
			mUIScrollView.Scroll(-0.001f);
			return gameObject;
		}

		public void Reposition()
		{
			mUITable.Reposition();
		}

		public void RemoveAllChildren()
		{
			itemList.Clear();
			mUITable.transform.DestroyChildren();
		}

		public void Reset()
		{
			index = 0;
			List<Transform> childList = mUITable.GetChildList();
			for (int i = 0; i < childList.Count; i++)
			{
				childList[i].gameObject.SetGoActive(bActive: false);
			}
		}

		public void RefreshScroll()
		{
			if (itemList == null)
			{
				return;
			}
			int scrollPanelSize = GetScrollPanelSize();
			int count = itemList.Count;
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = itemList[i];
				if (gameObject != null && gameObject.activeSelf)
				{
					UIChatroomMessageItem component = gameObject.GetComponent<UIChatroomMessageItem>();
					component.SetCommentWidth(scrollPanelSize);
				}
			}
			mUIScrollView.Scroll(-0.001f);
		}

		public int GetScrollPanelSize()
		{
			if (mUIScrollView != null)
			{
				if (mUIScrollView.movement == UIScrollView.Movement.Vertical)
				{
					return (int)mUIScrollView.gameObject.GetComponent<UIPanel>().clipRange.z;
				}
				return (int)mUIScrollView.gameObject.GetComponent<UIPanel>().clipRange.w;
			}
			return 625;
		}

		private void SendItemMessage(GameObject go)
		{
			if (OnClick_Item != null)
			{
				OnClick_Item(go);
			}
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.UIBasse
{
	public abstract class UIAutoCreateListBase : MonoBehaviour
	{
		public UIAutoCreateItemBase slotBase;

		public Transform anchorTrans;

		public string anchorName = "anchor_";

		public Transform slotParent;

		[SerializeField]
		protected GameObject _closeBtn;

		protected List<UIAutoCreateItemBase> slotList = new List<UIAutoCreateItemBase>();

		protected GameObject listController;

		private void Awake()
		{
			if (_closeBtn != null)
			{
				UIEventListener.Get(_closeBtn).onClick = Close;
			}
			OnListAwake();
		}

		private void OnDestroy()
		{
			if (slotList != null && slotList.Count > 0)
			{
				slotList.Clear();
			}
			slotList = null;
		}

		protected virtual void OnListAwake()
		{
		}

		public void ShowData(int slotCount, GameObject listController = null)
		{
			base.gameObject.SetGoActive(bActive: true);
			if (listController != null)
			{
				this.listController = listController;
			}
			if (slotParent == null)
			{
				slotParent = base.transform;
			}
			if (anchorTrans != null)
			{
				slotParent.position = anchorTrans.position;
				anchorTrans.gameObject.SetGoActive(bActive: false);
			}
			for (int i = 0; i < slotList.Count; i++)
			{
				slotList[i].gameObject.SetGoActive(bActive: false);
			}
			for (int j = 0; j < slotCount; j++)
			{
				if (j >= slotList.Count)
				{
					CreatSlot(j);
				}
				else
				{
					UpdateSlot(j);
				}
			}
			UIGrid component = slotParent.GetComponent<UIGrid>();
			if (component != null)
			{
				component.Reposition();
			}
			slotBase.gameObject.SetGoActive(bActive: false);
		}

		protected void CreatSlot(int slotIndex)
		{
			GameObject gameObject = Object.Instantiate(slotBase.gameObject) as GameObject;
			gameObject.transform.parent = slotParent;
			gameObject.transform.localScale = Vector3.one;
			gameObject.name = GetSlotObjName(slotIndex);
			if (anchorTrans != null)
			{
				string text = $"{anchorName}{slotIndex}";
				Transform transform = anchorTrans.FindChild(text);
				gameObject.transform.localPosition = transform.transform.localPosition;
			}
			UIAutoCreateItemBase component = gameObject.GetComponent<UIAutoCreateItemBase>();
			component.InitAndShow(this, slotIndex, isUpdate: false);
			slotList.Add(component);
		}

		protected void UpdateSlot(int slotIndex)
		{
			slotList[slotIndex].InitAndShow(this, slotIndex, isUpdate: true);
		}

		protected string GetSlotObjName(int slotIndex)
		{
			string[] array = slotBase.name.Split('_');
			return $"{array[0]}_{slotIndex}";
		}

		public virtual void Close(GameObject go)
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		public GameObject GetSlotObj(int slotIndex)
		{
			return slotList[slotIndex].gameObject;
		}

		public GameObject GetListController()
		{
			if (listController == null)
			{
				Debug.LogError("請在 ShowData 時設定 _listController");
				return null;
			}
			return listController;
		}
	}
}

using System;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.CharExchange
{
	[Serializable]
	public class UICharExchangeSort : MonoBehaviour
	{
		[SerializeField]
		private UILabel mSortType;

		[SerializeField]
		private GameObject mBtnPower;

		[SerializeField]
		private GameObject[] mBtnSortting;

		[SerializeField]
		private PanelCharExchange uiPanel;

		[SerializeField]
		private bool ascending = true;

		[SerializeField]
		private SortType sortType;

		private void onClick_Sorting(GameObject go)
		{
			int id = (int)(sortType = (SortType)Array.IndexOf(mBtnSortting, go));
			mSortType.text = go.GetComponentInChildren<UILabel>().text;
			uiPanel.SortShop(id, ascending);
		}

		private void onClick_Ascend(GameObject go)
		{
			ascending = !ascending;
			uiPanel.SortShop((int)sortType, ascending);
		}

		private void Awake()
		{
			UIEventListener.Get(mBtnPower).onClick = onClick_Ascend;
			for (int i = 0; i < mBtnSortting.Length; i++)
			{
				UIEventListener.Get(mBtnSortting[i]).onClick = onClick_Sorting;
			}
		}
	}
}

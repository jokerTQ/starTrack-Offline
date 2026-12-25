using System.Collections.Generic;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSumAttrs : MonoBehaviour
	{
		[SerializeField]
		private UIStarplateSumAttrSlot[] attrSlots;

		[SerializeField]
		private GameObject _closeBtn;

		private void Awake()
		{
			attrSlots = base.transform.GetComponentsInChildren<UIStarplateSumAttrSlot>();
		}

		public void ShowData(Dictionary<int, AttrSumData> attrSumList)
		{
			base.gameObject.SetActive(value: true);
			for (int i = 0; i < attrSlots.Length; i++)
			{
				UIStarplateSumAttrSlot uIStarplateSumAttrSlot = attrSlots[i];
				uIStarplateSumAttrSlot.ShowData(attrSumList);
			}
		}
	}
}

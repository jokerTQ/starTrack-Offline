using System.Collections.Generic;
using Game.Player.Role;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarplateSumAttrSlot : MonoBehaviour
	{
		[SerializeField]
		public RoleAttribute attr;

		[SerializeField]
		private UILabel attrValue;

		[SerializeField]
		private UILabel attrType;

		public void ShowData(Dictionary<int, AttrSumData> attrSumList)
		{
			attrValue.text = "0";
			attrType.text = attr.ToString().ToUpper();
			foreach (KeyValuePair<int, AttrSumData> attrSum in attrSumList)
			{
				AttrSumData value = attrSum.Value;
				if (value.id == (int)attr)
				{
					attrValue.text = value.value.ToString();
					break;
				}
			}
		}
	}
}

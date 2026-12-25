using System.Collections.Generic;
using Game.Gui.UIBasse;
using Game.Player.Common;
using Game.Player.Role;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneStrengthenResultList : UIAutoCreateListBase
	{
		[SerializeField]
		private GameObject _noAttrGapMsg;

		private List<ShowGapData> _attrGapList = new List<ShowGapData>();

		public void ShowLvUpResult(StarStoneData strengthenStoneBefore, StarStoneData newStarStoneData)
		{
			base.gameObject.SetActive(value: true);
			_attrGapList.Clear();
			Dictionary<int, int> elementSumList = newStarStoneData.elementSumList;
			Dictionary<int, int> elementSumList2 = strengthenStoneBefore.elementSumList;
			using (Dictionary<int, int>.Enumerator enumerator = elementSumList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					int num = elementSumList2[key];
					if (num != value)
					{
						ShowGapData showGapData = new ShowGapData();
						showGapData.elementType = key;
						showGapData.elementGap = value - num;
						showGapData.elementNewValue = value;
						_attrGapList.Add(showGapData);
					}
				}
			}
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> attrs = strengthenStoneBefore.GetAttrs();
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> attrs2 = newStarStoneData.GetAttrs();
			using (Dictionary<RoleAttribute, Dictionary<ValueType, int>>.Enumerator enumerator2 = attrs2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					RoleAttribute key2 = enumerator2.Current.Key;
					Dictionary<ValueType, int> value2 = enumerator2.Current.Value;
					using (Dictionary<ValueType, int>.Enumerator enumerator3 = value2.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							ValueType key3 = enumerator3.Current.Key;
							int value3 = enumerator3.Current.Value;
							ShowGapData showGapData2 = new ShowGapData();
							AttrData attrData = new AttrData();
							attrData.roleAttribute = key2;
							attrData.valueType = key3;
							attrData.value = value3;
							showGapData2.newAttrData = attrData;
							if (attrs.ContainsKey(key2))
							{
								Dictionary<ValueType, int> dictionary = attrs[key2];
								if (dictionary.ContainsKey(key3))
								{
									int num2 = dictionary[key3];
									if (num2 != value3)
									{
										showGapData2.attrValueGap = value3 - num2;
										_attrGapList.Add(showGapData2);
									}
								}
								else
								{
									showGapData2.attrValueGap = value3;
									_attrGapList.Add(showGapData2);
								}
							}
							else
							{
								showGapData2.attrValueGap = value3;
								_attrGapList.Add(showGapData2);
							}
						}
					}
				}
			}
			_noAttrGapMsg.SetGoActive(_attrGapList.Count == 0);
			ShowData(_attrGapList.Count);
		}

		public ShowGapData GetAttrGapData(int slotIndex)
		{
			return _attrGapList[slotIndex];
		}
	}
}

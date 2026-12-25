using System.Collections.Generic;
using Game.Gui.UIBasse;
using TitanUtil;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneElementList : UIAutoCreateListBase
	{
		private Dictionary<int, int> _valuableElementSumList;

		private List<int> _elementTypeList = new List<int>();

		public void Init(Dictionary<int, int> valuableElementSumList)
		{
			_valuableElementSumList = valuableElementSumList;
			_elementTypeList.Clear();
			_elementTypeList.AddRange(_valuableElementSumList.Keys);
		}

		public int GetElementTypeByIndex(int index)
		{
			if (index >= _elementTypeList.Count)
			{
				Log.Error("index = {0}, 超過 elementTypeList 的size = {1}", index, _elementTypeList.Count);
				return 0;
			}
			return _elementTypeList[index];
		}

		public int GetValuableElementValue(int elementType)
		{
			if (!_valuableElementSumList.ContainsKey(elementType))
			{
				Log.Error("elementType = {0}, 無此type 資料", elementType);
				return 0;
			}
			return _valuableElementSumList[elementType];
		}

		public bool IsFinalValuableElement(int index)
		{
			if (index + 1 == _elementTypeList.Count)
			{
				return true;
			}
			return false;
		}
	}
}

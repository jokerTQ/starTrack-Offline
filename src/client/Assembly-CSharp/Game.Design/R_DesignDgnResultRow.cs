using System.Collections.Generic;
using System.Text;
using Defines;
using Dungeon2;
using Game.Core.Common;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignDgnResultRow : IDesignRTRow
	{
		private BytesString _giftString;

		private BytesString _giftCardName;

		private int _id;

		private Dictionary<DgnResultPrizeType, List<int>> _prizeList;

		private Dictionary<DgnResultPrizeType, string> _prizeStringList;

		private bool _mbIsAvailable;

		public string GiftCardName => _giftCardName.ToString();

		public int Id => _id;

		public string GiftListString => _prizeStringList[DgnResultPrizeType.Gift];

		public R_DesignDgnResultRow(byte[] aryBys, ref int iPos)
		{
			_giftString = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_giftCardName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_prizeList = new Dictionary<DgnResultPrizeType, List<int>>();
			_prizeStringList = new Dictionary<DgnResultPrizeType, string>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void Dispose()
		{
			if (_prizeList != null)
			{
				using (Dictionary<DgnResultPrizeType, List<int>>.ValueCollection.Enumerator enumerator = _prizeList.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current != null && enumerator.Current.Count > 0)
						{
							enumerator.Current.Clear();
						}
					}
				}
				_prizeList.Clear();
				_prizeList = null;
			}
			if (_prizeStringList != null && _prizeStringList.Count > 0)
			{
				_prizeStringList.Clear();
			}
		}

		public void OnParsed()
		{
			ParsePrizeList(DgnResultPrizeType.Gift, _giftString.ToString());
			ParsePrizeString(DgnResultPrizeType.Gift);
		}

		public string GetPrizeString(DgnResultPrizeType type)
		{
			if (!_prizeStringList.ContainsKey(type))
			{
				return string.Empty;
			}
			return _prizeStringList[type];
		}

		private void ParsePrizeList(DgnResultPrizeType type, string parseStr)
		{
			if (!_prizeList.ContainsKey(type))
			{
				_prizeList[type] = new List<int>();
			}
			if (parseStr == string.Empty)
			{
				return;
			}
			string[] array = parseStr.Split(',');
			List<int> list = _prizeList[type];
			for (int i = 0; i < array.Length; i++)
			{
				int num = int.Parse(array[i]);
				if (num != 0 && !list.Contains(num))
				{
					list.Add(num);
				}
			}
		}

		private void ParsePrizeString(DgnResultPrizeType type)
		{
			if (type == DgnResultPrizeType.Gift)
			{
				SaveGiftString();
			}
			else
			{
				SaveExploreString(type);
			}
		}

		private void SaveGiftString()
		{
			string empty = string.Empty;
			List<string> list = new List<string>();
			List<int> list2 = _prizeList[DgnResultPrizeType.Gift];
			R_DesignGiftboxForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignGiftboxForm>();
			R_DesignItemForm binForm2 = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignItemForm>();
			Dictionary<int, bool> giftCurrencyPrize = InitCurrencyTable();
			for (int i = 0; i < list2.Count; i++)
			{
				if (binForm.HasRow(list2[i]))
				{
					R_DesignGiftboxRow row = binForm.GetRow(list2[i]);
					CheckCurrencyAsPrize(row, giftCurrencyPrize);
					list.AddRange(GetGiftItemList(row, binForm2, list));
				}
			}
			empty = BuildGiftString(giftCurrencyPrize, list);
			_prizeStringList[DgnResultPrizeType.Gift] = empty;
		}

		private Dictionary<int, bool> InitCurrencyTable()
		{
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			dictionary.Add(1000, value: false);
			dictionary.Add(1001, value: false);
			dictionary.Add(1002, value: false);
			dictionary.Add(1003, value: false);
			dictionary.Add(1004, value: false);
			dictionary.Add(1005, value: false);
			dictionary.Add(1006, value: false);
			dictionary.Add(1007, value: false);
			dictionary.Add(1008, value: false);
			dictionary.Add(1009, value: false);
			return dictionary;
		}

		private void CheckCurrencyAsPrize(R_DesignGiftboxRow row, Dictionary<int, bool> giftCurrencyPrize)
		{
			if (row.KCoin != 0)
			{
				giftCurrencyPrize[1000] = true;
			}
			if (row.Mira != 0)
			{
				giftCurrencyPrize[1001] = true;
			}
			if (row.SepithEarth != 0)
			{
				giftCurrencyPrize[1002] = true;
			}
			if (row.SepithFire != 0)
			{
				giftCurrencyPrize[1003] = true;
			}
			if (row.SepithWater != 0)
			{
				giftCurrencyPrize[1004] = true;
			}
			if (row.SepithWind != 0)
			{
				giftCurrencyPrize[1005] = true;
			}
			if (row.SepithTime != 0)
			{
				giftCurrencyPrize[1006] = true;
			}
			if (row.SepithSpace != 0)
			{
				giftCurrencyPrize[1007] = true;
			}
			if (row.SepithMirage != 0)
			{
				giftCurrencyPrize[1008] = true;
			}
			if (row.KP != 0)
			{
				giftCurrencyPrize[1009] = true;
			}
		}

		private List<string> GetGiftItemList(R_DesignGiftboxRow row, R_DesignItemForm itemForm, List<string> existStrList)
		{
			List<string> list = new List<string>();
			using (Dictionary<int, int>.KeyCollection.Enumerator enumerator = row.Items.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (itemForm.HasRow(enumerator.Current))
					{
						string itemName = itemForm.GetItemStruct(enumerator.Current).ItemName;
						if (!existStrList.Contains(itemName))
						{
							list.Add(itemName);
						}
					}
				}
				return list;
			}
		}

		private string BuildGiftString(Dictionary<int, bool> giftCurrencyPrize, List<string> giftStrList)
		{
			R_DesignTextForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignTextForm>();
			StringBuilder stringBuilder = new StringBuilder();
			using (Dictionary<int, bool>.Enumerator enumerator = giftCurrencyPrize.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value)
					{
						stringBuilder.AppendLine(binForm.GetText(enumerator.Current.Key));
					}
				}
			}
			if (giftStrList.Count > 0)
			{
				for (int i = 0; i < giftStrList.Count; i++)
				{
					stringBuilder.AppendLine(giftStrList[i]);
				}
			}
			return stringBuilder.ToString();
		}

		private void SaveExploreString(DgnResultPrizeType type)
		{
			_prizeStringList[type] = string.Empty;
		}
	}
}

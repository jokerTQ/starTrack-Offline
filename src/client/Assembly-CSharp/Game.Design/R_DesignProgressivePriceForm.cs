using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.TrainingEvent;
using TitanUtil;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignProgressivePriceForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private ApPriceData _lastData;

		private ApPriceData _lastEvtPriceData;

		private int _lastGacha1;

		public int[] lastGacha;

		private int _lastTowerApPrice;

		private int _lastEnchantPrice;

		private int _lastConqueringRefreshPrice;

		private List<int> _lastTrainingEventPrice;

		private List<int> _trainingEventMax;

		public int ContinueMax;

		public int RefreshMax;

		public int ConqueringRefreshMax;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignProgressivePriceRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignProgressivePriceRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignProgressivePriceRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignProgressivePriceRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignProgressivePriceRow result;
				if (value != -1)
				{
					result = new R_DesignProgressivePriceRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignProgressivePriceRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignProgressivePriceRow);
					}
					result = new R_DesignProgressivePriceRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignProgressivePriceRow);
		}

		private IEnumerator<int> GetKeysEnumerator()
		{
			return _rowsPos.Keys.GetEnumerator();
		}

		private Dictionary<int, IDesignRTRow> GetAndCacheAllRows()
		{
			if (_rowsMap == null)
			{
				Dictionary<int, IDesignRTRow> dictionary = new Dictionary<int, IDesignRTRow>(RowCount);
				using (IEnumerator<int> enumerator = (IEnumerator<int>)(object)_rowsPos.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						dictionary[enumerator.Current] = GetRow(enumerator.Current);
					}
				}
				_rowsMap = dictionary;
			}
			return _rowsMap;
		}

		public bool CheckTimeStamp(int iCheck)
		{
			return _miTimeStamp.Equals(iCheck);
		}

		public string ReadFileBytes(byte[] aryBys, bool isOverwriteAryBys = false)
		{
			int num = 0;
			try
			{
				if (aryBys == null || aryBys.Length < 8)
				{
					return "資料過少";
				}
				int iReadPos = 0;
				_miTimeStamp = DesignUtil.PosRead_Int32(aryBys, ref iReadPos);
				int num2 = DesignUtil.PosRead_Int32(aryBys, ref iReadPos);
				if (!isOverwriteAryBys)
				{
					_rowsMap = null;
				}
				if (num2 > 0)
				{
					if (!isOverwriteAryBys)
					{
						_aryBys = aryBys;
						_rowsPos = new Dictionary<int, int>(num2);
						int num3 = 0;
						int num4 = 0;
						for (int i = 0; i < num2; i++)
						{
							num = i;
							num4 = iReadPos;
							num3 = R_DesignProgressivePriceRow.GetIDAndPos(aryBys, ref iReadPos);
							_rowsPos[num3] = num4;
						}
					}
					else
					{
						_overWriteAryBys = aryBys;
						_overWriteRowsPos = new Dictionary<int, int>(num2);
						int num5 = 0;
						int num6 = 0;
						for (int j = 0; j < num2; j++)
						{
							num = j;
							num6 = iReadPos;
							num5 = R_DesignProgressivePriceRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
							if (_rowsPos == null)
							{
								_rowsPos = new Dictionary<int, int>(num2);
							}
							_rowsPos[num5] = -1;
							_overWriteRowsPos[num5] = num6;
						}
					}
				}
				if (iReadPos != aryBys.Length)
				{
					return "bytes 檔案總長度不正確";
				}
				_lastData = new ApPriceData();
				_lastEvtPriceData = new ApPriceData();
				_lastGacha1 = 0;
				lastGacha = new int[5];
				_lastTowerApPrice = 0;
				_lastEnchantPrice = 0;
				_lastConqueringRefreshPrice = 0;
				_lastTrainingEventPrice = new List<int>();
				_trainingEventMax = new List<int>();
				ContinueMax = 0;
				RefreshMax = 0;
				ConqueringRefreshMax = 0;
				return null;
			}
			catch (Exception ex)
			{
				return $"讀取 {GetType().Name} 的第 {num} 筆發生錯誤! 訊息: {ex.Message}";
			}
		}

		public void DoParseAll()
		{
			try
			{
				OnParsed();
				IsAvailable = true;
			}
			catch (Exception ex)
			{
				Debug.LogError("R_DesignProgressivePriceRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			GetAndCacheAllRows();
			SetApLast();
			SetEvtApLast();
			SetDataMax();
			SetGachaLast();
			SetTowerApLast();
			SetTrainingEventLast();
			SetEnchantLast();
			SetConqueringRefreshLast();
		}

		public int GetTowerApPrice(int id)
		{
			if (HasRow(id))
			{
				int towerApPrice = GetRow(id).TowerApPrice;
				return (towerApPrice <= 0) ? _lastTowerApPrice : towerApPrice;
			}
			return _lastTowerApPrice;
		}

		public ApPriceData GetApPrice(int id)
		{
			if (HasRow(id))
			{
				ApPriceData apPrice = GetRow(id).ApPrice;
				if (apPrice.Price > 0)
				{
					return apPrice;
				}
			}
			if (_lastData == null)
			{
				_lastData = new ApPriceData();
			}
			return _lastData;
		}

		public ApPriceData GetEvtApPrice(int id)
		{
			if (HasRow(id))
			{
				ApPriceData evtApPrice = GetRow(id).EvtApPrice;
				if (evtApPrice.Price > 0)
				{
					return evtApPrice;
				}
			}
			if (_lastEvtPriceData == null)
			{
				_lastEvtPriceData = new ApPriceData();
			}
			return _lastEvtPriceData;
		}

		public int GetGachaPrice(int id, int progressPrice)
		{
			if (HasRow(id))
			{
				int num = GetRow(id).Gacha[progressPrice - 1];
				return (num <= 0) ? lastGacha[progressPrice - 1] : num;
			}
			return lastGacha[progressPrice - 1];
		}

		public int GetTrainingEventPrice(int id, int group)
		{
			if (!Enum.IsDefined(typeof(TrainingEventPurchaseGroup), group))
			{
				Log.Error("Invalid training event price group {0}", group);
				return 0;
			}
			if (HasRow(id))
			{
				int[] trainingEventPrice = GetRow(id).TrainingEventPrice;
				return (trainingEventPrice[group - 1] <= 0) ? _lastTrainingEventPrice[group - 1] : trainingEventPrice[group - 1];
			}
			return _lastTrainingEventPrice[group - 1];
		}

		public int GetTrainingEventMax(int group)
		{
			if (!Enum.IsDefined(typeof(TrainingEventPurchaseGroup), group))
			{
				Log.Error("Invalid training event price group {0}", group);
				return 0;
			}
			return _trainingEventMax[group - 1];
		}

		public int GetEnchantPrice(int id)
		{
			if (HasRow(id))
			{
				int enchantPrice = GetRow(id).EnchantPrice;
				return (enchantPrice <= 0) ? _lastEnchantPrice : enchantPrice;
			}
			return _lastEnchantPrice;
		}

		public int GetConqueringRefreshPrice(int id)
		{
			if (HasRow(id))
			{
				int conqueringRefreshPrice = GetRow(id).ConqueringRefreshPrice;
				return (conqueringRefreshPrice <= 0) ? _lastConqueringRefreshPrice : conqueringRefreshPrice;
			}
			return _lastConqueringRefreshPrice;
		}

		private void SetTowerApLast()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					if (row.TowerApPrice == -1)
					{
						_lastTowerApPrice = GetRow(row.Id - 1).TowerApPrice;
					}
				}
			}
		}

		private void SetApLast()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					if (row.ApPrice != null && row.ApPrice.Price == -1)
					{
						_lastData = GetRow(row.Id - 1).ApPrice;
					}
				}
			}
		}

		private void SetEvtApLast()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					if (row.EvtApPrice != null && row.EvtApPrice.Price == -1)
					{
						_lastEvtPriceData = GetRow(row.Id - 1).EvtApPrice;
					}
				}
			}
		}

		private void SetDataMax()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					if (row.ContinuePrice > 0)
					{
						ContinueMax++;
					}
					if (row.RowMarketRefreshPrice > 0)
					{
						RefreshMax++;
					}
					if (row.RowConqueringRefreshPrice > 0)
					{
						ConqueringRefreshMax++;
					}
				}
			}
		}

		private void SetGachaLast()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					for (int i = 0; i < row.Gacha.Length; i++)
					{
						if (row.Gacha[i] == -1)
						{
							lastGacha[i] = GetRow(row.Id - 1).Gacha[i];
						}
					}
				}
			}
		}

		private void SetTrainingEventLast()
		{
			_lastTrainingEventPrice = new List<int>();
			_trainingEventMax = new List<int>();
			for (int i = 0; i < Enum.GetValues(typeof(TrainingEventPurchaseGroup)).Length; i++)
			{
				_lastTrainingEventPrice.Add(0);
				_trainingEventMax.Add(0);
			}
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					for (int j = 0; j < row.TrainingEventPrice.Length; j++)
					{
						if (row.TrainingEventPrice[j] == -1)
						{
							_lastTrainingEventPrice[j] = GetRow(row.Id - 1).TrainingEventPrice[j];
							_trainingEventMax[j] = -1;
						}
						if (row.TrainingEventPrice[j] > 0)
						{
							List<int> trainingEventMax;
							List<int> list = (trainingEventMax = _trainingEventMax);
							int index;
							int index2 = (index = j);
							index = trainingEventMax[index];
							list[index2] = index + 1;
						}
					}
				}
			}
		}

		private void SetEnchantLast()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					if (row.EnchantPrice == -1)
					{
						_lastEnchantPrice = GetRow(row.Id - 1).EnchantPrice;
					}
				}
			}
		}

		private void SetConqueringRefreshLast()
		{
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignProgressivePriceRow row = GetRow(enumerator.Current);
					if (row.ConqueringRefreshPrice == -1)
					{
						_lastConqueringRefreshPrice = GetRow(row.Id - 1).ConqueringRefreshPrice;
					}
				}
			}
		}
	}
}

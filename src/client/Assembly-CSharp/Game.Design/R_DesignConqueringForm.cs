using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignConqueringForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private List<int> _stageIndexList;

		private Dictionary<int, int> _stageIconTable;

		private Dictionary<int, int> _rewardBoxCloseIconTable;

		private Dictionary<int, int> _rewardBoxOpenIconTable;

		private Dictionary<int, Dictionary<int, DesignConqueringData>> _waveStageData = new Dictionary<int, Dictionary<int, DesignConqueringData>>();

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public List<int> StageIndexList => _stageIndexList;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignConqueringRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignConqueringRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignConqueringRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignConqueringRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignConqueringRow result;
				if (value != -1)
				{
					result = new R_DesignConqueringRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignConqueringRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignConqueringRow);
					}
					result = new R_DesignConqueringRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignConqueringRow);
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
							num3 = R_DesignConqueringRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignConqueringRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				_stageIndexList = new List<int>();
				_stageIconTable = new Dictionary<int, int>();
				_rewardBoxCloseIconTable = new Dictionary<int, int>();
				_rewardBoxOpenIconTable = new Dictionary<int, int>();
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
				Debug.LogError("R_DesignConqueringRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public Dictionary<int, DesignConqueringData> GetWaveDictionary(int wave)
		{
			if (!_waveStageData.TryGetValue(wave, out var value))
			{
				value = new Dictionary<int, DesignConqueringData>();
				_waveStageData.Add(wave, value);
			}
			return value;
		}

		public DesignConqueringData GetConqueringStageData(int wave, int stage)
		{
			Dictionary<int, DesignConqueringData> waveDictionary = GetWaveDictionary(wave);
			if (!waveDictionary.TryGetValue(stage, out var value))
			{
				return null;
			}
			return value;
		}

		public void OnParsed()
		{
			Dictionary<int, Dictionary<int, DesignConqueringData>>.ValueCollection.Enumerator enumerator = _waveStageData.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Clear();
			}
			_waveStageData.Clear();
			using (IEnumerator<int> enumerator2 = GetKeysEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					R_DesignConqueringRow row = GetRow(enumerator2.Current);
					if (row.ContentType == 1)
					{
						int stageID = row.StageID;
						int wave = row.Wave;
						Dictionary<int, DesignConqueringData> waveDictionary = GetWaveDictionary(wave);
						DesignConqueringData designConqueringData = new DesignConqueringData();
						designConqueringData.stageIcon = row.StageIcon;
						designConqueringData.rewardBoxCloseIcon = row.RewardBoxCloseIcon;
						designConqueringData.rewardBoxOpenIcon = row.RewardBoxOpenIcon;
						designConqueringData.mobType = row.MobType;
						waveDictionary.Add(stageID, designConqueringData);
					}
				}
			}
		}
	}
}

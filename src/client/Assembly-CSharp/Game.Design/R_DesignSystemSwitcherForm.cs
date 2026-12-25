using System;
using System.Collections.Generic;
using Game.Core.Design;
using UnityEngine;

namespace Game.Design
{
	public class R_DesignSystemSwitcherForm : IDesignRTForm
	{
		private int _miTimeStamp;

		private byte[] _aryBys;

		private Dictionary<int, int> _rowsPos;

		private byte[] _overWriteAryBys;

		private Dictionary<int, int> _overWriteRowsPos;

		private Dictionary<int, IDesignRTRow> _rowsMap;

		private Dictionary<int, bool> trainingEvent;

		private Dictionary<int, bool> quest;

		private Dictionary<string, bool> festivalScenes;

		public List<int> ServerSelectStatus;

		public Dictionary<string, R_DesignSystemSwitcherRow> LookUp;

		private int loginChatSystemTextID;

		public bool IsAvailable { get; private set; }

		public int RowCount => (_rowsPos != null) ? _rowsPos.Count : 0;

		public bool HasRow(int iRowId)
		{
			return _rowsPos != null && _rowsPos.ContainsKey(iRowId);
		}

		public R_DesignSystemSwitcherRow GetRow(int iRowId)
		{
			if (_aryBys == null && _overWriteRowsPos == null)
			{
				return default(R_DesignSystemSwitcherRow);
			}
			if (_rowsMap != null)
			{
				if (_rowsMap.TryGetValue(iRowId, out RTDesignManager.GTempGet))
				{
					return (R_DesignSystemSwitcherRow)(object)RTDesignManager.GTempGet;
				}
				return default(R_DesignSystemSwitcherRow);
			}
			int value = 0;
			if (_rowsPos.TryGetValue(iRowId, out value))
			{
				R_DesignSystemSwitcherRow result;
				if (value != -1)
				{
					result = new R_DesignSystemSwitcherRow(_aryBys, ref value);
					result.OnParsed();
				}
				else
				{
					if (_overWriteRowsPos == null)
					{
						return default(R_DesignSystemSwitcherRow);
					}
					if (!_overWriteRowsPos.TryGetValue(iRowId, out value))
					{
						return default(R_DesignSystemSwitcherRow);
					}
					result = new R_DesignSystemSwitcherRow(_overWriteAryBys, ref value);
					result.OnParsed();
				}
				return result;
			}
			return default(R_DesignSystemSwitcherRow);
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
							num3 = R_DesignSystemSwitcherRow.GetIDAndPos(aryBys, ref iReadPos);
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
							num5 = R_DesignSystemSwitcherRow.GetIDAndPos(_overWriteAryBys, ref iReadPos);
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
				trainingEvent = null;
				quest = null;
				festivalScenes = null;
				ServerSelectStatus = new List<int>();
				LookUp = new Dictionary<string, R_DesignSystemSwitcherRow>();
				loginChatSystemTextID = 0;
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
				Debug.LogError("R_DesignSystemSwitcherRow DoParseAll ERROR! " + ex.Message + ex.StackTrace);
			}
		}

		public void OnParsed()
		{
			trainingEvent = new Dictionary<int, bool>();
			quest = new Dictionary<int, bool>();
			festivalScenes = new Dictionary<string, bool>();
			LookUp = new Dictionary<string, R_DesignSystemSwitcherRow>();
			ServerSelectStatus = new List<int>();
			using (IEnumerator<int> enumerator = GetKeysEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignSystemSwitcherRow row = GetRow(enumerator.Current);
					LookUp.Add(row.Name, row);
					if (row.Name.Equals("PlayerTrainingEvent") && !row.Params[0].IsNullOrEmpty())
					{
						string text = row.Params[0].ToString();
						string[] array = text.Split(',');
						for (int i = 0; i < array.Length; i++)
						{
							trainingEvent.Add(int.Parse(array[i]), value: true);
						}
					}
					else if (row.Name.Equals("PlayerQuest") && !row.Params[0].IsNullOrEmpty())
					{
						string text2 = row.Params[0].ToString();
						string[] array2 = text2.Split(',');
						for (int j = 0; j < array2.Length; j++)
						{
							quest.Add(int.Parse(array2[j]), value: true);
						}
					}
					else if (row.Name.Equals("Festival") && !row.Params[0].IsNullOrEmpty())
					{
						string text3 = row.Params[1].ToString();
						string[] array3 = text3.Split(',');
						for (int k = 0; k < array3.Length; k++)
						{
							festivalScenes.Add(array3[k], value: true);
						}
					}
					else if (row.Name.Equals("ServerSelect") && !row.Params[0].IsNullOrEmpty())
					{
						string text4 = row.Params[0].ToString();
						string[] array4 = text4.Split(',');
						for (int l = 0; l < array4.Length; l++)
						{
							ServerSelectStatus.Add(int.Parse(array4[l]));
						}
					}
					else if (row.Name.Equals("LoginChatMessage") && !row.Params[0].IsNullOrEmpty())
					{
						string s = row.Params[0].ToString();
						int.TryParse(s, out loginChatSystemTextID);
					}
				}
			}
		}

		public bool IsTrainingEventCaseOn(int eventCase)
		{
			if (!LookUp.ContainsKey("PlayerTrainingEvent"))
			{
				return false;
			}
			return trainingEvent.ContainsKey(eventCase);
		}

		public bool IsQuestCaseOn(int eventCase)
		{
			if (!LookUp.ContainsKey("PlayerQuest"))
			{
				return false;
			}
			return quest.ContainsKey(eventCase);
		}

		public bool IsFestivalScene(string sceneName)
		{
			if (!LookUp.ContainsKey("PlayerQuest"))
			{
				return false;
			}
			if (festivalScenes.ContainsKey(string.Empty))
			{
				return true;
			}
			return festivalScenes.ContainsKey(sceneName);
		}

		public bool IsBusyServer(int serverID)
		{
			if (!LookUp.ContainsKey("ServerSelect"))
			{
				return false;
			}
			return ServerSelectStatus.Contains(serverID);
		}

		public int GetLoginChatMessageTextID()
		{
			return loginChatSystemTextID;
		}

		public bool IsAutoUpgradeOn()
		{
			return LookUp.ContainsKey("AutoUpgrade");
		}
	}
}

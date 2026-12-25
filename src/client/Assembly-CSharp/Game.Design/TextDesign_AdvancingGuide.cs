using System;
using System.Collections.Generic;
using System.IO;
using Game.Utility;
using UnityEngine;

namespace Game.Design
{
	public class TextDesign_AdvancingGuide : IDesignRTText
	{
		private enum E_ReadPart : byte
		{
			None,
			NeedKind,
			InGroupData,
			Done,
			OnErrorReadToEndKey
		}

		private const int c_default_row_len = 4;

		private const int c_default_column_len = 3;

		private const string c_end_one_key = "END";

		private const int c_err_none = 0;

		private const int c_err_syntax_err = 1;

		private const int c_err_empty_data = 2;

		private const int c_err_split = 3;

		private const int c_err_logic_err = 4;

		private const int c_err_format = 5;

		private static char[] c_data_split = new char[1] { ' ' };

		private List<RAchievementGroup> _mMainData;

		private E_ReadPart _meRead;

		private int _miTmpGroupId;

		private List<List<int>> _mTmpReadLine;

		public string FMyTextAssetName => "panel_advancing_guide";

		public List<RAchievementGroup> GetFullData()
		{
			return _mMainData;
		}

		private void ClearTempInfos()
		{
			if (_mTmpReadLine != null)
			{
				_mTmpReadLine.Clear();
			}
			_miTmpGroupId = 0;
		}

		private void DoCompleteCurrentData()
		{
			int count = _mTmpReadLine.Count;
			int[][] array = new int[count][];
			for (int i = 0; i < count; i++)
			{
				List<int> list = _mTmpReadLine[i];
				array[i] = new int[list.Count];
				for (int j = 0; j < list.Count; j++)
				{
					array[i][j] = list[j];
				}
			}
			if (_mMainData == null)
			{
				_mMainData = new List<RAchievementGroup>(4);
			}
			RAchievementGroup item = new RAchievementGroup(_miTmpGroupId, array);
			_mMainData.Add(item);
			ClearTempInfos();
		}

		private void ProcGroupLineData(string strLine)
		{
			int result = 0;
			string[] array = strLine.Split(c_data_split, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length <= 0)
			{
				return;
			}
			if (_mTmpReadLine.Count < array.Length)
			{
				int num = array.Length - _mTmpReadLine.Count;
				for (int i = 0; i < num; i++)
				{
					_mTmpReadLine.Add(new List<int>(3));
				}
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (int.TryParse(array[j], out result))
				{
					_mTmpReadLine[j].Add(result);
				}
			}
		}

		private int subProcOneLine(string strLine, int iLineNum, ref string strErrOut)
		{
			int result = 0;
			try
			{
				bool flag = strLine.Equals("END", StringComparison.OrdinalIgnoreCase);
				if (!flag && !GlobalFunc.IsDigitString(strLine, bAllowSpace: true))
				{
					return 5;
				}
				switch (_meRead)
				{
				case E_ReadPart.OnErrorReadToEndKey:
					if (flag)
					{
						_meRead = E_ReadPart.NeedKind;
					}
					return result;
				case E_ReadPart.NeedKind:
				{
					if (flag)
					{
						return result;
					}
					int result2 = 0;
					if (!int.TryParse(strLine, out result2))
					{
						result = 1;
						break;
					}
					_miTmpGroupId = result2;
					_meRead = E_ReadPart.InGroupData;
					break;
				}
				case E_ReadPart.InGroupData:
					if (flag)
					{
						if (_mTmpReadLine == null || _mTmpReadLine.Count <= 0)
						{
							result = 2;
							break;
						}
						DoCompleteCurrentData();
						_meRead = E_ReadPart.NeedKind;
					}
					ProcGroupLineData(strLine);
					break;
				case E_ReadPart.Done:
					break;
				}
			}
			catch (Exception e)
			{
				strErrOut += LogException(iLineNum, e);
				result = 4;
			}
			return result;
		}

		public string HandleReadTextBody(string strDecryptedText)
		{
			string strErrOut = string.Empty;
			_meRead = E_ReadPart.NeedKind;
			if (_mMainData != null && _mMainData.Count > 0)
			{
				_mMainData.Clear();
			}
			using (StringReader stringReader = new StringReader(strDecryptedText))
			{
				int num = 0;
				_miTmpGroupId = 0;
				_mTmpReadLine = new List<List<int>>();
				while (stringReader.Peek() != -1)
				{
					num++;
					int num2 = 0;
					try
					{
						string strLine = stringReader.ReadLine();
						num2 = subProcOneLine(strLine, num, ref strErrOut);
					}
					catch (Exception e)
					{
						num2 = 4;
						strErrOut += LogException(num, e);
					}
					if (num2 != 0)
					{
						if (num2 != 4 && (Application.isEditor || BR.GDeveLog))
						{
							strErrOut += LogException(num, num2);
						}
						ClearTempInfos();
						_meRead = E_ReadPart.OnErrorReadToEndKey;
					}
				}
				if (_miTmpGroupId != 0 && _mTmpReadLine.Count > 0)
				{
					DoCompleteCurrentData();
				}
				_miTmpGroupId = 0;
				_mTmpReadLine = null;
			}
			_meRead = E_ReadPart.Done;
			return strErrOut;
		}

		private string LogException(int iLineNum, Exception E)
		{
			string text = "讀取介面設定文件 " + FMyTextAssetName + " 第 " + iLineNum + " 行發生錯誤! \r\n";
			Debug.LogError(text + E.Message + E.StackTrace);
			return text;
		}

		private string LogException(int iLineNum, int iErrNum)
		{
			string text = "未知";
			switch (iErrNum)
			{
			case 1:
				text = "語法銜接";
				break;
			case 2:
				text = "群組成就內無其他內容成就";
				break;
			case 3:
				text = "單行內容拆分";
				break;
			case 5:
				text = "具有非數字字元";
				break;
			}
			string text2 = ((_miTmpGroupId <= 0) ? string.Empty : ("取消" + _miTmpGroupId + "整個群組的讀取!"));
			text = "讀取介面設定文件 " + FMyTextAssetName + " 第 " + iLineNum + " 行發現 " + text + " 錯誤!" + text2;
			Debug.LogWarning(text);
			return text;
		}
	}
}

using System;
using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignProgressiveDataRow : IDesignRTRow
	{
		private int _resetMode;

		private BytesString _resetParam;

		private int _action;

		private BytesString _sequence;

		private int _id;

		private int _maxId;

		public List<int> Sequence;

		public List<int> ResetParam;

		private bool _mbIsAvailable;

		public int ResetMode => _resetMode;

		public int Action => _action;

		public int Id => _id;

		public int MaxId => _maxId;

		public R_DesignProgressiveDataRow(byte[] aryBys, ref int iPos)
		{
			_resetMode = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_resetParam = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_action = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sequence = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_maxId = -1;
			Sequence = null;
			ResetParam = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			ParseSequence();
			CheckMaxId();
			ParseResetData();
		}

		public void Dispose()
		{
		}

		private void ParseResetData()
		{
			if (string.IsNullOrEmpty(_resetParam.ToString()))
			{
				return;
			}
			string[] array = _resetParam.ToString().Split(',');
			List<int> list = new List<int>();
			int num = array.Length;
			int result = -1;
			for (int i = 0; i < num; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					list.Add(result);
					continue;
				}
				throw new Exception($"row id: {Id}'s parameters value has non integer value, got:{_sequence} , accept integer only");
			}
			ResetParam = list;
		}

		private void ParseSequence()
		{
			string[] array = _sequence.ToString().Split(',');
			List<int> list = new List<int>();
			int num = array.Length;
			int result = -1;
			for (int i = 0; i < num; i++)
			{
				if (int.TryParse(array[i], out result))
				{
					list.Add(result);
					continue;
				}
				throw new Exception($"row id: {Id}'s sequence value has non integer value, got:{_sequence} , accept integer only");
			}
			Sequence = list;
		}

		private void CheckMaxId()
		{
			int count = Sequence.Count;
			for (int i = 0; i < count; i++)
			{
				int num = Sequence[i];
				if (num < 0 && i != count - 1)
				{
					throw new Exception($"row id:{Id}   only the last element can contains value less than 0,  idx:{i}  got :{num} total length is:{count}");
				}
				if (i == count - 1)
				{
					if (num < 0 && num != -1)
					{
						throw new Exception(string.Format("row id:%s last element less than 0 value can only be -1, but got:%s", Id, num));
					}
					if (num == -1)
					{
						_maxId = i - 1;
					}
				}
			}
		}
	}
}

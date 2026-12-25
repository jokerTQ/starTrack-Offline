using System;
using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignKizunaGroupRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__KIZUNAIDS = 6;

		private int _roleGroupID;

		private int[] _kizunaIDs;

		private int _id;

		public List<int> KizunaIds;

		private bool _mbIsAvailable;

		public int RoleGroupID => _roleGroupID;

		public int Id => _id;

		public R_DesignKizunaGroupRow(byte[] aryBys, ref int iPos)
		{
			_roleGroupID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_kizunaIDs = new int[6];
			for (int i = 0; i < _kizunaIDs.Length; i++)
			{
				_kizunaIDs[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			KizunaIds = new List<int>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 6; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			for (int i = 0; i < _kizunaIDs.Length; i++)
			{
				if (RTDesignUtil.KizunaForm.HasRow(_kizunaIDs[i]))
				{
					if (!RTDesignUtil.KizunaForm.GetRow(_kizunaIDs[i]).RoleGroup.Contains(RoleGroupID))
					{
						throw new Exception($"Invalid role group id = {RoleGroupID} detected in kizuna id = {_kizunaIDs[i]}");
					}
					if (KizunaIds.IndexOf(_kizunaIDs[i]) != -1)
					{
						throw new Exception($"Repeated kizuna id = {_kizunaIDs[i]} detected, row id = {Id} ");
					}
					KizunaIds.Add(_kizunaIDs[i]);
				}
			}
		}

		public void Dispose()
		{
			if (KizunaIds != null && KizunaIds.Count > 0)
			{
				KizunaIds.Clear();
			}
			KizunaIds = null;
			_kizunaIDs = null;
		}
	}
}

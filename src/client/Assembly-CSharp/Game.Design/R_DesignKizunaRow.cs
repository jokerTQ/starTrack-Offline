using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignKizunaRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ROLEGROUP = 3;

		private int[] _roleGroup;

		private int _name;

		private int _skillId;

		private int _desc;

		private int _id;

		public string NameStr;

		public string DescStr;

		public List<int> RoleGroup;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int NameTextID => _name;

		public int SkillID => _skillId;

		public int DescTextID => _desc;

		public R_DesignKizunaRow(byte[] aryBys, ref int iPos)
		{
			_roleGroup = new int[3];
			for (int i = 0; i < _roleGroup.Length; i++)
			{
				_roleGroup[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_desc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			NameStr = string.Empty;
			DescStr = string.Empty;
			RoleGroup = new List<int>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			NameStr = CommonUtil.GetText(NameTextID);
			DescStr = CommonUtil.GetText(DescTextID);
			if (RoleGroup == null)
			{
				RoleGroup = new List<int>();
			}
			for (int i = 0; i < _roleGroup.Length; i++)
			{
				if (_roleGroup[i] != 0)
				{
					if (RoleGroup.IndexOf(_roleGroup[i]) != -1)
					{
						throw new Exception($"Repeated role group id = {_roleGroup[i]} detected, row id = {Id} ");
					}
					RoleGroup.Add(_roleGroup[i]);
				}
			}
		}

		public void Dispose()
		{
			NameStr = null;
			DescStr = null;
			if (RoleGroup != null && RoleGroup.Count > 0)
			{
				RoleGroup.Clear();
			}
			RoleGroup = null;
			_roleGroup = null;
		}
	}
}

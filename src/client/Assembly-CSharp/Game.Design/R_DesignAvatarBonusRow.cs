using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAvatarBonusRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__AVATARIDS = 7;

		private int[] _avatarIDs;

		private int _name;

		private int _skillId;

		private int _desc;

		private int _id;

		public string NameStr;

		public string DescStr;

		public List<int> AvatarIDs;

		private bool _mbIsAvailable;

		public int Id => _id;

		public static int MaxAvatarIDCount => 7;

		public R_DesignAvatarBonusRow(byte[] aryBys, ref int iPos)
		{
			_avatarIDs = new int[7];
			for (int i = 0; i < _avatarIDs.Length; i++)
			{
				_avatarIDs[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_desc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			NameStr = string.Empty;
			DescStr = string.Empty;
			AvatarIDs = new List<int>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 7; i++)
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
			NameStr = CommonUtil.GetText(_name);
			DescStr = CommonUtil.GetText(_desc);
			if (AvatarIDs == null)
			{
				AvatarIDs = new List<int>();
			}
			for (int i = 0; i < _avatarIDs.Length; i++)
			{
				if (_avatarIDs[i] != 0)
				{
					if (AvatarIDs.IndexOf(_avatarIDs[i]) != -1)
					{
						throw new Exception($"Repeated role group id = {_avatarIDs[i]} detected, row id = {Id} ");
					}
					AvatarIDs.Add(_avatarIDs[i]);
				}
			}
		}

		public void Dispose()
		{
			NameStr = null;
			DescStr = null;
			if (AvatarIDs != null && AvatarIDs.Count > 0)
			{
				AvatarIDs.Clear();
			}
			AvatarIDs = null;
			_avatarIDs = null;
		}
	}
}

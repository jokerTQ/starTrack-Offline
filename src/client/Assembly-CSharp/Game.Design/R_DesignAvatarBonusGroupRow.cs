using System;
using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAvatarBonusGroupRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__AVATARBONUSIDS = 6;

		private int _roleGroupID;

		private int[] _avatarBonusIDs;

		private int _id;

		public List<int> AvatarBonusIDs;

		private bool _mbIsAvailable;

		public int RoleGroupID => _roleGroupID;

		public int Id => _id;

		public static int MaxAvatarBonusCount => 6;

		public R_DesignAvatarBonusGroupRow(byte[] aryBys, ref int iPos)
		{
			_roleGroupID = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avatarBonusIDs = new int[6];
			for (int i = 0; i < _avatarBonusIDs.Length; i++)
			{
				_avatarBonusIDs[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			AvatarBonusIDs = new List<int>();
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
			for (int i = 0; i < _avatarBonusIDs.Length; i++)
			{
				if (RTDesignUtil.AvatarBonusForm.HasRow(_avatarBonusIDs[i]))
				{
					if (AvatarBonusIDs.IndexOf(_avatarBonusIDs[i]) != -1)
					{
						throw new Exception($"Repeated kizuna id = {_avatarBonusIDs[i]} detected, row id = {Id} ");
					}
					AvatarBonusIDs.Add(_avatarBonusIDs[i]);
				}
			}
		}

		public void Dispose()
		{
		}
	}
}

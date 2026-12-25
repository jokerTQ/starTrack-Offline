using System;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignWeaponModelRow : IDesignRTRow
	{
		private BytesString _model;

		private int _id;

		private bool _mbIsAvailable;

		public string Model => _model.ToString();

		public int Id => _id;

		public R_DesignWeaponModelRow(byte[] aryBys, ref int iPos)
		{
			_model = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (_model.IsNullOrEmpty())
			{
				throw new Exception($"{Id}: need model path");
			}
		}

		public void Dispose()
		{
			_model.Dispose();
		}
	}
}

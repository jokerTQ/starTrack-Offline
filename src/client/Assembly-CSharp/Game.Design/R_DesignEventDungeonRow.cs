using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignEventDungeonRow : IDesignRTRow
	{
		private int _banner2;

		private int _instanceId;

		private BytesString _passLimit;

		private int _bannerSortOrder;

		private int _id;

		public List<int> PassLimit;

		private bool _mbIsAvailable;

		public int Banner2 => _banner2;

		public int InstanceId => _instanceId;

		public int BannerSortOrder => _bannerSortOrder;

		public int Id => _id;

		public R_DesignEventDungeonRow(byte[] aryBys, ref int iPos)
		{
			_banner2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_instanceId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_passLimit = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_bannerSortOrder = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			PassLimit = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			string[] array = _passLimit.ToString().Split(',');
			PassLimit = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				PassLimit.Add(int.Parse(array[i]));
			}
		}

		public void Dispose()
		{
		}
	}
}

using Game.Core.Common;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignDgnInstanceRow : IDesignRTRow
	{
		private int _instNameId;

		private int _id;

		private string _instName;

		private bool _mbIsAvailable;

		public int Id => _id;

		public string InstName => _instName;

		public R_DesignDgnInstanceRow(byte[] aryBys, ref int iPos)
		{
			_instNameId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_instName = string.Empty;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void Dispose()
		{
			_instName = null;
		}

		public void OnParsed()
		{
			R_DesignTextForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignTextForm>();
			_instName = binForm.GetText(_instNameId);
		}
	}
}

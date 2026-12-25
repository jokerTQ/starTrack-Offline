using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignExplorationCommonRow : IDesignRTRow
	{
		private int _en_name_id;

		private int _name_id;

		private BytesString _prefab_name;

		private int _id;

		public string NameString;

		public string NameEnString;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int NameID => _name_id;

		public int EnNameID => _en_name_id;

		public string PrefabName => _prefab_name.ToString();

		public R_DesignExplorationCommonRow(byte[] aryBys, ref int iPos)
		{
			_en_name_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_name_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_prefab_name = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			NameString = string.Empty;
			NameEnString = string.Empty;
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			NameString = RTDesignUtil.TextForm.GetText(NameID);
			NameEnString = RTDesignUtil.TextForm.GetText(EnNameID);
		}

		public void Dispose()
		{
			_prefab_name.Dispose();
			NameString = null;
			NameEnString = null;
		}
	}
}

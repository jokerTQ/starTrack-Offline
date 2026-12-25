using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignWordFilterRow : IDesignRTRow
	{
		public const string _FIELD_SYSTEM_ = "common";

		public const string _FIELD_NAME_ = "name";

		public const string _FIELD_COMMENT_ = "comment";

		private BytesString _system;

		private BytesString _name;

		private BytesString _comment;

		private int _id;

		private bool _mbIsAvailable;

		public int Id => _id;

		public string Dirty_System => _system.ToString();

		public string Dirty_Name => _name.ToString();

		public string Dirty_Comment => _comment.ToString();

		public R_DesignWordFilterRow(byte[] aryBys, ref int iPos)
		{
			_system = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_name = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_comment = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_system.Dispose();
			_name.Dispose();
			_comment.Dispose();
		}
	}
}

using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAvgRoleRow : IDesignRTRow
	{
		private BytesString _roleName;

		private BytesString _folderName;

		private float _scale;

		private float _xPostion;

		private int _id;

		private bool _mbIsAvailable;

		public string RoleName => _roleName.ToString();

		public string FolderName => _folderName.ToString();

		public int Id => _id;

		public float RoleScale => _scale;

		public float XPosition => _xPostion;

		public R_DesignAvgRoleRow(byte[] aryBys, ref int iPos)
		{
			_roleName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_folderName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_scale = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_xPostion = DesignUtil.PosRead_Single(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_roleName.Dispose();
			_folderName.Dispose();
		}
	}
}

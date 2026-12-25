using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignAvgFaceRow : IDesignRTRow
	{
		private BytesString _faceName;

		private BytesString _faceChname;

		private int _id;

		private bool _mbIsAvailable;

		public string FaceName => _faceName.ToString();

		public string FaceChname => _faceChname.ToString();

		public int Id => _id;

		public R_DesignAvgFaceRow(byte[] aryBys, ref int iPos)
		{
			_faceName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_faceChname = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_faceName.Dispose();
			_faceChname.Dispose();
		}
	}
}

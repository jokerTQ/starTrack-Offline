using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignSystemSwitcherRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__PARAMS = 2;

		private BytesString _name;

		private BytesString[] _params;

		private int _id;

		private bool _mbIsAvailable;

		public string Name => _name.ToString();

		public BytesString[] Params => _params;

		public int Id => _id;

		public R_DesignSystemSwitcherRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_params = new BytesString[2];
			for (int i = 0; i < _params.Length; i++)
			{
				ref BytesString reference = ref _params[i];
				reference = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			}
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
			for (int i = 0; i < 2; i++)
			{
				DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
		}
	}
}

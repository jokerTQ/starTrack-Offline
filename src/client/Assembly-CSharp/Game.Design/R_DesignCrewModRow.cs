using System.Collections.Generic;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCrewModRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ENABLE_MOD = 3;

		private const byte C_FIELD_LEN__CREWMODIFIER = 3;

		private const byte C_FIELD_LEN__PARA1 = 3;

		private const byte C_FIELD_LEN__ALT1 = 3;

		private const byte C_FIELD_LEN__PARA2 = 3;

		private const byte C_FIELD_LEN__ALT2 = 3;

		private bool[] _enable_mod;

		private int[] _crewModifier;

		private int[] _para1;

		private float[] _alt1;

		private int[] _para2;

		private float[] _alt2;

		private int _id;

		public List<int[]> ModParaValue;

		public List<float[]> ModAltValue;

		private bool _mbIsAvailable;

		public int[] CrewModifier => _crewModifier;

		public int Id => _id;

		public bool[] CrewModEnableList => _enable_mod;

		public R_DesignCrewModRow(byte[] aryBys, ref int iPos)
		{
			_enable_mod = new bool[3];
			for (int i = 0; i < _enable_mod.Length; i++)
			{
				_enable_mod[i] = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			}
			_crewModifier = new int[3];
			for (int j = 0; j < _crewModifier.Length; j++)
			{
				_crewModifier[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_para1 = new int[3];
			for (int k = 0; k < _para1.Length; k++)
			{
				_para1[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_alt1 = new float[3];
			for (int l = 0; l < _alt1.Length; l++)
			{
				_alt1[l] = DesignUtil.PosRead_Single(aryBys, ref iPos);
			}
			_para2 = new int[3];
			for (int m = 0; m < _para2.Length; m++)
			{
				_para2[m] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_alt2 = new float[3];
			for (int n = 0; n < _alt2.Length; n++)
			{
				_alt2[n] = DesignUtil.PosRead_Single(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			ModParaValue = new List<int[]>();
			ModAltValue = new List<float[]>();
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 3; i++)
			{
				DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			}
			for (int j = 0; j < 3; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 3; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 3; l++)
			{
				DesignUtil.PosCalc_Single(aryBys, ref iPos);
			}
			for (int m = 0; m < 3; m++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int n = 0; n < 3; n++)
			{
				DesignUtil.PosCalc_Single(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (ModParaValue == null)
			{
				ModParaValue = new List<int[]>();
			}
			if (ModAltValue == null)
			{
				ModAltValue = new List<float[]>();
			}
			for (int i = 0; i < 3; i++)
			{
				int[] item = new int[2]
				{
					_para1[i],
					_para2[i]
				};
				float[] item2 = new float[2]
				{
					_alt1[i],
					_alt2[i]
				};
				ModParaValue.Add(item);
				ModAltValue.Add(item2);
			}
		}

		public void Dispose()
		{
			if (ModParaValue != null && ModParaValue.Count > 0)
			{
				for (int i = 0; i < ModParaValue.Count; i++)
				{
					ModParaValue[i] = null;
				}
				ModParaValue.Clear();
			}
			ModParaValue = null;
			if (ModAltValue != null && ModAltValue.Count > 0)
			{
				for (int j = 0; j < ModAltValue.Count; j++)
				{
					ModAltValue[j] = null;
				}
				ModAltValue.Clear();
			}
			ModAltValue = null;
			_enable_mod = null;
			_crewModifier = null;
			_para1 = null;
			_alt1 = null;
			_para2 = null;
			_alt2 = null;
		}
	}
}

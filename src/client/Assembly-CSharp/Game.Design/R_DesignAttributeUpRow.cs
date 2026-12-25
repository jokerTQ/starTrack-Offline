using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Design
{
	public struct R_DesignAttributeUpRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ATTRS = 6;

		private const byte C_FIELD_LEN__VALUETYPES = 6;

		private const byte C_FIELD_LEN__INITVALUE = 6;

		private const byte C_FIELD_LEN__GROWVALUE = 6;

		private int[] _attrs;

		private int[] _valueTypes;

		private int[] _initValue;

		private float[] _growValue;

		private int _id;

		private bool _mbIsAvailable;

		public int[] ValueTypes => _valueTypes;

		public int[] InitValue => _initValue;

		public float[] GrowValue => _growValue;

		public int Id => _id;

		public int[] ATTRS => _attrs;

		public R_DesignAttributeUpRow(byte[] aryBys, ref int iPos)
		{
			_attrs = new int[6];
			for (int i = 0; i < _attrs.Length; i++)
			{
				_attrs[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_valueTypes = new int[6];
			for (int j = 0; j < _valueTypes.Length; j++)
			{
				_valueTypes[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_initValue = new int[6];
			for (int k = 0; k < _initValue.Length; k++)
			{
				_initValue[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_growValue = new float[6];
			for (int l = 0; l < _growValue.Length; l++)
			{
				_growValue[l] = DesignUtil.PosRead_Single(aryBys, ref iPos);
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
			for (int i = 0; i < 6; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 6; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 6; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 6; l++)
			{
				DesignUtil.PosCalc_Single(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			for (int i = 0; i < ATTRS.Length; i++)
			{
				if (ATTRS[i] > 0)
				{
					CheckEnum(typeof(RoleAttribute), ATTRS[i]);
					CheckEnum(typeof(Game.Player.Common.ValueType), ValueTypes[i]);
				}
			}
		}

		public void Dispose()
		{
			_attrs = null;
			_valueTypes = null;
			_initValue = null;
			_growValue = null;
		}

		private void CheckEnum(Type enumType, object v)
		{
			if (!Enum.IsDefined(enumType, v))
			{
				throw new Exception($"Value {v} is not a valid '{enumType}' enum");
			}
		}

		public Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> GetAttrs(int lv)
		{
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> dictionary = new Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>(RoleAttributeComparer.CommInst);
			for (int i = 0; i < ATTRS.Length; i++)
			{
				if (ATTRS[i] > 0)
				{
					RoleAttribute key = (RoleAttribute)ATTRS[i];
					Game.Player.Common.ValueType key2 = (Game.Player.Common.ValueType)ValueTypes[i];
					Dictionary<Game.Player.Common.ValueType, int> value = null;
					if (!dictionary.TryGetValue(key, out value))
					{
						value = new Dictionary<Game.Player.Common.ValueType, int>(ValueTypeComparer.CommInst);
						dictionary.Add(key, value);
					}
					if (!value.ContainsKey(key2))
					{
						value.Add(key2, 0);
					}
					value[key2] += Mathf.FloorToInt((float)InitValue[i] + (float)lv * GrowValue[i]);
				}
			}
			return dictionary;
		}
	}
}

using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Common;
using Game.Player.Orbment;
using Game.Player.Role;
using UnityEngine;

namespace Game.Design
{
	public struct R_DesignQuartzRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ATTRIDS = 7;

		private const byte C_FIELD_LEN__ATTRVALUETYPES = 7;

		private const byte C_FIELD_LEN__ATTRVALUES = 7;

		private const byte C_FIELD_LEN__ATTRGROWVALUES = 7;

		private const byte C_FIELD_LEN__STATUSDESCSONTITLE = 3;

		private const byte C_FIELD_LEN__STATUSDESCSONCONTENT = 3;

		private const int _FIELD_STATUS_DESC_COUNT = 3;

		private QuartzType _type;

		private int _group;

		private int _icon;

		private int _rank;

		private int _costOnUpgrade;

		private int _xpOnUpgrade;

		private int _rankOnUpgrade;

		private ElementType _elementType;

		private int _earth;

		private int _water;

		private int _fire;

		private int _wind;

		private int _time;

		private int _space;

		private int _mirage;

		private int[] _attrIds;

		private int[] _attrValueTypes;

		private int[] _attrValues;

		private int[] _attrGrowValues;

		private int[] _statusDescsOnTitle;

		private int[] _statusDescsOnContent;

		private int _id;

		private Dictionary<int, int> _elements;

		private string[] _txtStatusDescsOnTitle;

		private string[] _txtStatusDescsOnContent;

		private bool _mbIsAvailable;

		public QuartzType Type => _type;

		public int Group => _group;

		public int Icon => _icon;

		public int Rank => _rank;

		public int CostOnUpgrade => _costOnUpgrade;

		public int XpOnUpgrade => _xpOnUpgrade;

		public int RankOnUpgrade => _rankOnUpgrade;

		public ElementType ElementType => _elementType;

		public int Id => _id;

		public R_DesignQuartzRow(byte[] aryBys, ref int iPos)
		{
			_type = (QuartzType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_costOnUpgrade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_xpOnUpgrade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rankOnUpgrade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_elementType = (ElementType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_earth = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_water = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_fire = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_wind = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_time = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_space = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mirage = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_attrIds = new int[7];
			for (int i = 0; i < _attrIds.Length; i++)
			{
				_attrIds[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_attrValueTypes = new int[7];
			for (int j = 0; j < _attrValueTypes.Length; j++)
			{
				_attrValueTypes[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_attrValues = new int[7];
			for (int k = 0; k < _attrValues.Length; k++)
			{
				_attrValues[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_attrGrowValues = new int[7];
			for (int l = 0; l < _attrGrowValues.Length; l++)
			{
				_attrGrowValues[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_statusDescsOnTitle = new int[3];
			for (int m = 0; m < _statusDescsOnTitle.Length; m++)
			{
				_statusDescsOnTitle[m] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_statusDescsOnContent = new int[3];
			for (int n = 0; n < _statusDescsOnContent.Length; n++)
			{
				_statusDescsOnContent[n] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_elements = null;
			_txtStatusDescsOnTitle = null;
			_txtStatusDescsOnContent = null;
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 7; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 7; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 7; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 7; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int m = 0; m < 3; m++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int n = 0; n < 3; n++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool HasGroup()
		{
			return Group != 0;
		}

		public bool HasIcon()
		{
			return Icon > 0;
		}

		public bool HasCostOnUpgrade()
		{
			return CostOnUpgrade > 0;
		}

		public bool HasRankOnUpgrade()
		{
			return RankOnUpgrade > 0;
		}

		public Dictionary<int, int> GetElements()
		{
			return _elements;
		}

		public Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> GetAttrs(int lv = 0)
		{
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> dictionary = new Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>>(RoleAttributeComparer.CommInst);
			for (int i = 0; i < _attrIds.Length; i++)
			{
				if (_attrIds[i] > 0)
				{
					RoleAttribute key = (RoleAttribute)_attrIds[i];
					Game.Player.Common.ValueType valueType = (Game.Player.Common.ValueType)_attrValueTypes[i];
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new Dictionary<Game.Player.Common.ValueType, int>(ValueTypeComparer.CommInst);
					}
					if (!dictionary[key].ContainsKey(valueType))
					{
						dictionary[key][valueType] = 0;
					}
					Dictionary<Game.Player.Common.ValueType, int> dictionary2;
					Dictionary<Game.Player.Common.ValueType, int> dictionary3 = (dictionary2 = dictionary[key]);
					Game.Player.Common.ValueType key2;
					Game.Player.Common.ValueType key3 = (key2 = valueType);
					int num = dictionary2[key2];
					dictionary3[key3] = num + Mathf.FloorToInt((float)_attrValues[i] + (float)lv * (float)_attrGrowValues[i]);
				}
			}
			return dictionary;
		}

		public string GetStatusDescOnTitle(int i)
		{
			return (i < 0 || i >= _txtStatusDescsOnTitle.Length) ? string.Empty : _txtStatusDescsOnTitle[i];
		}

		public string GetStatusDescOnContent(int i)
		{
			return (i < 0 || i >= _txtStatusDescsOnContent.Length) ? string.Empty : _txtStatusDescsOnContent[i];
		}

		public void OnParsed()
		{
			ParseElements();
			ParseStatusDescs();
			for (int i = 0; i < _attrIds.Length; i++)
			{
				if (_attrIds[i] > 0)
				{
					CheckEnum(typeof(RoleAttribute), _attrIds[i]);
					CheckEnum(typeof(Game.Player.Common.ValueType), _attrValueTypes[i]);
				}
			}
		}

		public void Dispose()
		{
			if (_elements != null && _elements.Count > 0)
			{
				_elements.Clear();
			}
			_elements = null;
			_txtStatusDescsOnTitle = null;
			_txtStatusDescsOnContent = null;
			_attrValueTypes = null;
			_attrValues = null;
			_attrGrowValues = null;
			_statusDescsOnTitle = null;
			_statusDescsOnContent = null;
		}

		private void ParseElements()
		{
			_elements = new Dictionary<int, int>(7);
			_elements[1] = _earth;
			_elements[2] = _water;
			_elements[3] = _fire;
			_elements[4] = _wind;
			_elements[5] = _time;
			_elements[6] = _space;
			_elements[7] = _mirage;
		}

		private void ParseStatusDescs()
		{
			_txtStatusDescsOnTitle = new string[3];
			_txtStatusDescsOnContent = new string[3];
			for (int i = 0; i < 3; i++)
			{
				_txtStatusDescsOnTitle[i] = ((_statusDescsOnTitle[i] == 0) ? string.Empty : RTDesignUtil.TextForm.GetRow(_statusDescsOnTitle[i]).Text);
				_txtStatusDescsOnContent[i] = ((_statusDescsOnContent[i] == 0) ? string.Empty : RTDesignUtil.TextForm.GetRow(_statusDescsOnContent[i]).Text);
			}
		}

		private void CheckEnum(Type enumType, object v)
		{
			if (!Enum.IsDefined(enumType, v))
			{
				throw new Exception($"Value {v} is not a valid '{enumType}' enum");
			}
		}
	}
}

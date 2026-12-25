using System.Collections.Generic;
using Game.Core.Design;
using Game.Player.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Design
{
	public struct R_DesignEquipmentRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ATTRS = 6;

		private const byte C_FIELD_LEN__VALUETYPES = 6;

		private const byte C_FIELD_LEN__INITVALUE = 6;

		private const byte C_FIELD_LEN__GROWVALUE = 6;

		private int _name;

		private int _icon;

		private int _rarity;

		private int _mainType;

		private int _subType;

		private int _master;

		private int _modelId;

		private int _equipUpgrade;

		private int _nextEquipId;

		private int _upgradeRarityRequirement;

		private int[] _attrs;

		private int[] _valueTypes;

		private int[] _initValue;

		private float[] _growValue;

		private int _wCritical;

		private int _add1;

		private int _add2;

		private int _add3;

		private int _note1;

		private int _note2;

		private int _id;

		private string _note1String;

		private string _note2String;

		public string Model;

		private bool _mbIsAvailable;

		private static readonly string[] colors = new string[7] { "[000000]", "[FFFFFF]", "[80FF00]", "[40C0FF]", "[C040FF]", "[FFC040]", "[FF4080]" };

		public int Icon => _icon;

		public int Rarity => _rarity;

		public int MainType => _mainType;

		public int SubType => _subType;

		public int Master => _master;

		public int EquipUpgrade => _equipUpgrade;

		public int NextEquipId => _nextEquipId;

		public int UpgradeRarityRequirement => _upgradeRarityRequirement;

		public int[] ValueTypes => _valueTypes;

		public int[] InitValue => _initValue;

		public float[] GrowValue => _growValue;

		public int WCritical => _wCritical;

		public int Add1 => _add1;

		public int Add2 => _add2;

		public int Add3 => _add3;

		public int Id => _id;

		public string Name
		{
			get
			{
				if (RTDesignUtil.TextForm.HasRow(_name))
				{
					int num = _rarity;
					if (num < 0)
					{
						num = 0;
					}
					if (num > 6)
					{
						num = 6;
					}
					string text = RTDesignUtil.TextForm.GetRow(_name).Text;
					return "[c]" + colors[num] + text + "[-][/c]";
				}
				return string.Empty;
			}
		}

		public string NameNoColor
		{
			get
			{
				if (RTDesignUtil.TextForm.HasRow(_name))
				{
					return RTDesignUtil.TextForm.GetRow(_name).Text;
				}
				return string.Empty;
			}
		}

		public int[] ATTRS => _attrs;

		public string Note1
		{
			get
			{
				if (_note1 != 0 && RTDesignUtil.TextForm.HasRow(_note1))
				{
					return RTDesignUtil.TextForm.GetRow(_note1).Text;
				}
				return string.Empty;
			}
		}

		public string Note2
		{
			get
			{
				if (_note2 != 0 && RTDesignUtil.TextForm.HasRow(_note2))
				{
					return RTDesignUtil.TextForm.GetRow(_note2).Text;
				}
				return string.Empty;
			}
		}

		public R_DesignEquipmentRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rarity = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mainType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_subType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_master = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_modelId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_equipUpgrade = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nextEquipId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_upgradeRarityRequirement = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			_wCritical = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note1String = null;
			_note2String = null;
			Model = null;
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (_modelId != 0 && RTDesignUtil.WeaponModelForm.HasRow(_modelId))
			{
				Model = RTDesignUtil.WeaponModelForm.GetRow(_modelId).Model;
			}
			else
			{
				Model = string.Empty;
			}
			for (int i = 0; i < ATTRS.Length; i++)
			{
				if (ATTRS[i] > 0 && _valueTypes[i] == 0)
				{
					_valueTypes[i] = 1;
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

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetEquipmentAttrs(int equipmentLv)
		{
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> dictionary = new Dictionary<RoleAttribute, Dictionary<ValueType, int>>(RoleAttributeComparer.CommInst);
			for (int i = 0; i < ATTRS.Length; i++)
			{
				if (ATTRS[i] > 0)
				{
					RoleAttribute key = (RoleAttribute)ATTRS[i];
					ValueType key2 = (ValueType)ValueTypes[i];
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, new Dictionary<ValueType, int>(ValueTypeComparer.CommInst));
					}
					if (!dictionary[key].ContainsKey(key2))
					{
						dictionary[key].Add(key2, 0);
					}
					dictionary[key][key2] = dictionary[key][key2] + Mathf.FloorToInt((float)InitValue[i] + (float)equipmentLv * GrowValue[i]);
				}
			}
			return dictionary;
		}

		public string GetEqDescription(int lv = 0)
		{
			string text = string.Empty;
			Dictionary<RoleAttribute, Dictionary<ValueType, int>> equipmentAttrs = GetEquipmentAttrs(lv);
			if (equipmentAttrs == null)
			{
				return text;
			}
			int num = 0;
			int num2 = 0;
			bool flag = false;
			Dictionary<RoleAttribute, bool> dictionary = new Dictionary<RoleAttribute, bool>(RoleAttributeComparer.CommInst);
			if (equipmentAttrs.Count > 0)
			{
				for (int i = 0; i < _attrs.Length; i++)
				{
					RoleAttribute roleAttribute = (RoleAttribute)_attrs[i];
					if (!equipmentAttrs.ContainsKey(roleAttribute) || dictionary.ContainsKey(roleAttribute))
					{
						continue;
					}
					dictionary.Add(roleAttribute, value: true);
					if (!RTDesignUtil.EquipmentForm.AttrText.ContainsKey(roleAttribute))
					{
						continue;
					}
					using (Dictionary<ValueType, int>.Enumerator enumerator = equipmentAttrs[roleAttribute].GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string text2 = string.Empty;
							if (enumerator.Current.Key == ValueType.Percent)
							{
								text2 = "%";
							}
							num2 = enumerator.Current.Value;
							if (num2 != 0)
							{
								if (i >= 3 && !flag)
								{
									flag = true;
									text = $"{text},";
									num = 0;
								}
								if (num2 > 0)
								{
									text = ((num != 0) ? $"{text},{RTDesignUtil.EquipmentForm.AttrText[roleAttribute]}+{num2}{text2}" : $"{text}{RTDesignUtil.EquipmentForm.AttrText[roleAttribute]}+{num2}{text2}");
									num++;
								}
								else if (num2 < 0)
								{
									text = ((num != 0) ? $"{text},{RTDesignUtil.EquipmentForm.AttrText[roleAttribute]}{num2}{text2}" : $"{text}{RTDesignUtil.EquipmentForm.AttrText[roleAttribute]}{num2}{text2}");
									num++;
								}
								text = RTDesignUtil.EquipmentForm.AddExtraRateText(roleAttribute, text);
							}
						}
					}
				}
			}
			num2 = WCritical;
			if (num2 > 0)
			{
				text = ((num != 0) ? $"{text}, {R_DesignEquipmentForm.SWCritical}+{num2}%" : $"{text}{R_DesignEquipmentForm.SWCritical}+{num2}%");
				num++;
			}
			else if (num2 < 0)
			{
				text = ((num != 0) ? $"{text}, {R_DesignEquipmentForm.SWCritical}{num2}%" : $"{text}{R_DesignEquipmentForm.SWCritical}{num2}%");
				num++;
			}
			return text;
		}
	}
}

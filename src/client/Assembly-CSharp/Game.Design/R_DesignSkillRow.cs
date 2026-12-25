using System.Collections.Generic;
using Defines;
using Game.Battle.Skill;
using Game.Common;
using Game.Core.Design;
using Game.Player.Status;

namespace Game.Design
{
	public struct R_DesignSkillRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__ADD1_PARAM = 6;

		private const byte C_FIELD_LEN__ADD2_PARAM = 6;

		private const byte C_FIELD_LEN__ADD3_PARAM = 6;

		private const byte C_FIELD_LEN__ADD4_PARAM = 6;

		private const byte C_FIELD_LEN__ADD5_PARAM = 6;

		private const byte C_FIELD_LEN__ADD6_PARAM = 6;

		private const byte C_FIELD_LEN__ADD7_PARAM = 6;

		private const byte C_FIELD_LEN__ADD8_PARAM = 6;

		private const byte C_FIELD_LEN__ADD9_PARAM = 6;

		private const byte C_FIELD_LEN__ADD10_PARAM = 6;

		private const byte C_FIELD_LEN__ADD11_PARAM = 6;

		private const byte C_FIELD_LEN__ADD12_PARAM = 6;

		public const int ADD_STATUS_LENGTH = 12;

		public const int ADD_PARAM_LENGTH = 6;

		public const string _EXPEND = "expend";

		public const string _COST_TYPE = "cost_type";

		public const string _COST_BATTLE = "cost_battle";

		private int _name;

		private bool _nameVisible;

		private BytesString _icon;

		private BytesString _skillScript;

		private EnType _type;

		private EnSubType _subType;

		private int _formulaType;

		private int _order;

		private EnExpend _expend;

		private EnCostType _costType;

		private int _costBattle;

		private int _costDungeon;

		private int _atkType;

		private int _defType;

		private int _skillTarget;

		private float _rng;

		private bool _plusRoleRng;

		private float _hit;

		private float _power;

		private float _spellDelay;

		private BytesString _castEff;

		private float _delay;

		private int _element;

		private KnockbackOrder _kbOrder;

		private KnockbackDirection _kbDirection;

		private int _kbDistance;

		private int _add1;

		private bool _add1_replace;

		private int[] _add1_param;

		private int _add2;

		private bool _add2_replace;

		private int[] _add2_param;

		private int _add3;

		private bool _add3_replace;

		private int[] _add3_param;

		private int _add4;

		private bool _add4_replace;

		private int[] _add4_param;

		private int _add5;

		private bool _add5_replace;

		private int[] _add5_param;

		private int _add6;

		private bool _add6_replace;

		private int[] _add6_param;

		private int _add7;

		private bool _add7_replace;

		private int[] _add7_param;

		private int _add8;

		private bool _add8_replace;

		private int[] _add8_param;

		private int _add9;

		private bool _add9_replace;

		private int[] _add9_param;

		private int _add10;

		private bool _add10_replace;

		private int[] _add10_param;

		private int _add11;

		private bool _add11_replace;

		private int[] _add11_param;

		private int _add12;

		private bool _add12_replace;

		private int[] _add12_param;

		private int _note1;

		private int _note2;

		private int _earthNeed;

		private int _waterNeed;

		private int _fireNeed;

		private int _windNeed;

		private int _timeNeed;

		private int _spaceNeed;

		private int _mirageNeed;

		private int _note3;

		private int _skillLV;

		private int _nextLevel;

		private int _skillGroup;

		private bool _mobArt;

		private int _id;

		private string _namestring;

		private int[] _adds;

		private int _affectDelay;

		private string _note1Str;

		private string _note2Str;

		private string _note3Str;

		private SkillInfo _skinfo;

		private bool _mbIsAvailable;

		public bool NameVisible => _nameVisible;

		public string Icon => _icon.ToString();

		public EnType Type => _type;

		public EnSubType SubType => _subType;

		public int Order => _order;

		public EnExpend Expend => _expend;

		public EnCostType CostType => _costType;

		public int CostBattle => _costBattle;

		public int CostDungeon => _costDungeon;

		public int AtkType => _atkType;

		public int DefType => _defType;

		public float Rng => _rng;

		public bool PlusRoleRng => _plusRoleRng;

		public float Hit => _hit;

		public float Power => _power;

		public float SpellDelay => _spellDelay;

		public string CastEff => _castEff.ToString();

		public float Delay => _delay;

		public int Element => _element;

		public int Note1 => _note1;

		public int Note2 => _note2;

		public int EarthNeed => _earthNeed;

		public int WaterNeed => _waterNeed;

		public int FireNeed => _fireNeed;

		public int WindNeed => _windNeed;

		public int TimeNeed => _timeNeed;

		public int SpaceNeed => _spaceNeed;

		public int MirageNeed => _mirageNeed;

		public int Note3 => _note3;

		public int SkillLV => _skillLV;

		public int NextLevel => _nextLevel;

		public int SkillGroup => _skillGroup;

		public bool MobArt => _mobArt;

		public int Id => _id;

		public string Name
		{
			get
			{
				if (_namestring == null)
				{
					_namestring = FMyTextRow.Text;
				}
				return _namestring;
			}
		}

		public bool IsInjured => _formulaType == 0;

		public KnockbackOrder KnockbackOrder => _kbOrder;

		public KnockbackDirection KnockbackDirection => _kbDirection;

		public int KnockbackDistance => _kbDistance;

		public int[] Adds => _adds;

		public bool[] AddReplaces => new bool[12]
		{
			_add1_replace, _add2_replace, _add3_replace, _add4_replace, _add5_replace, _add6_replace, _add7_replace, _add8_replace, _add9_replace, _add10_replace,
			_add11_replace, _add12_replace
		};

		public int[][] AddParams => new int[12][]
		{
			_add1_param, _add2_param, _add3_param, _add4_param, _add5_param, _add6_param, _add7_param, _add8_param, _add9_param, _add10_param,
			_add11_param, _add12_param
		};

		public int AffectedDelay => _affectDelay;

		public string Note1Str
		{
			get
			{
				if (_note1Str == null)
				{
					_note1Str = RTDesignUtil.TextForm.GetText(_note1);
				}
				return _note1Str;
			}
		}

		public string Note2Str
		{
			get
			{
				if (_note2Str == null)
				{
					_note2Str = RTDesignUtil.TextForm.GetText(_note2);
				}
				return _note2Str;
			}
		}

		public string Note3Str
		{
			get
			{
				if (_note3Str == null)
				{
					_note3Str = RTDesignUtil.TextForm.GetText(_note3);
				}
				return _note3Str;
			}
		}

		public string Script => _skillScript.ToString();

		public int STarget_ID => _skillTarget;

		public SkillInfo Skill
		{
			get
			{
				if (_skinfo == null)
				{
					_skinfo = new SkillInfo(this);
				}
				return _skinfo;
			}
		}

		private R_DesignTextRow FMyTextRow => RTDesignUtil.TextForm.GetRow(_name);

		public R_DesignSkillRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nameVisible = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_skillScript = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_type = (EnType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_subType = (EnSubType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_formulaType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_expend = (EnExpend)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_costType = (EnCostType)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_costBattle = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_costDungeon = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_atkType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_defType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillTarget = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_rng = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_plusRoleRng = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_hit = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_power = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_spellDelay = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_castEff = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_delay = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_element = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_kbOrder = (KnockbackOrder)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_kbDirection = (KnockbackDirection)DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_kbDistance = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add1_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add1_param = new int[6];
			for (int i = 0; i < _add1_param.Length; i++)
			{
				_add1_param[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add2_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add2_param = new int[6];
			for (int j = 0; j < _add2_param.Length; j++)
			{
				_add2_param[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add3_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add3_param = new int[6];
			for (int k = 0; k < _add3_param.Length; k++)
			{
				_add3_param[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add4_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add4_param = new int[6];
			for (int l = 0; l < _add4_param.Length; l++)
			{
				_add4_param[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add5_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add5_param = new int[6];
			for (int m = 0; m < _add5_param.Length; m++)
			{
				_add5_param[m] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add6_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add6_param = new int[6];
			for (int n = 0; n < _add6_param.Length; n++)
			{
				_add6_param[n] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add7 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add7_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add7_param = new int[6];
			for (int num = 0; num < _add7_param.Length; num++)
			{
				_add7_param[num] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add8 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add8_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add8_param = new int[6];
			for (int num2 = 0; num2 < _add8_param.Length; num2++)
			{
				_add8_param[num2] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add9 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add9_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add9_param = new int[6];
			for (int num3 = 0; num3 < _add9_param.Length; num3++)
			{
				_add9_param[num3] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add10 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add10_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add10_param = new int[6];
			for (int num4 = 0; num4 < _add10_param.Length; num4++)
			{
				_add10_param[num4] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add11 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add11_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add11_param = new int[6];
			for (int num5 = 0; num5 < _add11_param.Length; num5++)
			{
				_add11_param[num5] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_add12 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_add12_replace = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_add12_param = new int[6];
			for (int num6 = 0; num6 < _add12_param.Length; num6++)
			{
				_add12_param[num6] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_note1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_earthNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_waterNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_fireNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_windNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_timeNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_spaceNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mirageNeed = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_note3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillLV = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_nextLevel = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mobArt = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_namestring = null;
			_adds = null;
			_affectDelay = 0;
			_note1Str = null;
			_note2Str = null;
			_note3Str = null;
			_skinfo = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int i = 0; i < 6; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int j = 0; j < 6; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int k = 0; k < 6; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int l = 0; l < 6; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int m = 0; m < 6; m++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int n = 0; n < 6; n++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int num = 0; num < 6; num++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int num2 = 0; num2 < 6; num2++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int num3 = 0; num3 < 6; num3++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int num4 = 0; num4 < 6; num4++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int num5 = 0; num5 < 6; num5++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int num6 = 0; num6 < 6; num6++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		private int GetDelayValue(StatusCase statusCase, int v)
		{
			if (statusCase == StatusCase.LoseDelay)
			{
				return -v;
			}
			return v;
		}

		public int[] GetElementsNeed()
		{
			if (_skinfo == null)
			{
				return CommonUtil.SkillRowToElementsNeed(this);
			}
			return _skinfo.ElementsNeed;
		}

		public Dictionary<int, int> GetElementsNeed2()
		{
			if (_skinfo == null)
			{
				return CommonUtil.SkillRowToElementsNeedMap(this);
			}
			return _skinfo.ElementsNeed2;
		}

		public string GetNote1()
		{
			if (_skinfo == null)
			{
				return RTDesignUtil.TextForm.GetText(Note1);
			}
			return _skinfo.Note1;
		}

		public string GetNote2(bool bAllowZero)
		{
			if (_skinfo == null)
			{
				if (!bAllowZero && Note2 <= 0)
				{
					return string.Empty;
				}
				return RTDesignUtil.TextForm.GetText(Note2);
			}
			return _skinfo.Note2;
		}

		public void OnParsed()
		{
			_adds = new int[12]
			{
				_add1, _add2, _add3, _add4, _add5, _add6, _add7, _add8, _add9, _add10,
				_add11, _add12
			};
			_affectDelay = 0;
			bool[] addReplaces = AddReplaces;
			int[][] addParams = AddParams;
			for (int i = 0; i < 12; i++)
			{
				if (_adds[i] == 0)
				{
					continue;
				}
				R_DesignStatusRow row = RTDesignUtil.StatusForm.GetRow(_adds[i]);
				if (row.Case == StatusCase.GainDelay || row.Case == StatusCase.LoseDelay)
				{
					if (addReplaces[i])
					{
						_affectDelay += GetDelayValue(row.Case, addParams[i][0]);
					}
					else
					{
						_affectDelay += GetDelayValue(row.Case, row.GetCaseParam(0));
					}
				}
			}
			_skinfo = new SkillInfo(this);
		}

		public void Dispose()
		{
			_namestring = null;
			_icon.Dispose();
			_skillScript.Dispose();
			_add1_param = null;
			_add2_param = null;
			_add3_param = null;
			_add4_param = null;
			_add5_param = null;
			_add6_param = null;
			_add7_param = null;
			_add8_param = null;
			_add9_param = null;
			_add10_param = null;
			_add11_param = null;
			_add12_param = null;
			_adds = null;
			if (_skinfo != null)
			{
				_skinfo.Dispose();
			}
			_skinfo = null;
		}
	}
}

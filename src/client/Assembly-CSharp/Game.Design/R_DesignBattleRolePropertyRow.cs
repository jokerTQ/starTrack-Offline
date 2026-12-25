using System.Collections.Generic;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignBattleRolePropertyRow : IDesignRTRow
	{
		private BytesString _name;

		private BytesString _portrait;

		private BytesString _model;

		private BytesString _controller;

		private bool _appear;

		private int _team;

		private int _size;

		private int _level;

		private float _hp;

		private float _ep;

		private float _str;

		private float _def;

		private float _ats;

		private float _adf;

		private float _spd;

		private float _mov;

		private float _dex;

		private float _agl;

		private float _rng;

		private float _hit;

		private float _miss;

		private float _critical;

		private int _normalAttack;

		private int _skill1;

		private int _skill2;

		private int _skill3;

		private int _skill4;

		private int _skill5;

		private int _skill6;

		private BytesString _deathScript;

		private int _id;

		private float _cp;

		public List<int> Skills;

		private bool _mbIsAvailable;

		public string Name => _name.ToString();

		public string Portrait => _portrait.ToString();

		public string Model => _model.ToString();

		public string Controller => _controller.ToString();

		public bool Appear => _appear;

		public int Team => _team;

		public int Size => _size;

		public int Level => _level;

		public float Hp => _hp;

		public float Ep => _ep;

		public float Str => _str;

		public float Def => _def;

		public float Ats => _ats;

		public float Adf => _adf;

		public float Spd => _spd;

		public float Mov => _mov;

		public float Dex => _dex;

		public float Agl => _agl;

		public float Rng => _rng;

		public float Hit => _hit;

		public float Miss => _miss;

		public float Critical => _critical;

		public int NormalAttack => _normalAttack;

		public string DeathScript => _deathScript.ToString();

		public int Id => _id;

		public float Cp => _cp;

		public float MaxCp => _cp;

		public R_DesignBattleRolePropertyRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_portrait = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_model = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_controller = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_appear = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_team = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_size = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_hp = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_ep = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_str = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_def = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_ats = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_adf = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_spd = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_mov = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_dex = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_agl = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_rng = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_hit = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_miss = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_critical = DesignUtil.PosRead_Single(aryBys, ref iPos);
			_normalAttack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill4 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill5 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skill6 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_deathScript = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cp = 0f;
			Skills = null;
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Single(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			Skills = new List<int>(8);
			AddSkillID(_skill1);
			AddSkillID(_skill2);
			AddSkillID(_skill3);
			AddSkillID(_skill4);
			AddSkillID(_skill5);
			AddSkillID(_skill6);
		}

		public void Dispose()
		{
			_name.Dispose();
			_portrait.Dispose();
			_model.Dispose();
			_controller.Dispose();
			if (Skills != null)
			{
				Skills.Clear();
			}
			Skills = null;
		}

		private void AddSkillID(int id)
		{
			if (id != 0 && !Skills.Contains(id))
			{
				Skills.Add(id);
			}
		}
	}
}

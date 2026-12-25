using Game.Battle.Skill;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignRoleTargetRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__FLAGS = 9;

		private bool[] _flags;

		private int _id;

		public SkillTarget Target;

		private bool _mbIsAvailable;

		public int Id => _id;

		public R_DesignRoleTargetRow(byte[] aryBys, ref int iPos)
		{
			_flags = new bool[9];
			for (int i = 0; i < _flags.Length; i++)
			{
				_flags[i] = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			}
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			Target = SkillTarget.Map;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			for (int i = 0; i < 9; i++)
			{
				DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			}
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			Target = ParseFlag(_flags);
		}

		public void Dispose()
		{
			_flags = null;
		}

		private SkillTarget ParseFlag(params bool[] flags)
		{
			int num = 0;
			for (int i = 0; i < flags.Length; i++)
			{
				if (flags[i])
				{
					num += 1 << (i & 0x1F);
				}
			}
			return (SkillTarget)num;
		}
	}
}

using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignSalvageGroupRow : IDesignRTRow
	{
		private BytesString _skin;

		private int _prepareTrigger;

		private BytesString _skillIdGroup;

		private BytesString _skillSpriteGroup;

		private int _id;

		private bool _mbIsAvailable;

		public string Skin => _skin.ToString();

		public int PrepareTrigger => _prepareTrigger;

		public string SkillIdGroup => _skillIdGroup.ToString();

		public string SkillSpriteGroup => _skillSpriteGroup.ToString();

		public int Id => _id;

		public R_DesignSalvageGroupRow(byte[] aryBys, ref int iPos)
		{
			_skin = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_prepareTrigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_skillIdGroup = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_skillSpriteGroup = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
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

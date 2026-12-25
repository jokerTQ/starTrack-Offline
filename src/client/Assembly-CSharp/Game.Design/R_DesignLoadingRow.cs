using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignLoadingRow : IDesignRTRow
	{
		private int _sprite_Row_id;

		private int _title_id;

		private int _content_id;

		private int _min_player_level;

		private int _max_player_level;

		private int _min_bracer_level;

		private int _max_bracer_level;

		private int _id;

		private bool _mbIsAvailable;

		public int Id => _id;

		public int SpriteRowID => _sprite_Row_id;

		public int TitleID => _title_id;

		public int ContentID => _content_id;

		public int MinPlayerLevel => _min_player_level;

		public int MaxPlayerLevel => _max_player_level;

		public int MinBracerLevel => _min_bracer_level;

		public int MaxBracerLevel => _max_bracer_level;

		public R_DesignLoadingRow(byte[] aryBys, ref int iPos)
		{
			_sprite_Row_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_title_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_content_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_min_player_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_max_player_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_min_bracer_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_max_bracer_level = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void Dispose()
		{
		}

		public void OnParsed()
		{
		}
	}
}

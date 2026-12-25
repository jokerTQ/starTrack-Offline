using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignCabinRecipeRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__RECIPE_ID = 4;

		private const byte C_FIELD_LEN__RECIPE_RATE = 4;

		private const byte C_FIELD_LEN__STACK = 4;

		private int _recipe_group;

		private int _recipe_type;

		private int _recipe_rank;

		private int[] _recipe_id;

		private int[] _recipe_rate;

		private int[] _stack;

		private int _recipe_stack;

		private int _recipe_stack_max;

		private int _recipe_price;

		private int _recipe_time;

		private int _recipe_ap;

		private int _recipe_bc;

		private int _title;

		private int _desc;

		private int _id;

		public string TitleStr;

		public string DescStr;

		private bool _mbIsAvailable;

		public int[] Stack => _stack;

		public int Id => _id;

		public int RecipeGroup => _recipe_group;

		public int RecipeType => _recipe_type;

		public int RecipeRank => _recipe_rank;

		public int[] RecipeID => _recipe_id;

		public int[] RecipeRate => _recipe_rate;

		public int RecipeStack => _recipe_stack;

		public int RecipeStackMax => _recipe_stack_max;

		public int RecipePrice => _recipe_price;

		public int RecipeTime => _recipe_time;

		public int RecipeAp => _recipe_ap;

		public int RecipeBc => _recipe_bc;

		public int DescStrId => _desc;

		public int Title => _title;

		public int Desc => _desc;

		public R_DesignCabinRecipeRow(byte[] aryBys, ref int iPos)
		{
			_recipe_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_rank = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_id = new int[4];
			for (int i = 0; i < _recipe_id.Length; i++)
			{
				_recipe_id[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_recipe_rate = new int[4];
			for (int j = 0; j < _recipe_rate.Length; j++)
			{
				_recipe_rate[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_stack = new int[4];
			for (int k = 0; k < _stack.Length; k++)
			{
				_stack[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_recipe_stack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_stack_max = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_time = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_ap = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_recipe_bc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_title = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_desc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			TitleStr = string.Empty;
			DescStr = string.Empty;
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
			for (int i = 0; i < 4; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 4; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 4; k++)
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
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			TitleStr = RTDesignUtil.TextForm.GetText(_title);
			DescStr = RTDesignUtil.TextForm.GetText(_desc);
		}

		public void Dispose()
		{
			_recipe_id = null;
			_recipe_rate = null;
			_stack = null;
			TitleStr = null;
			DescStr = null;
		}
	}
}

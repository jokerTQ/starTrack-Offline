using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignNotificationRow : IDesignRTRow
	{
		private int _category;

		private int _group;

		private bool _default;

		private int _mainDesc;

		private int _subDesc;

		private int _sort;

		private int _remove;

		private BytesString _shortcut;

		private BytesString _icon;

		private int _style;

		private int _flash;

		private int _id;

		private int _shortcutType;

		private int _shortcutIntParam;

		private string _shortcutStrParam;

		private bool _mbIsAvailable;

		public int Category => _category;

		public int Group => _group;

		public bool Default => _default;

		public int MainDesc => _mainDesc;

		public int SubDesc => _subDesc;

		public int Sort => _sort;

		public int Remove => _remove;

		public string Icon => _icon.ToString();

		public int Style => _style;

		public int Flash => _flash;

		public int Id => _id;

		public int ShortcutType => _shortcutType;

		public int ShortcutIntParam => _shortcutIntParam;

		public string ShortcutStrParam => _shortcutStrParam;

		public R_DesignNotificationRow(byte[] aryBys, ref int iPos)
		{
			_category = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_default = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_mainDesc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_subDesc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sort = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_remove = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_shortcut = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_icon = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_style = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_flash = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_shortcutType = 0;
			_shortcutIntParam = 0;
			_shortcutStrParam = null;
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			string[] array = _shortcut.ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				switch (i)
				{
				case 0:
					_shortcutType = int.Parse(array[i].Trim());
					break;
				case 1:
					_shortcutIntParam = ((_shortcutType != 1) ? int.Parse(array[i].Trim()) : 0);
					_shortcutStrParam = ((_shortcutType != 1) ? string.Empty : array[i].Trim());
					break;
				}
			}
		}

		public void Dispose()
		{
			_shortcut.Dispose();
			_icon.Dispose();
			_shortcutStrParam = null;
		}
	}
}

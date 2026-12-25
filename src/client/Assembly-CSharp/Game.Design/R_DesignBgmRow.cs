using Defines;
using Game.Core.Design;
using Game.Player.Trigger;

namespace Game.Design
{
	public struct R_DesignBgmRow : IDesignRTRow
	{
		private BytesString _bgmName;

		private bool _gallery_enable;

		private int _gallery_order;

		private int _gallery_trigger;

		private int _gallery_name;

		private int _gallery_unlock_tip;

		private int _gallery_desc;

		private int _id;

		private bool _mbIsAvailable;

		public string BgmName => _bgmName.ToString();

		public int Id => _id;

		public bool GalleryEnable => _gallery_enable;

		public int GalleryOrder => _gallery_order;

		public int GalleryTrigger => _gallery_trigger;

		public int GalleryName => _gallery_name;

		public int GalleryUnlockTip => _gallery_unlock_tip;

		public int GalleryDesc => _gallery_desc;

		public R_DesignBgmRow(byte[] aryBys, ref int iPos)
		{
			_bgmName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_gallery_enable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_gallery_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gallery_trigger = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gallery_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gallery_unlock_tip = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gallery_desc = DesignUtil.PosRead_Int32(aryBys, ref iPos);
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
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public bool IsGalleryTriggerPass()
		{
			return GalleryTrigger == 0 || TriggerUtil.CheckAllConditions(GalleryTrigger);
		}

		public void OnParsed()
		{
		}

		public void Dispose()
		{
			_bgmName.Dispose();
		}
	}
}

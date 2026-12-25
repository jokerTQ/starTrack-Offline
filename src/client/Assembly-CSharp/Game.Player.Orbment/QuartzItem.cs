using System.Collections.Generic;
using Game.Design;
using Game.Item;
using Game.Player.Common;
using Game.Player.Role;
using Newtonsoft.Json;
using TitanUtil;

namespace Game.Player.Orbment
{
	[JsonObject(MemberSerialization.OptIn)]
	public class QuartzItem : EnhancedItem
	{
		protected R_DesignQuartzRow quartzRow => RTDesignUtil.QuartzForm.GetRow(QuartzId);

		public int QuartzId => base.ItemRow.Param1;

		[JsonConstructor]
		public QuartzItem()
		{
		}

		public QuartzItem(int id)
			: base(id)
		{
			if (!RTDesignUtil.QuartzForm.HasRow(QuartzId))
			{
				Log.Error("Id:{0} is not an quartz item.", id);
			}
		}

		public QuartzItem(ItemStruct item)
			: base(item)
		{
		}

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetAttrs()
		{
			return quartzRow.GetAttrs(base.Lv);
		}
	}
}

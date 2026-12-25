using System.Collections.Generic;
using Game.Design;
using Game.Item;
using Game.Player.Common;
using Newtonsoft.Json;
using TitanUtil;

namespace Game.Player.Role
{
	[JsonObject(MemberSerialization.OptIn)]
	public class EquipmentItem : EnhancedItem
	{
		public int EquipmentId => base.ItemRow.Param1;

		public R_DesignEquipmentRow EquipmentRow => RTDesignUtil.EquipmentForm.GetRow(EquipmentId);

		[JsonConstructor]
		public EquipmentItem()
		{
		}

		public EquipmentItem(int id)
			: base(id)
		{
			if (!RTDesignUtil.EquipmentForm.HasRow(EquipmentId))
			{
				Log.Error("Id:{0} is not an equipment item.", id);
			}
		}

		public EquipmentItem(ItemStruct item)
			: base(item)
		{
		}

		public Dictionary<RoleAttribute, Dictionary<ValueType, int>> GetAttrs()
		{
			int equipmentLv = base.Lv - base.Level.LvMin;
			return EquipmentRow.GetEquipmentAttrs(equipmentLv);
		}
	}
}

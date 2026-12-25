using Game.Item;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIEquipmentItem : UIEquipmentBase
	{
		[SerializeField]
		protected EquipmentItemType _type;

		public override void SetData(RoleData role)
		{
			EquipmentItem equipmentItem = role?.GetEquipmentItem(_type);
			ItemStruct itemStruct = ((equipmentItem == null) ? UIEquipmentBase.EmptyItem : equipmentItem.GetItem());
			base.IconSpriteId = itemStruct.Icon;
			base.Name = ((equipmentItem == null || equipmentItem.Lv <= 0) ? itemStruct.ItemName : $"{itemStruct.ItemName} + {equipmentItem.Lv}");
			base.Note1 = itemStruct.Note1;
			base.Note2 = itemStruct.Note2;
		}
	}
}

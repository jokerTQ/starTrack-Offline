using Game.Design;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIEquipment : UIEquipmentBase
	{
		[SerializeField]
		protected EquipmentType _type;

		public override void SetData(RoleData role)
		{
			base.IconSpriteId = 0;
			base.Name = string.Empty;
			base.Note1 = string.Empty;
			base.Note2 = string.Empty;
			if (role != null)
			{
				int equipmentLv = role.GetEquipmentLv(_type);
				int equipment = role.GetEquipment(_type);
				if (RTDesignUtil.EquipmentForm.HasRow(equipment))
				{
					R_DesignEquipmentRow row = RTDesignUtil.EquipmentForm.GetRow(equipment);
					base.IconSpriteId = row.Icon;
					base.Name = ((equipmentLv <= 0) ? row.Name : $"{row.Name} + {equipmentLv.ToString()}");
					base.Note1 = row.Note2;
					base.Note2 = $"{row.GetEqDescription(equipmentLv)}{row.Note1}";
				}
			}
		}
	}
}

using System.Collections.Generic;
using Game.Design;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateConnect : MonoBehaviour
	{
		public void ShowConnect(StarPlateData starPlateData, int slotSkillGroupID)
		{
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(value: false);
			}
			RoleGroupStarPlateData roleGroupStarPlateData = RTDesignUtil.StarPlateForm.GetRoleGroupStarPlateData(starPlateData.roleGroupID);
			SlotSkillGroupData slotSkillGroupData = null;
			if (roleGroupStarPlateData.slotSkillGroupList.ContainsKey(slotSkillGroupID))
			{
				slotSkillGroupData = roleGroupStarPlateData.slotSkillGroupList[slotSkillGroupID];
			}
			if (slotSkillGroupData == null)
			{
				return;
			}
			List<int> activeSlotList = slotSkillGroupData.activeSlotList;
			for (int i = 0; i < activeSlotList.Count; i++)
			{
				int num = activeSlotList[i];
				for (int j = i + 1; j < activeSlotList.Count; j++)
				{
					int num2 = activeSlotList[j];
					string text = $"{num}-{num2}";
					if (!slotSkillGroupData.activeSlotNoLineList.Contains(text))
					{
						string text2 = $"{PlayerStarPlateDefine.CONNECT_SPRITE_NAME}{text}";
						Transform transform2 = base.transform.FindChild(text2);
						if (transform2 != null)
						{
							transform2.gameObject.SetActive(value: true);
						}
					}
				}
			}
		}
	}
}

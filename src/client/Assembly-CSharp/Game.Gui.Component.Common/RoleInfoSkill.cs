using System;
using System.Collections.Generic;
using Game.Design;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[Serializable]
	public class RoleInfoSkill : MonoBehaviour
	{
		public enum SkillType
		{
			craft,
			art
		}

		public SkillType type;

		public UIScrollView scrollView;

		public UIGrid grid;

		public List<IconLabel> skillObjects = new List<IconLabel>();

		public RoleData Role { get; private set; }

		public void UpdateSkill()
		{
			if (Role == null)
			{
				return;
			}
			List<int> list = null;
			if (type == SkillType.art)
			{
				list = Role.arts;
			}
			else if (type == SkillType.craft)
			{
				list = Role.crafts;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (i >= skillObjects.Count)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(skillObjects[0].gameObject) as GameObject;
					string[] array = gameObject.name.Split('_');
					gameObject.name = gameObject.name.Replace(array[array.Length - 1], (i + 1).ToString("00"));
					gameObject.transform.SetParent(skillObjects[0].transform.parent, worldPositionStays: false);
					skillObjects.Add(gameObject.GetComponent<IconLabel>());
				}
				R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(list[i]);
				skillObjects[i].sprite.spriteName = row.Icon;
				skillObjects[i].label.text = row.Name;
				skillObjects[i].gameObject.SetGoActive(bActive: true);
			}
			for (int j = list.Count; j < skillObjects.Count; j++)
			{
				skillObjects[j].gameObject.SetGoActive(bActive: false);
			}
			grid.Reposition();
			scrollView.ResetPosition();
		}

		public void SetRole(RoleData role)
		{
			Role = role;
			UpdateSkill();
		}
	}
}

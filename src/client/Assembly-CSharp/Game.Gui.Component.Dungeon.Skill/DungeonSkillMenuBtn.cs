using Game.Battle.Skill;
using Game.Gui.Component.Common.SelectMenu;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Skill
{
	public class DungeonSkillMenuBtn : UISelectButton
	{
		[SerializeField]
		protected GameObject _anchor;

		public GameObject Anchor => _anchor;

		public SkillInfo SkillInfo { get; private set; }

		public string Info { get; private set; }

		public void SetData(SkillInfo info)
		{
			_icon.spriteName = info.Icon;
			_name.text = info.Name;
			SkillInfo = info;
			_num.text = info.CostDungeon.ToString();
			Info = $"{SkillInfo.Note1}\n{SkillInfo.Note2}";
		}
	}
}

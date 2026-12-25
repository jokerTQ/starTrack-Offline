using Game.Design;
using UnityEngine;

namespace Dungeon2
{
	public class UIBuffStatusCard : MonoBehaviour
	{
		[SerializeField]
		private UISprite cardSprite;

		[SerializeField]
		private UILabel title;

		[SerializeField]
		private UILabel context;

		public void setCardInfo(int salvageid, int skillId)
		{
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skillId);
			cardSprite.spriteName = RTDesignUtil.SalvageGroupForm.GetSkillSpriteGroupById(salvageid)[skillId];
			title.text = row.Name;
			context.text = row.GetNote1();
		}
	}
}

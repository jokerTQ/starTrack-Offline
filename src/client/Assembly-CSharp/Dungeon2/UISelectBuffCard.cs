using Game.Design;
using UnityEngine;

namespace Dungeon2
{
	public class UISelectBuffCard : MonoBehaviour
	{
		[SerializeField]
		private UISprite _cardSprite;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _context;

		public void setCardInfo(int salvageId, int skillId)
		{
			R_DesignSkillRow row = RTDesignUtil.SkillForm.GetRow(skillId);
			_cardSprite.spriteName = RTDesignUtil.SalvageGroupForm.GetSkillSpriteGroupById(salvageId)[skillId];
			_title.text = row.Name;
			_context.text = row.GetNote1();
			UIEventListener.Get(base.gameObject).onClick = onClick;
		}

		private void onClick(GameObject go)
		{
			PanelDungeonBuff panel = BR.GCorePanelMgr.GetPanel<PanelDungeonBuff>("panel_dungeon_buff");
			panel.ClosePanel();
		}

		private void onDisable()
		{
			UIEventListener.Get(base.gameObject).onClick = null;
		}
	}
}

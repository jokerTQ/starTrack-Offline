using Game.Design;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class DungeonSectionInfo : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spriteBanner;

		[SerializeField]
		private UILabel _titleText;

		[SerializeField]
		private UILabel _contextText;

		[SerializeField]
		private UILabel _countDownText;

		public int Id;

		public UILabel CountDownText => _countDownText;

		public void setText(R_DesignDgnSectionRow design)
		{
			_titleText.text = design.SecName;
			_contextText.text = design.SecDescribe;
		}

		public void setBanner(int bannerId)
		{
			AtlasUtil.LoadAtlas(bannerId, _spriteBanner);
		}
	}
}

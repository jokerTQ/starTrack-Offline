using UnityEngine;

namespace Game.Gui.Component.ExpeditionReport
{
	public class UIResultStamp : MonoBehaviour
	{
		private string[] stampSpriteName = new string[5] { "ui_dungeon_rating_stamp_d", "ui_dungeon_rating_stamp_c", "ui_dungeon_rating_stamp_b", "ui_dungeon_rating_stamp_a", "ui_dungeon_rating_stamp_s" };

		[SerializeField]
		private UITweener[] showTweeners;

		[SerializeField]
		private UISprite stampSprite;

		public void ShowStamp(int ratingStampNum)
		{
			for (int i = 0; i < showTweeners.Length; i++)
			{
				showTweeners[i].ResetToBeginning();
				showTweeners[i].PlayForward();
			}
			ratingStampNum = Mathf.Clamp(ratingStampNum, 0, stampSpriteName.Length - 1);
			stampSprite.spriteName = stampSpriteName[ratingStampNum];
		}
	}
}

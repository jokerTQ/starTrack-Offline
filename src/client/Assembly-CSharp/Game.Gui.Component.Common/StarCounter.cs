using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class StarCounter : MonoBehaviour
	{
		private const string _star_sprite_name = "sprite_RatingStar";

		private const string _slot_sprite_name = "sprite_RatingSlot";

		private int _total;

		private UISprite[] _childs;

		public void Display(int displayCount)
		{
			if (_total == 0)
			{
				InitStar();
			}
			ShowStar(displayCount);
		}

		private void InitStar()
		{
			_total = (_childs = base.gameObject.GetComponentsInChildren<UISprite>(includeInactive: true)).Length;
		}

		private void ShowStar(int displayCount)
		{
			for (int i = 0; i < _total; i++)
			{
				UISprite uISprite = _childs[i];
				if (i < displayCount)
				{
					uISprite.spriteName = "sprite_RatingStar";
				}
				else
				{
					uISprite.spriteName = "sprite_RatingSlot";
				}
			}
		}
	}
}

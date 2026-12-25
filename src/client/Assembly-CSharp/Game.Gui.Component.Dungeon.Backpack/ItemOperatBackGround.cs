using UnityEngine;

namespace Game.Gui.Component.Dungeon.Backpack
{
	public class ItemOperatBackGround : MonoBehaviour
	{
		[SerializeField]
		private UISprite _bgSprite;

		public int Width
		{
			get
			{
				if (_bgSprite != null)
				{
					return _bgSprite.width - _bgSprite.minWidth;
				}
				return 0;
			}
			set
			{
				if (_bgSprite != null)
				{
					_bgSprite.width = value + _bgSprite.minWidth;
				}
			}
		}

		public int Height
		{
			get
			{
				if (_bgSprite != null)
				{
					return _bgSprite.height - _bgSprite.minHeight;
				}
				return 0;
			}
			set
			{
				if (_bgSprite != null)
				{
					_bgSprite.height = value + _bgSprite.minHeight;
				}
			}
		}
	}
}

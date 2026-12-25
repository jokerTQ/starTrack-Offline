using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIResistIcon : MonoBehaviour
	{
		[SerializeField]
		private UISprite _iconSprite;

		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _probabilityLabel;

		public void SetItem(ResistStatusData status)
		{
			if ((bool)_iconSprite)
			{
				_iconSprite.spriteName = status.Icon.Sprite;
			}
			if ((bool)_nameLabel)
			{
				_nameLabel.text = status.Name;
			}
			if ((bool)_probabilityLabel)
			{
				_probabilityLabel.text = status.Probability.ToString();
			}
		}
	}
}

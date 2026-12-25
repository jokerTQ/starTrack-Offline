using UnityEngine;

namespace Game.Gui.Component.BracerGuild
{
	public class UIQuestItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _itemName;

		[SerializeField]
		private UILabel _value;

		[SerializeField]
		private UISprite _spriteIcon;

		public void SetItemInfo(string name, string value, string spriteName)
		{
			_itemName.text = name;
			_value.text = value;
			if (!string.IsNullOrEmpty(spriteName))
			{
				_spriteIcon.gameObject.SetGoActive(bActive: true);
				_spriteIcon.spriteName = spriteName;
				_spriteIcon.MakePixelPerfect();
			}
			else
			{
				_spriteIcon.gameObject.SetGoActive(bActive: false);
			}
		}
	}
}

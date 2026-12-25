using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class ResultObtainResourceItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _itemName;

		[SerializeField]
		private UILabel _itemValue;

		[SerializeField]
		private UISprite _itemSprite;

		private void OnEnable()
		{
			_itemSprite.alpha = 0f;
			_itemName.alpha = 0f;
			_itemValue.alpha = 0f;
		}

		public void SetName(string name)
		{
			_itemName.text = name;
		}

		public void SetValue(int value)
		{
			_itemValue.text = value.ToString();
		}

		public void SetSprite(string spriteName)
		{
			if (_itemSprite != null)
			{
				_itemSprite.spriteName = spriteName;
			}
		}

		public void SetSprite(int spriteId)
		{
			if (_itemSprite != null)
			{
				AtlasUtil.LoadAtlas(spriteId, _itemSprite);
			}
		}

		public UISprite GetSprite()
		{
			return _itemSprite;
		}
	}
}

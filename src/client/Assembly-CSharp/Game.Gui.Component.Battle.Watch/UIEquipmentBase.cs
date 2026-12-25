using Game.Design;
using Game.Item;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public abstract class UIEquipmentBase : MonoBehaviour
	{
		private static ItemStruct _emptyItem;

		[SerializeField]
		protected UISprite _iconSprite;

		[SerializeField]
		protected UILabel _nameLabel;

		[SerializeField]
		protected UILabel _note1Label;

		[SerializeField]
		protected UILabel _note2Label;

		protected static ItemStruct EmptyItem
		{
			get
			{
				if (_emptyItem == null)
				{
					_emptyItem = new ItemStruct();
				}
				return _emptyItem;
			}
		}

		protected int IconSpriteId
		{
			set
			{
				if ((bool)_iconSprite)
				{
					if (RTDesignUtil.SpriteForm.HasRow(value))
					{
						_iconSprite.spriteName = RTDesignUtil.SpriteForm.GetRow(value).Sprite;
					}
					else
					{
						_iconSprite.spriteName = "None";
					}
				}
			}
		}

		protected string Name
		{
			set
			{
				if ((bool)_nameLabel)
				{
					_nameLabel.text = value;
				}
			}
		}

		protected string Note1
		{
			set
			{
				if ((bool)_note1Label)
				{
					_note1Label.text = value;
				}
			}
		}

		protected string Note2
		{
			set
			{
				if ((bool)_note2Label)
				{
					_note2Label.text = value;
				}
			}
		}

		public virtual void SetData(RoleData role)
		{
		}
	}
}

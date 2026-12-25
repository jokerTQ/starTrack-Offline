using Game.Item;
using Game.Player.Orbment;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[RequireComponent(typeof(ItemView))]
	public abstract class UIQuartzBase : MonoBehaviour
	{
		[SerializeField]
		private UISprite _icon;

		private Quartz _quartz;

		private ItemView _item;

		public virtual Quartz Quartz
		{
			get
			{
				return _quartz;
			}
			set
			{
				_quartz = value;
				if (_quartz == null)
				{
					if (_icon != null)
					{
						_icon.gameObject.SetGoActive(bActive: false);
					}
					QuartzItem.EmptyItem();
					base.gameObject.SetGoActive(bActive: false);
					return;
				}
				if (_icon != null && Quartz.HasIcon())
				{
					AtlasUtil.LoadAtlas(Quartz.Icon, _icon, LoadAtlasOptions.ClearSpriteAtlas);
					_icon.gameObject.SetGoActive(bActive: true);
				}
				if (Quartz.Item != null)
				{
					QuartzItem.SetItem(Quartz.Item);
				}
				base.gameObject.SetGoActive(bActive: true);
			}
		}

		public ItemView QuartzItem
		{
			get
			{
				if (_item == null)
				{
					_item = GetComponent<ItemView>();
				}
				return _item;
			}
		}
	}
}
